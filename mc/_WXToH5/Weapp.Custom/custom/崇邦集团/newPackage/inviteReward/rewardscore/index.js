const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: '',
      index: '',
      pageIndex: 1,
      pageSize: 10,
      over: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      list: [],
    },
    golottery: function(e){
      let self = this;
      let type = e.currentTarget.dataset.type
      let itemID = e.currentTarget.dataset.itemid
      if(type == 2){

        var url = getApp().globalData.domain + "a/lottery/" + getApp().globalData.mallId + "?biid=" + itemID;
        common.goRoutePage(url);

      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let _this = this
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          _this.setData({
            windowHeight: res.windowHeight,
          })
        },
      })
      console.log(this.data.navigationBarHeight)
      this.getRewardRecord(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    _click: function(e) {
      let index = e.currentTarget.dataset.index
      //console.log(index, 'index')
      this.setData({
        index: index,
      })
      this.getRewardRecord(true)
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
    getRewardRecord: function(first) {
      var _this = this
      if (first) {
        _this.setData({
          pageIndex: 1,
          list: [],
          isOver: false,
        })
      }
      console.log(_this.data.isOver, '_this.data.isOver')
      if (_this.data.isOver) {
        return
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        pageIndex: _this.data.pageIndex,
        pageSize: _this.data.pageSize,
        Type: _this.data.index,
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var over = false,
        tips = ''
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Invite/GetBeInviteRewardRecord', postData, {
        successCallback: function(res) {
          console.log(res)
          var result = res.d //
          if (result != null && result.length > 0) {
            if (result.length < _this.data.pageSize) {
              over = true
              tips = '以上为全部'
            } else {
              tips = '正在加载中...'
            }
            for (var i = 0; i < result.length; i++) {
              result[i].RewardTime = common.isNullOrEmpty(result[i].RewardTime) ? '' : common.dateFormat(result[i].RewardTime, 'yyyy.MM.dd HH:mm')
              result[i].usefulLife =
                common.isNullOrEmpty(result[i].EnableTime) || common.isNullOrEmpty(result[i].ExpiredTime)
                  ? ''
                  : common.dateFormat(result[i].EnableTime, 'yyyy.MM.dd') + '-' + common.dateFormat(result[i].ExpiredTime, 'yyyy.MM.dd')
              if (result[i].Type == 1) {
                result[i].Name = '获得' + result[i].RewardBonus + '积分'
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//62h80acb-9619-40c4-88f8-27c9ee2bcf20.png'
              } else if (result[i].Type == 2) {
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//61he0e75-bf69-4788-89bd-bcb22e7bad16.png'
              } else if (result[i].Type == 3) {
                result[i].imgURl = 'http://i1.mallcoo.cn/sp_mall//67h1028d-0307-442b-8a3d-c0e42f2e5935.png'
              }
            }

            var list = _this.data.list.concat(result)
            var pageIndex = ++_this.data.pageIndex

            _this.setData({
              list: list,
              pageIndex: pageIndex,
              isOver: over,
              hasLoadingText: true,
              loadText: tips,
              hasNoDataText: false,
            })
          } else {
            _this.setData({
              isOver: true,
              hasLoadingText: _this.data.pageIndex == 1 ? false : true,
              loadText: '以上为全部',
              hasNoDataText: _this.data.pageIndex == 1 ? true : false,
            })
          }
          wx.hideLoading()
        },
        errorCallback: function(res) {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    loadMore() {
      console.log(33)
      console.log(this.data.isOver, '_this.data.isOver')
      this.getRewardRecord(false)
    },
  })
)
