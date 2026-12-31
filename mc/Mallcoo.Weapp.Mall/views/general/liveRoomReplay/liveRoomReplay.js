// views/general/liveRoomList/liveRoomList.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

var curTime = 0;

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    url:"",
    videoList: [],
    index: 0,
    videoHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let url = options.url;
    url = decodeURIComponent(decodeURIComponent(url))
    var videoList = url.split('&')
    if(videoList.length){
      this.setData({
        url: videoList[0],
        videoList: videoList
      })
    }
  },

  handlePlayEnd: function(e){
    if(new Date().getTime() - curTime <= 500) return
      curTime = new Date().getTime()
    if(this.data.index == this.data.videoList.length - 1){
      common.showToast('已播放结束')
    }else{
      common.showToast('正在播放下一个视频')
      this.handleVideoPlay(this.data.index + 1)
    }
  },

  handleVideoPlay: function(i){
    this.setData({
      index: i,
      url: this.data.videoList[i]
    })
  },

  videoErrorCallback: function (e) {
    console.log('视频错误信息:' + e.detail.errMsg)
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {},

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
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

})
)
