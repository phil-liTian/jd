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
    proList: []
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
        UID: common.getCookie('_uuid')
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/GetRecommendCircle', data, {
        successCallback(res) {
          let data = res.d
          // data.backgroundImg = common.formatImgUrl(data.backgroundImg, 750, 270, 1, 80, '_raw')
          data.map(item => {
            item.SmallImage = common.formatImgUrl(item.SmallImage)
          })
          that.setData({
            obj: data
          })
        },
        errorCallback(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      })
    }
  },

  ready() {
    this.getList()
  },
})
