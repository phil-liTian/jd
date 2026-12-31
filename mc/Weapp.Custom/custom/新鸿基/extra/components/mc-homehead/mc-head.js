// components/mc-head/mc-head.js
import common from '../../../utils/common.js'

Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: ['my-class'],
  properties: {
    // 标题
    title: {
      type: String,
      value: '',
    },
    dzmalllist: {
      type: Object,
      value:'',
      observer: function (value) {
        const {arr} = value
        if(!arr) {
          return
        }
        const {mallId} = getApp().globalData
        const curidx = arr?.findIndex?.(n => n.MallID === mallId)
        const currentMallArr = arr?.splice?.(curidx, 1)
        this.setData({
          currentMall: currentMallArr?.[0],
          list: arr,
        }, () => {
          wx.createSelectorQuery().in(this).select('.cur').boundingClientRect((rect) => {
            if(rect){
              const {width} = rect
              const windowWidth =  wx.getSystemInfoSync().windowWidth
              this.setData({
                currentItemWidth: width,
                restListWidth: windowWidth - width - 30,
                scrollLeft: 0,
              })
            }
          }).exec()
        })
      },
    },
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44 + 56),
    homeUrl: getApp().globalData.homePageUrl,
  },

  methods: {
    // 切换商场tab
    mallclick (e){
      getApp().globalData.setMallStatus = 1
      const {list} = this.data
      const {index} = e.currentTarget.dataset
      const loadPageData = {
        AppId: list[index].MallID,
      }
      getApp().setMallId(loadPageData.AppId)
      common.switchMall()
      common.setCookie('selectMallId', loadPageData.AppId)

      this.triggerEvent('mallchange',loadPageData)
    },
    stopPageScroll () {
      return
    },
  },
})
