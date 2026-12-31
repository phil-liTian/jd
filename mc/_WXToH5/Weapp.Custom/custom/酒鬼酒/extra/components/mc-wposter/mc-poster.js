// components/mc-share/mc-share.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const pageViewSA = require('../../../utils/statistics/pageViewSA.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: true,

      observer: function (newVal) {
        this.setData({
          isShowpop: newVal,
          imgUrl: '',
        })
      },
    },

    shareData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {
        this.setData({
          viewData: newVal,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    // 是否显示海报弹框
    isShowpop: false,
    isOnlyGetImgURL: false, // 只生成画好的图片地址
    // 海报数据
    viewData: Object,

    miniQrcode: '',
    imgUrl: '',

    // 头像
    userAvatar: '',
    // 昵称
    userNickName: '',
    // 背景图
    bgimg: '',
    // 头像
    logoImg: '',
    // 邀请标语
    invitebg: '',
    // 二维码
    qrimg: '',

    // 分享图片
    sharesImg: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 关闭弹框
    closepal: function () {
      this.setData({
        isShowpop: false,
        isShow: false,
      })
    },

    // 用户授权保存到相册
    canvasT () {
      let that = this
      // 判断用户是否授权"保存到相册"
      wx.getSetting({
        success (res) {
          // 没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success () {
                // 用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail () {
                // 用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success () {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success () {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            // 用户已授权，保存到相册
            that.saveFile()
          }
        },
      })
    },

    // 生成海报
    createBill () {
      let that = this
      wx.showLoading({
        title: '海报生成中',
      })

      that.getCanvasImg(function () {
        wx.canvasToTempFilePath(
          {
            x: 0,
            y: 0,
            width: 590,
            height: 984,
            destWidth: 1125,
            destHeight: 1876,
            fileType: 'png',
            canvasId: 'myCanvas',
            success (res) {
              that.setData({
                imgUrl: res.tempFilePath,
              })
            },
            complete (res) {
              wx.hideLoading()
            },
            fail (err) {
              console.log(err)
            },
          },
          that
        )
      })
    },

    // 保存文件
    saveFile () {
      let that = this
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail (err) {
          console.log(err)
        },
        success (res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function (data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function (err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success (settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                    } else {
                      console.log('获取权限失败，给出不给权限就无法正常使用的提示')
                    }
                  },
                })
              }
            },
            complete (res) {
              console.log(res)
            },
          })
        },
      })
    },

    canvasIdErrorCallback: function (e) {
      console.error(e.detail.errMsg)
    },

    getCanvasImg: function (successCallback) {
      let that = this
      let funArray = []
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件

      // 二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.viewData.miniQrcode,
          success (res) {
            console.log('二维码', res)
            that.setData(
              {
                qrimg: res.tempFilePath,
              },
              () => {
                resolve()
              }
            )
          },
        })
      }).catch(err => {
        console.log('二维码错误', res)
        console.log(err)
      })

      // 背景图片
      let img = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7795h9e6-d0fa-465c-bb05-cacdd1db544f.jpg',
          success (res) {
            that.setData(
              {
                bgimg: res.tempFilePath,
              },
              () => {
                resolve()
              }
            )
            console.log('bgimg', res.tempFilePath)
          },
        })
      }).catch(err => {
        console.log(err)
      })

      // 头像
      let lgimg = common.formatImgUrl(that.data.viewData.zjrAvater, 80, 80)
      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: lgimg.replace('http://thirdwx.qlogo.cn', 'https://wx.qlogo.cn'),
          success (res) {
            that.setData(
              {
                logoImg: res.tempFilePath,
              },
              () => {
                resolve()
              }
            )
          },
          fail (res) {
            wx.downloadFile({
              url: 'https://i1.mallcoo.cn/sp_mall/7f98n4d7-e479-40b4-a9e9-7e4ccda2bcab.png',
              success (res) {
                that.setData(
                  {
                    logoImg: res.tempFilePath,
                  },
                  () => {
                    resolve()
                  }
                )
              },
            })
          },
        })
      }).catch(err => {
        console.log(err)
      })

      // 邀请标语
      let inviteBg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7491hd94-cc82-4e1a-bb20-8800b70fa50b.png',
          success (res) {
            that.setData(
              {
                invitebg: res.tempFilePath,
              },
              () => {
                resolve()
              }
            )
          },
        })
      }).catch(err => {
        console.log(err)
      })

      funArray = [img, logo, inviteBg, qr]

      Promise.all(funArray)
        .then(res => {
          that.drawImg(() => {
            successCallback()
          })
        })
        .catch(function (e) {
          console.log('错误！', e)
        })
    },

    // 只返回画好的图片地址用于储值卡分享时候图片
    getCanvasImgOnly (status) {
      let that = this
      that.setData({
        isOnlyGetImgURL: true,
      })
      that.getCanvasImgOnlyC(function () {
        wx.canvasToTempFilePath(
          {
            x: 0,
            y: 0,
            width: 422,
            height: 337,
            destWidth: 844,
            fileType: 'jpg',
            destHeight: 674,
            canvasId: 'myCanvas',
            success (res) {
              that.setData({
                isOnlyGetImgURL: false,
              })
              that.triggerEvent('shareImgeSuccess', res.tempFilePath)
            },
            complete (res) {
              wx.hideLoading()
            },
            fail (err) {
              console.log(err)
            },
          },
          that
        )
      })
    },

    getCanvasImgOnlyC: function (successCallback) {
      let that = this

      let funArray = []
      // 分享图片
      let img = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7498nf3d-486a-4f8c-84b5-17f3cca62b02.jpg',
          success (res) {
            console.log('分享图片', res)
            that.setData(
              {
                sharesImg: res.tempFilePath,
              },
              () => {
                resolve()
              }
            )
          },
          fail (res) {
          },
        })
      }).catch(err => {
        console.log('分享图片错误', res)
        console.log(err)
      })
      funArray = [img]
      Promise.all(funArray)
        .then(function (res) {
          that.drawImageOnly(function () {
            successCallback()
          })
        })
        .catch(function (e) {
          console.log('错误！', e)
        })
    },

    drawImg (successCallback) {
      let that = this
      // 需要填充的数据
      let ctx = wx.createCanvasContext('myCanvas', that)
      // 背景图
      ctx.drawImage(that.data.bgimg, 0, 0, 596, 984)

      // 画头像
      that.circleImg(ctx, that.data.logoImg, 48, 184, 28)

      // 昵称
      ctx.setFontSize(22)
      ctx.setFillStyle('#927E65')
      that.data.viewData.zjrName = that.data.viewData.zjrName.replace(
        /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/gi,
        ''
      )
      let _userName = that.data.viewData.zjrName.length > 4 ? `${that.data.viewData.zjrName.substring(0, 4)}...` : that.data.viewData.zjrName
      ctx.fillText(_userName, 120, 218)

      // 邀请标语
      ctx.drawImage(that.data.invitebg, 225, 192, 183, 36)

      // 邀请语
      ctx.setFontSize(24)
      ctx.setFillStyle('#FEF5E4')
      ctx.fillText('好酒友许久未见', 205, 330)
      ctx.fillText(that.data.viewData.inviteword, 90, 370)
      ctx.fillText('点亮酒杯，一起约起来', 170, 410)
      ctx.fillText('共同分享酒鬼私定好酒', 170, 450)

      // 二维码
      that.circleImg(ctx, that.data.qrimg, 35, 850, 48)

      ctx.draw(false, () => {
        setTimeout(() => {
          console.log('图片画好了')
          successCallback()
        }, 100)
      })
    },

    drawImageOnly (successCallback) {
      let that = this
      let ctx = wx.createCanvasContext('myCanvas', this)

      ctx.drawImage(that.data.sharesImg, 0, 0, 422, 337)

      ctx.setFontSize(20)
      ctx.setFillStyle('#19110B')

      let { str1, str2, str3 } = that.handleshare(that.data.viewData.shareword, ctx)
      // 文字处理
      ctx.fillText(str1, 30, 63)
      ctx.fillText(str2, 30, 93)
      ctx.fillText(str3, 30, 123)

      ctx.draw(false, function (e) {
        setTimeout(function () {
          console.log('分享图片画好了')
          successCallback()
        }, 500)
      })
    },

    /* 绘制圆角图片 gradient{color1,color2,type} */
    imgfillet (ctx, img, left, top, width, height, fillet, fillcolor, gradient) {
      // ctx   图片  起始点X Y   图片宽  高   适配单位  圆角半径 填充颜色 渐变（颜色 类型）
      let self = this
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
    circleImg (ctx, img, x, y, r) {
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
    handleStr (str, ctx) {
      let arr = str.split('')
      let arr2 = []
      let arr3 = []
      let str1 = ''
      let str2 = ''
      let str3 = ''
      let str4 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 460) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 460) {
          str2 += arr2[a]
        } else {
          arr3 = arr2.slice(a)
          break
        }
      }
      for (let b = 0; b < arr3.length; b++) {
        if (ctx.measureText(str3).width < 460) {
          str3 += arr3[b]
        } else {
          str3 += '...'
          break
        }
      }

      for (let c = 0; c < arr.length; c++) {
        ctx.setFontSize(26)
        let ctxwidth = ctx.measureText(str4).width
        if (ctxwidth < 340) {
          str4 += arr[c]
        } else {
          str4 += '...'
          break
        }
      }
      return {
        str1,
        str2,
        str3,
        str4,
      }
    },
    // 文字换行
    handleshare (str, ctx) {
      let arr = str.split('')
      let arr2 = []
      let arr3 = []
      let str1 = ''
      let str2 = ''
      let str3 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 345) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 360) {
          str2 += arr2[a]
        } else {
          arr3 = arr2.slice(a)
          break
        }
      }
      for (let b = 0; b < arr3.length; b++) {
        if (ctx.measureText(str3).width < 360) {
          str3 += arr3[b]
        } else {
          arr3 = arr3.slice(b)
          break
        }
      }
      return {
        str1,
        str2,
        str3,
      }
    },
  },
})
