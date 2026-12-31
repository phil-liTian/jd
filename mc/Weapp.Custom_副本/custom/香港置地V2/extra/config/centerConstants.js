/* 个人中心写死信息统一出口。
 * 规则同首页：组件内禁止内联 URL / 路径 / 文案常量，一律从这里 import。
 * 身份键映射 SERVICE_VISIBLE_BY_IDENTITY 已并入 homeConstants.js
 * （与 QUICK_ENTRY_ORDER / HOT_TABS / HOT_CONTENT_SCOPE 同类集中维护）。
 * 已删除的死代码（全走动态配置后不再需要）：
 *   - SERVICE_DEFS（会员服务兜底清单）
 *   - CENTER_TAB_BAR_DEFAULT（个人中心固底兜底，现复用首页 TAB_BAR_DEFAULT） */

import { getPageUrl } from '../extraUtils/extraUtils'

/* H5 路由拼装（与 homeConstants 同口径，goRoutePage 按 routeConfig 映射回小程序页）*/
const h5 = (pre, next) => getPageUrl([{ name: 'r', pre, next }]).rUrl

/* ───── 配置中心 ───── */
export const CENTER_PAGE_KEY = 'hklandcenterconfig'

export const CENTER_KEYS = {
  memberInfo: '香港置地-小程序-个人中心-会员信息组件',
  service: '香港置地-小程序-个人中心-会员服务组件',
}

/* ───── 个人中心专属路由 ─────
 * 仅保留有平台/定制 H5 rule 对应的路由常量；纯 TODO 或无 H5 rule 的入口
 * （login/account/invoice/favorite/lease）不在此列——它们由 B 端配置 link 决定，
 * 前端不提供默认值。 */
export const CENTER_ROUTES = {
  center: h5('user', 'center'), // 个人中心（定制 center_c，route 规则 /a/user/{mallId}/center 已替换指向）
  myCoupon: h5('coupon'), // 我的礼券（邻里礼遇券 + 积分换礼礼券）
  giftOrder: h5('gift', 'record'), // 我的礼遇（积分换礼订单）
  activityRecord: h5('hui', 'activity/SignUpRecord'), // 我的活动（参与记录）
  memberRight: h5('user', 'Right/Privilege'), // 会员权益（与首页快捷功能同一页）
  memberRaiders: h5('user', 'right/raiders'), // 升降级攻略（点击会员进度区进入）
  visitor: h5('custom', 'visitor/list'), // 我的访客（访客邀请记录列表）
  demand: h5('custom', 'cleaning/orders'), // 我的需求（清扫服务订单列表）
}

/* ───── 功能入口可见性 ─────
 * 与 userIdentity.js 的身份键配合：
 *   all       所有人可见（含未登录，点击时才判登录）
 *   office    仅办公身份（key = office / office_apartment）
 *   apartment 仅公寓身份（key = apartment / office_apartment）
 * 未登录 key = guest，office / apartment 两类入口一律不展示。 */
export const SERVICE_VISIBLE = {
  ALL: 'all',
  OFFICE: 'office',
  APARTMENT: 'apartment',
}

/* ───── 个人中心文案（会员进度展示规则）───── */
export const CENTER_TEXTS = {
  serviceTitle: '我的会员服务',
  // {amount}/{level} 由组件按接口数值与卡级名替换；
  // 升级规则在「会员规则」处配置，本组件不提供配置项
  consumedTip: '您本年度已消费了{amount}元',
  upgradeTip: '本年度再消费{amount}元即可升级至{level}',
  keepTip: '本年度再消费{amount}元即可保级当前等级',
  topKeepTip: '请继续尊享{level}会员权益',
  loginTip: '登录后查看会员权益',
  loginBtn: '立即登录',
}
