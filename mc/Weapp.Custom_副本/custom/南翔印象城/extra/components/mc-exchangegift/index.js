// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    subId: {
      type: String,
      value: "",
      observer(newVal) {
        this.data.SubDataID = newVal
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    top: getApp().globalData.statusBarHeight,
    items: [], //；列表数据,
    pageIndex: 1,
    pageSize: 10,
    SubDataID: '',
    domain: getApp().globalData.domain,
    list: [],
    loadText: '',
    jifen:getApp().globalData.jifen
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    
    _click() {

    },
    getExchangeGift() {
      let postData = {
        mid: getApp().globalData.mallId,
        pi: this.data.pageIndex++,
        ps: this.data.pageSize,
        cid: this.data.SubDataID,
        bs: '',
        ce: '',
      },
      that = this;
      common.invokeAPI(this.data.domain + 'api/gift/giftmanager/GetGiftInfoList', postData, {
        successCallback: function (res) {
          let result = res.d;
          let list = that.data.list;
          if (result == null || result.length == 0) { //没有数据的时候
            that.setData({
              loadText: "以上为全部"
            })
          } else {
            for (let i = 0; i < result.length; i++) {
              let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
              if (result[i].iht) {
                imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
              }
              var integral= result[i].IsVipPrice ?result[i].DiscountBonus: result[i].b;
              var payMoney= result[i].IsVipPrice ?result[i].DiscountPayMoney: result[i].PayMoney;
              list.push({
                id: result[i].id,
                img: imgUrl,
                title: result[i].n,
                integral: common.numSeparateFormat(integral),
                href: that.data.domain + "a/gift/" + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
                stock: result[i].sc,
                payType: result[i].PayType,
                payMoney: common.numSeparateFormat(payMoney),
                IsVipPrice: result[i].IsVipPrice
              });
              that.setData({
                loadText: "以上为全部"
              })
            }
            if (result.length < that.data.pageSize) {
              // that.data.loadText = "以上为全部";
              // that.data.over = true
              that.setData({
                loadText: "以上为全部"
              })
            }
          }
          // that.setData({
          //   exchangeGiftObj: {
          //     list: list,
          //     pageIndex: that.data.exchangeGiftObj.pageIndex,
          //     pageSize: that.data.exchangeGiftObj.pageSize
          //   },
          //   // over: _this.data.over,
          //   // loadText: _this.data.loadText,
          //   // loading: false,
          //   // dataNone:_this.data.dataNone 
          // })
          that.setData({
            list: list,
            loadText: this.data.loadText
          })
        },
        errorCallback: function (res) {
          wx.hideLoading();
          that.setData({
            loading: false,
            loadText: "",
          })
          wx.showToast({
            title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
            icon: 'none',
            duration: 2000
          })
        }
      },1);
    },
  },

  ready() {
    this.getExchangeGift()
  },
})
