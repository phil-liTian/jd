export const buildData = {
  Event: {
    type: 'Event',
    settings: {
      event: {
        eventName: '',
        actor: 'user',
        eventsCode: '',
        isChange: false,
        openTarget: true,
        moreTarget: true,
        defaultTargetCode: [],
        fixedTarget: false,
      },
      group: {
        openGroup: true,
        moreGroup: true,
        attrFilterCode: 'all',
        groupName: '',
      },
      filter: {
        openFilter: true,
        filterName: '',
      },
    },
  },
  Group: {
    type: 'Group',
    settings: {
      groupName: '', //标题名称
      moreGroup: true, //分组数量
      datasource: 'event', //数据源  事件-event, 实体-entity
      choiceEvent: 'event', //选择事件 事件组件-event，指定事件-appoint
      eventCode: [], //事件组件/指定事件 {code:C100, id:''},
      showType: 'common', //显示类型 公共-common , 分离-separ
      showFilter: 'all', //显示类型 公共-common , 全部-all
      attrFilterCode: 'all', //属性过滤
      defaultGroup: [], //默认分组
      isFixed: false, //是否固定
    },
  },
  Filter: {
    type: 'Filter',
    settings: {
      filterName: '', //标题名称
      moreGroup: true, //分组数量
      datasource: 'event', //数据源  事件-event, 实体-entity
      choiceEvent: 'event', //选择事件 事件组件-event，指定事件-appoint
      eventCode: [], //事件组件/指定事件
      showType: 'common', //显示类型 公共-common , 分离-separ
      attrFilterCode: 'all', //属性过滤
      defaultGroup: [], //默认分组
      isFixed: false, //是否固定
    },
  },
  TimePicker: {
    type: 'TimePicker',
    settings: {
      timeStyle: 'range',
      timedateName: '',
      defaultDate: '7',
      interval: '-1',
      dateLimit: '',
    },
  },
  NumberPicker: {
    type: 'NumberPicker',
    settings: {
      countName: '',
      countType: '1',
      threshold: [],
      countDefaultValue: [],
      // moreCount: '1',
    },
  },
  Window: {
    type: 'Window',
    settings: {
      windowName: '',
      preset: [],
      defaultPreset: '',
      advance: false,
      units: [],
      defaultUnit: '',
    },
  },
  Funnel: {
    type: 'Funnel',
    settings: {
      step: '5',
      event: {
        eventsCode: '',
      },
    },
  },
  Scatter: {
    type: 'Scatter',
    settings: {
      scatterName: '',
    },
  },
  Path: {
    type: 'Path',
    settings: {
      step: '5',
      event: {
        eventsCode: '',
      },
    },
  },
}

export const templateUsages = [
  {
    value: 'Path',
    label: '路径',
  },
  {
    value: 'Funnel',
    label: '漏斗',
  },
  {
    value: 'Scatter',
    label: '分布',
  },
  {
    value: 'Retention',
    label: '留存',
  },
  {
    value: 'Association',
    label: '关联',
  },
  {
    value: 'Common',
    label: '定制',
  },
  {
    value: 'Offline',
    label: '异步数据',
  },
]

export const addModules = [
  {
    label: '事件',
    type: 'Event',
  },
  {
    label: '分组',
    type: 'Group',
  },
  {
    label: '筛选',
    type: 'Filter',
  },
  {
    label: '时间',
    type: 'TimePicker',
  },
  {
    label: '计数器',
    type: 'NumberPicker',
  },
  {
    label: '窗口期',
    type: 'Window',
  },
  {
    label: '漏斗',
    type: 'Funnel',
  },
  {
    label: '分布',
    type: 'Scatter',
  },
  {
    label: '路径',
    type: 'Path',
  },
]
