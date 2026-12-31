/**
 * 支付方式枚举
 * PayType Enum for Payment Methods
 */

// 支付方式常量定义
const PayType = {
  // 传统支付方式
  CASH: 1,                    // 现金
  ALIPAY: 2,                  // 支付宝
  WEIXIN: 3,                  // 微信
  BANK_CARD: 4,               // 银行卡
  PA_PAY: 5,                  // 平安付
  MEITUAN: 6,                 // 点评
  OTHER: 7,                   // 其他
  QQ_PAY: 8,                  // QQ钱包
  UNIONPAY: 9,                // 银联云支付
  CHECK: 10,                  // 支票
  STORED_CARD: 11,            // 储值卡
  COUPON: 12,                 // 优惠券
  BAI_TIAO: 13,               // 白条
  YUNSHANFU: 14,              // 云闪付支付
  DCEP: 15,                   // 数字人民币
  VISA: 16,                   // Visa卡
  MASTER: 17,                 // 万事达卡
  AMEX: 18,                   // 运通卡

  // 新增支付方式
  HUABEI: 19,                 // 花呗
  JD_PAY: 20,                 // 京东支付
  SUNING_PAY: 21,             // 苏宁支付
  BEST_PAY: 22,               // 翼支付
  CMP_PAY: 23,                // 和包支付
  YEE_WALLET: 24,             // 壹钱包
  BAIDU_WALLET: 25,           // 百度钱包
  MEITUAN_PAY: 26,            // 美团支付
  LAKALA: 27,                 // 拉卡拉支付
  KUAI_QIAN: 28,              // 快钱支付
  LIANLIAN_PAY: 29,           // 连连支付
  YEE_PAY: 30,                // 易宝支付
  CHINA_PNR: 31,              // 汇付天下
  APPLE_PAY: 32,              // Apple Pay
  GOOGLE_PAY: 33,             // Google Pay
  SAMSUNG_PAY: 34,            // Samsung Pay
  HUAWEI_PAY: 35,             // Huawei Pay
  MI_PAY: 36,                 // 小米支付
  OPPO_PAY: 37,               // OPPO钱包
  VIVO_PAY: 38,               // vivo钱包
  CMB_PAY: 39,                // 招商银行一网通
  ICBC_PAY: 40,               // 工商银行e支付
  CCB_PAY: 41,                // 建设银行龙支付
  ABC_PAY: 42,                // 农业银行掌银
  BOC_PAY: 43,                // 中国银行缤纷生活
  BCOMM_PAY: 44,              // 交通银行买单吧
  CITIC_PAY: 45,              // 中信银行动卡空间
  SPDB_PAY: 46,               // 浦发银行浦大喜奔
  PAB_PAY: 47,                // 平安银行口袋银行
  CIB_PAY: 48,                // 兴业银行好兴动
  CMBC_PAY: 49,               // 民生银行全民生活
  CEB_PAY: 50,                // 光大银行阳光惠生活
}

// 支付方式描述映射
const PayTypeDesc = {
  [PayType.CASH]: '现金',
  [PayType.ALIPAY]: '支付宝',
  [PayType.WEIXIN]: '微信',
  [PayType.BANK_CARD]: '银行卡',
  [PayType.PA_PAY]: '平安付',
  [PayType.MEITUAN]: '点评',
  [PayType.OTHER]: '其他',
  [PayType.QQ_PAY]: 'QQ钱包',
  [PayType.UNIONPAY]: '银联云支付',
  [PayType.CHECK]: '支票',
  [PayType.STORED_CARD]: '储值卡',
  [PayType.COUPON]: '优惠券',
  [PayType.BAI_TIAO]: '白条',
  [PayType.YUNSHANFU]: '云闪付支付',
  [PayType.DCEP]: '数字人民币',
  [PayType.VISA]: 'Visa卡',
  [PayType.MASTER]: '万事达卡',
  [PayType.AMEX]: '运通卡',
  [PayType.HUABEI]: '花呗',
  [PayType.JD_PAY]: '京东支付',
  [PayType.SUNING_PAY]: '苏宁支付',
  [PayType.BEST_PAY]: '翼支付',
  [PayType.CMP_PAY]: '和包支付',
  [PayType.YEE_WALLET]: '壹钱包',
  [PayType.BAIDU_WALLET]: '百度钱包',
  [PayType.MEITUAN_PAY]: '美团支付',
  [PayType.LAKALA]: '拉卡拉支付',
  [PayType.KUAI_QIAN]: '快钱支付',
  [PayType.LIANLIAN_PAY]: '连连支付',
  [PayType.YEE_PAY]: '易宝支付',
  [PayType.CHINA_PNR]: '汇付天下',
  [PayType.APPLE_PAY]: 'Apple Pay',
  [PayType.GOOGLE_PAY]: 'Google Pay',
  [PayType.SAMSUNG_PAY]: 'Samsung Pay',
  [PayType.HUAWEI_PAY]: 'Huawei Pay',
  [PayType.MI_PAY]: '小米支付',
  [PayType.OPPO_PAY]: 'OPPO钱包',
  [PayType.VIVO_PAY]: 'vivo钱包',
  [PayType.CMB_PAY]: '招商银行一网通',
  [PayType.ICBC_PAY]: '工商银行e支付',
  [PayType.CCB_PAY]: '建设银行龙支付',
  [PayType.ABC_PAY]: '农业银行掌银',
  [PayType.BOC_PAY]: '中国银行缤纷生活',
  [PayType.BCOMM_PAY]: '交通银行买单吧',
  [PayType.CITIC_PAY]: '中信银行动卡空间',
  [PayType.SPDB_PAY]: '浦发银行浦大喜奔',
  [PayType.PAB_PAY]: '平安银行口袋银行',
  [PayType.CIB_PAY]: '兴业银行好兴动',
  [PayType.CMBC_PAY]: '民生银行全民生活',
  [PayType.CEB_PAY]: '光大银行阳光惠生活',
}


/**
 * 根据支付类型ID获取支付方式名称
 * @param {number} payTypeId 支付类型ID
 * @returns {string} 支付方式名称
 */
export const getPayTypeName = (payTypeId) => {
  return PayTypeDesc[payTypeId] || '未知支付方式'
}
