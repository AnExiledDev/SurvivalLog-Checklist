using System;
using System.Collections.Generic;

namespace Checklist.Core;

/// <summary>A way to get an item. The order here is the order the lines are shown in.</summary>
public enum SourceKind
{
    Shop,
    Loot,
    Ground,
    Harvest,
    Trap,
    Visitor,
    Cut,
    Camp,
    Phone,
    Trader,
    Event,
    Wave,
    Aid,
}

/// <summary>Names in the order they were first added, each once.</summary>
public sealed class NameSet
{
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    private readonly List<string> _names = new();

    public IReadOnlyList<string> Names => _names;

    public void Add(string? name)
    {
        if (!string.IsNullOrWhiteSpace(name) && _seen.Add(name)) _names.Add(name);
    }

    public void AddAll(NameSet? other)
    {
        if (other == null) return;

        foreach (var name in other._names) Add(name);
    }
}

/// <summary>
/// Where every item comes from, worked out once from the tables: the places that sell it or hold it, the events that
/// hand it out, the plants, traps and recipes that make it. A source with nothing to name (a stranger, a zombie wave)
/// is an empty set.
/// </summary>
public sealed class SourceIndex
{
    /// <summary>The demo's placeholder map point. It is in the tables and cannot be visited, so it is never named.</summary>
    private const int UnusedPlace = 1001;

    private const int BeforeDisaster = 1;
    private const int StoryScene = 3;
    private const string EventSourcePrefix = "Event_";

    private readonly Dictionary<int, Dictionary<SourceKind, NameSet>> _items = new();
    private readonly Dictionary<int, NameSet> _furnitureShops = new();
    private readonly Dictionary<int, List<int>> _crafts = new();
    private readonly GameTables _tables;

    private SourceIndex(GameTables tables) => _tables = tables;

    public static SourceIndex Build(GameTables tables)
    {
        var index = new SourceIndex(tables);

        index.AddPlacements();
        index.AddPlaces();
        index.AddTrades();
        index.AddRewards();
        index.AddMakers();

        return index;
    }

    public NameSet? Of(int item, SourceKind kind) =>
        _items.TryGetValue(item, out var kinds) && kinds.TryGetValue(kind, out var names) ? names : null;

    /// <summary>The places whose furniture shop sells this furniture before the disaster.</summary>
    public NameSet? ShopsSelling(int furniture) => _furnitureShops.TryGetValue(furniture, out var names) ? names : null;

    /// <summary>The workbench recipes that make this item, lowest id first.</summary>
    public IReadOnlyList<int> CraftsMaking(int item) => _crafts.TryGetValue(item, out var crafts) ? crafts : Array.Empty<int>();

    /// <summary>
    /// The name a place is listed under, or null for one that is never named: the unused map point, a story scene the
    /// player cannot choose to visit, and a place with no name. A room of a bigger place goes by that place's name.
    /// </summary>
    public string? PlaceName(int id)
    {
        if (!_tables.Places.TryGetValue(id, out var place)) return null;

        if (place.Kind == 0 && place.Parent != id && _tables.Places.ContainsKey(place.Parent)) return PlaceName(place.Parent);

        if (id == UnusedPlace || place.Parent == UnusedPlace) return null;

        if (place.Kind == BeforeDisaster && place.Type == StoryScene) return null;

        return string.IsNullOrWhiteSpace(place.Name) ? null : place.Name;
    }

    private NameSet Set(int item, SourceKind kind)
    {
        if (!_items.TryGetValue(item, out var kinds)) _items[item] = kinds = new Dictionary<SourceKind, NameSet>();

        if (!kinds.TryGetValue(kind, out var names)) kinds[kind] = names = new NameSet();

        return names;
    }

    private void Add(int item, SourceKind kind, string? name)
    {
        if (item > 0) Set(item, kind).Add(name);
    }

    private void AddAll(IEnumerable<int> items, SourceKind kind, string? name)
    {
        foreach (var item in items) Add(item, kind, name);
    }

    /// <summary>Everything a shop, furniture shop or package can hold: its fixed ids and every id its loot groups draw from.</summary>
    private IEnumerable<int> Contents(StockRow? stock)
    {
        if (stock == null) yield break;

        foreach (var id in stock.Fixed) yield return id;

        foreach (var group in stock.Groups)
        {
            foreach (var id in Group(group)) yield return id;
        }
    }

    private int[] Group(int id) => id > 0 && _tables.Groups.TryGetValue(id, out var items) ? items : Array.Empty<int>();

    private static StockRow? Stock(Dictionary<int, StockRow> table, int id) => id > 0 && table.TryGetValue(id, out var row) ? row : null;

    private void AddPlacements()
    {
        foreach (var placement in _tables.Placements)
        {
            var place = PlaceName(placement.Place);

            if (place == null) continue;

            AddAll(Contents(Stock(_tables.Shops, placement.Shop)), SourceKind.Shop, place);

            foreach (var furniture in Contents(Stock(_tables.FurnitureShops, placement.FurnitureShop)))
            {
                if (!_furnitureShops.TryGetValue(furniture, out var shops)) _furnitureShops[furniture] = shops = new NameSet();

                shops.Add(place);
            }

            AddAll(placement.Items, SourceKind.Loot, place);
            AddAll(Contents(Stock(_tables.Packages, placement.Package)), SourceKind.Loot, place);

            if (!_tables.Furniture.TryGetValue(placement.Furniture, out var container)) continue;

            foreach (var group in container.LootGroups) AddAll(Group(group), SourceKind.Loot, place);
        }
    }

    private void AddPlaces()
    {
        foreach (var place in _tables.Places.Values)
        {
            var name = PlaceName(place.Id);

            if (name == null) continue;

            AddAll(Contents(Stock(_tables.Shops, place.CampShop)), SourceKind.Camp, name);

            foreach (var spot in place.GroundLoot)
            {
                if (_tables.GroundLoot.TryGetValue(spot, out var group)) AddAll(Group(group), SourceKind.Ground, name);
            }
        }
    }

    private void AddTrades()
    {
        foreach (var shop in _tables.PhoneShops)
        {
            foreach (var item in Contents(Stock(_tables.Shops, shop))) Set(item, SourceKind.Phone);
        }

        foreach (var stock in _tables.TraderStocks)
        {
            foreach (var item in stock) Set(item, SourceKind.Trader);
        }

        foreach (var reward in _tables.AidRewards)
        {
            foreach (var item in reward) Set(item, SourceKind.Aid);
        }
    }

    private void AddRewards()
    {
        var events = new RewardEvents(_tables);
        var waves = new HashSet<int>(_tables.WaveRewards);

        foreach (var reward in _tables.Rewards.Values)
        {
            var names = events.Of(reward);
            var isWave = waves.Contains(reward.Id);

            if (names == null && !isWave) continue;

            foreach (var item in RewardItems(reward))
            {
                if (item <= 0) continue;

                if (names != null) Set(item, SourceKind.Event).AddAll(names);

                if (isWave) Set(item, SourceKind.Wave);
            }
        }
    }

    private IEnumerable<int> RewardItems(RewardRow reward)
    {
        foreach (var item in reward.Items) yield return item;

        foreach (var package in reward.Packages)
        {
            foreach (var item in Contents(Stock(_tables.Packages, package))) yield return item;
        }

        foreach (var item in Group(reward.Group)) yield return item;
    }

    private void AddMakers()
    {
        foreach (var plant in _tables.Plants.Values) AddAll(plant.Yields, SourceKind.Harvest, plant.Name);

        foreach (var trap in _tables.Traps) AddAll(trap.Prey, SourceKind.Trap, trap.Name);

        foreach (var visitor in _tables.Visitors) Add(visitor.Prey, SourceKind.Visitor, visitor.Name);

        foreach (var item in _tables.Items.Values) Add(item.CutProduct, SourceKind.Cut, item.Name);

        var crafts = new List<CraftRow>(_tables.Crafts.Values);

        crafts.Sort((a, b) => a.Id.CompareTo(b.Id));

        foreach (var craft in crafts)
        {
            foreach (var product in craft.Products)
            {
                if (!_crafts.TryGetValue(product, out var makers)) _crafts[product] = makers = new List<int>();

                if (!makers.Contains(craft.Id)) makers.Add(craft.Id);
            }
        }
    }

    /// <summary>
    /// The events that hand out each reward set: the ones whose rows point at it, and for a reward set no row points
    /// at, the event its Source column names ("Event_20300_...").
    /// </summary>
    public sealed class RewardEvents
    {
        private readonly Dictionary<int, NameSet> _byReward = new();
        private readonly Dictionary<int, string> _eventNames = new();

        public RewardEvents(GameTables tables)
        {
            foreach (var row in tables.Events)
            {
                _eventNames[row.Id] = row.Name;

                foreach (var reward in row.Rewards)
                {
                    if (reward <= 0) continue;

                    if (!_byReward.TryGetValue(reward, out var names)) _byReward[reward] = names = new NameSet();

                    names.Add(row.Name);
                }
            }
        }

        public NameSet? Of(RewardRow reward)
        {
            if (_byReward.TryGetValue(reward.Id, out var names)) return names.Names.Count > 0 ? names : null;

            var id = EventIdIn(reward.Source);

            if (id <= 0 || !_eventNames.TryGetValue(id, out var name) || string.IsNullOrWhiteSpace(name)) return null;

            var named = new NameSet();

            named.Add(name);

            return named;
        }

        /// <summary>The number after "Event_" at the start of a Source value, or 0.</summary>
        public static int EventIdIn(string? source)
        {
            if (source == null || !source.StartsWith(EventSourcePrefix, StringComparison.Ordinal)) return 0;

            var id = 0;
            var digits = 0;

            for (var i = EventSourcePrefix.Length; i < source.Length && source[i] >= '0' && source[i] <= '9' && digits < 9; i++, digits++)
            {
                id = id * 10 + (source[i] - '0');
            }

            return id;
        }
    }
}
