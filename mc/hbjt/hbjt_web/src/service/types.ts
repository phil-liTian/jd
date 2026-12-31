/*
 * ---------------------------------------------------
 * ## THIS FILE WAS GENERATED VIA LUCIDATA          ##
 * ## AUTHOR: ZHANG_YUE                             ##
 * ## SITE: https://www.lucidata.cn/                ##
 * ---------------------------------------------------
 */


/** CrmCardDetailReqVo */
export interface CrmCardDetailReqVo {
  /**
   * 卡id
   * @format int32
   * @example 1
   */
  cardId?: number;
}

/** CrmCardsDetailRespVo */
export interface CrmCardsDetailRespVo {
  /**
   * 卡券名称
   * @example "这是一个卡券"
   */
  cardName?: string;
  /**
   * 卡券类型
   * @example "卡密"
   */
  cardType?: string;
  /**
   * 卡券Id
   * @example 1
   */
  id?: string;
  /**
   * 兑换时间
   * @example "2000-01-01 00:00:00"
   */
  receiveTime?: string;
  /**
   * 适用门店
   * @example "xxxx店"
   */
  shopName?: string;
}

/** CrmCreateCardReqVo */
export interface CrmCreateCardReqVo {
  /**
   * 卡券名称
   * @example "这是一个卡券"
   */
  cardName: string;
  /**
   * 卡面图片
   * @example "qwertyy"
   */
  cardPage: string;
  /**
   * 卡券类型
   * @format int32
   * @example 0
   */
  cardType: number;
  /**
   * 上传卡密文件
   * @format binary
   * @example 1
   */
  file?: File;
  /**
   * 领取条件
   * @example 1
   */
  receiveCondition: string;
  /**
   * 领取结束时间
   * @format date-time
   * @example "2000-01-01"
   */
  receiveEndTime: string;
  /**
   * 领取开始时间
   * @format date-time
   * @example "2000-01-01"
   */
  receiveStartTime: string;
  /**
   * 发放数量
   * @format int32
   * @example 1
   */
  sendNum: number;
  /**
   * 选择门店
   * @example [{"key":null}]
   */
  shopRange: string;
  /**
   * 适用门店
   * @example 0
   */
  shopType: string;
  /**
   * 时间范围有效
   * @format int32
   * @example 1
   */
  timeRange: number;
  /**
   * 适用规则
   * @example "这是使用规则"
   */
  userRule: string;
  /**
   * 有效结束时间
   * @format date-time
   * @example "2000-01-01"
   */
  validEndTime?: string;
  /**
   * 有效开始时间
   * @format date-time
   * @example "2000-01-01"
   */
  validStartTime?: string;
  /**
   * 卡券有效时间,0-固定有效时间,2-领取卡券后固定时间范围内有效
   * @format int32
   * @example 1
   */
  validTimeType: number;
}

/** CrmGetCardsListReqVo */
export interface CrmGetCardsListReqVo {
  /**
   * 卡券名称
   * @example "这是一个卡券"
   */
  cardName?: string;
  isAsc?: string;
  orderByColumn?: string;
  /** @format int32 */
  pageNum?: number;
  /** @format int32 */
  pageSize?: number;
  /**
   * 适用门店
   * @example 0
   */
  shopId?: string;
  /**
   * 有效结束时间
   * @example "2000-01-01"
   */
  validEndTime?: string;
  /**
   * 有效开始时间
   * @example "2000-01-01"
   */
  validStartTime?: string;
}

/** CrmGetCardsListRespVo */
export interface CrmGetCardsListRespVo {
  /**
   * 卡券名称
   * @example "这是一个卡券"
   */
  cardName?: string;
  /**
   * 卡券类型
   * @example "卡密"
   */
  cardType?: string;
  /**
   * 卡券Id
   * @example 1
   */
  id?: string;
  /**
   * 领取条件
   * @example "普通会员"
   */
  receiveCondition?: string;
  /**
   * 适用门店
   * @example "xxxx店"
   */
  shopName?: string;
  /**
   * 有效时间
   * @example "2000-01-01 00:00:00"
   */
  validTime?: string;
}

/** CrmGetCardsRecordListReqVo */
export interface CrmGetCardsRecordListReqVo {
  /**
   * 卡券名称
   * @example "这是一个卡券"
   */
  cardName?: string;
  /**
   * 适用门店
   * @example 0
   */
  shopId?: string;
  /**
   * 有效结束时间
   * @example "2000-01-01"
   */
  validEndTime?: string;
  /**
   * 有效开始时间
   * @example "2000-01-01"
   */
  validStartTime?: string;
}

/** CrmGetCardsRecordListRespVo */
export interface CrmGetCardsRecordListRespVo {
  /**
   * 卡券名称
   * @example "这是一个卡券"
   */
  cardName?: string;
  /**
   * 卡券类型
   * @example "卡密"
   */
  cardType?: string;
  /**
   * 卡券Id
   * @example 1
   */
  id?: string;
  /**
   * 领取人id
   * @example 123
   */
  receivePersonId?: string;
  /**
   * 领取人名称
   * @example "xxx"
   */
  receivePersonName?: string;
  /**
   * 领取时间
   * @example "2000-01-01 00:00:00"
   */
  receiveTime?: string;
  /**
   * 是否核销
   * @example "是否核销，0-未核销, 1-已核销"
   */
  writeOff?: string;
}

/** CrmMemberAddressDto */
export interface CrmMemberAddressDto {
  /**
   * 详细地址
   * @example "数码路xx号"
   */
  detailAddress: string;
  /**
   * 手机号
   * @example 18888888888
   */
  mobile: string;
  /**
   * 姓名
   * @example "tom"
   */
  username: string;
}

/** CrmMemberCarInfoDto */
export interface CrmMemberCarInfoDto {
  /**
   * 品牌
   * @example "奥迪"
   */
  brand: string;
  /**
   * 车牌号
   * @example "辽B88888"
   */
  carNumber: string;
  /**
   * 序号
   * @format int32
   * @example 1
   */
  rank: number;
  /**
   * 型号
   * @example "奥迪A3"
   */
  size: string;
  /**
   * 车架号
   * @example 1494948
   */
  vin: string;
}

/** CrmMemberCardExChangeDto */
export interface CrmMemberCardExChangeDto {
  /**
   * 卡券名称
   * @example "充值卡"
   */
  cardName: string;
  /**
   * 卡券分类
   * @example "卡密"
   */
  cardType: string;
  /**
   * 兑换时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  exchangeTime: string;
  /**
   * 序号
   * @format int32
   * @example 1
   */
  rank: number;
  /**
   * 核销状态
   * @example 1
   */
  status: string;
  /**
   * 核销时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  verificationTime: string;
}

/** CrmMemberDataDto */
export interface CrmMemberDataDto {
  /**
   * 生日
   * @format date
   * @example "1999-01-01"
   */
  birthday: string;
  /**
   * 城市
   * @example "大连"
   */
  city: string;
  /**
   * 性别：0 未知， 1男， 1 女
   * @format int32
   * @example 1
   */
  gender: number;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 用户手机号码
   * @example 18888888888
   */
  mobile: string;
  /**
   * 用户昵称或网络名称
   * @example "tom"
   */
  nickname: string;
}

/** CrmMemberDetailDto */
export interface CrmMemberDetailDto {
  /**
   * 创建时间
   * @format date-time
   * @example "2023-04-10 12:00:00"
   */
  addTime: string;
  /** 用户头像图片 */
  avatar: string;
  /**
   * 是否为一般会员，0：是 1：否
   * @format int32
   * @example 0
   */
  isCommonMember: number;
  /**
   * 是否为中升内部员工，0：是 1：否
   * @format int32
   * @example 0
   */
  isEmployee: number;
  /**
   * 是否为付费会员，0：是 1：否
   * @format int32
   * @example 0
   */
  isPayMember: number;
  /**
   * 是否为中升车主，0：中升车主 1：普通车主 2：都不是
   * @format int32
   * @example 0
   */
  isZsOwner: number;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 会员等级,枚举值
   * @example 0
   */
  memberLevel: string;
  /**
   * 可用积分
   * @format int32
   * @example 0
   */
  memberScore: number;
  /**
   * 用户手机号码
   * @example 18888888888
   */
  mobile: string;
  /**
   * 用户昵称或网络名称
   * @example "tom"
   */
  nickname: string;
  /** 默认门店 */
  store: string;
}

/** CrmMemberGoodsDto */
export interface CrmMemberGoodsDto {
  /**
   * 数量
   * @format int32
   * @example 1
   */
  count: number;
  /**
   * 货号
   * @example 15416656
   */
  goodsId: string;
  /**
   * 商品名称
   * @example "电脑"
   */
  goodsName: string;
  /** 商品图片 */
  goodsPicUrl: string;
  /**
   * 订单号
   * @example 15
   */
  orderId: string;
  /**
   * 订单小计
   * @example 1
   */
  orderSubtotalAmt: number;
  /**
   * 价格
   * @example 15
   */
  price: number;
  /**
   * 规格
   * @example "规格"
   */
  specs: string;
}

/** CrmMemberGoodsListDto */
export interface CrmMemberGoodsListDto {
  /**
   * 数量
   * @format int32
   * @example 15
   */
  count: number;
  /**
   * 货号
   * @example 15416656
   */
  goodsId: string;
  /**
   * 商品名称
   * @example "电脑"
   */
  goodsName: string;
  /** 商品图片 */
  goodsPicUrl: string;
  /**
   * 订单号
   * @example 15
   */
  orderId: string;
  /**
   * 价格
   * @example 15
   */
  price: number;
}

/** CrmMemberGrowValueChangeDto */
export interface CrmMemberGrowValueChangeDto {
  /**
   * 获取途径
   * @example "途径"
   */
  access: string;
  /**
   * 变更后成长值
   * @format int32
   * @example 500
   */
  afterChangeNum: number;
  /**
   * 变更量
   * @format int32
   * @example 100
   */
  changeNum: number;
  /**
   * 变更时间
   * @format date-time
   * @example "2023-03-01"
   */
  changeTime: string;
  /**
   * 序号
   * @format int32
   * @example 1
   */
  rank: number;
}

/** CrmMemberGrowValueVo */
export interface CrmMemberGrowValueVo {
  /**
   * 获取途径
   * @example "途径"
   */
  access?: string;
  /**
   * 变更时间结束
   * @example "2023-03-01 12:00:00"
   */
  endTime?: string;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 变更时间开始
   * @example "2023-03-01 12:00:00"
   */
  startTime?: string;
}

/** CrmMemberInfoDto */
export interface CrmMemberInfoDto {
  /**
   * 生日
   * @format date
   * @example "1999-01-01"
   */
  birthday: string;
  /**
   * 城市
   * @example "大连"
   */
  city: string;
  /**
   * 性别：0 未知， 1男， 1 女
   * @format int32
   * @example 1
   */
  gender: number;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 用户名称
   * @example "tom"
   */
  username: string;
}

/** CrmMemberInfoVo */
export interface CrmMemberInfoVo {
  /**
   * 绑定车辆
   * @example "辽B88888"
   */
  bindCar?: string;
  isAsc?: string;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 会员身份，枚举值
   * @example "commonMember"
   */
  memberType?: string[];
  /**
   * 用户手机号码
   * @example 18888888888
   */
  mobile?: string;
  orderByColumn?: string;
  /** @format int32 */
  pageNum?: number;
  /** @format int32 */
  pageSize?: number;
  /**
   * 姓名
   * @example "zhangsan"
   */
  username?: string;
}

/** CrmMemberLevelChangeDto */
export interface CrmMemberLevelChangeDto {
  /**
   * 变更后等级
   * @example 1
   */
  afterChangLevel: string;
  /**
   * 变更前等级
   * @example 1
   */
  beforeChangLevel: string;
  /**
   * 变更原因
   * @example "原因"
   */
  changeReason: string;
  /**
   * 变更时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  changeTime: string;
}

/** CrmMemberLevelSetDto */
export interface CrmMemberLevelSetDto {
  /**
   * 是否可以编辑 0：是 1：否
   * @format int32
   * @example 0
   */
  editType?: number;
  /**
   * id
   * @format int32
   * @example 0
   */
  id: number;
  /**
   * 等级
   * @example "VIP1"
   */
  level: string;
  /**
   * 等级达成条件
   * @format int32
   * @example 50
   */
  levelGoal: number;
  /**
   * 等级名称
   * @example "一星会员"
   */
  levelName: string;
}

/** CrmMemberListDto */
export interface CrmMemberListDto {
  /**
   * 绑定车辆
   * @example "辽B88888"
   */
  bindCar: string;
  /**
   * 是否为一般会员，0：是 1：否
   * @format int32
   * @example 0
   */
  isCommonMember: number;
  /**
   * 是否为中升内部员工，0：是 1：否
   * @format int32
   * @example 0
   */
  isEmployee: number;
  /**
   * 是否为付费会员，0：是 1：否
   * @format int32
   * @example 0
   */
  isPayMember: number;
  /**
   * 是否为中升车主，0：中升车主 1：普通车主 2：都不是
   * @format int32
   * @example 0
   */
  isZsOwner: number;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 会员等级
   * @example 1
   */
  memberLevel: string;
  /**
   * 可用积分
   * @format int32
   * @example 0
   */
  memberScore: number;
  /**
   * 用户手机号码
   * @example 18888888888
   */
  mobile: string;
  /**
   * 用户昵称或网络名称
   * @example "tom"
   */
  nickname: string;
}

/** CrmMemberOrderDetailDto */
export interface CrmMemberOrderDetailDto {
  /**
   * 活动优惠金额
   * @example 15
   */
  activityDeductAmt: number;
  /**
   * 实付金额
   * @example 15
   */
  actualPrice: number;
  /**
   * 收货地址
   * @example "大连"
   */
  address: string;
  /**
   * 订单完成时间
   * @format date-time
   * @example "2023-01-01 12:00:00"
   */
  completeTime: string;
  /**
   * 自动确认收货时间
   * @format date-time
   * @example "2023-01-01 12:00:00"
   */
  confirmTime: string;
  /**
   * 收货人
   * @example "tom"
   */
  consignee: string;
  /**
   * 优惠券金额
   * @example 15
   */
  couponPrice: number;
  /**
   * 折扣金额
   * @example 15
   */
  deductAmt: number;
  /**
   * 运费金额
   * @example 15
   */
  freightPrice: number;
  /** 商品信息 */
  goodsInfoList: CrmMemberGoodsDto[];
  /**
   * 积分抵扣金额
   * @example 15
   */
  integralPrice: number;
  /**
   * 手机号码
   * @example 17666885599
   */
  mobile: string;
  /** 订单渠道 */
  orderChannel: string;
  /**
   * 订单号
   * @format int32
   * @example 15
   */
  orderId: number;
  /**
   * 订单金额
   * @example 15
   */
  orderPrice: number;
  /**
   * 订单状态
   * @format int32
   * @example 0
   */
  orderStatus: number;
  /**
   * 下单时间
   * @format date-time
   * @example "2023-01-01 12:00:00"
   */
  orderTime: string;
  /**
   * 付款时间
   * @format date-time
   * @example "2023-01-01 12:00:00"
   */
  payTime: string;
  /**
   * 支付方式
   * @example "微信"
   */
  payType: string;
  /**
   * 配送方式
   * @example "物流"
   */
  sendType: string;
  /**
   * 物流单号
   * @example 15961565169
   */
  shipSn: string;
  /**
   * 订单类型
   * @format int32
   * @example 0
   */
  type: number;
}

/** CrmMemberOrderListDto */
export interface CrmMemberOrderListDto {
  /**
   * 活动优惠金额
   * @example 1
   */
  activityDeductAmt: number;
  /**
   * 实付金额
   * @example 1
   */
  actualPrice: number;
  /**
   * 订单完成时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  completeTime: string;
  /**
   * 优惠券金额
   * @example 1
   */
  couponPrice: number;
  /**
   * 折扣金额
   * @example 1
   */
  deductAmt: number;
  /**
   * 运费金额
   * @example 1
   */
  freightPrice: number;
  /** 商品信息 */
  goodsInfoList: CrmMemberGoodsListDto[];
  /**
   * 积分抵扣金额
   * @example 1
   */
  integralPrice: number;
  /**
   * 订单渠道
   * @example "小程序"
   */
  orderChannel: string;
  /**
   * 订单号
   * @format int32
   * @example 15
   */
  orderId: number;
  /**
   * 订单金额
   * @example 1
   */
  orderPrice: number;
  /**
   * 订单状态
   * @format int32
   * @example 1
   */
  orderStatus: number;
  /**
   * 下单时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  orderTime: string;
  /**
   * 付款时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  payTime: string;
}

/** CrmMemberOrderListVo */
export interface CrmMemberOrderListVo {
  /**
   * 下单时间结束
   * @example "2023-03-01 12:00:00"
   */
  endTime?: string;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 订单号
   * @example 1
   */
  orderId?: string;
  /**
   * 下单时间开始
   * @example "2023-03-01 12:00:00"
   */
  startTime?: string;
}

/** CrmMemberRightInterest */
export interface CrmMemberRightInterest {
  /**
   * 发放行为描述
   * @example "成为中升车主"
   */
  avtionBehave: string;
  behaveType?: string;
  /** @format date-time */
  createTime?: string;
  /**
   * 有效期结束时间
   * @format date-time
   * @example "2023-04-01 12:00:00"
   */
  endTime: string;
  /**
   * id
   * @format int32
   * @example 0
   */
  id: number;
  /**
   * 有效期开始时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  startTime: string;
  /**
   * 状态，0-生效,1-失效
   * @example 0
   */
  status: string;
  /**
   * 权益类型
   * @example "卡券"
   */
  type: string;
}

/** CrmMemberRightInterestDto */
export interface CrmMemberRightInterestDto {
  /**
   * 发放行为描述
   * @example "成为中升车主"
   */
  avtionBehave: string;
  /**
   * 有效期结束时间
   * @format date-time
   * @example "2023-04-01 12:00:00"
   */
  endTime: string;
  /**
   * id
   * @format int32
   * @example 0
   */
  id: number;
  /**
   * 有效期开始时间
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  startTime: string;
  /**
   * 状态，0-生效,1-失效
   * @example 0
   */
  status: string;
  /**
   * 权益类型
   * @example "卡券"
   */
  type: string;
}

/** CrmMemberScoreChangeDto */
export interface CrmMemberScoreChangeDto {
  /**
   * 获取途径
   * @example "获取途径"
   */
  access: string;
  /**
   * 变更后积分总量
   * @format int32
   * @example 100
   */
  afterChangeNum: number;
  /**
   * 变更量
   * @format int32
   * @example 100
   */
  changeNum: number;
  /**
   * 变更类型
   * @example 1
   */
  changeType: string;
  /**
   * 变更时间开始
   * @format date-time
   * @example "2023-03-01 12:00:00"
   */
  createTime?: string;
  /**
   * 序号
   * @format int32
   * @example 1
   */
  rank: number;
  /**
   * 积分归属
   * @example "积分归属"
   */
  scoreBelong: string;
}

/** CrmMemberScoreVo */
export interface CrmMemberScoreVo {
  /**
   * 变更量
   * @format int32
   * @example 500
   */
  changeNum?: number;
  /**
   * 变更类型
   * @example "类型"
   */
  changeType?: string;
  /**
   * 变更时间结束
   * @example "2023-03-01 12:00:00"
   */
  endTime?: string;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
  /**
   * 变更时间开始
   * @example "2023-03-01 12:00:00"
   */
  startTime?: string;
}

/** CrmMemberUserInfoDto */
export interface CrmMemberUserInfoDto {
  /** 个人信息 */
  crmMemberInfoDto: CrmMemberInfoDto;
  /** 收货地址列表 */
  userAddressDtoList: CrmMemberAddressDto[];
  /** 车辆信息列表 */
  userCarInfoList: CrmMemberCarInfoDto[];
}

/** CrmUpdateMemberInfoVo */
export interface CrmUpdateMemberInfoVo {
  /**
   * 生日
   * @format date
   * @example "1999-01-01"
   */
  birthday: string;
  /**
   * 城市
   * @example "大连"
   */
  city: string;
  /**
   * 性别：0 未知， 1男， 1 女
   * @format int32
   * @example 1
   */
  gender: number;
  /**
   * 会员id
   * @format int32
   * @example 1
   */
  memberId: number;
}

/** MemberGrowValueVo */
export interface MemberGrowValueVo {
  /** 发放行为描述 */
  avtionBehave?: string;
  /**
   * 创建时间
   * @format date-time
   */
  createTime?: string;
  /** 获取成长值 */
  gainValue?: string;
  /**
   * id
   * @format int32
   */
  id?: number;
  /** 状态，0-启用,1-弃用 */
  status?: string;
  /** 发放类型 */
  type?: string;
}

/** R */
export interface R {
  /** @format int32 */
  errno?: number;
  data?: object;
  errmsg?: string;
}

/** UpdateGrowValueVo */
export interface UpdateGrowValueVo {
  gainValue?: string;
  /**
   * id
   * @format int32
   */
  id?: number;
}

/** UpdateLevelRuleBO */
export interface UpdateLevelRuleBO {
  /**
   * 主键id
   * @format int32
   */
  id?: number;
  /**
   * 等级达成条件
   * @format int32
   */
  levelGoal?: number;
}

/** R«CrmCardsDetailRespVo» */
export interface RCrmCardsDetailRespVo {
  /** @format int32 */
  errno?: number;
  data?: CrmCardsDetailRespVo;
  errmsg?: string;
}

/** R«CrmMemberDataDto» */
export interface RCrmMemberDataDto {
  /** @format int32 */
  errno?: number;
  data?: CrmMemberDataDto;
  errmsg?: string;
}

/** R«CrmMemberDetailDto» */
export interface RCrmMemberDetailDto {
  /** @format int32 */
  errno?: number;
  data?: CrmMemberDetailDto;
  errmsg?: string;
}

/** R«CrmMemberOrderDetailDto» */
export interface RCrmMemberOrderDetailDto {
  /** @format int32 */
  errno?: number;
  data?: CrmMemberOrderDetailDto;
  errmsg?: string;
}

/** R«CrmMemberUserInfoDto» */
export interface RCrmMemberUserInfoDto {
  /** @format int32 */
  errno?: number;
  data?: CrmMemberUserInfoDto;
  errmsg?: string;
}

/** R«List«CrmMemberLevelSetDto»» */
export interface RListCrmMemberLevelSetDto {
  /** @format int32 */
  errno?: number;
  data?: CrmMemberLevelSetDto[];
  errmsg?: string;
}

/** R«List«CrmMemberRightInterestDto»» */
export interface RListCrmMemberRightInterestDto {
  /** @format int32 */
  errno?: number;
  data?: CrmMemberRightInterestDto[];
  errmsg?: string;
}

/** R«List«MemberGrowValueVo»» */
export interface RListMemberGrowValueVo {
  /** @format int32 */
  errno?: number;
  data?: MemberGrowValueVo[];
  errmsg?: string;
}

/** R«boolean» */
export interface RBoolean {
  /** @format int32 */
  errno?: number;
  data?: boolean;
  errmsg?: string;
}

/** TableDataInfo«CrmGetCardsListRespVo» */
export interface TableDataInfoCrmGetCardsListRespVo {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmGetCardsListRespVo[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmGetCardsRecordListRespVo» */
export interface TableDataInfoCrmGetCardsRecordListRespVo {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmGetCardsRecordListRespVo[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmMemberCardExChangeDto» */
export interface TableDataInfoCrmMemberCardExChangeDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmMemberCardExChangeDto[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmMemberGrowValueChangeDto» */
export interface TableDataInfoCrmMemberGrowValueChangeDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmMemberGrowValueChangeDto[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmMemberLevelChangeDto» */
export interface TableDataInfoCrmMemberLevelChangeDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmMemberLevelChangeDto[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmMemberListDto» */
export interface TableDataInfoCrmMemberListDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmMemberListDto[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmMemberOrderListDto» */
export interface TableDataInfoCrmMemberOrderListDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmMemberOrderListDto[];
  /** @format int64 */
  total?: number;
}

/** TableDataInfo«CrmMemberScoreChangeDto» */
export interface TableDataInfoCrmMemberScoreChangeDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmMemberScoreChangeDto[];
  /** @format int64 */
  total?: number;
}

export type ExportChooseUsingPostPayload = number[];

/** @format int32 */
export type LevelChangeUsingPostPayload = number;

export type OrderDetailUsingPostPayload = string;

export type LevelUpdateUsingPostPayload = UpdateLevelRuleBO[];

export interface CrmBelongSelectReqDto {
    /** @format int32 */
    pageNum?: number;
    /** @format int32 */
    pageSize?: number;
}

export interface CrmBelongSelectRespDto {
    /** 成本归属id */
    belongCode?: string;
    /** 成本归属名称 */
    belongName?: string;
}

/** TableDataInfo«CrmBelongSelectRespDto» */
export interface TableDataInfoCrmBelongSelectRespDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  rows?: CrmBelongSelectRespDto[];
  /** @format int64 */
  total?: number;
}

export interface CrmBelongAddReqDto {
  /** 成本归属id */
  belongCode?: string;
  /** 成本归属名称 */
  belongName?: string;
}

export interface CrmBelongDeleteReqDto {
  /** 成本归属id */
  belongCode?: string;
}

export interface CrmBelongUpdateReqDto {
  /** 成本归属id */
  belongCode?: string;
  /** 成本归属名称 */
  belongName?: string;
}

export interface SysDeptment {
  /** 主键id */
  id: string;
  /** 部门id */
  deptId: string;
  /** 父部门id */
  parentId: string;
  /** 部门图标 */
  deptIcon?: string;
  /** 部门名称 */
  deptName: string;
  /** 部门类型 */
  deptType?: string;
  /** 显示顺序 */
  orderNum?: number;
  /** 负责人 */
  leader?: string;
  /** 大区 */
  region?: string;
  /** 省份 */
  province?: string;
  /** 城市 */
  city?: string;
  /** 坐标经度 */
  longitude?: string;
  /** 坐标维度 */
  dimension?: string;
  /** 节点 */
  node?: string;
  /** 联系电话 */
  phone?: string;
  /** 邮箱 */
  email?: string;
  /** 部门状态（0正常 1停用） */
  status?: string;
  /** 子节点 */
  childNode?: [];
}

/** R«List«SysDeptment»» */
export interface RListSysDeptment {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  data?: SysDeptment[];
}

export interface CrmDepartMentAddReqDto {
  /** 部门名称 */
  deptName: string;
  /** 部门id */
  deptId: string;
  /** 节点 */
  node?: string;
  /** 部门类型(0-部门，1-经销店) */
  deptType: string;
  /** 大区 */
  region?: string;
  /** 省份 */
  province?: string;
  /** 城市 */
  city?: string;
  /** 坐标经度 */
  longitude?: string;
  /** 坐标维度 */
  dimension?: string;
  /** 地址 */
  checkedAddress?: string;
  /** 父部门id */
  parentId?: string;
}

export interface CrmDepartMentUpdateReqDto {
  /** 主键id */
  id: string;
  /** 部门名称 */
  deptName: string;
  /** 部门id */
  deptId: string;
  /** 节点 */
  node?: string;
  /** 部门类型(0-部门，1-经销店) */
  deptType: string;
  /** 大区 */
  region?: string;
  /** 省份 */
  province?: string;
  /** 城市 */
  city?: string;
  /** 坐标经度 */
  longitude?: string;
  /** 坐标维度 */
  dimension?: string;
  /** 父部门id */
  parentId?: string;
  /** 地址 */
  checkedAddress?: string;
  /** 更新者 */
  updateBy?: string;
}

export interface CrmDepartMentGetOneReqDto {
  /** 主键id */
  id: string;
  /** 部门id */
  deptId?: string;
}

export interface CrmDepartMentGetOneRespDto {
  /** 主键id */
  id: string;
  /** 部门名称 */
  deptName: string;
  /** 部门id */
  deptId: string;
  /** 节点 */
  node?: string;
  /** 部门类型(0-部门，1-经销店) */
  deptType: string;
  /** 大区 */
  region?: string;
  /** 省份 */
  province?: string;
  /** 城市 */
  city?: string;
  /** 坐标经度 */
  longitude?: string;
  /** 坐标维度 */
  dimension?: string;
  /** 地址 */
  checkedAddress?: string;
  /** 父部门id */
  parentId?: string;
}

/** R«CrmDepartMentGetOneRespDto» */
export interface RCrmDepartMentGetOneRespDto {
  /** @format int32 */
  errno?: number;
  errmsg?: string;
  data?: CrmDepartMentGetOneRespDto;
}

export interface CrmDepartMentDeleteReqDto {
  /** 主键id */
  id: string;
  /** 部门id */
  deptId: string;
}
