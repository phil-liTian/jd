import { getDigitalCollectionDetail, getDigitalConfig, getMyCollectionDetail } from '../../../extra/apis/nft/index'
import { getNftRouteList } from '../../../extra/extraUtils/nftRoutes'
import { dealWidthImage } from '../../../extra/extraUtils/extraUtils'
const master = require('../../../utils/app/master.js')
const QRCode = require('../../../extra/extraUtils/weapp-qrcode-img')
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyjt/nft/share',
        _signid: 0,
        _tit: '分享',
      },
      url: getNftRouteList(),
      config: {},
    },
    async onLoad() {
      const { getDetail, getConfig } = this
      await getDetail()
      await getConfig()
      wx.createSelectorQuery()
        .select('#myCanvas')
        .fields({
          node: true,
          size: true,
        })
        .exec(this.init.bind(this))
    },
    async getConfig() {
      await getDigitalConfig().then(res => {
        if (res.d) {
          const data = res.d
          this.data.config = data
          this.setData({
            config: res.d,
          })
        }
      })
    },
    async getDetail() {
      const { id, form } = this.options
      if (form === 'detail') {
        await getDigitalCollectionDetail({ id }).then(res => {
          if (res.d) {
            const data = res.d
            this.data.detailInfo = data
            this.setData({
              detailInfo: data,
            })
          }
        })
      } else {
        await getMyCollectionDetail({ tokenId: id }).then(res => {
          if (res.d) {
            const data = res.d
            this.data.detailInfo = data
            this.setData({
              detailInfo: {
                ...data,
                photo: data.imageUrl,
              },
            })
          }
        })
      }
    },
    init(res) {
      wx.showLoading()
      const { width, height, node: canvas } = res[0]
      this.data.canvas = canvas
      const ctx = canvas.getContext('2d')
      const dpr = wx.getSystemInfoSync().pixelRatio
      canvas.width = width * dpr
      canvas.height = height * dpr
      this.data.dpr = dpr
      this.render(canvas, ctx)
    },
    render(canvas, ctx) {
      const { detailInfo, url, dpr, config } = this.data
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.options.form === 'detail' ? `${url.detail}?id=${detailInfo.id}` : `${config.shareUrl}`)
      Promise.all([
        this.loadedImage('https://i1.mallcoo.cn/sp_mall/7809z30b-0490-453d-9870-06ed0a14e25f.png', canvas),
        this.loadedImage(dealWidthImage(detailInfo.photo), canvas),
        this.loadedImage(
          //todo
          QRCode.drawImg(this.options.form === 'detail' ? `${url.detail}?id=${detailInfo.id}` : `${config.shareUrl}`, {
            typeNumber: 1,
            errorCorrectLevel: 'M',
            size: (150 / 2) * dpr,
          }),
          canvas,
        ),
      ])
        .then(res => {
          /* 比例 */
          const pre = ((canvas.width / dpr) * 2) / 630

          ctx.save()
          /* bg */
          this.drawImage(canvas, ctx, res[0], {
            x: 0,
            y: 0,
            width: (canvas.width / dpr) * 2,
            height: (canvas.height / dpr) * 2,
          })

          /* 图片 */

          this.drawImage(canvas, ctx, res[1], {
            x: 95 * pre,
            y: 344 * pre,
            width: 440 * pre,
            height: 440 * pre,
          })
          this.drawBottom(canvas, ctx)
          this.drawText(canvas, ctx, pre)
          this.drawImage(canvas, ctx, res[2], {
            x: (canvas.width / dpr) * 2 - 170,
            y: (canvas.height / dpr) * 2 - 208,
            width: 150,
            height: 150,
          })
          ctx.restore()
          wx.hideLoading()
        })
        .catch(() => {
          wx.hideLoading()
        })
    },
    /* 加载图片 */
    loadedImage(src, canvas) {
      return new Promise((resolve, reject) => {
        const img = canvas.createImage()
        img.onload = () => {
          resolve(img)
        }
        img.onerror = e => {
          console.log('%c imgError===>', 'font-size:20px;color:#5c5c;', e)
          console.log('%c imgErrorSrc===>', 'font-size:20px;color:#5c5c;', src)
          reject()
        }
        img.src = src
      })
    },
    drawImage(canvas, ctx, img, { x, y, width, height }) {
      const { dpr } = this.data
      ctx.drawImage(img, (x / 2) * dpr, (y / 2) * dpr, (width / 2) * dpr, (height / 2) * dpr)
    },

    drawBottom(canvas, ctx) {
      const { dpr } = this.data
      ctx.fillStyle = 'rgba(17,32,50,0.86)'
      ctx.fillRect(0, canvas.height - ((40 + 188) / 2) * dpr, canvas.width, (188 / 2) * dpr)
      ctx.fill()
    },
    drawText(canvas, ctx, pre) {
      const { dpr, detailInfo } = this.data
      ctx.fillStyle = '#4DFFFF'
      ctx.font = `normal 600 ${18 * pre * dpr}px sans-serif`
      ctx.fillText(detailInfo.name, (40 / 2) * dpr, canvas.height - (150 / 2) * dpr)
      ctx.fillStyle = '#FFFFFF'
      ctx.font = `normal normal ${13 * dpr * pre}px sans-serif`
      ctx.fillText('快来和和我拥有一样的数字藏品吧', (40 / 2) * dpr, canvas.height - (90 / 2) * dpr)
    },
    /* 保存图片 */
    saveImage(res) {
      wx.saveImageToPhotosAlbum({
        filePath: res.tempFilePath,
        success(res) {
          wx.showToast({
            title: '已保存至相册',
            icon: 'none',
          })
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
        },
        fail: res => {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)

          this.openSetting()
        },
      })
    },
    /* 开启设置 */
    openSetting() {
      wx.getSetting({
        success: res => {
          let authSetting = res.authSetting
          if (!authSetting['scope.writePhotosAlbum']) {
            wx.showModal({
              title: '提示',
              content: '您未开启保存图片到相册的权限，请点击确定去开启权限！',
              success(res) {
                if (res.confirm) {
                  wx.openSetting()
                }
              },
            })
          }
        },
      })
    },
    /* 下载图片 */
    downloadImage() {
      const {
        saveImage,
        data: { canvas },
      } = this
      wx.canvasToTempFilePath({
        canvasId: 'myQrcode',
        canvas,
        success: res => {
          saveImage(res)
        },
        fail(res) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
  }),
)
