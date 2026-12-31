// views/shopping/product/commentlist/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      commentList: [],
      pi: 1,
      productID: 0,
      isOver: false,
      loading: false,
      shopID: '',
      hasLoadingText: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        productID: options.productID,
        shopID: options.shopID || 0,
      })
      this.getCommentList()
    },

    getCommentList: function() {
      if (this.data.isOver) {
        return
      }
      this.setData({
        loading: true,
        hasLoadingText: true,
        loadText: '加载中',
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let self = this
      let commentList = this.data.commentList
      let pi = this.data.pi
      var url =
        api.ApiRootUrl_Shopping +
        'Comment/GetList?_mid=' +
        getApp().globalData.mallId +
        '&productID=' +
        this.data.productID +
        '&pi=' +
        pi +
        '&ps=10' +
        '&shopID=' +
        this.data.shopID
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(result) {
            wx.hideLoading()

            if (result.m == 1) {
              if (result.d && result.d.length > 0) {
                if (result.d.length < 10) {
                  self.setData({
                    loadText: '以上为全部',
                    isOver: true,
                  })
                }
                for (var i in result.d) {
                  let detail = result.d[i]
                  if (common.isNullOrEmpty(detail.Avatar)) {
                    detail.Avatar = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/user-avatar.png'
                  } else {
                    let avatar = self.getUrl(detail.Avatar)
                    detail.Avatar = common.getAvatar(avatar, 80, 80, 1, 80)
                  }
                  if (detail.PhotoList && detail.PhotoList.length > 0) {
                    for (var n in detail.PhotoList) {
                      let url = self.getUrl(detail.PhotoList[n].Url)
                      detail.PhotoList[n].Url = common.formatImgUrl(url)
                    }
                  }
                  let name = detail.NickName
                  if (name.length > 1) {
                    if (name.length == 2) {
                      let end = name.substr(name.length - 1, 1)
                      name = name.replace(new RegExp('(.*)' + end), '$1*')
                    } else {
                      let start = name.substr(0, 1)
                      let end = name.substr(name.length - 1, 1)
                      name = start + '**' + end
                    }
                  }
                  detail.CommentTime = common.dateFormat(detail.CommentTime, 'yyyy-MM-dd')
                  if (common.isNullOrEmpty(detail.Content)) {
                    detail.Content = '此用户未填写评价内容'
                  }
                  detail.NickName = name

                  if (detail.Score <= 2) {
                    detail.scoreTxt = '非常差'
                  } else if (detail.Score <= 4) {
                    detail.scoreTxt = '较差'
                  } else if (detail.Score <= 6) {
                    detail.scoreTxt = '一般'
                  } else if (detail.Score <= 8) {
                    detail.scoreTxt = '不错'
                  } else if (detail.Score <= 10) {
                    detail.scoreTxt = '非常好'
                  }
                  commentList.push(detail)
                }
                pi++
                self.setData({
                  commentList: commentList,
                  pi: pi,
                })
                //console.log(JSON.stringify(commentList))
              } else {
                if (commentList.length > 0) {
                  self.setData({
                    loadText: '以上为全部',
                    isOver: true,
                  })
                } else {
                  self.setData({
                    loadText: '暂无数据',
                    isOver: true,
                  })
                }
              }
            } else {
              common.showToast(res.e)
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            common.showToast(res.e)
          },
        }
      )
    },

    getUrl: function(url) {
      var urlold = 'i1.mallcoo.cn/'
      if (url.indexOf(urlold) != -1) {
        url = url.substring(url.indexOf(urlold) + urlold.length)
      }
      return url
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

    imgPreview: function(e) {
      common.imgPreview(e)
    },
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
    onReachBottom: function() {
      this.getCommentList()
    },
  })
)
