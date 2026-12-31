/**
 * 订单统计数据类型
 */
export interface OrderStatistics {
  /** 商户ID */
  ShopID: number
  /** 商户名称 */
  ShopName: string
  /** 订单应付总额 */
  TotalPrice: number
  /** 退款总额 */
  ReturnTotalPrice: number
  /** 订单笔数 */
  OrderCount: number
  /** 订单人数 */
  OrderPerson: number
  /** 退款订单笔数 */
  ReturnOrderCount: number
  /** 退款订单人数 */
  ReturnOrderPerson: number
  /** 优惠券优惠金额 */
  CouponPromotion_Price: number
  /** 秒杀优惠金额 */
  SeckillPromotion_Price: number
  /** 满减优惠金额 */
  MoneyOffPromotion_Price: number
  /** 拼团优惠金额 */
  GroupPromotion_Price: number
  /** 会员优惠金额 */
  MemberPromotion_Price: number
  /** 勋章优惠金额 */
  MedalPromotion_Price: number
  /** 抖音优惠金额 */
  TiktokPromotion_Price: number
  /** 积分抵现金额 */
  PointsCashPromotion_Price: number
  /** 补差总额 */
  SC_Price: number
  /** 商户实收总额 */
  ShopTotalPrice: number
  /** 京东运费 */
  JDPostFee: number
  /** 京东实付运费 */
  JDPaidPostFee: number
  /** 普通运费 */
  PostFee: number
  /** 运费退款 */
  ReturnPostFee: number
  /** 成本总价 */
  CostPrice: number
}

/**
 * 订单统计响应数据
 */
export interface OrderStatisticsResponse {
  /** 列表数据 */
  PageList: OrderStatistics[]
  /** 总计数据 */
  TotalData: OrderStatistics
  /** 总数 */
  Count: number
}

/**
 * 搜索表单类型
 */
export interface SearchForm {
  /** 商场ID */
  MallID?: number
  /** 商户ID */
  ShopID?: number
  /** 时间类型：1近7天 2近30天 3自然月 4自然日 5自定义时段 */
  timeType: number
  /** 订单日期 */
  orderDate?: string
  /** 完成日期 */
  completeDate?: string
  /** 订单状态 */
  OrderStatus?: number
  /** 页码 */
  pageIndex: number
  /** 每页数量 */
  pageSize: number
}

/**
 * 汇总数据类型
 */
export interface Summary {
  /** 交易总额 */
  totalAmount: string
  /** 实收总额 */
  actualAmount: string
  /** 退款总额 */
  refundAmount: string
  /** 优惠总额 */
  discountAmount: string
}