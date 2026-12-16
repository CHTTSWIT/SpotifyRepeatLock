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
    notify(lockOne ? "已开启：切换歌曲后保持单曲循环" : "已关闭：单曲循环锁定");
  }

  function toggleContext() {
    lockContext = !lockContext;
    saveSettings();
    applySettings();
    updateMenu();
    notify(lockContext ? "已开启：切换列表后保持列表循环" : "已关闭：列表循环锁定");
  }

  function registerMenu() {
    if (!window.Spicetify || !Spicetify.ContextMenu || !Spicetify.ContextMenu.SubMenu || !Spicetify.ContextMenu.Item) return;
    try {
      itemOne = new Spicetify.ContextMenu.Item("锁定单曲循环", toggleOne, function () { return true; }, "repeat-once");
      itemContext = new Spicetify.ContextMenu.Item("锁定列表循环", toggleContext, function () { return true; }, "repeat");
      updateMenu();
      var sub = new Spicetify.ContextMenu.SubMenu("循环模式锁定", [itemOne, itemContext], function () { return true; }, false, "locked");
      try { sub.leadingIcon = "locked"; } catch (e) { }
      sub.register();
    } catch (e2) { }
  }

  function start() {
    if (window.__spotifyRepeatLockStarted) return;
    window.__spotifyRepeatLockStarted = true;
    loadSettings();
    hookClick();
    hookEvents();
    registerMenu();
    evaluate();
    setInterval(evaluate, POLL_MS);
  }

  function wait() {
    if (playerReady()) { start(); return; }
    setTimeout(wait, 200);
  }

  wait();
})();