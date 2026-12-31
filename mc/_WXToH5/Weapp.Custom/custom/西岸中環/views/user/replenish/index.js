const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({
  data: {
    windowHeight: getApp().globalData.windowHeight,
    jifen: '',
    orderNo: '',
    showPic: false,
    pageStatus: 0,
    pixelRatio: 0, 
    screenWidth: 0, 
    screenHeight: 0,
    imageFullpath: '',
    previewImage: '',
    translateY: 0,
    submitloading: false,
    content: '',
    pic: '',
    rotate: '',
    scale: '',
  },
  showGuide() {
    this.setData({showPic: true})
  },
  closeGuide() {
    this.setData({showPic: false})
  },
  restart() {
    this.setData({
      imageFullpath: '',
      previewImage: '',
      translateY: 0
    })
    this.openOcr()
  },
  openActions() {
    const self = this
    wx.showActionSheet({
      itemList: ['拍照', '选择图片'],
      success (res) {
        if(res.tapIndex == 1) {
          self.chooseImage()
        }else if(res.tapIndex == 0) {
          self.openOcr()
        }
      },
      fail (res) {
        console.log(res.errMsg)
      }
    })
  },
  chooseImage() {
    const self = this
    wx.chooseImage({
      count: 1,
      sourceType: ['album'],
      success: function (res) {
        self.endcamera({
          detail: {
            tempImagePath: res.tempFilePaths[0]
          }
        })
      },
      fail: function (res) {
        if (res.errMsg.search('fail cancel') == -1) {
          common.showToast('图片选取失败 ：' + res.errMsg)
        }
      },
    })
  },
  openOcr() {
    const self = this
    self.setData({ pageStatus: 0.1 })
    self.selectComponent('#ocr_camera').checkCameraPermission()
  },
  erroracmera() {
    this.setData({ hasErrCamera: true })
    setTimeout(() => {
      this.setData({ hasErrCamera: false })
    }, 6000)
  },
  closecamera() {
    this.setData({
      pageStatus: 0,
    })
  },
  successcamera() {
    this.setData({ pageStatus: 1 })
  },
  endcamera(res) {
    const self = this
    self.setData({
      previewImage: res.detail.tempImagePath,
      tempFiles: res.detail.tempImagePath,
    }, () => {
      self.setData({
        realImageUrl: res.detail.tempImagePath,
        showUploadBtn: true,
      }, () => {
        wx.getImageInfo({
          src: res.detail.tempImagePath,
          success: (i) => {
            let scaleImgWidth = i.width
            let scaleImgHeight = i.height
            self.setData({
              rotateRatio: scaleImgWidth/scaleImgHeight,
            })
            self.uploadImage(scaleImgWidth, scaleImgHeight)
          }
        })
      })
    })
  },
  async uploadImage(width, height) {
    this.setData({
      pageStatus: 2,
      hasUploading: false,
    })
    // await this.handleWaitUpImage() //等待图片生成canvas完成
    const path = this.data.realImageUrl
    if (!path) return
    const self = this
    const fs = wx.getFileSystemManager()
    const base64 = ['data:image/jpg;base64,' + fs.readFileSync(path, 'base64')]
    common.uploadBase64('1.jpg', 'sp_photobonus', base64[0], {
      successCallback(res) {
        self.setData({
          pageStatus: 2.1,
          translateY: Math.floor((self.data.screenHeight-height/(width/self.data.screenWidth))/2)
        })
        if(self.data.hasUploading) return
        if (res && res.fullPath) {
          self.setData({
            imageFullpath: res.fullPath,
            hasUploading: false,
          })
        }else {
          common.showToast('图片上传失败请重试')
          self.setData({
            pageStatus: 0,
            hasUploading: false,
          })
        }
      },
      errorCallback(res) {
        console.log('error'+res)
        if(self.data.hasUploading) return
        common.showToast('图片上传失败请重试')
        self.setData({
          pageStatus: 0,
          hasUploading: false,
        })
      },
      authType: 1
    })
  },
  submit() {
    const self = this
    if(self.data.submitloading) return
    self.setData({
      submitloading: true,
    })
    common.invokeAPI(getApp().globalData.domain + 'api/photobonus/reShot/order/create', {
      mallId: getApp().globalData.mallId,
      orderNo: self.data.orderNo,
      reBillPhotoUrl: self.data.imageFullpath,
      bizSource: 2
    }, {
      successCallback(res) {
        self.setData({
          pageStatus: 3,
          submitloading: false,
        })
      },
      errorCallback(res) {
        common.showToast('提交人工审核失败请重试')
        self.setData({
          submitloading: false,
        })
      },
    })
  },
  backroute() {
    wx.navigateBack({
      delta: 1
    })
  },
  getContent() {
    const self = this
    common.invokeAPI(getApp().globalData.domain + 'api/photobonus/reShot/notice', {
      mallId: getApp().globalData.mallId,
      bizSource: 2
    }, {
      successCallback(res) {
        if(res?.d?.bizCode === 1) {
          self.setData({
            content: res.d.data,
          })
        }
      },
      errorCallback(res) {
        
      },
    })
  },
  onLoad: function (options) {
    this.setData({ 
      jifen: getApp().globalData.jifen, 
      orderNo: options.orderNo,
      pic: decodeURIComponent(options.pic),
      rotate: options.rotate,
      scale: options.scale,
    })
    const { pixelRatio, screenWidth, screenHeight } = wx.getWindowInfo()
    this.setData({pixelRatio, screenWidth, screenHeight})
    this.getContent()
  },
}))