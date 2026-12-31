import request from '@/utils/request'

/**
 * 券活动状态变动
 */
export function alishopCouponUpdateState(data: ActivityUpdateStateRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/updateState',
    method: 'post',
    data,
  })
}

/**
 * 更新每人领取上限
 */
export function alishopCouponUpdateQtyLimitPerUser(data: UpdateQtyLimitPerUserRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/updQtyLimitPerUser',
    method: 'post',
    data,
  })
}

/**
 * 修改券活动
 */
export function alishopCouponModifyActivity(data: ModifyActivityRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/modify',
    method: 'post',
    data,
  })
}

/**
 * 查询券活动列表
 */
export function alishopCouponGetActivityList(data: GetActivityListRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/getList',
    method: 'post',
    data,
  })
}

/**
 * 查看券活动明细
 */
export function alishopCouponGetActivity(data: GetActivityRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/getActivity',
    method: 'post',
    data,
  })
}

/**
 * 删除活动
 */
export function alishopCouponDeleteActivity(ruleNo: string) {
  return request({
    url: '/api/alipaypsc/couponRule/del',
    method: 'post',
    data: { ruleNo },
  })
}

/**
 * 创建券活动
 */
export function alishopCouponCreateActivity(data: ActivityCreateRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/create',
    method: 'post',
    data,
  })
}

/**
 * 追加库存
 */
export function alishopCouponAppendInventory(data: AppendInventoryRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/appendInventory',
    method: 'post',
    data,
  })
}

/**
 * 获取商户列表
 */
export function alishopCouponGetShopList(data: GetShopListRequest) {
  return request({
    url: '/api/alipaypsc/couponRule/getShopList',
    method: 'post',
    data,
  })
}

/**
 * 保存支付宝商家券相关配置
 */
export function alishopCouponSaveAppConfig(data: AppConfigRequest) {
  return request({
    url: '/api/alipaypsc/appConfig/save',
    method: 'post',
    data,
  })
}

/**
 * 获取支付宝商家券相关配置
 */
export function alishopCouponGetAppConfig(mallId: number) {
  return request({
    url: '/api/alipaypsc/appConfig/get',
    method: 'post',
    params: { mallId },
  })
}

/**
 * 券活动状态变动
 */
export interface ActivityUpdateStateRequest {
  /** 活动编号 */
  ruleNo: string
  /** 状态 20上线 30下线 */
  state?: number
}

/**
 * 修改券单人领取限制接口入参
 */
export interface UpdateQtyLimitPerUserRequest {
  /** 活动编号 */
  ruleNo: string
  /** 券单人领取限制 追加数 */
  qtyLimitPerUser?: number
}

/**
 * 图片模型
 */
export interface ImageModel {
  /** 图片name */
  name?: string
  /** 图片ID */
  resourceId?: string
  /** 图片url */
  resourceUrl?: string
  /** uid */
  uid?: string
}

/**
 * 门店模型
 */
export interface ShopModel {
  /** 门店id */
  shopId?: number
  /** 支付宝门店id */
  thirdShopId?: string
}

/**
 * 修改活动接口入参
 */
export interface ModifyActivityRequest {
  /** 活动名称 */
  activityName: string
  /** 面额 取值范围:0.1<=x<=3000/折扣率 取值范围：[0.1,9.9] */
  amount?: string
  /** 封顶金额 */
  ceilingAmount?: string
  /** 封面图片 */
  coverPhoto?: ImageModel
  /** 券详情说明 */
  desc: string
  /** 用户领券有效期结束时间 yyyy-MM-dd HH:mm:ss */
  endTime: string
  /** 门槛金额 */
  floorAmount?: string
  /** 券详情图列表 */
  photoList?: ImageModel[]
  /** 券单人领取限制 */
  qtyLimitPerUser?: number
  /** 券投放库存量 */
  quantity?: number
  /** 活动编号 */
  ruleNo: string
  /** 客服电话 */
  serviceMobile?: string
  /** 门店列表 */
  shopList: ShopModel[]
  /** 商户logo */
  shopLogo?: ImageModel
  /** 商户品牌名称 */
  shopName: string
  /** 用户领券有效期开始时间 yyyy-MM-dd HH:mm:ss */
  startTime: string
  /** 券类型 1满减券 2折扣券 */
  type: number
  /** 券使用有效期类型 1 绝对时间 2 有效时间 */
  useTimeType: number
  /** 固定时段 券领取后生效开始时间 yyyy-MM-dd HH:mm:ss */
  validBeginTime?: string
  /** 相对时段 券生效后 N 天内可以使用 */
  validDaysAfterReceive?: number
  /** 固定时段 券领取后生效结束时间 yyyy-MM-dd HH:mm:ss */
  validEndTime?: string
  /** 核销方类型 1商户 2项目 */
  verification?: number
  /** 券领取后生效时间 用户领券后需要等待 N 天 0表示立即生效 */
  waitDaysAfterReceive?: number
}

/**
 * 查看活动列表接口入参
 */
export interface GetActivityListRequest {
  /** 活动名称 */
  activityName?: string
  /** 领券有效期结束时间 */
  endTime?: string
  /** 项目ID */
  mallId: number
  /** 当前页码，从1开始 */
  pageIndex?: number
  /** 每页数量，最小为1 */
  pageSize?: number
  /** 活动编号 */
  ruleNo?: string
  /** 领券有效期开始时间 */
  startTime?: string
  /** 券活动状态 1 草稿 20 上线 21 上线中 22 上线失败  30 下线  31 下线中  32 下线失败 */
  state?: number
  /** 支付宝活动id */
  thirdId?: string
  /** 券类型 */
  type?: number
  /** 核销方类型 */
  verification?: number
}

/**
 * 查看券活动明细入参
 */
export interface GetActivityRequest {
  /** 项目Id */
  mallId: number
  /** 活动编号 */
  ruleNo: string
}

/**
 * 创建活动接口入参
 */
export interface ActivityCreateRequest {
  /** 活动名称 */
  activityName: string
  /** 面额 取值范围:0.1<=x<=3000/折扣率 取值范围：[0.1,9.9] */
  amount?: number
  /** 封顶金额 */
  ceilingAmount?: number
  /** 封面图片 */
  coverPhoto?: ImageModel
  /** 券详情说明 */
  desc: string
  /** 用户领券有效期结束时间 yyyy-MM-dd HH:mm:ss */
  endTime: string
  /** 门槛金额 */
  floorAmount?: number
  /** 项目ID */
  mallId: number
  /** 券详情图列表 */
  photoList?: ImageModel[]
  /** 兑换券商品名称 */
  productName?: string
  /** 券单人领取限制 */
  qtyLimitPerUser?: number
  /** 券投放库存量 */
  quantity: number
  /** 客服电话 */
  serviceMobile?: string
  /** 门店列表 */
  shopList: ShopModel[]
  /** 商户logo */
  shopLogo?: ImageModel
  /** 商户品牌名称 */
  shopName: string
  /** 用户领券有效期开始时间 yyyy-MM-dd HH:mm:ss */
  startTime: string
  /** 状态 1草稿 暂存 2上线中 创建活动 */
  state: number
  /** 券类型 1满减券 2折扣券 3 兑换券 */
  type: number
  /** 券使用有效期类型 1 绝对时间 2 有效时间 */
  useTimeType: number
  /** 固定时段 券领取后生效开始时间 yyyy-MM-dd HH:mm:ss */
  validBeginTime?: string
  /** 相对时段 券生效后 N 天内可以使用 */
  validDaysAfterReceive?: number
  /** 固定时段 券领取后生效结束时间 yyyy-MM-dd HH:mm:ss */
  validEndTime?: string
  /** 核销方类型 1商户 2项目 */
  verification: number
  /** 券领取后生效时间 用户领券后需要等待 N 天 0表示立即生效 */
  waitDaysAfterReceive: number
}

/**
 * 追加库存接口入参
 */
export interface AppendInventoryRequest {
  /** 活动编号 */
  ruleNo: string
  /** 追加数 */
  stock?: number
}

/**
 * 查询支付宝商户接口入参
 */
export interface GetShopListRequest {
  /** 项目ID */
  mallId: number
}

/**
 * 支付宝数据配置入参
 */
export interface AppConfigRequest {
  /** AES加密密钥 */
  aesKey?: string
  /** 支付宝appid */
  alipayAppId?: string
  /** 支付宝商圈ID */
  alipayMallId: string
  /** 支付宝公钥 */
  alipayPublicKey: string
  /** 应用id */
  appId: string
  /** 备注 */
  desc?: string
  /** 项目ID */
  mallId: number
  /** pId */
  pId: string
  /** 应用私钥 */
  privateKey: string
}

/**
 * 获取券明细列表请求参数
 */
export interface GetCouponInfoListRequest {
  /** 活动名称 */
  activityName?: string
  /** 活动id */
  id?: number
  /** 项目ID */
  mallId: number
  /** 用户手机号 */
  mobile?: string
  /** 当前页码，从1开始 */
  pageIndex?: number
  /** 每页数量，最小为1 */
  pageSize?: number
  /** 发券结束时间 */
  receiveEndTime?: string
  /** 发券开始时间 */
  receiveStartTime?: string
  /** 券活动编号 */
  ruleNo?: string
  /** 券活动状态 1 草稿 20 上线 21 上线中 22 上线失败  30 下线  31 下线中  32 下线失败 */
  status?: number
  /** 支付宝活动id */
  thirdId?: string
  /** 支付宝UID */
  thirdUId?: string
  /** 核销结束时间 */
  useEndTime?: string
  /** 核销开始时间 */
  useStartTime?: string
  /** 核销状态 1未核销 2核销成功 3撤回核销 */
  useState?: number
  /** 用户名称 */
  userName?: string
}

/**
 * 查询券明细列表
 */
export function alishopCouponGetCouponInfoList(data: GetCouponInfoListRequest) {
  return request({
    url: '/api/alipaypsc/couponInfo/getList',
    method: 'post',
    data,
  })
}

/**
 * 上传图片请求参数
 */
export interface UploadImageRequest {
  /** 文件业务标识 1商家logo 2券详情页封面图 3券详细图列表 */
  fileKey: number
  /** 项目ID */
  mallId: number
  /** 文件数据 */
  file: File
}

/**
 * 上传图片响应数据
 */
export interface UploadImageResponse {
  /** 图片ID */
  id: string
  /** 图片URL */
  url: string
}

/**
 * 上传图片
 */
export function alishopCouponUploadImage(data: UploadImageRequest) {
  return request({
    url: `/api/alipaypsc/upload/uploadImage`,
    method: 'post',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
      SSOCookie: document.cookie,
    },
  })
}
