const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight:
        getApp().globalData.windowHeight -
        getApp().globalData.statusBarHeight -
        44,
      marqueePace: 1, //滚动速度
      marqueeDistance: 0, //初始滚动距离
      marqueeDistance2: 0,
      marquee2copy_status: false,
      marquee2_margin: 60,
      size: 14,
      orientation: 'left', //滚动方向
      interval: 20, // 时间间隔
      memberData: {},
      autoplay: true, //是否自动切换
      interval: 2000, //切换间隔
      indicatorColor: 'white',
      indicatorActivecolor: 'red',
    },

    getdata: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      wx: wx.showLoading({
        title: '加载中',
        mask: true,
        success: function(res) {},
        fail: function(res) {},
        complete: function(res) {},
      })
      common.invokeAPI(self.domain + 'a/vip/API/MemberPlus/Get', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res == null || res.d == null) {
          } else {
            var it = res.d
            var mpStatus = it.MemberPlusStatus
            var avatar =
              !common.isNullOrEmpty(it.Avatar) &&
              it.Avatar.indexOf('http://') == 0
                ? it.Avatar
                : common.formatImgUrl(it.Avatar, 100, 100, 3, 80, '_raw')
            it.Avatar = avatar
            var userCenterUrl = self.domain + 'a/user/' + it.MallID + '/center'
            var privilegeurl =
              self.domain +
              'a/vip/' +
              getApp().globalData.mallId +
              '/Privilege/RecordList'
            var joinMemberurl =
              self.domain +
              'a/vip/' +
              getApp().globalData.mallId +
              '/order/confirm'
            var redeemCode =
              self.domain +
              'a/vip/' +
              getApp().globalData.mallId +
              '/RedeemCode'
            it.privilegeurl = privilegeurl
            it.userCenterUrl = userCenterUrl
            it.joinMemberurl = joinMemberurl
            it.redeemCode = redeemCode
            // 付费会员状态，1: 从未；2: 生效中；3: 已过期；4: 已冻结
            var icon = ''
            if (!common.isNullOrEmpty(it.Icon)) {
              icon = common.formatImgUrl(it.Icon, 40, 40, 3, 80, '_raw')
            }
            it.Icon = icon
            var memberStatus = ''
            var memberClass = ''
            if (mpStatus == 2) {
              memberStatus = it.ExpiryTime + '到期'
              memberClass = 'vstate f_brown'
            } else if (mpStatus == 3) {
              memberStatus = it.ExpiryTime + '已过期'
              memberClass = 'vstate ctheme'
            } else if (mpStatus == 4) {
              memberStatus = it.ExpiryTime + '被冻结'
              memberClass = 'vstate ctheme'
            }
            it.memberStatus = memberStatus
            it.memberClass = memberClass
            it.TotalCost = parseFloat(it.TotalCost).toFixed(2)
            //广告位
            if (it.SlideShowList != null && it.SlideShowList.length > 0) {
              for (var i = 0; i < it.SlideShowList.length; i++) {
                var slideShow = it.SlideShowList[i]
                var url = ''
                if (!common.isNullOrEmpty(slideShow.Url)) {
                  url = slideShow.Url
                }
                it.SlideShowList[i].Url = url
                slideShow.PhotoUrl = common.formatImgUrl(
                  slideShow.PhotoUrl,
                  750,
                  196,
                  4,
                  80
                )
                it.SlideShowList[i] = slideShow
              }
            }
            // 付费会员首页菜单
            if (it.PageMenuList != null && it.PageMenuList.length > 0) {
              for (var i = 0; i < it.PageMenuList.length; i++) {
                var slideShow = it.PageMenuList[i]
                var url = ''
                if (!common.isNullOrEmpty(slideShow.Url)) {
                  url = slideShow.Url
                }
                it.PageMenuList[i].Url = url
                slideShow.PhotoUrl = common.formatImgUrl(
                  slideShow.PhotoUrl,
                  40,
                  40,
                  1,
                  80,
                  '_raw'
                )
                it.PageMenuList[i] = slideShow
              }
            }
            // 会员权益
            if (
              it.MemberPlusPrivilegeList != null &&
              it.MemberPlusPrivilegeList.length > 0
            ) {
              var mppList = it.MemberPlusPrivilegeList
              for (var item in mppList) {
                var mppDetailUrl = ''
                if (mpStatus != 4) {
                  mppDetailUrl =
                    self.domain +
                    'a/vip/' +
                    getApp().globalData.mallId +
                    '/Privilege/Detail?id=' +
                    mppList[item].ID
                  if (mppList[item].PageType == 2) {
                    mppDetailUrl = mppList[item].ThirdPageUrl
                  }
                }
                mppList[item].Photo = common.formatImgUrl(
                  mppList[item].Photo,
                  60,
                  60,
                  0,
                  80,
                  '_raw'
                )
                mppList[item].mppDetailUrl = mppDetailUrl
              }
            }
            var detailUrl = ''
            if (!common.isNullOrEmpty(it.DetailUrl)) {
              detailUrl = it.DetailUrl
            }
            it.DetailUrl = detailUrl
            var looptext = ''
            if (mpStatus == 4) {
              looptext =
                '您的' +
                it.Title +
                '已被冻结，暂不可享受相关权益。如有疑问请联系商场客服人员!'
              var length = looptext.length * self.data.size //文字长度
              var windowWidth = wx.getSystemInfoSync().windowWidth // 屏幕宽度
              self.setData({
                length: length,
                windowWidth: windowWidth,
                marquee2_margin:
                  length < windowWidth
                    ? windowWidth - length
                    : self.data.marquee2_margin, //当文字长度小于屏幕长度时，需要增加补白
              })
              self.run1() // 水平一行字滚动完了再按照原来的方向滚动
              self.run2() // 第一个字消失后立即从右边出现
            }
            it.looptext = looptext
            self.setData({
              memberData: it,
            })
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      // 页面显示
    },
    run1: function() {
      var vm = this
      var interval = setInterval(function() {
        if (-vm.data.marqueeDistance < vm.data.length) {
          vm.setData({
            marqueeDistance: vm.data.marqueeDistance - vm.data.marqueePace,
          })
        } else {
          clearInterval(interval)
          vm.setData({
            marqueeDistance: vm.data.windowWidth,
          })
          vm.run1()
        }
      }, vm.data.interval)
    },

    run2: function() {
      var vm = this
      var interval = setInterval(function() {
        if (-vm.data.marqueeDistance2 < vm.data.length) {
          // 如果文字滚动到出现marquee2_margin=30px的白边，就接着显示
          vm.setData({
            marqueeDistance2: vm.data.marqueeDistance2 - vm.data.marqueePace,
            marquee2copy_status:
              vm.data.length + vm.data.marqueeDistance2 <=
              vm.data.windowWidth + vm.data.marquee2_margin,
          })
        } else {
          if (-vm.data.marqueeDistance2 >= vm.data.marquee2_margin) {
            // 当第二条文字滚动到最左边时
            vm.setData({
              marqueeDistance2: vm.data.marquee2_margin, // 直接重新滚动
            })
            clearInterval(interval)
            vm.run2()
          } else {
            clearInterval(interval)
            vm.setData({
              marqueeDistance2: -vm.data.windowWidth,
            })
            vm.run2()
          }
        }
      }, vm.data.interval)
    },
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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  })
)
