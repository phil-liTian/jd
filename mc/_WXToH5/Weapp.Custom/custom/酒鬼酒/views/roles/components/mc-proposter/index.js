import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    posterdata: {
      type: Object,
      default: {},
      observer: function (newValue) {
        const obj = JSON.parse(JSON.stringify(newValue))
        const bz = newValue.Imgwh / newValue.Imght
        this.setData({
          bz,
          bheight1: parseInt(596 / bz),
          bheight2: parseInt(1125 / bz),
          postdata: obj,
        })
      }, immediate: true,
    },
    isShowPoster: {
      type: Boolean,
      default: false,
      observer: function (newValue) {
        this.setData({
          isShow: newValue,
        })
        if (newValue) {
          if (newValue) {
            // 配置分享海报时不需要生成海报，只展示配置的宣传图
            if (this.data.postdata.arttit !== '分享海报') {
              if (this.data.postdata.arttit === '用户') {
                // 邀请用户弹框
                this.createBill1()
              } else {
                this.createBill()
              }
            }
          }
        }
      }, immediate: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isshowcopy: false, // 是否显示复制
    bgimg: '',
    wxqrimg: '',
    imgUrl: '',
    qrimg: '',
    knot: '',
    wimg: '',
    limg: '',
    isShow: false,
    schemaUrl: '',
    postdata: {},
    usedata: {},
    shareImg: '',
    bheight1: '',
    bheight2: '',
    bz: '',
    shareurl: '',
  },
  methods: {
    // 生成海报
    createBill() {
      if (!common.isNullOrEmpty(this.data.shareImg)) {
        return
      }
      wx.showLoading({ title: '海报生成中...', mask: true })
      this.getCanvasImg(() => {
        wx.canvasToTempFilePath({
          x: 0,
          y: 0,
          width: 596,
          height: 520,
          destWidth: 750,
          fileType: 'png',
          destHeight: 654,
          canvasId: 'mCanvas',
          success: (res) => {
            this.setData({
              shareImg: res.tempFilePath,
              isshowcopy: true,
            })
            this.handleResImg(res)

          },
          complete(res) {
            wx.hideLoading()
          },
          fail(e) {
            console.log('-------------e', e)
          },
        }, this)
      })
    },
    handleResImg(res) {
      wx.getFileSystemManager().readFile({
        filePath: res.tempFilePath,// 选择图片返回的相对路径
        encoding: 'base64', // 编码格式
        success: (res) => {
          var base64 = res.data
          common.uploadBase64(null, 'sp_mall', `data:image/jpg;base64,${base64}`, {
            successCallback: (resd) => {
              this.getBigImg({ param1: this.data.postdata.invitepic, param2: resd.fullPath })

            },
            errorCallback: function (res) {
              console.log(res)
            },
          })
        },
      })
    },
    // 获取拼接图
    getBigImg({ param1, param2 }) {
      const qrCodeWebSite = `${getApp().globalData.domain}api/dawn/puppeteer/componeimg`
      const result = `${qrCodeWebSite}?bgimgurl=${encodeURIComponent(param1)}&coverimgurl=${encodeURIComponent(param2)}`
      this.setData({
        imgUrl: result,
      })
      return result
    },

    // 用户生成海报
    createBill1() {
      if (!common.isNullOrEmpty(this.data.shareImg)) {
        return
      }
      setTimeout(() => {
        this.getCanvasImg1(() => {
          wx.showLoading({ title: '海报生成中...', mask: true })
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 596,
            height: 393,
            destWidth: 750,
            fileType: 'png',
            destHeight: 494,
            canvasId: 'mCanvas',
            success: (res) => {
              this.setData({
                shareImg: res.tempFilePath,
              })
              this.handleResImg(res)
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(e) {
              console.log('-------------e', e)
            },
          })
        })
      }, 300)
    },

    getCanvasImg1(successCallback) {
      // 二维码
      const qr1 = this.data.postdata.qrcode
      // const qr1 = this.getQrCodeUrl({ url: surl, w: 368, h: 368 })
      const qrcode = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: qr1,
          success: (res) => {
            this.setData({
              wxqrimg: res.tempFilePath,
            })
            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      // 背景图
      const imgs = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7ab5369b-7fe3-4eb1-a070-ceb2aef1de95.png',
          success: (res) => {
            this.setData({
              bgimg: res.tempFilePath,
            })
            resolve()
          },
          fail: (res) => {
            resolve(res)
          },
        })
      })

      Promise.all([qrcode, imgs])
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
      // 二维码
      let qr1 = this.data.postdata.qrcode
      const qr = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: qr1,
          success: (res) => {
            this.setData({
              qrimg: res.tempFilePath,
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
          url: this.data.postdata.upic,
          success: (res) => {
            this.setData({
              ['usedata.upic']: res.tempFilePath,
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

      Promise.all([logos, knotimg, malogo, qr])
        .then((res) => {
          this.drawImg(() => {
            successCallback()
          })
        })
        .catch((e) => {
          console.log('错误！', e)
        })
    },

    drawImg1(successCallback) {
      const ctx = wx.createCanvasContext('mCanvas', this)

      // 背景图
      ctx.drawImage(this.data.bgimg, 0, 0, 596, 393)

      // 二维码
      ctx.drawImage(this.data.wxqrimg, 400, 265, 80, 80)

      ctx.draw(false, () => {
        setTimeout(() => {
          console.log('图片画好了')
          successCallback()
        }, 100)
      })
    },

    drawImg(successCallback) {
      const ctx = wx.createCanvasContext('mCanvas', this)
      // 背景图
      // const inviteht = parseInt(660 / this.bz)
      // ctx.drawImage(this.usedata.invitepic, 0, 0, 660, inviteht)

      // 名字传入&圆角背景，背景随着文字自适应
      // 名字一行显示多出...
      let { str4 } = this.handleStr(this.data.postdata.uname, ctx)
      let v = ctx.measureText(str4).width
      let w = (v + 50) * 1.333
      if (str4.indexOf('...') != -1) {
        this.imgfillet(ctx, '', 60, 50, 570, 60, 30, '#2B2F32', '')
      } else {
        this.imgfillet(ctx, '', 60, 50, w, 60, 30, '#2B2F32', '')
      }

      ctx.setFontSize(26)
      ctx.setFillStyle('#fff')
      ctx.fillText(str4, 124, 89)

      // 画头像
      this.circleImg(ctx, this.data.usedata.upic, 40, 40, 36)

      // 标题
      ctx.setFontSize(44)
      ctx.setFillStyle('#2B2F32')
      ctx.fillText('诚邀您的加入', 40, 190, 600)

      // 祝福语换行处理
      ctx.setFontSize(28)
      ctx.setFillStyle('#2B2F32')
      let { str5 } = this.handleStr(this.data.postdata.invitetxt, ctx) // title字符串处理传入
      ctx.fillText(str5, 40, 240)

      // 我的邀请码
      ctx.setFontSize(24)
      ctx.setFillStyle('#2B2F32')
      // ctx.fillText('我的邀请码', 40, 285)

      let yqm = ctx.measureText(this.data.postdata.usercode).width * 1.75
      console.log('yqm_width', yqm)
      ctx.setFillStyle('#bfa56a')
      // ctx.fillRect(175, 280, yqm, 20)

      ctx.fillStyle = '#2B2F32'
      ctx.font = '40px DIN Alternate bold'
      // ctx.fillText(this.data.postdata.usercode, 180, 290)

      // 绘制直线
      ctx.moveTo(40, 330)
      ctx.lineTo(560, 330)
      ctx.lineWidth = 1
      ctx.strokeStyle = '#e7e8ed'
      ctx.stroke()

      // 长按
      ctx.drawImage(this.data.mallinfo, 40, 360, 295, 124)

      // 二维码
      ctx.drawImage(this.data.qrimg, 380, 360, 120, 120)

      // 蝴蝶结
      ctx.drawImage(this.data.knot, 480, 400, 128, 118)

      ctx.draw(false, () => {
        setTimeout(() => {
          console.log('图片画好了')
          successCallback()
        }, 500)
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
      if (common.isNullOrEmpty(str)) return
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
    shareImage() {
      wx.downloadFile({
        url: this.data.imgUrl,
        success: (res) => {
          wx.showShareImageMenu({
            path: res.tempFilePath,
          })
        },
        fail: (err) => {
          wx.hideLoading()
          wx.showToast({
            title: '图片保存失败',
          })
        },
      })
    },
    // 保存文件 H5中不认
    saveFile() {
      if (this.data.postdata.arttit != '分享海报') {
        wx.showLoading({ title: '海报保存中...' })
        wx.downloadFile({
          url: this.data.imgUrl, // 这里是我已经请求好的图片数据
          success: (res) => {
            wx.hideLoading()
            var tempFilePath = res.tempFilePath
            wx.saveImageToPhotosAlbum({
              // 然后调用这个方法
              filePath: tempFilePath,
              success: (res) => {
                wx.showToast({
                  title: '图片已保存',
                })
              },
            })
          },
          fail: () => {
            wx.hideLoading()
            wx.showToast({
              title: '图片保存失败',
            })
          },
        })
      } else {
        wx.showLoading({ title: '海报保存中...' })
        wx.downloadFile({
          url: this.data.postdata.invitepic, // 这里是我已经请求好的图片数据
          success: (res) => {
            wx.hideLoading()
            var tempFilePath = res.tempFilePath
            wx.saveImageToPhotosAlbum({
              // 然后调用这个方法
              filePath: tempFilePath,
              success: (res) => {
                wx.showToast({
                  title: '图片已保存',
                })
              },
            })
          },
          fail: () => {
            wx.hideLoading()
            wx.showToast({
              title: '图片保存失败',
            })
          },
        })
      }
    },

    // 判断用户是否授权"保存到相册"
    canvasT() {
      wx.getSetting({
        success(res) {
          // 没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {



            wx.authorize({
              scope: 'scope.writePhotosAlbum',

              success() {
                // 用户允许授权，保存图片到相册
                this.saveFile()
              },

              fail() {
                // 用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast('图片保存失败，请开启图片保存权限')
                ec.openSetting({
                  success() {
                    ec.authorize({
                      scope: 'scope.writePhotosAlbum',

                      success() {
                        this.saveFile()
                      },
                    })
                  },
                })
              },
            })
            // #endif
          } else {
            // 用户已授权，保存到相册
            this.saveFile()
          }
        },
      })
    },

    // 关闭弹框
    canceltap() {
      this.setData({
        isShow: false,
      })
      this.triggerEvent('close', this.data.isShow)
    },
    // 复制邀请码
    handleCopy(e) {
      const { dataset } = e.currentTarget
      wx.setClipboardData({
        data: String(dataset.copy),
        showToast: false,
        success: (res) => {
          common.showToast('复制成功')
        },
      })
    },
  },

})
