/*
 * mp-layout 事件对接（在 pinia 就绪后由 main.ts 引入）
 */
import { router } from '@/router';
import { useUserStoreWithOut } from '@s/modules/user';
import { MP_LAYOUT_ATTRS, syncMpLayoutAttrs } from './mp-layout-attrs';

const MENU_IDENTIFY = MP_LAYOUT_ATTRS.menuIdentify.replace(/\/$/, '');

function toRouterLocation(url: string) {
  const [rawPath = '', queryString] = url.split('?');
  let pathname = rawPath;

  try {
    if (/^https?:\/\//i.test(rawPath)) {
      pathname = new URL(rawPath).pathname;
    }
  } catch {
    // keep rawPath
  }

  let path = pathname;
  if (path.startsWith(MENU_IDENTIFY)) {
    path = path.slice(MENU_IDENTIFY.length) || '/';
  }
  if (!path.startsWith('/')) {
    path = `/${path}`;
  }

  const query = queryString
    ? Object.fromEntries(new URLSearchParams(queryString).entries())
    : {};

  return { path, query };
}

document.addEventListener('submenu-click', ((event: CustomEvent) => {
  const { url } = event.detail || {};
  if (!url || typeof url !== 'string') return;
  if (!url.includes(MENU_IDENTIFY)) return;

  const location = toRouterLocation(url);
  router.push(location).catch(err => {
    console.error('[mp-layout] 路由跳转失败:', err);
  });
}) as EventListener);

document.addEventListener('menu-loaded', ((event: CustomEvent) => {
  const { menuList } = event.detail || {};
  if (!menuList) return;

  try {
    const userStore = useUserStoreWithOut();
    userStore.setMenu({ menuList });
  } catch (err) {
    console.warn('[mp-layout] menu-loaded 时 store 未就绪:', err);
  }
}) as EventListener);

syncMpLayoutAttrs();
