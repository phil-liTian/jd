/*
 * @Author: phil
 * @Date: 2026-07-24
 */
/**
 * useXhEditor
 *
 * 负责加载 jQuery（含兼容 shim）与 xhEditor 1.1.14 内核，并在给定 textarea 上初始化富文本编辑器。
 *
 * 关键点：
 * 1. xhEditor 内核是 IIFE (function($){...})(jQuery)，必须先有 window.jQuery 才能加载，
 *    且其内部通过 $('script[src*=xheditor]') 自动探测 editorRoot —— 因此用注入 <script src> 加载而非 ES import。
 * 2. 初始化时显式传入 editorRoot，覆盖自动探测，最稳健。
 * 3. loadCSS / upImgUrl / upMediaUrl 一律用 editorRoot 绝对路径（修正原 index.vue 相对当前路由的 bug）。
 * 4. upMediaUrl 通过 init option 覆盖内核默认的 !//res.mallcoo.net/...，无需改动 vendored js。
 * 5. 上传域名通过查询参数透传给 upload.html / upload2.html（其内部 getUrlParams 读取）。
 */
import { onUnmounted, ref, type Ref } from 'vue';
import { applyJqueryCompat, getJQuery } from './jquery-compat';
import {
  SOURCE_BASE,
  IMG_URL,
  UPLOAD_URL,
  getNoneUrl,
} from './env';

// 以 ?raw 方式引入 xhEditor 内核源码字符串。
// 运行时通过同步 eval 执行 IIFE（比异步 <script src> 注入更稳，无 onload 时序问题），
// 与经过验证的 jsdom 集成测试路径一致。CSP 需允许 eval（xheditor 内部上传回调本就用 eval）。
import xheSource from './source/xheditor-1.1.14-zh-cn.js?raw';

export interface XhEditorOptions {
  /** 工具栏布局，默认 skin1（与原 index.vue 一致） */
  tools?: string;
  /** 皮肤，默认 default */
  skin?: string;
  /** 编辑器高度（px），默认 300 */
  height?: number;
  /** 粘贴模式：0 不清理 / 1 仅清理 Word / 2 清理所有 HTML（默认 2） */
  cleanPaste?: number;
  /** 编辑区加载的额外 CSS（相对 editorRoot） */
  loadCSS?: string;
  /** 自定义图片上传 iframe 页 URL（带 `!` 前缀表示 iframe 模态） */
  upImgUrl?: string;
  /** 自定义视频上传 iframe 页 URL */
  upMediaUrl?: string;
  /** 允许上传的图片扩展名 */
  upImgExt?: string;
  /** 上传成功回调 */
  onUpload?: (urls: string[]) => void;
}

/** 组合式返回值 */
export interface UseXhEditorReturn {
  /** 当前 xheditor 实例 */
  editor: Ref<any>;
  /** 初始化编辑器 */
  init: (textareaEl: HTMLTextAreaElement, opts?: XhEditorOptions) => Promise<void>;
  /** 取源码 HTML */
  getHtml: () => string;
  /** 设置源码 HTML */
  setHtml: (html: string) => void;
  /** 卸载编辑器 */
  destroy: () => void;
}

/** xheditor.js 全局加载（仅一次），返回 Promise */
let xheditorLoadPromise: Promise<void> | null = null;

function loadXhEditorScript(): Promise<void> {
  if (xheditorLoadPromise) return xheditorLoadPromise;

  xheditorLoadPromise = new Promise<void>((resolve, reject) => {
    // 1. 先确保 jQuery + 兼容 shim 就绪（xheditor IIFE 依赖全局 jQuery 与 $.browser/$.trim 等）
    applyJqueryCompat();
    const $ = getJQuery();

    // 若 xheditor 已加载则直接返回
    if (($ as any).fn?.xheditor) {
      resolve();
      return;
    }

    // 2. 同步执行 IIFE 源码（window.eval = 全局作用域 eval），保证 $.fn.xheditor 立即注册，
    //    无异步 onload 时序问题。editorRoot 由 init option 显式传入，不依赖 script src 探测。
    try {
      // 中和 xheditor line 196 的 `_win.setInterval = null` hack（针对 jQuery 1.3 的 iframe 兼容补丁）。
      // 现代 jQuery 的 ready 轮询会用到 setInterval，该 hack 把 iframe window 的 setInterval 置空，
      // 会导致 `setInterval is not a function`。此处改为保留原值（no-op），消除该隐患。
      let safeSource = xheSource.replace(
        '_win.setInterval = null',
        '_win.setInterval = _win.setInterval',
      );
      // 修复工具栏分组/分隔标记的自闭合写法：
      // xheditor 用 `<span class="xheGStart"/>` `<span class="xheGEnd"/>` `<span class="xheSeparator"/>`（自闭合），
      // 但 span 不是 void 元素，HTML5/jQuery4 解析器不认 `/>` 自闭合，会把它当成未闭合开标签，
      // 把后续所有按钮吞成它的子元素——而 xheGStart/xheGEnd 是 display:none（ui.css），
      // 导致整条工具栏不可见。老 jQuery 解析器会自动补闭合，jQuery 4 严格按 HTML5 规范不补。
      // 这里把自闭合改为显式开闭标签，让按钮回到分组标记的兄弟节点位置。
      safeSource = safeSource
        .replace(/<span class="xheGStart"\s*\/>/g, '<span class="xheGStart"></span>')
        .replace(/<span class="xheGEnd"\s*\/>/g, '<span class="xheGEnd"></span>')
        .replace(/<span class="xheSeparator"\s*\/>/g, '<span class="xheSeparator"></span>');
      // 修复事件快捷 .load(handler)：jQuery 3.0 起移除了 .load/.unload/.error 事件快捷，
      // 只保留 AJAX 版 .load(url,...)。xheeditor 的 jIframe.load(fn) / jIO.load(fn) 是事件用法，
      // 在 jQuery 4 下会被当 AJAX 调用、把函数当 url，触发 `url.indexOf is not a function`。
      // 改写为 .on('load', fn)。
      safeSource = safeSource
        .replace(/\.load\(\s*function/g, ".on('load', function")
        .replace(/\.load\(\s*_this\.onLoad\)/g, ".on('load', _this.onLoad)");
      // window.eval 在全局作用域执行；IIFE 内 (function($){...})(jQuery) 读取全局 window.jQuery。
      // 浏览器中 window === globalThis，故 window.jQuery 即裸标识符 jQuery。
      window.eval(safeSource);
    } catch (e) {
      console.error('[jd-richText] xheditor 源码执行失败：', e);
      reject(e);
      return;
    }

    if (($ as any).fn?.xheditor) {
      resolve();
    } else {
      console.error(
        '[jd-richText] xheditor 执行后 $.fn.xheditor 仍缺失。检查 jQuery 是否已挂到 window.jQuery。',
      );
      reject(new Error('[jd-richText] xheditor 执行后 $.fn.xheditor 缺失'));
    }
  });

  return xheditorLoadPromise;
}

/** 拼接图片上传 iframe URL（透传 env 域名给 upload.html） */
function buildUpImgUrl(): string {
  const params = new URLSearchParams({
    upDomain: UPLOAD_URL,
    imgDomain: IMG_URL,
    noneUrl: getNoneUrl(),
  });
  // `!` 前缀：xheditor 以 iframe 模态方式打开自定义上传页
  return `!${SOURCE_BASE}upload.html?${params.toString()}`;
}

/** 拼接视频上传 iframe URL（透传 env 域名给 upload2.html） */
function buildUpMediaUrl(): string {
  const params = new URLSearchParams({
    upDomain: UPLOAD_URL,
    noneUrl: getNoneUrl(),
  });
  return `!${SOURCE_BASE}upload2.html?${params.toString()}`;
}

export function useXhEditor(): UseXhEditorReturn {
  const editor = ref<any>(null);
  let textareaEl: HTMLTextAreaElement | null = null;

  const init = async (
    el: HTMLTextAreaElement,
    opts: XhEditorOptions = {},
  ): Promise<void> => {
    textareaEl = el;
    await loadXhEditorScript();

    const $ = getJQuery();
    const editorRoot = SOURCE_BASE;
    const height = opts.height ?? 300;

    const instance = ($(el) as any).xheditor({
      // 显式 editorRoot，覆盖内核自动探测（line 123），最稳健
      editorRoot,
      skin: opts.skin ?? 'default',
      tools: opts.tools ?? 'skin1',
      // editorRoot 绝对路径，修正原 './source/..' 相对路由 bug
      loadCSS: opts.loadCSS ?? `${editorRoot}xheditorResetSet.css`,
      // `!` 前缀 → iframe 模态上传；域名由 env 透传给上传页
      upImgUrl: opts.upImgUrl ?? buildUpImgUrl(),
      upImgExt: opts.upImgExt ?? 'jpg,jpeg,gif,png',
      // 覆盖内核默认的 !//res.mallcoo.net/...（line 2202）
      upMediaUrl: opts.upMediaUrl ?? buildUpMediaUrl(),
      cleanPaste: opts.cleanPaste ?? 2,
      inlineScript: false,
      internalScript: false,
      linkTag: false,
      height: `${height}px`,
      onPaste: function (res: string) {
        // 粘贴时过滤图片（与原 index.vue 一致）
        return res.replace(/<img.*?(?:>|\/>)/gi, '');
      },
      onUpload: opts.onUpload,
      afterSetSource: function () {
        this.updateElement();
      },
    });

    editor.value = instance;
  };

  const getHtml = (): string => {
    if (!textareaEl) return '';
    const inst = (textareaEl as any).xheditor;
    if (inst && typeof inst.getSource === 'function') {
      return inst.getSource();
    }
    // 兜底：直接取 textarea 值
    return textareaEl.value || '';
  };

  const setHtml = (html: string): void => {
    if (!textareaEl) return;
    const inst = (textareaEl as any).xheditor;
    if (inst && typeof inst.setSource === 'function') {
      inst.setSource(html);
    } else {
      textareaEl.value = html;
    }
  };

  const destroy = (): void => {
    if (!textareaEl) return;
    try {
      const $ = getJQuery();
      ($(textareaEl) as any).xheditor(false);
    } catch (e) {
      // 忽略卸载异常
    }
    editor.value = null;
    textareaEl = null;
  };

  onUnmounted(() => {
    destroy();
  });

  return { editor, init, getHtml, setHtml, destroy };
}
