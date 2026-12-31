/** mp-layout 外壳属性：app-id 固定 2000（一级菜单） */
export const MP_LAYOUT_ATTRS = {
  appId: '2000',
  siteId: '57',
  menuIdentify: '/a/permission/',
} as const;

export function getMpLayoutEl(): HTMLElement | null {
  return document.getElementById('mp-layout-shell');
}

/** 同步 mall 等上下文；app-id 始终为 2000 */
export function syncMpLayoutAttrs(partial?: {
  mallId?: string | number;
  shopId?: string | number;
  subGroupId?: string | number;
  siteId?: string | number;
}) {
  const el = getMpLayoutEl();
  if (!el) return;

  el.setAttribute('app-id', MP_LAYOUT_ATTRS.appId);
  el.setAttribute('site-id', String(partial?.siteId ?? MP_LAYOUT_ATTRS.siteId));
  el.setAttribute('menu-identify', MP_LAYOUT_ATTRS.menuIdentify);

  if (partial?.mallId !== undefined) {
    el.setAttribute('mall-id', String(partial.mallId || 0));
  }
  if (partial?.shopId !== undefined) {
    el.setAttribute('shop-id', String(partial.shopId || 0));
  }
  if (partial?.subGroupId !== undefined) {
    el.setAttribute('sub-group-id', String(partial.subGroupId || 0));
  }
}
