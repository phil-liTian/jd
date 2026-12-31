import Vue from 'vue'
import Vuex from 'vuex'

Vue.use(Vuex)

export default new Vuex.Store({
  state: {
    basicInfo: {},
    projectMalls: [],
    maintInfo: null, //维保
    defaultMenus: [],
    grouppreset: null,
    closeLeft: false, //开关
    pagecolor: {
      theme: '',
      mainColor: '',
    },
    pageunit: '', //计数单位
    metaEnums: [], //元数据枚举
    behaviorMeta: '', //事件 元数据
    attributeMeta: '', //实体 元数据
    segmentMeta: '', //分群 元数据
    labelMeta: '', //标签 元数据
    featureMeta: '', //自定义 元数据
    originTempBehaviorMeta: '', //模板事件 原始元数据
    tempBehaviorMeta: '', //模板事件 属性过滤后元数据
    scatterMeta: '', //模板分布 元数据
    operator: '', //类型
    entityCategorys: [], // 实体中文字典

    selectcard: '', //卡片组合当前选中卡片
    combinationList: '', //卡片组合卡片列表
    festivals: {
      loading: true,
      statutory: [],
      custom: [],
    }, //法定节假日描述
    weathers: {
      loading: true,
      data: [],
    }, //城市天气
    response: {}, //请求头
    news: null, //公告消息
    enableRealtimeRefresh: false, //实时更新
    mallId: '',

    // v3新版搭建
    isInitNewName: false,
    system: 'bi',
    // 折叠状态
    foldStatus: {
      left: false,
      right: false,
    },
  },
  mutations: {
    setWeathers(state, payload) {
      state.weathers = payload
    },
    setFestivals(state, payload) {
      state.festivals = payload
    },
    setDefaultMenus(state, payload) {
      state.defaultMenus = payload
    },
    setBasicInfo(state, payload) {
      state.basicInfo = payload
    },
    setProjectMalls(state, payload) {
      state.projectMalls = payload
    }, //维保
    setmaintInfo(state, payload) {
      state.maintInfo = payload
    },
    setGrouppreset(state, payload) {
      state.grouppreset = payload
    },
    setCloseLeft(state, payload) {
      state.closeLeft = payload
    },
    //计数单位设置
    setPageunit(state, payload) {
      state.pageunit = payload
    },
    setMetaEnums(state, payload) {
      state.metaEnums = payload
    },
    setbehaviorMeta(state, payload) {
      state.behaviorMeta = payload
    },
    setattributeMeta(state, payload) {
      state.attributeMeta = payload
    },
    setsegmentMeta(state, payload) {
      state.segmentMeta = payload
    },
    setlabelMeta(state, payload) {
      state.labelMeta = payload
    },
    setfeatureMeta(state, payload) {
      state.featureMeta = payload
    },
    setTempBehaviorMeta(state, payload) {
      state.tempBehaviorMeta = payload
    },
    setOriginTempBehaviorMeta(state, payload) {
      state.originTempBehaviorMeta = payload
    },
    setscatterMeta(state, payload) {
      state.scatterMeta = payload
    },
    setOperators(state, payload) {
      state.operator = payload
    },
    setEntityCategorys(state, payload) {
      state.entityCategorys = payload
    },
    setSelectcard(state, payload) {
      state.selectcard = payload
    },
    setCombinationList(state, payload) {
      state.combinationList = payload
    },
    setResponse(state, payload) {
      state.response = payload
    },
    setNews(state, payload) {
      state.news = payload
    },
    setMallId(state, payload) {
      state.mallId = payload
    },
    setEnableRealtimeRefresh(state, payload) {
      state.enableRealtimeRefresh = payload
    },
    // setChartTime (state,payload) {
    //   state.vuexTime = payload;
    // },
    // setChartType (state,payload) {
    //   state.chartType = payload;
    // },

    setIsInitNewName(state, payload) {
      state.isInitNewName = payload
    },
    setSystem(state, payload) {
      state.system = payload
    },
    setFoldStatus(state, payload) {
      state.foldStatus = payload
    },
  },
  getters: {
    mallId: state => {
      return state.mallId
    },
  },
  actions: {},
  modules: {},
})
