// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isshowBtn: false,
      shareImg: '',
      udata: {},
      qrImg: '',
      bgImg: '',
      ptype: '',// 1 邀请用户单独使用，2 邀请分享官等需要读取配置的海报
      inviteda: {},
      mallinfo: '',
      knot: '',

    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        ptype: options?.type || '1',
      })
      this.getuserbasic()
    },
    getuserbasic() {
      this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              this.setData({
                udata: result,
              })
              this.getfxConfig()
            }
          },
        }
      )
    },
    getfxConfig() {
      let url = `${getApp().globalData.domain}api/distribution/distributor/config`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              let udata = this.data.udata
              this.setData({
                inviteda: { invitetxt: res.d.data.inviteIntro, invitepic: common.formatImgUrl(res.d.data.invitePosterUrl, 335, 335, 0, 100, 'jpg'), uname: udata.name, upic: udata.avatar ? common.formatImgUrl(udata.avatar, 32, 32, 1, 100) : 'https://i1.mallcoo.cn/sp_mall/7f78g5d3-857e-4a5a-9210-45a2cea2b74f.png', invitecode: udata.code },
              })
              this.createBill()
            }
          },
        }
      )

    },
    // 生成海报
    createBill() {
      if (!common.isNullOrEmpty(this.shareImg)) {
        return
      }
      wx.showLoading({ title: '海报生成中...', mask: true })
      if (this.data.ptype !== '1') {
        this.getCanvasImg1(() => {
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 670,
            height: 1120,
            destWidth: 1125,
            fileType: 'png',
            destHeight: 1880,
            canvasId: 'myCanvas',
            success: (res) => {
              this.setData({
                shareImg: res.tempFilePath,
              })

            },
            complete(res) {
              wx.hideLoading()
            },
            fail(e) {
              console.log('-------------e', e)
            },
          })

        })
      } else {
        this.getCanvasImg(() => {
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 750,
            height: 1540,
            destWidth: 750,
            fileType: 'png',
            destHeight: 2250,
            canvasId: 'myCanvas',
            success: (res) => {
              this.setData({
                shareImg: res.tempFilePath,
              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(e) {
              console.log('-------------e', e)
            },
          })
        })
      }


    },

    getCanvasImg1(successCallback) {
      // 二维码
      let miniurl = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index?code=${this.data.udata.code}` // 跳转路径（带参）
      miniurl = `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId}&path=${encodeURIComponent(miniurl)}&mallId=${getApp().globalData.mallId}`
      const qr = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: miniurl,
          success: (res) => {
            this.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      // 头图
      const img = new Promise((resolve, reject) => {
        let bimg = this.data.udata.type === 2 ? 'https://i1.mallcoo.cn/sp_mall/7369a2c7-7aaa-42ac-8a15-074371c4d49e.png' : 'https://i1.mallcoo.cn/sp_mall/7661ae4b-eaf6-4f03-ae2e-82b2ac0b93ef.png'
        this.setData({
          ['inviteda.invitepic']: this.data.inviteda.invitepic ? this.data.inviteda.invitepic : bimg,
        })
        wx.downloadFile({
          url: this.data.inviteda.invitepic,
          success: (res) => {
            this.setData({
              ['inviteda.invitepic']: res.tempFilePath,
            })
            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      // logo
      const logos = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: this.data.inviteda.upic,
          success: (res) => {
            this.setData({
              ['inviteda.upicd']: res.tempFilePath,
            })
            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      // knot
      const knotimg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7966a908-26b2-47f6-bab3-1af58129eb3e.png',
          success: (res) => {
            this.setData({
              knot: res.tempFilePath,
            })

            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      // malogo
      const malogo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7beey782-e456-4a14-9796-97aa68952435.png',
          success: (res) => {
            this.setData({
              mallinfo: res.tempFilePath,
            })
            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      Promise.all([img, logos, knotimg, malogo, qr])
        .then((res) => {
          this.drawImg1(() => {
            successCallback()
          })
        })
        .catch((e) => {
          console.log('错误！', e)
        })
    },
    getCanvasImg(successCallback) {
      const that = this
      let miniurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade?distributionCode=${this.data.udata.code}&uid=${common.getCookie('_uid')}` // 跳转路径（带参）
      miniurl = `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId}&path=${encodeURIComponent(miniurl)}&mallId=${getApp().globalData.mallId}`
      // 二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: miniurl,
          success(res) {
            console.log('二维码', res)
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('二维码错误', res)
        console.log(err)
      })
      // 背景图片
      let bgImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/71e1waa8-bd59-409e-9eab-e19a55073138.png',
          success(res) {
            console.log('背景图片', res)
            that.setData({
              bgImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('背景图片错误', res)
        console.log(err)
      })
      Promise.all([bgImg, qr]).then(function (res) {
        that.drawImg(function () {
          successCallback()
        })
      })
        .catch(function (e) {
          console.log('错误！')
        })
    },
    drawImg(successCallback) {
      const that = this
      var ctx = wx.createCanvasContext('myCanvas', this)
      ctx.drawImage(that.data.bgImg, 0, 0, 750, 1540) // 背景图片
      ctx.drawImage(that.data.qrImg, 500, 1370, 128 * 1.5, 128) // 二维码
      ctx.draw(true, (e) => {
        setTimeout(() => {
          console.log('图片画好了')
          successCallback()
        }, 500)

      })

    },
    drawImg1(successCallback) {
      const ctx = wx.createCanvasContext('myCanvas')
      // 头图
      ctx.drawImage(this.data.inviteda.invitepic, 0, 0, 670, 620)

      // 名字传入&圆角背景，背景随着文字自适应
      // 名字一行显示多出...
      let { str4 } = this.handleStr(this.data.inviteda.uname, ctx)
      let v = ctx.measureText(str4).width
      let w = (v + 50) * 1.333
      if (str4.indexOf('...') !== -1) {
        this.imgfillet(ctx, '', 60, 650, 570, 60, 30, '#2B2F32', '')
      } else {
        this.imgfillet(ctx, '', 60, 650, w, 60, 30, '#2B2F32', '')
      }

      ctx.setFontSize(26)
      ctx.setFillStyle('#fff')
      ctx.fillText(str4, 124, 689)

      // 画头像
      this.circleImg(ctx, this.data.inviteda.upicd, 40, 640, 36)

      // 标题
      ctx.setFontSize(44)
      ctx.setFillStyle('#2B2F32')
      ctx.fillText('诚邀您的加入', 40, 790, 600)

      // 祝福语换行处理
      ctx.setFontSize(28)
      ctx.setFillStyle('#2B2F32')
      let { str5 } = this.handleStr(this.data.inviteda.invitetxt, ctx) // title字符串处理传入
      ctx.fillText(str5, 40, 840)

      // 我的邀请码
      ctx.setFontSize(24)
      ctx.setFillStyle('#2B2F32')
      // ctx.fillText('我的邀请码', 40, 885)

      let yqm = ctx.measureText(this.data.inviteda.invitecode).width * 1.75
      console.log('yqm_width', yqm)
      ctx.setFillStyle('#bfa56a')
      // ctx.fillRect(175, 880, yqm, 20)

      ctx.fillStyle = '#2B2F32'
      ctx.font = '40px DIN Alternate bold'
      // ctx.fillText(this.data.inviteda.invitecode, 180, 890)

      // 绘制直线
      ctx.moveTo(40, 930)
      ctx.lineTo(630, 930)
      ctx.lineWidth = 1
      ctx.strokeStyle = '#e7e8ed'
      ctx.stroke()

      // 长按
      ctx.drawImage(this.data.mallinfo, 40, 960, 295, 124)

      // 二维码
      ctx.drawImage(this.data.qrImg, 450, 960, 120, 120)

      // 蝴蝶结
      ctx.drawImage(this.data.knot, 550, 1000, 128, 118)

      ctx.draw(false, () => {
        setTimeout(() => {
          console.log('图片画好了')
          successCallback()
        }, 100)
      })
    },

    saveFile() {
      wx.saveImageToPhotosAlbum({
        filePath: this.data.shareImg,
        success() {
          wx.showToast({
            title: '已保存至相册',
            icon: 'none',
          })
        },
        fail: () => {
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
    shareImage() {
      wx.showShareImageMenu({
        path: `${this.data.shareImg}`,
      })
    },
    /* 绘制圆角图片 gradient{color1,color2,type} */
    imgfillet(ctx, img, left, top, width, height, fillet, fillcolor, gradient) {
      // ctx   图片  起始点X Y   图片宽  高   适配单位  圆角半径 填充颜色 渐变（颜色 类型）
      ctx.beginPath()
      ctx.save()
      let w = 1 // self.getRatio()
      left = left * w
      top = top * w
      width = width * w
      height = height * w
      fillet = fillet * w
      ctx.setLineWidth(1)
      ctx.setStrokeStyle('#ffffff')
      ctx.moveTo(left + fillet, top) // 创建开始点
      ctx.lineTo(left + width - fillet, top) // 创建水平线
      ctx.arcTo(left + width, top, left + width, top + fillet, fillet) // 创建弧
      ctx.lineTo(left + width, top + height - fillet) // 创建垂直线
      ctx.arcTo(left + width, top + height, left + width - fillet, top + height, fillet) // 创建弧
      ctx.lineTo(left + fillet, top + height) // 创建水平线
      ctx.arcTo(left, top + height, left, top + height - fillet, fillet) // 创建弧
      ctx.lineTo(left, top + fillet) // 创建垂直线
      ctx.arcTo(left, top, left + fillet, top, fillet) // 创建弧

      ctx.stroke()
      ctx.clip()
      if (!common.isNullOrEmpty(img)) {
        ctx.drawImage(img, left, top, width, height)
      }
      if (!common.isNullOrEmpty(fillcolor)) {
        ctx.setFillStyle(fillcolor)
        ctx.fillRect(left, top, width, height)
      }
      if (!common.isNullOrEmpty(gradient)) {
        let type = gradient.type
        let grd = ''
        if (type == 'cirle') {
          // 圆心x 75 圆心y坐标 50 圆心半径
          grd = ctx.createCircularGradient(75, 50, 50)
        } else if (type == 'line') {
          // 起始点x 0 起点y 0 终点x 终点y
          grd = ctx.createLinearGradient(left, top, left + width, top + height)
        }
        grd.addColorStop(0, gradient.color1)
        grd.addColorStop(1, gradient.color2)
        ctx.setFillStyle(grd)
        ctx.fillRect(left, top, width, height)
      }
      ctx.restore()
      ctx.closePath()
    },

    // 头像处理为圆角
    circleImg(ctx, img, x, y, r) {
      let d = 2 * r
      let cx = x + r
      let cy = y + r
      ctx.save()
      ctx.beginPath()
      ctx.arc(cx, cy, r, 0, 2 * Math.PI)
      ctx.clip()
      ctx.drawImage(img, x, y, d, d)
      ctx.restore()
    },

    // 文字换行
    handleStr(str, ctx) {
      let arr = str.split('')
      let arr2 = []
      let arr3 = []
      let str1 = ''
      let str2 = ''
      let str3 = ''
      let str4 = ''
      let str5 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 580) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 580) {
          str2 += arr2[a]
        } else {
          arr3 = arr2.slice(a)
          break
        }
      }
      for (let b = 0; b < arr3.length; b++) {
        if (ctx.measureText(str3).width < 580) {
          str3 += arr3[b]
        } else {
          str3 += '...'
          break
        }
      }

      for (let c = 0; c < arr.length; c++) {
        ctx.setFontSize(26)
        let ctxwidth = ctx.measureText(str4).width
        if (ctxwidth < 440) {
          str4 += arr[c]
        } else {
          str4 += '...'
          break
        }
      }

      for (let c = 0; c < arr.length; c++) {
        ctx.setFontSize(26)
        let ctxwidth = ctx.measureText(str5).width
        if (ctxwidth < 550) {
          str5 += arr[c]
        } else {
          str5 += '...'
          break
        }
      }
      return {
        str1,
        str2,
        str3,
        str4,
        str5,
      }
    },


  }))