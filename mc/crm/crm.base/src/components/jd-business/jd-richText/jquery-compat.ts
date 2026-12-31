/*
 * @Author: phil
 * @Date: 2026-07-24
 */
/**
 * jQuery 兼容 shim
 *
 * xhEditor 1.1.14 基于 jQuery 1.4.x 开发，使用了若干已在现代 jQuery 中移除的 API：
 *  - $.browser（1.9 移除）：xheditor 读取 .msie / .mozilla / .safari / .opera / .version
 *  - $.nodeName（1.10 移除）：xheditor 多处调用 $.nodeName(el, 'TAGNAME')
 *  - $.trim（4.0 移除）：xheditor 在 init() 解析 tools 主题(line 115)与 url 规范化(line 2162)时调用，
 *    若缺失会抛 "$.trim is not a function" 导致编辑器初始化失败、工具栏不渲染
 *
 * 本项目使用 jQuery 4，上述 API 均不存在，故在此补齐，使 xheditor 能正常运行。
 * 注：.bind/.unbind/delegate/undelegate 虽 deprecated，但 jQuery 4 仍保留，无需 shim。
 */
import jQuery from 'jquery';

interface JQueryBrowser {
  msie: boolean;
  mozilla: boolean;
  safari: boolean;
  opera: boolean;
  version: number;
}

/** 基于 userAgent 解析 $.browser */
function detectBrowser(): JQueryBrowser {
  const ua = navigator.userAgent.toLowerCase();
  const browser: JQueryBrowser = {
    msie: false,
    mozilla: false,
    safari: false,
    opera: false,
    version: 0,
  };

  // opera / opr
  let m =
    ua.match(/(opera|opr)(?:\/|\s)([\d.]+)/) ||
    ua.match(/(firefox)(?:\/|[\s\/])([\d.]+)/) ||
    ua.match(/(edge)(?:\/|[\s\/])([\d.]+)/) ||
    ua.match(/(chrome)(?:\/|[\s\/])([\d.]+)/) ||
    ua.match(/(safari)(?:\/)([\d.]+)/) ||
    ua.match(/(msie|trident.*rv:)([\d.]+)/);

  if (m) {
    const map: Record<string, keyof JQueryBrowser> = {
      opera: 'opera',
      opr: 'opera',
      firefox: 'mozilla',
      edge: 'msie', // edge 旧版走 ie 分支
      chrome: 'safari', // chrome 也被旧 jQuery 视为 webkit/safari
      safari: 'safari',
      msie: 'msie',
    };
    const key = map[m[1]] || 'safari';
    (browser[key] as boolean) = true;
    browser.version = parseFloat(m[2]) || 0;
  } else {
    if (/gecko\/\d/i.test(ua)) browser.mozilla = true;
    if (/safari/i.test(ua) && !/chrome/i.test(ua)) browser.safari = true;
  }

  return browser;
}

/**
 * 应用 jQuery 兼容补丁：
 *  - 把 jQuery 挂到 window.$ / window.jQuery（xheditor 通过全局 jQuery 注入）
 *  - 补 $.nodeName
 *  - 补 $.browser
 * 必须在加载 xheditor.js 之前调用。
 */
export function applyJqueryCompat(): typeof jQuery {
  const w = window as unknown as { jQuery?: typeof jQuery; $?: typeof jQuery };

  if (!w.jQuery) {
    w.jQuery = jQuery;
    w.$ = jQuery;
  }
  const $ = w.jQuery as typeof jQuery & {
    browser?: JQueryBrowser;
    nodeName?: (el: unknown, name: string) => boolean;
    trim?: (str: string) => string;
    isFunction?: (obj: unknown) => boolean;
  };

  // $.nodeName — removed in jQuery 1.10+
  if (!$.nodeName) {
    $.nodeName = function (elem: unknown, name: string): boolean {
      const node = elem as { nodeName?: string } | null | undefined;
      return !!(
        node &&
        node.nodeName &&
        node.nodeName.toUpperCase() === name.toUpperCase()
      );
    };
  }

  // $.trim — removed in jQuery 4.0
  // xheditor.init() 用 $.trim(settings.tools) 取工具栏主题，缺失会导致初始化抛错、工具栏不渲染
  if (!$.trim) {
    $.trim = function (str: string): string {
      return str == null ? '' : String(str).replace(/^\s+|\s+$/g, '');
    };
  }

  // $.isFunction — removed in jQuery 4.0（用 typeof 判定函数）
  // xheditor checkShortcuts 用 $.isFunction(c) 判定快捷键回调
  if (!$.isFunction) {
    $.isFunction = function (obj: unknown): boolean {
      return typeof obj === 'function';
    };
  }

  // $.browser — removed in jQuery 1.9+
  if (!$.browser) {
    $.browser = detectBrowser();
  }

  return $;
}

/** 获取已挂载到 window 的 jQuery（若未挂载则补丁后挂载） */
export function getJQuery(): typeof jQuery {
  const w = window as unknown as { jQuery?: typeof jQuery };
  if (!w.jQuery) applyJqueryCompat();
  return w.jQuery!;
}
