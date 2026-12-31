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
  .add('Signin_Forother', '第三方签到积分', 26)
  .add('Mallcoo_Gold', '兑换获得金币', 27)
  .add('Right_Center', '权益中心发放积分', 30)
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
  .add("MA", "MA规则", 2)
/**
 * 导出任务状态
 */
export const exportStatusEnum = new Enum()
  .add("Wait", "待生成", 0)
  .add("Runing", "生成中", 1)
  .add("Finished", "已生成", 2)
  .add("Error", "生成失败", 3)

/**
 * 支付方式
 */
export const payTypeEnum = new Enum()
  //.add("NONE", "未知", 0)
  .add("CASH", "现金", 1)
  .add("ALIPAY", "支付宝", 2)
  .add("WEIXIN", "微信", 3)
  .add("BANK_CARD", "银行卡", 4)
  .add("PAPAY", "平安付", 5)
  .add("MEITUAN", "点评", 6)
  .add("OTHER", "其他", 7)
  .add("QQPAY", "QQ钱包", 8)
  .add("UNIONPAY", "银联云支付", 9)
  .add("CHECK", "支票", 10)
  .add("STORED_CARD", "储值卡", 11)
  .add("COUPON", "优惠券", 12)
  .add("BaiTiao", "白条", 13)
  .add("Yunshanfu", "云闪付支付", 14)
  .add("DCEP", "数字人民币", 15)
  .add("Visa", "Visa卡", 16)
  .add("Master", "万事达卡", 17)
  .add("Ammer", "运通卡", 18)
  .add("Douyin", "抖音", 20)
