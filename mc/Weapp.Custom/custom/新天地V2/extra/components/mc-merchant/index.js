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
        ComponentCode: '新天地-小程序-首页-商户组件'
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetXTDComponents', data, {
        successCallback(res) {
          let data = JSON.parse(res.d.ComponentContent)
          data.contentList.map(item => {
            item.logo = common.formatImgUrl(item.logo)
            item.url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.id}`
            item.actList.map(itemC => {
              itemC.photo = common.formatImgUrl(itemC.photo)
              if(itemC.type == 1) {
                // console.log('团购')
                itemC.url = getApp().globalData.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + itemC.id; //跳转链接
              }else if(itemC.type == 2) {
                // console.log('活动')
                itemC.url = getApp().globalData.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + itemC.id;
              }else if(itemC.type == 3) {
                // console.log('优惠')
                itemC.url = getApp().globalData.domain + "a/hui/" + getApp().globalData.mallId + "/promotion/detail?id=" + itemC.id + "&t=" + encodeURIComponent(itemC.name);
              }
            })
          })
          console.log(data)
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
    setText(text) {
      if(text == 'begin'){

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
