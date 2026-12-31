import { createStore } from 'vuex'

export default createStore({
  state: {
    user: null,
    mallList: [],
    projectList: [], // 项目列表
    baseEvent: [],
    condEvent: [],
    eventRelations: [],
    projectsList: [],
    operator: [], // 操作符
    allTablesName: [], //所有拖拽表信息
    activeeventMetadata: [], // 活跃事件元数据
    activeOperator: [], // 活跃事件操作符
    activeEnums: [], // 活跃事件枚举数据
    // DB事件
    etloperator: [], // etl操作符
    dbdatasourceData: [], // DB事件 数据源
    dbTableFieldData: {}, // DB事件 业务表
    dbEventDefine: [], // DB事件定义
    dbEventNodeData: {}, // DB事件 节点数据  key:id/节点id, value:{fields/字段数据，}
  },
  mutations: {
    setUser(state, payload) {
      state.user = payload
    },
    setMallList(state, payload) {
      state.mallList = payload
    },
    setProjectList(state, payload) {
      state.projectList = payload
    },
    setBaseEvent(state, payload) {
      state.baseEvent = payload
    },
    setCondEvent(state, payload) {
      state.condEvent = payload
    },
    setEventRelations(state, payload) {
      state.eventRelations = payload
    },
    setProjectsList(state, payload) {
      state.projectsList = payload
    },
    setOperator(state, payload) {
      state.operator = payload
    },
    setAllTables(state, payload) {
      state.allTablesName = payload
    },
    setActiveeventMetadata(state, payload) {
      state.activeeventMetadata = payload
    },
    setActiveOperator(state, payload) {
      state.activeOperator = payload
    },
    setActiveEnums(state, payload) {
      state.activeEnums = payload
    },
    setEtlOperator(state, payload) {
      state.etloperator = payload
    },
    setDBTableFieldData(state, payload) {
      state.dbTableFieldData = payload
    },
    setDBdatasourceData(state, payload) {
      state.dbdatasourceData = payload
    },
    setDBEventDefine(state, payload) {
      state.dbEventDefine = payload
    },
    setDBEventNodeData(state, payload) {
      state.dbEventNodeData = payload
    },
  },
  actions: {},
  modules: {},
})
