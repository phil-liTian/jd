import Vue from 'vue'
import Vuex from 'vuex'

Vue.use(Vuex)

export default new Vuex.Store({
  state: {
    fullPath: '', //当前页面path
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
    labelmodelMeta: '', //事件偏好属性 元数据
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

    groupLabelMeta: {}, // 标签元数据
    // 标签列表 左侧树
    labelLeftTree: [],
    groupLabelProjects: [],
  },
  mutations: {
    setFullPath(state, payload) {
      state.fullPath = payload
    },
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
      payload = payload.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
      state.behaviorMeta = payload
    },
    setattributeMeta(state, payload) {
      payload = payload.map(x => {
        return {
          code: x.code,
          name: x.name,
          entities: [],
          fixedMeasures: [],
        }
      })
      state.attributeMeta = payload
    },
    setsegmentMeta(state, payload) {
      payload.categories = payload.categories.map(x => {
        return {
          code: x.code,
          name: x.name,
          eventIDs: x.eventIDs,
          entities: [],
          fixedMeasures: [],
        }
      })

      payload.eventGroups = payload.eventGroups.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
      state.segmentMeta = payload
    },
    setlabelMeta(state, payload) {
      payload.categories = payload.categories.map(x => {
        return {
          code: x.code,
          name: x.name,
          eventIDs: x.eventIDs,
          entities: [],
          fixedMeasures: [],
        }
      })

      payload.eventGroups = payload.eventGroups.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
      state.labelMeta = payload
    },
    setlabelmodelMeta(state, payload) {
      payload.categories = payload.categories.map(x => {
        return {
          code: x.code,
          name: x.name,
          eventIDs: x.eventIDs,
          entities: [],
          fixedMeasures: [],
        }
      })

      payload.eventGroups = payload.eventGroups.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              projectIDs: c.projectIDs,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
      state.labelmodelMeta = payload
    },
    setfeatureMeta(state, payload) {
      state.featureMeta = payload
    },
    setTempBehaviorMeta(state, payload) {
      payload = payload.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
      state.tempBehaviorMeta = payload
    },
    setOriginTempBehaviorMeta(state, payload) {
      payload = payload.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
      state.originTempBehaviorMeta = payload
    },
    setscatterMeta(state, payload) {
      payload = payload.map(x => {
        return {
          groupName: x.groupName,
          events: x.events.map(c => {
            return {
              id: c.id,
              code: c.code,
              name: c.name,
              actors: c.actors,
              detailEventIDs: c.detailEventIDs,
              isRealtime: c.isRealtime,
              fixedMeasures: [],
              propertyGroups: [],
            }
          }),
        }
      })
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

    setGroupLabelMeta(state, payload) {
      state.groupLabelMeta = payload
    },
    setLabelLeftTree(state, payload) {
      state.labelLeftTree = payload
    },
    setGroupLabelProjects(state, payload) {
      state.groupLabelProjects = payload
    },
    setEventDetail(state, payload) {
      // 更新单个事件的详情
      const { eventId, eventDetail } = payload
      if (state.behaviorMeta) {
        state.behaviorMeta.forEach(group => {
          const event = group.events.find(ev => ev.id === eventId)
          if (event) {
            // 合并详情到事件对象中
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setAttributeDetail(state, payload) {
      // 更新单个事件的详情
      const { code, eventDetail } = payload
      if (state.attributeMeta) {
        state.attributeMeta.forEach(x => {
          if (x.code == code) {
            // 合并详情到事件对象中
            Object.assign(x, eventDetail)
          }
        })
      }
    },
    setSegmentEventDetail(state, payload) {
      // 更新单个事件的详情
      const { eventId, eventDetail } = payload
      if (state.segmentMeta && state.segmentMeta.eventGroups) {
        state.segmentMeta.eventGroups.forEach(group => {
          const event = group.events.find(ev => ev.id === eventId)
          if (event) {
            // 合并详情到事件对象中
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setSegmentAttributeDetail(state, payload) {
      // 更新单个事件的详情
      const { code, eventDetail } = payload
      if (state.segmentMeta && state.segmentMeta.categories) {
        state.segmentMeta.categories.forEach(x => {
          if (x.code == code) {
            // 合并详情到事件对象中
            Object.assign(x, eventDetail)
          }
        })
      }
    },
    setTemplateDetail(state, payload) {
      const { eventId, eventDetail } = payload
      if (state.tempBehaviorMeta) {
        state.tempBehaviorMeta.forEach(group => {
          const event = group.events.find(ev => ev.id === eventId)
          if (event) {
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setTemplateScatterDetail(state, payload) {
      const { eventId, eventDetail } = payload
      if (state.scatterMeta) {
        state.scatterMeta.forEach(group => {
          const event = group.events.find(ev => ev.id === eventId)
          if (event) {
            Object.assign(event, eventDetail)
          }
        })
      }
    },

    setLabelEventDetail(state, payload) {
      // 更新单个事件的详情
      const { eventId, eventDetail } = payload
      if (state.labelMeta && state.labelMeta.eventGroups) {
        state.labelMeta.eventGroups.forEach(group => {
          const event = group.events.find(ev => ev.id === eventId)
          if (event) {
            // 合并详情到事件对象中
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setLabelAttributeDetail(state, payload) {
      // 更新单个事件的详情
      const { code, eventDetail } = payload
      if (state.labelMeta && state.labelMeta.categories) {
        state.labelMeta.categories.forEach(x => {
          if (x.code == code) {
            // 合并详情到事件对象中
            Object.assign(x, eventDetail)
          }
        })
      }
    },

    setLabelModelEventDetail(state, payload) {
      // 更新单个事件的详情
      const { eventId, eventDetail } = payload
      if (state.labelmodelMeta && state.labelmodelMeta.eventGroups) {
        state.labelmodelMeta.eventGroups.forEach(group => {
          const event = group.events.find(ev => ev.id === eventId)
          if (event) {
            // 合并详情到事件对象中
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setLabelModelAttributeDetail(state, payload) {
      // 更新单个事件的详情
      const { code, eventDetail } = payload
      if (state.labelmodelMeta && state.labelmodelMeta.categories) {
        state.labelmodelMeta.categories.forEach(x => {
          if (x.code == code) {
            // 合并详情到事件对象中
            Object.assign(x, eventDetail)
          }
        })
      }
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
