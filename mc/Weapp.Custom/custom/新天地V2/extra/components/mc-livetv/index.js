// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    showMiniTip: false,
    top: getApp().globalData.statusBarHeight,
    obj: {
      content: {
        link: ''
      }
    },
    a: '11'
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList() {
      let data = {
        MallID: getApp().globalData.mallId,
        ComponentCode: '新天地-小程序-首页-直播组件'
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetXTDComponents', data, {
        successCallback(res) {
          let data = JSON.parse(res.d.ComponentContent)
          data.content.picture = common.formatImgUrl(data.content.picture)
          data.icon = data.icon ? common.formatImgUrl(data.icon) : ''
          that.setData({
            obj: data
          })
          that.setData({
            a: data.content.link
          })
        },
        errorCallback(res) {
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : res.errMsg,
          // })
        }
      })
    },
    //这边代理方法供全局的动作埋点使用
    tapProxy: function (e) {
      if (e.currentTarget.dataset.eventargs) {
        try {
          common.saAddEventArg(e.currentTarget.dataset.eventargs);
        } catch (ex) { }
      }
      var tap = e.currentTarget.dataset.tap;
      this[tap].call(this, e);
    }
  },

  ready() {
    this.getList()
  },
})
