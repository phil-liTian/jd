
const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js");
const app = getApp();
const util = require("../../utils/util.js");
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    pageTitle: '影片详情',
    isSo: true,
    switchopen: false,
    movieData:{},
    isShowSwitch: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function() {
    let that = this;
    that.setData({
      _fid: that.options.FID || 0,
      _cid: that.options.CID || 0,
    })
    that.getFilm();
  },
  onShow: function(){
  },
  getFilm(){
    let that = this

    let postData = {
      FilmID: that.data._fid,
      MallID: getApp().globalData.mallId,
      CinemaID: that.data._cid,
    }
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetFilmDetail`, postData, {
      successCallback: function (res) {
        console.log("Cinema/GetFilmDetail", res);
        if (res.m == 1) {
          
          that.setData({
            movieData: res.d || {}
          })

          that.getInfo();
        }
      },
      errorCallback: function (res) {

      }
    })
  },
  getInfo(){
    let that = this;
    wx.createSelectorQuery().select('#content').boundingClientRect((rect) => {
      console.log("rect", rect);
      if (rect != null) {
        if (rect.height > 60){
          that.setData({
            isSo: false,
            switchopen: true,
            isShowSwitch: true,
          })
        }else{
          that.setData({
            isSo: false
          })
        }
      }
    }).exec();
  },
  switch: function() {
    if (!this.data.isShowSwitch) return
    this.setData({
      switchopen: !this.data.switchopen,
    })
  },
  preimg: function(e){
    wx.previewImage({
      current: e.currentTarget.dataset.url, // 当前显示图片的http链接
      urls: this.data.movieData.imgs,
    })
  },
}))
