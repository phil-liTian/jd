// components/mc-postershow/mc-postershow.js
const app = getApp()
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
        // 接口数据
    // postershow:{
    //   type:Boolean,
    //   value:false,
    //   observer: function(val) {
    //     this.setData({
    //       isQrShow:val
    //     })
    //   }
    // },
    posterdata:{
      type:Object,
      value:0,
      observer: function(val,oldval) {
        this.setData({
          viewData:val
        })
      }
    }

  },

  /**
   * 组件的初始数据
   */
  data: {
    viewData:Object,//包含了商品的信息 以及 商品id
    miniQrcode:'',
    imgUrl:'',
    isQrShow:false,
    userAvatar:'',
    userNickName:'',
    mallLogo:'',
    mallTitle:'',
    goodsImg:'',
    qrImg:'',
    logoImg:'',
    rightImg:'',
    bImg:'',
    bottomImg:'',
    isShowpop:false,//分享的弹框
    isshowMask:false,
     
  },

  /**
   * 组件的方法列表
   */
  methods: {
    showposter:function(){
      this.setData({
        isShowpop:true,
        isshowMask:true
      })
    }, 
    //生成海报
    sendposter:function(){
      this.createBill();
    },
    closeQrSharePop:function(){
      this.setData({
        isQrShow: false,
        isshowMask:false
      })
    },
    closepal:function(){
      this.setData({
        isShowpop: false,
        isshowMask:false
      })
    },
    //分享给好友
    share:function(){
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
          isshowMask:true
        })
        return
      }

      var that = this
      // var context = wx.createCanvasContext('myCanvas')
      wx.showLoading({
        title: '海报生成中',
      })
      Promise.all([that.getShop(), that.getUserInfo(), that.getMallCustomName(),]).then(function () {
        that.getCanvasImg(function () {
          wx.canvasToTempFilePath({
            x: 0,
            y: 0,
            width: 750,
            height: 1204,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1806,
            canvasId: 'myCanvas',
            success(res) {
              that.setData({
                imgUrl: res.tempFilePath,
                isQrShow: true,
                isShowpop:false,
                isshowMask:true

              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log(err)
            },
          },that)
        })
      })
    },
    //得到商场logo
    getMallLogo: function (callback) {
      let self = this
      var mallLogoUrl = getApp().globalData.domain + 'api/home/Mall/Get'
      common.invokeAPI(mallLogoUrl, {ID: getApp().globalData.mallId,}, {
          successCallback: function (res) {
            var pageData = ''
            if (res != null && res.d != null && res.d.Logo) {
              var logo = common.formatImgUrl(res.d.Logo, 80, 80)
              self.setData({
                mallLogo: logo,
              })
            }
          },
        }
      )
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
            console.log('二维码',res);
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log('二维码错误',res);
        console.log(err)
      })
      //商品图片
      let img = new Promise(function (resolve, reject) {
        wx.downloadFile({
          url: that.data.viewData.goodsImg,
          success(res) {
            console.log('商品图片',res);
            that.setData({
              goodsImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('商品图片错误',res);
        console.log(err)
      })
      //头像
      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: common.formatImgUrl(that.data.userAvatar, 80, 80),
          success(res) {
            console.log('头像',res);
            that.setData({
              logoImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('头像错误',res);
        console.log(err)
      })

      //价格背景
      let rightImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//6bifu662-6f9e-447e-b85c-2d041da626e6.png',
          success(res) {
            console.log('价格背景',res);
            that.setData({
              rightImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('价格背景错误',res);
        console.log(err)
      })
      //爆款图片背景
      let bImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url:that.data.viewData.bImg,
          success(res) {
            console.log('爆款图片背景',res);
            that.setData({
              bImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('爆款图片背景错误',res);
        console.log(err)
      })
      //底部图片
      let bottomImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//67i7vd73-e3fe-448b-ba29-de30c6fed40e.png',
          success(res) {
            console.log('底部图片背景',res);
            that.setData({
              bottomImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log('底部图片背景错误',res);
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

    drawImg(successCallback) {
      var that = this
      //需要填充的数据
      var _bonus = that.data.viewData.Bonus
      var _price = that.data.viewData.SkuPrice
      var _marketPrice = that.data.viewData.MarketPrice
      var _goodsName = that.data.viewData.Name
      var _userName = that.data.userNickName.length >10?that.data.userNickName.substring(0,10):that.data.userNickName;
      var _mallTitle = that.data.mallTitle
      var ctx = wx.createCanvasContext('myCanvas', this)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 750, 1230)

      ctx.setFontSize(30)
      ctx.setFillStyle('#444444')
      ctx.fillText(_userName, 120, 75) //名字传入
      let w5 = ctx.measureText(_userName)
      //向你推荐一个好物
      ctx.setFontSize(24)
      ctx.setFillStyle('#666666')
      ctx.fillText('邀您一起来拼团', 160 + w5.width, 75)
      //画头像
      // that.circleImg(ctx, 32, 24, 72, 72); //logo
      that.circleImg(ctx, that.data.logoImg, 32, 24, 36) //画头像
      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 558, 910, 144, 144) //二维码
      ctx.drawImage(that.data.goodsImg, 0, 120, 750, 750) //商品图片
      ctx.drawImage(that.data.rightImg, 121, 766, 629, 104) //右边图片
      ctx.drawImage(that.data.bImg, 630, 793, 96, 48) //爆款图标
      ctx.drawImage(that.data.bottomImg, 0, 1100, 750, 104) //底部图片

      //查询积分状态
      let status = that.handleTextStatus(_bonus, _price)
      var w = {}
      var w2 = {}
      var w3 = {}
      var marketPriceHeight = 0;
      if (_marketPrice < 0 || _marketPrice <= _price) {
        marketPriceHeight = 13
      }
      if (status == 1) {
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        ctx.fillText(_bonus, 260, 838 + marketPriceHeight) //积分值传入
        w = ctx.measureText(_bonus + '') //积分值传入
        ctx.setTextBaseline('bottom')
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(getApp().globalData.jifen + ' + ', 260 + w.width, 830 + marketPriceHeight) //积分单位
        w2 = ctx.measureText(getApp().globalData.jifen + ' + ')
        ctx.setTextBaseline('bottom')
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(_price, 260 + w2.width + w.width, 838 + marketPriceHeight) //积分单位
        w3 = ctx.measureText(_price + '')

        ctx.setTextBaseline('bottom')
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText('元', 260 + w2.width + w.width + w3.width, 830 + marketPriceHeight) //价格单位
      } else if (status == 2) {
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.setTextBaseline('bottom')
        ctx.fillText(_bonus, 260, 835 + marketPriceHeight) //积分传入
        w = ctx.measureText(_bonus + '')

        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(getApp().globalData.jifen, 260 + w.width, 825 + marketPriceHeight) //积分单位
      } else if (status == 3) {
        ;
        (w2.width = 0), (w.width = 0)
        ctx.setFontSize(56)
        ctx.setFillStyle('#ffffff')
        ctx.fillText(_price, 260 + w2.width + w.width, 830 + marketPriceHeight) //价格传入
        w3 = ctx.measureText(_price + '') //价格传入
        ctx.setFontSize(28)
        ctx.setFillStyle('#ffffff')
        ctx.fillText('元', 260 + w2.width + w.width + w3.width, 820 + marketPriceHeight) //价格单位
      }

      //底部文字
      ctx.setFontSize(34)
      ctx.setFillStyle('#444444')
      var {
        str1,
        str2
      } = that.handleStr(_goodsName, ctx) //title字符串处理传入
      ctx.fillText(str1, 40, 932) //头部1汇入
      if (str2) {
        ctx.setFontSize(34)
        ctx.setFillStyle('#444444')
        ctx.fillText(str2, 40, 974)
      }
      ctx.setFontSize(28)
      ctx.setFillStyle('#999999')
      ctx.fillText('长按识别右侧小程序码', 40, 1054)

      ctx.setTextAlign('center')
      ctx.setFontSize(28)
      ctx.setFillStyle('#fff')
      ctx.fillText(`· ${_mallTitle} ·`, 375, 1185)

      ctx.setTextBaseline('middle')
      ctx.setTextAlign('left')
      ctx.setFontSize(24)
      ctx.setFillStyle('#fee6b8')
      //对划线价格调整
      if (_marketPrice > 0 && _marketPrice > _price) {
        ctx.fillText(_marketPrice + "元", 260, 850) //原价传入
        let w4 = ctx.measureText(_marketPrice + "元") //原价传入
        ctx.moveTo(260, 850)
        ctx.lineTo(260 + w4.width, 850)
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

    //获取商户信息
    getShop: function () {
      let self = this
      let sid = self.data.viewData.shopID
      return new Promise(function (resolve, reject) {
        var url = api.ApiRootUrl_Shopping + 'shop/GetShop?_mid=' + getApp().globalData.mallId + '&sid=' + sid
        common.invokeAPI( url, {}, {
            successCallback: function (res) {
              if (res != null && res.d != null) {
                if (common.isNullOrEmpty(res.d.Logo)) {
                  res.d.Logo = 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png'
                } else {
                  var urlold = 'i1.mallcoo.cn/'
                  var url = res.d.Logo
                  if (url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  res.d.Logo = common.formatImgUrl(url, 165, 165, 0, 80, 'jpg')
                }
                let floor = ''
                if (
                  res.d.ShopFloorList != null &&
                  res.d.ShopFloorList.length > 0
                ) {
                  floor = res.d.ShopFloorList[0].FloorName + ' ' + res.d.ShopFloorList[0].DoorNo
                }
                res.d.Name = common.isNullOrEmpty(res.d.Name) ? '' : res.d.Name;
                var gourl = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&parentName=' + res.d.Name + "&shopID=" + res.d.ID;
                self.setData({
                  shopName: res.d.Name,
                  shopLogo: res.d.Logo,
                  shopFloor: floor,
                  shopTelphone: res.d.Telphone,
                  shoplisturl: gourl
                })
                resolve()
              }
            },
          }
        )
      })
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

    //获取商场自定义商城名称
    getMallCustomName: function () {
      let self = this
      return new Promise(function (resolve, reject) {
        common.invokeAPI(api.ApiRootUrl_Shopping + 'Config/GetMallCustomName?_mid=' + getApp().globalData.mallId, {}, {
            successCallback: function (res) {
              if (res != null && res.d != null) {
                let title = res.d
                if (common.isNullOrEmpty(title)) {
                  self.setData({
                    mallTitle: '到家电商',
                  })
                } else {
                  self.setData({
                    mallTitle: title,
                  })
                }
              } else {
                self.setData({
                  mallTitle: '到家电商',
                })
              }
              resolve()
            },
            errorCallback: function (res) {
              self.setData({
                mallTitle: '到家电商',
              })
              resolve()
            },
          }
        )
      })
    },


  },
  lifetimes: {
    ready() {
      this.setData({ jifen: getApp().globalData.jifen });
    },
  },
})
