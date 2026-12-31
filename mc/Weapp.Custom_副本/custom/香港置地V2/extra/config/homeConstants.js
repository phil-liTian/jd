/* 首页 + 个人中心写死信息统一出口（原 centerConstants.js 已并入）。
 * 规则：组件内禁止内联 URL / appId / 路径 / 文案常量，一律从这里 import。 */

/* ───── 配置中心 ───── */
import { getPageUrl } from '../extraUtils/extraUtils'

export const PAGE_KEY = 'hklandhomeconfig'

export const HOME_KEYS = {
  banner: '香港置地-小程序-首页-Banner组件',
  cardBanner: '香港置地-小程序-首页-卡片Banner组件',
  tabBar: '香港置地-小程序-首页-固底组件',
  userInfo: '香港置地-小程序-首页-用户信息组件',
  quickEntry: '香港置地-小程序-首页-快捷功能组件',
  hotContent: '香港置地-小程序-首页-近期热门组件',
  newStore: '香港置地-小程序-首页-新店推荐组件',
  westBund: '香港置地-小程序-首页-精彩西岸组件',
  explore: '香港置地-小程序-首页-探索更多组件',
  follow: '香港置地-小程序-首页-关注更多组件',
}

/* ───── H5 路由（统一走这里，禁止组件内写路径字面量）─────
 * 全部用 getPageUrl 拼成 mallcoo H5 URL（domain + a/pre/mallId/next），
 * goRoutePage 内部按 routeConfig 规则映射回小程序 path，与项目口径一致
 * （见 .joycode/memory/url.md）。组件 import 本模块发生在页面 render 阶段，
 * 晚于 app.onLaunch，getApp().globalData.domain / mallId 此时已就绪。 */
const h5 = (pre, next) => getPageUrl([{ name: 'r', pre, next }]).rUrl

export const ROUTES = {
  home: h5('home'),
  // 个人中心（定制 center_c，route 规则 /a/user/{mallId}/center 已替换指向）
  center: h5('user', 'center'),
  // 用户信息/编辑资料页（平台标准页，其他商场同口径：a/user/{mallId}/info）
  userInfo: h5('user', 'info'),
  // 平台路由表注释为「积分查询」，即积分明细列表（另有 point/listDetails 是单条明细详情）
  pointDetail: h5('user', 'point/list'),
  // 活动列表为promotion/list规则要求 query 带 t=1（t=2 是优惠列表），以下为活动分类首页地址
  activityList: h5('hui', 'promotion/index'),
  shopList: h5('home', 'shop/list'),
  shopDetail: h5('home', 'shop/detail'),
  westBundList: h5('home', 'westbund/list'),
  // 文章详情（内容管理 a/content/{mallId}/article/detail，平台 routeConfig 映射到 /views/article/classify_detail/index）
  articleDetail: h5('content', 'article/detail'),
  // 以下四个都是本项目待开发的定制页，平台无语义对应的现成页，不可拿平台页凑：
  // 身份认证页（办公/公寓身份认证入口，路由 rule: a/custom/{mallId}/officeIdentity/index）
  certification: h5('custom', 'officeIdentity/index'),
  // 办公项目简介页（newPackage/office/index，路由 rule: a/custom/{mallId}/office/index）
  officeIntro: h5('custom', 'office/index'),
  // 服务公寓项目页（newPackage/apartment/Index，路由 rule: a/custom/{mallId}/apartment/index）
  apartment: h5('custom', 'apartment/index'),
  map: h5('custom', 'yunjingMap'),
  // 服务首页（newPackage/service/index，路由 rule: a/custom/{mallId}/service，无二级路径故不走 h5('custom', 'Index') 惯例）
  service: h5('custom', 'service'),
}

/* ───── 精彩西岸固定 icon（figma 导出，非配置项）───── */
export const WEST_BUND_ICONS = {
  arrowMore: '82/ea/p6/3a-5cb8-4c79-acde-929a49f4b78f.png',
  btnCard: '8a/e7/p6/c9-32dc-4331-bc50-950daf94c1f6.png',
}

/* ───── 新店推荐固定 icon（figma 导出，非配置项）───── */
export const NEW_STORE_ICONS = {
  arrowMore: '88/ec/pc/f4-5db7-46fa-a145-2e3ef04c9807.png',
  btnCard: '83/e9/p6/18-1d76-40ab-9d58-6c3b40476d78.png',
}

/* ───── 探索更多固定 icon（figma 导出，非配置项）───── */
export const EXPLORE_ICONS = {
  btnCard: '83/e9/p6/18-1d76-40ab-9d58-6c3b40476d78.png',
}

/* ───── 关注更多固定 icon（figma 导出，非配置项）───── */
export const FOLLOW_ICONS = {
  account: '8d/fb/c4/54-d371-4602-8c10-d2296055bf3a.png',
  miniApp: '8c/fb/c5/17-56bd-4008-be02-d7cfb9dd5f15.png',
}

/* 关注公众号弹窗二维码（写死，非配置项） */
export const FOLLOW_QRCODE = 'https://i1.mallcoo.cn/sp_mall/8feezf82-2aca-4efd-8270-255dd4cf4d81.jpg'

/* ───── 关注更多（写死，非配置项）─────
 * list 每项：icon + title + subTitle + btnText + actionType
 * actionType=officialAccount：弹公众号二维码
 * actionType=miniProgram：跳转第三方小程序（appId + path）
 * actionType=link：点按钮跳 H5 链接（contentUrl）
 */
export const FOLLOW_LIST = [
  {
    icon: FOLLOW_ICONS.account,
    title: '西岸中環',
    subTitle: '官方公众号',
    btnText: '立即关注',
    actionType: 'officialAccount',
  },
  {
    icon: FOLLOW_ICONS.miniApp,
    title: '西岸中環汇',
    subTitle: '小程序',
    btnText: '立刻前往',
    actionType: 'miniProgram',
    appId: 'wx37e85965cc6f9d5c',
    path: 'pages/homeshzd/Homeshzd',
  },
]

/* ───── ICP 备案（写死，非配置项）───── */
export const ICP_TEXT = {
  icp: '沪ICP备786891373891号',
  license: '电子营业执照',
}

/* ───── 固底导航栏背景图（白色圆角+阴影，figma 16182:45170 导出）───── */
export const TAB_BAR_BG = '8a/ec/m0/fc-bde8-4332-8ccd-f6614514581c.png'

/* ───── 固底默认导航（§4.2 的兜底，仅在配置缺失或数量≠4 时生效）─────
 * icon 同步自 temp/values/tabbar.json（配置中心真实值，去 sp_mall/ 前缀，
 *   mc-image 的 dealWidthImage 会自动补），保证兜底图与线上一致。
 * link 用 ROUTES 的 H5 URL，与配置中心 tab link 形态一致；
 *   固底高亮由 wbc-home-tabbar 按当前页面 URL 匹配各 Tab 的 link 得到。
 */
export const TAB_BAR_DEFAULT = {
  // 按设计稿 2602:78073 实测：左2 + 中间凸起 + 右2
  tabs: [
    { sort: 1, text: '西岸此刻', icon: '85/e5/mf/c7-9915-48d4-a169-dd035df5d44c.png', link: ROUTES.home },
    { sort: 2, text: '地图', icon: '84/e4/mf/4e-6720-45d0-946a-aa7c02a8c6bc.png', link: ROUTES.map },
    { sort: 3, text: '活动', icon: '8f/e9/m1/73-ef8f-4b61-820d-ebf956ed253c.png', link: ROUTES.activityList },
    { sort: 4, text: '服务', icon: '8d/ec/m5/8b-772f-43a8-b463-4c24c1917874.png', link: ROUTES.service },
  ],
  centerIcon: '89/ef/mc/3e-a5ff-4356-b8ce-e456ccc5b2bf.png', // 非激活态（金圆+黑logo，figma I16182:45285;3:12127 导出）
  activityIcon: '87/e5/m9/81-f9d2-4054-baca-567f4c1c908e.png', // 激活态（红圆+白logo，figma 16182:45179 导出）；个人中心页中间按钮激活时及活动模式生效时使用
  centerLink: '',
}

/* ───── 探索更多固定跳转（§4.5）───── */
export const EXPLORE_LINKS = {
  office: ROUTES.officeIntro,
  apartment: ROUTES.apartment,
}

/* ───── 会员等级徽标配色（§12）─────
 * key 取用户卡接口的 `CardLevel`（数字 1-7：尚/臻/臻+/誉/瑞/缙/隽）。
 * 用 CardLevel 而非 CardTitle 首字，可区分「臻」(2) 与「臻+」(3)。
 * 臻+ 暂用臻色，待设计稿导出独立色后更新。
 */
export const MEMBER_LEVELS = {
  1: '#C9A86B', // 尚
  2: '#B89155', // 臻
  3: '#B89155', // 臻+（暂用臻色）
  4: '#A67C4E', // 誉
  5: '#8E6B45', // 瑞
  6: '#7A5C3C', // 缙
  7: '#5F4832', // 隽
}

/* ───── 默认头像（未登录/无头像时兑底，Figma 导出上传 CDN）───── */
export const DEFAULT_AVATAR = 'https://i1.mallcoo.cn/sp_mall/85fcpfd0-ddfe-48fa-bda2-4640278ed48b.png'

/* ───── 用户信息区 icon（Figma I22727:83479;2838 导出，非配置项）─────
 * points      积分 icon 18×18（「会员积分」label 左侧）
 * arrow       右箭头 16×16（积分/认证 label 右侧，代替旧 '›' 字符）
 * qrcode      个人中心会员码 icon（dark 模式，透明底白码）71×55rpx
 * qrcodeHome  首页会员码 icon（透明底黑码）71×55rpx
 * tagApartment/tagOffice  身份标签 icon 16×16，透明底黑色，激活与未激活共用
 * *Dark 后缀  深色模式反色白版（个人中心卡级底色上用） */
export const USERINFO_ICONS = {
  points: '8a/f1/76/d0-b093-4dbe-aaed-f3226ecf08d5.png',
  pointsDark: '8b/fd/7b/13-c895-4270-a1bd-c825f450c52b.png',
  arrow: '8b/f4/7f/cd-b546-4836-99b1-557e57d13afd.png',
  arrowDark: 'https://i1.mallcoo.cn/sp_mall/81fa7837-1e53-478e-a1d6-71568fd084d3.png',
  qrcode: 'https://i1.mallcoo.cn/sp_mall/80fb782b-4fc8-483a-a08b-7546c0a3e2a4.png',
  qrcodeHome: 'https://i1.mallcoo.cn/sp_mall/86f278e3-8127-422d-bc23-83c3809c287c.png',
  tagApartment: 'https://i1.mallcoo.cn/sp_mall/89fb75f0-4d23-40ee-bf6b-ab966af61418.png',
  tagOffice: 'https://i1.mallcoo.cn/sp_mall/8af4b065-b7cc-40e3-b30a-52c96c073e41.png',
}

/* ───── 会员等级名称（按 CardLevel 1-7 排序）───── */
export const LEVEL_CHARS = ['尚', '臻', '臻+', '誉', '瑞', '缙', '隽']

/* ───── 会员卡级头部背景图 + 底色 ───── */
export const MEMBER_TIER_BACKGROUNDS = {
  1: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#008953',
  },
  2: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#9b1714',
  },
  3: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#9b1714',
  },
  4: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#15576b',
  },
  5: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#56386b',
  },
  6: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#76571f',
  },
  7: {
    image: 'https://i1.mallcoo.cn/sp_mall/82ebqf3e-a94c-4d07-b894-e77bdd5f0a98.png',
    color: '#3f4148',
  },
}

/* ───── 会员码弹窗卡级渐变底色（Figma「会员等级专用色」Frame 1739327410）─────
 * key 取用户卡接口的 `CardLevel`（数字 1-7：尚/臻/臻+/誉/瑞/缙/隽），
 * start/end 为 180deg 纵向渐变的起止色（上浅下深）。
 * 会员码弹窗 wbc-member-qrcode 按 CardLevel 取用，未知等级回退尚级(1)。
 */
export const MEMBER_QR_GRADIENTS = {
  1: { start: '#018C72', end: '#026E5C' }, // 尚
  2: { start: '#DB9091', end: '#AE6A6D' }, // 臻
  3: { start: '#7A1E3D', end: '#461522' }, // 臻+
  4: { start: '#0F556C', end: '#03252E' }, // 誉
  5: { start: '#ADA699', end: '#6B6153' }, // 瑞
  6: { start: '#DBBA84', end: '#A07D3C' }, // 缙
  7: { start: '#2F2F2F', end: '#060606' }, // 隽
}

/* ───── 卡级徽标图 CDN 素材（Figma Component 57 导出：24×24 圆形白边框 + 单字）───── */
export const MEMBER_BADGE_IMAGES = {
  1: 'https://i1.mallcoo.cn/sp_mall/8de8qede-f905-4110-8466-b74d9ab4a5e6.png',
  2: 'https://i1.mallcoo.cn/sp_mall/82e8qf5b-1017-4330-b4d9-860e36fbe0b4.png',
  3: 'https://i1.mallcoo.cn/sp_mall/85edq381-be10-4563-a695-db4873fbef42.png',
  4: 'https://i1.mallcoo.cn/sp_mall/89e5qb1e-feb8-4845-b169-3ec97bbe9523.png',
  5: 'https://i1.mallcoo.cn/sp_mall/85e7q4c2-c56c-4092-afc4-2e59867fb6ef.png',
  6: 'https://i1.mallcoo.cn/sp_mall/86eaqcae-ee5d-4589-adaa-dde4741f23c7.png',
  7: 'https://i1.mallcoo.cn/sp_mall/8de9qcc5-1492-4415-97ee-2e7d842788ae.png',
}

/* ───── 时段问候语（标注 2596:76567，按设备系统时间）───── */
export const GREETINGS = [
  { from: 5, to: 11, text: '早上好，' },
  { from: 12, to: 17, text: '下午好，' },
  // 18:00–04:59 跨零点，兜底分支
  { from: 0, to: 24, text: '晚上好，' },
]

/* ───── 快捷功能入口定义（icon + 链接，前端写死）─────
 * icon   图片 filePath（设计稿 frame 4146:56044 各 icon 导出，去白底透明 PNG）
 * route  H5 链接（getPageUrl 拼装，goRoutePage 按 routeConfig 映射回小程序页），
 *        空 = 目标页未落地，C 端不渲染该入口
 * 可见性与顺序统一由 QUICK_ENTRY_ORDER 按身份配置，此处不再写 identities
 */
export const QUICK_ENTRY_DEFS = {
  parking: { text: '停车服务', desc: '', icon: '89/e0/m6/e2-0431-4f3d-baf5-f73d254bcec9.png', route: h5('parking') },
  // visitor: { text: '访客邀请', desc: '', icon: '84/e6/m8/34-c074-4c47-9194-28809582b4e0.png', route: h5('custom', 'visitor') },
  pointReg: { text: '积分登记', desc: '', icon: '8a/e8/mc/ff-1d17-4eba-9b3a-41e056f997b6.png', route: h5('user', 'selfintegral') },
  cleaning: { text: '清扫服务', desc: '', icon: 'https://i1.mallcoo.cn/sp_mall/82fbr931-827f-4276-a74e-7baf6f811522.png', decoIcon: 'https://i1.mallcoo.cn/sp_mall/8afer301-9cb7-4871-be97-a9c18ccb045e.png', route: h5('custom', 'cleaning') },
  pointGift: { text: '积分换礼', desc: '', icon: '83/ef/m6/61-ded7-4d66-9b80-698e916929fa.png', route: h5('gift') },
  memberRight: { text: '会员权益', desc: '', icon: '82/eb/mf/e8-5712-4b4b-8821-3fb448b5c601.png', route: h5('user', 'Right/Privilege') },
  shopList: { text: '商户列表', desc: '', icon: '89/e9/ma/86-e4be-462b-b1e9-c29d6a8debaf.png', route: ROUTES.shopList },
  // butler: { text: '在线管家', desc: '', icon: '82/ed/mc/14-c1da-453b-9877-e6635d1d810a.png', route: h5('ics') }, // 平台智能客服页，商场未开通时页面内自动 toast 退出（已隐藏）
  access: { text: '通行权限', desc: '', icon: '82/e3/m4/81-6b68-4bc4-a0a0-c12ba605ff78.png', route: '', action: 'memberQrcode' }, // 通行凭证=会员码，点击触发 entryaction 由页面打开会员码弹窗
}

/* ───── 快捷功能入口：按身份配置展示顺序（需求：不同身份顺序不同，前端写死不可配）─────
 * key 取 userIdentity 的身份键（guest / business / office / apartment / office_apartment）。
 * 未登录(guest) 与商业(business) 共用同一顺序；route 为空的入口组件内自动跳过不渲染。
 */
export const QUICK_ENTRY_ORDER = {
  guest: ['parking', 'pointReg', 'pointGift', 'memberRight', 'shopList'],
  business: ['parking', 'pointReg', 'pointGift', 'memberRight', 'shopList'],
  office: ['visitor', 'pointReg', 'parking', 'pointGift', 'memberRight', 'shopList', 'access'],
  apartment: ['pointReg', 'cleaning', 'parking', 'pointGift', 'memberRight', 'shopList', 'butler'],
  office_apartment: ['pointReg', 'cleaning', 'parking', 'pointGift', 'memberRight', 'shopList', 'visitor', 'butler', 'access'],
}

/* ───── 近期热门 TAB：身份键 → TAB 列表 ───── */
export const HOT_TABS = {
  guest: [],
  business: [],
  office: [{ key: 'all', name: '所有' }, { key: 'office', name: '办公' }],
  apartment: [{ key: 'all', name: '所有' }, { key: 'apartment', name: '公寓' }],
  office_apartment: [
    { key: 'all', name: '所有' },
    { key: 'apartment', name: '公寓' },
    { key: 'office', name: '办公' },
  ],
}

/* ───── 读取侧默认值（B 端 defaultValue 对 C 端无效，默认值一律在此）───── */
export const DEFAULTS = {
  bannerInterval: 5, // 秒，0 表示不自动轮播
  displayPosition: 'top',
  maxCardCount: 5, // 新店推荐 / 精彩西岸 最多 5 张
}

/* ───── 近期热门业态分类 ─────
 * 分类 ID 由后台 configItems (category-article) 配置，前端通过 getHomeConfig 读取。
 * 这里只保留 TAB 文案；HOT_CONTENT_SCOPE 仍在此定义：身份键 → 可见业态（业务逻辑，不可配）。
 */
export const HOT_CONTENT_CATEGORIES = {
  business: { text: '商业' },
  apartment: { text: '公寓' },
  office: { text: '办公' },
}

/* 身份键 → 可见业态（顺序即 TAB 顺序，requirements §5）。
 * 「所有」TAB 由组件按可见业态合并生成，不在此表内。 */
export const HOT_CONTENT_SCOPE = {
  guest: ['business'],
  business: ['business'],
  office: ['business', 'office'],
  apartment: ['business', 'apartment'],
  office_apartment: ['business', 'apartment', 'office'],
}

/* ═══════════════════ 个人中心 ═══════════════════ */

/* ───── 个人中心服务入口：身份键 → 可见性集合 ─────
 * 与首页 QUICK_ENTRY_ORDER / HOT_TABS / HOT_CONTENT_SCOPE 同为「身份键映射」，
 * 集中在此处统一维护；centerConstants.js 仅保留个人中心专属常量。
 *   all       所有人可见（含未登录，点击时才判登录）
 *   office    仅办公身份（key = office / office_apartment）
 *   apartment 仅公寓身份（key = apartment / office_apartment）
 * 未登录 key = guest，office / apartment 两类入口一律不展示。 */
export const SERVICE_VISIBLE_BY_IDENTITY = {
  guest: ['all'],
  business: ['all'],
  office: ['all', 'office'],
  apartment: ['all', 'apartment'],
  office_apartment: ['all', 'office', 'apartment'],
}
