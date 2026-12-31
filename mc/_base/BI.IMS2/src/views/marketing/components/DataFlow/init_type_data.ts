const type_start = {
  type: 'start',
  data: {
    name: '',
    type: '',
    oncePlan: null,
    eventPlan: null,
    cyclePlan: null,
  },
}

const type_0 = {
  type: 0,
  data: {
    sendEvents: [],
    refund: false,
  },
}

const type_1 = {
  type: 1,
  data: {
    targetType: 1,
    targetTags: [],
    targetSegment: null,
    userConditionOperator: {
      conditions: [],
      operator: 'and',
    },
    openBlackList: false,
  },
}

const type_2 = {
  type: 2,
  data: {
    targetType: 3,
    targetTags: [],
    userConditionOperator: {
      conditions: [],
      operator: 'and',
    },
  },
}

const type_3 = {
  type: 3,
  data: {
    // 多事件营销
    multiEventRules: [],
    // 单事件营销
    eventRule: {
      eventRuleFiltersOp: 0,
      eventRuleFilters: [],
      monitorTimeSet: null,
      planLimit: null,
      reverseType: false,
      sendEvent: '',
      sendEventConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      targetTags: [],
      targetType: '',
      userConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      scene: '',
      sendType: '',
      targetMedals: [],
    },
    openBlackList: false,
  },
}

const type_4 = {
  type: 4,
  data: {
    // 多事件营销
    multiEventRules: [],
    // 单事件营销
    eventRule: {
      eventRuleFiltersOp: 0,
      eventRuleFilters: [],
      monitorTimeSet: null,
      planLimit: null,
      reverseType: false,
      sendEvent: '',
      sendEventConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      targetTags: [],
      targetType: '',
      userConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      scene: '',
      sendType: '',
      targetMedals: [],
    },
    openBlackList: false,
  },
}

const type_5 = {
  type: 5,
  data: {
    eventRule: {
      monitorTimeSet: {
        type: 1,
        cycle: '',
        cycleValue: '',
        time: '',
        nextTime: '',
      },
      sendEvent: '',
      eventRuleFiltersOp: 0,
      eventRuleFilters: [],
      sendEventConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      targetType: 2,
    },
  },
}

const type_6 = {
  type: 6,
  data: {
    waitTimeSet: {
      type: 1,
      cycle: 'minute',
      cycleValue: 120,
      time: '',
      nextTime: '',
    },
  },
}

const type_7 = {
  type: 7,
  data: {
    marketingSceneResource: {
      // 发积分
      bonusResource: null,
      // 发券
      couponResource: null,
      // 发游戏机会
      gameChanceResource: null,
      // 团购机会
      groupBuyResource: null,
      // 勋章
      medalResource: null,
      // 满赠
      reachedResource: null,
      // 第三方权益
      thirdBenefitResource: null,
      // 单项目版发消息
      msg2Resource: null,
      // 选择的资源
      selectedResources: [],
      // 发送类型
      sendType: 0,
      // 营销限制
      planLimit: null,
    },
    // 集团版发消息
    subMallSceneResources: null,
  },
}

const type_8 = {
  type: 8,
  data: {
    marketingSceneResource: {
      selectedResources: [],
      joinSegment: {
        name: '',
        segmentID: '',
      },
    },
  },
}

const type_9 = {
  type: 9,
  data: {
    eventRule: {
      scene: '',
      sendType: '',
      sendEvent: '',
      eventRuleFiltersOp: 0,
      eventRuleFilters: [],
      sendEventConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      planLimit: null,
      reverseType: false,
      targetTags: [],
      targetType: 2,
      userConditionGroup: {
        conditions: [],
        operator: 'and',
      },
      targetMedals: [],
    },
  },
}

const type_10 = {
  type: 10,
  data: {
    abTestGroup: {
      mode: 1,
      digits: [50, 50],
    },
  },
}

const type_11 = {
  type: 11,
  data: {},
}

const type_12 = {
  type: 12,
  data: {
    planExclusion: []
  },
}

const typeData = [type_start, type_0, type_1, type_2, type_3, type_4, type_5, type_6, type_7, type_8, type_9, type_10, type_11, type_12]

export default typeData
