const { formatMoney } = require('../../../../../extra/extraUtils/money')
const common = require('../../../../../utils/common.js')

const CANVAS_WIDTH = 680
const CANVAS_HEIGHT = 1018
const QRCODE_SIZE = 336
const DEFAULT_AVATAR = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'

Component({
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (value) {
        if (value) {
          this.setData({
            showPoster: false,
          })
        }
      },
    },
    shareData: {
      type: Object,
      value: {},
    },
  },

  data: {
    posterImage: '',
    posterError: '',
    userAvatar: DEFAULT_AVATAR,
    userNickName: '朋友',
    mallTitle: '西岸中環',
    drawing: false,
    showPoster: false,
  },

  methods: {
    generatePoster: function () {
      if (this.data.drawing) return
      this.setData({
        posterImage: '',
        posterError: '',
        showPoster: true,
      }, () => {
        this.openPoster()
      })
    },

    openPoster: function () {
      if (this.data.drawing) {
        return
      }
      this.setData({ drawing: true })
      wx.showLoading({ title: '海报生成中' })
      Promise.all([
        this.getUserInfo(),
        this.getMallInfo(),
        this.downloadImage(this.data.shareData.goodsImg, '活动图片', Boolean(this.data.shareData.goodsImg)),
        this.downloadImage(this.data.shareData.miniQrcode, '小程序码', true),
        this.loadPosterFont(),
      ]).then(res => {
        const userInfo = res[0]
        const mallInfo = res[1]
        return Promise.all([
          this.downloadImage(userInfo.avatar),
          Promise.resolve(res[2]),
          this.makeQrcodeTransparent(res[3]),
          Promise.resolve({
            nickName: userInfo.nickName,
            mallTitle: mallInfo,
          }),
        ])
      }).then(async res => {
        const mallTitleImage = await this.renderMallTitle(res[3].mallTitle)
        this.drawPoster({
          avatar: res[0],
          activityImage: res[1],
          qrcode: res[2],
          nickName: res[3].nickName,
          mallTitle: res[3].mallTitle,
          mallTitleImage,
        })
      }).catch(err => {
        this.setData({ drawing: false, posterError: err.message || '海报生成失败' })
        wx.hideLoading()
        common.showToast(err.message || '海报生成失败，请稍后重试')
      })
    },

    loadPosterFont: function () {
      if (!this._posterFontPromise) {
        this._posterFontPromise = new Promise((resolve, reject) => {
          wx.loadFontFace({
            family: 'Noto Serif SC',
            source: 'url("https://res.mallcoo.net/fonts/custom/NotoSerifSC-Bold.woff2")',
            desc: { weight: '700' },
            scopes: ['webview', 'native'],
            success: () => resolve(true),
            fail: err => {
              console.warn('[activity-poster] 商场名称字体加载失败', err.errMsg)
              reject(new Error('海报字体加载失败，请重试'))
            },
          })
        })
      }
      return this._posterFontPromise.catch(err => {
        this._posterFontPromise = null
        throw err
      })
    },

    // native 字体通过 Canvas 2D 绘制，再合入旧版海报画布。
    renderMallTitle: function (value) {
      return new Promise((resolve, reject) => {
        const fail = err => {
          console.warn('[activity-poster] 商场名称绘制失败', err && err.errMsg)
          reject(new Error('海报字体绘制失败，请重试'))
        }
        this.createSelectorQuery().select('#activityMallTitleCanvas').fields({ node: true }).exec(res => {
          const canvas = res && res[0] && res[0].node
          if (!canvas) {
            fail({ errMsg: '未取得商场名称 Canvas 2D 节点' })
            return
          }
          try {
            const scale = 2
            canvas.width = CANVAS_WIDTH * scale
            canvas.height = 64 * scale
            const ctx = canvas.getContext('2d')
            ctx.scale(scale, scale)
            ctx.clearRect(0, 0, CANVAS_WIDTH, 64)
            ctx.font = 'normal 700 28px "Noto Serif SC"'
            // ctx.font = 'normal 700 28px "sans-serif"'
            ctx.fillStyle = '#000000'
            ctx.textAlign = 'center'
            const title = this.fitTextWidth(ctx, this.trimText(value || '西岸中環', 12), 250)
            const width = ctx.measureText(title).width
            ctx.fillText(title, 340, 40)
            const dotPositions = [340 - width / 2 - 16, 340 + width / 2 + 16]
            dotPositions.forEach(x => {
              ctx.beginPath()
              ctx.arc(x, 30, 4, 0, Math.PI * 2)
              ctx.fill()
            })
            wx.canvasToTempFilePath({
              canvas,
              x: 0,
              y: 0,
              width: canvas.width,
              height: canvas.height,
              destWidth: canvas.width,
              destHeight: canvas.height,
              fileType: 'png',
              success: result => resolve(result.tempFilePath),
              fail,
            }, this)
          } catch (err) {
            fail(err)
          }
        })
      })
    },

    getUserInfo: function () {
      return new Promise(resolve => {
        if (!common.isLogin()) {
          resolve({ avatar: DEFAULT_AVATAR, nickName: '朋友' })
          return
        }
        common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, {
          MallId: getApp().globalData.mallId,
        }, {
          successCallback: function (res) {
            const user = res && res.d ? res.d : {}
            resolve({
              avatar: user.Avatar || DEFAULT_AVATAR,
              nickName: user.NickName || '朋友',
            })
          },
          errorCallback: function () {
            resolve({ avatar: DEFAULT_AVATAR, nickName: '朋友' })
          },
        })
      })
    },

    getMallInfo: function () {
      return new Promise(resolve => {
        common.invokeAPI(`${getApp().globalData.domain}api/home/Mall/Get`, {
          ID: getApp().globalData.mallId,
        }, {
          successCallback: function (res) {
            resolve(res && res.d && res.d.Name ? res.d.Name : '西岸中環')
          },
          errorCallback: function () {
            resolve('西岸中環')
          },
        })
      })
    },

    downloadImage: function (url, label, required) {
      return new Promise((resolve, reject) => {
        const fail = err => {
          console.warn('[activity-poster] 图片加载失败', label || '头像', err && err.errMsg)
          if (required) {
            reject(new Error(`${label}加载失败，请重试`))
          } else {
            resolve(null)
          }
        }
        if (!url) {
          if (required) {
            fail({ errMsg: '图片地址为空' })
          } else {
            resolve(null)
          }
          return
        }
        const source = String(url).trim()
        const imageUrl = common.formatImgUrl(source, 750, 1080, 0, 80, 'jpg')
        const readImage = (path, onFail, local) => {
          wx.getImageInfo({
            src: path,
            success: res => {
              if (!res.width || !res.height || (!local && !res.path)) {
                onFail({ errMsg: '图片解码结果无效' })
                return
              }
              resolve({
                // iOS 绘制使用下载得到的原始本地路径，避免再次读取远程资源。
                path: local ? path : res.path,
                width: res.width,
                height: res.height,
              })
            },
            fail: onFail,
          })
        }
        const fallback = err => {
          console.warn('[activity-poster] 本地图片加载失败，尝试直接加载', label || '头像', err && err.errMsg)
          readImage(imageUrl, fail, false)
        }
        // 先下载再解码，确保 Canvas 绘制前图片已完整落地。
        wx.downloadFile({
          url: imageUrl,
          header: { Accept: 'image/jpeg,image/png,image/*;q=0.8' },
          success: res => {
            if (res.statusCode !== 200 || !res.tempFilePath) {
              fallback({ errMsg: `图片下载失败 HTTP ${res.statusCode}` })
              return
            }
            readImage(res.tempFilePath, fallback, true)
          },
          fail: fallback,
        })
      })
    },

    makeQrcodeTransparent: function (image) {
      return new Promise(resolve => {
        let settled = false
        const finish = result => {
          if (settled) return
          settled = true
          clearTimeout(timer)
          resolve(result)
        }
        const fail = err => {
          console.warn('[activity-poster] 透明小程序码生成失败', err && err.errMsg)
          // 透明处理不是生成海报的必要条件，异常时保留原码，确保仍可分享和识别。
          finish(image)
        }
        const timer = setTimeout(() => fail({ errMsg: '透明小程序码处理超时' }), 8000)
        this.createSelectorQuery().select('#activityQrcodeCanvas').fields({ node: true }).exec(res => {
          if (settled) return
          const canvas = res && res[0] && res[0].node
          if (!canvas) {
            fail({ errMsg: '未取得小程序码 Canvas 2D 节点' })
            return
          }
          try {
            canvas.width = QRCODE_SIZE
            canvas.height = QRCODE_SIZE
            const ctx = canvas.getContext('2d')
            const source = canvas.createImage()
            source.onerror = fail
            source.onload = () => {
              if (settled) return
              try {
                ctx.clearRect(0, 0, QRCODE_SIZE, QRCODE_SIZE)
                ctx.drawImage(source, 0, 0, QRCODE_SIZE, QRCODE_SIZE)
                const imageData = ctx.getImageData(0, 0, QRCODE_SIZE, QRCODE_SIZE)
                const pixels = imageData.data
                // 只去除接近白色的中性背景，保留黑色码点、文字和绿色标识。
                for (let i = 0; i < pixels.length; i += 4) {
                  const min = Math.min(pixels[i], pixels[i + 1], pixels[i + 2])
                  const max = Math.max(pixels[i], pixels[i + 1], pixels[i + 2])
                  if (min >= 240 && max - min <= 12) pixels[i + 3] = 0
                }
                ctx.putImageData(imageData, 0, 0)
                canvas.requestAnimationFrame(() => {
                  if (settled) return
                  wx.canvasToTempFilePath({
                    canvas,
                    x: 0,
                    y: 0,
                    width: QRCODE_SIZE,
                    height: QRCODE_SIZE,
                    destWidth: QRCODE_SIZE,
                    destHeight: QRCODE_SIZE,
                    fileType: 'png',
                    success: result => {
                      wx.getImageInfo({
                        src: result.tempFilePath,
                        success: () => finish({ path: result.tempFilePath, width: QRCODE_SIZE, height: QRCODE_SIZE }),
                        fail,
                      })
                    },
                    fail,
                  })
                })
              } catch (err) {
                fail(err)
              }
            }
            source.src = image.path
          } catch (err) {
            fail(err)
          }
        })
      })
    },

    drawPoster: function (assets) {
      const ctx = wx.createCanvasContext('activityPosterCanvas', this)
      const data = this.data.shareData || {}
      const nickName = String(assets.nickName || '朋友')

      ctx.setFillStyle('#fbf5ee')
      ctx.fillRect(0, 0, CANVAS_WIDTH, CANVAS_HEIGHT)

      this.roundRect(ctx, 244, 40, 364, 56, 28, '#fbf5ee')
      this.drawAvatar(ctx, assets.avatar, nickName)
      ctx.setFillStyle('#1f2937')
      ctx.setFontSize(28)
      ctx.font = 'normal bold 28px sans-serif'
      ctx.fillText(this.fitTextWidth(ctx, nickName, 140), 120, 75)

      ctx.setFillStyle('#374151')
      ctx.setFontSize(22)
      ctx.font = 'normal 500 22px sans-serif'
      ctx.setTextAlign('right')
      ctx.fillText('就等你了，赶快来参加商场活动吧！', 636, 76)
      ctx.setTextAlign('left')

      this.roundRect(ctx, 32, 128, 616, 580, 24, '#000000')
      this.roundImage(ctx, assets.activityImage, 32, 128, 616, 460, 24)
      this.roundRect(ctx, 64, 568, 128, 40, 8, '#ffffff')
      ctx.setFillStyle('#000000')
      ctx.setFontSize(24)
      ctx.font = 'normal 24px sans-serif'
      ctx.fillText('报名费用', 80, 596)

      ctx.setFillStyle('#ffffff')
      ctx.setFontSize(36)
      ctx.font = 'normal 36px sans-serif'
      ctx.fillText(this.getPriceText(data), 64, 660, 420)

      this.roundRect(ctx, 536, 622, 80, 52, 8, '#000000')
      ctx.setStrokeStyle('rgba(255,255,255,0.85)')
      ctx.setLineWidth(2)
      this.roundRectPath(ctx, 536, 622, 80, 52, 8)
      ctx.stroke()
      ctx.setFillStyle('#ffffff')
      ctx.setFontSize(24)
      ctx.font = 'normal 24px sans-serif'
      ctx.setTextAlign('center')
      ctx.fillText('活动', 576, 656)
      ctx.setTextAlign('left')

      ctx.setFillStyle('#000000')
      ctx.setFontSize(40)
      ctx.font = 'normal bold 40px serif'
      ctx.fillText(this.fitTextWidth(ctx, data.Name || '', 450), 40, 786)

      ctx.setFillStyle('rgba(0,0,0,0.5)')
      ctx.setFontSize(24)
      ctx.font = 'normal 24px sans-serif'
      ctx.fillText('长按识别右侧小程序码', 40, 838, 390)

      if (assets.qrcode && assets.qrcode.path) {
        ctx.drawImage(assets.qrcode.path, 520, 736, 112, 112)
      }

      ctx.setStrokeStyle('rgba(243,244,246,0.6)')
      ctx.setLineWidth(2)
      ctx.beginPath()
      ctx.moveTo(40, 880)
      ctx.lineTo(640, 880)
      ctx.stroke()

      ctx.drawImage(assets.mallTitleImage, 0, 890, CANVAS_WIDTH, 64)

      ctx.setFillStyle('rgba(0,0,0,0.75)')
      ctx.setFontSize(24)
      ctx.font = 'normal 24px sans-serif'
      ctx.setTextAlign('center')
      ctx.fillText('长按保存图片 分享至朋友圈', 340, 980)
      ctx.setTextAlign('left')

      ctx.draw(false, () => {
        setTimeout(() => this.exportPoster(), 100)
      })
    },

    exportPoster: function () {
      wx.canvasToTempFilePath({
        x: 0,
        y: 0,
        width: CANVAS_WIDTH,
        height: CANVAS_HEIGHT,
        destWidth: 1020,
        destHeight: 1527,
        fileType: 'jpg',
        quality: 0.95,
        canvasId: 'activityPosterCanvas',
        success: res => {
          this.setData({
            posterImage: res.tempFilePath,
            drawing: false,
          })
        },
        fail: err => {
          console.warn('[activity-poster] 海报导出失败', err && err.errMsg)
          common.showToast('海报生成失败，请稍后重试')
          this.setData({ drawing: false, posterError: '海报生成失败' })
        },
        complete: function () {
          wx.hideLoading()
        },
      }, this)
    },

    onPosterImageError: function (event) {
      console.warn('[activity-poster] 海报预览加载失败', event.detail && event.detail.errMsg)
      this.setData({ posterImage: '', posterError: '海报加载失败', drawing: false })
      common.showToast('海报加载失败，请点击重试')
    },

    drawAvatar: function (ctx, avatar, nickName) {
      if (avatar && avatar.path) {
        ctx.save()
        ctx.beginPath()
        ctx.arc(68, 68, 36, 0, Math.PI * 2)
        ctx.clip()
        ctx.drawImage(avatar.path, 32, 32, 72, 72)
        ctx.restore()
        return
      }
      ctx.setFillStyle('#fbbf24')
      ctx.beginPath()
      ctx.arc(68, 68, 36, 0, Math.PI * 2)
      ctx.fill()
      ctx.setFillStyle('#ffffff')
      ctx.setTextAlign('center')
      ctx.setFontSize(28)
      ctx.fillText((nickName || '朋').slice(0, 1), 68, 78)
      ctx.setTextAlign('left')
    },

    roundImage: function (ctx, image, x, y, width, height, radius) {
      ctx.save()
      this.roundRectPath(ctx, x, y, width, height, radius)
      ctx.clip()
      if (!image || !image.path) {
        ctx.setFillStyle('#d9d4cc')
        ctx.fillRect(x, y, width, height)
        ctx.restore()
        return
      }
      // 海报头图等比铺满图片区域，从源图中心裁切，避免留黑边或拉伸。
      const scale = Math.max(width / image.width, height / image.height)
      const sourceWidth = Math.min(image.width, width / scale)
      const sourceHeight = Math.min(image.height, height / scale)
      const sourceX = (image.width - sourceWidth) / 2
      const sourceY = (image.height - sourceHeight) / 2
      ctx.drawImage(image.path, sourceX, sourceY, sourceWidth, sourceHeight, x, y, width, height)
      ctx.restore()
    },

    roundRect: function (ctx, x, y, width, height, radius, color) {
      ctx.setFillStyle(color)
      this.roundRectPath(ctx, x, y, width, height, radius)
      ctx.fill()
    },

    roundRectPath: function (ctx, x, y, width, height, radius) {
      ctx.beginPath()
      ctx.moveTo(x + radius, y)
      ctx.lineTo(x + width - radius, y)
      ctx.arcTo(x + width, y, x + width, y + radius, radius)
      ctx.lineTo(x + width, y + height - radius)
      ctx.arcTo(x + width, y + height, x + width - radius, y + height, radius)
      ctx.lineTo(x + radius, y + height)
      ctx.arcTo(x, y + height, x, y + height - radius, radius)
      ctx.lineTo(x, y + radius)
      ctx.arcTo(x, y, x + radius, y, radius)
      ctx.closePath()
    },

    getPriceText: function (data) {
      const bonus = Number(data.Bonus || 0)
      const price = Number(data.SkuPrice || 0)
      const bonusUnit = getApp().globalData.jifen || '积分'
      if (bonus && price) {
        return `${bonus}${bonusUnit} + ${formatMoney(price)}元`
      }
      if (bonus) {
        return `${bonus}${bonusUnit}`
      }
      if (price) {
        return `${formatMoney(price)}元`
      }
      return '免费报名'
    },

    fitTextWidth: function (ctx, text, maxWidth) {
      if (ctx.measureText(text).width <= maxWidth) return text
      const characters = Array.from(text)
      while (characters.length && ctx.measureText(characters.join('') + '...').width > maxWidth) {
        characters.pop()
      }
      return characters.join('') + '...'
    },

    trimText: function (text, maxLength) {
      const value = String(text || '')
      return value.length > maxLength ? `${value.slice(0, maxLength)}...` : value
    },

    savePoster: function () {
      if (!this.data.posterImage) {
        return
      }
      wx.getSetting({
        success: res => {
          if (res.authSetting['scope.writePhotosAlbum'] === false) {
            common.showToast('请开启保存到相册权限')
            wx.openSetting()
            return
          }
          this.saveImage()
        },
      })
    },

    saveImage: function () {
      wx.saveImageToPhotosAlbum({
        filePath: this.data.posterImage,
        success: function () {
          wx.showToast({ title: '保存成功', icon: 'success' })
        },
        fail: function (err) {
          if (err.errMsg && err.errMsg.indexOf('auth deny') > -1) {
            common.showToast('请开启保存到相册权限')
            wx.openSetting()
            return
          }
          common.showToast('图片保存失败')
        },
      })
    },

    closePoster: function () {
      this.setData({
        showPoster: false,
      })
      this.triggerEvent('close')
    },

    stopPropagation: function () {
      return false
    },

    stopPageScroll: function () {
      return false
    },
  },
})
