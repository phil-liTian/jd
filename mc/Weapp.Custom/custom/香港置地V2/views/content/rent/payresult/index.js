const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderInfo: '',
      domain: `${getApp().globalData.domain}a/custom/`,
      orderListUrl: `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/Lease/LeaseOrdersList?tabStatus=7`,
      h: '0',
      m: '0',
      s: '0',
      hasEnd: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getLeaseOrderDetail()
    },
    goLeaseHome () {
      const url = `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/Lease/Index`
      common.goRoutePage(url, 'reLaunch')
    },
    goOrderList () {
      common.goRoutePage(this.data.orderListUrl, 'redirectTo')
    },
    getLeaseOrderDetail () {
      const postData = {
        MallID: getApp().globalData.mallId, //商场ID
        OrderNo: this.options.orderNo,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/custom/Lease/LeaseResult`,
        postData,
        {
          successCallback: res => {
            const orderInfo = res.d
            this.setData({
              orderInfo,
            })

            if (res.d.Status == 7) {
              this.countdown(res.d.TakeTime)
            } else {
              this.setData({
                hasEnd: true,
              })
            }
          },
        }
      )
    },
    countdown (end) {
      var _this = this
      end = end.replace(/-/g, '/')
      var now = +new Date()
      var endTime = +new Date(end)
      var leftTime = parseInt((endTime - now) / 1000)
      var s = leftTime % 60
      var m = parseInt((leftTime / 60) % 60)
      var h = parseInt((leftTime / 3600) % 24)

      if (h <= 0 && m <= 0 && s <= 0) {
        _this.setData({
          h: 0,
          m: 0,
          s: 0,
        })
        return
      }
      _this.setData({
        h,
        m,
        s,
      })
      setTimeout(function () {
        _this.countdown(end)
      }, 1000)
    },

    //推荐位
    getRecommend: function () {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 10,
        SubModuleID: 101,
        AppId: getApp().globalData.appId,
      }
      common.invokeAPI(
        `${api.ApiRootUrl_Content}Recommend/GetRecommend`,
        postData,
        {
          successCallback: function (res) {
            if (res.d != null && res.d.Photo != null) {
              res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 240, 1)
              if (common.isNullOrEmpty(res.d.ResUrl)) {
                res.d.ResUrl = ''
              }
              self.setData({
                recommendData: res.d,
              })
            }
          },
        }
      )
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getRecommend()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
