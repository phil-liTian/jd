import customMsgKey from './custom_msg'

/**
 * 订阅消息配置——团购(100~199)
 */
const msgKeyConfigTuan = [
  {
    key: 100,
    value: {
      moduleLabel: 'group',
      nodeLabel: 'createOrder',
      desc: '团购下单页面点击下单按钮时',
    },
  },
  {
    key: 101,
    value: {
      moduleLabel: 'group',
      nodeLabel: 'tuan_start_remind',
      desc: '开团提醒',
    },
  },
  {
    key: 102,
    value: {
      moduleLabel: 'group',
      nodeLabel: 'tuan_place_order',
      desc: '点击支付（拼团）',
    },
  },
]

/**
 * 订阅消息配置——用户中心(200~299)
 */
const msgKeyConfigMember = [
  {
    key: 200,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'openCard',
      desc: '会员在开卡页面点击提交按钮时',
    },
  },
  {
    key: 201,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'bindCard',
      desc: '会员在绑卡页面点击提交按钮时',
    },
  },
  {
    key: 203,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'userCenter_bonusDetail',
      desc: '点击积分明细入口时',
    },
  },
  {
    key: 204,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'userCenter_memberUpgrade',
      desc: '点击升级攻略',
    },
  },
]

/**
 * 订阅消息配置——车场(300~399)
 */
const msgKeyConfigPark = [
  {
    key: 300,
    value: {
      moduleLabel: 'park',
      nodeLabel: 'chargeDetailConfirm',
      desc: '缴费详情页 确认支付按钮',
    },
  },
  {
    key: 301,
    value: {
      moduleLabel: 'park',
      nodeLabel: 'bindCarConfirm',
      desc: '绑车添加车辆下方确认按钮',
    },
  },
  // {
  //   key: 302,
  //   value: {
  //     moduleLabel: 'park',
  //     nodeLabel: 'orderPayResult',
  //     desc: '支付完成页面'
  //   }
  // }
]

/**
 * 订阅消息配置——电商(400~499)
 */
const msgKeyConfigShopping = [
  {
    key: 400,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'mixed_order_pay',
      desc: '自提+物流订单去支付',
    },
  },
  {
    key: 401,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'pickup_order_pay',
      desc: '纯自提订单去支付',
    },
  },
  {
    key: 402,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'logistics_order_pay',
      desc: '纯物流订单去支付',
    },
  },
  {
    key: 403,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'group_order_pay',
      desc: '拼团订单去支付',
    },
  },
  {
    key: 404,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'apply_refund',
      desc: '申请退款提交申请',
    },
  },
  {
    key: 405,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'sale_remind',
      desc: '开售提醒',
    },
  },
]

/**
 * 订阅消息配置——积分(500~599)
 */
const msgKeyConfigPoint = [
  {
    key: 500,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'normal_point_upload',
      desc: '普通拍照积分提交',
    },
  },
  {
    key: 501,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'ai_auto_point_upload',
      desc: 'AI拍照积分的自动审核提交',
    },
  },
  {
    key: 502,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'ai_self_point_upload',
      desc: 'AI拍照积分的人工审核提交',
    },
  },
  {
    key: 503,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'userCard_bonusDetail',
      desc: '会员卡片中查看积分明细',
    },
  },
]
/**
 * 订阅消息配置——储值卡(600~699)
 */
const msgKeyConfigStoreCard = [
  {
    key: 600,
    value: {
      moduleLabel: 'prevaluecard',
      nodeLabel: 'cardbuy',
      desc: '储值卡购卡',
    },
  },
  {
    key: 601,
    value: {
      moduleLabel: 'prevaluecard',
      nodeLabel: 'cardrecharge',
      desc: '储值卡充值',
    },
  },
  {
    key: 602,
    value: {
      moduleLabel: 'prevaluecard',
      nodeLabel: 'cardgift',
      desc: '转赠',
    },
  },
]
/*
 * 订阅消息配置——付费会员(700~799)
 */
const msgKeyConfigPayvip = [
  {
    key: 700,
    value: {
      moduleLabel: 'vip',
      nodeLabel: 'vip_paysuccess',
      desc: '购买付费会员',
    },
  },
]
/**
 * 订阅消息配置——积分换礼(800~899)
 */
const msgKeyConfigGift = [
  {
    key: 800,
    value: {
      moduleLabel: 'gift_bonus',
      nodeLabel: 'exchange_success_liteApp',
      desc: '积分换礼兑换',
    },
  },
  {
    key: 801,
    value: {
      moduleLabel: 'gift_bonus',
      nodeLabel: 'arrival_notice_liteapp',
      desc: '积分换礼到货通知',
    },
  },
]
/**
 * 订阅消息配置——邀请有礼(900~999)
 */
const msgKeyConfigInviteReward = [
  {
    key: 900,
    value: {
      moduleLabel: 'InviteActivity',
      nodeLabel: 'InviteActivityAward_LiteApp',
      desc: '邀请有礼',
    },
  },
]

// 订阅消息配置
const msgKeyConfig = [
  ...msgKeyConfigTuan,
  ...msgKeyConfigMember,
  ...msgKeyConfigPark,
  ...msgKeyConfigShopping,
  ...msgKeyConfigPoint,
  ...msgKeyConfigStoreCard,
  ...msgKeyConfigGift,
  ...msgKeyConfigInviteReward,
  ...msgKeyConfigPayvip,

  ...customMsgKey, // 定制_消息订阅，放到最后
]

export default msgKeyConfig
