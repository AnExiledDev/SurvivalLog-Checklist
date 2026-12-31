Name: Checklist
Summary: Makes the Survival Codex show what you haven't unlocked yet: every locked entry's real name and icon instead of ??? and a silhouette, plus a list of how to get it. The list covers stores, loot spots, traders, events, traps, seeds, recipe materials and unlock levels on eight tabs. Each part has its own setting. Needs Exiled's Toolkit.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

The Survival Codex shows a locked entry as ???, a black shape and one hint for the whole tab. Checklist fills in the rest: what the entry is, and how to get it.

All three parts are on when you install it. Turn off any you don't want under Codex in its settings.

[size=5]Main features[/size]
[list]
[*][b]Names instead of ???[/b]: every locked entry shows its real name, in the grid and in the panel on the right.[/*]
[*][b]Icons instead of silhouettes[/b]: every locked entry shows its real icon. Locked icons are grey and dimmed, so you can still tell them from the ones you have.[/*]
[*][b]How to get it[/b]: click a locked entry and a list under the game's hint says how to get it. With Field Guide 0.3.0 or newer, the list ends with an Open in Field Guide link to the entry's page.[/*]
[*][b]Eight tabs[/b]: Food, Dish, Plant, Prey, Craft, Furniture, Decor and Bartending.[/*]
[*][b]Read from your game[/b]: the list is put together from the game's data while the game runs, so it matches the version you play.[/*]
[*][b]Keep only what you want[/b]: each part has its own setting. Changes apply at once, and turning them all off puts the Codex back exactly as it was.[/*]
[/list]

[size=5]What the list says[/size]
[list]
[*][b]Food[/b]: stores that sell it before the disaster, places where it is in containers or on the ground, camps, phone contacts and strangers that trade it, events and zombie waves that reward it, Aid Platform commissions, the plant to harvest and the food to cut up.[/*]
[*][b]Dish[/b]: the ingredients of up to three recipes, the Cooking proficiency level, and the Survival Planning card, Codex milestone or recipe book that unlocks the recipe.[/*]
[*][b]Plant[/b]: the seed it grows from, and where that seed comes from.[/*]
[*][b]Prey[/b]: the traps that catch it, and whether you can catch one running around.[/*]
[*][b]Craft[/b]: the materials, the proficiency level, and the event, Survival Planning card, Codex milestone or recipe book that unlocks the recipe. On a Winter save, a recipe sold in Furniture Planning shows its price in Survival Points and what Furniture Planning wants first.[/*]
[*][b]Furniture[/b]: where its package is sold or found, and the workbench recipe that makes it.[/*]
[*][b]Decor[/b]: where the wallpaper or flooring comes from, and the workbench recipe that makes it.[/*]
[*][b]Bartending[/b]: what goes in at the Bar Counter and how many of each, and how to serve the drink.[/*]
[/list]

Checklist adds nothing to your save and does not edit game files. You can remove it at any time.

Works in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.

[size=5]Known issues[/size]
[list]
[*]The Codex search box still finds unlocked entries only. Use the Locked filter next to it to see what is missing.[/*]
[*]An event is named, but the list does not say when the event happens or which character gets it.[/*]
[*]Places are listed for every character together. A few items sit only in one character's containers.[/*]
[*]A few workbench recipes, such as robot parts, show their materials and nothing else, because the game's data does not say what unlocks them.[/*]
[*]A place is listed even if the item is rare there. The list does not show odds.[/*]
[*]A recipe book is named, but the list does not say where to find the book.[/*]
[/list]

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.3.25706. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 or newer. Checklist does not load without it.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/94]Field Guide[/url] 0.3.0 or newer. The list of how to get an entry then ends with an Open in Field Guide link to its page.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you change the settings in game on its Mods screen, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way: download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\Checklist.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]Checklist.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
All three settings are on from the start. Turn any of them off in game on the Mod Manager's Mods screen, where they take effect at once, or edit [font=Courier New]BepInEx\config\com.dev.survivallog.checklist.cfg[/font] while the game is closed. [font=Courier New]ShowLockedNames[/font] shows names, [font=Courier New]ShowLockedIcons[/font] shows icons, and [font=Courier New]ShowHowToGet[/font] adds the list.

[size=5]Feedback[/size]
Found a bug, have an idea, or a line in the list is wrong? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font] and [font=Courier New]BepInEx\checklist.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-Checklist]github.com/AnExiledDev/SurvivalLog-Checklist[/url]

[line]
[size=5]简体中文[/size]

生存图鉴里，未解锁的条目只显示「???」、一个黑色剪影，和整个分类共用的一句提示。Checklist 把剩下的补上：这个条目是什么，以及怎么获得它。

装上以后三项功能都是开启的。不想要哪一项，就在它的设置里（Codex 分组）关掉。

[size=5]主要功能[/size]
[list]
[*][b]名字代替「???」[/b]：每个未解锁的条目都显示真正的名字，格子里和右边的面板里都一样。[/*]
[*][b]图标代替剪影[/b]：每个未解锁的条目都显示真正的图标。未解锁的图标是灰色偏暗的，方便和已经有的区分。[/*]
[*][b]获取方式[/b]：点击未解锁的条目，游戏提示下面会列出怎么获得它。装有 Field Guide 0.3.0 或更新版本时，列表最后会多一个「在野外指南中打开」链接。[/*]
[*][b]覆盖八个分类[/b]：食物、菜肴、植物、猎物、制造、家具、装修和调酒。[/*]
[*][b]直接读取你的游戏[/b]：列表是游戏运行时从游戏数据里整理出来的，所以和你玩的版本一致。[/*]
[*][b]只留你想要的[/b]：每项功能都有自己的设置。改动立即生效，全部关掉后图鉴会恢复原样。[/*]
[/list]

[size=5]列表里写什么[/size]
[list]
[*][b]食物[/b]：灾前出售它的商店，能在容器里或地上找到它的地点，交易它的营地、手机联系人和陌生人，奖励它的事件和尸潮，救助平台委托，可以收获它的植物，以及可以切开得到它的食物。[/*]
[*][b]菜肴[/b]：最多三个配方的食材，需要的烹饪熟练度等级，以及解锁配方的生存规划卡、图鉴里程碑或配方书。[/*]
[*][b]植物[/b]：用哪种种子种植，以及种子从哪里来。[/*]
[*][b]猎物[/b]：能抓到它的陷阱，以及能不能抓住跑来跑去的它。[/*]
[*][b]制造[/b]：材料、需要的熟练度等级，以及解锁配方的事件、生存规划卡、图鉴里程碑或配方书。在冬季存档里，在家具规划出售的配方会显示它要多少生存点，以及家具规划要你先满足什么。[/*]
[*][b]家具[/b]：它的包裹在哪里出售或能找到，以及制造它的工作台配方。[/*]
[*][b]装修[/b]：墙纸或地板从哪里来，以及制造它的工作台配方。[/*]
[*][b]调酒[/b]：在调酒台要加哪些材料、各加几份，以及饮用方式。[/*]
[/list]

Checklist 不会往存档里添加任何内容，也不会修改游戏文件，随时可以移除。

支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。

[size=5]已知问题[/size]
[list]
[*]图鉴的搜索框仍然只能搜到已解锁的条目。想看还缺什么，请用搜索框旁边的「未解锁」筛选。[/*]
[*]列表会写出事件的名字，但不会说明事件什么时候发生、哪个角色会遇到。[/*]
[*]地点是所有角色合在一起列出的。少数物品只放在某一个角色的容器里。[/*]
[*]少数工作台配方（比如机器人零件）只显示材料，因为游戏数据里没有写明它们怎么解锁。[/*]
[*]即使物品在某个地点很少见，这个地点也会列出来。列表不显示概率。[/*]
[*]列表会写出配方书的名字，但不写在哪里能找到这本书。[/*]
[/list]

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.3.25706。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 或更新版本。没有它，Checklist 不会加载。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/94]Field Guide[/url] 0.3.0 或更新版本。获取方式列表的最后会多一个「在野外指南中打开」链接，打开该条目的页面。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改这些设置，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit：下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\Checklist.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]Checklist.dll[/font]。

[size=5]配置[/size]
三项设置默认都是开启的。可以在游戏内 Mod Manager 的「模组」界面关掉任意一项，改动立即生效。也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.checklist.cfg[/font]。[font=Courier New]ShowLockedNames[/font] 显示名字，[font=Courier New]ShowLockedIcons[/font] 显示图标，[font=Courier New]ShowHowToGet[/font] 加上获取方式列表。

[size=5]反馈[/size]
发现 bug、有好点子，或者列表里哪一行写错了？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font] 和 [font=Courier New]BepInEx\checklist.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-Checklist]github.com/AnExiledDev/SurvivalLog-Checklist[/url]
