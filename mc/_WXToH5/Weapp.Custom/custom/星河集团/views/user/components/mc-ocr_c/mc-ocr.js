
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const baseBehavior = require('../../../../utils/behavior/baseBehavior.js')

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

let timer = null
let outTimer = null
Component({
  properties: {
    halfscreen: {
      type: Boolean,
      value: false,
    },
  },
  behaviors: [baseBehavior],
  data: {
    seaMoreTips: '识别结果',
    dotList: dotList,
    statusBarHeight: getApp().globalData.statusBarHeight,
    homeUrl: getApp().globalData.homePageUrl,
    businesscircleurl: getApp().globalData.domain+'a/home/'+getApp().globalData.mallId+'/general/wxBusinessCircle',
    pageStatus: 0,
    hasUploading: false,
    showUploadBtn: false,
    previewImage: '',
    imageFullpath: '',
    tempFiles: null,
    identifyStatus: 0,
    identifyData: null,
    cantSubmitHuman: false,
    hasUnidentify: false,
    submitStatus: 0,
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
    notSuportTicketNum: 0,
    shopReceiptImgUrl: '',
    touchstartY: 0,
    scrollType: 1,
    isOpenAutoPoint: false,
    batchNo: '',
    serialNo: 0,
    submitloading: false,
    hasErrCamera: false
  },
  methods: {
    closeHalfScreen() {
      this.setData({ showHalf: false })
      this.resetHandle()
    },
    checkAct() {
      const self = this
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          getApp().globalData.domain + 'api/photobonus/Ticket/GetCashPoolMoney',
          {
            mallId: getApp().globalData.mallId,
          },
          {
            successCallback(res) {
              if (res?.d?.data) {
                resolve(true)
              } else {
                self.setData({ hasNoAct: true })
                setTimeout(() => {
                  self.setData({ hasNoAct: false })
                }, 2000)
              }
            },
            errorCallback(res) {
              resolve(false)
            },
          }
        )
      })
    },
    erroracmera() {
      this.setData({ hasErrCamera: true })
      setTimeout(() => {
        this.setData({ hasErrCamera: false })
      }, 6000)
    },
    closecamera() {
      this.setData({
        batchNo: '',
      })
      this.resetHandle()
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
                translateY: Math.floor((self.data.screenHeight-i.height/(i.width/self.data.screenWidth))/2)
              })
              self.uploadImage()
            }
          })
        })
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
      self.setData({ pageStatus: 0.1 })
      self.selectComponent('#ocr_camera').checkCameraPermission()
      return
      wx.chooseImage({
        count: 1,
        sizeType: ['original'],
        sourceType: ['camera'],
        success(res) {
          self.setData({
            previewImage: res.tempFilePaths[0],
            tempFiles: res.tempFiles[0],
          }, () => {
            // self.getFileSize(res.tempFilePaths[0])
            // self.drawImage(res.tempFilePaths[0])
            self.setData({
              realImageUrl: res.tempFilePaths[0],
              showUploadBtn: true,
            }, () => {
              wx.getImageInfo({
                src: res.tempFilePaths[0],
                success: (res) => {
                  let scaleImgWidth = res.width
                  let scaleImgHeight = res.height
                  self.setData({
                    rotateRatio: scaleImgWidth/scaleImgHeight
                  })
                  self.uploadImage()
                }
              })
            })
          })
        },
        fail(res) {
          self.setData({
            batchNo: '',
          })
          self.resetHandle()
        },
      })
    },
    resetHandle() {
      if(this.data.pageStatus === 2) {// 上传中点击取消操作
        this.setData({hasUploading: true})
      }
      this.setData({
        pageStatus: 0,
        previewImage: '',
        tempFiles: null,
        imageFullpath: '',
        identifyStatus: 0,
        identifyData: null,
        cantSubmitHuman: false,
        hasUnidentify: false,
        showUploadBtn: false,
        submitStatus: 0,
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
      const manualRotateAngle = t == 1 ? 360+m%360 : m%360
      this.setData({
        rotateStyle,
        rotateScale: (rotationAngle === 0 || rotationAngle === 180) ? 1 : rotateRatio,
        manualRotateAngle
      })
    },
    handleWaitUpImage() {
      const self = this
      let t = null
      return new Promise((resolve, reject) => {
        t = setInterval(() => {
          if(self.data.showUploadBtn) {
            resolve(true)
            clearInterval(t)
          }
        }, 100)
      })
    },
    canvasCreateImage(canvas, path) {
      return new Promise((resolve, reject) => {
        let image = canvas.createImage()
        image.src = path
        image.onload = () => {
          resolve(image)
        }
      })
    },
    getFileSize(path) {
      wx.getFileSystemManager().getFileInfo({
        filePath: path,
        success(res) {
          console.log('图片大小：'+res.size/1024/1024)
        }
      })
    },
    getQuality() {
      const size = this.data.tempFiles.size
      console.log('图片原始大小：'+size/1024/1024)
      let qlt = 100
      if (size <= 1024 * 1024 * 1.3) {
        qlt = 100
      } else if (size <= 1024 * 1024 * 2) {
        qlt = 50
      } else if (size <= 1024 * 1024 * 3) {
        qlt = 30
      } else if (size <= 1024 * 1024 * 5) {
        qlt = 20
      } else {
        qlt = 10
      }
      console.log('图片压缩比例：'+qlt/100)
      return qlt/100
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
    async uploadImage() {
      this.setData({
        pageStatus: 2,
        hasUploading: false,
      })
      this.handleUploadStatus(0)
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
          })
          if(self.data.hasUploading) return
          if (res && res.fullPath) {
            // console.log('上传后大小：'+res.fileSize/1024/1024)
            // console.log('图片地址：'+res.fullPath)
            self.modelCheck(res.fullPath)
            // self.identify(res.fullPath)
            self.setData({
              imageFullpath: res.fullPath,
              hasUploading: false,
            })
          }else {
            common.showToast('图片上传失败请重试')
            self.setData({
              pageStatus: 1,
              hasUploading: false,
            })
            self.clearUploadStatus()
          }
        },
        errorCallback(res) {
          console.log('error'+res)
          if(self.data.hasUploading) return
          common.showToast('图片上传失败请重试')
          self.setData({
            pageStatus: 1,
            hasUploading: false,
          })
          self.clearUploadStatus()
        },
        authType: 1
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
            if(res.m === 1 && res.d?.data) {
              const rotationAngle = res.d.data.rotationAngle
              const rotationWithExif = res.d.data.rotationWithExif
              if(rotationWithExif !== 0) {
                const rotateStyle = 360 - rotationWithExif
                const rotation = (rotateStyle + 360) % 360
                const rotateRatio = self.data.rotateRatio
                self.setData({
                  rotateStyle,
                  rotationAngle: rotationAngle,
                  rotateScale: (rotation === 0 || rotation === 180) ? 1 : rotateRatio,
                  rotateDistance: -self.data.translateY,
                  pageStatus: 1.1,
                  needRotate: true,
                })
              }else {
                self.identify()
              }
            }else {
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
    identify() {
      const self = this
      self.setData({
        pageStatus: 3,
        serialNo: self.data.serialNo + 1
      })
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/Recognize',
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
            })
            self.handleIdentifyData(res.d)
            if(res?.d?.data?.orderNo) {
              self.getRecognizeResult(res.d.data.orderNo)
            }
            self.setData({
              batchNo: res?.d?.data?.batchNo || ''
            })
          },
          errorCallback(res) {
            clearInterval(timer)
            common.showToast('票据识别失败请重试')
            self.setData({
              pageStatus: 1,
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
            if(res?.d?.data?.length) {
              const { shopInfo } = res.d.data[0]
              if(shopInfo?.length) {
                shopReceiptImgUrl = shopInfo[0].shopReceiptImgUrl
              }
            }
            self.setData({
              shopReceiptImgUrl
            })
          },
          errorCallback(res) {
            //
          },
        }
      )
    },
    handleIdentifyData(res) {
      // BIZ_SHOP_IDENTIFY_FAILED(3000, "商户识别失败，可重拍"),
      // BIZ_MallBELONG_ERROR(3001, "票据非本商场票据，可重拍"),
      // BIZ_BILL_TYPE_ERROR(3002, "票据类型异常，可重拍"),
      // BIZ_BILL_TRUTH_ERROR(3003, "票据真伪异常，可重拍"),
      // BIZ_IDENTIFY_ERROR(3004, "识别异常，可重拍"),
      // BIZ_SHOPCONFIG_NULL(3101, "商户配置不存在"),
      // BIZ_RECEIPT_IMG_CONVERT_ERROR(3102, "小票图片转换异常"),
      // BIZ_MALL_CONFIG_NULL(3101, "商场配置不存在"),
      // BIZ_AIFORM_NULL(4001, "查询不到AI识别单"),
      // BIZ_AI_IDENTIFY_SETTLEMENT_NULL(4002, "AI识别额度锁定异常"),
      let { data, bizCode } = res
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
          errStatusStr = '商户不支持拍照积分'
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
          data.shopList = data.shopList.filter(f => f.openAIIdentify)
        }
        if(data.consumptionTime) {
          data.displayConsumptionTime = common.dateFormat(data.consumptionTime, 'yyyy/MM/dd HH:mm')
        }
        this.setData({
          identifyData: data,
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
          errStatusStr: '此商户不支持拍照积分',
        })
        bizCode = 4004
      }
      if(bizCode === 3001) {
        const notMallTicketNum = this.data.notMallTicketNum + 1
        this.setData({
          notMallTicketNum,
        })
      }else {
        this.setData({
          notMallTicketNum: 0,
        })
      }
      if (bizCode === 1008 || bizCode === 1013 || bizCode === 1021 || bizCode === 3000) {
        const hasUnidentify = !data.shopList?.length || data.amount === '' || data.amount === null || data.consumptionTime === '' || data.consumptionTime === null
        const unidentifyNum = hasUnidentify ? this.data.unidentifyNum + 1 : this.data.unidentifyNum
        this.setData({
          hasUnidentify,
          unidentifyNum,
        })
      }
      //排除不会进入人工审核的状态
      const cantSubmitHuman = [3002, 3003, 4004, 2999].includes(bizCode)
      this.setData({
        cantSubmitHuman,
      })
      if(cantSubmitHuman) {
        const notSuportTicketNum = this.data.notSuportTicketNum + 1
        this.setData({
          notSuportTicketNum,
        })
      }else {
        this.setData({
          notSuportTicketNum: 0,
        })
      }
      if(bizCode === 2999 || bizCode === 4004) {
        this.getAutoPoints()
      }
      this.clearUploadStatus()
    },
    getAutoPoints() {
      const self = this
      const allShopList = this.data.identifyData.allShopList
      let shopId = ''
      if(allShopList?.length) {
        shopId = allShopList[0].shopId
      }
      if(!shopId) return
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/CheckOpenAutoBonusPoint',
        {
          mallId: getApp().globalData.mallId,
          platformType: 2,
          shopId,
        },
        {
          successCallback(res) {
            if(res?.d?.data?.status) {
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
      if(self.data.submitloading) return
      await this.requestSubscribeMessageByMsgkey(1400)
      if (self.data.halfscreen) {
        this.setData({
          pageStatus: 7,
        })
      }else {
        this.setData({
          pageStatus: 5,
          submitloading: true,
        })
      }
      const { amount, consumptionTime, orderNo, shopList } = this.data.identifyData
      const postData = {
        amount,
        consumptionTime,
        orderNo,
        ticketImageUrl: this.data.imageFullpath,
        shopID: shopList[this.data.shopsIndex].shopId,
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/photobonus/Ticket/Submit', postData, {
        successCallback(res) {
          self.setData({ 
            knowReopenNum: 0, 
            notMallTicketNum: 0, 
            unidentifyNum: 0, 
            notSuportTicketNum: 0, 
            batchNo: '', 
            serialNo: 0,
            submitloading: false,
          })
          if (res?.d?.data) {
            if (res.d.data.manualIdentify) {
              self.setData({
                pageStatus: 6,
                submitStatus: 1,
                rejectMsg: res.d.data.failureReason || '',
              })
            } else {
              if (self.data.halfscreen) {
                self.handleBonus()
              } else {
                common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?pagetype=ocr&orderNo=${orderNo}`)
              }
            }
          } else {
            self.setData({
              pageStatus: 6,
              submitStatus: res.d?.bizCode || 0,
              rejectMsg: res.d?.msg || '',
              submitloading: false,
            })
          }
        },
        errorCallback(res) {
          common.showToast('票据提交失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
          })
        },
      })
    }, 500),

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
              if(infos.consumptionTime) {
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
        getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecordDetals?orderNo=' + self.data.identifyData.orderNo + '&ocr=1'
      )
    },
    seeRecord() {
      common.goRoutePage(getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecord?ocr=1')
    },
    reStart() {
      this.setData({
        batchNo: '',
        serialNo: 0
      })
      this.resetHandle()
      this.openOcr()
    },
    backcancel() {
      if(this.data.submitloading) return
      if (this.data.identifyErrorStatus === 1 && this.data.knowReopenNum === 1) {
        this.setData({
          identifyErrorStatus: 0,
        })
        return
      }
      this.setData({
        unidentifyNum: 0,
        notSuportTicketNum: 0,
        knowReopenNum: 0,
        notMallTicketNum: 0,
        batchNo: '',
        serialNo: 0
      })
      this.resetHandle()
    },
    goGuide() {
      const url = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide?ocr=1'
      common.goRoutePage(url)
    },
    handleIdentifyError() {
      if(this.data.submitloading) return
      if(this.data.knowReopenNum >= 2) {
        this.setData({
          knowReopenNum: this.data.knowReopenNum + 1,
          identifyErrorStatus: 1,
        })
        return
      }
      if(this.data.knowReopenNum >= 1) {
        this.setData({
          identifyErrorStatus: 1,
        })
        return
      }
      this.openGuide()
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
    closeGuide() {
      this.setData({
        showGuideNum: 2,
        showGuideBtn: false
      })
    },
    knowReopen() {
      const knowReopenNum = this.data.knowReopenNum + 1
      this.setData({
        showGuideNum: 2,
        knowReopenNum,
        showGuideBtn: false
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
    handleHumanSubmit: common.throttle(async function() {
      const self = this
      if(self.data.submitloading) return
      await this.requestSubscribeMessageByMsgkey(1401)
      if (self.data.identifyErrorStatus === 1 && !self.data.isSelectShopErr) return
      self.setData({
        submitloading: true,
      })
      const postData = {
        amountMark: self.data.shopErrForm.amount,
        consumptionTimeMark: self.data.shopErrForm.consumptionTime,
        merchantMark: self.data.shopErrForm.shopId,
        mallId: getApp().globalData.mallId,
      }
      if(self.data.identifyData) {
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
            batchNo: '',
            serialNo: 0,
            submitloading: false,
          })
        },
        errorCallback(res) {
          common.showToast('提交人工审核失败请重试')
          self.setData({
            pageStatus: 4,
            submitloading: false,
          })
        },
      })
    }, 500),
    getMallRule: common.throttle(function () {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Home + 'Mall/Get',
        {
          ID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (res.m == 1 && res.d) {
              self.setData({
                MallName: res.d.Name,
                businesscircleurl: getApp().globalData.domain+'a/home/'+getApp().globalData.mallId+'/general/wxBusinessCircle'
              })
            }
          },
          errorCallback: function (res) {
            //
          },
        }
      )
    }),
    gobusiness(e) {
      let self = this
      common.goRoutePage(self.data.businesscircleurl)
    },
    handleTouchstart(e) {
      if(e.changedTouches?.length) {
        this.setData({
          touchstartY: e.changedTouches[0].pageY
        })
      }
    },
    handleTouchend(e) {
      // console.log('end', e)
    },
    handleTouchmove(e) {
      setTimeout(() => {
        if(e.changedTouches?.length) {
          const touchstartY = this.data.touchstartY
          if(e.changedTouches[0].pageY >= touchstartY) {
            this.setData({scrollType: 2})
          }else {
            this.setData({scrollType: 1})
          }
        }
      }, 300)
    },
    handleTouchtap() {
      const scrollType = this.data.scrollType === 2 ? 1 : 2
      this.setData({scrollType: scrollType})
    },
    openMoblie() {
      const self = this
      wx.makePhoneCall({
        phoneNumber: self.data.identifyData.customerServicePhone
      })
    }
  },

  ready() {
    clearInterval(timer)
    clearTimeout(outTimer)
    const { pixelRatio, screenWidth, screenHeight } = wx.getWindowInfo()
    this.setData({pixelRatio, screenWidth, screenHeight})
    this.getMallRule()
  },
})
