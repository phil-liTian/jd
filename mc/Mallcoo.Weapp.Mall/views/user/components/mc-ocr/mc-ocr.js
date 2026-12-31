const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const { requestSubscribeMessageByMsgkey } = require('../../../../utils/page/msgTemplate')
const baseBehavior = require('../../../../utils/behavior/baseBehavior.js')
const tdSdk = require('../../../../utils/util/tdSdk.js')

const dotList = [
  {
    x: 10,
    y: 10,
    delay: 1.3,
  },
  {
    x: 110,
    y: 410,
    delay: 2.3,
  },
  {
    x: 10,
    y: 310,
    delay: 3.1,
  },
  {
    x: 210,
    y: 210,
    delay: 0.3,
  },
  {
    x: 610,
    y: 110,
    delay: 4.2,
  },
  {
    x: 70,
    y: 210,
    delay: 5.9,
  },
  {
    x: 510,
    y: 40,
    delay: 3.2,
  },
  {
    x: 10,
    y: 10,
    delay: 1.8,
  },
  {
    x: 190,
    y: 410,
    delay: 0.3,
  },
  {
    x: -40,
    y: 310,
    delay: 2.1,
  },
  {
    x: 310,
    y: 210,
    delay: 0.9,
  },
  {
    x: 510,
    y: 160,
    delay: 5.3,
  },
  {
    x: 170,
    y: 310,
    delay: 3.2,
  },
  {
    x: 550,
    y: 60,
    delay: 2.1,
  },
  {
    x: 190,
    y: 720,
    delay: 0.8,
  },
  {
    x: 240,
    y: 390,
    delay: 2.7,
  },
  {
    x: 390,
    y: 230,
    delay: 0,
  },
  {
    x: 510,
    y: -160,
    delay: 1,
  },
  {
    x: 200,
    y: 610,
    delay: 6,
  },
  {
    x: 500,
    y: 660,
    delay: 2,
  },
]
const BillTypeEnum = [
  { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '非票据', value: 4 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
  { label: '外卖单', value: 11 },
]
let timer = null
let outTimer = null
Component({
  properties: {
    isidentify: {
      type: Boolean,
      value: false,
    },
    halfscreen: {
      type: Boolean,
      value: false,
    },
    recordlink: {
      type: String,
      value: '',
    },
    outstring: {
      type: String,
      value: '',
    },
    enabledoubleconfirm: {
      type: Boolean,
      value: false,
    },
    whitebills: {
      type: Array,
      value: [],
    },
    customerservice: {
      value: {
        customerServicePhoneCheck: false,
        customerServiceType: 1,
        customerServicePhone: '',
        onlineCustomerService: {
          jumpUrl: '',
          minAppId: '',
          minPath: '',
          onlineType: 1,
        },
      },
    },
    ericconfig: {
      value: {
        enableElectronicBill: false,
        enableElectronicBillIntercept: false,
        electronicBillInterceptSubmitContent: '',
        electronicBillInterceptOnlyRemindContent: '',
        electronicBillRule: '',
        imageUploadMode: '',
        multiPicRuleType: '',
        multiPicFixedCount: 0,
        multiPicMinCount: 0,
        multiPicMaxCount: 0,
        userInputFields: [],
      },
    },
  },
  behaviors: [baseBehavior],
  data: {
    safeAreaHeight: 0,
    seaMoreTips: '识别结果',
    dotList: dotList,
    businesscircleurl: '',
    pageStatus: 0,
    hasUploading: false,
    showUploadBtn: false,
    previewImage: '',
    previewImages: '',
    receiptImgUrlList: [],
    simpleOtherInfo: null,
    imageFullpath: '',
    tempFiles: null,
    identifyStatus: 0,
    identifyData: null,
    cantSubmitHuman: false,
    hasUnidentify: false,
    submitStatus: 0,
    interceptionFlag: false,
    rejectMsg: '',
    errStatusStr: '',
    identifyErrorStatus: 0,
    shopsIndex: 0,
    shopErrForm: {
      shopId: false,
      consumptionTime: false,
      amount: false,
    },
    isSelectShopErr: false,
    showGuideNum: 0,
    hasNoChance: false,
    uploadStatus: 0,
    showHalf: false,
    hasNoAct: false,
    rotateStyle: 0,
    infos: null,
    knowReopenNum: 0,
    notMallTicketNum: 0,
    unidentifyNum: 0,
    pixelRatio: 1,
    screenWidth: 1,
    screenHeight: 1,
    rotationAngle: 0,
    scale: 1,
    imgRealWidth: 0,
    imgRealHeight: 0,
    destWidth: 0,
    destHeight: 0,
    canvas: null,
    ctx: null,
    image: null,
    realImageUrl: '',
    rotateRatio: 1,
    rotateScale: 1,
    rotateDistance: 0,
    translateY: 0,
    needRotate: false,
    manualRotateAngle: 0,
    MallName: '',
    MallPhoto: '',
    notSuportTicketNum: 0,
    shopReceiptImgUrl: '',
    touchstartY: 0,
    scrollType: 1,
    isOpenAutoPoint: false,
    batchNo: '',
    serialNo: 0,
    submitloading: false,
    hasErrCamera: false,
    hasErrSys: false,
    canAutoPoints: false,
    canRetake: false,
    canReviewSubmit: false,
    canSelectShop: false,
    hasErrorInfo: false,
    customRule: false,
    customReject: false,
    canSubmit: false,
    ruleClientPassType: '',
    ruleClientShowDesc: '',
    hasHumanbtn: 0,
    jifen: getApp().globalData.jifen,
    subscribeMessageConfig: [
      {
        msgkey: 1400,
        template: null,
      },
      {
        msgkey: 1401,
        template: null,
      },
    ],
    whiteBillTypeList: [],
    isEric: false,
    ericErr: '',
    ericOrderNo: '',
    checkLoading: false,
    riskVerifyData: {}, // 风控校验参数
    isDevDebug: false, // 如果想在开发者工具里面调试上传小票图片时可开启，默认不要开启
  },
  methods: {
    closeHalfScreen() {
      this.setData({ showHalf: false })
      this.resetHandle()
    },
    checkAct() {
      const self = this
      return new Promise((resolve, reject) => {
        if (self.data.checkLoading) {
          resolve(false)
          return
        }
        self.setData({ checkLoading: true })
        common.invokeAPI(
          getApp().globalData.domain + 'api/photobonus/Ticket/GetCashPoolMoney',
          {
            mallId: getApp().globalData.mallId,
          },
          {
            successCallback(res) {
              self.setData({ checkLoading: false })
              if (res?.d) {
                if (res.d.bizCode === 6000) {
                  self.errorSys()
                } else if (res.d.data) {
                  resolve(true)
                } else {
                  self.setData({ hasNoAct: true })
                  setTimeout(() => {
                    self.setData({ hasNoAct: false })
                    if (self.data.isidentify) {
                      wx.navigateBack()
                    }
                  }, 2000)
                }
              } else {
                self.errorSys()
              }
            },
            errorCallback(res) {
              self.setData({ checkLoading: false })
              resolve(false)
              if (self.data.isidentify) {
                wx.navigateBack()
              }
            },
          }
        )
      })
    },
    errorSys() {
      this.setData({ hasErrSys: true })
      setTimeout(() => {
        this.setData({ hasErrSys: false })
        if (this.data.isidentify) {
          wx.navigateBack()
        }
      }, 3000)
    },
    erroracmera() {
      this.setData({ hasErrCamera: true })
      setTimeout(() => {
        this.setData({ hasErrCamera: false })
      }, 3000)
    },
    closecamera() {
      if (this.data.isidentify) {
        wx.navigateBack()
      }
      this.resetHandle()
    },
    successcamera() {
      this.setData({ pageStatus: 1, hasErrCamera: false })
    },
    endcamera(res) {
      const self = this
      self.setData(
        {
          previewImage: res.detail.tempImagePath,
          tempFiles: res.detail.tempImagePath,
        },
        () => {
          self.setData(
            {
              realImageUrl: res.detail.tempImagePath,
              showUploadBtn: true,
            },
            () => {
              wx.getImageInfo({
                src: res.detail.tempImagePath,
                success: i => {
                  let scaleImgWidth = i.width
                  let scaleImgHeight = i.height
                  self.setData({
                    rotateRatio: scaleImgWidth / scaleImgHeight,
                    translateY: Math.floor((self.data.screenHeight - i.height / (i.width / self.data.screenWidth)) / 2),
                  })
                  self.uploadImage()
                },
              })
            }
          )
        }
      )
    },
    async openEric() {
      const self = this
      // const c = await this.checkAct()
      // if (!c) return
      self.setData({ pageStatus: 0.1, isEric: true })
      if (this.data.isidentify) {
        self.closeGuide5()
      } else {
        self.openGuide5()
      }
    },
    openEricList({ receiptImgUrlList, simpleOtherInfo }) {
      const self = this
      this.setData({
        receiptImgUrlList,
        simpleOtherInfo,
        previewImages: receiptImgUrlList,
        isEric: true,
      })
      wx.getImageInfo({
        src: receiptImgUrlList[0],
        success: i => {
          let scaleImgWidth = i.width
          let scaleImgHeight = i.height
          self.setData({
            rotateRatio: scaleImgWidth / scaleImgHeight,
            translateY: Math.floor((self.data.screenHeight - i.height / (i.width / self.data.screenWidth)) / 2),
          })
        },
      })
      this.identifyEric()
    },
    closeGuide5() {
      const self = this
      this.setData({
        showGuideNum: 0,
      })
      wx.chooseMedia({
        count: 1,
        mediaType: ['image'],
        sourceType: ['album'],
        success: function(res) {
          const fileObj = {
            detail: {
              tempImagePath: res.tempFiles[0].tempFilePath,
            },
          }
          self.endcamera(fileObj)
        },
        fail: function(res) {
          self.closecamera()
        },
      })
    },
    async openOcr() {
      const self = this
      const c = await this.checkAct()
      if (!c) return
      if (self.data.halfscreen && !self.data.showHalf) {
        self.setData({ showHalf: true })
        return
      }
      self.setData({ pageStatus: 0.1, isEric: false })
      if (self.data.isDevDebug) {
        // 开发调试模式
        wx.chooseMedia({
          count: 1,
          mediaType: ['image'],
          sourceType: ['album', 'camera'],
          success: async function(res) {
            if (res.tempFiles && res.tempFiles.length > 0) {
              const fileObj = {
                detail: {
                  tempImagePath: res.tempFiles[0].tempFilePath,
                },
              }
              self.endcamera(fileObj)
            }
          },
          fail: function(res) {
            common.showToast('选择图片失败，请重试', null, 3000)
            wx.navigateBack()
            this.resetHandle()
          },
        })
      } else {
        // 非调试模式
        self.selectComponent('#ocr_camera').checkCameraPermission()
      }
    },
    resetHandle() {
      if (this.data.pageStatus === 2) {
        // 上传中点击取消操作
        this.setData({ hasUploading: true })
      }
      this.setData({
        pageStatus: 0,
        previewImage: '',
        previewImages: '',
        receiptImgUrlList: [],
        simpleOtherInfo: null,
        tempFiles: null,
        imageFullpath: '',
        identifyStatus: 0,
        identifyData: null,
        cantSubmitHuman: false,
        hasUnidentify: false,
        showUploadBtn: false,
        submitStatus: 0,
        interceptionFlag: false,
        rejectMsg: '',
        errStatusStr: '',
        identifyErrorStatus: 0,
        shopsIndex: 0,
        shopErrForm: {
          shopId: false,
          consumptionTime: false,
          amount: false,
        },
        isSelectShopErr: false,
        showGuideNum: 0,
        uploadStatus: 0,
        rotateStyle: 0,
        infos: null,
        rotationAngle: 0,
        scale: 1,
        imgRealWidth: 0,
        imgRealHeight: 0,
        destWidth: 0,
        destHeight: 0,
        canvas: null,
        ctx: null,
        image: null,
        realImageUrl: '',
        rotateRatio: 1,
        rotateScale: 1,
        rotateDistance: 0,
        translateY: 0,
        needRotate: false,
        manualRotateAngle: 0,
        shopReceiptImgUrl: '',
        showGuideBtn: false,
        isOpenAutoPoint: false,
        submitloading: false,
        hasHumanbtn: 0,
        isEric: false,
        ericErr: '',
        ericOrderNo: '',
      })
    },
    reShowCamera() {
      clearInterval(timer)
      this.resetHandle()
      if (this.data.halfscreen && !this.data.showHalf) {
        this.setData({ showHalf: true })
        return
      }
      this.setData({ pageStatus: 0.1 })
      this.selectComponent('#ocr_camera').reShowCamera()
    },
    reOpenCamera() {
      clearInterval(timer)
      this.resetHandle()
      this.openOcr()
    },
    handleIdentfy() {
      this.identify()
    },
    handleCancle() {
      this.resetHandle()
      this.clearUploadStatus()
    },
    handlerotate(e) {
      const { t } = e.currentTarget.dataset
      const r = this.data.rotateStyle
      const rotateStyle = t == 1 ? r - 90 : r + 90
      const rotationAngle = Math.abs((rotateStyle + 360) % 360)
      const rotateRatio = this.data.rotateRatio
      const m = t == 1 ? this.data.manualRotateAngle - 90 : this.data.manualRotateAngle + 90
      const manualRotateAngle = t == 1 ? 360 + (m % 360) : m % 360
      this.setData({
        rotateStyle,
        rotateScale: rotationAngle === 0 || rotationAngle === 180 ? 1 : rotateRatio,
        manualRotateAngle,
      })
    },
    handleUploadStatus(t) {
      const self = this
      let u = 0
      timer = setInterval(() => {
        let p = self.data.uploadStatus
        if (self.data.pageStatus === 3 && u === 0) {
          p = 80
          u = 1
        } else if (self.data.pageStatus === 4) {
          p = 100
          clearInterval(timer)
        } else {
          if (p === 0) {
            p = Math.floor(Math.random() * (50 - 30)) + 30
          } else if (p >= 30 && p < 50) {
            p += Math.floor(Math.random() * 10)
          } else if (p >= 50 && p < 60) {
            p += Math.floor(Math.random() * 5)
          } else if (p >= 60 && p < 70) {
            p += Math.floor(Math.random() * 2)
          } else if (p >= 70 && p < 80) {
            p += Math.floor(Math.random())
          } else if (p >= 80 && p < 90) {
            p += Math.floor(Math.random() * 10)
          } else if (p >= 90 && p < 95) {
            p += Math.floor(Math.random() * 2)
          } else if (p >= 95 && p < 100) {
            p += Math.floor(Math.random())
          }
        }
        self.setData({ uploadStatus: p })
      }, 600)
    },
    clearUploadStatus() {
      clearInterval(timer)
      this.setData({ uploadStatus: 0 })
    },
    tempFilePathToBase64(base64str) {
      const base64 = ['data:image/jpg;base64,' + base64str]
      common.uploadBase64('1.jpg', 'sp_photobonus', base64[0], {
        successCallback: res => {
          this.setData({
            pageStatus: 2.1,
          })
          if (this.data.hasUploading) return
          if (res && res.fullPath) {
            this.setData({
              imageFullpath: res.fullPath,
              hasUploading: false,
            })
            if (this.data.isEric) {
              this.identifyEric(res.fullPath)
            } else {
              this.modelCheck(res.fullPath)
            }
          } else {
            common.showToast('图片上传失败，请重试', null, 3000)
            this.setData({
              pageStatus: 0,
              hasUploading: false,
            })
            this.clearUploadStatus()
          }
        },
        errorCallback: () => {
          common.showToast('图片上传失败请重试', null, 3000)
          this.setData({
            pageStatus: 0,
            hasUploading: false,
          })
          this.clearUploadStatus()
        },
        authType: 1,
      })
    },
    async uploadImage() {
      this.setData({
        pageStatus: 2,
        hasUploading: false,
      })
      this.handleUploadStatus(0)
      const path = this.data.realImageUrl
      if (!path) return
      const self = this
      const fs = wx.getFileSystemManager()
      fs.readFile({
        filePath: path,
        encoding: 'base64',
        success(res) {
          const base64 = ['data:image/jpg;base64,' + res.data]
          common.uploadBase64('1.jpg', 'sp_photobonus', base64[0], {
            successCallback(res) {
              self.setData({
                pageStatus: 2.1,
              })
              if (self.data.hasUploading) return
              if (res && res.fullPath) {
                self.setData({
                  imageFullpath: res.fullPath,
                  hasUploading: false,
                  receiptImgUrlList: [res.fullPath],
                })
                if (self.data.isEric) {
                  self.identifyEric(res.fullPath)
                } else {
                  self.modelCheck(res.fullPath)
                }
              } else {
                common.showToast('图片上传失败，请重试', null, 3000)
                self.setData({
                  pageStatus: 0,
                  hasUploading: false,
                })
                self.clearUploadStatus()
                self.backcancel({ back: true })
              }
            },
            errorCallback(res) {
              common.showToast('图片上传失败请重试', null, 3000)
              self.setData({
                pageStatus: 0,
                hasUploading: false,
              })
              self.clearUploadStatus()
              self.backcancel({ back: true })
            },
            authType: 1,
          })
        },
        fail(res) {
          common.showToast('图片处理失败, 请重试', null, 3000)
          self.setData({
            pageStatus: 0,
            hasUploading: false,
          })
          self.clearUploadStatus()
          self.backcancel({ back: true })
        },
      })
    },
    modelCheck(path) {
      const self = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/getPhotoRotateAngle',
        {
          mallId: getApp().globalData.mallId,
          receiptImgUrl: path,
        },
        {
          successCallback(res) {
            if (res.m === 1 && res.d?.data) {
              const rotationAngle = res.d.data.rotationAngle
              const rotationWithExif = res.d.data.rotationWithExif
              if (rotationWithExif !== 0 || self.data.enabledoubleconfirm) {
                const rotateStyle = 360 - rotationWithExif
                const rotation = (rotateStyle + 360) % 360
                const rotateRatio = self.data.rotateRatio
                self.setData({
                  rotateStyle: Math.abs(rotateStyle % 360) === 0 ? 0 : rotateStyle,
                  rotationAngle: rotationAngle,
                  rotateScale: rotation === 0 || rotation === 180 ? 1 : rotateRatio,
                  rotateDistance: -self.data.translateY,
                  pageStatus: 1.1,
                  needRotate: true,
                })
              } else {
                self.identify()
              }
            } else {
              self.setData({
                rotateStyle: 0,
                rotationAngle: 0,
                rotateScale: 1,
                rotateDistance: 0,
                translateY: 0,
                pageStatus: 1.1,
                needRotate: true,
              })
            }
          },
          errorCallback(res) {
            self.setData({
              rotateStyle: 0,
              rotationAngle: 0,
              rotateScale: 1,
              pageStatus: 1.1,
              needRotate: true,
            })
          },
        }
      )
    },
    handleSubmitShop() {
      if (this.data.shopsIndex < 0) return
      if (this.data.submitloading) return
      this.setData({
        submitloading: true,
      })
      const self = this
      const { orderNo, shopList } = this.data.identifyData
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/v2/ticket/confirm',
        {
          mallId: getApp().globalData.mallId,
          batchNo: self.data.batchNo,
          serialNo: self.data.serialNo,
          orderNo,
          shopId: shopList[self.data.shopsIndex].shopId,
        },
        {
          successCallback(res) {
            clearInterval(timer)
            self.handleIdentifyData(res.d)
            if (res?.d?.data?.orderNo) {
              self.getRecognizeResult(res.d.data.orderNo)
            }
            self.setData({
              submitloading: false,
            })
            self.setSerialNo(self.data.serialNo, res?.d?.data?.batchNo || '')
          },
          errorCallback(res) {
            clearInterval(timer)
            common.showToast('票据识别失败请重试')
            self.setData({
              pageStatus: 1,
              submitloading: false,
            })
            self.clearUploadStatus()
          },
        }
      )
    },
    identifyEric() {
      const self = this
      this.setData({
        pageStatus: 3,
      })
      const postData = { receiptImgUrl: self.data.imageFullpath }
      if (this.data.simpleOtherInfo) {
        postData['simpleOtherInfo'] = this.data.simpleOtherInfo
        postData['receiptImgUrlList'] = this.data.receiptImgUrlList
        postData['receiptImgUrl'] = this.data.receiptImgUrlList[0]
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/electronicBill/recognize',
        {
          mallId: getApp().globalData.mallId,
          ...postData,
        },
        {
          successCallback(res) {
            clearInterval(timer)
            self.setData({
              pageStatus: 4,
              rotateDistance: -self.data.translateY,
            })
            self.handleIdentifyEricData(res.d)
          },
          errorCallback(res) {
            common.showToast('票据识别失败请重试')
            self.setData({
              pageStatus: 1,
            })
            self.clearUploadStatus()
          },
        }
      )
    },
    identify() {
      const self = this
      if (this.data.submitloading) return
      this.setData({
        pageStatus: 3,
        submitloading: true,
      })
      if (self.data.serialNo + 1 > 1 && !this.data.batchNo) return
      this.setSerialNo(self.data.serialNo + 1, self.data.batchNo)
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/v2/Ticket/Recognize',
        {
          mallId: getApp().globalData.mallId,
          receiptImgUrl: self.data.imageFullpath,
          rotateAngle: self.data.rotationAngle,
          manualRotateAngle: self.data.manualRotateAngle,
          batchNo: self.data.batchNo,
          serialNo: self.data.serialNo,
        },
        {
          successCallback(res) {
            clearInterval(timer)
            self.setData({
              pageStatus: 4,
              rotateDistance: -self.data.translateY,
              submitloading: false,
            })
            self.handleIdentifyData(res.d)
            if (res?.d?.data?.orderNo) {
              self.getRecognizeResult(res.d.data.orderNo)
            }
            self.setSerialNo(self.data.serialNo, res?.d?.data?.batchNo || '')
          },
          errorCallback(res) {
            common.showToast('票据识别失败请重试')
            self.setData({
              pageStatus: 1,
              submitloading: false,
            })
            self.clearUploadStatus()
          },
        }
      )
    },
    checkChance() {
      this.setData({ hasNoChance: true })
      setTimeout(() => {
        this.setData({ hasNoChance: false })
        if (this.data.isidentify) {
          wx.navigateBack()
        }
      }, 2000)
    },
    getRecognizeResult(orderNo) {
      const self = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/getRecognizeResult',
        {
          mallId: getApp().globalData.mallId,
          orderNo,
        },
        {
          successCallback(res) {
            let shopReceiptImgUrl = ''
            if (res?.d?.data?.length) {
              const { shopInfo } = res.d.data[0]
              if (shopInfo?.length) {
                shopReceiptImgUrl = shopInfo[0].shopReceiptImgUrl
              }
            }
            self.setData({
              shopReceiptImgUrl,
            })
          },
          errorCallback(res) {
            //
          },
        }
      )
    },
    handleIdentifyEricData(res) {
      const self = this
      let { data, bizCode, msg } = res
      getApp().globalData.canRetake = false
      const { electronicBillInterceptSubmitContent, electronicBillInterceptOnlyRemindContent, enableElectronicBillIntercept } = this.data.ericconfig
      switch (bizCode) {
        case 8002:
          this.setData({
            identifyStatus: 8002,
            ericErr: electronicBillInterceptSubmitContent,
          })
          break
        case 8003:
          this.setData({
            identifyStatus: 8003,
            ericErr: electronicBillInterceptOnlyRemindContent,
            ericOrderNo: data?.orderNo,
          })
          break
        case 8005:
          this.setData({
            identifyStatus: 8005,
            pageStatus: 10,
            ericOrderNo: data?.orderNo,
          })
          break
        case 10101:
          this.setData({
            identifyStatus: 10101,
            ericErr: msg,
          })
          break
        default:
          this.setData({
            pageStatus: 6,
            submitStatus: 1,
          })
          break
      }
    },
    handleIdentifyData(res) {
      let { data, bizCode, msg } = res

      let {
        canAutoPoints, //是否可以跳转自动积分
        canRetake, //是否可以重拍
        canReviewSubmit, //是否可以提交人工审核
        canSelectShop, //是否可以选择商户
        hasErrorInfo, //是否识别有误
        customRule, //平台自定义规则命中
        customReject, //平台自定义规则的拒绝
        canSubmit,
      } = data.actions

      this.setData({
        canAutoPoints,
        canRetake,
        canReviewSubmit,
        canSelectShop,
        hasErrorInfo,
        customRule,
        customReject,
        canSubmit,
        ruleClientPassType: data.ruleClientPassType,
        ruleClientShowDesc: data.ruleClientShowDesc,
        whiteBillTypeList: data.whiteBillTypeList?.length ? data.whiteBillTypeList.map(m => BillTypeEnum.find(n => n.value == m)?.label) : this.data.whitebills,
      })

      let isOnlyRetake = hasErrorInfo && (canSubmit || canReviewSubmit) && canRetake && this.data.identifyErrorStatus === 0 ? false : canRetake
      getApp().globalData.canRetake = canRetake ? isOnlyRetake : false

      let errStatusStr = '识别失败'
      if (bizCode === 4003) {
        this.resetHandle()
        this.checkChance()
        return
      }
      switch (bizCode) {
        case 3000:
          errStatusStr = '商户识别失败'
          break
        case 3002:
          errStatusStr = '不支持的小票类型'
          break
        case 3003:
          errStatusStr = '疑似异常票据'
          break
        case 3001:
          errStatusStr = '非本商场票据'
          break
        case 2999:
          errStatusStr = `商户不支持拍照${this.data.jifen}`
          break
        case 3004:
          errStatusStr = '识别异常'
          break
        case 3101:
          errStatusStr = '商户/商场配置不存在'
          break
        case 3102:
          errStatusStr = '图片转换异常'
          break
        case 4001:
          errStatusStr = '查询不到AI识别单'
          break
        case 4002:
          errStatusStr = 'AI识别额度锁定异常'
          break
        case 1008:
          errStatusStr = '票据日期识别异常'
          break
        case 1013:
          errStatusStr = '票据金额识别异常'
          break
        case 1021:
          errStatusStr = '票据日期金额识别异常'
          break
        case 10101:
          this.setData({
            ericErr: msg,
          })
          break
        default:
          break
      }
      this.setData({
        identifyStatus: bizCode,
        errStatusStr,
      })
      if (bizCode === 1) {
        if (data.shopList?.length) {
          data.shopList.forEach(f => {
            if (f.shopLogo) {
              f.shopLogo = common.formatImgUrl(f.shopLogo, 80, 80, 3, 100, '_row')
            } else {
              f.shopLogo = 'https://i1.mallcoo.cn/sp_mall/77ncx673-e2ff-4e6b-8876-62e2eb4bf935_80x80_3_0_100.png'
            }
          })
          data.allShopList = data.shopList
        }
        if (data.consumptionTime) {
          data.displayConsumptionTime = common.dateFormat(data.consumptionTime, 'yyyy/MM/dd HH:mm')
        }
        this.setData({
          identifyData: data,
          shopsIndex: 0,
        })
      } else {
        this.setData({
          identifyData: data,
        })
      }
      if (data?.mallTicket === false) {
        this.setData({
          identifyStatus: 3001,
          errStatusStr: '非本商场票据',
        })
        bizCode = 3001
      }
      if (data?.pointsTicket === false && bizCode === 1) {
        this.setData({
          identifyStatus: 4004,
          errStatusStr: `此商户不支持拍照${this.data.jifen}`,
        })
        bizCode = 4004
      }
      if (bizCode === 3001) {
        const notMallTicketNum = this.data.notMallTicketNum + 1
        this.setData({
          notMallTicketNum,
        })
      } else {
        this.setData({
          notMallTicketNum: 0,
        })
      }
      if (bizCode === 1008 || bizCode === 1013 || bizCode === 1021) {
        const hasUnidentify =
          !data.shopList?.length || data.amount === '' || data.amount === null || data.consumptionTime === '' || data.consumptionTime === null
        const unidentifyNum = hasUnidentify ? this.data.unidentifyNum + 1 : this.data.unidentifyNum
        this.setData({
          hasUnidentify,
          unidentifyNum,
        })
      }
      //排除不会进入人工审核的状态
      const cantSubmitHuman = [3003].includes(bizCode)
      this.setData({
        cantSubmitHuman,
      })
      if (cantSubmitHuman) {
        const notSuportTicketNum = this.data.notSuportTicketNum + 1
        this.setData({
          notSuportTicketNum,
        })
      } else {
        this.setData({
          notSuportTicketNum: 0,
        })
      }
      if (bizCode === 2999 || bizCode === 4004) {
        this.getAutoPoints()
      }
      this.clearUploadStatus()
    },
    getAutoPoints() {
      const self = this
      const allShopList = this.data.identifyData.allShopList
      let shopId = ''
      if (allShopList?.length) {
        shopId = allShopList[0].shopId
      }
      if (!shopId) return
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/CheckOpenAutoBonusPoint',
        {
          mallId: getApp().globalData.mallId,
          platformType: 2,
          shopId,
        },
        {
          successCallback(res) {
            if (res?.d?.data?.status) {
              self.setData({ isOpenAutoPoint: res.d.data.status === 1 })
            }
          },
          errorCallback(res) {
            //
          },
        }
      )
    },
    handleSubmit: common.throttle(async function() {
      const self = this
      if (self.data.submitloading) return
      await requestSubscribeMessageByMsgkey({ msgkey: 1400 }, self)
      if (self.data.halfscreen) {
        self.setData({
          pageStatus: 7,
        })
      } else {
        self.setData({
          pageStatus: 5,
          submitloading: true,
        })
      }
      const { amount, consumptionTime, orderNo, shopList } = self.data.identifyData
      const riskVerifyParams = self.getRiskVerifyData()
      const tdVerifyHeaderParams = await self.getTdVerifyData()
      const postData = {
        amount,
        consumptionTime,
        orderNo,
        ticketImageUrl: this.data.imageFullpath,
        shopID: shopList && shopList.length ? shopList[this.data.shopsIndex].shopId : '',
        mallId: getApp().globalData.mallId,
        features: ['RISK_CONTROL'],
        ...riskVerifyParams,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/photobonus/v2/Ticket/Submit', postData, {
        ...tdVerifyHeaderParams,
        successCallback(res) {
          self.resetRiskVerifyData() // 重置风控提交参数
          self.setSerialNo(0, '')
          self.setData({ knowReopenNum: 0, notMallTicketNum: 0, unidentifyNum: 0, notSuportTicketNum: 0, submitloading: false })
          if (res?.d?.data && res?.d?.bizCode === 1) {
            if (res.d.data.manualIdentify) {
              self.setData({
                pageStatus: 6,
                submitStatus: 1,
                rejectMsg: res.d.data.failureReason || '',
              })
            } else if (res.d.data.interceptionFlag) {
              // 提交被拦截
              self.setData({
                pageStatus: 6,
                submitStatus: 3,
                rejectMsg: res.d.data.failureReason || '',
                interceptionFlag: res.d.data.interceptionFlag,
              })
            } else {
              if (self.data.halfscreen) {
                self.handleBonus()
              } else {
                common.goRoutePage(
                  `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?pagetype=ocr&orderNo=${orderNo}`,
                  self.data.isidentify ? 'redirectTo' : ''
                )
                setTimeout(() => {
                  self.backcancel({ back: false })
                }, 500)
              }
            }
          } else if (res?.d?.bizCode == 10102 || res?.d?.bizCode == 10103) {
            self.setData({
              submitloading: true,
            })
            // 触发风控验证
            self.triggerRiskVerify({
              success: () => {
                self.setData({
                  submitloading: false,
                })
                self.handleSubmit()
              },
              fail: () => {
                self.setData({
                  submitloading: false,
                })
              },
            })
          } else {
            // 错误信息
            self.setData({
              pageStatus: 6,
              submitStatus: res.d?.bizCode || 0,
              rejectMsg: res.d?.msg || '',
              submitloading: false,
            })
          }
        },
        errorCallback(res) {
          self.resetRiskVerifyData() // 重置风控提交参数
          wx.hideLoading()
          common.showToast('票据提交失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
          })
        },
      })
    }, 500),
    backHome() {
      common.goHomePage()
    },
    handleBonus: common.throttle(async function() {
      const self = this
      wx.showLoading({
        title: '',
        mask: true,
      })
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/ReviewSuccess',
        {
          mallId: getApp().globalData.mallId,
          orderNo: self.data.identifyData.orderNo,
        },
        {
          successCallback(res) {
            wx.hideLoading()
            if (res?.d?.data) {
              const infos = res.d.data
              if (infos.consumptionTime) {
                infos.displayConsumptionTime = common.dateFormat(infos.consumptionTime, 'yyyy/MM/dd HH:mm')
              }
              self.setData({ infos, pageStatus: 8 })
            } else {
              common.showToast(res.d.msg)
            }
          },
          errorCallback(res) {
            wx.hideLoading()
            //
          },
        }
      )
    }, 500),
    seeRecordDetail() {
      const self = this
      common.goRoutePage(
        getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecordDetals?orderNo=' + self.data.identifyData.orderNo + '&ocr=1',
        self.data.isidentify ? 'redirectTo' : ''
      )
    },
    seeRecord() {
      const self = this
      common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecord?ocr=1', self.data.isidentify ? 'redirectTo' : '')
    },
    reStart() {
      const iseric = this.data.isEric
      this.resetHandle()
      if (iseric) {
        this.backcancel({ back: true })
      } else {
        this.openOcr()
      }
    },
    backcancel({ back = true } = {}) {
      if (this.data.isidentify && back) {
        wx.navigateBack()
      }
      if (this.data.submitloading) return
      this.setData({
        unidentifyNum: 0,
        notSuportTicketNum: 0,
        knowReopenNum: 0,
        notMallTicketNum: 0,
        identifyErrorStatus: 0,
      })
      this.resetHandle()
    },
    goGuide() {
      const self = this
      const url = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide?ocr=1'
      common.goRoutePage(url, self.data.isidentify ? 'redirectTo' : '')
    },
    handleIdentifyError() {
      if (this.data.submitloading) return
      this.setData({
        identifyErrorStatus: 1,
      })
      const { hasErrorInfo, canSubmit, canReviewSubmit, canRetake } = this.data
      let isOnlyRetake = hasErrorInfo && (canSubmit || canReviewSubmit) && canRetake && this.data.identifyErrorStatus === 0 ? false : canRetake
      getApp().globalData.canRetake = canRetake ? isOnlyRetake : false
    },
    openGuide() {
      this.setData({
        showGuideNum: 1,
      })
      this.handleSetbtnTime()
    },
    openGuide3() {
      this.setData({
        showGuideNum: 3,
      })
      this.handleSetbtnTime()
    },
    handleSetbtnTime() {
      clearTimeout(outTimer)
      outTimer = setTimeout(() => {
        this.setData({ showGuideBtn: true })
      }, 2000)
    },
    openGuide4() {
      this.setData({
        showGuideNum: 4,
      })
    },
    openGuide5() {
      this.setData({
        showGuideNum: 5,
      })
    },
    closeGuide() {
      this.setData({
        showGuideNum: 2,
        showGuideBtn: false,
      })
    },
    knowReopen() {
      const knowReopenNum = this.data.knowReopenNum + 1
      this.setData({
        showGuideNum: 2,
        knowReopenNum,
        showGuideBtn: false,
      })
      this.reOpenCamera()
    },
    selectShop(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        shopsIndex: index,
      })
    },
    chooseShopProp(e) {
      if (this.data.identifyErrorStatus !== 1) return
      const { propname } = e.currentTarget.dataset
      const shopErrForm = this.data.shopErrForm
      shopErrForm[propname] = !this.data.shopErrForm[propname]
      const isSelectShopErr = Object.keys(shopErrForm).some(s => shopErrForm[s])
      this.setData({
        shopErrForm,
        isSelectShopErr,
      })
    },
    handleHumanSubmitBtn() {
      this.setData({
        hasHumanbtn: 1,
      })
    },
    handleHumanEricSubmit: common.throttle(async function() {
      const self = this
      if (self.data.submitloading) return

      const userInputFields = self.data.ericconfig.userInputFields || []
      let simpleOtherInfo = null
      let receiptImgUrlList = null
      let receiptImgUrl = null
      if (userInputFields.length) {
        const inputForm = self.selectComponent('#ocrInputForm')
        simpleOtherInfo = inputForm && inputForm.getSimpleOtherInfo()
        if (!simpleOtherInfo) return
        receiptImgUrlList = self.data.receiptImgUrlList
        receiptImgUrl = receiptImgUrlList && receiptImgUrlList[0]
      }

      self.setData({
        submitloading: true,
      })
      const postData = {
        mallId: getApp().globalData.mallId,
        orderNo: self.data.ericOrderNo,
        ...(simpleOtherInfo ? { simpleOtherInfo, receiptImgUrlList, receiptImgUrl } : {}),
      }
      common.invokeAPI(getApp().globalData.domain + 'api/photobonus/electronicBill/submit', postData, {
        successCallback(res) {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
            submitloading: false,
          })
        },
        errorCallback(res) {
          wx.hideLoading()
          common.showToast('提交人工审核失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
          })
        },
      })
    }, 500),
    handleHumanSubmit: common.throttle(async function() {
      const self = this
      if (self.data.submitloading) return
      await requestSubscribeMessageByMsgkey({ msgkey: 1401 }, self)
      self.setData({
        submitloading: true,
      })
      const postData = {
        amountMark: self.data.shopErrForm.amount,
        consumptionTimeMark: self.data.shopErrForm.consumptionTime,
        merchantMark: self.data.shopErrForm.shopId,
        mallId: getApp().globalData.mallId,
      }
      if (self.data.identifyData) {
        postData.mallTicket = self.data.identifyData.mallTicket
        postData.orderNo = self.data.identifyData.orderNo
      }
      common.invokeAPI(getApp().globalData.domain + 'api/photobonus/Ticket/SubmitReview', postData, {
        successCallback(res) {
          self.setData({
            pageStatus: 6,
            submitStatus: res.d?.bizCode || 0,
            rejectMsg: res.d?.msg || '',
            knowReopenNum: 0,
            notMallTicketNum: 0,
            unidentifyNum: 0,
            submitloading: false,
          })
          self.setSerialNo(0, '')
        },
        errorCallback(res) {
          wx.hideLoading()
          common.showToast('提交人工审核失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
          })
        },
      })
    }, 500),
    getMallRule: common.throttle(function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Home + 'Mall/Get',
        {
          ID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d) {
              self.setData({
                MallName: res.d.Name,
                MallPhoto: res.d.Logo ? common.formatImgUrl(res.d.Logo, 72, 72) : 'https://i1.mallcoo.cn/sp_mall/73u9qb93-f43e-4d74-8f15-5b86d36f5946.png',
                businesscircleurl: getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/general/wxBusinessCircle',
              })
            }
          },
          errorCallback: function(res) {
            //
          },
        }
      )
    }),
    gobusiness(e) {
      let self = this
      common.goRoutePage(self.data.businesscircleurl, self.data.isidentify ? 'redirectTo' : '')
    },
    handleTouchstart(e) {
      if (e.changedTouches?.length) {
        this.setData({
          touchstartY: e.changedTouches[0].pageY,
        })
      }
    },
    handleTouchend(e) {
      //
    },
    handleTouchmove(e) {
      setTimeout(() => {
        if (e.changedTouches?.length) {
          const touchstartY = this.data.touchstartY
          if (e.changedTouches[0].pageY >= touchstartY) {
            this.setData({ scrollType: 2 })
          } else {
            this.setData({ scrollType: 1 })
          }
        }
      }, 300)
    },
    handleTouchtap() {
      const scrollType = this.data.scrollType === 2 ? 1 : 2
      this.setData({ scrollType: scrollType })
    },
    openMoblie() {
      const self = this
      const { customerServicePhoneCheck, customerServiceType, customerServicePhone, onlineCustomerService } = this.data.customerservice
      if (customerServiceType === 1 && customerServicePhone) {
        wx.makePhoneCall({
          phoneNumber: customerServicePhone,
        })
        return
      }
      if (customerServiceType === 2 && onlineCustomerService.onlineType === 1) {
        common.goRoutePage(onlineCustomerService.jumpUrl, self.data.isidentify ? 'redirectTo' : '')
        return
      }
      if (customerServiceType === 2 && onlineCustomerService.onlineType === 2) {
        if (self.data.isidentify) {
          wx.redirectTo({
            url: onlineCustomerService.minPath,
          })
        } else {
          wx.navigateTo({
            url: onlineCustomerService.minPath,
          })
        }

        return
      }
    },
    init() {
      this.getMallRule()
      this.setSerialNo(getApp().globalData.serialNo, getApp().globalData.batchNo)
    },
    stopPageScroll() {
      return
    },
    setSerialNo(serialNo = 0, batchNo = '') {
      this.setData({
        serialNo,
        batchNo,
      })
      getApp().globalData.serialNo = serialNo
      getApp().globalData.batchNo = batchNo
    },
    triggerRiskVerify(options) {
      this.selectComponent('#mcRiskPop').init({
        mobileScene: 1,
        versionScene: 'ai_ticket_submit',
        bizType: 'AI_TICKET',
        success: e => {
          const { type, data } = e
          if (type === 'success') {
            const { version, detail } = data
            if (version === 1) {
              // 自研-普通验证码
              this.data.riskVerifyData = {
                graphicType: version,
                simpleCodeVerifyRequest: {
                  verifyCode: detail.graphicVcode,
                  verifyKeyword: detail.graphicVcodeKeyword,
                  orderNo: self.data.identifyData.orderNo,
                  mallId: getApp().globalData.mallId,
                },
              }
            } else if (version === 2) {
              // 京东-复杂验证码
              this.data.riskVerifyData = {
                graphicType: version,
                complexCodeVerifyRequest: {
                  verifyToken: detail.verifySlideTokenCRequest.VerifyToken,
                  sessionId: detail.verifySlideTokenCRequest.SessionId,
                  appId: detail.verifySlideTokenCRequest.AppId,
                  sceneId: detail.verifySlideTokenCRequest.SceneId,
                  ip: detail.verifySlideTokenCRequest.IP,
                  clientType: detail.verifySlideTokenCRequest.ClientType,
                  userAgent: detail.verifySlideTokenCRequest.UserAgent,
                },
              }
            }
            typeof options.success === 'function' && options.success()
          } else {
            typeof options.fail === 'function' && options.fail()
          }
        },
      })
    },
    resetRiskVerifyData() {
      this.data.riskVerifyData = {}
    },
    getRiskVerifyData() {
      return this.data.riskVerifyData
    },
    getTdVerifyData() {
      return new Promise(async resolve => {
        const res = await tdSdk.getTdTerminalInfo(this)
        let data = {}
        if (res && Object.keys(res)?.length) {
          data = {
            header: {
              'TD-Requested-BlackBox': res.black_box,
            },
          }
        }
        resolve(data)
      })
    },
  },

  ready() {
    clearInterval(timer)
    clearTimeout(outTimer)
    let { pixelRatio, screenWidth, screenHeight, statusBarHeight } = wx.getWindowInfo()
    statusBarHeight = statusBarHeight || 44
    this.setData({
      pixelRatio,
      screenWidth,
      screenHeight,
      statusBarHeight,
      navigationBarHeight: statusBarHeight + 44,
    })
    this.init()
  },
})
