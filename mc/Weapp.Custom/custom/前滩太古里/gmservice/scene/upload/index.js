Page({
  uid: '',
  mobile: '',
  imgPath: '',
  txtValue: '',
  data: {
    window_w: 360,
    show_terms: false,
    show_input: true,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.setData({
      window_w: this.sysinfo.windowWidth
    });
    if (!options.hasOwnProperty('file') || options.file.length < 10) {
      wx.navigateBack();
      return;
    }

    this.imgPath = options.file;
    this.mobile = wx.getStorageSync('wellmap_mobile');
    if (this.mobile.length == 0) {
      wx.navigateBack();
    }
    console.log(this.mobile);
  },
  onInput(e) {
    this.txtValue = e.detail.value;
  },
  onBack() {
    wx.navigateBack();
  },
  onNext() {
    var that = this;
    wx.showModal({
      title: '提示',
      content: '您确认上传及生成照片吗？',
      success (res) {
        if (res.confirm) {
          that.doUpload();
        } else if (res.cancel) {
          console.log('用户点击取消')
          wx.showLoading({
            title: '上传中',
          });
        }
      }
    });
  },
  onTerms() {
    this.setData({
      show_terms: true,
      show_input: false,
    })
  },
  doUpload() {
    wx.showLoading({
      title: '上传中',
    });
    wx.uploadFile({
      url: 'https://www.iffline.com/api/wellmap/upload',
      filePath: this.imgPath,
      name: 'file',
      header: {
        "content-type": "multipart/form-data",
      },
      formData: {
        'mobile': this.mobile,
        'text': this.txtValue
      },
      fail: function (res) {
        wx.showToast({
          title: '上传失败：' + res,
          icon: 'none'
        });
        return;
      },
      success: function (res) {
         var retData = JSON.parse(res.data);
        if (retData.code == 1) {
          wx.redirectTo({
            url: 'preview?file=' + retData.data.url
          });
        } else {
          wx.showToast({
            title: '上传失败：' + retData.data.msg,
            icon: 'none'
          });
        }
      },
      complete: function(){
        wx.hideLoading();
      }
    });
  },
  onClose() {
    this.setData({
      show_terms: false,
      show_input: true,
      value: this.txtValue
    })
  },
  debug(msg) {
    wx.showToast({
      title: msg,
      icon: 'none'
    });
  }
})