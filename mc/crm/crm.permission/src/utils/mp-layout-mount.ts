/*
 * mp-layout 外壳挂载辅助：
 * Vue CE(shadowRoot:false) 不会稳定投影默认插槽，需把业务根节点手动放进内容区。
 */
const CONTENT_SELECTOR = '.base-layout__content';
const WAIT_MS = 10000;

function pickContent(shell: HTMLElement): HTMLElement | null {
  return shell.querySelector(CONTENT_SELECTOR);
}

/** 等待 mp-layout 渲染出主内容区 */
export function waitMpLayoutContent(timeout = WAIT_MS): Promise<HTMLElement> {
  const shell = document.getElementById('mp-layout-shell');
  if (!shell) {
    return Promise.reject(new Error('[mp-layout] #mp-layout-shell not found'));
  }

  const existed = pickContent(shell);
  if (existed) return Promise.resolve(existed);

  return new Promise((resolve, reject) => {
    const timer = window.setTimeout(() => {
      observer.disconnect();
      reject(new Error('[mp-layout] .base-layout__content timeout'));
    }, timeout);

    const observer = new MutationObserver(() => {
      const el = pickContent(shell);
      if (!el) return;
      window.clearTimeout(timer);
      observer.disconnect();
      resolve(el);
    });

    observer.observe(shell, { childList: true, subtree: true });
  });
}

/** 确保 #app 位于 .base-layout__content 内，并返回该节点供 Vue mount */
export async function ensureAppMountEl(): Promise<HTMLElement> {
  const content = await waitMpLayoutContent();

  let appEl = document.getElementById('app');
  // CE 渲染可能把旧 #app 挤到 mp-layout 外面，统一回收到内容区
  if (!appEl) {
    appEl = document.createElement('div');
    appEl.id = 'app';
  }

  if (appEl.parentElement !== content) {
    content.appendChild(appEl);
  }

  return appEl;
}
