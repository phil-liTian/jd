const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据height
     */
    data: {
      indicatorDots: true,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      imgUrls: [
        'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png',
        'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png',
        'https://i1.mallcoo.cn/sp_mall/61k0m5b8-695f-488e-be84-2ca050b64a8b.png',
      ],
      navBarData: [], //分类
      hiddenMask: true, //是否隐藏遮罩层
      hiddenFilterBox: true, //是否隐藏筛选弹窗框
      filtrateData: [
        { CategoryID: 1, CategoryName: '代金券', selected: false },
        { CategoryID: 2, CategoryName: '折扣券', selected: false },
        { CategoryID: 3, CategoryName: '兑换券', selected: false },
        { CategoryID: 4, CategoryName: '优惠券', selected: false },
        { CategoryID: 5, CategoryName: '停车券', selected: false },
      ], //筛选分类数据
      showBoxTopStyle: '',
      showScorllViewStyle: '',
      circleCouponList: [],
      circleList: [],
      showPage: true,
      _ID: '', //circleID
      _SortBy: 'Rank', //排序类型  最热：Rank,  最新：PushTime
      //_SortDirection: "desc",//"排序方式"  降序：desc  升序：asc
      _Type: [], //”券类型”  1：代金券，2.折扣券，3.兑换券，4.优惠券，5.停车券
      loading: false, //加载状态   true表示加载中
      loadText: '',
      giftAPIDomain: getApp().globalData.domain + 'api/sns/', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/custom/', //web域名
      isShowNoUser: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        _ID: options.ID,
      })
      this.getCircleCouponList(true)
      this.getCircleList()
      wx.createSelectorQuery()
        .select('#hd_nav1')
        .boundingClientRect(rect => {
          if (rect && rect.height) {
            this.setData({
              showBoxTopStyle: `top: ${rect.height}px;`,
              showScorllViewStyle: `padding-top: ${rect.height}px;`,
            })
          }
        })
        .exec()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      //顶部筛选导航
      var listNavData = [
        {
          type: 'hot',
          title: '最热',
          eventName: 'getHotData',
          selected: true,
        },
        {
          type: 'new',
          title: '最新',
          eventName: 'getNewData',
          selected: false,
        },
        {
          type: 'filter',
          title: '筛选',
          eventName: 'getFilterData',
          selected: false,
        },
      ]
      this.setData({
        navBarData: listNavData,
      })
    },
    checkUser: function() {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
          successCallback: function(res) {
            if (res.d) {
              let IsUser = res.d.IsUser
              resolve({ IsUser })
            }
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res)
          },
        })
      })
    },
    getCircleCouponList: function(first) {
      let _this = this
      if (_this.data.loading) {
        //加载中
        return
      }
      _this.setData({
        loading: true,
      })
      if (!first) {
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        CircleID: _this.data._ID,
        SortBy: _this.data._SortBy, //排序类型  最热：Rank,  最新：PushTime
        //SortDirection: _this.data._SortDirection,//"排序方式"  降序：desc  升序：asc
        Type: _this.data._Type, //”券类型”  1：代金券，2.折扣券，3.兑换券，4.优惠券，5.停车券
      }
      common.invokeAPI(this.domain + 'api/custom/Community/GetCircleCouponList', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res.d) {
            let resData = res.d
            //console.log("resDataaaaaaaaaaaaaaaaaaa"+JSON.stringify(resData));
            if (resData == null || resData.length == 0) {
              _this.setData({
                loading: false,
                loadText: '暂无数据',
                circleCouponList: [],
              })
            } else {
              for (var i in resData) {
                let src = resData[i].Photo
                  ? common.formatImgUrl(resData[i].Photo, 140, 0, 3, 100, '_raw')
                  : 'https://i1.mallcoo.cn/sp_mall/6cu6d19b-e8cf-4e8d-8d56-3fa6e0d8d7cb.png'
                resData[i].Photo = src
              }
              _this.setData({
                loading: false,
                loadText: '- THE END -',
                circleCouponList: resData,
              })
            }
          }
        },
        errorCallback: function(res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    getCircleList: function() {
      let pageIndex = 0
      let pageSize = 10
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        PageIndex: pageIndex,
        PageSize: pageSize,
      }
      let _this = this
      common.invokeAPI(this.domain + 'api/custom/Community/GetCircleList', postData, {
        successCallback: function(res) {
          if (res.d) {
            let resData = res.d
            //console.log("circleList" + JSON.stringify(resData));
            for (let i in resData) {
              resData[i].BackGroundImage = common.formatImgUrl(resData[i].BackGroundImage, 332, 0, 3, 100, '_raw')
              for (let j in resData[i].UserAvatars) {
                resData[i].UserAvatars[j] = common.formatImgUrl(resData[i].UserAvatars[j], 54, 54, 0, 100, '_raw')
              }
            }
            _this.setData({
              circleList: resData,
            })
          }
        },
        errorCallback: function(res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    /**
     * 切换顶部选项卡
     */
    selectedNavMenu: function(e) {
      var data = []
      var type = e.currentTarget.dataset.type
      this.data.navBarData.forEach(function(item, index) {
        if (item.type == type) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
      })
    },

    /**
     * 获取最热数据
     */
    getHotData: function(callback) {
      console.log('HotData')
      this.setData({
        _SortBy: 'Rank',
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.getCircleCouponList(false)
    },
    /**
     * 获取最新数据
     */
    getNewData: function() {
      this.setData({
        //orderField: 7,
        hiddenFilterBox: true,
        hiddenMask: true,
        _SortBy: 'PushTime',
      })
      this.getCircleCouponList(false)
    },
    /**
     * 获取筛选数据
     */
    getFilterData: function() {
      this.setData({
        _SortBy: '',
        hiddenFilterBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    },
    /**
     * 选择排序-子项
     */
    selectedSortMenu: function(e) {
      let filtrateData = this.data.filtrateData
      let id = e.currentTarget.dataset.id
      for (let i in filtrateData) {
        if (filtrateData[i].CategoryID == id) {
          if (filtrateData[i].selected) {
            filtrateData[i].selected = false
          } else {
            filtrateData[i].selected = true
          }
        }
      }
      this.setData({
        filtrateData: filtrateData,
      })
    },
    //筛选重置
    filtrateDataReset: function() {
      let filtrateData = this.data.filtrateData
      for (var i in filtrateData) {
        filtrateData[i].selected = false
      }
      this.setData({
        filtrateData: filtrateData,
      })
    },
    filtrateDataSearch: function() {
      let filtrateData = this.data.filtrateData
      var idList = []
      for (var i in filtrateData) {
        if (filtrateData[i].selected) {
          idList.push(filtrateData[i].CategoryID)
        }
      }
      var data = []
      this.data.navBarData.forEach(function(item, index) {
        item.selected = false
      })
      data = this.data.navBarData
      this.setData({
        _Type: idList,
        hiddenFilterBox: true,
        hiddenMask: true,
        navBarData: data,
      })
      this.getCircleCouponList(false)
    },
    // 点击遮罩
    resetBoxStatus: function() {
      var data = []
      this.data.navBarData.forEach(function(item, index) {
        item.selected = false
      })
      data = this.data.navBarData
      let filtrateData = this.data.filtrateData
      let type = this.data._Type
      for (let i in filtrateData) {
        filtrateData[i].selected = false
        for (let j in type) {
          //2,3
          if (filtrateData[i].CategoryID == type[j]) {
            filtrateData[i].selected = true
          }
        }
      }
      this.setData({
        navBarData: data,
        hiddenFilterBox: true,
        hiddenMask: true,
        filtrateData: filtrateData,
      })
      //console.log(JSON.stringify(this.data.navBarData))
    },
    gotoCircleList: function(e) {
      let routeurl = 'views/sns/circle/list/index',
        pages = getCurrentPages(),
        index = pages.findIndex(item => {
          return item.route == routeurl
        })

      //圈子列表页可能没有打开过
      if (index < 0) {
        common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/circle/list')
        return
      }
      let goindex = pages.length - (index + 1)

      console.log(goindex, '去哪儿去哪儿')
      wx.navigateBack({
        delta: goindex,
      })
    },
    gotoCircleDetail: function(e) {
      let id = e.currentTarget.dataset.id,
        routeurl = 'views/sns/circle/detail/index',
        pages = getCurrentPages(),
        index = pages.findIndex(item => {
          return item.route == routeurl
        })

      if (index < 0) {
        common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/circle/detail?ID=' + id)
        return
      }
      let goindex = pages.length - (index + 1)

      const eventChannel = this.getOpenerEventChannel()

      wx.navigateBack({
        delta: goindex,
        success: function() {
          eventChannel.emit('acceptDataFromCoupon', {
            id,
          })
        },
      })
    },
    collectCircleCoupon: function(e) {
      let _this = this
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            _this.setData({
              isShowNoUser: true,
            })
          } else {
            let putId = e.currentTarget.dataset.putid
            let postData = {
              MallID: getApp().globalData.mallId,
              UID: common.getUid(),
              CircleID: _this.data._ID,
              PutID: putId,
            }
            common.invokeAPI(_this.domain + 'api/custom/Community/CollectCircleCoupon', postData, {
              successCallback: function(res) {
                if (res.m === 1) {
                  wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: '领取成功',
                  })
                  _this.getCircleCouponList()
                }
              },
              errorCallback: function(res) {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: res.e ? res.e : res.errMsg,
                })
              },
            })
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    //取消用户违规弹框
    cancelIsUser: function() {
      this.setData({
        isShowNoUser: false,
      })
    },
    //用户违规弹框去反馈跳转
    gotoFeedback: function() {
      this.setData({
        isShowNoUser: false,
      })
      let mallid = getApp().globalData.mallId
      let url = getApp().globalData.domain + 'a/home/' + mallid + '/Feedback/List'
      common.goRoutePage(url)
    },
    useCircleCoupon: function(e) {
      let cviid = e.currentTarget.dataset.cviid
      let mallid = getApp().globalData.mallId
      let url = getApp().globalData.domain + 'a/coupon/' + mallid + '/MyCoupon/Details?couponID=' + cviid
      common.goRoutePage(url)
    },
  }),
)
