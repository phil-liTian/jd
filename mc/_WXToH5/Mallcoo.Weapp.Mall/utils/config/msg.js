const { customMsgKey } = require('./custom_msg')

/**
 * 订阅消息配置——团购(100~199)
 */
const msgKeyConfigTuan = [
  {
    key: 100,
    value: {
      moduleLabel: 'group',
      nodeLabel: 'createOrder',
      desc: '团购下单页面点击下单按钮时'
    }
  },
  {
    key: 101,
    value: {
      moduleLabel: 'group',
      nodeLabel: 'tuan_start_remind',
      desc: '开团提醒'
    }
  },
  {
    key: 102,
    value: {
      moduleLabel: 'group',
      nodeLabel: 'tuan_place_order',
      desc: '点击支付（拼团）'
    }
  }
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
      desc: '会员在开卡页面点击提交按钮时'
    }
  }, {
    key: 201,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'bindCard',
      desc: '会员在绑卡页面点击提交按钮时'
    }
  }, {
    key: 203,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'userCenter_bonusDetail',
      desc: '点击积分明细入口时'
    }
  }, {
    key: 204,
    value: {
      moduleLabel: 'member',
      nodeLabel: 'userCenter_memberUpgrade',
      desc: '升级攻略入口时'
    }
  },
  // 物品租借
  {
    key: 205,
    value: {
      moduleLabel: 'LeaseItem',
      nodeLabel: 'LeaseMessageRemind',
      desc: '点击立即租借按钮'
    }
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
      desc: '缴费详情页 确认支付按钮'
    }
  }, {
    key: 301,
    value: {
      moduleLabel: 'park',
      nodeLabel: 'bindCarConfirm',
      desc: '绑车添加车辆下方确认按钮'
    }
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
      desc: '自提+物流订单去支付'
    }
  }, {
    key: 401,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'pickup_order_pay',
      desc: '纯自提订单去支付'
    }
  }, {
    key: 402,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'logistics_order_pay',
      desc: '纯物流订单去支付'
    }
  }, {
    key: 403,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'group_order_pay',
      desc: '拼团订单去支付'
    }
  }, {
    key: 404,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'apply_refund',
      desc: '申请退款提交申请'
    }
  }, {
    key: 405,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'sale_remind',
      desc: '开售提醒'
    }
  }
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
      desc: '普通拍照积分提交'
    }
  }, {
    key: 501,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'ai_auto_point_upload',
      desc: 'AI拍照积分的自动审核提交'
    }
  }, {
    key: 502,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'ai_self_point_upload',
      desc: 'AI拍照积分的人工审核提交'
    }
  }, {
    key: 503,
    value: {
      moduleLabel: 'point',
      nodeLabel: 'userCard_bonusDetail',
      desc: '会员卡片中查看积分明细'
    }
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
      desc: '储值卡购卡'
    }
  }, {
    key: 601,
    value: {
      moduleLabel: 'prevaluecard',
      nodeLabel: 'cardrecharge',
      desc: '储值卡充值'
    }
  }, {
    key: 602,
    value: {
      moduleLabel: 'prevaluecard',
      nodeLabel: 'cardgift',
      desc: '转赠'
    }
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
      desc: '购买付费会员'
    }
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
      desc: '积分换礼兑换'
    }
  },
  {
    key: 801,
    value: {
      moduleLabel: 'gift_bonus',
      nodeLabel: 'arrival_notice_liteapp',
      desc: '积分换礼到货通知'
    }
  }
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
      desc: '邀请有礼'
    }
  },
  {
    key: 901,
    value: {
      moduleLabel: 'InviteActivity',
      nodeLabel: 'BeInviteActivityAward_LiteApp',
      desc: '接受邀请'
    }
  }
]
/**
 * 订阅消息配置——活动(1000~1099)
 */
const msgKeyConfigActivity = [
  {
    key: 1000,
    value: {
      moduleLabel: 'activity',
      nodeLabel: 'sign_start_remind',
      desc: '报名开始提醒'
    }
  },
  {
    key: 1001,
    value: {
      moduleLabel: 'activity',
      nodeLabel: 'activity_start_remind2',
      desc: '活动开始提醒'
    }
  },
  {
    key: 1002,
    value: {
      moduleLabel: 'activity',
      nodeLabel: 'activity_sign_remind',
      desc: '活动报名通知'
    }
  }
]

/**
 * 订阅消息配置——卡券(1100~1199)
 */
const msgKeyConfigCoupon = [
  {
    key: 1100,
    value: {
      moduleLabel: 'cardvoucher',
      nodeLabel: 'cardexpire',
      desc: '点击券包页面顶部‘订阅券提醒消息通知’提示栏时'
    }
  },
]
/**
 * 订阅消息配置——卡券(1200~1299)
 */
const msgKeyConfigSmartVend = [
  {
    key: 1200,
    value: {
      moduleLabel: 'SmartVend',
      nodeLabel: 'code_expire',
      desc: '兑换码到期'
    }
  }
]

/**
 * 订阅消息配置——勋章(1300~1399)
 */
const msgKeyConfigMedals = [
  {
    key: 1300,
    value: {
      moduleLabel: 'medal',
      nodeLabel: 'medals',
      desc: '查看勋章墙'
    }
  },
  {
    key: 1301,
    value: {
      moduleLabel: 'medal',
      nodeLabel: 'ClaimRewards',
      desc: '领取奖励'
    }
  }
]

/**
 * 订阅消息配置——AI票据(1400~1499)
 */
const msgKeyConfigAibonus = [
  {
    key: 1400,
    value: {
      moduleLabel: 'identification_ai',
      nodeLabel: 'PhotoBonus_Submit',
      desc: 'AI票据识别提交'
    }
  }, {
    key: 1401,
    value: {
      moduleLabel: 'identification_ai',
      nodeLabel: 'PhotoBonus_ToManual',
      desc: 'AI票据识别提交人工识别'
    }
  }, {
    key: 1402,
    value: {
      moduleLabel: 'identification_ai',
      nodeLabel: 'PhotoBonus_TakePhotoSubmit',
      desc: 'AI票据拍照首页拍票据的积分按钮'
    }
  }, {
    key: 1403,
    value: {
      moduleLabel: 'identification_ai',
      nodeLabel: 'PhotoBonus_ElectronicBillSubmit',
      desc: 'AI票据拍照首页订单截图上传按钮'
    }
  }
]

/**
 * 订阅消息配置——套餐大礼包(1500~1599)
 */
const msgKeyConfigGiftbag = [
  {
    key: 1500,
    value: {
      moduleLabel: 'giftbag',
      nodeLabel: 'giftbag_buysuccess',
      desc: '礼包发放成功通知'
    }
  }
]
/**
 * 订阅消息配置——消费助手(1600~1699)
 */
const msgKeyConfigAssistant = [
  {
    key: 1600,
    value: {
      moduleLabel: 'assistant',
      nodeLabel: 'AssistantHomePage',
      desc: 'AI消费助手首页'
    }
  }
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
  ...msgKeyConfigCoupon,
  ...msgKeyConfigActivity,
  ...msgKeyConfigSmartVend,
  ...msgKeyConfigMedals,
  ...msgKeyConfigAibonus,
  ...msgKeyConfigGiftbag,
  ...msgKeyConfigAssistant,
  ...customMsgKey, // 定制_消息订阅，放到最后
]


module.exports = {
  msgKeyConfig
}