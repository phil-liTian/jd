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
    obj: {},
    proList: [],
    current: 0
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
        ComponentCode: '新天地-小程序-首页-iTiandi Go组件'
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetXTDComponents', data, {
        successCallback(res) {
          let data = JSON.parse(res.d.ComponentContent)
          data.backgroundImg = common.formatImgUrl(data.backgroundImg, 750, 270, 1, 80, '_raw')
          data.contentList.map(item => {
            item.picture = common.formatImgUrl(item.picture)
          })
          that.setData({
            obj: data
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
    change({ detail }) {
      let len = this.data.obj.contentList.length
      let current = detail.current
      if (len - current <= 2) {
        this.setData({
          current: parseInt(len - 2) > 0 ? parseInt(len - 2) : '0'
        })
      }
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
