import { defineStore } from 'pinia'
import { getMarketingEventData, getTagList, getMarketingEventSunUIData, getMedalOptions, getSegmentList } from '@/api/marketing'
/* 
  修改store数据
*/
const marketStore = defineStore('market', {
  state: () => ({
    userTags: [], // 用户标签
    eventData: {}, // 属性数据
    medalData: [], // 勋章数据
    eventSumUIData: [], // 事件规则数据
    sendEvents: [], // 营销计划
    segmentData: [], // 分群数据
    blackListData: [], // 黑名单数据
  }),
  getters: {},
  actions: {
    async fetchCondition() {
      const res: any = await getMarketingEventData()
      if (res.bizCode === 1 && res.data) {
        this.eventData = res.data
      }
    },
    async fetchBlackList() {
      const res: any = await getBlackConfig()
      if (res.bizCode === 1 && res.data?.length) {
        this.blackListData = res.data
      }
    },
    async fetchTags() {
      const res: any = await getTagList()
      if (res.bizCode === 1 && res.data) {
        this.userTags = res.data
      }
    },
    async fetchEventSumUIData() {
      const res: any = await getMarketingEventSunUIData({ scene: '' })
      if (res.bizCode === 1 && res.data) {
        this.eventSumUIData = res.data.uiData || []
      }
    },
    async fetchSendEvents(params) {
      // 获取分类数据
      const res: any = await getEventListByType({ projectID: params.projectID, eventType: 0 })
      if (res.bizCode === 1 && res.data) {
        this.sendEvents = res.data.map((item) => {
          return {
            id: item.eventCode,
            name: item.eventName,
            type: item.eventType,
            desc: item.eventDesc,
          }
        })
      }
    },
    async fetchMedalOptions(params) {
      const res: any = await getMedalOptions(params)
      if (res.bizCode === 1 && res.data) {
        this.medalData = res.data
      }
    },
    async fetchSegmentData() {
      const res: any = await getSegmentList()
      if (res.bizCode === 1 && res.data) {
        this.segmentData = res.data
      }
    },
  },
})

export default marketStore
