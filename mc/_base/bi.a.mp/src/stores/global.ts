import { defineStore } from 'pinia'
import { CancelToken } from 'axios'
import { getComplexreportMetadata } from '@/api/biapi'
const useGlobal = defineStore('global', {
  state: () => {
    return {
      isCollapse: false, //是否开启伸缩

      // 基础信息
      projectID: '',
      projectMalls: [],
      basicInfo: '', //基础信息
      system: '',
      maintInfo: null, //维保
      pageunit: '', //计数单位
      errorCounter: new Set(), //异常消息计数器

      // 元数据
      behaviorMeta: [], //事件元数据
      attributeMeta: [], //实体元数据
      segmentMeta: [], //分群元数据
      tempBehaviorMeta: [], //模板元数据
      scatterMeta: [], //分布元数据
      entityCategorys: [], // 实体中文字典
      grouppreset: null, //
      operator: {}, //类型
      metaEnums: {}, //枚举
      templateList: [], //模板列表

      // 功能业务
      news: null, //公告消息
      menus: [], //菜单
      defaultMenus: null,
      dashboards: [], //所有书签
      leftNav: [], //左侧导航

      // 复杂报表
      isInitNewName: false,
      complexreportCardList: {}, //选择卡片

      cancelTokenArr: [], //取消请求的数组
    }
  },
  actions: {
    setIsCollapse(data: boolean) {
      this.isCollapse = data
    },

    // 基础信息
    setProjectID(data: any) {
      this.projectID = data
    },
    setProjectMalls(data: any) {
      this.projectMalls = data
    },
    setBasicInfo(data: any) {
      this.basicInfo = data
    },
    setSystem(data: any) {
      this.system = data
    },
    setMaintInfo(data: any) {
      this.maintInfo = data
    },
    setPageunit(data: any) {
      this.pageunit = data
    },

    // 元数据
    setBehaviorMeta(data: any) {
      this.behaviorMeta = data
    },
    setAttributeMeta(data: any) {
      this.attributeMeta = data
    },
    setSegmentMeta(data: any) {
      this.segmentMeta = data
    },
    setTempBehaviorMeta(data: any) {
      this.tempBehaviorMeta = data
    },
    setScatterMeta(data: any) {
      this.scatterMeta = data
    },

    setEventDetail(payload) {
      // 更新单个事件的详情
      const { eventId, eventDetail } = payload
      if (this.behaviorMeta) {
        this.behaviorMeta.forEach((group) => {
          const event = group.events.find((ev) => ev.id === eventId)
          if (event) {
            // 合并详情到事件对象中
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setAttributeDetail(payload) {
      // 更新单个事件的详情
      const { code, eventDetail } = payload
      if (this.attributeMeta) {
        this.attributeMeta.forEach((x) => {
          if (x.code == code) {
            // 合并详情到事件对象中
            Object.assign(x, eventDetail)
          }
        })
      }
    },
    setSegmentEventDetail(payload) {
      // 更新单个事件的详情
      const { eventId, eventDetail } = payload
      if (this.segmentMeta && this.segmentMeta.eventGroups) {
        this.segmentMeta.eventGroups.forEach((group) => {
          const event = group.events.find((ev) => ev.id === eventId)
          if (event) {
            // 合并详情到事件对象中
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setSegmentAttributeDetail(payload) {
      // 更新单个事件的详情
      const { code, eventDetail } = payload
      if (this.segmentMeta && this.segmentMeta.categories) {
        this.segmentMeta.categories.forEach((x) => {
          if (x.code == code) {
            // 合并详情到事件对象中
            Object.assign(x, eventDetail)
          }
        })
      }
    },
    setTemplateDetail(payload) {
      const { eventId, eventDetail } = payload
      if (this.tempBehaviorMeta) {
        this.tempBehaviorMeta.forEach((group) => {
          const event = group.events.find((ev) => ev.id === eventId)
          if (event) {
            Object.assign(event, eventDetail)
          }
        })
      }
    },
    setTemplateScatterDetail(payload) {
      const { eventId, eventDetail } = payload
      if (this.scatterMeta) {
        this.scatterMeta.forEach((group) => {
          const event = group.events.find((ev) => ev.id === eventId)
          if (event) {
            Object.assign(event, eventDetail)
          }
        })
      }
    },

    setEntityCategorys(data: any) {
      this.entityCategorys = data
    },
    setGrouppreset(data: any) {
      this.grouppreset = data
    },
    setOperators(data: any) {
      this.operator = data
    },
    setMetaEnums(data: any) {
      this.metaEnums = data
    },
    setTemplateList(data: any) {
      this.templateList = data
    },

    // 功能业务
    setNews(data: any) {
      this.news = data
    },
    setMenus(data: any) {
      this.menus = data
    },
    setDefaultMenus(data: any) {
      this.defaultMenus = data
    },
    setDashboards(data: any) {
      this.dashboards = data
    },
    setLeftNav(data: any) {
      this.leftNav = data
    },

    // 复杂报表
    setIsInitNewName(data: any) {
      this.isInitNewName = data
    },
    async setComplexreportCardList(isRefresh?: boolean) {
      if (!isRefresh && this.complexreportCardList && this.complexreportCardList.length) {
        return this.complexreportCardList
      } else {
        const resdata = await getComplexreportMetadata()
        this.complexreportCardList = resdata.data
      }
    },

    pushToken(data: { cancelToken: CancelToken }) {
      this.cancelTokenArr.push(data.cancelToken)
    },
    clearToken({ cancelTokenArr }: { cancelTokenArr: CancelToken[] }) {
      cancelTokenArr.forEach((cancelToken) => {
        cancelToken.cancel('路由跳转取消请求')
      })
      cancelTokenArr.splice(0, cancelTokenArr.length)
    },
  },
})
export default useGlobal
