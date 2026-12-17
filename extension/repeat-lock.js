(function () {
  "use strict";
  var REPEAT_OFF = 0;
  var REPEAT_CONTEXT = 1;
  var REPEAT_ONE = 2;
  var TRACK_GUARD_MS = 2000;
  var NAV_GUARD_MS = 2000;
  var DROP_GRACE_MS = 5000;
  var USER_CLICK_MS = 1500;
  var POLL_MS = 200;
  var STORE_ONE = "repeat-lock.lockOne";
  var STORE_CTX = "repeat-lock.lockContext";
  var INSTALL_LANG = "__SRL_LANG__";
  var CONTROL_MENU_ENABLED = "__SRL_CONTROL_MENU__";
  var CONTROL_ICONS_ENABLED = "__SRL_CONTROL_ICONS__";
  var NATIVE_MENU_ENABLED = "__SRL_NATIVE_MENU__";
  var CUSTOM_CONFIG_B64 = "__SRL_CUSTOM_CONFIG_B64__";
  var CUSTOM_CONFIG_HASH = "__SRL_CUSTOM_HASH__";
  var STRINGS = {
    SZH: {
      menuTitle: "播放方式锁定",
      lockOne: "单曲循环",
      lockContext: "列表重复播放",
      onOne: "已开启：切换歌曲后保持单曲循环",
      offOne: "已关闭：单曲循环锁定",
      onContext: "已开启：切换列表后保持列表重复播放",
      offContext: "已关闭：列表重复播放锁定",
      controlTitle: "播放方式锁定",
      controlOne: "单曲循环",
      controlContext: "列表重复播放",
      controlSubLabel: "播放方式选项"
    },
    TZH: {
      menuTitle: "播放方式鎖定",
      lockOne: "單曲循環",
      lockContext: "列表重複播放",
      onOne: "已開啟：切換歌曲後保持單曲循環",
      offOne: "已關閉：單曲循環鎖定",
      onContext: "已開啟：切換清單後保持列表重複播放",
      offContext: "已關閉：列表重複播放鎖定",
      controlTitle: "播放方式鎖定",
      controlOne: "單曲循環",
      controlContext: "列表重複播放",
      controlSubLabel: "播放方式選項"
    },
    EN: {
      menuTitle: "Playback mode lock",
      lockOne: "Repeat one",
      lockContext: "Repeat list",
      onOne: "Enabled: keep repeat one after changing tracks",
      offOne: "Disabled: repeat one lock",
      onContext: "Enabled: keep repeat list after changing playlists",
      offContext: "Disabled: repeat list lock",
      controlTitle: "Playback mode lock",
      controlOne: "Repeat one",
      controlContext: "Repeat list",
      controlSubLabel: "Playback mode options"
    }
  };
  var LANG = resolveLang();
  var T = STRINGS[LANG] || STRINGS.SZH;
  var CUSTOM_MENU = decodeCustomConfig();
  var LABELS = {
    controlTitle: customLabel("controlTitle", T.controlTitle),
    controlOne: customLabel("controlOne", T.controlOne),
    controlContext: customLabel("controlContext", T.controlContext),
    nativeTitle: customLabel("nativeTitle", T.menuTitle),
    nativeOne: customLabel("nativeOne", T.lockOne),
    nativeContext: customLabel("nativeContext", T.lockContext)
  };
  var ICONS = {
    controlTitle: customIcon("controlTitleIcon", "locked"),
    controlOne: customIcon("controlOneIcon", "repeat-once"),
    controlContext: customIcon("controlContextIcon", "repeat"),
    nativeTitle: customIcon("nativeTitleIcon", "locked"),
    nativeOne: customIcon("nativeOneIcon", "repeat-once"),
    nativeContext: customIcon("nativeContextIcon", "repeat")
  };
  var CONTROL_MENU_ON = CONTROL_MENU_ENABLED !== "false";
  var CONTROL_ICONS_ON = CONTROL_ICONS_ENABLED === "true";
  var NATIVE_MENU_ON = NATIVE_MENU_ENABLED !== "false";
  var lockOne = true;
  var lockContext = false;
  var lockedMode = REPEAT_OFF;
  var initialized = false;
  var lastRepeat = null;
  var lastUri = null;
  var lastContext = null;
  var lastTrackChangeAt = 0;
  var lastNavClickAt = 0;
  var pendingDropAt = 0;
  var lastUserClickAt = 0;
  var enforceTimers = [];
  var itemOne = null;
  var itemContext = null;
  var bottomMenuEl = null;
  var bottomSubEl = null;
  var bottomRootRow = null;
  var bottomOneRow = null;
  var bottomContextRow = null;
  var bottomCheckOne = null;
  var bottomCheckContext = null;
  var bottomSubTimer = 0;
  var bottomStyleReady = false;

  function resolveLang() {
    var v = String(INSTALL_LANG || "").toUpperCase();
    if (v === "SZH" || v === "TZH" || v === "EN") return v;
    try {
      var loc = "";
      if (window.Spicetify && Spicetify.Locale && typeof Spicetify.Locale.getLocale === "function") loc = String(Spicetify.Locale.getLocale()).toLowerCase();
      if (loc.indexOf("zh-cn") === 0 || loc.indexOf("zh-hans") === 0 || loc.indexOf("zh-sg") === 0) return "SZH";
      if (loc.indexOf("zh") === 0) return "TZH";
    } catch (e) { }
    return "EN";
  }

  function decodeCustomConfig() {
    var b64 = String(CUSTOM_CONFIG_B64 || "");
    if (!b64 || b64.indexOf("__SRL_") === 0) return {};
    try {
      var bin = atob(b64);
      var bytes = new Uint8Array(bin.length);
      for (var i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
      var text = new TextDecoder("utf-8").decode(bytes);
      var parsed = JSON.parse(text);
      return parsed && typeof parsed === "object" ? parsed : {};
    } catch (e) {
      try {
        var fallback = JSON.parse(decodeURIComponent(escape(atob(b64))));
        return fallback && typeof fallback === "object" ? fallback : {};
      } catch (e2) {
        return {};
      }
    }
  }

  function customLabel(key, fallback) {
    var v = CUSTOM_MENU && CUSTOM_MENU[key];
    return typeof v === "string" && v.trim().length > 0 ? v : fallback;
  }

  function customIcon(key, fallback) {
    var v = CUSTOM_MENU && CUSTOM_MENU[key];
    return typeof v === "string" && v.length > 0 ? v : fallback;
  }

  function safeIcon(name, fallback) {
    if (typeof name === "string" && name && window.Spicetify && Spicetify.SVGIcons && Spicetify.SVGIcons[name]) return name;
    return fallback;
  }

  function playerReady() {
    return !!(window.Spicetify && Spicetify.Player && typeof Spicetify.Player.getRepeat === "function" && typeof Spicetify.Player.setRepeat === "function");
  }

  function readRepeat() {
    try {
      var r = Spicetify.Player.getRepeat();
      if (typeof r === "number") return r;
    } catch (e) { }
    try {
      var d = Spicetify.Player.data;
      if (d && typeof d.repeat === "number") return d.repeat;
    } catch (e2) { }
    return null;
  }

  function readUri() {
    try {
      var d = Spicetify.Player.data;
      if (d && d.item && d.item.uri) return d.item.uri;
    } catch (e) { }
    try {
      var o = Spicetify.Player.origin && Spicetify.Player.origin._state;
      if (o && o.item && o.item.uri) return o.item.uri;
    } catch (e2) { }
    return "";
  }

  function readContext() {
    try {
      var d = Spicetify.Player.data;
      if (d && d.context && d.context.uri) return d.context.uri;
    } catch (e) { }
    try {
      var o = Spicetify.Player.origin && Spicetify.Player.origin._state;
      if (o && o.context && o.context.uri) return o.context.uri;
    } catch (e2) { }
    return "";
  }

  function desiredFor(mode) {
    if (mode === REPEAT_ONE) return lockOne ? REPEAT_ONE : REPEAT_OFF;
    if (mode === REPEAT_CONTEXT) return lockContext ? REPEAT_CONTEXT : REPEAT_OFF;
    return REPEAT_OFF;
  }

  function loadSettings() {
    try {
      var a = Spicetify.LocalStorage.get(STORE_ONE);
      var b = Spicetify.LocalStorage.get(STORE_CTX);
      if (a === "0") lockOne = false;
      if (a === "1") lockOne = true;
      if (b === "0") lockContext = false;
      if (b === "1") lockContext = true;
    } catch (e) { }
  }

  function saveSettings() {
    try {
      Spicetify.LocalStorage.set(STORE_ONE, lockOne ? "1" : "0");
      Spicetify.LocalStorage.set(STORE_CTX, lockContext ? "1" : "0");
    } catch (e) { }
  }

  function clearEnforceTimers() {
    for (var i = 0; i < enforceTimers.length; i++) clearTimeout(enforceTimers[i]);
    enforceTimers = [];
  }

  function enforce() {
    if (lockedMode === REPEAT_OFF || !playerReady()) return;
    if (Date.now() - lastUserClickAt <= USER_CLICK_MS) return;
    if (readRepeat() !== lockedMode) {
      try { Spicetify.Player.setRepeat(lockedMode); } catch (e) { }
    }
  }

  function armEnforce() {
    clearEnforceTimers();
    enforce();
    var delays = [120, 350, 750, 1200, 2000];
    for (var i = 0; i < delays.length; i++) {
      (function (delay) {
        enforceTimers.push(setTimeout(function () {
          if (lockedMode !== REPEAT_OFF) enforce();
        }, delay));
      })(delays[i]);
    }
  }

  function onTrackChange(now) {
    lastTrackChangeAt = now;
    pendingDropAt = 0;
    if (lockedMode !== REPEAT_OFF && now - lastUserClickAt > USER_CLICK_MS) armEnforce();
  }

  function nearSwitch(now) {
    return now - lastTrackChangeAt <= TRACK_GUARD_MS || now - lastNavClickAt <= NAV_GUARD_MS;
  }

  function evaluate() {
    if (!playerReady()) return;
    var now = Date.now();
    var repeat = readRepeat();
    if (repeat === null) return;
    var uri = readUri();
    var ctx = readContext();
    if (!initialized) {
      initialized = true;
      lastUri = uri || "";
      lastContext = ctx || "";
      lastRepeat = repeat;
      lockedMode = desiredFor(repeat);
      return;
    }
    var switched = false;
    if (uri && uri !== lastUri) {
      lastUri = uri;
      switched = true;
    }
    if (ctx && ctx !== lastContext) {
      lastContext = ctx;
      switched = true;
    }
    if (switched) onTrackChange(now);
    if (repeat !== lastRepeat) {
      var prev = lastRepeat;
      var recentClick = now - lastUserClickAt <= USER_CLICK_MS;
      lastRepeat = repeat;
      lastUserClickAt = 0;
      if (repeat === REPEAT_OFF) {
        if (prev !== REPEAT_OFF) {
          if (recentClick || lockedMode === REPEAT_OFF) {
            lockedMode = REPEAT_OFF;
            pendingDropAt = 0;
            clearEnforceTimers();
          } else if (nearSwitch(now)) {
            pendingDropAt = 0;
            armEnforce();
          } else {
            pendingDropAt = now;
          }
        }
      } else {
        pendingDropAt = 0;
        lockedMode = desiredFor(repeat);
        clearEnforceTimers();
      }
    }
    if (pendingDropAt && now - pendingDropAt > DROP_GRACE_MS) {
      if (lockedMode !== REPEAT_OFF && nearSwitch(now) && now - lastUserClickAt > USER_CLICK_MS) {
        pendingDropAt = 0;
        armEnforce();
      } else {
        lockedMode = REPEAT_OFF;
        pendingDropAt = 0;
      }
    }
  }

  function hookClick() {
    try {
      document.addEventListener("click", function (e) {
        var t = e.target;
        if (!t || !t.closest) return;
        if (t.closest('[data-testid="control-button-repeat"]')) {
          lastUserClickAt = Date.now();
          setTimeout(function () { evaluate(); }, 80);
          setTimeout(function () { evaluate(); }, 320);
          return;
        }
        if (t.closest('[data-testid="control-button-skip-forward"], [data-testid="control-button-skip-back"]')) lastNavClickAt = Date.now();
      }, true);
    } catch (e) { }
  }

  function iconMarkup(name) {
    if (!window.Spicetify || !Spicetify.SVGIcons || !Spicetify.SVGIcons[name]) return "";
    return Spicetify.SVGIcons[name];
  }

  function makeIcon(name) {
    var svg = document.createElementNS("http://www.w3.org/2000/svg", "svg");
    svg.setAttribute("viewBox", "0 0 16 16");
    svg.setAttribute("aria-hidden", "true");
    svg.setAttribute("focusable", "false");
    svg.innerHTML = iconMarkup(name);
    return svg;
  }

  function ensureControlMenuStyle() {
    if (bottomStyleReady) return;
    bottomStyleReady = true;
    if (document.getElementById("repeat-lock-control-style")) return;
    var style = document.createElement("style");
    style.id = "repeat-lock-control-style";
    style.textContent = '#repeat-lock-control-menu,#repeat-lock-control-submenu{position:fixed;z-index:100000;box-sizing:border-box;background:var(--background-elevated-base,#1f1f1f);border-radius:8px;padding:8px;font-family:var(--encore-body-font-stack,"SpotifyMixUI","Helvetica Neue",Arial,"Microsoft YaHei",sans-serif);font-size:14px;font-weight:400;color:var(--text-base,#fff);letter-spacing:normal;overflow:auto;max-width:350px;}.srl-control-row{display:flex;align-items:center;gap:12px;box-sizing:border-box;height:32px;padding:8px 12px;border-radius:6px;color:var(--text-base,#fff);font-size:14px;font-weight:400;line-height:normal;cursor:pointer;white-space:nowrap;outline:none;user-select:none;}.srl-control-row:hover,.srl-control-row[aria-expanded="true"]{background:var(--background-elevated-highlight,#2a2a2a);}.srl-control-icon{display:flex;align-items:center;justify-content:center;flex:0 0 16px;width:16px;height:16px;}.srl-control-icon svg,.srl-control-chevron svg,.srl-control-check svg{display:block;width:16px;height:16px;fill:currentColor;}.srl-control-text{flex:1 1 auto;min-width:0;overflow:hidden;text-overflow:ellipsis;}.srl-control-chevron{display:flex;align-items:center;justify-content:center;flex:0 0 16px;width:16px;height:16px;color:var(--text-subdued,#b3b3b3);}.srl-control-check{display:flex;align-items:center;justify-content:center;flex:0 0 16px;width:16px;height:16px;color:var(--text-base,#fff);}';
    document.head.appendChild(style);
  }

  function createControlRow(text, kind, iconName) {
    var row = document.createElement("div");
    row.className = "srl-control-row";
    row.setAttribute("role", "menuitem");
    row.setAttribute("tabindex", "-1");
    if (CONTROL_ICONS_ON && iconName) {
      var leading = document.createElement("span");
      leading.className = "srl-control-icon";
      leading.appendChild(makeIcon(iconName));
      row.appendChild(leading);
    }
    var label = document.createElement("span");
    label.className = "srl-control-text";
    label.textContent = text;
    row.appendChild(label);
    if (kind === "submenu") {
      row.setAttribute("aria-haspopup", "menu");
      row.setAttribute("aria-expanded", "false");
      var chevron = document.createElement("span");
      chevron.className = "srl-control-chevron";
      chevron.appendChild(makeIcon("chevron-right"));
      row.appendChild(chevron);
    } else {
      var check = document.createElement("span");
      check.className = "srl-control-check";
      check.appendChild(makeIcon("check"));
      row.appendChild(check);
      if (kind === "one") bottomCheckOne = check;
      else bottomCheckContext = check;
    }
    return row;
  }

  function updateControlChecks() {
    if (bottomCheckOne) bottomCheckOne.style.visibility = lockOne ? "visible" : "hidden";
    if (bottomCheckContext) bottomCheckContext.style.visibility = lockContext ? "visible" : "hidden";
    if (bottomOneRow) bottomOneRow.setAttribute("data-checked", lockOne ? "true" : "false");
    if (bottomContextRow) bottomContextRow.setAttribute("data-checked", lockContext ? "true" : "false");
  }

  function cancelBottomSubClose() {
    if (bottomSubTimer) {
      clearTimeout(bottomSubTimer);
      bottomSubTimer = 0;
    }
  }

  function closeBottomSubMenu() {
    cancelBottomSubClose();
    if (bottomSubEl) bottomSubEl.style.display = "none";
    if (bottomRootRow) bottomRootRow.setAttribute("aria-expanded", "false");
  }

  function scheduleBottomSubClose() {
    cancelBottomSubClose();
    bottomSubTimer = setTimeout(closeBottomSubMenu, 160);
  }

  function openBottomSubMenu() {
    if (!bottomSubEl || !bottomMenuEl || !bottomRootRow) return;
    cancelBottomSubClose();
    bottomSubEl.style.display = "block";
    bottomRootRow.setAttribute("aria-expanded", "true");
    var rootRect = bottomMenuEl.getBoundingClientRect();
    var subRect = bottomSubEl.getBoundingClientRect();
    var subW = Math.round(subRect.width) || 180;
    var subH = Math.round(subRect.height) || 80;
    var left = Math.round(rootRect.right + 3);
    if (left + subW > window.innerWidth - 8) left = Math.round(rootRect.left - subW - 3);
    if (left < 8) left = 8;
    var top = Math.round(rootRect.top + 12);
    if (top + subH > window.innerHeight - 8) top = Math.max(8, window.innerHeight - subH - 8);
    bottomSubEl.style.left = left + "px";
    bottomSubEl.style.top = top + "px";
  }

  function closeBottomMenu() {
    cancelBottomSubClose();
    if (bottomMenuEl && bottomMenuEl.parentNode) bottomMenuEl.parentNode.removeChild(bottomMenuEl);
    if (bottomSubEl && bottomSubEl.parentNode) bottomSubEl.parentNode.removeChild(bottomSubEl);
    bottomMenuEl = null;
    bottomSubEl = null;
    bottomRootRow = null;
    bottomOneRow = null;
    bottomContextRow = null;
    bottomCheckOne = null;
    bottomCheckContext = null;
  }

  function openBottomMenu(anchor) {
    closeBottomMenu();
    ensureControlMenuStyle();
    bottomMenuEl = document.createElement("div");
    bottomMenuEl.id = "repeat-lock-control-menu";
    bottomMenuEl.setAttribute("role", "menu");
    bottomMenuEl.setAttribute("aria-label", LABELS.controlTitle);
    bottomMenuEl.style.width = "max-content";
    bottomMenuEl.style.minWidth = "208px";
    bottomRootRow = createControlRow(LABELS.controlTitle, "submenu", safeIcon(ICONS.controlTitle, "locked"));
    bottomMenuEl.appendChild(bottomRootRow);
    bottomSubEl = document.createElement("div");
    bottomSubEl.id = "repeat-lock-control-submenu";
    bottomSubEl.setAttribute("role", "menu");
    bottomSubEl.setAttribute("aria-label", T.controlSubLabel);
    bottomSubEl.style.width = "max-content";
    bottomSubEl.style.minWidth = "180px";
    bottomSubEl.style.display = "none";
    bottomOneRow = createControlRow(LABELS.controlOne, "one", safeIcon(ICONS.controlOne, "repeat-once"));
    bottomContextRow = createControlRow(LABELS.controlContext, "context", safeIcon(ICONS.controlContext, "repeat"));
    bottomSubEl.appendChild(bottomOneRow);
    bottomSubEl.appendChild(bottomContextRow);
    document.body.appendChild(bottomMenuEl);
    document.body.appendChild(bottomSubEl);
    updateControlChecks();
    var rect = anchor.getBoundingClientRect();
    var menuRect = bottomMenuEl.getBoundingClientRect();
    var menuW = Math.round(menuRect.width) || 208;
    var menuH = Math.round(menuRect.height) || 48;
    var left = Math.round(rect.left + rect.width / 2 - menuW / 2);
    if (left < 8) left = 8;
    if (left + menuW > window.innerWidth - 8) left = window.innerWidth - menuW - 8;
    var top = Math.round(rect.top - menuH - 10);
    if (top < 8) top = Math.min(window.innerHeight - menuH - 8, Math.round(rect.bottom + 10));
    bottomMenuEl.style.left = left + "px";
    bottomMenuEl.style.top = top + "px";
    bottomRootRow.addEventListener("mouseenter", openBottomSubMenu);
    bottomRootRow.addEventListener("mouseleave", scheduleBottomSubClose);
    bottomRootRow.addEventListener("click", function (e) {
      e.preventDefault();
      e.stopPropagation();
      if (bottomSubEl && bottomSubEl.style.display === "block") closeBottomSubMenu();
      else openBottomSubMenu();
    });
    bottomSubEl.addEventListener("mouseenter", cancelBottomSubClose);
    bottomSubEl.addEventListener("mouseleave", scheduleBottomSubClose);
    bottomOneRow.addEventListener("click", function (e) {
      e.preventDefault();
      e.stopPropagation();
      closeBottomMenu();
      toggleOne();
    });
    bottomContextRow.addEventListener("click", function (e) {
      e.preventDefault();
      e.stopPropagation();
      closeBottomMenu();
      toggleContext();
    });
    bottomMenuEl.addEventListener("mouseleave", function () {
      if (bottomSubEl && bottomSubEl.style.display === "block") scheduleBottomSubClose();
    });
  }

  function hookControlMenu() {
    try {
      document.addEventListener("contextmenu", function (e) {
        var t = e.target;
        var anchor = t && t.closest ? t.closest('[data-testid="control-button-repeat"]') : null;
        if (anchor) {
          e.preventDefault();
          e.stopPropagation();
          openBottomMenu(anchor);
          return;
        }
        closeBottomMenu();
      }, true);
      document.addEventListener("mousedown", function (e) {
        if (!bottomMenuEl) return;
        var t = e.target;
        if (bottomMenuEl.contains(t) || (bottomSubEl && bottomSubEl.contains(t))) return;
        closeBottomMenu();
      }, true);
      document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" || e.key === "Esc") closeBottomMenu();
      }, true);
      window.addEventListener("resize", closeBottomMenu);
    } catch (e) { }
  }

  function hookEvents() {
    try {
      Spicetify.Player.addEventListener("songchange", function () { evaluate(); });
    } catch (e) { }
    try {
      var ev = Spicetify.Player.origin && Spicetify.Player.origin._events;
      if (ev && typeof ev.addListener === "function") ev.addListener("update", function () { evaluate(); });
    } catch (e2) { }
  }

  function notify(msg) {
    try {
      if (Spicetify.showNotification) Spicetify.showNotification(msg);
    } catch (e) { }
  }

  function updateMenu() {
    if (itemOne) itemOne.trailingIcon = lockOne ? "check" : undefined;
    if (itemContext) itemContext.trailingIcon = lockContext ? "check" : undefined;
    updateControlChecks();
  }

  function applySettings() {
    var r = readRepeat();
    if (r === null) return;
    pendingDropAt = 0;
    lastRepeat = r;
    lockedMode = desiredFor(r);
  }

  function toggleOne() {
    lockOne = !lockOne;
    saveSettings();
    applySettings();
    updateMenu();
    notify(lockOne ? T.onOne : T.offOne);
  }

  function toggleContext() {
    lockContext = !lockContext;
    saveSettings();
    applySettings();
    updateMenu();
    notify(lockContext ? T.onContext : T.offContext);
  }

  function registerMenu() {
    if (!window.Spicetify || !Spicetify.ContextMenu || !Spicetify.ContextMenu.SubMenu || !Spicetify.ContextMenu.Item) return;
    try {
      itemOne = new Spicetify.ContextMenu.Item(LABELS.nativeOne, toggleOne, function () { return true; }, safeIcon(ICONS.nativeOne, "repeat-once"));
      itemContext = new Spicetify.ContextMenu.Item(LABELS.nativeContext, toggleContext, function () { return true; }, safeIcon(ICONS.nativeContext, "repeat"));
      updateMenu();
      var nativeTitleIcon = safeIcon(ICONS.nativeTitle, "locked");
      var sub = new Spicetify.ContextMenu.SubMenu(LABELS.nativeTitle, [itemOne, itemContext], function () { return true; }, false, nativeTitleIcon);
      try { sub.leadingIcon = nativeTitleIcon; } catch (e) { }
      sub.register();
    } catch (e2) { }
  }

  function start() {
    if (window.__spotifyRepeatLockStarted) return;
    window.__spotifyRepeatLockStarted = true;
    loadSettings();
    hookClick();
    if (CONTROL_MENU_ON) hookControlMenu();
    hookEvents();
    if (NATIVE_MENU_ON) registerMenu();
    evaluate();
    setInterval(evaluate, POLL_MS);
  }

  function wait() {
    if (playerReady()) { start(); return; }
    setTimeout(wait, 200);
  }

  wait();
})();