import { Enum } from '@/utils/enum/Enum'


/**
 * 数据状态枚举
 */
export const bizStatusEnum = new Enum()
  .add('Deleted', '删除', 3)
  .add('Freezed', '冻结', 2)
  .add('Normal', '正常', 1)

/**
 * 积分类型枚举
 */
export const bonusActionEnum = new Enum()
  .add('BonusSum', '全部', 2)
  .add('Cost', '消费积分', 999997)
  .add('CostMall', '消费积分', 3)
  .add('Manual', '手动调整', 4)
  .add('Game', '游戏发放积分', 5)
  .add('Lottery', '抽奖发放积分', 6)
  .add('SignIn', '签到发放积分', 7)
  .add('Activity', '参与活动发放积分', 8)
  .add('Groupon', '参与团购发放积分', 9)
  .add('NewUser', '新用户奖励积分', 10)
  .add('MobileVeryCode', '手机验证奖励', 11)
  .add('PersonInfo', '完善个人资料', 12)
  .add('Question', '回答问卷', 13)
  .add('Comment', '发表评论', 17)
  .add('UseCoupon', '使用优惠券', 18)
  .add('UseGrouponCoupon', '使用团购券', 19)
  .add('GiftReturn', '礼品返还', 21)
  .add('FullGift', '满赠赠送积分', 22)
  .add('PromotionReward', '促销奖励', 23)
  .add('MemberRights', '会员权益', 24)
  .add('TaskReward', '任务奖励', 25)
  .add('MergeMallCard', '微信合并会员卡', 100)
  .add('Gift_Redu', '礼品兑换', 1000)
  .add('Product_Redu', '积分抵商品', 1001)
  .add('Activity_Redu', '活动扣积分', 1002)
  .add('Game_Redu', '积分游戏', 1003)
  .add('ParkCoupon_Redu', '积分换停车券', 1004)
  .add('CashCoupon_Redu', '积分换现金券', 1005)
  .add('MovieTicket_Redu', '积分换电影票', 1006)
  .add('ProductReservation_Redu', '畅销商品预定', 1007)
  .add('ServiceReservation_Redu', '服务预定', 1008)
  .add('ParkFee_Redu', '积分抵停车费', 1009)
  .add('Groupon_Redu', '积分抵团购', 1010)
  .add('Auction_Redu', '竞拍', 1011)
  .add('Lottery_Redu', '抽奖积分兑换', 1022)
  .add('BonusClear_Redu', '积分清零', 1023)
  .add('FullGift_Redu', '满赠扣除积分', 1024)
  .add('Cost_Rede', '积分抵线下消费', 1025)
  .add('ResBookingSeat_Redu', '订座扣减积分', 1026)
  .add('ResQueue_Redu', '排号扣减积分', 1027)
  .add('ParkFeeMianmi_Redu', '积分免密抵停车费', 1028)
  .add('BonusCoupon_Redu', '积分换券', 1029)
  .add('Activity_Redu_Return', '活动退积分', 2100)
  .add('Cost_Return', '退货退积分', 2101)
  .add('Product_Redu_Return', '积分抵商品退还', 2102)
  .add('FullGift_Return', '满赠赠送退还积分', 2103)
  .add('FullGift_Redu_Return', '满赠扣除退还积分', 2104)
  .add('ResBookingSeat_Redu_Return', '订座退积分', 2105)
  .add('ResQueue_Redu_Return', '排号退积分', 2106)
  .add('ParkFee_Redu_Return', '积分抵停车费退还', 2017)
  .add('ParkFeeMianmi_Redu_Return', '积分免密抵停车费退还', 2018)
  .add('Others', '其他', 2000)
  .add('OffLine', '线下积分', 2001)
  .add('PromotionReward_Return', '促销奖励退还', 2024)
  .add('COMMUNITY_ACTIVITY', '社群活动', 2201)
  .add('IDENTITY_VERIFICATION', '身份认证', 2202)
  .add('OFFLINE_EVENT', '线下活动', 2203)
  .add('COMMUNITY_ACTIVITY_RETURN', '社群活动退还', 2251)
  .add('IDENTITY_VERIFICATION_RETURN', '身份认证退还', 2252)
  .add('OFFLINE_EVENT_RETURN', '线下活动退还', 2253)



  /**
 * 消费积分规则层级枚举
 */
export const consumeBonusRuleEnum = new Enum()
.add('Mall', '项目层', 1)
.add('Commercial', '业态层', 2)
.add('Shop', '商户层', 3)

/**
 * 积分计算方式枚举
 */
export const bonusComputingModeEnum = new Enum()
  .add('Rounding', '四舍五入', 1)
  .add('CarryOn', '向上取整', 2)
  .add('LostSmallNum', '舍弃小数', 3)


  /**
   * 消费积分活动规则-其它条件限制的类型枚举
   */
export const externalSystemTypeEnum = new Enum()
  .add("IMS","猫酷IMS规则",2)
  /**
   * 导出任务状态
   */
export const exportStatusEnum = new Enum()
.add("Wait","待生成",0)
.add("Runing","生成中",1)
.add("Finished","已生成",2)
.add("Error","生成失败",3)

//消费积分明细里的录入渠道
export const channelsEnum = new Enum()
  // 0: "未配置",
  .add("POS_BOX","posbox",1)
  .add("BIG_POS","扫码积分",2)
  .add("CRM_RECORD","客服台积分",3)
  .add("PHOTO_BONUS","拍照积分",4)
  .add("POS","pos机",5)
  .add("CRM","线下CRM",6)
  .add("ALI_PAY","口碑",7)
  .add("PA_PAY","平安付",8)
  .add("MEI_TUAN","点评",9)
  .add("TMALL_CLOUD_MALL","天猫云MALL",10)
  .add("WEI_XIN_MALL","微信商圈",11)
  .add("BONUS_MALL","积分商城",12)
  .add("PAY_BILL","买单",13)
  .add("YUNSHANFU","云闪付商圈",14)
  .add("AIPHOTOBONUS","AI识别拍照积分",15)
/*2026-01-19新增*/
  .add("MPSUPPLEMENT","后台补录",101)
  .add("PROPERTY","物业",102)
  .add("BUSINESS","商业",103)
  .add("REALESTATE","地产",104)
  .add("WINEPIPE","酒管",105)

//禁止增加积分（其他）
export const addpointchannelsEnum = new Enum()
  .add("Others", "其他", 2000)
  .add("SignIn", "签到发放积分", 7)
  .add("NewUser", "新用户奖励积分", 10)
  .add("PersonInfo", "完善个人资料", 12)
  .add("Question", "回答问卷", 13)
  .add("Game", "游戏发放积分", 5)
  .add("Lottery", "抽奖发放积分", 6)
  .add("PromotionReward", "促销奖励", 23)
  .add("FullGift", "满赠赠送积分", 22)
  .add("AlipayBonus", "支付宝专用金奖励积分", 102)
  .add("ExchangeGoldCoin", "兑换获得金币", 27)
  .add("OffLine", "线下积分", 2001)
  .add("ThirdPartySignIn", "第三方签到积分", 26)
  .add("MobileVeryCode", "手机验证奖励", 11)
  .add("Activity", "参与活动发放积分", 8)
  .add("Groupon", "参与团购发放积分", 9)
  .add("Comment", "发表评论", 17)
  .add("UseCoupon", "使用优惠券", 18)
  .add("UseGrouponCoupon", "使用团购券", 19)

//禁止使用积分
export const usepointchannelEnum = new Enum()
  .add("Others", "其他", 2000)
  .add("OfflineConsumption", "积分抵线下消费", 1025)
  .add("BonusGame", "积分游戏", 1003)
  .add("LotteryExchange", "抽奖积分兑换", 1022)
  .add("ActivityDeduction", "活动扣积分", 1002)
  .add("GrouponDeduction", "积分抵团购", 1010)
  .add("GiftExchange", "礼品兑换", 1000)
  .add("ECommerce", "电商", 1001)
  .add("MovieTicket", "积分换电影票", 1006)
  .add("ParkingFee", "积分抵停车费", 1009)
  .add("PaymentDeduction", "买单金额抵扣", 1034)
  .add("ItemRental", "物品租借抵扣", 1035)
  .add("FullGiftDeduction", "满赠扣除积分", 1024)
  .add("PaidMemberRefund", "付费会员退款退权益", 2028)
  .add("GoldCoinExchange", "兑换金币", 1033)
  .add("MemberGiftStationDeduction", "会员礼品站抵扣", 1036)
  .add("OffLine", "线下积分", 2001)
  .add("ParkingCoupon", "积分换停车券", 1004)
  .add("CashCoupon", "积分换现金券", 1005)
  .add("ReserveParking", "预定车位", 1031)
  .add("ExtendParkingReservation", "延长预约车位", 1032)
  .add("ProductReservation", "畅销商品预定", 1007)
  .add("ServiceReservation", "服务预定", 1008)
  .add("ParkingFeePasswordless", "积分免密抵停车费", 1028)
