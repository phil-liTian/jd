import instance from './instance'

const CUSTOM_V3_BASE_URL = 'api/customv3'

export const getCustomConfig = (data, config = {}) =>
  instance(`${CUSTOM_V3_BASE_URL}/CustomPage/getConfig`, data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: `getConfig_${data.key}`,
    ...config,
  })

function parseConfigValues (key, raw) {
  if (!raw) return {}
  try {
    return JSON.parse(raw) || {}
  } catch (e) {
    console.warn(`[${key}] JSON 解析失败`, e)
    return {}
  }
}

function getAppConfig (key) {
  return getCustomConfig({ key })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
 
      return parseConfigValues(key, raw)
    })
    .catch(err => {
      console.warn(`[${key}] 读取失败，使用空配置`, err)
      return {}
    })
}

/**
 * 配置中心 key：xtdHomeConfig
 *
 * configValuesJson 平铺结构（字段名即 configItem.key）：
 * {
 *   "socialImages": [{ "img": "https://...", "link": {}, "title": "", "subtitle": "" }, ...],
 *   "officeImages": [{ "img": "https://...", "link": {}, "title": "", "subtitle": "" }, ...],
 *   "lifeImages":   [{ "img": "https://...", "link": {}, "title": "", "subtitle": "" }, ...]
 * }
 *
 * 说明：
 * - 三业态 Banner 在配��后台以独立 Tab 展示（"新·社交 Banner" / "新·办公 Banner" / "新·生活 Banner"）
 * - 每个业态的 images 数组独立配置，数组长度即底部指示条数量（1张时指示条不显示）
 * - 图片宽度限制 750px，高度不限（组件 mode=aspectFill）
 * - title/subtitle 为每张图片独立配置的底部遮罩文字，选填
 * - floatList 为侧边浮标列表（首页配置 Tab 下配置），每项 { icon, label, link }：
 *     icon 图标(58x58)，label 文案，link 跳转链接
 * - memberCardBgMap 为会员卡不同卡级的背景配置（首页配置 Tab 下配置，排列在第一位）：
 *     结构：list 数组，每项 { levelName, outerBg, cardBg, avatarFrame }，levelName 作为卡级 key
 *     - outerBg 会员卡外层背景图(718x128)，cardBg 会员卡内层背景图，avatarFrame 头像框图
 *     - 组件按 userInfo.cardLevel 匹配 levelName 命中对应卡级；未命中或未配置时回退到组件内置默认背景
 *     - 支持卡级：银卡 / 金卡 / 白金卡 / 黑金卡
 * - bottomBar 为固底导航栏配置（首页配置 Tab 下配置），每项字段：
 *     tab 标识(home/parking/center/points/benefits/mine)，label 文案，
 *     icon 普通图标(48x48)，activeIcon 选中态高亮图标(选填，48x48)，
 *     isCenter 是否为中间凸起高亮项(true 时用 bar-center-icon 渲染，尺寸 50x50)，
 *     link 跳转链接(选填，配置后点击优先跳转而非触发 tabchange)
 * - officeServices 为办公业态服务网格（办公配置 Tab 下配置），每项 { icon, name, link }：
 *     icon 图标(84x84)，name 服务名称，link 跳转链接；默认展示前 3 项，超 3 项支持展开/收起
 * - residentServices 为生活业态业主服务网格（生活配置 Tab 下配置��，字段与 officeServices 一致：
 *     每项 { icon, name, link }，icon 图标(84x84)，name 服务名称，link 跳转链接；
 *     与办公服务共用同一渲染组件 home-office-services，仅标题与配置字段不同
 * - newsCategoryIds 为「最新资讯」组件(home-news)的文章分类ID，格式"一级分类|二级分类"(如 338|339)：
 *     组件按此分类调 getArticleList 拉取文章作为资讯卡片；「更多」跳文章列表页
 * - projectCategoryIds 为「项目浏览」组件(home-project-overview)的文章分类ID，格式"一级分类|二级分类"(如 338|339)：
 *     组件按此分类调 getArticleList 拉取文章作为项目卡片；「更多」跳文章列表页(article/List，携带 cid/scid)
 * - exclusiveServiceCategoryIds 为「尊享服务」组件(home-exclusive-service)的文章分类ID，格式"一级分类|二级分类"(如 338|339)：
 *     组件按此分类调 getArticleList 拉取文章卡片；样式与数据同「最新资讯」(home-news)，「更多」跳文章列表页
 * - showGreenHeart{Social/Office/Life} 为「绿心社区」tab 显隐开关(home-member-zone 组件，按业态归属各 tab)：
 *     true 表示显示绿心社区 tab（默认），false 表示隐藏；未配置时默认显示
 * - 多组件共用同一 key，isSavePromise 保证 5s 内只发一次请求
 */
const XTDV3_KEY = 'xtdHomeConfig'
export const getHomeConfig       = () => getAppConfig(XTDV3_KEY)

/**
 * 配置中心 key：xtdCommunityMap
 *
 * configValuesJson 结构：
 * {
 *   "communityList": [
 *     {
 *       "name": "上海新天地社区",
 *       "decoImg": "//img13...",
 *       "mallId": "10232",
 *       "latitude": "31.2193",
 *       "longitude": "121.4747",
 *       "commercialItems": [{ "name": "...", "mallId": "..." }],
 *       "residentialItems": [{ "name": "...", "mallId": "..." }],
 *       "officeItems": [{ "name": "...", "mallId": "..." }]
 *     },
 *     ...
 *   ]
 * }
 */
const XTDCOMMUNITY_KEY = 'xtdCommunityMap'
const GROUP_MALL_ID = 10000
export const getCommunityMapConfig = () => {
 
  return getCustomConfig({ key: XTDCOMMUNITY_KEY, MallID: GROUP_MALL_ID }, { mallIdKey: 'MallID', isSavePromise: true, apiName: `getConfig_${XTDCOMMUNITY_KEY}_${GROUP_MALL_ID}` })
    .then(res => {
     
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
     
      return parseConfigValues(XTDCOMMUNITY_KEY, raw)
    })
    .catch(err => {
      console.warn('[getCommunityMapConfig] 请求失败', err)
      return {}
    })
}

/**
 * 配置中心 key：xtdParkActivityBanner
 *
 * configValuesJson 结构（list 类型，支持多个栏位）：
 * {
 *   "banners": [
 *     {
 *       "image": "sp_mall/.../xxx.png",   // 活动引导栏位图片
 *       "link": { "Url": "//m.mallcoo.cn/...", "SysId": "", "ResDesc": "", "CmsType": 1 }  // 点击跳转链接
 *     },
 *     ...
 *   ]
 * }
 *
 * 说明：
 * - 停车缴费页(parking-pay) banner 下方活动引导栏位列表
 * - 1 个时宽 656rpx，2 个及以上每张 318rpx 横向排列
 * - image 为空的项不渲染；link 为空时点击无跳转
 * - 图片建议 318x120（@750 设计稿），mode=widthFix 自适应
 */
const XTD_PARK_ACTIVITY_BANNER_KEY = 'xtdParkActivityBanner'
export const getParkActivityConfig = () => getAppConfig(XTD_PARK_ACTIVITY_BANNER_KEY)

export default {
  getCustomConfig,
  getAppConfig,
  getHomeConfig,
  getCommunityMapConfig,
  getParkActivityConfig,
}