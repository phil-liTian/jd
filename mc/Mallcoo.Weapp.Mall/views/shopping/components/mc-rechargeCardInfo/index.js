const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    orderId: {
      type: String,
      value: '',
      observer: function(val) {
        if (!common.isNullOrEmpty(val)) {
          this.setData({
            oid: val,
          })
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    oid: '',
    popObj: {
      showPop: false,
      currentItemIdx: 0,
      currentIdx: 0,
      list: [],
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getCardInfo() {
      this.setData({
        ['popObj.show']: true,
      })
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}fulu/get/order/cardlist`,
        {
          MallID: getApp().globalData.mallId,
          OrderID: this.data.oid,
        },
        {
          successCallback: res => {
            if (res.m === 1) {
              let result = res.d
              result.forEach(item => {
                if (item.CardType == 1) {
                  item.CardNumber = common.formatImgUrl(item.CardNumber, 320, 320, 1, 80, 'jpg')
                }
                this.setData({
                  ['popObj.list']: result,
                })
              })
            }
          },
        }
      )
    },
    //swiper切换
    swiperChange(e) {
      this.setData({
        ['popObj.currentItemIdx']: e.detail.current,
      })
    },
    closePop() {
      this.setData({
        ['popObj.show']: false,
      })
    },
    handleCopy(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        success: function(res) {},
      })
    },
  },
})
