const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import DrawImage from  './wxml2canvas/index.js'
import getCanvasData from './getCanvasData'
import {checkSaveImage, saveImage} from './saveImage'

Page(
  master.build({
    data: {
      qrCodeUrl: '',
      barCodeUrl: '',
      detailInfo: {},
      drawImage: '',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const {domain,mallId} = getApp().globalData
      console.log('options', this.data.qrCode, detailInfo, options, decodeURIComponent(options.cardType))
      const detailInfo = JSON.parse(decodeURIComponent(options.detailInfo))
      this.setData({
        detailInfo: detailInfo,
        qrCodeUrl: detailInfo.qrCode ? `${domain}a/home/${mallId}/service/CreateQrCode?code=${encodeURIComponent(detailInfo.qrCode)}&w=280&h=280` : '', // 二维码
        barCodeUrl: detailInfo.barCode ? `${domain}a/home/${mallId}/service/CreateBarCode?code=${encodeURIComponent(detailInfo.barCode)}&w=414&h=88` : '', // 条形码 
      })
      this.initCanvas()
    },
    initCanvas () {
      this.data.initCanvasPromise = new Promise((resolve, reject) => {
        wx.createSelectorQuery()
          .select('#myCanvas')
          .fields({ node: true, size: true }, res => {
            const { width:w ,height: h} = res
            const width = 375
            const height = h / w * 375
            let drawImage = new DrawImage({
              element: 'myCanvas',  // canvas节点的id,
              obj: this,  // 在组件中使用时，需要传入当前组件的this
              width: width,   // 宽高
              height: height,
              progress () {  // 绘制进度
              },
              finish: (url) => {
                this.data.canvasImageUrl = url
                resolve(url)
                // 画完后返回url
              },
              error (res) {
                reject(res)
                console.log(res)
                // 画失败的原因
              },
            })
            this.data.drawImage = drawImage
            drawImage.draw(getCanvasData.call(this, width, height))
          })
          .exec()
      })


    },
    // 展示二维码、条形码
    getMallCard () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/user/MallCard/Get`, postData, {
        successCallback: (res) => {
          let data = res.d
          if (data !== null) {
            let barCode = encodeURIComponent(data.BarCode)
            let qrCode = encodeURIComponent(data.QrCode)
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = encodeURIComponent(`${this.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`)
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = encodeURIComponent(`${this.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`)
            }
            this.setData({
              qrCodeUrl,
              barCodeUrl,
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    // 保存登船凭证
    async canvasT () {
      // console.log(this.data.canvasImageUrl, 'this.data.canvasImageUrl')
      await checkSaveImage()
      wx.showLoading({
        mask: true,
      })
      await this.data.initCanvasPromise
      await saveImage(this.data.canvasImageUrl)
      wx.showToast({
        icon: 'sussess',
        duration: 3000,
        title: '保存成功',
      })
    },
  })
)
