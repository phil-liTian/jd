var __awaiter =
  (this && this.__awaiter) ||
  function(thisArg, _arguments, P, generator) {
    function adopt(value) {
      return value instanceof P
        ? value
        : new P(function(resolve) {
            resolve(value)
          })
    }
    return new (P || (P = Promise))(function(resolve, reject) {
      function fulfilled(value) {
        try {
          step(generator.next(value))
        } catch (e) {
          reject(e)
        }
      }
      function rejected(value) {
        try {
          step(generator['throw'](value))
        } catch (e) {
          reject(e)
        }
      }
      function step(result) {
        result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected)
      }
      step((generator = generator.apply(thisArg, _arguments || [])).next())
    })
  }
import { getUserNo } from '../../apis/user/index'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    show: {
      type: Boolean,
      value: false,
      observer(value) {
        this.setData({
          localShow: value,
        })
        if (value) {
          wx.nextTick(() => {
            this.ready()
          })
        }
      },
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    localShow: false,
    dpr: 0,
    canvas: null,
    shareImage: null,
    miniQrcode: '',
  },
  /**
   * 组件的方法列表
   */
  methods: {
    ready() {
      var _a
      return __awaiter(this, void 0, void 0, function*() {
        const { domain, mallId, appId } = getApp().globalData
        const userNoData = yield getUserNo({}, `?_mid=${mallId}`)
        const CustomNo = (_a = userNoData === null || userNoData === void 0 ? void 0 : userNoData.d) === null || _a === void 0 ? void 0 : _a.CustomNo
        const homeurl = encodeURIComponent(`${domain}a/home/${mallId}?ubindcode=${CustomNo}`)
        const loginUrl = `${domain}a/user/${mallId}/Login?_ops_id=28888&_ops_data=${JSON.stringify({
          InviterCode: CustomNo,
        })}&redirectUrl=${homeurl}`
        const miniQrcode = `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(loginUrl)}&mallId=${mallId}`
        this.data.miniQrcode = miniQrcode
        wx.createSelectorQuery()
          .in(this)
          .select('#myCanvas')
          .fields({
            node: true,
            size: true,
          })
          .exec(this.init.bind(this))
      })
    },
    init(res) {
      const { width, height, node: canvas } = res[0]
      this.data.canvas = canvas
      const ctx = canvas.getContext('2d')
      const dpr = wx.getSystemInfoSync().pixelRatio
      canvas.width = width * dpr
      canvas.height = height * dpr
      // ctx.scale(dpr, dpr)
      this.data.dpr = dpr
      this.render(canvas, ctx)
    },
    render(canvas, ctx) {
      const { width, height } = canvas
      const { dpr } = this.data
      ctx.save()
      this.drawRoundedRect(ctx, 0, 0, width, height, (16 * dpr) / 2)
      ctx.clip()
      ctx.restore()
      function calc(number) {
        return (number * dpr) / 2
      }
      const r = calc(120)
      const bottom = 0.047 * width
      const right = 0.149 * width
      wx.showLoading({
        title: '正在加载',
      })
      Promise.all([
        this.loadedImage('https://i1.mallcoo.cn/sp_mall/7a96o30d-2077-480e-9e48-14d705f27633.png', canvas),
        this.loadedImage(this.data.miniQrcode, canvas),
      ])
        .then(([res1, res2]) => {
          this.drawImage(canvas, ctx, res1, { x: 0, y: 0, width, height })
          this.drawImage(canvas, ctx, res2, { x: width - r - right, y: height - r - bottom, width: r, height: r })
          wx.hideLoading()
          this.downloadImage().then(res => {
            this.data.shareImage = res.tempFilePath
          })
        })
        .catch(() => {
          wx.hideLoading()
          wx.showToast({
            title: '小程序尚未发布',
            icon: 'none',
          })
        })
    },
    drawRoundedRect(cxt, x, y, width, height, radius) {
      cxt.beginPath()
      cxt.arc(x + radius, y + radius, radius, Math.PI, (Math.PI * 3) / 2)
      cxt.lineTo(width - radius + x, y)
      cxt.arc(width - radius + x, radius + y, radius, (Math.PI * 3) / 2, Math.PI * 2)
      cxt.lineTo(width + x, height + y - radius)
      cxt.arc(width - radius + x, height - radius + y, radius, 0, (Math.PI * 1) / 2)
      cxt.lineTo(radius + x, height + y)
      cxt.arc(radius + x, height - radius + y, radius, (Math.PI * 1) / 2, Math.PI)
      cxt.closePath()
    },
    /* 加载图片 */
    loadedImage(src, canvas) {
      return new Promise((resolve, reject) => {
        const img = canvas.createImage()
        img.onload = () => {
          resolve(img)
        }
        img.onerror = e => {
          reject(e)
        }
        img.src = src
      })
    },
    drawImage(canvas, ctx, img, { x, y, width, height }) {
      ctx.drawImage(img, x, y, width, height)
    },
    close() {
      this.setData({
        localShow: false,
      })
      this.triggerEvent('close')
    },
    /* 下载图片 */
    downloadImage() {
      return new Promise(resolve => {
        const {
          data: { canvas },
        } = this
        if (!canvas) {
          return
        }
        wx.canvasToTempFilePath({
          canvasId: 'myQrcode',
          canvas,
          success: res => {
            resolve(res)
          },
          fail(res) {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
          },
        })
      })
    },
    save() {
      this.downloadImage().then(res => {
        this.saveImage(res)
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
    saveImage(res) {
      const that = this
      wx.saveImageToPhotosAlbum({
        filePath: res.tempFilePath,
        success() {
          wx.showToast({
            title: '已保存至相册',
            icon: 'none',
          })
        },
        fail: () => {
          that.openSetting()
        },
      })
    },
    shareImage() {
      wx.showShareImageMenu({
        path: this.data.shareImage + '',
      })
    },
  },
})
