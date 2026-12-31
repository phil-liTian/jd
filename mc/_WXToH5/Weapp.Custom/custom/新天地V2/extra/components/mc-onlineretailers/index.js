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
    current: '0'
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
        ComponentCode: '新天地-小程序-首页-电商组件'
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetXTDComponents', data, {
        successCallback(res) {
          let data = JSON.parse(res.d.ComponentContent)
          data.backgroundImg = common.formatImgUrl(data.backgroundImg, 750, 270, 1, 80, '_raw')

          that.getData(data)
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
    getData(obj) {
      let data = {
        MallID: getApp().globalData.mallId,
        ProductIDs: obj.contentList
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/shopping/Product/GetProductListByIds', data, {
        successCallback(res) {
          if (res.d.length > 0) {
            //排序
            var arr = obj.contentList.map(dataItem => {
              let data = res.d.find(item => {
                item.Photo = common.formatImgUrl(item.Photo, 120, 120, 1, 80, '_raw')
                item.url = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + item.ProductID
                return item.ProductID == dataItem
              })
              return data
            })
            that.setData({
              proList: arr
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
    change({ detail }) {
      let len = this.data.proList.length
      let current = detail.current
      console.log(len, current)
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
