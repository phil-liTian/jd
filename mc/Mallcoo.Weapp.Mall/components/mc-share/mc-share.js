// components/mc-share/mc-share.js
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const pageViewSA = require('../../utils/statistics/pageViewSA.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //展示弹框确认是分享还是生成海报
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          isShowpop: newVal
        })
      }
    },
    //只展示海报
    isShowPosterQR: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        if (newVal) {
          this.sendposter()
        }
      }
    },
    shareData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {
        this.setData({
          viewData: newVal,
          yOffset: newVal.isSquareGoodsImg ? 304 : 0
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
    storedCardImg: '',
    bottomImg: '',
    isShowpop: false, //分享的弹框
    isshowMask: false,
    isOnlyGetImgURL: false, //只生成画好的图片地址
    yOffset: 0, //y轴偏移量 配合isSquareGoodsImg使用
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //只返回画好的图片地址用于储值卡分享时候图片
    getCanvasImgOnly() {
      let that = this;
      that.setData({
        isOnlyGetImgURL: true,
      })
      wx.showLoading({
        title: '加载中...'
      })
      that.getCanvasImgOnlyC(function () {
        wx.canvasToTempFilePath({
          x: 0,
          y: 0,
          width: 750,
          height: 600,
          destWidth: 750,
          fileType: 'jpg',
          destHeight: 600,
          canvasId: 'myCanvas',
          success(res) {
            that.setData({
              isOnlyGetImgURL: false
            })
            that.triggerEvent("shareImgeSuccess", res.tempFilePath)
          },
          complete(res) {
            wx.hideLoading()
          },
          fail(err) {
            console.log(err)
          },
        }, that)
      })
    },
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
      this.triggerEvent("closeQrSharePop");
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
      // if (this.data.imgUrl) {
      //   this.setData({
      //     isQrShow: true,
      //     isshowMask: true
      //   })
      //   return
      // }

      let that = this
      // let context = wx.createCanvasContext('myCanvas')
      wx.showLoading({
        title: '海报生成中',
      })

      Promise.all([that.getUserInfo(), that.getMallLogo()]).then(function () {

        that.getCanvasImg(function () {
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 750,
            height: 880 + that.data.yOffset,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1280 + that.data.yOffset * 1.5,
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
      let mallLogoUrl = getApp().globalData.domain + 'api/home/Mall/Get'
      common.invokeAPI(mallLogoUrl, {
        ID: getApp().globalData.mallId,
      }, {
        successCallback: function (res) {
          if (!common.isNullOrEmpty(res?.d?.Name)) {
            self.setData({
              mallTitle: res.d.Name,
            })
          }
        },
      })
    },
    //保存文件
    saveFile() {
      let that = this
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
    getCanvasImgOnlyC: function (successCallback) {
      let that = this;
      let funArray = [];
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
      funArray = [img];
      Promise.all(funArray).then(function (res) {
        that.drawImageOnly(function () {
          successCallback()
        })
      })
        .catch(function (e) {
          console.log('错误！', e)
        })
    },
    getCanvasImg: function (successCallback) {
      let that = this;
      let funArray = [];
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
          url: common.isNullOrEmpty(that.data.viewData.bImg) ? 'https://i1.mallcoo.cn/sp_mall/68s3w868-fe38-4782-bfb5-5110d62a1425.png' : that.data.viewData.bImg,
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
      // 储值卡样式图片
      let storedCardImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.isNullOrEmpty(that.data.viewData.storedCardImg) ? 'https://i1.mallcoo.cn/sp_mall/67vfx207-7ee8-4627-ae21-fb0f450cd13d.png' : that.data.viewData.storedCardImg,
          success(res) {
            console.log('储值卡图片背景', res);
            that.setData({
              storedCardImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('储值卡图片背景错误', res);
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
      funArray = [qr, img, logo, rightImg, bImg, bottomImg, storedCardImg];

      Promise.all(funArray).then(res => {
        this.drawImg(() => {
          successCallback()
        })
      })
        .catch(function (e) {
          console.log('错误！', e)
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
          case 4://储值卡海报分享
            name = that.data.viewData.otherData.name
            priceStr = ""
            hdata.img1 = "" //储值卡图片
            break;
          case 5: //活动
            name = "商场活动"
            priceStr = "报名费用"
            hdata.img1 = that.data.viewData.bImg
            break;
          case 6: //优惠
            name = "商场优惠"
            priceStr = ""
            hdata.img1 = that.data.viewData.bImg
            break;
          case 7: //勋章
            name = ""
            priceStr = ""
            hdata.img1 = ""
            break;
          case 8: //邀请有礼
            name = ''
            priceStr = ""
            hdata.img1 = that.data.viewData.bImg
            break;
          case 10: //邀请有礼企微
            name = ''
            priceStr = ""
            hdata.img1 = that.data.viewData.bImg
            break;
          case 9: //套餐礼包
            name = "套餐"
            priceStr = "套餐价"
            hdata.img1 = ""
            break;
        }

        //名称旁边的推荐语文案判断
        if (that.data.viewData.titType == 4) {
          hdata.infor = that.data.viewData.otherData.infor
        } else if (that.data.viewData.titType == 8) {
          hdata.infor = '邀您注册会员赢取超多豪礼'
        } else if (that.data.viewData.titType == 10) {
          hdata.infor = '邀您关注企微赢取超多豪礼'
        } else if (that.data.viewData.titType == 7) {
          hdata.infor = "快来领取商场勋章吧"
        } else if (that.data.viewData.titType == 9) {
          hdata.infor = "就等你了，赶快来领取超值大礼包吧"
        } else {
          hdata.infor = `就等你了，赶快来参加${name} 吧！`
        }

        hdata.priceStr = priceStr
        that.setData({
          [`viewData.bImg`]: hdata.img1
        })
      }
      return hdata
    },
    drawImageOnly(successCallback) {
      let that = this
      let ctx = wx.createCanvasContext('myCanvas', this)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 750, 420 + 180)
      that.imgfillet(ctx, that.data.goodsImg, 0, 0, 750, 420 + 180, 24) //商品图片
      ctx.setFontSize(28)
      ctx.setFillStyle('#ffffff')
      // ctx.setShadow(32 + 16, 40, 60, '#7f7f7f')
      ctx.fillText(`NO.${that.data.viewData.otherData.num}`, 32 + 16, 60, 700)
      ctx.setFontSize(42)
      ctx.setFillStyle('#ffffff')
      // ctx.setShadow(570, 373 + 160, 50, '#7f7f7f')
      ctx.font = 'normal bold 42px Arial, sans-serif'
      let priceWidth = ctx.measureText(that.data.viewData.SkuPrice)
      ctx.fillText('￥', 670 - 40 - parseInt(priceWidth.width), 373 + 160) //

      ctx.setFontSize(68)
      ctx.setFillStyle('#ffffff')
      ctx.font = 'normal bold 68px Arial, sans-serif'
      // ctx.setShadow(590, 383 + 160, 50, '#7f7f7f')
      ctx.fillText(that.data.viewData.SkuPrice, 670 - parseInt(priceWidth.width), 383 + 160, 200) //
      ctx.draw(true, function (e) {
        setTimeout(function () {
          console.log('图片画好了')
          successCallback()
        }, 500)

      })
    },
    drawImg(successCallback) {
      let that = this
      //需要填充的数据
      let _bonus = that.data.viewData.Bonus
      let _price = that.data.viewData.SkuPrice
      let _marketPrice = that.data.viewData.MarketPrice
      let _goodsName = that.data.viewData.Name
      //that.data.userNickName = '以及正常团购情况下显示问题'
      //昵称过滤掉特殊表情
      that.data.userNickName = that.data.userNickName.replace(/[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig, '')
      let _userName = that.data.userNickName.length > 7 ? that.data.userNickName.substring(0, 7) + "..." : that.data.userNickName;
      let _mallTitle = that.data.mallTitle
      let _hdata = that.handleExData()
      let ctx = wx.createCanvasContext('myCanvas', this)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 750, 1230 + this.data.yOffset)
      let difValue = 0;//第二次海报生成时候有些内容会y抽向下便宜一个差值
      if (!!this.data.imgUrl) {
        difValue = 6
      }
      that.circleImg(ctx, that.data.logoImg, 32, 24, 36) //画头像
      ctx.setFontSize(30)
      ctx.setFillStyle('#444444')
      ctx.fillText(_userName, 120, 75 - difValue, 100) //名字传入
      let w5 = ctx.measureText(_userName)
      //向你推荐一个好物
      ctx.setFontSize(24)
      ctx.setFillStyle('#666666')
      let w6 = ctx.measureText(_hdata.infor)
      that.imgfillet(ctx, '', 145 + parseInt(w5.width), 40, parseInt(w6.width) + 30, 48, 16, '#f7f7f7') //
      ctx.fillText(_hdata.infor, 160 + parseInt(w5.width), 70 - difValue)
      ctx.drawImage(that.data.bottomImg, 32, 485 + this.data.yOffset, 686, 138) //右边图片
      let goodsImgH = that.data.viewData.isSquareGoodsImg ? 686 : 382
      that.imgfillet(ctx, that.data.goodsImg, 32, 116, 686, goodsImgH, 24) //商品图片

      let marketPriceHeight = 10;
      if (parseFloat(_marketPrice) < 0 || parseFloat(_marketPrice) <= parseFloat(_price)) {
        marketPriceHeight = 23
      }
      if (!common.isNullOrEmpty(that.data.viewData.titType)) {
        if (that.data.viewData.titType != 4 && that.data.viewData.titType != 6 && that.data.viewData.titType != 7 && that.data.viewData.titType != 8 && that.data.viewData.titType != 10) {
          //团购秒杀拼团等的价格提示图标 圆角并且填充渐变色
          let width = that.data.viewData.titType == 5 ? 120 : 96
          that.imgfillet(ctx, '', 64, 473 + this.data.yOffset, width, 40, 12, '', {
            color1: '#FFE751',
            color2: '#FEC104',
            type: 'line'
          }) //
          //团购价
          ctx.setFontSize(24)
          ctx.setFillStyle('#462403')
          ctx.fillText(_hdata.priceStr, 76, 501 - difValue + this.data.yOffset)
          marketPriceHeight = 0;
          if (parseFloat(_marketPrice) < 0 || parseFloat(_marketPrice) <= parseFloat(_price)) {
            marketPriceHeight = 13
          }
        } else {//4储值卡时候需要展示会员号以及 价格

        }
      }
      if (!common.isNullOrEmpty(that.data.viewData.titType) && that.data.viewData.titType == 4) {
        let nameWidth = ctx.measureText(that.data.viewData.otherData.name)
        that.imgfillet(ctx, '', 690 - parseInt(nameWidth.width) - 60, 539 + this.data.yOffset, parseInt(nameWidth.width) + 60, 42, 8, '#ffffff')
        ctx.drawImage(that.data.storedCardImg, 690 - parseInt(nameWidth.width) - 60 + 10, 539 + 10 + this.data.yOffset, 32, 24) //储值卡图标
        ctx.setFontSize(24)
        ctx.setFillStyle('#FF7259')
        ctx.fillText(that.data.viewData.otherData.name, 690 - parseInt(nameWidth.width) - 60 + 20 + 32, 539 + 30 - difValue + this.data.yOffset, 230)
      }
      else {
        ctx.drawImage(that.data.bImg, 566, 539 - difValue + this.data.yOffset, 120, 48) //爆款图标
      }

      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 566, 648 + this.data.yOffset, 144, 144) //二维码
      //查询积分状态
      let status = that.handleTextStatus(_bonus, _price)
      let w = {}
      let w2 = {}
      let w3 = {}
      if (status == 1) {//元&积分
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        ctx.fillText(_bonus, 64, 575 + marketPriceHeight - difValue + this.data.yOffset) //积分值传入
        w = ctx.measureText(_bonus + '') //积分值传入
        ctx.setTextBaseline('bottom')
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(getApp().globalData.jifen + ' + ', 64 + w.width, 570 + marketPriceHeight - difValue + this.data.yOffset) //积分单位
        w2 = ctx.measureText(getApp().globalData.jifen + ' + ')
        ctx.setTextBaseline('bottom')
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(_price, 64 + w2.width + w.width, 575 + marketPriceHeight - difValue + this.data.yOffset) //积分单位
        w3 = ctx.measureText(_price + '')

        ctx.setTextBaseline('bottom')
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText('元', 64 + w2.width + w.width + w3.width, 570 + marketPriceHeight - difValue + this.data.yOffset) //价格单位
      } else if (status == 2) {//积分

        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        ctx.fillText(_bonus, 64, 571 + marketPriceHeight - difValue + this.data.yOffset) //积分传入
        w = ctx.measureText(_bonus + '')

        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(getApp().globalData.jifen, 64 + w.width, 565 + marketPriceHeight - difValue + this.data.yOffset) //积分单位
      } else if (status == 3) {//元
        if (!common.isNullOrEmpty(that.data.viewData.titType) && that.data.viewData.titType == 4) {

          ctx.setFontSize(56)
          ctx.setFillStyle('#ffffff')
          ctx.fillText(_price, 64, 555 + marketPriceHeight - difValue + this.data.yOffset) //价格传入
          w3 = ctx.measureText(_price + '') //价格传入
          ctx.setFontSize(28)
          ctx.setFillStyle('#ffffff')
          ctx.fillText('元', 64 + w3.width, 550 + marketPriceHeight + this.data.yOffset) //价格单位

        } else {
          (w2.width = 0), (w.width = 0)
          ctx.setFontSize(56)
          ctx.setFillStyle('#ffffff')
          ctx.fillText(_price, 64 + w2.width + w.width, 571 + marketPriceHeight - difValue + this.data.yOffset) //价格传入
          w3 = ctx.measureText(_price + '') //价格传入
          ctx.setFontSize(28)
          ctx.setFillStyle('#ffffff')
          ctx.fillText('元', 64 + w2.width + w.width + w3.width, 565 + marketPriceHeight - difValue + this.data.yOffset) //价格单位
        }
      } else if (status == 4) { // 免费（活动&优惠）
        ctx.setFontSize(35)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        let str = ''
        if (that.data.viewData.titType == 5) {
          str = '免费报名'
        } else if (that.data.viewData.titType == 7) {
          str = that.data.viewData.MedalName
        } else if (that.data.viewData.titType == 8) {
          str = '邀好友得好礼'
        } else if (that.data.viewData.titType == 10) {
          str = '关注企微得好礼'
        } else if (that.data.viewData.titType == 9) {
          str = '价格依据选择而定'
        } else {
          str = '免费领取'
        }
        ctx.fillText(str, 64, 571 + marketPriceHeight - difValue + this.data.yOffset) //积分传入      
      }

      //底部文字
      ctx.setFontSize(34)
      ctx.setFillStyle('#444444')
      let {
        str1,
        str2
      } = that.handleStr(_goodsName, ctx) //title字符串处理传入
      ctx.fillText(str1, 40, 680 + this.data.yOffset) //头部1汇入
      if (str2) {
        ctx.setFontSize(34)
        ctx.setFillStyle('#444444')
        ctx.fillText(str2, 40, 720 + this.data.yOffset)
      }
      ctx.setFontSize(28)
      ctx.setFillStyle('#999999')
      ctx.fillText('长按识别右侧小程序码', 40, 776 + this.data.yOffset)

      ctx.setTextAlign('center')
      ctx.setFontSize(28)
      ctx.setFillStyle('#F5A623')
      ctx.fillText(`· ${_mallTitle} ·`, 360, 852 + this.data.yOffset, 680)

      ctx.setTextBaseline('middle')
      ctx.setTextAlign('left')
      ctx.setFontSize(24)
      ctx.setFillStyle('#fee6b8')
      //对划线价格调整
      if (parseFloat(_marketPrice) > 0 && parseFloat(_marketPrice) > parseFloat(_price)) {
        ctx.fillText(_marketPrice + "元", 64, 591 + this.data.yOffset) //原价传入
        let w4 = ctx.measureText(_marketPrice + "元") //原价传入
        ctx.moveTo(64, 589 + this.data.yOffset)
        ctx.lineTo(64 + w4.width, 589 + this.data.yOffset)
        ctx.lineWidth = 2 //线条的宽度
        ctx.strokeStyle = '#fee6b8' //线条的颜色
        ctx.stroke()
      }
      //储值卡需要绘制卡号以及金额
      if (!common.isNullOrEmpty(that.data.viewData.titType) && that.data.viewData.titType == 4) {
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        // ctx.setShadow(32 + 16, 453, 20, '#7f7f7f')
        ctx.fillText(`NO.${that.data.viewData.otherData.num}`, 32 + 16, 116 + 40, 300)

        ctx.setFontSize(42)
        ctx.setFillStyle('#ffffff')
        // ctx.setShadow(32 + 16, 453, 20, '#7f7f7f')
        ctx.font = 'normal bold 42px Arial, sans-serif'
        let priceWidth = ctx.measureText(that.data.viewData.SkuPrice)
        ctx.fillText('￥', 690 - parseInt(priceWidth.width) - 90, 453) //

        ctx.setFontSize(68)
        ctx.setFillStyle('#ffffff')
        ctx.font = 'normal bold 68px Arial, sans-serif'
        // ctx.setShadow(32 + 16, 453, 20, '#7f7f7f')
        ctx.fillText(that.data.viewData.SkuPrice, 690 - parseInt(priceWidth.width) - 50, 453, 200) //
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
      return 4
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
    handleStr(str, ctx) {
      let arr = str.split('');
      let arr2 = []
      let str1 = ''
      let str2 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 428) {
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
      let url = getApp().globalData.domain + 'api/user/user/GetUserAndMallCard'
      let data = {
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