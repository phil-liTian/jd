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
      type: Object,
    },
    nextComponent: {
      type: Object,
    },

  },
  data: {
    ...(function () {
      const {domain,mallId} = getApp().globalData
      return {
        detailUrl: `${domain}a/content/${mallId}/article/detail?id=`,
      }
    })(),
    localIndex: 0,
    list: [],
    previousMargin: '28rpx',
    nextMargin: '324rpx',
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
      const config = templateList.find(n => n.name === this.data.name) || {elementList: []}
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
    swiperChange (e) {
      const {current} = e.detail
      const {list} = this.data
      let previousMargin = '177rpx'
      let nextMargin = '177rpx'
      if(list.length - 1 === current) {
        previousMargin = '324rpx'
        nextMargin = '28rpx'
      }else if(current === 0) {
        previousMargin = '28rpx'
        nextMargin = '324rpx'
      }
      this.setData({
        localIndex: current,
        previousMargin,
        nextMargin,
      })
    },
  },
})
