import commonBehavior from '../commonBehavior'
import {getList} from '../../apis/article'
import {getModulesByName} from '../../apis/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    name: {
      type: String,
    },
    title: {
      type: String,
    },
    preComponent: {
      type: Object},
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
  data: {
    ...(function () {
      const {domain,mallId} = getApp().globalData
      return {
        detailUrl: `${domain}a/content/${mallId}/article/detail?id=`,
      }
    })(),
    localIndex: 0,
    list: [{}, {}, {}],
    previousMargin: '28rpx',
    nextMargin: '386rpx',
  },
  methods: {
    init (templateList) {
      if(!templateList?.length) {
        return
      }
      const {name } = this.data
      const config = templateList.find(n => n.name === name) || {elementList: []}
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
        const list = res.d.l?.map(n => ({
            ...n,
          })) || []
        this.setData({
          list,
        })
        this.triggerEvent('getList', list)
      }).catch(() => {
        this.setData({
          list: [],
        })
      })
    },


  },
})
