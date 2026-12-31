import instance from './instance'

const uris = {
  getMallConfig: 'api/home/mall/get',
  getHomeComponentConfigByMallID: 'api/customv3/WY/GetHomeComponentConfigByMallID',
  getHomeComponentConfigByType: 'api/customv3/WY/GetHomeComponentConfigByType',
  getShopDetail: 'api/home/shop/get',
  getMallLocation: 'api/custom/Mall/GetMallLocation',
  getShopList: 'api/home/shop/GetList',
}

/**
 * @describe: 商场配置
 * @user: holmes
 * @date: 2022/4/27
 * @params:
 * @return:
 */

export const getMallConfig = function getMallConfig (data) {
  return instance(uris.getMallConfig, data, false, { mallIdKey: 'ID' })
}
/**
 * @describe: 吾悦首页组件配置列表
 * @user: holmes
 * @date: 2022/5/11
 * @params:
 * @return:
 */
export const getHomeComponentConfigByMallID = data => instance(uris.getHomeComponentConfigByMallID, data, false, { mallIdKey: 'MallID' })

export const getHomeComponentConfigByType = data => instance(uris.getHomeComponentConfigByType, data, false, { mallIdKey: 'MallID' })

/**
 * @describe:
 * @user: holmes
 * @date: 2022/6/16
 * @params:
 * @return:
 */
export const getShopDetail = data => instance(uris.getShopDetail, data)
/**
 * @describe: 获取商场位置
 * @user: holmes
 * @date: 2022/6/28
 * @params:
 * @return:
 */
export const getMallLocation = data => instance(uris.getMallLocation, data)

/**
 * 获取店铺列表
 * @function getShopList
 * @param {Object} data - 请求参数
 * @param {number} [data.BlockID] - 区块ID
 * @param {number} [data.FloorID] - 楼层ID
 * @param {number} [data.CategoryID] - 分类ID
 * @param {string} [data.Key] - 搜索关键词
 * @param {number} [data.OrderField] - 排序字段
 * @param {number} [data.pageIndex] - 页码
 * @param {number} [data.pageSize] - 每页数量
 * @returns {Promise<Object>} 返回Promise对象
 * @returns {boolean} return.HasMap - 是否有地图信息
 * @returns {Array<ShopItem>} return.ShopList - 店铺列表
 *
 * @typedef {Object} ShopItem
 * @property {number} ShopItem.FloorID - 楼层ID
 * @property {number} ShopItem.ID - 店铺ID
 * @property {string} ShopItem.Name - 店铺名称
 * @property {number} ShopItem.MallID - 商场ID
 * @property {string} ShopItem.PinYin - 店铺拼音
 * @property {number} ShopItem.CommercialTypeID - 商业类型ID
 * @property {string} ShopItem.CommercialTypeName - 商业类型名称
 * @property {string} ShopItem.SubCommercialTypeName - 子商业类型名称
 * @property {number} ShopItem.ShopType - 店铺类型
 * @property {number} ShopItem.ShopMode - 店铺模式
 * @property {string} ShopItem.FloorName - 楼层名称
 * @property {string} ShopItem.FloorNameExt - 楼层名称扩展
 * @property {string} ShopItem.DoorNo - 门牌号
 * @property {string} ShopItem.DoorNoExt - 门牌号扩展
 * @property {string} ShopItem.AddressExt - 地址扩展
 * @property {string} [ShopItem.Corner] - 角标文字
 * @property {string} [ShopItem.ConerColor] - 角标颜色
 * @property {number} ShopItem.PraiseSum - 点赞总数
 * @property {number} ShopItem.CommentCount - 评论数量
 * @property {string} [ShopItem.Tag] - 标签
 * @property {string} ShopItem.Photo - 主照片
 * @property {string} ShopItem.Logo - Logo
 * @property {Array<PhoneItem>} ShopItem.TelphoneList - 电话列表
 * @property {string} [ShopItem.Desc] - 描述
 * @property {boolean} ShopItem.HasPromotion - 是否有促销
 * @property {boolean} ShopItem.HasActivity - 是否有活动
 * @property {boolean} ShopItem.HasGroupon - 是否有团购
 * @property {boolean} ShopItem.HasResv - 是否支持预约
 * @property {boolean} ShopItem.HasQueue - 是否支持排队
 * @property {boolean} ShopItem.HasBook - 是否支持预订
 * @property {boolean} ShopItem.HasGift - 是否有礼品
 * @property {string} ShopItem.BusinessHours - 营业时间
 * @property {boolean} ShopItem.HasOrderDishes - 是否支持点餐
 * @property {Array} ShopItem.ProList - 产品列表
 * @property {boolean} ShopItem.IsComment - 是否可评论
 * @property {number} ShopItem.PerCost - 人均消费
 * @property {boolean} ShopItem.HasMap - 是否有地图
 * @property {number} ShopItem.Rank - 排名
 * @property {string} [ShopItem.PromotionInfo] - 促销信息
 * @property {string} ShopItem.OpStatus - 营业状态
 * @property {Array<string>} ShopItem.Photos - 照片列表
 * @property {boolean} ShopItem.IsSupportCarousel - 是否支持轮播
 * @property {number} ShopItem.CarouselFrequency - 轮播频率
 *
 * @typedef {Object} PhoneItem
 * @property {string} PhoneItem.PhoneRemark - 电话备注
 * @property {string} PhoneItem.Phone - 电话号码
 */
export const getShopList = data => instance(uris.getShopList, data)
