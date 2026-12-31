import instance from './instance'
import { getUserAndMallCard, getMyCouponCount } from './user/index'
import { getGreenUserInfo } from './greenEnergy/greenEnergy'

const common = require('../../utils/common.js')

const CUSTOM_V3_BASE_URL = 'api/customv3'

/**
 * 卡级列表（自定义通用接口）
 * api/custom/common/GetMemberCardConfig
 *
 * res.d：[{ ID, Title, CardLevel, Code, Photo, IsDefault }]  卡级列表数组
 * - ID           卡级配置 ID
 * - Title        卡级名称
 * - CardLevel    卡级序号
 * - Code         卡级编码
 * - Photo        卡级背景图相对路径
 * - IsDefault    是否默认卡级
 */
export const getMemberCardConfigs = data =>
  instance('api/custom/common/GetMemberCardConfig', data, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'getMemberCardConfigs',
  })

/**
 * 分类分组权益（自定义 V3 接口）
 * POST api/customv3/Xtd3MemberRights/GetMemberRights
 * 登录校验：ON_DEMAND（未登录按默认卡级兜底）
 *
 * @param {Object} data
 * @param {string} [data.CardLevelID] 卡级 code；用户切换卡级时传，不传=当前用户卡级
 * @param {boolean} [data.IsFeatured] 是否精选：true 只查精选权益，不传查全部
 *
 * res.d.data 结构（CustomV3ApiRes 格式，实际数据在 res.d.data）：
 * - selectedCardLevelBg  string|null                        当前卡级背景图 URL，后台未配置时为 null
 * - categories        分类列表，按 sort 升序
 *     - id     number   分类 ID
 *     - name   string   分类名称（如 绿色出行、绿色能量）
 *     - icon   string   分类图标相对路径（需拼接域名）
 *     - sort   number   排序权重
 *     - rights  按 weight 降序，仅含当前卡级有效权益；当前卡级无权益时为空数组
 *         - id              number         权益 ID
 *         - name            string         权益名称
 *         - weight          number         排序权重（降序）
 *         - type            number         1=海报  2=月月领券  3=积分换礼
 *         - displayType     number         1=长期有效  2=时间段
 *         - startTime       string|null    时间段开始（displayType=2 时有值）
 *         - endTime         string|null    时间段结束（displayType=2 时有值）
 *         - redirectUrl     string|null    权益跳转链接，未配置时为 null
 *         - image           string|null    type=1 时的权益大图；type=2/3 无此字段值（为 null）
 *         - promotions      array|null     type=2/3 时的优惠列表，仅含已配图的优惠
 *             - promotionID    string
 *             - promotionName  string
 *             - image          string|null  优惠图片相对路径
 *         - gifts           array|null     礼品列表，暂未启用时为 null
 *         - background      string|null    卡级背景图相对路径（type=2/3 可用），未配置时为 null
 *         - adImage         string|null    广告图相对路径（单张），未配置时为 null
 *         - adImageRedirectUrl  string|null  广告图跳转链接，未配置时为 null
 */
export const getMemberRights = data =>
  instance(`${CUSTOM_V3_BASE_URL}/Xtd3MemberRights/GetMemberRights`, data, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'getMemberRights',
  })

/**
 * 卡级全局背景图配置（自定义 V3 接口）
 * POST api/customv3/Xtd3MemberRights/GetCardLevelBgConfig
 * 登录校验：ON_DEMAND
 *
 * res.d.data.items [{ cardLevelID, cardLevelName, backgroundImage }]（CustomV3ApiRes 格式，实际数据在 res.d.data）
 * - 仅返回后台已配置背景图的卡级，未配置的不出现
 * - 适合页面初始化时预加载所有卡级背景，切换卡级时直接取缓存
 */
export const getCardLevelBgConfig = data =>
  instance(`${CUSTOM_V3_BASE_URL}/Xtd3MemberRights/GetCardLevelBgConfig`, data, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'getCardLevelBgConfig',
  })

/**
 * 会员卡聚合信息（头像/昵称/卡级/积分/券/绿心）
 * 组合 GetUserAndMallCard + GetGreenUserInfo + GetMyCouponCount，任一失败兜底为空
 *
 * @returns {Promise<Object|null>} 未登录返回 null
 */
export const getMemberCardInfo = () => {
  if (!common.isLogin || !common.isLogin()) return Promise.resolve(null)
  const uid = common.getUid && common.getUid()
  return Promise.all([
    getUserAndMallCard().catch(() => null),
    getGreenUserInfo().catch(() => null),
    getMyCouponCount({ UID: uid }).catch(() => null),
  ]).then(([cardRes, greenRes, couponRes]) => {
    const card = (cardRes && cardRes.d) || {}
    const green = (greenRes && greenRes.d && greenRes.d.data) || {}
    const couponCount = couponRes && couponRes.d !== undefined && couponRes.d !== null ? couponRes.d : 0
    return {
      name: card.NickName || green.NickName || '',
      cardLevel: card.GradeName || card.CardName || card.MallCardName || '',
      avatar: card.Avatar || green.Avatar || '',
      points: card.Bonus || 0,
      greenHeart: green.UsableIntegral || 0,
      coupon: couponCount || 0,
    }
  })
}

