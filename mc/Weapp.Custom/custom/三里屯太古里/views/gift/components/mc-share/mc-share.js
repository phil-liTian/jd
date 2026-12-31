// components/mc-share/mc-share.js
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          isShowpop: newVal
        })
      }
    },
    shareData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {
        this.setData({
          viewData: newVal
        })
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    viewData: Object, //包含了商品的信息 以及 商品id
    miniQrcode: '',
    imgUrl: '',
    isQrShow: false,
    userAvatar: '',
    userNickName: '',
    mallLogo: '',
    mallTitle: '猫酷商场',
    goodsImg: '',
    qrImg: '',
    logoImg: '',
    rightImg: '',
    bImg: '',
    bottomImg: '',
    isShowpop: false, //分享的弹框
    isshowMask: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //生成海报
    sendposter: function () {
      this.createBill();
      this.setData({
        isShowpop: false,
        isshowMask: true
      })
      this.triggerEvent("closeCB");
    },
    closeQrSharePop: function () {
      this.setData({
        isQrShow: false,
        isshowMask: false
      })
    },
    closepal: function () {
      this.setData({
        isShowpop: false,
      })
      this.triggerEvent("closeCB");
    },
    //分享给好友
    share: function () {
      this.triggerEvent('sharefunct')

    },
    canvasT() {
      var that = this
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
                common.showToast("图片保存失败，请开启图片保存权限")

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
      //that.saveFile()
    },
    //生成海报
    createBill() {
      if (this.data.imgUrl) {
        this.setData({
          isQrShow: true,
          isshowMask: true
        })
        return
      }

      var that = this
      // var context = wx.createCanvasContext('myCanvas')
      wx.showLoading({
        title: '海报生成中',
      })
      Promise.all([that.getUserInfo(), that.getMallLogo()]).then(function () {
        that.getCanvasImg(function () {
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 750,
            height: 880,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1280,
            canvasId: 'myCanvas',
            success(res) {
              that.setData({
                imgUrl: res.tempFilePath,
                isQrShow: true,
                isShowpop: false,
                isshowMask: true
              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log(err)
            },
          }, that)
        })
      })
    },
    //得到商场logo
    getMallLogo: function (callback) {
      let self = this
      var mallLogoUrl = getApp().globalData.domain + 'api/home/Mall/Get'
      common.invokeAPI(mallLogoUrl, {
        ID: getApp().globalData.mallId,
      }, {
        successCallback: function (res) {
          var pageData = ''
          if (res != null && res.d != null && res.d.Logo) {
            var logo = common.formatImgUrl(res.d.Logo, 80, 80)
            let title = res.d.Name;
            if (!common.isNullOrEmpty(title)) {
              self.setData({
                mallTitle: title,
              })
            } 
          } 
        },
      })
    },
    //保存文件
    saveFile() {
      var that = this
      // console.log(that.data.imgUrl);
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail(err) {
          console.log(err)
        },
        success(res) {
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
                common.showToast("图片保存失败，请开启图片保存权限")

                wx.openSetting({
                  success(settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log(
                        '获取权限成功，给出再次点击图片保存到相册的提示。'
                      )
                    } else {
                      console.log(
                        '获取权限失败，给出不给权限就无法正常使用的提示'
                      )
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
    canvasIdErrorCallback: function (e) {
      console.error(e.detail.errMsg)
    },
    getCanvasImg: function (successCallback) {
      var that = this
      // let tuanDetail = this.data.orderData.Order;
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件

      //二维码
      let qr = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.viewData.miniQrcode,
          success(res) {
            console.log('二维码', res);
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('二维码错误', res);
        console.log(err)
      })
      //商品图片
      let img = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.viewData.goodsImg,
          success(res) {
            console.log('商品图片', res);
            that.setData({
              goodsImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('商品图片错误', res);
        console.log(err)
      })
      //头像
      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.formatImgUrl(that.data.userAvatar, 80, 80),
          success(res) {
            console.log('头像', res);
            that.setData({
              logoImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('头像错误', res);
        console.log(err)
      })

      //价格背景
      let rightImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//6bifu662-6f9e-447e-b85c-2d041da626e6.png',
          success(res) {
            console.log('价格背景', res);
            that.setData({
              rightImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('价格背景错误', res);
        console.log(err)
      })
      //爆款图片背景
      let bImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.isNullOrEmpty(that.data.viewData.bImg) ?'https://i1.mallcoo.cn/sp_mall/68s3w868-fe38-4782-bfb5-5110d62a1425.png': that.data.viewData.bImg,
          success(res) {
            console.log('爆款图片背景', res);
            that.setData({
              bImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('爆款图片背景错误', res);
        console.log(err)
      })
      //底部图片
      let bottomImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/64s6wa4b-aea6-42ba-85b0-918df914a0cd.png',
          success(res) {
            console.log('底部图片背景', res);
            that.setData({
              bottomImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('底部图片背景错误', res);
        console.log(err)
      })
      Promise.all([qr, img, logo, rightImg, bImg, bottomImg]).then(function (res) {
          that.drawImg(function () {
            successCallback()
          })
        })
        .catch(function (e) {
          console.log('错误！')
        })
    },
    //处理 团购里面的 秒杀 拼团 以及正常团购 情况下显示问题
    handleExData() {
      let that = this;
      let hdata = {};
      if (common.isNullOrEmpty(that.data.viewData.titType)) {
        hdata.infor = "向您推荐了一个好物"
      } else {
        let name = '';
        let priceStr = '';
        switch (that.data.viewData.titType) {
          case 1:
            name = "团购"
            priceStr = "团购价"
            hdata.img1 = "" //团购价图片
            break;
          case 2:
            name = "拼团"
            priceStr = "拼团价"
            hdata.img1 = "" //拼团价图片
            break;
          case 3:
            name = "秒杀"
            priceStr = "秒杀价"
            hdata.img1 = "" //秒杀价图片
            break;
        }
        hdata.infor = `就等你了，赶快来参加${name}吧！`
        hdata.priceStr = priceStr
        that.setData({
          [`viewData.bImg`]: hdata.img1
        })
      }
      return hdata
    },
    drawImg(successCallback) {
      var that = this
      //需要填充的数据
      var _bonus = that.data.viewData.Bonus
      var _price = that.data.viewData.SkuPrice
      var _marketPrice = that.data.viewData.MarketPrice
      var _goodsName = that.data.viewData.Name
      //that.data.userNickName = '以及正常团购情况下显示问题'
      var _userName =  that.data.userNickName.length > 7 ? that.data.userNickName.substring(0, 7) + "..." : that.data.userNickName;
      var _mallTitle = that.data.mallTitle
      var _hdata = that.handleExData()
      var ctx = wx.createCanvasContext('myCanvas', this)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 750, 1230)

      that.circleImg(ctx, that.data.logoImg, 32, 24, 36) //画头像
      ctx.setFontSize(30)
      ctx.setFillStyle('#444444')
      ctx.fillText(_userName, 120, 75, 300) //名字传入
      let w5 = ctx.measureText(_userName)
      //向你推荐一个好物
      ctx.setFontSize(24)
      ctx.setFillStyle('#666666')
      let w6 = ctx.measureText(_hdata.infor)
      that.imgfillet(ctx, '', 145 + w5.width, 40, w6.width + 30, 48, 16, '#f7f7f7') //
      ctx.fillText(_hdata.infor, 160 + w5.width, 75)
      ctx.drawImage(that.data.bottomImg, 32, 485, 686, 138) //右边图片
      that.imgfillet(ctx, that.data.goodsImg, 32, 116, 686, 382, 24) //商品图片
      var marketPriceHeight = 10;
      if (_marketPrice < 0 || _marketPrice <= _price) {
        marketPriceHeight = 23
      }
      if (!common.isNullOrEmpty(that.data.viewData.titType)) {
        //团购秒杀拼团等的价格提示图标 圆角并且填充渐变色
        that.imgfillet(ctx, '', 64, 473, 96, 40, 12, '', {
          color1: '#FFE751',
          color2: '#FEC104',
          type: 'line'
        }) //
        //团购价
        ctx.setFontSize(24)
        ctx.setFillStyle('#462403')
        ctx.fillText(_hdata.priceStr, 76, 501)
        marketPriceHeight = 0;
        if (_marketPrice < 0 || _marketPrice <= _price) {
          marketPriceHeight = 13
        }
      }
      ctx.drawImage(that.data.bImg, 566, 539, 120, 48) //爆款图标
      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 566, 648, 144, 144) //二维码
      //查询积分状态
      let status = that.handleTextStatus(_bonus, _price)
      var w = {}
      var w2 = {}
      var w3 = {}
     
      if (status == 1) {
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        ctx.fillText(_bonus, 64, 575 + marketPriceHeight) //积分值传入
        w = ctx.measureText(_bonus + '') //积分值传入
        ctx.setTextBaseline('bottom')
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(getApp().globalData.jifen + ' + ', 64 + w.width, 570 + marketPriceHeight) //积分单位
        w2 = ctx.measureText(getApp().globalData.jifen + ' + ')
        ctx.setTextBaseline('bottom')
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(_price, 64 + w2.width + w.width, 575 + marketPriceHeight) //积分单位
        w3 = ctx.measureText(_price + '')

        ctx.setTextBaseline('bottom')
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText('元', 64 + w2.width + w.width + w3.width, 570 + marketPriceHeight) //价格单位
      } else if (status == 2) {
       
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        ctx.fillText(_bonus, 64, 571 + marketPriceHeight) //积分传入
        w = ctx.measureText(_bonus + '')

        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(getApp().globalData.jifen, 64 + w.width, 565 + marketPriceHeight) //积分单位
      } else if (status == 3) {
        (w2.width = 0), (w.width = 0)
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(_price, 64 + w2.width + w.width, 571 + marketPriceHeight) //价格传入
        w3 = ctx.measureText(_price + '') //价格传入
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText('元', 64 + w2.width + w.width + w3.width, 565 + marketPriceHeight) //价格单位
      }

      //底部文字
      ctx.setFontSize(34)
      ctx.setFillStyle('#444444')
      var {
        str1,
        str2
      } = that.handleStr(_goodsName, ctx) //title字符串处理传入
      ctx.fillText(str1, 40, 680) //头部1汇入
      if (str2) {
        ctx.setFontSize(34)
        ctx.setFillStyle('#444444')
        ctx.fillText(str2, 40, 720)
      }
      ctx.setFontSize(28)
      ctx.setFillStyle('#999999')
      ctx.fillText('长按识别右侧小程序码', 40, 776)

      ctx.setTextAlign('center')
      ctx.setFontSize(28)
      ctx.setFillStyle('#F5A623')
      ctx.fillText(`· ${_mallTitle} ·`, 360, 852,680)

      ctx.setTextBaseline('middle')
      ctx.setTextAlign('left')
      ctx.setFontSize(24)
      ctx.setFillStyle('#fee6b8')
      //对划线价格调整
      if (_marketPrice > 0 && _marketPrice > _price) {
        ctx.fillText(_marketPrice + "元", 64, 591) //原价传入
        let w4 = ctx.measureText(_marketPrice + "元") //原价传入
        ctx.moveTo(64, 589)
        ctx.lineTo(64 + w4.width, 589)
        ctx.lineWidth = 2 //线条的宽度
        ctx.strokeStyle = '#fee6b8' //线条的颜色
        ctx.stroke()
      }
      ctx.draw(true, function (e) {

        setTimeout(function () {
          console.log('图片画好了')
          successCallback()
        }, 500)

      })
    },
    //处理积分状态
    handleTextStatus(point, price) {
      if (point && price) {
        return 1
      }
      if (point) {
        return 2
      }
      if (price) {
        return 3
      }
    },
    getRatio() {
      let w = 0;
      wx.getSystemInfo({
        success: function (res) {
          w = res.windowWidth / 375; //按照750的屏宽
        },
      })
      return w
    },
    /* 绘制圆角图片 gradient{color1,color2,type}*/
    imgfillet(ctx, img, left, top, width, height, fillet, fillcolor, gradient) {
      //     ctx   图片  起始点X Y   图片宽  高   适配单位  圆角半径 填充颜色 渐变（颜色 类型） 
      let self = this;
      ctx.beginPath();
      ctx.save();
      let w = 1;// self.getRatio()
      left = left * w;
      top = top * w;
      width = width * w;
      height = height * w;
      fillet = fillet * w;
      ctx.setLineWidth(1);
      ctx.setStrokeStyle('#ffffff');
      ctx.moveTo(left + fillet, top); // 创建开始点
      ctx.lineTo(left + width - fillet, top); // 创建水平线
      ctx.arcTo(left + width, top, left + width, top + fillet, fillet); // 创建弧
      ctx.lineTo(left + width, top + height - fillet); // 创建垂直线
      ctx.arcTo(left + width, top + height, left + width - fillet, top + height, fillet); // 创建弧
      ctx.lineTo(left + fillet, top + height); // 创建水平线
      ctx.arcTo(left, top + height, left, top + height - fillet, fillet); // 创建弧
      ctx.lineTo(left, top + fillet); // 创建垂直线
      ctx.arcTo(left, top, left + fillet, top, fillet); // 创建弧

      ctx.stroke();
      ctx.clip();
      if (!common.isNullOrEmpty(img)) {
        ctx.drawImage(img, left, top, width, height);
      }
      if (!common.isNullOrEmpty(fillcolor)) {
        ctx.setFillStyle(fillcolor)
        ctx.fillRect(left, top, width, height)
      }
      if (!common.isNullOrEmpty(gradient)) {
        let type = gradient.type;
        let grd = '';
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
      ctx.restore();
      ctx.closePath();
    },
    circleImg(ctx, img, x, y, r) {
      var d = 2 * r
      var cx = x + r
      var cy = y + r
      ctx.save()
      ctx.beginPath()
      ctx.arc(cx, cy, r, 0, 2 * Math.PI)
      ctx.clip()
      ctx.drawImage(img, x, y, d, d)
      ctx.restore()
    },
    handleStr(str, ctx) {
      var arr = str.split('');
      var arr2 = []
      var str1 = ''
      var str2 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width <  428 ) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break;
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 390) {
          str2 += arr2[a]
        } else {
          str2 += '...'
          break;
        }
      }
      return {
        str1,
        str2
      }
     
    },
    //获取登录人信息
    getUserInfo: function () {
      let self = this
      var url = getApp().globalData.domain + 'api/user/user/GetUserAndMallCard'
      var data = {
        MallId: getApp().globalData.mallId,
      }
      return new Promise(function (resolve, reject) {
        if (!common.isLogin()) {
          self.setData({
            userAvatar: getApp().globalData.defaultImgUrl,
            userNickName: '',
          })
          resolve()
          return
        }
        common.invokeAPI(url, data, {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              self.setData({
                userAvatar: res.d.Avatar,
                userNickName: res.d.NickName,
              })
            }
            resolve()
          },
        })
      })
    },
  },
  lifetimes: {
    ready() {
      this.setData({
        jifen: getApp().globalData.jifen
      });
    },
  },
})