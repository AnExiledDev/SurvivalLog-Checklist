// Checklist's web half. Runs in Root.html, the document every game page iframe sits in. On the Survival Codex page it
// swaps the ??? of a locked entry for its name, shows its icon dimmed instead of blacked out, and lists how to get the
// entry under the game's hint. Each of the three is a setting, and with all of them off the page is left as it was.
//
// The Codex is a Vue page. Its entries sit in the page's state, which the script reads but never writes: it only
// changes what is drawn. The game sends a locked entry with an empty name, so the names come from the plugin with
// each tab's lines. A pass runs when the page changes, when the Codex
// opens and when the plugin sends something, and does nothing when what it drew last still matches. No timer runs it.
(function () {
  if (window.__slchecklist) return;

  var PREFIX = 'slmod|checklist|';
  var CODEX_PAGE = /Codex\.html/;
  var UNKNOWN = '???';
  // The guide numbers its tabs by Codex category minus 1, Food 0 to Bartend 8 (Guide.TabCount). Feed, category 8, has
  // no entries in this game version, so the guide has nothing for it.
  var GUIDE_TABS = 9;
  var FEED = 8;
  var CSS =
    '.slck-icons .entry.locked .entry-icon img{filter:grayscale(1) opacity(.55)}' +
    '.slck-icons .entry.locked:hover .entry-icon img{filter:grayscale(1) opacity(.75)}' +
    '.slck-icons .entry.selected.locked .entry-icon img{filter:grayscale(.5) opacity(.9) drop-shadow(0 0 8px rgba(251,176,52,.45))}' +
    '.slck-icons .detail-icon-wrap.locked img{filter:grayscale(.5) opacity(.85)}' +
    '.slck-names .entry.locked .entry-name{font-size:11px}' +
    '.detail-content.slck-top{justify-content:flex-start}' +
    '.slck-howto{margin-top:14px;padding-top:12px;border-top:1px dashed rgba(251,176,52,.3);text-align:left;' +
    'color:var(--text-dim);font-size:12px;line-height:1.6}' +
    '.slck-howto-title{color:var(--warm-gold-dim);font-weight:bold;letter-spacing:.5px;margin-bottom:6px}' +
    '.slck-howto-line{position:relative;padding-left:12px;margin-bottom:3px;overflow-wrap:anywhere}' +
    '.slck-howto-line::before{content:"";position:absolute;left:1px;top:.65em;width:4px;height:4px;border-radius:50%;' +
    'background:var(--warm-gold-dim)}' +
    '.slck-howto-link{margin-top:8px;color:var(--warm-gold);cursor:pointer;text-decoration:underline}' +
    '.slck-howto-link:hover{color:var(--text-main)}';

  var options = { names: false, icons: false, howto: false, stamp: 0, title: 'How to get it', link: 'Open in Field Guide' };
  var lines = {};
  var names = {};
  var asked = {};
  // Goes up whenever the settings or the lines change, so a pass knows what it drew is out of date.
  var version = 0;
  var etk = null;
  var watch = null;

  function isOn() {
    return options.names || options.icons || options.howto;
  }

  function send(text) {
    if (etk) etk.send(PREFIX, text);
  }

  // In the production build the root vnode and its component stay on the mount point, and setupState is what the
  // page's setup() returned: state, filteredEntries, selectedEntry.
  function setupOf(page) {
    try {
      var app = page.getElementById('app');
      var component = app && app._vnode && app._vnode.component;

      return component && component.setupState ? component.setupState : null;
    } catch (e) {
      return null;
    }
  }

  function setClass(node, name, isWanted) {
    if (node.classList.contains(name) !== isWanted) node.classList.toggle(name, isWanted);
  }

  function setText(node, text) {
    if (node && node.textContent !== text) node.textContent = text;
  }

  // The guide's tab for the open Codex tab: its category minus 1, Food 0 to Bartend 8. -1 on a tab the guide has
  // nothing for: Feed or a mod's tab. The Codex leaves out a tab with nothing in it, so the tab's place in the row does
  // not say which category it shows.
  function tabOf(setup) {
    var state = setup.state;
    var tab = state && state.tabs ? state.tabs[state.currentTab] : null;
    var category = tab && !tab.isMod ? tab.categoryId : 0;

    return category >= 1 && category <= GUIDE_TABS && category !== FEED ? category - 1 : -1;
  }

  // Asks the plugin for a tab's lines and names, once per tab and guide.
  function want(tab) {
    if (tab < 0 || lines[tab] || asked[tab] || !(options.stamp > 0)) return;

    asked[tab] = true;
    send('need|' + tab + '|' + options.stamp);
  }

  // What a locked entry is called with names on: the plugin's name, or ??? until the tab's names are here.
  function lockedName(tab, entry) {
    if (!options.names) return UNKNOWN;

    var ofTab = names[tab];

    return (ofTab && ofTab[entry.sourceId]) || entry.name || UNKNOWN;
  }

  // The grid draws one cell per entry of filteredEntries, in order, with the name as the cell's last child.
  function drawNames(st, setup) {
    var entries = setup.filteredEntries;
    var tab = tabOf(setup);

    if (options.names) want(tab);

    if (st.namesFor === entries && st.namesAt === version && st.namesTab === tab && st.grid && st.grid.isConnected) return;

    if (!st.grid || !st.grid.isConnected) st.grid = st.root.querySelector('.grid');

    var cells = st.grid ? st.grid.children : null;

    // Vue has not drawn this list yet (or the list is empty): look again at the next pass.
    if (!cells || !entries || cells.length !== entries.length) return;

    for (var i = 0; i < cells.length; i++) {
      var entry = entries[i];

      if (!entry.isUnlocked) setText(cells[i].lastElementChild, lockedName(tab, entry));
    }

    st.namesFor = entries;
    st.namesAt = version;
    st.namesTab = tab;
  }

  // The Field Guide page for an entry, when Field Guide is installed and the site has one.
  function guidePage(tab, entry) {
    var guide = window.__slfieldguide;

    if (!guide || !guide.codexPage || !guide.show) return null;

    try {
      return guide.codexPage(tab, entry.sourceId);
    } catch (e) {
      return null;
    }
  }

  function fillBlock(page, block, list, link) {
    while (block.firstChild) block.removeChild(block.firstChild);

    var title = page.createElement('div');

    title.className = 'slck-howto-title';
    title.textContent = options.title;
    block.appendChild(title);

    for (var i = 0; i < list.length; i++) {
      var line = page.createElement('div');

      line.className = 'slck-howto-line';
      line.textContent = list[i];
      block.appendChild(line);
    }

    if (!link) return;

    var open = page.createElement('div');

    open.className = 'slck-howto-link';
    open.textContent = options.link;
    open.addEventListener('click', function (e) {
      if (e && e.stopPropagation) e.stopPropagation();
      if (window.__slfieldguide) window.__slfieldguide.show(link.kind, link.id);
    });
    block.appendChild(open);
  }

  function linkKey(link) {
    return link ? link.kind + '=' + link.id : '';
  }

  function removeBlock(st) {
    if (st.block && st.block.parentNode) st.block.parentNode.removeChild(st.block);

    st.block = null;

    if (st.topped) {
      if (st.topped.isConnected) setClass(st.topped, 'slck-top', false);

      st.topped = null;
    }
  }

  // The lines for the selected entry, or null while they are not here yet (they are then asked for, once per tab).
  function linesFor(tab, entry) {
    var ofTab = lines[tab];

    if (ofTab) return ofTab[entry.sourceId] || null;

    want(tab);

    return null;
  }

  // The right-hand panel. For a locked entry the game draws ??? and one hint; the name goes over the ??? and the
  // list goes inside the hint's element, so the game takes it away with the hint when the selection changes.
  function drawDetail(page, st, setup) {
    var entry = setup.selectedEntry;
    var tab = tabOf(setup);
    var isLocked = !!entry && !entry.isUnlocked;
    var wantsBlock = isLocked && options.howto;
    var hasBlock = !!st.block && st.block.isConnected;
    // Field Guide can load after the panel is drawn, so whether there is a link is part of what was drawn.
    var link = wantsBlock ? guidePage(tab, entry) : null;

    if (st.detailFor === entry && st.detailAt === version && st.detailTab === tab && hasBlock === (wantsBlock && st.hadLines) &&
      st.linkKey === linkKey(link)) return;

    if (!isLocked) {
      removeBlock(st);
      st.detailFor = entry;
      st.detailAt = version;
      st.detailTab = tab;
      st.hadLines = false;
      st.linkKey = '';

      return;
    }

    var hint = st.root.querySelector('.detail-locked-hint');

    // Vue has not drawn the locked panel yet: look again at the next pass.
    if (!hint) return;

    setText(st.root.querySelector('.detail-name.locked'), lockedName(tab, entry));

    var list = wantsBlock ? linesFor(tab, entry) : null;

    if (!list) {
      removeBlock(st);
    } else {
      if (!hasBlock || st.block.parentNode !== hint) {
        removeBlock(st);
        st.block = page.createElement('div');
        st.block.className = 'slck-howto';
        hint.appendChild(st.block);
      }

      fillBlock(page, st.block, list, link);
      st.topped = hint.parentNode;

      if (st.topped) setClass(st.topped, 'slck-top', true);
    }

    st.detailFor = entry;
    st.detailAt = version;
    st.detailTab = tab;
    st.hadLines = !!list;
    st.linkKey = linkKey(link);
  }

  function pass(page, st) {
    st.pending = false;

    if (!st.root || !st.root.isConnected) st.root = page.querySelector('.codex-root');

    if (!st.setup) st.setup = setupOf(page);

    if (!st.root || !st.setup) return;

    etk.addStyle(page, 'slck-style', CSS);
    setClass(st.root, 'slck-icons', options.icons);
    setClass(st.root, 'slck-names', options.names);
    drawNames(st, st.setup);
    drawDetail(page, st, st.setup);

    // What the pass wrote is not news to it.
    st.observer.takeRecords();
  }

  function isHidden(frame) {
    return frame.style.display === 'none';
  }

  // The game redraws the grid and the panel on its own; one pass a frame follows it, however many changes came. The
  // whole page is watched, so the pass also runs once the game has drawn the Codex for the first time.
  function watchPage(page, frame, st) {
    var view = page.defaultView;

    st.observer = new view.MutationObserver(function () {
      if (st.pending || isHidden(frame)) return;

      st.pending = true;
      (view.requestAnimationFrame || view.setTimeout).call(view, function () {
        if (page.__slck === st) pass(page, st);
      });
    });
    // Picking another locked entry only moves the game's selected class: no node comes or goes.
    st.observer.observe(page.documentElement, { childList: true, subtree: true, characterData: true, attributes: true, attributeFilter: ['class'] });
  }

  // The game keeps the Codex's frame and hides it by its style. A frame that loads another page is let go.
  function watchFrame(page, frame, st) {
    st.frameObserver = new MutationObserver(function () {
      if (frame.contentDocument !== page) {
        stopWatching(st);

        return;
      }

      var isShown = !isHidden(frame);

      if (isShown === st.isShown) return;

      st.isShown = isShown;

      if (isShown) opened(page, st);
    });
    st.frameObserver.observe(frame, { attributes: true, attributeFilter: ['style'] });
  }

  function stopWatching(st) {
    st.observer.disconnect();
    st.frameObserver.disconnect();
  }

  // The plugin looks at the language and the save each time the Codex opens, so it is told.
  function opened(page, st) {
    send('open');
    pass(page, st);
  }

  // Every setting is off: put the page back the way the game draws it and forget it.
  function restore(page, st) {
    stopWatching(st);

    if (st.root && st.root.isConnected && st.setup) {
      st.namesFor = null;
      st.detailFor = undefined;
      drawNames(st, st.setup);
      drawDetail(page, st, st.setup);
      setClass(st.root, 'slck-icons', false);
      setClass(st.root, 'slck-names', false);
    }

    removeBlock(st);
    page.__slck = null;
  }

  // Asked once for each Codex page the game loads, and again when the plugin sends something.
  function check(page, frame) {
    var st = page.__slck;

    if (!isOn()) {
      if (st) restore(page, st);

      return true;
    }

    if (st) {
      if (st.isShown) pass(page, st);

      return true;
    }

    st = { detailFor: undefined, isShown: !isHidden(frame) };
    watchPage(page, frame, st);
    watchFrame(page, frame, st);
    page.__slck = st;

    if (st.isShown) opened(page, st);

    return true;
  }

  function refresh() {
    if (watch) watch.refresh();
  }

  // Set at once, not when the Toolkit is ready: the plugin's probe looks for it, and its settings can come first.
  window.__slchecklist = {
    setup: function (next) {
      if (!next) return;

      if (next.stamp !== undefined && next.stamp !== options.stamp) {
        lines = {};
        names = {};
        asked = {};
      }

      for (var key in options) {
        if (next[key] !== undefined) options[key] = next[key];
      }

      version++;
      refresh();
    },

    lines: function (tab, stamp, entries, tabNames) {
      if (stamp !== options.stamp || !entries) return;

      lines[tab] = entries;
      names[tab] = tabNames || {};
      version++;
      refresh();
    }
  };

  (window.ExiledToolkitReady = window.ExiledToolkitReady || []).push(function (toolkit) {
    etk = toolkit;
    watch = etk.watchPages(CODEX_PAGE, check);
  });
})();
