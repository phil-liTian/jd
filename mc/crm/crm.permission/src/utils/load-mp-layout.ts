/**
 * 加载 <mp-layout> Web Component。两条路径互斥，CDN 优先：
 *
 * - 配了 VITE_APP_CDN_MANIFEST_URL → 只拉清单注入，不读 VITE_APP_LAYOUT_SCRIPT
 * - 未配清单 → 才直连 VITE_APP_LAYOUT_SCRIPT（本地 base_component）
 */
export const DEFAULT_MP_LAYOUT_SCRIPT_URL =
  import.meta.env.VITE_APP_LAYOUT_SCRIPT ||
  (import.meta.env.DEV ? 'http://localhost:5173/index.js' : '');

export const DEFAULT_CDN_MANIFEST_URL =
  import.meta.env.VITE_APP_CDN_MANIFEST_URL || '';

const TAG = 'mp-layout';
const CACHE_DURATION = 5 * 60 * 1000;

type LoadMode =
  | { kind: 'cdn'; url: string }
  | { kind: 'script'; url: string };

type ManifestResources = {
  styles?: string[];
  headScripts?: string[];
  bodyScripts?: string[];
};

type ManifestPayload = {
  data?: ManifestResources;
};

let loading: Promise<void> | null = null;
let cachedManifest: { data: ManifestPayload; timestamp: number } | null = null;
let manifestInflight: Promise<ManifestPayload> | null = null;

function isMpLayoutDefined() {
  return typeof customElements !== 'undefined' && !!customElements.get(TAG);
}

function waitForMpLayout() {
  return customElements.whenDefined(TAG).then(() => undefined);
}

function hasStylesheet(href: string) {
  return Array.from(document.querySelectorAll('link[rel="stylesheet"]')).some(
    el => el.getAttribute('href') === href,
  );
}

function hasScript(src: string) {
  return Array.from(document.scripts).some(el => {
    const attr = el.getAttribute('src');
    return attr === src || el.src === src;
  });
}

function injectLink(href: string) {
  if (hasStylesheet(href)) return;
  const link = document.createElement('link');
  link.rel = 'stylesheet';
  link.href = href;
  document.head.appendChild(link);
}

function injectScript(
  src: string,
  parent: HTMLElement,
  extra?: { mpLayout?: boolean },
) {
  if (hasScript(src)) return Promise.resolve();

  return new Promise<void>((resolve, reject) => {
    const script = document.createElement('script');
    script.src = src;
    script.async = false;
    if (extra?.mpLayout) script.dataset.mpLayout = '1';
    script.onload = () => resolve();
    script.onerror = () => {
      reject(new Error('[mp-layout] 脚本加载失败: ' + src));
    };
    parent.appendChild(script);
  });
}

function injectScripts(urls: string[], parent: HTMLElement) {
  return urls.reduce(
    (chain, src) =>
      chain.then(() =>
        injectScript(src, parent).catch(err => {
          console.warn('[mp-layout] 清单脚本加载失败，已跳过:', src, err);
        }),
      ),
    Promise.resolve(),
  );
}

function fetchManifest(manifestUrl: string) {
  const now = Date.now();
  if (cachedManifest && now - cachedManifest.timestamp < CACHE_DURATION) {
    return Promise.resolve(cachedManifest.data);
  }
  if (manifestInflight) return manifestInflight;

  manifestInflight = fetch(manifestUrl, { cache: 'no-cache' })
    .then(res => {
      if (!res.ok) throw new Error('CDN 清单响应异常: ' + res.status);
      return res.json() as Promise<ManifestPayload>;
    })
    .then(data => {
      cachedManifest = { data, timestamp: Date.now() };
      manifestInflight = null;
      return data;
    })
    .catch(err => {
      manifestInflight = null;
      throw err;
    });

  return manifestInflight;
}

function applyCdnManifest(manifestUrl: string) {
  return fetchManifest(manifestUrl).then(payload => {
    const resources = payload.data || {};
    (resources.styles || []).forEach(injectLink);
    return injectScripts(resources.headScripts || [], document.head).then(() => {
      const bodyParent = document.body || document.head;
      return injectScripts(resources.bodyScripts || [], bodyParent);
    }).then(() => {
      if (!isMpLayoutDefined()) {
        throw new Error(
          '[mp-layout] CDN 清单已注入，但未注册 <mp-layout>。请在清单 headScripts/bodyScripts 中配置 layout 脚本: ' +
            manifestUrl,
        );
      }
    });
  });
}

function ensureMpLayoutScript(scriptUrl: string) {
  if (isMpLayoutDefined()) return Promise.resolve();

  const existing = document.querySelector('script[data-mp-layout="1"]');
  if (existing) {
    return waitForMpLayout();
  }

  return injectScript(scriptUrl, document.head, { mpLayout: true }).then(() =>
    waitForMpLayout(),
  );
}

/** 有清单走 CDN；否则走直连脚本。两者不同时生效。 */
function resolveMode(scriptUrlOrOptions?: string | LoadMpLayoutOptions): LoadMode {
  if (typeof scriptUrlOrOptions === 'string' && scriptUrlOrOptions) {
    return { kind: 'script', url: scriptUrlOrOptions };
  }

  const options =
    typeof scriptUrlOrOptions === 'object' && scriptUrlOrOptions
      ? scriptUrlOrOptions
      : {};

  const manifestUrl =
    options.manifestUrl != null ? options.manifestUrl : DEFAULT_CDN_MANIFEST_URL;
  if (manifestUrl) {
    return { kind: 'cdn', url: manifestUrl };
  }

  const scriptUrl = options.scriptUrl || DEFAULT_MP_LAYOUT_SCRIPT_URL;
  if (scriptUrl) {
    return { kind: 'script', url: scriptUrl };
  }

  throw new Error(
    '[mp-layout] 未配置加载源：请设置 VITE_APP_CDN_MANIFEST_URL，或（不走 CDN 时）设置 VITE_APP_LAYOUT_SCRIPT',
  );
}

export type LoadMpLayoutOptions = {
  manifestUrl?: string;
  scriptUrl?: string;
};

/**
 * 加载并等待 <mp-layout> 注册完成。
 * loadMpLayout() 按 env 二选一；传入字符串则强制直连该脚本。
 */
export function loadMpLayout(scriptUrlOrOptions?: string | LoadMpLayoutOptions) {
  if (isMpLayoutDefined()) return Promise.resolve();
  if (loading) return loading;

  loading = (async () => {
    const mode = resolveMode(scriptUrlOrOptions);
    if (mode.kind === 'cdn') {
      await applyCdnManifest(mode.url);
      return;
    }
    await ensureMpLayoutScript(mode.url);
  })().catch(err => {
    loading = null;
    throw err;
  });

  return loading;
}
