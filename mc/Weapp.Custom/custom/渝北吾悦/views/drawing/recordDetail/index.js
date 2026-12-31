import { canvas2ImageSrc, checkSaveImage, loadImages, saveImage, drawText } from '../../../extra/extraUtils/poster'
import common from '../../../utils/common'
import { getFocusPhotos } from '../../../extra/apis/common'
import { getDrawLotsRecordInfo } from '../../../extra/apis/drawing'

const master = require('../../../utils/app/master.js')
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/drawing/record_detail',
        _signid: 0,
        _tit: '参与详情',
      },
      jifen: getApp().globalData.jifen,
      detail: {
        isSelected: false,
      },
      canvasImg: [
        { name: 'ahaImg', url: '' },
        { name: 'addImg', url: 'https://i1.mallcoo.cn/sp_mall/63tcu89e-b199-48e8-94bd-27c415855f33.png' },
        { name: 'quImg', url: '' },
      ],
      adInfo: {},
      isRendered: false,
      isShowSharePopup: false,
    },
    onLoad() {
      this.getAd()
      this.getDetail()
    },
    loop() {},
    getDetail() {
      getDrawLotsRecordInfo({
        id: this.options.id,
      })
        .then(res => {
          if (!res.d?.data) {
            return
          }
          const now = new Date()
          const data = res.d.data
          this.setData({
            detail: {
              ...data,
              isDrawingEnd: new Date(data.drawTime?.replace(/-/g, '/')) < now,
            },
          })
          this.createPoster()
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          wx.stopPullDownRefresh()
        })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},
    /**
     * @describe: 获取底部广告
     * @user: holmes
     * @date: 2022/6/8
     * @params:
     * @return:
     */
    getAd() {
      getFocusPhotos({
        Code: 'YbwyDrawAd',
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          adInfo: res.d[0] || {},
        })
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    getList() {},
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {
      this.getDetail()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
    showSharePopup() {
      this.setData({
        isShowSharePopup: true,
      })
    },
    closePoster() {
      this.setData({
        isShowSharePopup: false,
      })
    },
    getQrCode() {
      const { domain, mallId, appId } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/drawing/index`
      return `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(url)}&mallId=${mallId}`
    },
    async savaPoster() {
      await checkSaveImage()
      await saveImage(this.data.posterImgUrl)
      this.closePoster()
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: '保存成功',
      })
    },
    createPoster() {
      wx.createSelectorQuery()
        .select('#myCanvas')
        .fields({ node: true, size: true }, res => {
          const { width, height, node: canvas } = res

          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          // ctx.scale(dpr, dpr)
          this.render(canvas, ctx, dpr)
        })
        .exec()
    },
    async render(canvas, ctx) {
      const {
        detail: { image, itemTitle: title },
      } = this.data
      this.data.isRendered = true
      try {
        const [bgImage, qrCode, icon] = await loadImages(
          [image, this.getQrCode(), 'https://i1.mallcoo.cn/sp_mall/7e63de90-1bb1-4067-9741-c864ed7bd70f.png'],
          canvas,
        )
        const { width } = canvas
        // eslint-disable-next-line no-inner-declarations
        function calc(number) {
          return (width / 308) * number
        }

        ctx.drawImage(bgImage, 0, 0, width, calc(305))
        ctx.drawImage(qrCode, calc(197), calc(320), calc(98), calc(98))
        ctx.save()
        this.drawLeftBottom(ctx, canvas, title, icon, calc)
        const posterImgUrl = await canvas2ImageSrc(canvas, { destWidth: canvas.width, destHeight: canvas.height, fileType: 'png' })

        this.setData({
          posterImgUrl,
        })
        wx.hideLoading()
      } catch (e) {
        console.error(e)
        common.showToast('图片加载失败')
        wx.hideLoading()
      }
    },
    drawLeftBottom(ctx, canvas, title, icon, calc) {
      ctx.translate(0, calc(305))
      ctx.drawImage(icon, calc(23), calc(34), calc(14), calc(14))
      ctx.font = `${calc(14)}px PingFangSC-Regular,sans-serif`
      ctx.fillStyle = 'rgba(201,172,143,0.19)'
      ctx.fillRect(calc(15), calc(28), calc(87), calc(26))
      ctx.fillStyle = 'rgba(201,172,143,1)'
      ctx.fillText('恭喜中签', calc(39), calc(48))
      ctx.fillStyle = '#666666'
      drawText(ctx, title, calc(16), calc(84), calc(168), calc(20), 2)
    },
  }),
)
