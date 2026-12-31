// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    /**
     * source是表示来源，1表示首页，2表示会员权益
     */
    source:{
      type: Number,
      value: '',
      observer: function(val) {
        this.setData({
          _source: val
        })
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showMiniTip: false,
    top: getApp().globalData.statusBarHeight,
    _source:1,
    arr: []
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    stopTouchMove() {
      return false;
    },
    getList() {
      let _this = this;
      let data = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        Source: _this.data._source
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetMemberTips', data, {
        successCallback(res) {
          if (res.d) {
            let resData = res.d
            that.setData({
              arr: resData
            })
          }

        },
        errorCallback(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      })
    },
  },

  ready() {
    this.getList()
  },
})
