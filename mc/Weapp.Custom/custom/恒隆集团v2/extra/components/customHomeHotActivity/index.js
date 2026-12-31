import commonBehavior from '../commonBehavior'
import {getList} from '../../apis/article'
import dragSwiper from './drag'
import {getModulesByName} from '../../apis/common'
Component({
  behaviors: [commonBehavior, dragSwiper],
  properties: {
  },
  data: {
    ...(function () {
      const {domain,mallId} = getApp().globalData
      return {
        detailUrl: `${domain}a/content/${mallId}/article/detail?id=`,
      }
    })(),
    transitionIndex: null,
    localIndex: 0,
    list: [{},{}],
  },
  ready () {
    getModulesByName({
      templateName: '恒隆集团首页配置',
    }).then(res => {
      if (!res.d.data) {
        return
      }
      const templateList = res.d.data
      this.setData({
        templateList,
      })
      this.init(templateList)
    })
  },
  methods: {
    init (templateList) {
      if(!templateList?.length) {
        return
      }
      const config = templateList.find(n => n.name === '恒隆集团-小程序-首页-热门活动组件') || {elementList: []}
      this.setData({
        cid: config.elementList?.[0]?.property?.id?.value,
        listUrl: config.elementList?.[0]?.linkConfig?.url,
      })
      this.getList()
    },
    getList () {
      getList({
        cid: this.data.cid,
        pi: 1,
        ps: 5,
        showArt: 1,
      }).then(res => {
        if(!res.d) {
          this.setData({
            list: [],
          })
          return
        }
        this.setData({
          list: res.d.l?.map(n => ({
            ...n,
          })) || [],
        })
      }).catch(() => {
        this.setData({
          list: [],
        })
      })
    },
  },
})
