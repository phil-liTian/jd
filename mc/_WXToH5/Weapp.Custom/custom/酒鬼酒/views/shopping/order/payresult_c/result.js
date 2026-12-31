const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _oid: '', //订单id
      resultData: null, //支付结果数据
      giftAPIDomain: '', //api域名
      giftWebDomain: getApp().globalData.domain + 'a/shopping/', //web域名
      payOrder: null,
      isShow: false,
      isShowPay: false,
      userInfo: {},
      hasUserInfo: false,
      canIUse: wx.canIUse('button.open-type.getUserInfo'),
      imgUrl: '',
      qrImg: '',
      goodsImg: '',
      logoImg: '',
      rightImg: '',
      serverTime: '', //系统时间
      setTimeInterval: '',
      beginShare: false,
      shareData: {},
      timeDiff: 0,
      timer: 0,
      posterCanShare: false,
      isCanGotoDetail: true,
      isShowpop: false,
      posterdata: {},
      isSelfBuy: false,
    },
    closepal: function() {
      this.setData({
        isShowpop: false,
      })
    },
    sendposter: function() {
      this.selectComponent('#showposter').sendposter()
      this.setData({
        isShowpop: false,
      })
    },
    //暂不处理
    getRecommend: function() {
      // var imageIds = ['#CurrentRecommendImage', '#FailCurrentRecommendImage'];
      // payresult.hideImage(imageIds);
      // payresult.tapUnDelegateImage(imageIds);
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 3,
        SubModuleID: 32,
      }
      common.invokeAPI(self.domain + 'api/content/Recommend/GetRecommend', postData, {
        successCallback: function(res) {
          if (res.d != null && res.d.Photo != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 240, 1)
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      })
    },
    getdata: function() {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let _this = this
      // var postData = {
      //   MallID: getApp().globalData.mallId,
      //   OrderID: _this.data._oid
      // };
      var url = api.ApiRootUrl_Shopping + 'Order/GetPayResult?_mid=' + getApp().globalData.mallId + '&tradeNo=' + _this.data._oid
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            let payOrder = res.d
            let payStatus = payOrder.PayOrderState
            let resultData = payOrder
            if (payStatus == 3) {
              let statusText = ''
              if (payOrder.OrderType == 1) {
                statusText = '支付成功'
              } else if (payOrder.OrderType == 2) {
                if (payOrder.JoinType == 1) {
                  //开团的时候
                  statusText = '支付成功'
                } else if (payOrder.JoinType == 2 && payOrder.GroupOrderDetail.RemainCount > 0) {
                  statusText = '支付成功'
                } else if (payOrder.JoinType == 2 && payOrder.GroupOrderDetail.RemainCount <= 0) {
                  statusText = '拼单成功'
                }
              } else {
                statusText = '支付成功'
              }
              resultData.statusText = statusText
              ;(resultData.defaultBtnText = '返回商城'),
                (resultData.primaryBtnText = '查看订单'),
                (resultData.binddefaultevent = 'returnIndex'),
                (resultData.bindprimaryevent = 'showOrder'),
                (resultData.iconurl = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png')
            } else {
              let statusText = ''
              if (payOrder.OrderType == 1) {
                statusText = '支付失败'
              } else if (payOrder.OrderType == 2) {
                if (payOrder.JoinType == 1) {
                  //开团的时候
                  statusText = '支付失败'
                } else if (payOrder.JoinType == 2) {
                  statusText = '拼单失败'
                }
              } else {
                statusText = '支付失败'
              }
              ;(resultData.statusText = statusText),
                (resultData.defaultBtnText = '返回商城'),
                (resultData.primaryBtnText = '重新支付'),
                (resultData.binddefaultevent = 'returnIndex'),
                (resultData.bindprimaryevent = 'rePay'),
                (resultData.iconurl = 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png')
            }
            if (!!resultData.GProductDetail) {
              let detail = resultData.GProductDetail

              var urlold = 'i1.mallcoo.cn/'
              var url = resultData.GProductDetail.Photo
              if (url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              resultData.GProductDetail.Photo = common.formatImgUrl(url, 120, 120, 1)
              resultData.GProductDetail.sharePhoto = common.formatImgUrl(url, 500, 400, 1, 100)
              //设置分享
              resultData.GroupOrderDetail.PropertyValueIds = common.isNullOrEmpty(resultData.GroupOrderDetail.PropertyValueIds)
                ? ''
                : resultData.GroupOrderDetail.PropertyValueIds
              let miniurl = `/${getApp().globalData.mallId}/shpg/det?id=${resultData.GroupOrderDetail.ProductID}&gorderID=${
                resultData.GroupOrderDetail.ID
              }&PropertyValueIds=${resultData.GroupOrderDetail.PropertyValueIds}`
              _this.setData({
                posterdata: {
                  Bonus: detail.InvitePoint,
                  SkuPrice: detail.InvitePrice,
                  MarketPrice: detail.InviteMarketPrice,
                  Name: detail.ProductName, //商品名称
                  goodsImg: common.formatImgUrl(url, 750, 750, 4, 80, 'jpg'), //商品图片
                  miniQrcode:
                    api.ApiRootUrl_LiteApp +
                    'WxMiniAppCode/GetWxaShortCode?appId=' +
                    getApp().globalData.appId +
                    '&path=' +
                    encodeURIComponent(miniurl) +
                    '&mallId=' +
                    getApp().globalData.mallId,
                  bImg: 'https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png', //爆款图标
                  shopID: detail.InviteShopID, //商户id
                },
              })
              resultData.GProductDetail.bigImageShare = common.formatImgUrl(url, 680, 380, 1)
              resultData.GProductDetail.BigImage = common.formatImgUrl(url, 120, 120, 1)
              resultData.GProductDetail.GroupPrice = resultData.GProductDetail.Price.toFixed(2)
              // let shreurl = _this.domain + "a/shopping/"  + getApp().globalData.mallId + "/shpg/det?id="  + resultData.GroupOrderDetail.ProductID + "-" + resultData.GroupOrderDetail.ID; //跳转链接
              // let shreurl =  "/" + getApp().globalData.mallId + "/shpg/det?id="  + resultData.GroupOrderDetail.ProductID + "-" + resultData.GroupOrderDetail.ID; //跳转链接
              resultData.GProductDetail.qrShare =
                api.ApiRootUrl_LiteApp +
                'WxMiniAppCode/GetWxaShortCode?appId=' +
                getApp().globalData.appId +
                '&path=' +
                encodeURIComponent(miniurl) +
                '&mallId=' +
                getApp().globalData.mallId
            }
            if (!!resultData.GroupOrderDetail) {
              if (resultData.GroupOrderDetail.RemainCount > 0) {
                resultData.GroupOrderDetail.limitcount = 3
              } else {
                resultData.GroupOrderDetail.limitcount = 4
              }
              if (common.isNullOrEmpty(resultData.GroupOrderDetail.LeaderAvatar)) {
                resultData.GroupOrderDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else {
                if (resultData.GroupOrderDetail.LeaderAvatar.indexOf('http') == -1) {
                  resultData.GroupOrderDetail.LeaderAvatar = common.formatImgUrl(resultData.GroupOrderDetail.LeaderAvatar, 48, 48, 1, 80)
                }
              }
              if (!!resultData.GroupOrderDetail.JoinList && resultData.GroupOrderDetail.JoinList.length > 0) {
                for (var n in resultData.GroupOrderDetail.JoinList) {
                  if (common.isNullOrEmpty(resultData.GroupOrderDetail.JoinList[n].Avator)) {
                    resultData.GroupOrderDetail.JoinList[n].Avator = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (resultData.GroupOrderDetail.JoinList[n].Avator.indexOf('http') == -1) {
                      resultData.GroupOrderDetail.JoinList[n].Avator = common.formatImgUrl(resultData.GroupOrderDetail.JoinList[n].Avator, 48, 48, 1, 80)
                    }
                  }
                }
              }

              _this.getServerTime() //获取服务器时间
            }

            _this.setData({
              resultData: resultData,
              payOrder: payOrder,
            })
          },
          errorCallback: function(res) {
            wx.hideLoading()
            if (res.m == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(pageUrl)
            } else {
              common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            }
          },
        },
        1,
      )
    },
    //获取服务器时间
    getServerTime: function() {
      let self = this
      let url = api.ApiRootUrl_Shopping + 'seckill/getservertime'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              let time = res.d
              let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
              // self.setData({
              //   serverTime: serverTime
              // })
              let now = Date.now()
              let timeDiff = now - serverTime
              var expreisetime = +new Date(common.dateFormat(self.data.resultData.GroupOrderDetail.EndTime, 'yyyy/MM/dd HH:mm:ss'))
              if (expreisetime > serverTime) {
                self.timeInterval()
              }
              self.setData({
                serverTime: serverTime,
                timeDiff: timeDiff,
              })
            }
          },
          errorCallback: function(res) {},
        },
      )
    },
    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countDown()
      }, 100)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countDown: function() {
      let groupDetail = this.data.resultData.GroupOrderDetail
      if (groupDetail == null) {
        return
      }
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      let expire = +new Date(common.dateFormat(groupDetail.EndTime, 'yyyy/MM/dd HH:mm:ss'))
      if (!common.isNullOrEmpty(expire)) {
        let timeDifference = expire - serverTime - timer //时间差的毫秒数
        //console.log("timeDifference = " + timeDifference)
        if (timeDifference > 0) {
          var ms = Math.floor((timeDifference % 1000) / 100)
          var sec = Math.floor((timeDifference / 1000) % 60)
          var min = Math.floor((timeDifference / 1000 / 60) % 60)
          var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
          if (sec < 10) {
            sec = '0' + sec
          }
          if (min < 10) {
            min = '0' + min
          }
          if (hour < 10) {
            hour = '0' + hour
          }
          var day = ''
          if (days > 0) {
            day = days + '天'
          }
          groupDetail.lastTime = day + hour + ':' + min + ':' + sec + '.' + ms + '后结束'
        } else {
          clearInterval(this.data.setTimeInterval)
          let isCanGotoDetail = this.data.isCanGotoDetail
          if (isCanGotoDetail) {
            this.showOrder()
            this.setData({
              isCanGotoDetail: false,
              beginShare: false,
              isShow: false,
            })
          }
        }
      }
      timer += 100
      this.setData({
        timer: timer,
        resultData: this.data.resultData,
      })
    },
    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function() {
    //   this.closepalshare()
    //   this.setData({
    //     isShowpop: false,
    //   })
    //   let url = `${this.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${this.data.resultData.GProductDetail.ProductID}&gorderID=${
    //     this.data.resultData.GroupOrderDetail.ID
    //   }` //跳转链接;

    //   let shareUrl = '/pages/index/index?q=' + encodeURIComponent(url)
    //   return {
    //     title: this.data.resultData.GProductDetail.ProductName,
    //     path: shareUrl,
    //     imageUrl: this.data.resultData.GProductDetail.sharePhoto,
    //   }
    // },
    // onShareTimeline: function() {
    //   this.closepalshare()
    //   return {
    //     title: this.data.resultData.GProductDetail.ProductName,
    //   }
    // },

    //点击分享操作
    shareThis: function() {
      //this.getCanvasImg();
      this.setData({
        isShowpop: true,
      })
    },
    sharePoster: function() {
      this.setData({
        beginShare: false,
        isShow: true,
      })
    },
    closepalshare: function() {
      this.setData({
        beginShare: false,
      })
    },
    canvasT() {
      if (!this.data.posterCanShare) {
        return
      }
      var that = this
      var context = wx.createCanvasContext('myCanvas')
      wx.canvasToTempFilePath({
        x: 0,
        y: 0,
        width: 320,
        height: 360,
        destWidth: 300 * 3,
        fileType: 'jpg',
        destHeight: 337.5 * 3,
        canvasId: 'myCanvas',
        success(res) {
          that.setData({
            imgUrl: res.tempFilePath,
          })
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
          //that.saveFile()
        },
        complete(res) {
          console.log(res)
        },
        fail(err) {
          console.log('')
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
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      // this.getRecommend();
      let selfbuy = common.getCookie(`${getApp().globalData.mallId}selfbuy`)
      this.setData({
        _oid: options.shoppingTradeNo,
        jifen: getApp().globalData.jifen,
        isSelfBuy: !common.isNullOrEmpty(selfbuy) && selfbuy == 'selfbuy',
      })

      if (getApp().globalData.userInfo) {
        this.setData({
          userInfo: getApp().globalData.userInfo,
          hasUserInfo: true,
        })
      } else if (this.data.canIUse) {
        // 由于 getUserInfo 是网络请求，可能会在 Page.onLoad 之后才返回
        // 所以此处加入 callback 以防止这种情况
        getApp().userInfoReadyCallback = res => {
          this.setData({
            userInfo: res.userInfo,
            hasUserInfo: true,
          })
        }
      } else {
        // 在没有 open-type=getUserInfo 版本的兼容处理
        wx.getUserInfo({
          success: res => {
            getApp().globalData.userInfo = res.userInfo
            this.setData({
              userInfo: res.userInfo,
              hasUserInfo: true,
            })
          },
        })
      }
      this.getdata()
    },
    /**
     *查看订单
     */
    showOrder: function() {
      common.goRoutePage(getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/order/list', 'redirectTo')
    },
    /**
     * 返回积分商城首页
     *
     */
    returnIndex: function() {
      common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade`, 'reLaunch') //,'reLaunch'
    },
    /**
     * 重新支付
     */
    rePay: function() {
      if (this.data.payOrder) {
        this.popPay.accquireOrderInfo(this.data.payOrder.PayOrderID)
        this.setData({
          isShowPay: true,
        })
      } else {
        common.showToast('重新支付失败')
      }
    },
    //关闭
    closepal: function() {
      this.setData({
        isShowpop: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (!!this.data.resultData && this.data.resultData.GroupOrderDetail != null) {
        let timeDiff = this.data.timeDiff
        let serverTime = Date.now() - timeDiff
        this.setData({
          serverTime: serverTime,
        })
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      //用于处理 经销商以及分销员自用提货时候支付完成的支付结果页面单独处理标记
      common.setCookie(`${getApp().globalData.mallId}selfbuy`, 'noselfbuy')
      this.setData({
        timer: 0,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    getCanvasImg: function() {
      var that = this
      let tuanDetail = that.data.resultData.GProductDetail
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件
      let qr = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: tuanDetail.qrShare,
          success(res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      let img = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: tuanDetail.bigImageShare,
          success(res) {
            that.setData({
              goodsImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/61f564df-2bff-4e44-9ec0-693f9be29f25_500x1_3_0_0.png',
          success(res) {
            that.setData({
              logoImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      })

      let rightImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//61e2h58b-9ce1-499a-9866-79caf45ef2a7.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              rightImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      })
      Promise.all([qr, img, logo]).then(function(res) {
        that.drawImg()
      })
    },
    closepop: function() {
      this.setData({
        isShow: false,
      })
    },
    drawImg() {
      var ctx = wx.createCanvasContext('myCanvas')
      // ctx.setFillStyle('green')
      // ctx.fillRect(200, 0, 100, 20)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 320, 360)
      var that = this
      let tuanDetail = this.data.resultData.GProductDetail
      ctx.setFontSize(16)
      ctx.setFillStyle('#000')
      var { str1, str2 } = that.handleStr(tuanDetail.ProductName) //字符串处理
      ctx.fillText(str1, 10, 245)
      ctx.setFontSize(16)
      ctx.fillText(str2, 10, 270)
      ctx.setFontSize(14)
      ctx.setFillStyle('#aaa')
      ctx.fillText('拼单价格', 10, 305)
      ctx.setFontSize(16)
      ctx.setFillStyle('#ff8512')
      ctx.fillText('￥' + tuanDetail.Price, 67, 304) //价格传入
      ctx.setFontSize(13)
      ctx.setFillStyle('#020202')
      ctx.fillText('长按识别右侧二维码', 10, 330)
      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 210, 255, 80, 80) //二维码
      ctx.drawImage(that.data.goodsImg, 10, 45, 300, 166) //商品图片
      ctx.drawImage(that.data.logoImg, 10, 5, 72, 30) //logo
      ctx.drawImage(that.data.rightImg, 100, 7, 210, 26) //右边图片
      // that.roundRectColor(ctx, 90, 5, 220, 30, 30)
      // ctx.setFontSize(14)
      // ctx.setFillStyle('#fff')
      // ctx.fillText('就等你了，赶快来参加拼单吧！', 105, 25)
      ctx.draw(true, function(e) {
        that.setData({
          posterCanShare: true,
        })
      })
    },
    handleStr(str) {
      let len = str.length
      let str1 = '',
        str2 = ''
      str1 = str.slice(0, 15)
      if (len > 25) {
        str2 = str.slice(16, 24) + '...'
      } else {
        str2 = str.slice(16)
      }
      return {
        str1,
        str2,
      }
    },
    //绘制一个矩形
    roundRectColor(context, x, y, w, h, r) {
      //绘制圆角矩形（纯色填充）
      context.save()
      // context.fillStyle = "#fda24c";
      // context.strokeStyle = '#fda24c';
      // const grd = context.createLinearGradient(0, 0, 200, 0);
      // grd.addColorStop(0, '#fda24c')
      // grd.addColorStop(1, '#ff8512')
      // context.setFillStyle(grd)
      // context.strokeStyle = grd
      context.setFillStyle('#abc')
      context.setStrokeStyle('#abc')
      context.lineJoin = 'round' //交点设置成圆角
      context.lineWidth = r
      context.strokeRect(x + r / 2, y + r / 2, w - r, h - r)
      context.fillRect(x + r, y + r, w - r * 2, h - r * 2)
      context.stroke()
      context.closePath()
    },
    getUserInfo: function(e) {
      console.log(e)
      getApp().globalData.userInfo = e.detail.userInfo
      this.setData({
        userInfo: e.detail.userInfo,
        hasUserInfo: true,
      })
    },
  }),
)
