// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    hasShow: false,
    message: '',
    url: '',
    style: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    // px转rpx
    pxToRpx (v_px, windowWidth) {
      var onePxToRpx = 750 / windowWidth
      var v_rpx = v_px * onePxToRpx
      return v_rpx
    },
    getList () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XHJ/GetScrollMessageConfig`, data, {
        successCallback (res) {
          if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
            const hasShow = res.d.data.HasShow
            that.setData({
              hasShow,
              message: res.d.data.Message,
              url: res.d.data.Url,
            }, () => {
              if(!hasShow) {
                return
              }
              Promise.all([that.getscrollMessageWidth('scrollMessage'), that.getscrollMessageWidth('scrollMessageBox')]).then((res) => {
                that.setData({
                  style: res[0] > res[1] ? 'animation: 20s loop linear infinite normal;' : '',
                })
              }).catch(function (err) {
                console.log(err)
              })
            })
          }
        },
        errorCallback (res) {},
      })
    },
    getscrollMessageWidth (id) {
      let that = this
      let res = new Promise(function (resolve, reject) {
        try {
          var query = that.createSelectorQuery()
          query.select(`#${id}`).boundingClientRect()
          query.selectViewport().scrollOffset()

          query.exec((res) => {
            console.log(res[0]?.width, id)
            resolve(res[0]?.width)
          })
        } catch (e) {
          console.log(e, id)
          reject(e)
        }

      })
      return res
    },
  },

  ready () {
    this.getList()
  },
})
