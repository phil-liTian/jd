Page({
  uid: '',
  imgURL: '',
  imgPath: '',
  data: {
    window_w: 360,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.setData({
      window_w: this.sysinfo.windowWidth,
      show_img: false
    });

    if (!options.hasOwnProperty('file') || options.file.length < 10) {
      wx.navigateBack();
      return;
    }
    this.imgURL = options.file;
    this.setData({
      show_img: true,
      url: this.imgURL
    })
  },
  onBack() {
    wx.navigateBack();
  },
  onSave() {
    var that = this;
    wx.showLoading({
      title: '保存中',
    });
    if (this.imgPath == '') {
      wx.getImageInfo({
        src: this.imgURL,
        success(res) {
          wx.hideLoading();
          that.imgPath = res.path;
          wx.saveImageToPhotosAlbum({
            filePath: that.imgPath,
            success: function (res2) {
              wx.showToast({
                title: '照片已经保存到您的相册中',
                icon: 'none'
              });
            }
          });
        }
      });
    } else {
      wx.saveImageToPhotosAlbum({
        filePath: that.imgPath,
        success: function (res2) {
          wx.showToast({
            title: '照片已经保存到您的相册中',
            icon: 'none'
          });
        }
      });
    }
  },
  onShareAppMessage() {
    return {
        title: '用心好生活节',
        imageUrl: '../../assets/share.png',
        path: 'pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
    } 
  },
})