// views/comment/add/add.js
var $SiteDomain_API = ''
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    msg: '',
    _sid: '',
    pageTitle: '写评论',
    Photo: [],
    showImg: true,
    processing: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this
    $SiteDomain_API = api.ApiRootUrl_Content // home api
    let id = options.id
    let aid = options.aid
    let tn = options.tn
    let showImg = true
    if (id != 0 || tn != ''){
      showImg = false
    }
    this.setData({
      id: id,
      aid: aid,
      tn: tn,
      showImg: showImg,
    })

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  // 提交评论
  sendComment: function () {
    var that = this
    
    var postData = {
      mallid: getApp().globalData.mallId,
      c: that.data.msg,
      pl: that.data.Photo,
      aid: that.data.aid,
      pid: that.data.id,
      tn: that.data.tn,
    }
    common.invokeAPI(`${$SiteDomain_API}comment/AddComment`, postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) { 
          that.setData({
            processing: false,
          })
          let pages = getCurrentPages()
          let prevPage = pages[pages.length - 2]  // 上一个页面
          prevPage.setData({
            isComment: true,
          })
          wx.showToast({
            title:'评论已提交，审核中',
            icon: 'none',
            duration: 3000,
          })
          setTimeout(() => {
            wx.navigateBack({
              delta: 1,
            })

          }, 3000)

        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        that.setData({
          processing: false,
        })
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })

  },

  msgSecCheck: function () {
    var that = this
    if (that.data.processing) {
      common.showToast('请勿重复提交')
      return
    }
    var postData = {
      MallID: getApp().globalData.mallId,
      MsgContent: that.data.msg,
    }
    that.setData({
      processing: true,
    })
    common.invokeAPI(`${api.ApiRootUrl_LiteApp}SecCheck/MsgSecCheck`, postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) {
          that.sendComment()
        }
      },
      errorCallback: function (res) {
        // common.showToast(res.e)
        that.setData({
          processing: false,
        })
        wx.navigateBack({
          delta: 1,
        })
      },
    })
  },
  // 提交评论
  sendData: function () {
    var that = this
    let msg = that.data.msg
    if (common.isNullOrEmpty(msg) || msg.length < 5) {
      common.showToast('请填写至少5个字')
      return
    }
    if (that.data.Photo.length) {
      that.msgSecCheck()
    } else {
      if (common.isNullOrEmpty(msg)){
        return
      }
      that.msgSecCheck()
    }
  },
  // 上传图片和删除图片时判断提交按钮状态，以及留言状态
  uploadStatus: function (e) {
    if (e.detail.hasOwnProperty('folderFilePaths')) {
      this.setData({
        Photo: e.detail.folderFilePaths,
      })
    }
    if (e.detail.hasOwnProperty('value')) {
      this.setData({
        msg: e.detail.value,
      })
    }
  },
}))
