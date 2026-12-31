// gmservice/me.js
Page({
  ctx: null,
  canvas: null,
  data: {
    window_w: 360,
    window_h: 360,
  },

  onLoad: function (options) {
    var that = this;
    var _diff = 0;
    this.sysinfo = wx.getSystemInfoSync();
    var ratio = this.sysinfo.windowHeight / this.sysinfo.windowWidth;
    if (ratio < 1.9)
      _diff = 10;

    this.setData({
      window_w: this.sysinfo.windowWidth,
      window_h: this.sysinfo.windowHeight,
      diff: _diff,
    });
  },
  onReady() {
    var that = this;
    const query = wx.createSelectorQuery()
    query.select('#myCanvas')
      .fields({
        node: true,
        size: true
      })
      .exec((res) => {
        that.canvas = res[0].node;
        that.ctx = that.canvas.getContext('2d');
        that.canvas.width = 900;
        that.canvas.height = 1350;
      })
  },
  onBack() {
    wx.navigateBack();
  },
  onMyMission() {
    wx.navigateTo({
      url: '../mission/list'
    })
  },
  onUpload() {
    this.openFromGallery();
  },
  openFromGallery() {
    var that = this;
    wx.chooseImage({
      count: 1,
      sizeType: ['compressed'],
      sourceType: ['album', 'camera'],
      success(res) {
        const tempFilePaths = res.tempFilePaths;
        var tempImagePath = tempFilePaths[0];
        wx.getImageInfo({
          src: tempImagePath,
          success: function (imgData) {
            that.drawImage(tempImagePath, imgData);
          }
        });
      },
      fail(res) {
        wx.showToast({
          title: '文件读取失败',
          icon: 'none'
        });
      },
      complete() {}
    });
  },
  //绘制到画布，进行缩放裁剪到600*900，保存到文件
  drawImage(filePath, imgData) {
    var that = this;
    var img_w = imgData.width;
    var img_h = imgData.height;
    var src_x = 0;
    var src_y = 0;
    var src_w = 0;
    var src_h = 0;
    const ratio = 0.6666667;
    if (img_w / img_h > ratio) {
      src_x = (img_w - img_h * ratio) / 2;
      src_y = 0;
      src_w = img_h * ratio;
      src_h = img_h;
    } else {
      src_x = 0;
      src_y = (img_h - img_w / ratio) / 2;
      src_w = img_w;
      src_h = img_w / ratio;
    }
    let img = that.canvas.createImage();
    img.src = filePath;
    img.onload = () => {
      that.ctx.drawImage(img, src_x, src_y, src_w, src_h, 0, 0, 900, 1350);
      //save to file
      wx.canvasToTempFilePath({
        x: 0,
        y: 0,
        width: 900,
        height: 1350,
        destWidth: 900,
        destHeight: 1350,
        quality: 0.8,
        fileType: 'jpg',
        canvas: that.canvas,
        success(res) {
          var imgPath = res.tempFilePath;
          that.nextStep(imgPath);
        },
        fail(res) {
          wx.showToast({
            title: '文件读取失败',
            icon: 'none'
          })
        }
      })
    }
  },
  nextStep(imgPath) {
    wx.navigateTo({
      url: 'upload/index?file=' + imgPath
    })
  },
  onHelp() {
    wx.navigateTo({
      url: 'help',
    }); 
  },
  onShareAppMessage() {
    return {
        title: '用心好生活节',
        imageUrl: '../assets/share.png',
        path: 'pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
    }
  }
})