// Just enough of the root document and the game's Codex page for page.js to run in Jint: elements that report their
// changes to mutation observers, a Codex that redraws from its state the way the game's Vue page does, and intervals
// and animation frames the tests run by hand. Observers are called only by flush(), the way a browser calls them
// before it paints. Test code only; nothing here ships.
var window = this;
var intervals = [];
var frameCallbacks = [];
var observers = [];
var pending = [];
var posted = [];

window.vuplex = { postMessage: function (message) { posted.push(String(message)); } };
window.getComputedStyle = function (el) { return { display: el.style.display === 'none' ? 'none' : 'block', visibility: 'visible' }; };

function setInterval(callback) {
  intervals.push(callback);

  return intervals.length;
}

function setTimeout(callback) {
  return 0;
}

function clearTimeout() {}

// One round of every page check, as the intervals would run it.
function tick() {
  intervals.forEach(function (callback) { callback(); });
}

function requestAnimationFrame(callback) {
  frameCallbacks.push(callback);

  return frameCallbacks.length;
}

// One animation frame: the callbacks asked for before it, then the observers.
function nextFrame() {
  var due = frameCallbacks;

  frameCallbacks = [];
  due.forEach(function (callback) { callback(); });
  flush();
}

// The browser tells the observers, then draws the next frame.
function settle() {
  flush();
  nextFrame();
}

function MutationObserver(callback) {
  this.callback = callback;
  this.targets = [];
  this.records = [];
}

MutationObserver.prototype.observe = function (target, options) {
  this.targets.push({ node: target, options: options });

  if (observers.indexOf(this) < 0) observers.push(this);
};

MutationObserver.prototype.disconnect = function () {
  this.targets = [];
};

// What the observer has not been told yet, which it then never is.
MutationObserver.prototype.takeRecords = function () {
  var self = this;
  var records = this.records;

  this.records = [];
  pending = pending.filter(function (observer) { return observer !== self; });

  return records;
};

// Shows or hides a frame the way the game does, by its style, and lets the page react.
function show(frame, isShown) {
  frame.style.display = isShown ? '' : 'none';
  report({ type: 'attributes', target: frame, attributeName: 'style' });
  settle();
}

function isInside(node, ancestor) {
  for (var at = node; at; at = at.parentNode) {
    if (at === ancestor) return true;
  }

  return false;
}

function report(record) {
  observers.forEach(function (observer) {
    var hears = observer.targets.some(function (t) {
      if (record.type === 'attributes' && !t.options.attributes) return false;
      if (record.type === 'childList' && !t.options.childList) return false;
      if (record.type === 'attributes' && t.options.attributeFilter && t.options.attributeFilter.indexOf(record.attributeName) < 0) return false;

      return t.node === record.target || (t.options.subtree && isInside(record.target, t.node));
    });

    if (!hears) return;

    observer.records.push(record);

    if (pending.indexOf(observer) < 0) pending.push(observer);
  });
}

// Calls the observers with what changed, again while they change things, as a browser does before it paints. An
// observer that keeps waking itself fails the test instead of hanging it.
function flush() {
  for (var round = 0; pending.length > 0; round++) {
    if (round > 50) throw new Error('an observer keeps waking itself');

    var due = pending;

    pending = [];
    due.forEach(function (observer) {
      var records = observer.records;

      observer.records = [];
      observer.callback(records);
    });
  }
}

function Element(doc, tag) {
  var self = this;

  this.ownerDocument = doc;
  this.tagName = String(tag).toUpperCase();
  this.nodeType = 1;
  this.id = '';
  this.classes = [];
  this.children = [];
  this.parentNode = null;
  this.text = '';
  this.style = { display: '' };
  this.attributes = {};
  this.listeners = {};
  this.classList = {
    contains: function (name) { return self.classes.indexOf(name) >= 0; },
    add: function (name) { if (self.classes.indexOf(name) < 0) { self.classes.push(name); classChanged(self); } },
    remove: function (name) { if (self.classes.indexOf(name) >= 0) { self.classes = self.classes.filter(function (c) { return c !== name; }); classChanged(self); } },
    toggle: function (name, on) { if (on) this.add(name); else this.remove(name); }
  };
}

// A class written with the value it already has still counts as a change, as it does in a browser.
function classChanged(el) {
  report({ type: 'attributes', target: el, attributeName: 'class', addedNodes: [] });
}

Object.defineProperty(Element.prototype, 'className', {
  get: function () { return this.classes.join(' '); },
  set: function (value) { this.classes = String(value).split(' ').filter(function (c) { return c !== ''; }); classChanged(this); }
});

Object.defineProperty(Element.prototype, 'textContent', {
  get: function () { return this.text + this.children.map(function (c) { return c.textContent; }).join(''); },
  set: function (value) { this.children.slice().forEach(function (c) { this.removeChild(c); }, this); this.text = value == null ? '' : String(value); }
});

Object.defineProperty(Element.prototype, 'isConnected', {
  get: function () { return isInside(this, this.ownerDocument); }
});

Element.prototype.getAttribute = function (name) { return name in this.attributes ? this.attributes[name] : null; };
Element.prototype.hasAttribute = function (name) { return name in this.attributes; };
Element.prototype.addEventListener = function (type, callback) { (this.listeners[type] = this.listeners[type] || []).push(callback); };

Element.prototype.setAttribute = function (name, value) {
  this.attributes[name] = String(value);
  report({ type: 'attributes', target: this, attributeName: name, addedNodes: [] });
};

Element.prototype.removeChild = function (child) {
  this.children = this.children.filter(function (c) { return c !== child; });
  child.parentNode = null;
  report({ type: 'childList', target: this, addedNodes: [] });

  return child;
};

Element.prototype.remove = function () {
  if (this.parentNode) this.parentNode.removeChild(this);
};

Element.prototype.appendChild = function (child) {
  if (child.parentNode) child.parentNode.removeChild(child);

  child.parentNode = this;
  this.children.push(child);
  report({ type: 'childList', target: this, addedNodes: [child] });

  return child;
};

Element.prototype.all = function () {
  var found = [];

  this.children.forEach(function (child) {
    found.push(child);
    found = found.concat(child.all());
  });

  return found;
};

Element.prototype.getElementsByTagName = function (tag) {
  return this.all().filter(function (el) { return el.tagName === tag.toUpperCase(); });
};

Element.prototype.querySelectorAll = function (selector) {
  return this.all().filter(function (el) { return matches(el, selector); });
};

Element.prototype.querySelector = function (selector) { return this.querySelectorAll(selector)[0] || null; };

// Only the selectors the page uses: one or more classes on one element, an id, an attribute, a tag, or a list of those.
function matches(el, selector) {
  if (selector.indexOf(',') >= 0) return selector.split(',').some(function (one) { return matches(el, one); });
  if (selector.charAt(0) === '.') return selector.substring(1).split('.').every(function (name) { return el.classList.contains(name); });
  if (selector.charAt(0) === '#') return el.id === selector.substring(1);
  if (selector.charAt(0) === '[') return el.hasAttribute(selector.slice(1, -1));

  return el.tagName === selector.toUpperCase();
}

Element.prototype.closest = function (selector) {
  for (var at = this; at && at.nodeType === 1; at = at.parentNode) {
    if (matches(at, selector)) return at;
  }

  return null;
};

// The station is drawn from html. Text goes on its element and only elements are children, so firstChild and
// nextSibling walk the elements.
var VOID_TAGS = { IMG: true, INPUT: true, BR: true };

Object.defineProperty(Element.prototype, 'innerHTML', {
  get: function () { return this.html || ''; },
  set: function (value) {
    this.children.slice().forEach(function (c) { this.removeChild(c); }, this);
    this.text = '';
    this.html = String(value);

    var open = [this];
    var token = /<(\/?)([a-zA-Z][a-zA-Z0-9]*)([^>]*)>|([^<]+)/g;
    var found;

    while ((found = token.exec(this.html))) {
      var parent = open[open.length - 1];

      if (found[4] !== undefined) {
        parent.text += found[4];
      } else if (found[1]) {
        if (open.length > 1) open.pop();
      } else {
        var el = this.ownerDocument.createElement(found[2]);
        var attr = /([^\s=\/]+)(?:="([^"]*)")?/g;
        var pair;

        while ((pair = attr.exec(found[3]))) {
          var name = pair[1];
          var val = pair[2] === undefined ? '' : pair[2];

          if (name === 'class') el.className = val;
          else if (name === 'id') el.id = val;
          else el.attributes[name] = val;
        }

        parent.appendChild(el);

        if (!VOID_TAGS[el.tagName]) open.push(el);
      }
    }
  }
});

['firstChild', 'firstElementChild'].forEach(function (name) {
  Object.defineProperty(Element.prototype, name, { get: function () { return this.children[0] || null; } });
});

Object.defineProperty(Element.prototype, 'lastElementChild', { get: function () { return this.children[this.children.length - 1] || null; } });

['nextSibling', 'nextElementSibling'].forEach(function (name) {
  Object.defineProperty(Element.prototype, name, {
    get: function () {
      var list = this.parentNode && this.parentNode.children;
      var at = list ? list.indexOf(this) : -1;

      return at >= 0 ? list[at + 1] || null : null;
    }
  });
});

Element.prototype.insertBefore = function (child, before) {
  if (!before) return this.appendChild(child);
  if (child.parentNode) child.parentNode.removeChild(child);

  child.parentNode = this;
  this.children.splice(this.children.indexOf(before), 0, child);
  report({ type: 'childList', target: this, addedNodes: [child] });

  return child;
};

// The box on screen: the size a test gives an element in its own px, times the zoom on it and its parents.
Element.prototype.getBoundingClientRect = function () {
  var zoom = 1;

  for (var at = this; at && at.nodeType === 1; at = at.parentNode) zoom *= Number(at.style.zoom) || 1;

  return { left: 0, top: 0, width: (this.offsetWidth || 0) * zoom, height: (this.offsetHeight || 0) * zoom };
};

function makeDocument(href) {
  var doc = { nodeType: 9, parentNode: null };

  doc.defaultView = { location: { href: href }, MutationObserver: MutationObserver, requestAnimationFrame: requestAnimationFrame };
  doc.createElement = function (tag) { return new Element(doc, tag); };
  doc.createElementNS = function (ns, tag) { return new Element(doc, tag); };
  doc.documentElement = new Element(doc, 'html');
  doc.documentElement.parentNode = doc;
  doc.head = doc.documentElement.appendChild(new Element(doc, 'head'));
  doc.body = doc.documentElement.appendChild(new Element(doc, 'body'));
  doc.activeElement = doc.body;
  doc.addEventListener = function () {};
  doc.getElementById = function (id) {
    return doc.documentElement.all().filter(function (el) { return el.id === id; })[0] || null;
  };
  doc.querySelectorAll = function (selector) { return doc.documentElement.querySelectorAll(selector); };
  doc.querySelector = function (selector) { return doc.querySelectorAll(selector)[0] || null; };
  doc.getElementsByTagName = function (tag) { return doc.documentElement.getElementsByTagName(tag); };
  // Live, like the browser's: the list follows the page, and reading it is not a search of the document.
  doc.getElementsByClassName = function (name) {
    var live = {};
    var now = function () { return doc.documentElement.all().filter(function (el) { return el.classList.contains(name); }); };

    Object.defineProperty(live, 'length', { get: function () { return now().length; } });
    [0, 1, 2, 3].forEach(function (i) {
      Object.defineProperty(live, i, { get: function () { return now()[i] || undefined; } });
    });

    return live;
  };

  return doc;
}

var document = makeDocument('file:///WebUI/Root.html');
var container = document.body.appendChild(document.createElement('div'));
var CODEX_URL = 'file:///WebUI/UI/Codex/Codex.html';
// The hint on a locked entry, by category: Food, Dish, Plant and Bartend.
var HINTS = { 1: 'Eat food to obtain this entry', 2: 'Cook food to obtain this entry', 3: 'Plant seeds to obtain this entry', 9: 'Mix drinks to obtain this entry' };

// The Codex page in its frame, as the game has it: the Vue app's state on the mount point, and a draw() that brings
// the page in line with the state the way Vue's patch does. A cell is kept for as long as its entry is listed, and a
// text is written only when the text Vue wants differs from the one it wrote last, never because the page changed it.
// The game blanks the name of every locked entry before it sends the list (Reducer_Web_Codex.RefreshGrid).
function asGameSends(list) {
  return list.map(function (e) {
    var sent = {};

    for (var key in e) sent[key] = e[key];

    if (!sent.isUnlocked) sent.name = '';

    return sent;
  });
}

// The game sends the tabs it shows, each with its category (1 Food to 9 Bartend) and mod tabs with isMod, and leaves
// out a category with nothing in it, so currentTab is a place in that list. shown is that list, every category in
// order unless a test says otherwise; 'mod' is a mod's tab. The Codex opens on the first tab.
function openCodex(entries, shown) {
  shown = shown || [1, 2, 3, 4, 5, 6, 7, 8, 9];
  entries = asGameSends(entries);

  var frame = document.createElement('iframe');
  var doc = makeDocument(CODEX_URL);

  frame.contentDocument = doc;
  container.appendChild(frame);
  frame.src = CODEX_URL;

  var app = doc.body.appendChild(doc.createElement('div'));
  var root = app.appendChild(doc.createElement('div'));
  var grid = root.appendChild(doc.createElement('div'));
  var right = root.appendChild(doc.createElement('div'));
  var detail = right.appendChild(doc.createElement('div'));
  var tabs = shown.map(function (c) { return c === 'mod' ? { categoryId: 0, isMod: true } : { categoryId: c, isMod: false }; });
  var setup = { state: { tabs: tabs, currentTab: 0, entries: entries, selectedSourceId: 0 }, filteredEntries: entries.slice(), selectedEntry: null };
  var cells = {};
  var drawn = { kind: '', name: null, hint: null };

  app.id = 'app';
  app._vnode = { component: { setupState: setup } };
  root.className = 'codex-root';
  grid.className = 'grid';
  right.className = 'col-right';
  detail.className = 'detail-content';

  function add(parent, tag, className, text) {
    var el = parent.appendChild(doc.createElement(tag));

    el.className = className;

    if (text !== undefined) el.textContent = text;

    return el;
  }

  function drawGrid() {
    var listed = {};

    setup.filteredEntries.forEach(function (entry, at) {
      var cell = cells[entry.sourceId];
      var text = entry.isUnlocked ? entry.name : '???';

      listed[entry.sourceId] = true;

      if (!cell) {
        cell = cells[entry.sourceId] = doc.createElement('div');
        add(cell, 'div', 'entry-icon');
        add(cell, 'div', 'entry-name', text);
        cell.wrote = text;
      } else if (cell.wrote !== text) {
        cell.lastElementChild.textContent = text;
        cell.wrote = text;
      }

      var classes = 'entry ' + (entry.isUnlocked ? 'unlocked' : 'locked') + (entry.sourceId === setup.state.selectedSourceId ? ' selected' : '');

      if (cell.className !== classes) cell.className = classes;

      if (grid.children[at] !== cell) grid.insertBefore(cell, grid.children[at] || null);
    });

    Object.keys(cells).forEach(function (id) {
      if (listed[id]) return;

      cells[id].remove();
      delete cells[id];
    });
  }

  function drawDetail() {
    var entry = setup.selectedEntry;
    var kind = !entry ? 'none' : entry.isUnlocked ? 'unlocked' : 'locked';

    if (kind !== drawn.kind) {
      detail.children.slice().forEach(function (child) { child.remove(); });
      drawn = { kind: kind, name: null, hint: null };

      if (kind === 'locked') {
        add(detail, 'div', 'detail-icon-wrap locked');
        add(detail, 'div', 'detail-name locked', '???');
        add(detail, 'div', 'detail-sub', 'Locked');
        add(detail, 'div', 'detail-locked-hint');
      } else if (kind === 'unlocked') {
        add(detail, 'div', 'detail-icon-wrap');
        add(detail, 'div', 'detail-name');
        add(detail, 'div', 'detail-sub', 'Unlocked');
      }
    }

    if (kind === 'unlocked' && drawn.name !== entry.name) {
      detail.querySelector('.detail-name').textContent = entry.name;
      drawn.name = entry.name;
    }

    var hint = HINTS[setup.state.tabs[setup.state.currentTab].categoryId] || '';

    if (kind === 'locked' && drawn.hint !== hint) {
      detail.querySelector('.detail-locked-hint').textContent = hint;
      drawn.hint = hint;
    }
  }

  function draw() {
    setup.selectedEntry = setup.state.entries.filter(function (e) { return e.sourceId === setup.state.selectedSourceId; })[0] || null;
    drawGrid();
    drawDetail();
  }

  draw();

  return {
    frame: frame,
    doc: doc,
    root: root,
    grid: grid,
    detail: detail,
    setup: setup,
    draw: draw,
    // The player clicks an entry: the game selects it and redraws.
    select: function (id) { setup.state.selectedSourceId = id; draw(); },
    // The player opens a tab and the game sends its entries: new objects, a new list. tab is the category minus 1, or
    // 'mod' for a mod's tab.
    load: function (tab, list) { list = asGameSends(list); setup.state.currentTab = shown.indexOf(tab === 'mod' ? tab : tab + 1); setup.state.entries = list; setup.filteredEntries = list.slice(); setup.state.selectedSourceId = 0; draw(); },
    // The player types in the search box or picks a filter: a new list of the same entries.
    filter: function (keep) { setup.filteredEntries = setup.state.entries.filter(keep); draw(); },
    names: function () { return grid.children.map(function (cell) { return cell.lastElementChild.textContent; }).join('|'); },
    detailName: function () { var el = detail.querySelector('.detail-name'); return el ? el.textContent : ''; },
    block: function () { return detail.querySelector('.slck-howto'); },
    blockLines: function () { return detail.querySelectorAll('.slck-howto-line').map(function (el) { return el.textContent; }).join('|'); }
  };
}

function entry(id, name, isUnlocked) {
  return { sourceId: id, name: name, isUnlocked: !!isUnlocked, icon: '../../Res/x' + id + '.png' };
}

// The names the plugin sends with the Food tab's lines.
function foodNames() {
  return { '2101': 'Hardtack', '2102': 'Crackers', '2103': 'Rice' };
}

// Three entries, the middle one unlocked.
function foods() {
  return [entry(2101, 'Hardtack', false), entry(2102, 'Crackers', true), entry(2103, 'Rice', false)];
}

function ours() {
  return posted.filter(function (m) { return m.indexOf('slmod|checklist|') === 0; });
}

// Counts the searches the Codex page is asked for from now on, on the document or under any of its elements.
function countSearches(doc) {
  var searches = { count: 0 };

  ['querySelector', 'querySelectorAll', 'getElementById', 'getElementsByTagName'].forEach(function (name) {
    var search = doc[name];

    doc[name] = function (selector) {
      searches.count++;
      return search(selector);
    };

    var under = Element.prototype[name];

    if (!under) return;

    Element.prototype[name] = function (selector) {
      if (this.ownerDocument === doc) searches.count++;

      return under.call(this, selector);
    };
  });

  return searches;
}
