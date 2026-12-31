const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
var $Domain_custom_API = getApp().globalData.domain + 'api/custom/'
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight + 44,
      pageIndex: 1,
      pageSize: 10,
      over: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      list: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      $mid = getApp().globalData.mallId
      $Domain_custom_API = getApp().globalData.domain + 'api/custom/'
      this.getInvitedHistory()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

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
     * 获取数据
     */
    getInvitedHistory: function() {
      let _this = this
      if (_this.data.over) {
        return
      }
      var over = false,
        hasNoDataText = false,
        hasLoadingText = false,
        loadText = ''
      var requestData = {
        MallID: $mid,
        UID: common.getUid(),
        pageIndex: _this.data.pageIndex,
        pageSize: _this.data.pageSize,
      }
      common.invokeAPI($Domain_custom_API + 'XTD/GetInvitedHistory', requestData, {
        successCallback: function(res) {
          let data = res.d
          var str = ''
          // 最后一页
          if (data.List != null) {
            var _count = data.InviteCount
            var _normalIndex = 0
            var _rewardCount = 0
            //是否有奖励
            if (data.List.length > data.InviteCount) {
              //处理头部数据
              for (var _i = 0; _i < data.List.length; _i++) {
                if (data.List[_i].RewardStatus != 1) {
                  _normalIndex = _i
                  var isfull = false
                  if (data.RewardCount >= data.LimitCount) {
                    isfull = true
                  }
                  for (var _j = _i; _j >= 0; _j--) {
                    if (isfull) {
                      data.List[_j].InviteIndex = 0
                    } else {
                      data.List[_j].InviteIndex = data.InviteCount - 1 - _j
                    }
                  }
                  break
                }
              }
              for (var _i = _normalIndex; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = _count
                _count--
                if (_count === 0) {
                  _count = data.InviteCount
                }
              }
            } else {
              for (var _i = 0; _i < data.List.length; _i++) {
                data.List[_i].InviteIndex = data.List.length - _i
              }
            }
            console.log(data)
            if (data.List.length < _this.data.pageSize) {
              over = true
              if (_this.data.pageIndex == 1 && data.List.length == 0) {
                hasNoDataText = true
              } else {
                hasLoadingText = true
                loadText = '以上为全部'
              }
            } else {
              hasLoadingText = true
              loadText = '正在加载中...'
            }
          } else {
            hasNoDataText = true
            over = true
            return
          }
          console.log(data.list)
          var list = _this.data.list.concat(data.List)
          console.log(list)
          _this.setData({
            list: list,
            hasLoadingText: hasLoadingText,
            hasNoDataText: hasNoDataText,
            loadText: loadText,
            over: over,
            pageIndex: ++_this.data.pageIndex,
          })
        },
        errorCallback: function() {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },
    /**
     * 下拉加载更多
     */
    loadMore: function() {
      this.getInvitedHistory()
    },
  })
)
