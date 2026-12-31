// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: '',
      listDataType: 1,
      listPageSize: 3,
      listPageIndex: 1,
      listData: [],
      loading: false, //加载状态   true表示加载中
      loadText: '',
      over: false,
      APIDomain: getApp().globalData.domain + 'api/fun/', //api域名
      WebDomain: getApp().globalData.domain + 'a/fun/', //web域名
      backgroundValue: 'rgba(255, 255, 255, 0)',
      checked: true,
      headerHeight: '',
      isLogin: false,
      jifen: getApp().globalData.jifen,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      // this.getList();
      let that = this
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          that.setData({
            windowHeight: res.windowHeight,
          })
        },
      })
      wx.createSelectorQuery()
        .select('#normal-header')
        .boundingClientRect(rect => {
          //console.log("rect.heightttttttttttttttttttttttttttttttttt" + rect.height)
          if (rect && rect.height) {
            this.setData({
              headerHeight: rect.height,
            })
          }
        })
        .exec()
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    onShow: function() {
      this.setData({
        listPageIndex: 1,
        listData: [],
        loading: false, //加载状态   true表示加载中
        loadText: '',
        over: false,
      })
      this.getList(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    getList: function(first) {
      let _this = this
      if (_this.data.loading) {
        //加载中
        return
      }
      if (_this.data.over) {
        //加载完成
        return
      }
      _this.setData({
        loading: true,
        loadText: '正在加载中...',
      })
      if (!first) {
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
      }
      const PageIndex = this.data.listPageIndex
      let postData = {
        MallID: getApp().globalData.mallId,
        DataType: this.data.listDataType,
        PageSize: this.data.listPageSize,
        PageIndex: this.data.listPageIndex,
      }
      common.invokeAPI(this.data.APIDomain + '/Lottery/V1/Fortune/GetList', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res.d) {
            let resData = res.d.DataList
            // console.log("resdddddddddddddddddddddddddd" + JSON.stringify(resData));
            if (resData == null || resData.length == 0) {
              if (first) {
                _this.setData({
                  loading: false,
                  loadText: '暂无数据',
                })
              } else {
                _this.setData({
                  loading: false,
                  loadText: '以上为全部',
                })
              }
              _this.data.over = true
            } else {
              for (var i in resData) {
                resData[i].Photo = common.formatImgUrl(resData[i].Photo, 750, 750)
              }

              let listData = _this.data.listData.concat(resData)
              _this.setData({
                listData: listData,
                listPageIndex: PageIndex,
                loading: false,
                loadText: '',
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
          _this.setData({
            loading: false,
            loadText: '',
          })
        },
      })
    },
    gotoDetail: function(e) {
      let ID = e.currentTarget.dataset.id
      common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/lottery/detail?ID=' + ID)
    },
    loadMore: function(e) {
      let listPageIndex = this.data.listPageIndex
      if (this.data.loading) return
      this.setData({
        listPageIndex: listPageIndex + 1,
      })
      //console.log(this.data.communityPageIndex);
      this.getList(false)
    },
    tabCheck: function(e) {
      let tab = e.currentTarget.dataset.tab
      if (tab == 'left') {
        this.setData({
          checked: true,
          listDataType: 1,
          listPageIndex: 1,
          listData: [],
          loading: false, //加载状态   true表示加载中
          loadText: '',
          over: false,
        })
        this.getList(true)
      } else {
        this.setData({
          checked: false,
          listDataType: 2,
          listPageIndex: 1,
          listData: [],
          loading: false, //加载状态   true表示加载中
          loadText: '',
          over: false,
        })
        this.getList(true)
      }
    },
    gotoMylottery: function() {
      common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/lottery/mylottery')
    },
    handleCountDownEnd(e) {
      // console.log(e.currentTarget.dataset.index);
      // let i = e.currentTarget.dataset.index;
      // this.setData({
      //   [`listData[${i}].PrizeCountDown`]: null
      // })
      this.setData({
        listPageIndex: 1,
        listData: [],
        loading: false, //加载状态   true表示加载中
        loadText: '',
        over: false,
      })
      this.getList(true)
    },
  })
)
