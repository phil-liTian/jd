/**
 * CDN公共资源动态加载器
 * 所有子站点共用，通过映射API统一拉取资源清单
 */
(function () {
  'use strict';

  var CONFIG = {
    CACHE_DURATION: 5 * 60 * 1000,
    MANIFEST_URL: (document.currentScript && document.currentScript.getAttribute('data-manifest')) ||
      window.CDN_MANIFEST_URL ||
      '/api/mpres/manifest'
  };

  window.__CDN_LOADER = window.__CDN_LOADER || {
    manifest: null,
    promise: null,
    applied: false
  };

  var STATE = window.__CDN_LOADER;

  function fetchManifest() {
    var now = Date.now();

    if (STATE.manifest && (now - STATE.manifest.timestamp < CONFIG.CACHE_DURATION)) {
      return Promise.resolve(STATE.manifest.data);
    }

    if (STATE.promise) {
      return STATE.promise;
    }

    STATE.promise = fetch(CONFIG.MANIFEST_URL, { cache: 'no-cache' })
      .then(function (res) {
        if (!res.ok) throw new Error('API响应异常: ' + res.status);
        return res.json();
      })
      .then(function (data) {
        STATE.manifest = { data: data, timestamp: Date.now() };
        STATE.promise = null;
        return data;
      })
      .catch(function (err) {
        STATE.promise = null;
        console.error('[CDN Loader] 获取资源映射失败:', err);
        throw err;
      });

    return STATE.promise;
  }

  function exists(selector) {
    return !!document.querySelector(selector);
  }

  function injectLink(href) {
    if (exists('link[rel="stylesheet"][href="' + href + '"]')) return;
    var link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = href;
    document.head.appendChild(link);
  }

  function injectScript(src, parent) {
    if (exists('script[src="' + src + '"]')) return;
    var script = document.createElement('script');
    script.src = src;
    script.async = false;
    parent.appendChild(script);
  }

  function applyResources(data) {
    if (STATE.applied) return;

    var resources = (data && data.data) || {};
    var styles = resources.styles || [];
    var headScripts = resources.headScripts || [];
    var bodyScripts = resources.bodyScripts || [];

    styles.forEach(injectLink);
    headScripts.forEach(function (src) {
      injectScript(src, document.head);
    });

    function injectBody() {
      bodyScripts.forEach(function (src) {
        injectScript(src, document.body);
      });
      STATE.applied = true;
    }

    if (document.body) {
      injectBody();
    } else {
      document.addEventListener('DOMContentLoaded', injectBody);
    }
  }

  fetchManifest()
    .then(applyResources)
    .catch(function () {
      console.warn('[CDN Loader] 公共资源加载失败，页面可能缺失部分功能');
    });
})();
