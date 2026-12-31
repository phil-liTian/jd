// components/mc-share/mc-share.js
const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: true,

      observer: function(newVal) {
        this.setData({
          isShowpop: newVal,
          imgUrl: '',
        })
      },
    },

    shareData: {
      type: Object,
      value: {},
      observer: function(newVal, oldVal) {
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
    //是否显示海报弹框
    isShowpop: false,
    //海报数据
    viewData: Object,

    miniQrcode: '',
    imgUrl: '',

    userAvatar: '',
    userNickName: '',

    //酒图片
    wineImg: '',
    //头像
    logoImg: '',
    //商场logo
    malllogo: '',
    //蝴蝶结
    bowknot: '',
    //二维码
    qrImg: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //关闭弹框
    closepal: function() {
      this.setData({
        isShowpop: false,
        isShow: false,
      })
    },

    //用户授权保存到相册
    canvasT() {
      let that = this
      //判断用户是否授权"保存到相册"
      wx.getSetting({
        success(res) {
          //没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //用户允许授权，保存图片到相册
                that.saveFile()
              },
              fail() {
                //用户点击拒绝授权，跳转到设置页，引导用户授权
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success() {
                    wx.authorize({
                      scope: 'scope.writePhotosAlbum',
                      success() {
                        that.saveFile()
                      },
                    })
                  },
                })
              },
            })
          } else {
            //用户已授权，保存到相册
            that.saveFile()
          }
        },
      })
    },

    //生成海报
    createBill() {
      let that = this
      wx.showLoading({
        title: '海报生成中',
      })

      Promise.all([that.getUserInfo()]).then(function() {
        that.getCanvasImg(function() {
          wx.canvasToTempFilePath(
            {
              x: 0,
              y: 0,
              width: 700,
              height: 1200,
              destWidth: 1312,
              destHeight: 2250,
              fileType: 'png',
              canvasId: 'myCanvas',
              success(res) {
                that.setData({
                  imgUrl: res.tempFilePath,
                })
              },
              complete(res) {
                wx.hideLoading()
              },
              fail(err) {
                console.log(err)
              },
            },
            that,
          )
        })
      })
    },

    //保存文件
    saveFile() {
      let that = this
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail(err) {
          console.log(err)
        },
        success(res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function(data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function(err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success(settingdata) {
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
            complete(res) {
              console.log(res)
            },
          })
        },
      })
    },

    canvasIdErrorCallback: function(e) {
      console.error(e.detail.errMsg)
    },

    getCanvasImg: function(successCallback) {
      let that = this
      let funArray = []
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件

      //二维码
      let qr = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: that.data.viewData.miniQrcode,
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

      //商品图片
      let wpic = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: that.data.viewData.wineImg,
          success(res) {
            that.setData({
              wineImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      //头像
      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.formatImgUrl(that.data.userAvatar, 80, 80),
          success(res) {
            that.setData({
              logoImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      //商场logo
      let mlogo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.formatImgUrl(that.data.viewData.malllogo, 107, 48),
          success(res) {
            that.setData({
              malllogo: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      //蝴蝶结
      let bowpic = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.formatImgUrl(that.data.viewData.bowknot, 118, 120),
          success(res) {
            that.setData({
              bowknot: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      funArray = [wpic, logo, mlogo, bowpic, qr]

      Promise.all(funArray)
        .then(res => {
          that.drawImg(() => {
            successCallback()
          })
        })
        .catch(function(e) {
          console.log('错误！', e)
        })
    },

    drawImg(successCallback) {
      let that = this
      //需要填充的数据
      let ctx = wx.createCanvasContext('myCanvas', that)

      //酒背景渐变
      var my_gradient = ctx.createLinearGradient(0, 0, 0, 600)
      my_gradient.addColorStop(0, '#F8F1E9')
      my_gradient.addColorStop(0.5, '#F8F1E9')
      my_gradient.addColorStop(0.8, '#F5F7F2')
      my_gradient.addColorStop(1, '#fff')
      ctx.fillStyle = my_gradient
      ctx.fillRect(0, 0, 700, 600)
      //酒图片
      ctx.drawImage(that.data.wineImg, 50, 0, 600, 600)

      //名字传入&圆角背景，背景随着文字自适应
      //名字一行显示多出...
      //在计算字符串长度时字号要写在前面才能准确计算字符串的长度！！
      ctx.setFontSize(26)
      let { str7 } = that.handleStr(that.data.userNickName, ctx) //title字符串处理传入
      let v = ctx.measureText(str7).width
      console.log('-------v', v)
      let w = v + 80
      if (str7.indexOf('...') != -1) {
        that.imgfillet(ctx, '', 60, 600, 600, 60, 30, '#2B2F32')
      } else {
        that.imgfillet(ctx, '', 60, 600, w, 60, 30, '#2B2F32')
      }
      ctx.setFillStyle('#fff')
      ctx.fillText(str7, 124, 639)

      //画头像
      that.circleImg(ctx, that.data.logoImg, 40, 590, 36)

      //标题
      ctx.setFontSize(44)
      ctx.setFillStyle('#2B2F32')
      let { str8, str9 } = that.handleStr(that.data.viewData.wtit, ctx)
      ctx.fillText(str8, 40, 730)
      if (str9) {
        //大标题有两行时
        ctx.fillText(str9, 40, 780)

        //祝福语换行处理
        ctx.setFontSize(24)
        ctx.setFillStyle('#2B2F32')
        let { str1, str2, str3, str4, str5, str6 } = that.handleStr(that.data.viewData.wstit, ctx)
        ctx.fillText(str1, 40, 830)
        if (str2) {
          ctx.fillText(str2, 40, 865)
        }
        if (str3) {
          ctx.fillText(str3, 40, 900)
        }
        if (str4) {
          ctx.fillText(str4, 40, 935)
        }
        if (str5) {
          ctx.fillText(str5, 40, 970)
        }
        if (str6) {
          ctx.fillText(str6, 40, 1005)
        }
      } else {
        //大标题只有一行时
        //祝福语换行处理
        ctx.setFontSize(24)
        ctx.setFillStyle('#2B2F32')
        let { str1, str2, str3, str4, str5, str6 } = that.handleStr(that.data.viewData.wstit, ctx)
        ctx.fillText(str1, 40, 780)
        if (str2) {
          ctx.fillText(str2, 40, 815)
        }
        if (str3) {
          ctx.fillText(str3, 40, 850)
        }
        if (str4) {
          ctx.fillText(str4, 40, 885)
        }
        if (str5) {
          ctx.fillText(str5, 40, 920)
        }
        if (str6) {
          ctx.fillText(str6, 40, 955)
        }
      }

      //绘制直线
      ctx.moveTo(40, 1000)
      ctx.lineTo(660, 1000)
      ctx.lineWidth = 1
      ctx.strokeStyle = '#e7e8ed'
      ctx.stroke()

      //商场logo
      ctx.drawImage(that.data.malllogo, 40, 1045, 107, 48)

      //长按
      ctx.setFontSize(22)
      ctx.setFillStyle('#8f8f8f')
      ctx.fillText('长按识别右侧小程序码', 45, 1130)

      //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 500, 1035, 120, 120) //二维码

      //蝴蝶结
      ctx.drawImage(that.data.bowknot, 592, 1090, 108, 110)

      ctx.draw(false, function(e) {
        setTimeout(function() {
          console.log('图片画好了')
          successCallback()
        }, 500)
      })
    },

    /* 绘制圆角图片 gradient{color1,color2,type}*/
    imgfillet(ctx, img, left, top, width, height, fillet, fillcolor, gradient) {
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
          //圆心x 75 圆心y坐标 50 圆心半径
          grd = ctx.createCircularGradient(75, 50, 50)
        } else if (type == 'line') {
          //起始点x 0 起点y 0 终点x 终点y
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

    //头像处理为圆角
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

    //文字换行
    handleStr(str, ctx) {
      let arr = str.split('')
      let arr2 = []
      let arr3 = []
      let arr4 = []
      let arr5 = []
      let arr6 = []
      let arr7 = []
      let arr8 = []
      let str1 = ''
      let str2 = ''
      let str3 = ''
      let str4 = ''
      let str5 = ''
      let str6 = ''
      let str7 = ''
      let str8 = ''
      let str9 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 600) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 600) {
          str2 += arr2[a]
        } else {
          arr3 = arr2.slice(a)
          break
        }
      }
      for (let b = 0; b < arr3.length; b++) {
        if (ctx.measureText(str3).width < 600) {
          str3 += arr3[b]
        } else {
          arr4 = arr3.slice(b)
          break
        }
      }
      for (let c = 0; c < arr4.length; c++) {
        if (ctx.measureText(str4).width < 600) {
          str4 += arr4[c]
        } else {
          arr5 = arr4.slice(c)
          break
        }
      }
      for (let d = 0; d < arr5.length; d++) {
        if (ctx.measureText(str5).width < 600) {
          str5 += arr5[d]
        } else {
          arr6 = arr5.slice(d)
          break
        }
      }
      for (let e = 0; e < arr6.length; e++) {
        if (ctx.measureText(str6).width < 600) {
          str6 += arr6[e]
        } else {
          // str6 += '...'
          // break
        }
      }

      //姓名
      for (let f = 0; f < arr.length; f++) {
        let ctxwidth = ctx.measureText(str7).width
        if (ctxwidth < 500) {
          str7 += arr[f]
        } else {
          str7 += '...'
          break
        }
      }

      //标题
      for (let g = 0; g < arr.length; g++) {
        // ctx.setFontSize(44)
        if (ctx.measureText(str8).width < 570) {
          str8 += arr[g]
        } else {
          arr7 = arr.slice(g)
          break
        }
      }
      for (let h = 0; h < arr7.length; h++) {
        if (ctx.measureText(str9).width < 570) {
          str9 += arr7[h]
        } else {
          arr8 = arr7.slice(h)
          break
        }
      }
      return {
        str1,
        str2,
        str3,
        str4,
        str5,
        str6,
        str7,
        str8,
        str9,
      }
    },

    //获取登录人信息
    getUserInfo: function() {
      let self = this
      let url = getApp().globalData.domain + 'api/user/user/GetUserAndMallCard'
      let data = {
        MallId: getApp().globalData.mallId,
      }
      return new Promise(function(resolve, reject) {
        if (!common.isLogin()) {
          self.setData({
            userAvatar: getApp().globalData.defaultImgUrl,
            userNickName: '',
          })
          resolve()
          return
        }
        common.invokeAPI(url, data, {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              self.setData({
                userAvatar: res.d.Avatar ? res.d.Avatar : 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png',
                userNickName: res.d.NickName,
              })
            }
            resolve()
          },
        })
      })
    },
  },
})
