// views/comment/list/list.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const app = getApp()
var $mid = 0
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      pageIndex: 1,
      _sid: '', //上铺id
      commentListData: [], //评论列表数据
      pageTitle: '评论列表',
      addCommentUrl: '',
      isComment: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    initScollHeight() {
      //设置scroll滚动高度
      wx.createSelectorQuery()
        .select('#fixBtn')
        .boundingClientRect(res => {
          let height = 0
          if (res && res.height) {
            height = res.height
          }
          this.setData({
            windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - height,
          })
        })
        .exec()
    },

    //评论列表
    commentList: function(isMore) {
      var that = this
      var postData = {
        RID: this.data._sid,
        MallID: $mid,
        CommentType: 1,
        pageIndex: that.data.pageIndex,
        pageSize: 10,
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(api.ApiRootUrl_Home + 'Comment/GetList', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          var list = []
          var result = res.d
          result.List.forEach(function(item) {
            if (common.isNullOrEmpty(item.UserAvatar)) {
              item.imgAvatar = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/user-avatar.png'
            } else {
              item.imgAvatar = common.getAvatar(item.UserAvatar, 100, 100)
            }
            item.CommentTime = common.dateSlotFromat(item.CommentTime)
            if (common.isNullOrEmpty(item.ReplyContent)) {
              item.ReplyContent = ''
            }
            var arrImg = item.Photo.split(',')
            item.arrImg = []
            for (let j = 0; j <= arrImg.length - 1; j++) {
              item.arrImg = item.arrImg.concat(common.formatImgUrl(arrImg[j]))
            }
          })
          var addCommentUrl = that.domain + 'a/home/' + $mid + '/Comment/Add?rid=' + that.data._sid
          var pageIndex = 1
          pageIndex = ++that.data.pageIndex
          if (!isMore) {
            //上一次返回的清空原数据
            that.setData({
              commentListData: list,
              isComment: result.IsComment,
            })
          }
          that.initScollHeight()
          list = that.data.commentListData.concat(result.List)
          that.setData({
            commentListData: list,
            pageIndex: pageIndex,
            addCommentUrl: addCommentUrl,
          })
        },
        errorCallback: function(res) {
          wx.hideLoading()
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 加载更多
     */
    loadMore: function() {
      this.commentList(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      var that = this
      $mid = that.mallId
      this.setData({
        _sid: that.options.rid,
        pageIndex: 1,
      })

      this.commentList()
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

    imgPreview: function(e) {
      common.imgPreview(e)
    },
  })
)
