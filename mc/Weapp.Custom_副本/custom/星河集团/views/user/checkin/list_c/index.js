const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      pageIndex: 1,
      pageSize: 10,
      loadmsg: '加载中',
      dataNone: 'none',
      rewardslistdata: [],
      chooseType: null, //0 全部 1.积分，2.礼品。3.券
      categories: [
        {
          Id: null,
          Name: '全部奖励',
        },
        {
          Id: '1',
          Name: getApp().globalData.jifen + '奖励',
        },
        {
          Id: '3',
          Name: '抽奖机会',
        },
        {
          Id: '2',
          Name: '卡券',
        },
      ],
      indexNum: 0,
    },
    orderstateBtnClicked: common.throttle(function(e) {
      var self = this
      var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      var status = self.data.categories[navigitionIndex].Id
      this.setData({
        indexNum: navigitionIndex,
        dataNone: 'none',
        loadmsg: '',
        chooseType: status,
        pageIndex: 1,
        pageSize: 10,
        rewardslistdata: [], //清空列表
      })
      if (e != undefined) {
        this.getcounponlist()
      }
    }, 300),

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getcounponlist()
      let self = this
      wx.getSystemInfo({
        success: function(res) {
          self.setData({
            windowHeight: res.windowHeight - self.data.navigationBarHeight,
          })
        },
      })
    },
    //获取券列表
    getcounponlist: function(over) {
      if (over) {
        return false
      }
      let self = this
      // wx.showLoading({
      // 	title: "加载中",
      // })
      // 加载中
      var loading = true
      var postData = {
        MallID: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
        RewardType: self.data.chooseType,
        LotteryVersion: 0,
        LotteryUrl: null,
      }
      var url = api.ApiRootUrl_User + 'User/GetRewardList'
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          //	wx.hideLoading();
          if (res != null) {
            if (res.d == null || res.d.length == 0) {
              //没数据
              if (self.data.pageIndex == 1) {
                self.setData({
                  dataNone: 'display',
                })
                //$('#thelistCoupon').append("<div class=\"nodata\">暂无数据</div>");
              } else {
                //最后一页
                self.setData({
                  loadmsg: '以上为全部',
                })
                //	$('#loadmsg').html('以上为全部');
              }
              over = true
            } else if (res.d.length > 0) {
              //有数据时
              var data = res.d
              var list = self.data.rewardslistdata
              for (var i in data) {
                var strdata = data[i].CheckinDateString
                strdata = strdata.replace(/\./g, '-')
                data[i].CheckinDateString = strdata
                if (data[i].RewardType == 1) {
                  //领积分
                } else if (data[i].RewardType == 3) {
                  //抽奖
                  if (data[i].LotteryVersion == 2 && !common.isNullOrEmpty(data[i].LotteryUrl)) {
                    data[i].url = data[i].LotteryUrl
                  } else {
                    data[i].url = self.domain + 'a/lottery/' + getApp().globalData.mallId + '?biid=' + data[i].LotteryID
                  }
                } else if (data[i].RewardType == 2) {
                  //券列表 或者直接领取
                  var url = self.domain + 'a/coupon/' + getApp().globalData.mallId + '/MyCoupon/Details?couponID=' + data[i].CouponID
                  data[i].url = url
                  data[i].Name = common.isNullOrEmpty(data[i].Name) ? '' : data[i].Name
                  data[i].SubTitle = common.isNullOrEmpty(data[i].SubTitle) ? '' : data[i].SubTitle
                  data[i].defaultShopLogo = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/logo.png`
                  var iconTypeName = data[i].IconTypeName
                  if (iconTypeName == '代') {
                    data[i].typeName = '代金券'
                    data[i].icon = 'ptag-c'
                    data[i].icontype = 'cicon1'
                  } else if (iconTypeName == '折') {
                    data[i].typeName = '折扣券'
                    data[i].icon = 'ptag-c'
                    data[i].icontype = 'cicon2'
                  } else if (iconTypeName == '兑') {
                    data[i].typeName = '兑换券'
                    data[i].icon = 'ptag-c'
                    data[i].icontype = 'cicon3'
                  } else if (iconTypeName == '惠') {
                    data[i].typeName = '优惠券'
                    data[i].icon = 'ptag-c'
                    data[i].icontype = 'cicon4'
                  } else if (iconTypeName == '停') {
                    data[i].typeName = '停车券'
                    data[i].icon = 'ptag-c'
                    data[i].icontype = 'cicon5'
                  } else if (iconTypeName == '团') {
                    data[i].typeName = '团购券'
                    data[i].icon = 'ptag-c'
                    data[i].icontype = 'cicon6'
                  }
                }
                list.push(data[i])
              }
              self.setData({
                rewardslistdata: list,
              })
              self.data.pageIndex += 1
              // 最后一页
              if (res.d.length < self.data.pageSize) {
                over = true
                self.setData({
                  loadmsg: '以上为全部',
                })
              } else {
                self.setData({
                  loadmsg: '正在加载中...',
                })
                //$('#loadmsg').html('<span>正在加载中...</span>');

                self.setData({
                  pageIndex: self.data.pageIndex,
                })
              }
            }
          }

          // 加载结束
          loading = false
        },
        errorCallback: function(res) {
          //wx.hideLoading();
        },
      })
    },

    //领取券
    getcoupon: function(e) {
      let self = this
      var currentdata = e.currentTarget.dataset.itemdata
      if (common.isNullOrEmpty(currentdata.TranID) || common.isNullOrEmpty(currentdata.PutOnID)) {
        common.showToast('签到id或投放id为空')
        return
      }
      var postData = {
        MallID: getApp().globalData.mallId,
        TranID: currentdata.TranID,
        PutOnID: currentdata.PutOnID,
        IsFromWX: false,
      }
      var url = api.ApiRootUrl_User + 'User/GetCoupon'
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res == null) {
            common.showToast('领券失败')
          } else if (res.m != 1) {
            if (common.isNullOrEmpty(res.e)) {
              common.showToast('领券失败(' + res.m + ')')
            } else {
              common.showToast('领券失败，' + res.e + '(' + res.m + ')')
            }
          } else {
            self.setData({
              pageIndex: 1,
            })
            self.getcounponlist()
            //window.location.reload();
            //detail.couponList();
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    loadMore: function() {
      this.getcounponlist(false)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
