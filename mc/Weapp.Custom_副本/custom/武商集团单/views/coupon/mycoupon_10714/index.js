const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
const app = getApp()
var $SiteDomain_API = getApp().globalData.domain + 'api/custom/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      IsHis: false,
      mallLogo: 'https://res.mallcoo.net/img/noimage1.png',
      imgIpUrl: '',
      cuponTabsData: [
        {
          name: '可用券',
          state: 1,
        },
        {
          name: '历史券',
          state: 3,
        },
      ],
      checkTypeItemVal: 1,
      checkTypeItem: {
        name: '可用券',
        val: 1,
      },
      currentTab: '0',
      cuponTypeList: [
        {
          name: '消费券',
          val: 1,
          couponCount: 0,
        },
        {
          name: '停车券',
          val: 2,
          couponCount: 0,
        },
        {
          name: '其他券',
          val: 3,
          couponCount: 0,
        },
      ],
      showTypePicker: true,
      cuponbagList: [], //可用券
      cuponbagListHis: [], //历史券

      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,

      isScroll: false,
      isShowX: false,
      isShow: false,
      isShowD: false,

      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,

      //埋点信息
      _st_data: {
        _cp: 'wsk_coupon/',
        _signid: 0,
        _tit: '',
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        mallId: getApp().globalData.mallId,
        scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        href: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=`,
        isIphoneX: getApp().globalData.isIphoneX || false,
      })
    },
    //阻止滚动的空函数
    preventTouchMove() {},

    onShow: function() {
      this.getMallLogo()
      this.getWSGetCount()
    },
    initList: function() {
      this.setData({
        refreshLoading: true,
      })
      setTimeout(() => {
        this.GetNotAboutToExpireCoupon()
        this.getWSGetCount()
      }, 600)
      setTimeout(() => {
        this.setData({
          //list: [],
          refreshLoading: false,
        })
      }, 300)
    },
    getWSGetCount() {
      var that = this
      var postData = {
        MallID: that.data.mallId,
      }
      common.invokeAPI($SiteDomain_API + 'WS/WSGetCount', postData, {
        successCallback: function(res) {
          if (res.d) {
            that.data.cuponTypeList[0].couponCount = res.d.ConsumerCount || 0
            that.data.cuponTypeList[1].couponCount = res.d.ParkCount || 0
            that.data.cuponTypeList[2].couponCount = res.d.OtherCount || 0
            that.setData({
              cuponTypeList: that.data.cuponTypeList,
            })
          }
        },
      })
    },
    getMallLogo: function() {
      var that = this
      var postData = {
        MallID: that.data.mallId,
        ConfigKey: 'WS_CustomTicketIconConfig',
      }
      common.invokeAPI($SiteDomain_API + 'MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              var configData = JSON.parse(ConfigValue)
              that.setData({
                mallLogo: configData.logo,
                imgIpUrl: configData.ipUrl,
              })
            }
          }
          setTimeout(() => {
            that.GetNotAboutToExpireCoupon()
          }, 600)
        },
        errorCallback: function(res) {
          setTimeout(() => {
            that.GetNotAboutToExpireCoupon()
          }, 600)
        },
      })
    },
    //获取非即将到期的券
    GetNotAboutToExpireCoupon: function() {
      let that = this,
        index = that.data,
        $mid = index.mallId

      let postData = {}
      postData.MinID = index.minID
      postData.PageSize = index.pageSize
      postData.MallID = $mid
      postData = {
        Mallid: $mid,
        Type: that.data.checkTypeItemVal,
        IsHis: that.data.IsHis,
      }
      common.invokeAPI($SiteDomain_API + 'WS/WSGetCouponsListV2', postData, {
        successCallback: function(res) {
          if (res.d.length > 0) {
            res.d.forEach(x => {
              if (x.CouponChannel == 1) {
                x.url = that.data.href + x.CouponID
              } else if (x.CouponChannel == 2 || x.CouponChannel == 3|| x.CouponChannel == 4) {
                x.url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/coupondetail?coupon_no=${x.coupon_no}&couponChannel=${
                  x.CouponChannel
                }`
                // x.url = getApp().globalData.domain + 'a/custom/' + $mid + '/coupondetail?coupon_no=' + x.coupon_no
              }
              if (x.CouponChannel == 1 && x.coupon_pic_url) {
                x.coupon_pic_url = common.formatImgUrl(x.coupon_pic_url)
                return
              }
              if (that.imgIpUrl && x.coupon_pic_url) {
                x.coupon_pic_url = that.data.imgIpUrl + x.coupon_pic_url
              } else {
                x.coupon_pic_url = that.data.mallLogo
              }
            })
            that.setData({
              cuponbagList: res.d,
              isData: true,
              isOver: true,
              hasNoData: false,
            })
          } else {
            that.setData({
              cuponbagList: [],
              hasNoData: true,
              isData: false,
              isOver: false,
            })
          }
        },
      })
    },
    hidePick(e) {
      this.changetype(false)
      setTimeout(() => {
        this.GetNotAboutToExpireCoupon()
      }, 600)
    },
    //tab切换
    checkedTypenav: function(e) {
      if (this.data.currentTab != e.currentTarget.dataset.index) {
        this.setData({
          checkTypeItemVal: e.currentTarget.dataset.state,
          currentTab: e.currentTarget.dataset.index,
        })
      }
      this.GetNotAboutToExpireCoupon()
    },
    changetypeT(e) {
      this.changetype(true)
    },
    /**
     * 选择券类型
     */
    changetype(isShow) {
      const that = this
      if (isShow) {
        that.setData({
          showTypePicker: false,
          isShowX: isShow,
          isShowD: false,
        })
        setTimeout(function() {
          that.setData({
            isShow: isShow,
          })
        }, 100)
      } else {
        that.setData({
          isShowX: isShow,
          isShowD: true,
        })
        setTimeout(function() {
          that.setData({
            showTypePicker: true,
            isShowD: false,
            isShow: isShow,
          })
        }, 250)
      }
    },

    /**
     * 滑动获取当前券
     */
    bindChange(e) {
      const val = e.detail.value[0]
      if (val == 0) {
        this.setData({
          IsHis: false,
          checkTypeItem: this.data.cuponTabsData[val],
        })
      } else {
        this.setData({
          IsHis: true,
          checkTypeItem: this.data.cuponTabsData[val],
        })
      }
      // console.info(val[0])
      // this.data.checkTypeItemVal = val[0] + 1
      // this.setData({
      //   //checkType: this.data.cuponTypes[val[0]],
      //   checkTypeItem: this.data.cuponTypeList[val[0]]
      // })
    },

    /**
     * 取消
     */
    cancelfuc() {
      this.changetype(false)
    },

    /**
     * 确定
     */
    submitfuc() {
      this.changetype(false)
      setTimeout(() => {
        this.GetNotAboutToExpireCoupon()
      }, 600)
    },
    loadMore() {},
    //通过券类型查询的数据
    GetType: function(type) {
      let that = this,
        index = that.data
      index.type = type
    },
    //通过券状态查询数据
    GetState: function(state) {
      let that = this,
        index = that.data
      index.UseState = state
    },
    start(e) {
      this.setData({
        isScroll: true,
      })
    },
    end(e) {
      this.setData({
        isScroll: false,
      })
    },
  }),
)
