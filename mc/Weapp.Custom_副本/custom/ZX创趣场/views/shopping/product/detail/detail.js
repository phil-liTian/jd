const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')
const detailExtendJS = require('detailExtend.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      productPrepaidTypeMap:{
        0:'普通商品',
        2:'兑换卷', //卡劵
        3:'虚拟商品',
        4:'外卖商品'
      },
      id: '',
      fx: '', //分销人信息
      room_id: '',
      shopdetail: {},
      bannerImg: [],
      indicatorDots: false,
      autoplay: false,
      currentSwiper: 0,
      isBuyOK: false,
      skuInfoBoxTemp: {}, //积分元标题
      attributes: [],
      copyattributes: [],
      maps: [],
      shownorm: false, //是否显示规格弹框
      shownorm1: false,
      sellnum: 1, //购买数量
      currentColor: [], //颜色选择
      chooseIdarr: [], //选中的id
      chooseStr: '',
      allprice: {},
      shopCartCount: 0, //购物车数量
      gotoUrl: '',
      minLimit: 1,
      maxLimit: 9999,
      islimite: false,
      airline: '',
      mallconfigdata: 0,
      isshow: false,
      defauleimage: '',
      skuone: [],
      skutwo: [],
      beginShare: false,
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44) + 'rpx',
      typeclass: '',
      //商户优惠,用来显示商户优惠模块
      shopDiscount: {
        isDisplay: false,
        shopName: '', //注意这个名字最多12个字符
        discountContent: [],
      },
      posterCanShare: false,
      isShowpop: false, //分享弹框
      isQrShow: false,
      tuanName: '',
      cancelOrderShow: false,
      miniQrcode: '',
      billUrl: '',
      mallLogo: 'https://i1.mallcoo.cn/sp_mall/71wc12a7-85ff-438d-b5ff-4d9fc6b813d5.png',
      userAvatar: '',
      userNickName: '',
      mallTitle: '',
      showtab: false,
      shopName: '',
      shopLogo: 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png',
      shopFloor: '',
      shopTelphone: '',
      delivertypeName: '',
      shoplisturl: '',
      commentShow: false,
      comment: {},
      isShowdiscount1: false,
      isShowdiscount2: false,
      promotionCouponList: [], //优惠券
      surTime: {}, //倒计时消息
      servertimeStr: '',
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      intervalStartedPre: false, //预售定时器是否开启
      setTimeIntervalPre: '',
      surTimePre: {}, //倒计时消息
      serverTimePre: '',
      memberLimitData: { isCanBuy: true }, //会员限制时候 加入购物车，立即购买置灰色
      isShowMcComfirm: false, //会员限制弹框
      isShowLivingSymbol: false, //商品是否直播中
      roomid: 0, //直播表示中的房间id
      gaID: -1, //拼团的id
      gorderID: '', //用于分享
      gorderNumber: '', //用于分享
      pintuanIng: false, //商品是否拼团
      pinAllPrice: {}, //
      showPinAlert: false, //拼团规格
      pindata: {},
      showPinInforAlert: false, //参加拼团的信息

      videoMuted: true, //视频播是否静音播放
      mutedImage: 'https://i1.mallcoo.cn/sp_mall/69m0jb70-d996-45eb-bdac-7459f20a155b.png', //静音播放的按钮图片
      videoPlay: false, //视频是否在播放状态
      playImage: 'https://i1.mallcoo.cn/sp_mall/6emdj264-7b17-4d9e-acff-49ecd4f7a618.png', //默认显示暂停播放
      showVideoMark: false, //是否显示静音标志以及播放标志
      sliderValue: 0, //播放进度
      playTimes: { nowtime: '00:00', alltime: '' }, //播放的进度以及总时间
      pinTuanEndShow: false,
      errorTipsShow: false,
      errorTips: '',
      sharedata: {}, //拼团分享的信息包含价格等
      showpop: false,
      showPoster: false,
      distributerNo: '', //分销员
      userDistribtuterNo: '', //,用户分销，用户在分享的时候需要带上这个参数如果没有
      daid: 0, //分销活动id
      disProptertyID: 0,
      toastData: {},
      quanHeight: 0,
      quanHeightNew: 0,
      systemScreen: {},
      originalScrollHeight: 480,
      hasPreSale: false,
      preSaleEnd: false, //预售倒计时已结束，等待正式上架（避免误展示"已下架"）
      presaleTime: '', //预售倒计时
      preSaleOpened: false, //预售状态是否已开启
      disListURL: '',
      activeTips: '',
      marqueenType: 5, //跑马灯类型
      isShowMarqueen: false,
      shareNumber: '', //但钱分享人的id，
      shareNO: '', //通过别人分享的连接地址带过来的分享人id
      subscribeMessageConfig: [
        {
          msgkey: 405, // key值根据msg.js中的来
          template: null,
        },
      ],
      channelCode: '', //卓悦汇大屏显示电商详情页商品标识
      showTelPopData: {
        isShow: false,
        items: [], //type:'pho',img,url,wx,
      },
      showImageData: {
        isShowWxQR: false,
        img: '',
      },
      shopStatus: 0, //0 正常 1.打烊 2 不营业
      showServerPop: false, //服务弹框
      serverDiaObj: {
        tit: '',
        subtit: '',
        cancleBtn: '取消', //为空时候不显示
        confirmBtn: '确认',
        isShowBottomBtn: false, //显示底部按钮
        isShowClose: true, //是否展示X 关闭
        backgroundcolor: '#fff',
        background: 'background-image: linear-gradient(180deg, rgba(245,166,35,0.22) 0%, rgba(245,166,35,0.06) 98%)',
        height: 900,
      },
      newPromotonList: [],
    },
    emptyFunc() {},
    closeMarqueen() {
      this.setData({
        isShowMarqueen: false,
      })
    },
    handlecancleImageAlert() {
      this.setData({
        ['showImageData.isShowWxQR']: false,
      })
    },
    //处理客服弹框关闭
    handleCanclePhoneAlert(e) {
      let item = e?.detail
      if (item?.type == 'img') {
        // 展示微信客服二维码
        this.setData({
          showImageData: {
            img: item.img,
            isShowWxQR: true,
          },
        })
      }
      this.setData({
        ['showTelPopData.isShow']: false,
      })
    },
    //分销绑定用户
    bindDisUser() {
      let self = this
      if (common.isNullOrEmpty(self.data.distributerNo)) return
      if (!common.isLogin()) {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?_ops_id=10006&_ops_data=${JSON.stringify({
            DistributerNo: self.data.distributerNo,
          })}&redirectUrl=${this.options?.pageUrl}`
        )
      } else {
        let postData = {
          MallID: getApp().globalData.mallId,
          DistributerNo: self.data.distributerNo,
        }
        var mallLogoUrl = api.ApiRootUrl_Shopping + 'Order/DisPermanentBinding?_mid=' + getApp().globalData.mallId
        common.invokeAPI(mallLogoUrl, postData, {
          successCallback: function(res) {},
        })
      }
    },
    //获取用户分销的NO
    getUserDisNo() {
      let self = this
      var mallLogoUrl = api.ApiRootUrl_Shopping + 'Distribution/StartDisShare?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        mallLogoUrl,
        {},
        {
          successCallback: function(res) {
            if (!!res && !!res.d) {
              self.setData({
                userDistribtuterNo: res.d.DistributerNo,
              })
            }
          },
        }
      )
    },
    //获取规格弹框高度计算
    getquanHeight: function(e) {
      let self = this
      var quanheight = 100 + 97 + parseFloat(e.detail) + 40 + 100 + 64
      self.data.attributes.forEach((item, index) => {
        wx.createSelectorQuery()
          .in(self)
          .select(`#item${index}`)
          .boundingClientRect(rect => {
            quanheight += rect.height
            if (quanheight - self.data.quanHeightNew > 40) {
              self.setData({
                quanHeightNew: quanheight,
                quanHeight:
                  quanheight > self.data.systemScreen.windowHeight - (getApp().globalData.statusBarHeight + 44)
                    ? 'height:80%'
                    : 'height:' + parseFloat(quanheight).toFixed(0) + 'px',
              })
            }
          })
          .exec()
      })
    },
    // 券弹框
    showQuanToast: function(e) {
      this.setData({
        toastData: e.detail,
      })
    },
    //优惠弹框
    discountbar1: function() {
      if (common.isLogin()) {
        this.setData({
          isShowdiscount1: true,
        })
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },
    closediscount1() {
      this.setData({
        isShowdiscount1: false,
      })
    },
    //活动弹框
    discountbar2() {
      this.setData({
        isShowdiscount2: true,
      })
    },
    closediscount2() {
      this.setData({
        isShowdiscount2: false,
        ['skuInfoBoxTemp.showDiscountPop']: false,
      })
    },
    //满减说明点击
    handleDiscountPop() {
      this.setData({
        isShowdiscount2: true,
        ['skuInfoBoxTemp.showDiscountPop']: true,
      })
    },
    //分享
    sharepop(e) {
      let self = this
      //拼团分享
      if (!!e.detail && !!e.detail.ID) {
        let detdata = e.detail
        var miniurl = `/${getApp().globalData.mallId}/shpg/det?ShareSource=2&PropertyValueIds=${self.data.skuInfoBoxTemp.PropertyValueIds}&ShopId=${
          self.data.shopdetail.ShopID
        }&shareNO=${self.data.shareNumber}`
        if (!common.isNullOrEmpty(detdata.ID) && detdata.ID != 0) {
          miniurl += '&id=' + detdata.ProductID + '-' + detdata.ID
        }

        self.setData({
          sharedata: e.detail,
          gorderID: e.detail.ID,
          miniQrcode:
            api.ApiRootUrl_LiteApp +
            'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
            getApp().globalData.appId +
            '&path=' +
            encodeURIComponent(miniurl) +
            '&mallId=' +
            getApp().globalData.mallId,
        })
      } else {
        //用户分销

        if (self.data.skuInfoBoxTemp.OnDisType == 1) {
          if (!common.isLogin()) {
            common.goAuthPage()
            return
          }
          var miniurl = `/${getApp().globalData.mallId}/shpg/det?id=${self.data.id}&userDistribtuterNo=${self.data.userDistribtuterNo}&DAID=${
            self.data.skuInfoBoxTemp.DAID
          }&PropertyValueIds=${self.data.skuInfoBoxTemp.PropertyValueIds}&ShareSource=2&ShopId=${self.data.shopdetail.ShopID}&shareNO=${self.data.shareNumber}`
          self.setData({
            sharedata: {},
            gorderID: 0,
            miniQrcode:
              api.ApiRootUrl_LiteApp +
              'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
              getApp().globalData.appId +
              '&path=' +
              encodeURIComponent(miniurl) +
              '&mallId=' +
              getApp().globalData.mallId,
          })
        } else {
          var miniurl = `/${getApp().globalData.mallId}/shpg/det?id=${this.data.id}&ShareSource=2&PropertyValueIds=${
            self.data.skuInfoBoxTemp.PropertyValueIds
          }&ShopId=${self.data.shopdetail.ShopID}&shareNO=${self.data.shareNumber}`
          self.setData({
            sharedata: {},
            gorderID: 0,
            miniQrcode:
              api.ApiRootUrl_LiteApp +
              'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
              getApp().globalData.appId +
              '&path=' +
              encodeURIComponent(miniurl) +
              '&mallId=' +
              getApp().globalData.mallId,
          })
        }
      }

      this.setData({
        isShowpop: true,
      })
    },
    //关闭分享弹框
    closepal() {
      this.setData({
        isShowpop: false,
      })
    },
    //分享海报
    sendposter: function(e) {
      //分享事件添加点击埋点
      // let sharePostData = {
      //   MallId: getApp().globalData.mallId,
      //   ShopId: this.data.shopdetail.ShopID,
      //   ProductId: this.data.id,
      //   PropertyValueIds: this.data.skuInfoBoxTemp.PropertyValueIds,
      //   ShareSource: 2,
      // }
      // detailExtendJS.shareBtnClickEvent(sharePostData)
      //生成小程序码
      this.setData({
        isShowpop: false,
        //isQrShow: true,
      })
      this.createBill()
    },
    closeQrSharePop: function() {
      this.setData({
        isQrShow: false,
      })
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
    //生成海报
    createBill() {
      if (this.data.imgUrl) {
        this.setData({
          isQrShow: true,
        })
        return
      }
      var that = this
      var context = wx.createCanvasContext('myCanvas')
      wx.showLoading({
        title: '海报生成中',
      })
      Promise.all([that.getUserInfo(), that.getMallCustomName()]).then(function() {
        that.getCanvasImg(function() {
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
              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log(err)
            },
          })
        })
      })
    },

    //得到商场logo
    getMallLogo: function(callback) {
      let self = this
      var mallLogoUrl = api.ApiRootUrl_Home + 'Mall/Get'
      common.invokeAPI(
        mallLogoUrl,
        { ID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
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
      var that = this
      // let tuanDetail = this.data.orderData.Order;
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件

      //二维码
      let qr = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: that.data.miniQrcode,
          success(res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      //商品图片
      let img = new Promise(function(resolve, reject) {
        let url = that.data.shopdetail.PhotoList[0].urlType == 1 ? that.data.shopdetail.PhotoList[0].Url : that.data.shopdetail.PhotoList[1].Url
        wx.downloadFile({
          url: url,
          success(res) {
            that.setData({
              goodsImg: res.tempFilePath,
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

      //价格背景
      let rightImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//6bifu662-6f9e-447e-b85c-2d041da626e6.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              rightImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      //爆款图片背景
      let bImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: that.data.pintuanIng
            ? 'https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png'
            : 'https://i1.mallcoo.cn/sp_mall/6cj4a367-b331-4e65-922a-76fd9a4a97af.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              bImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      //底部图片
      let bottomImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//67i7vd73-e3fe-448b-ba29-de30c6fed40e.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              bottomImg: res.tempFilePath,
            })

            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })
      Promise.all([qr, img, logo, rightImg, bImg, bottomImg])
        .then(function(res) {
          that.drawImg(function() {
            successCallback()
          })
        })
        .catch(function(e) {
          console.log('错误！')
        })
    },

    drawImg(successCallback) {
      var that = this

      //需要填充的数据
      var _bonus = that.data.pintuanIng ? that.data.skuInfoBoxTemp.GroupPoint : that.data.skuInfoBoxTemp.Bonus
      var _price = that.data.pintuanIng ? that.data.skuInfoBoxTemp.GroupSalePrice : that.data.skuInfoBoxTemp.SkuPrice
      var _marketPrice = that.data.skuInfoBoxTemp.MarketPrice
      var _goodsName = that.data.shopdetail.Name
      var _userName = that.data.userNickName.length > 10 ? that.data.userNickName.substring(0, 10) : that.data.userNickName
      var _mallTitle = that.data.mallTitle

      var ctx = wx.createCanvasContext('myCanvas')
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 750, 1230)

      ctx.setFontSize(30)
      ctx.setFillStyle('#444444')
      ctx.fillText(_userName, 120, 75) //名字传入
      let w5 = ctx.measureText(_userName)
      //向你推荐一个好物
      ctx.setFontSize(24)
      ctx.setFillStyle('#666666')
      ctx.fillText(that.data.pintuanIng ? '邀您一起来拼团' : '向你推荐一个好物', 160 + w5.width, 75)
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
      var marketPriceHeight = 0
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
        ;(w2.width = 0), (w.width = 0)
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
      var { str1, str2 } = that.handleStr(_goodsName, ctx) //title字符串处理传入
      ctx.fillText(str1, 40, 932) //头部1汇入
      if (str2) {
        ctx.setFontSize(34)
        ctx.setFillStyle('#444444')
        ctx.fillText(str2, 40, 974)
      }
      ctx.setFontSize(28)
      ctx.setFillStyle(that.data.pintuanIng ? '#999999' : '#444444')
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
        ctx.fillText(_marketPrice + '元', 260, 850) //原价传入
        let w4 = ctx.measureText(_marketPrice + '元') //原价传入
        ctx.moveTo(260, 850)
        ctx.lineTo(260 + w4.width, 850)
        ctx.lineWidth = 2 //线条的宽度
        ctx.strokeStyle = '#fee6b8' //线条的颜色
        ctx.stroke()
      }

      ctx.draw(true, function(e) {
        setTimeout(function() {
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
      var arr = str.split('')
      var arr2 = []
      var str1 = ''
      var str2 = ''
      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(str1).width < 428) {
          str1 += arr[i]
        } else {
          arr2 = arr.slice(i)
          break
        }
      }
      for (let a = 0; a < arr2.length; a++) {
        if (ctx.measureText(str2).width < 390) {
          str2 += arr2[a]
        } else {
          str2 += '...'
          break
        }
      }
      return {
        str1,
        str2,
      }
    },
    onReady() {},
    //客服消息返回
    handleContact(e) {
      let type = e.currentTarget.dataset.type
      let tel = e.currentTarget.dataset.tel
      if (type === 'pho') {
        if (tel === '') return
        wx.makePhoneCall({
          phoneNumber: tel,
        })
      } else {
        this.setData({
          ['showTelPopData.isShow']: true,
        })
      }
    },
    //获取商品是否直播中
    getDetailLiving: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        AppId: getApp().globalData.appId,
        SystemId: 14,
        GoodsId: self.data.id,
      }
      common.invokeAPI(api.ApiRootUrl_LiteApp + 'LiveInfo/GoodsIsLive', postData, {
        successCallback: function(res) {
          if (res.m == 1 && res.d != null) {
            self.setData({
              isShowLivingSymbol: res.d.IsLive,
              roomid: res.d.RoomId,
            })
          }
        },
      })
    },
    //查询当前商品，当前用户是否支持购买
    getShoppingCanBuy: function(alert) {
      let self = this
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          api.ApiRootUrl_Shopping + 'Order/OrderPreCheck?_mid=' + getApp().globalData.mallId + '&productId=' + self.data.id + '&skuid=' + self.data.chooseIdarr,
          {},
          {
            successCallback: function(res) {
              if (res.m == 1 && res.d != null) {
                //有些商品需要引导用户去开卡点击立即购买或者购物车都需要提示开卡 needopencard 优先级最高
                if (res.d?.needopencard) {
                  if (alert == 2 || alert == 3) {
                    common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${self.options.pageUrl}`)
                  }
                } else {
                  self.data.shopdetail.LimitDesc = common.isNullOrEmpty(res.d.message) ? '' : res.d.message
                  self.data.shopdetail.HasAuthLimit = !res.d.IsSucess
                  if (alert == 1) {
                    //只在底部提示文案并且按钮置灰
                    self.setData({
                      shopdetail: self.data.shopdetail,
                      memberLimitData: {
                        isCanBuy: res.d.IsSucess,
                        message: self.data.shopdetail.LimitDesc,
                        mtitle: common.isNullOrEmpty(res.d.mtitle) ? '' : res.d.mtitle,
                      },
                    })
                  } else {
                    //有弹框

                    self.setData({
                      memberLimitData: {
                        isCanBuy: res.d.IsSucess,
                        message: common.isNullOrEmpty(res.d.message) ? '' : res.d.message,
                        mtitle: common.isNullOrEmpty(res.d.mtitle) ? '' : res.d.mtitle,
                      },
                      isShowMcComfirm: !res.d.IsSucess,
                      shopdetail: self.data.shopdetail,
                    })
                    if (res.d.IsSucess) {
                      //没有限制的时候直接跳转，有会员限制的时候弹框提醒 不换起规格弹框
                      self.alertTips(alert)
                    }
                  }
                }
              } else {
                self.alertTips(alert)
              }
              resolve()
            },
            errorCallback: function(res) {
              self.alertTips(alert)
              reject()
            },
          }
        )
      })
    },
    alertTips: function(alert) {
      var url = ''
      if (alert == 2 || alert == 3) {
        if (alert == 2) {
          //立即购买
          url =
            this.domain +
            'a/shopping/' +
            getApp().globalData.mallId +
            '/order/confirm?productId=' +
            this.data.id +
            '&propertyValueIds=' +
            this.data.chooseIdarr.join(',') +
            '&quantity=' +
            this.data.sellnum +
            '&fx=' +
            this.data.fx +
            '&room_id=' +
            this.data.room_id
        }
        this.setData({
          shownorm: true,
          shownorm1: true,
          gotoUrl: url,
          showpop: true,
        })
      }
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        originalScrollHeight: 'height:' + ((wx.getSystemInfoSync().windowWidth / 750) * 480).toFixed(0) + 'px',
      })
      if (
        this.data.IsOpenSaleRemind ||
        (this.data.skuInfoBoxTemp &&
          ((this.data.skuInfoBoxTemp.IsInSeckill && this.data.skuInfoBoxTemp.HasSeckillPreview) ||
            this.data.skuInfoBoxTemp.showOnActiveTime ||
            this.data.skuInfoBoxTemp.showPreviewActiveTime))
      ) {
        this.getServerTime(this.data.IsOpenSaleRemind ? 'preSale' : '')
      }
      wx.getSystemInfo({
        success: result => {
          this.setData({
            systemScreen: result,
          })
        },
      })
      //购物车数量
      this.getdetail()
      if (common.isLogin()) {
        this.getShopcartCount()
        //分享营销置换用户id 接口
        this.getShareUID()
      }
      //获取商品是否直播中
      this.getDetailLiving()
      this.setData({
        showpop: false,
      })
    },
    getShareUID: function() {
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}userinfo/GetUserNo?_mid=${getApp().globalData.mallId}`,
        {},
        {
          successCallback: res => {
            if (res?.d.CustomNo) {
              this.setData({
                shareNumber: res.d.CustomNo,
              })
            }
          },
        }
      )
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
        intervalStartedPre: false,
      })
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setTimeIntervalPre)
    },
    //点击弹框隐藏
    showAlert() {
      this.setData({
        shownorm: false,
        shownorm1: false,
        showpop: false,
      })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        intervalStarted: false,
        intervalStartedPre: false,
      })
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setTimeIntervalPre)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(option) {
      if (option && option.mallId && option.mallId != getApp().globalData.mallId) {
        getApp().setMallId(option.mallId)
        common.switchMall()
        common.setCookie('selectMallId', option.mallId)
      }
      let id = option.id
      let self = this
      this.setData({
        disListURL: `${self.domain}a/shopping/${getApp().globalData.mallId}/userDistribution/list?pageType=1`,
        id: option.id,
        room_id: option.room_id || '',
        fx: option.fx || '',
        typeclass: 'overflow: hidden;height:' + wx.getSystemInfoSync().windowHeight + 'px;',
        seckillID: option.seckillID || '',
        GAID: option.GAID || 0,
        gorderNumber: option.gorderNumber || 0,
        propertyValueIds: option.propertyValueIds || option.PropertyValueIds || '',
        jifen: getApp().globalData.jifen,
        gorderID: option.gorderID || '',
        distributerNo: option.userDistribtuterNo || '',
        daid: option.DAID || '',
        disProptertyID: option.PropertyValueIds || '',
        shopId: option.ShopId || '',
        shareNO: option.shareNO || '',
      })
      //兼容旧版本二维码短码
      if (id.indexOf('-') > -1) {
        let array = id.split('-')
        this.setData({
          id: array[0],
          gorderID: array[1],
        })
      } else {
        this.setData({
          id: id,
        })
      }
      //分销商品商户分销以及用户分销
      if (id.indexOf('|') > -1) {
        let array = id.split('|')
        this.setData({
          id: array[0],
          distributerNo: array[1],
          daid: array[2],
          disProptertyID: array[3],
          propertyValueIds: array[3],
        })
        if (array.length > 4) {
          this.setData({
            gorderID: array[4],
          })
        }
      }
      var miniurl = '/' + getApp().globalData.mallId + '/shpg/det?id=' + this.data.id + '&ShareSource=2'
      this.setData({
        miniQrcode:
          api.ApiRootUrl_LiteApp +
          'WxMiniAppCode/GetWxaShortCodeV2?appId=' +
          getApp().globalData.appId +
          '&path=' +
          encodeURIComponent(miniurl) +
          '&mallId=' +
          getApp().globalData.mallId,
      })
      this.getMallLogo()
      if (common.isLogin()) {
        this.getUserDisNo() //获取用户分销NO
      }
      if (option?.ShareSource && option.ShareSource != 0) {
        detailExtendJS.shareURLBrowseEvent(option)
      }
      if (option.channelCode) {
        this.setData({
          channelCode: option.channelCode || '',
        })
      }
      this.bindDisUser()
      this.getMallConfig()
    },
    //跳转到优惠商品列表
    gotoDiscountShopList: function(e) {
      let self = this
      common.goRoutePage(e.currentTarget.dataset.url)
      self.setData({
        isShowdiscount1: false,
      })
    },
    //购物车数量
    getShopcartCount: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'UserInfo/GetShoppingCartCount?_mid=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d >= 0) {
              self.setData({
                shopCartCount: parseInt(res.d),
              })
            }
          },
        }
      )
    },
    //获取商场客服配置
    getMallConfig: function() {
      let self = this
      //var postData = { id: self.data.id, _mid: getApp().globalData.mallId };
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Config/GetMallConfigByMallID?_mid=' + getApp().globalData.mallId + `&_sid=${this.data.shopdetail.ShopID}`,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              if (res.d?.NoticeText && !common.isNullOrEmpty(res.d.NoticeText)) {
                self.setData({
                  activeTips: res.d.NoticeText,
                  isShowMarqueen: true,
                  marqueenType: res.d.NoticeText.length > 25 ? 4 : 5,
                })
              }
              let its = self.data.showTelPopData.items
              let itsinde = self.handleItemsInclude(its, 'wx')
              //新版本客服
              if (!common.isNullOrEmpty(res.d.CustServiceStatus) && res.d.CustServiceStatus == 1) {
                let mallCusurl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/CustomerService'
                if (itsinde < 0) {
                  its.push({ type: 'wx', tit: '微信小程序客服', img: '', url: '' })
                }
              }
              self.setData({
                ['showTelPopData.items']: its,
              })
              //如果配置了不显示评论则直接隐藏，配置了显示或者没配置需要拉取评论接口判断
              if (res?.d?.IsHideCommont) {
                self.setData({
                  commentShow: false,
                })
              } else {
                self.getCommentList()
              }
            } else {
              self.getCommentList()
            }
          },
        }
      )
    },
    handleItemsInclude(its, findData) {
      const index = its.findIndex(item => item.type == findData)
      return index
    },
    //设置商户优惠相关描述
    setShopDiscount: function(productDetail) {
      var shopDiscount = {}
      if (productDetail.ProductDiscountRateModel) {
        var rateModel = productDetail.ProductDiscountRateModel

        shopDiscount.shopName = productDetail.ShopName
        shopDiscount.discountContent = []
        //优惠内容
        if (rateModel.CardLevelDRConfigModelList && rateModel.CardLevelDRConfigModelList.length > 0) {
          //进行倒序和去掉=1的
          rateModel.CardLevelDRConfigModelList = rateModel.CardLevelDRConfigModelList.sort(function(item1, item2) {
            return item1.DiscountRate - item2.DiscountRate
          })

          for (var item in rateModel.CardLevelDRConfigModelList) {
            if (rateModel.CardLevelDRConfigModelList[item].DiscountRate == 1) {
              continue
            }
            var memberName = rateModel.CardLevelDRConfigModelList[item].CardLevelDesc + '享'
            var discountDesc = parseInt(rateModel.CardLevelDRConfigModelList[item].DiscountRate * 100) / 10.0 + '折；'
            shopDiscount.discountContent.push({
              memberName: memberName,
              discountDesc: discountDesc,
            })
          }
        }

        shopDiscount.isDisplay = rateModel.IsOpenCLDiscount && shopDiscount.discountContent.length > 0
        this.setData({
          shopDiscount: shopDiscount,
        })
      }
    },
    //获取快递描述
    getTransportDesc: function(res) {
      var result = ''
      var transportDescs = []
      const transportTypes = [
        {
          id: 1,
          name: 'Express',
          desc: '普通快递',
        },
        {
          id: 2,
          name: 'EMS',
          desc: 'EMS',
        },
        {
          id: 3,
          name: '平邮',
          desc: '平邮',
        },
        {
          id: 4,
          name: '京东速配',
          desc: '京东速配',
        },
        {
          id: 5,
          name: '京东自营',
          desc: '京东自营',
        },
      ]
      if ((res.DeliverType & 2) == 2) {
        res.TransportFormTypeList &&
          res.TransportFormTypeList.forEach(function(item) {
            transportTypes.forEach(function(type) {
              if (type.id == item) {
                if (type.desc == '普通快递') {
                  type.desc = '快递'
                }
                transportDescs.push(type.desc)
              }
            })
          })
      }
      if (transportDescs.length > 0 && (res.DeliverType & 1) == 1) {
        result = [transportDescs.join('/'), '自提'].join('/')
      }
      if (transportDescs.length > 0 && (res.DeliverType & 1) != 1) {
        result = transportDescs.join('/')
      }
      if (transportDescs.length == 0 && (res.DeliverType & 1) == 1) {
        result = '自提'
      }
      this.setData({
        delivertypeName: result,
      })
    },
    //获取商户券
    getShopCoupon: function() {
      let self = this
      var shopids = []
      shopids.push(self.data.shopdetail.ShopID)
      var postData = {
        shopIds: shopids,
        productIds: [self.data.id],
      }
      common.invokeAPI(api.ApiRootUrl_Shopping + 'Promotion/GetReceiveCouponList?_mid=' + getApp().globalData.mallId, postData, {
        successCallback: function(res) {
          if (res != null && res.d != null && res.d.length > 0) {
            res.d.forEach(item => {
              item.priceClass = (item.Price + '').length >= 5 ? 'top-moneys' : 'top-money'
            })
            self.setData({
              promotionCouponList: res.d,
            })
          } else {
            self.setData({
              promotionCouponList: [],
            })
          }
        },
      })
    },
    //用户领取优惠券
    userGetCoupon: common.throttle(function(e) {
      let self = this
      var couponid = e.currentTarget.dataset.couponid
      common.invokeAPI(
        api.ApiRootUrl_Shopping +
          'Promotion/UserGetCoupon?_mid=' +
          getApp().globalData.mallId +
          '&id=' +
          couponid +
          '&openid=' +
          common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        {},
        {
          successCallback: function(res) {
            if (res != null && res.m == 1) {
              self.getShopCoupon()
              common.showToast('领取成功')
            } else {
              var errTip = common.isNullOrEmpty(res.e) ? '领取失败' : res.e
              common.showToast(errTip)
            }
          },
          errorCallback: function(res) {
            var errTip = common.isNullOrEmpty(res.e) ? '领取失败' : res.e
            common.showToast(errTip)
          },
        }
      )
    }),

    backToPre: function() {
      this.setData({
        pinTuanEndShow: false,
      })
    },
    backToHome: function() {
      common.goRoutePage(getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId, 'reLaunch')
    },
    //单独获取优惠接口
    async getDetailPromotionList() {
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          `${api.ApiRootUrl_Shopping}product/get/promotion`,
          {
            MallID: getApp().globalData.mallId,
            ProductID: this.data.id,
            Version: 2,
          },
          {
            successCallback: (res)=> {
              if (res?.d?.PromotionTypeList?.length) {
                this.setData({
                  newPromotonList: res.d.PromotionTypeList,
                })
              }
              resolve();

            },
            errorCallback: function(error) {
              reject();
            },
          }
        )
      });
      
    },
    //获取商品详情
    async getdetail () {
      await this.getDetailPromotionList()
      await this.getDetailAsyn()
    },
   async getDetailAsyn(){
      let self = this
      wx.showLoading({
        title: '加载中',
      })
      var postData = {
        id: self.data.id,
        mallId: getApp().globalData.mallId,
        supportSeckill: true,
        supportGA: true,
        Version: 2,
      }
      let seckillID = this.data.seckillID
      let GAID = this.data.GAID
      let propertyValueIds = this.data.propertyValueIds
      let url = api.ApiRootUrl_Shopping + 'product/get/detail'

      if (!common.isNullOrEmpty(seckillID)) {
        postData.seckillID = seckillID
      }
      if (!common.isNullOrEmpty(GAID)) {
        postData.gaID = GAID
      }
      if (!common.isNullOrEmpty(this.data.gorderID)) {
        postData.gOrderID = this.data.gorderID
      }
      if (!common.isNullOrEmpty(propertyValueIds)) {
        postData.propertyValueIds = propertyValueIds
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res != null && res.d != null) {
            res.d.PropertyValueList = (res.d.PropertyValueList??=[]).map(item=>{
              if(item.PropertyImg){
                item.PropertyImgFormat = common.formatImgUrl(item.PropertyImg)
              }
              return item
            })
          }
          self.dealdetaildata(res)
          if (
            !!self.data.gorderID &&
            self.data.gorderID > 0 &&
            !(!!res.d.OrderTradeID && res.d.OrderTradeID > 0) &&
            !!self.data.sharedata &&
            !('btnnewtype' in self.data.sharedata)
          ) {
            //分享过来的
            self.data.pindata.gorderid = self.data.gorderID
            self.setData({
              showPinInforAlert: true, //参加拼团的信息
              pindata: self.data.pindata,
            })
          }
        },
        errorCallback: function(res) {
          wx.hideLoading()
          if (res.m == 8020) {
            self.dealdetaildata(res)
            self.setData({
              pinTuanEndShow: true,
            })
            return
          }
          if (res.m == 800) {
            //self.dealdetaildata(res);
            self.setData({
              errorTipsShow: true,
              errorTips: common.isNullOrEmpty(res.e) ? '该商品已经下架或删除' : res.e,
            })
            return
          }
          common.showToast(res.e)
          wx.navigateBack({
            delta: 10000,
          })
          self.setData({
            memberLimitData: {
              isCanBuy: true,
            },
          })
        },
      })
    },
    addActiveMark(skuData) {
      skuData.isShowActiveMark = false //是否展示 活动标签
      if (skuData.IsInSeckill || skuData.OnDisType == 1) {
        skuData.isShowActiveMark = true
        skuData.activeMarkData = [] //{ tit: '', subtit: '' }
        if (skuData.OnDisType == 1) {
          skuData.activeMarkData.push({ tit: '推广', subtit: '该商品正在参与“小分享，赚大钱”活动' })
          // skuData.activeMarkData.tit = '推广'
          // skuData.activeMarkData.subtit = '该商品正在参与“小分享，赚大钱”活动'
        } else {
          skuData.activeMarkData.push({ tit: '秒杀', subtit: '该商品参与秒杀活动，不与其他优惠同享' })
          // skuData.activeMarkData.tit = '秒杀'
          // skuData.activeMarkData.subtit = '该商品参与秒杀活动，不与其他优惠同享'
        }
      }
      return skuData
    },
    dealdetaildata: function(res) {
      let self = this
      if (res != null && res.d != null) {
        var data = res.d
        //拼团直接跳转到订单详情页
        if (!!data.OrderTradeID && data.OrderTradeID > 0 && !!self.data.sharedata && !('btnnewtype' in self.data.sharedata)) {
          let orderhref = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/Order/Detail?orderTradeId=' + data.OrderTradeID
          common.goRoutePage(orderhref, 'reLaunch')
        }
        //设置商户优惠
        self.setShopDiscount(data)
        self.getTransportDesc(data)
        var urlold = 'i1.mallcoo.cn/'
        data.Desc = common.formatRichText(data.Desc)
        var swiperList = data.PhotoList

        //urlType 表示 1 图片 2 video
        let urlnew = ''
        for (var i in swiperList) {
          let url = swiperList[i].Url
          if (url.indexOf(urlold) != -1) {
            url = url.substring(url.indexOf(urlold) + urlold.length)
          }
          if (i == 0) {
            urlnew = url
          }
          swiperList[i].Url = common.formatImgUrl(url, 750, 750, 4, 80, 'jpg')
          swiperList[i].urlType = 1
        }
        data.SellingPoints = common.isNullOrEmpty(data.SellingPoints) ? '' : data.SellingPoints
        data.VideoUrl = data.VideoUrl
        if (!common.isNullOrEmpty(data.VideoUrl)) {
          if (common.isNullOrEmpty(swiperList)) {
            swiperList = []
          }
          self.setData({
            showVideoMark: true,
            showCoverImg: true,
            showPoster: true,
          })
          swiperList.splice(0, 0, { Url: data.VideoUrl, urlType: 2 })
        }
        data.PhotoList = swiperList
        data.PhotoDefault = common.formatImgUrl(urlnew, 160, 160, 0, 80, 'png')
        let shareImageurl = data.SharePhoto
        if (!common.isNullOrEmpty(data.SharePhoto)) {
          if (shareImageurl.indexOf(urlold) != -1) {
            shareImageurl = shareImageurl.substring(shareImageurl.indexOf(urlold) + urlold.length)
          }
          data.SharePhoto = common.formatImgUrl(shareImageurl, 500, 400, 0, 80, 'jpg')
        }
        data.shareimge = common.formatImgUrl(urlnew, 500, 400, 0, 80, 'jpg')
        var price = 0
        var point = 0
        var marketPrice = 0
        var strPriceOrPoint = ''
        var skuList = data.SkuList
        let pindata = self.data.pindata
        pindata.id = self.data.id
        pindata.propertyValueIds = self.data.propertyValueIds
        pindata.fx = self.data.fx
        pindata.room_id = self.data.room_id
        pindata.defaultimage = data.PhotoDefault
        pindata.distributerNo = self.data.distributerNo
        pindata.daid = self.data.daid
        pindata.disProptertyID = self.data.disProptertyID
        pindata.HasQtyLimit = data.HasQtyLimit
        pindata.QtyLimitDesc = data.QtyLimitDesc
        pindata.pageURL = self.pageUrl
        self.setData({
          pindata: pindata,
        })
        if (skuList && skuList.length > 0) {
          for (var i = 0; i < skuList.length; i++) {
            if (skuList[i].HasSeckillPreview) {
              skuList[i].secPreTime = common.dateFormat(skuList[i].SeckillPreviewBeginTime, 'MM月dd日 HH:mm')
            }
            if (skuList[i].isDefault) {
              skuList[i].SkuPrice = parseFloat(skuList[i].SkuPrice)
              skuList[i].Bonus = parseFloat(skuList[i].Bonus)
              skuList[i].MarketPrice = skuList[i].MarketPrice
              let sellnum = self.data.sellnum > 0 ? self.data.sellnum : 1
              var allpricie = sellnum * skuList[i].SkuPrice
              var allbons = sellnum * skuList[i].Bonus
              self.setData({
                skuInfoBoxTemp: self.addActiveMark(skuList[i]),
                allprice: {
                  price: allpricie.toFixed(2),
                  bouns: allbons.toFixed(0),
                },
              })
              //拼团
              if (skuList[i].OnGroupingType == 1) {
                let sellnum = self.data.sellnum > 0 ? self.data.sellnum : 1
                var pintuanprice = sellnum * skuList[i].GroupSalePrice
                var pintuanPoint = sellnum * skuList[i].GroupPoint
                let pindata = self.data.pindata
                pindata.GAID = skuList[i].GAID

                self.setData({
                  pinAllPrice: {
                    price: pintuanprice.toFixed(2),
                    bouns: pintuanPoint.toFixed(0),
                  },
                  pindata: pindata,
                  pintuanIng: true,
                })
              }
            }
          }
        }

        if (data.HasQtyLimit) {
        }
        self.setData({
          maxLimit: data.QtyLimit,
        })
        if (data.StoreCount <= self.data.maxLimit) {
          self.setData({
            maxLimit: data.StoreCount,
            //islimite: true,
          })
        }
        var url = data.PhotoDefault
        if (url.indexOf(urlold) != -1) {
          url = url.substring(url.indexOf(urlold) + urlold.length)
        }

        self.setData({
          isshow: true,
          preSaleOpened: data.IsUserSaleRemind,
          hasPreSale: data.IsOpenSaleRemind,
          preSaleEnd: false,
          defauleimage: data.PhotoDefault,
        })

        self.setData({
          shopdetail: data,
          title: data.Name,
        })
        if (data.IsOpenSaleRemind) {
          clearInterval(self.data.setTimeIntervalPre)
          self.setData({
            intervalStartedPre: false,
            presaleTime: common.dateFormat(data.OnSaleTime, 'yyyy/MM/dd HH:mm:ss'),
          })
          self.getServerTime('preSale')
        }
        self.initAttributeData(data.PropertyValueList, data.SkuList)
        //设置默认规则自动选中
        self.setDefaultSku(res.d.SkuList, res.d.PropertyValueList)
        self.getShop()
        console.log(this.data.skuInfoBoxTemp,'skuInfoBoxTemp')
      }
    },
    //处理秒杀/拼团与优惠活动混合展示
    handlePormotionFix(promotionTypeList) {
      let self = this
      let skutempledata = self.data.skuInfoBoxTemp
      const fixArr = []
      promotionTypeList.forEach(item => {
        if (skutempledata.OnGroupingType == 1 || skutempledata.IsInSeckill) {
          //只保留积分抵现/会员权益
          if ([2010,900].includes(item.PromotionType)) {
            if (
              (skutempledata.IsInSeckill && item.FoldCatetoryList.includes(100)) ||
              (skutempledata.OnGroupingType == 1 && item.FoldCatetoryList.includes(500))
            ) {
              fixArr.push(item)
            }
          }
        } else {
          fixArr.push(item)
        }
      })

      return fixArr
      //判断当前选中的sku 是否为拼团或者秒杀,拼团秒杀与积分抵现是否展示根据FoldCatetoryList是否包含拼团500秒杀100
      // if (skutempledata.OnGroupingType == 1 || skutempledata.IsInSeckill) {
      //   //只保留几分抵现
      //   if (
      //     !(
      //       itemPro.PromotionType == 900 &&
      //       ((skutempledata.IsInSeckill && itemPro.FoldCatetoryList.includes(100)) ||
      //         (skutempledata.OnGroupingType == 1 && itemPro.FoldCatetoryList.includes(500)))
      //     )
      //   ) {
      //     return
      //   }
      // }
    },
    //处理优惠活动
    handlemarktingF() {
      let self = this
      let data = this.data.shopdetail
      data.promotionNewArray = []
      data.discountStr = ''
      // 有优惠去获取商户的券
      if (self.data.newPromotonList?.length && common.isLogin()) {
        var discountStr = ''
        var discountID = []
        var medalStr = ''
        var medalID = []
        var couponarry = []
        var pointsCash = { show: false }
        var memberProStr = ''//会员权益
        var memberProIDS = []
        //判断当前选中的sku 是否为拼团或者秒杀
        let fixarr = self.handlePormotionFix(self.data.newPromotonList)
        for (var promotion in fixarr) {
          var itemPro = fixarr[promotion]
          if (itemPro.PromotionType == 200) {
            couponarry.push(itemPro)
          }
          //  //满减优惠新增  以及勋章需要具体到SKU
          let promotionIsContainNowSKU = itemPro.Extent?.PropertyValueIds.findIndex(items => {
            return self.data.skuInfoBoxTemp.PropertyValueIds == items
          })
          if (itemPro?.Extent?.IsAll || promotionIsContainNowSKU > -1) {
            if (itemPro.PromotionType == 300) {
              discountStr += itemPro.PromotionName
              discountID.push(itemPro.RefId)
            }
            if (itemPro.PromotionType == 600) {
              medalStr += itemPro.PromotionName
              medalID.push(itemPro.RefId)
            }
          }
          if (itemPro.PromotionType == 900) {
            pointsCash = { ...itemPro, show: true }
          }
          //会员权益
          if (itemPro.PromotionType == 2010) {
            memberProStr += itemPro.PromotionName
            memberProIDS.push(itemPro.RefId)          }
        }
        let widthc = 560 * (wx.getSystemInfoSync().windowWidth / 750)
        if (couponarry.length > 0) {
          data.promotionNewArray.push({ type: 200, title: '领券', content: couponarry.slice(0, 3), widthcouponClass: `width:${widthc}px`, suba: [] })
        }
        let promotionPopArray = []
        if (discountStr != '') {
          data.promotionNewArray.push({ type: 300, title: '满减', content: discountStr, widthcouponClass: `width:${widthc}px` })
          promotionPopArray.push({
            title: '满减',
            showIcon: true,
            showIconTips: true,
            iconName: '凑',
            content: discountStr,
            url: `${self.domain}a/shopping/${getApp().globalData.mallId}/product/list?refids=${JSON.stringify(discountID)}&refType=1`,
          })
        }
        if (medalStr != '') {
          medalStr = medalStr.replace(/\\n/g, '\n')
          data.promotionNewArray.push({
            type: 600,
            title: '勋章',
            content: medalStr,
            widthcouponClass: `width:${widthc}px`,
          })
          promotionPopArray.push({
            title: '勋章',
            content: medalStr,
            url: `${self.domain}a/shopping/${getApp().globalData.mallId}/product/list?refids=${JSON.stringify(medalID)}&refType=10`,
          })
        }
        if (pointsCash.show) {
          //积分抵现
          data.promotionNewArray.push({
            type: 900,
            title: '积分抵现',
            content: pointsCash.PromotionName,
            widthcouponClass: `width:${widthc}px`,
          })
          promotionPopArray.push({
            title: '积分抵现',
            showIcon: true,
            showIconTips: false,
            iconName: '抵',
            content: pointsCash.PromotionName,
            url: `${self.domain}a/shopping/${getApp().globalData.mallId}/product/list?refids=${JSON.stringify([pointsCash.RefId])}&refType=20`,
          })
        }
        if(memberProStr !=''){
          data.promotionNewArray.push({ type: 2010, title: '会员权益', content: memberProStr, widthcouponClass: `width:${widthc}px` })
          promotionPopArray.push({
            title: '会员权益',
            showIcon: false,
            showIconTips: true,
            iconName: '会员权益',
            content: memberProStr,
            url: `${self.domain}a/shopping/${getApp().globalData.mallId}/product/list?refids=${JSON.stringify(memberProIDS)}&refType=30`,
          })
        }
        data.promotionPopArray = promotionPopArray

        if (couponarry.length > 0) {
          this.getShopCoupon()
          data.showcoupontips = true
        }
        this.setData({
          shopdetail: data,
        })
      }
    },
    //判断显示拼团还是 秒杀
    judgeShowPinOrSkill: function() {
      let self = this
      let skutempledata = self.data.skuInfoBoxTemp
      let showPrice = 0
      let showPoint = 0
      if (skutempledata.OnGroupingType == 1) {
        //正在拼团
        skutempledata.showOnActiveTime = true
        skutempledata.showPreviewActiveTime = false
        skutempledata.onactiveTime = skutempledata.GroupETime
        showPrice = skutempledata.GroupSalePrice
        showPoint = skutempledata.GroupPoint
      } else if (skutempledata.IsInSeckill) {
        //正在秒杀
        skutempledata.showOnActiveTime = true
        skutempledata.showPreviewActiveTime = false
        skutempledata.onactiveTime = skutempledata.SeckillEndTime
        showPrice = skutempledata.SkuPrice
        showPoint = skutempledata.Bonus
      } else {
        if (skutempledata.HasSeckillPreview && skutempledata.OnGroupingType == 2) {
          //秒杀拼团预告
          let sekilltime = +new Date(common.dateFormat(skutempledata.SeckillPreviewBeginTime, 'yyyy/MM/dd HH:mm:ss'))
          let groupTime = +new Date(common.dateFormat(skutempledata.GroupSTime, 'yyyy/MM/dd HH:mm:ss'))
          skutempledata.showPreviewActiveTime = true
          skutempledata.showOnActiveTime = false
          if (sekilltime > groupTime) {
            skutempledata.onactiveTime = skutempledata.GroupSTime
            skutempledata.showgroupPreview = true
            showPrice = skutempledata.GroupSalePrice
            showPoint = skutempledata.GroupPoint
          } else {
            skutempledata.onactiveTime = skutempledata.SeckillPreviewBeginTime
            skutempledata.showskillPreview = true
            showPrice = skutempledata.SeckillPreviewPrice
            showPoint = skutempledata.SeckillPreviewPoints
          }
        } else {
          if (skutempledata.HasSeckillPreview) {
            skutempledata.onactiveTime = skutempledata.SeckillPreviewBeginTime
            skutempledata.showskillPreview = true
            skutempledata.showPreviewActiveTime = true
            skutempledata.showOnActiveTime = false
            showPrice = skutempledata.SeckillPreviewPrice
            showPoint = skutempledata.SeckillPreviewPoints
          }
          if (skutempledata.OnGroupingType == 2) {
            skutempledata.showPreviewActiveTime = true
            skutempledata.showOnActiveTime = false
            skutempledata.onactiveTime = skutempledata.GroupSTime
            skutempledata.showgroupPreview = true
            showPrice = skutempledata.GroupSalePrice
            showPoint = skutempledata.GroupPoint
          }
        }
      }
      skutempledata.showPrice = showPrice
      skutempledata.showPoint = showPoint
      self.setData({
        skuInfoBoxTemp: self.addActiveMark(skutempledata),
        intervalStarted: false,
      })
      clearInterval(self.data.setTimeInterval)
      if (skutempledata.showOnActiveTime || skutempledata.showPreviewActiveTime) {
        // clearInterval(self.data.setTimeInterval)
        self.getServerTime()
      }
    },
    async preSaleBtn(e) {
      let self = this
      const result = await this.requestSubscribeMessageByMsgkey(405)
      self.submitNew(result)
    },
    submitNew(applyId) {
      let self = this
      let postURL = `UserInfo/ProductSaleRemind?_mid=${getApp().globalData.mallId}&productId=${self.data.id}&msgAuthApplyId=${applyId}`
      let toastStr = ''
      let toastStrFail = ''
      if (self.data.preSaleOpened) {
        postURL = `UserInfo/ProductSaleRemindCancel?_mid=${getApp().globalData.mallId}&productId=${self.data.id}`
        toastStr = '已关闭开售提醒功能'
        toastStrFail = '关闭开售功能失败，请重试'
      } else {
        toastStr = '成功开启开售提醒功能'
        toastStrFail = '开启开售功能失败，请重试'
      }

      common.invokeAPI(
        api.ApiRootUrl_Shopping + postURL,
        {},
        {
          successCallback: function(res) {
            if (!!res && res.m == 1) {
              self.setData({
                preSaleOpened: !self.data.preSaleOpened,
              })
              common.showToast(toastStr)
            } else {
              common.showToast(toastStrFail)
            }
          },
          errorCallback(res) {
            common.showToast(toastStrFail)
          },
        }
      )
    },

    //处理定时器
    handleInterval: function() {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    //处理定时器
    handleIntervalPre: function() {
      if (this.data.intervalStartedPre) {
        return
      }
      this.setData({
        intervalStartedPre: true,
      })
      //todo 开启定时器
      this.timeIntervalPre()
    },
    timeIntervalPre: function() {
      console.log(JSON.stringify(this.data.skuInfoBoxTemp))
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countdownPre()
      }, 1000)
      self.setData({
        setTimeIntervalPre: setTimeInterval,
      })
    },
    timeInterval: function() {
      console.log(JSON.stringify(this.data.skuInfoBoxTemp))
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    countdownPre() {
      let self = this
      let time = self.data.presaleTime
      let strtime = {}
      let now = self.data.serverTimePre
      let end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      if (now < end) {
        var leftTime = parseInt((end - now) / 1000)
        var s = leftTime % 60 //秒
        var m = parseInt((leftTime / 60) % 60) //分
        var h = parseInt((leftTime / 3600) % 24) //小时
        var d = parseInt(leftTime / 86400)
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = '0' + s
        }
        if (m < 10) {
          m = '0' + m
        }
        now += 1000
        strtime = {
          day: d,
          hour: h,
          min: m,
          sec: s,
        }
      } else {
        clearInterval(self.data.setTimeIntervalPre)
        self.setData({
          intervalStartedPre: false,
          preSaleEnd: true,
          strtime: {
            day: '0',
            hour: '00',
            min: '00',
            sec: '00',
          },
        })
        self.getdetail()
      }
      self.setData({
        surTimePre: strtime,
        serverTimePre: now,
      })
    },
    //倒计时处理
    countdown: function() {
      //obj:dom对象 end:过期时间
      let self = this
      let skudata = self.data.skuInfoBoxTemp
      let time = skudata.onactiveTime
      let now = self.data.serverTime
      if (common.isNullOrEmpty(time)) {
        clearInterval(self.data.setTimeInterval)
        return
      }
      let end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      let strtime = {}
      if (now < end) {
        var leftTime = parseInt((end - now) / 1000)
        var s = leftTime % 60 //秒
        var m = parseInt((leftTime / 60) % 60) //分
        var h = parseInt((leftTime / 3600) % 24) //小时
        var d = parseInt(leftTime / 86400)
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = '0' + s
        }
        if (m < 10) {
          m = '0' + m
        }
        now += 1000
        if (skudata.showPreviewActiveTime) {
          var iday = self.time2(common.dateFormat(time, 'yyyyMMddHHmmss'))
          strtime.type = 1
          if (iday > 2) {
            strtime.str = iday + '天后开抢'
            clearInterval(self.data.setTimeInterval)
          } else if (iday == 2) {
            strtime.str = '后天' + common.dateFormat(time, 'HH:mm') + '开抢'
            clearInterval(self.data.setTimeInterval)
          } else if (iday == 1) {
            strtime.str = '明天' + common.dateFormat(time, 'HH:mm') + '开抢'
            clearInterval(self.data.setTimeInterval)
          } else if (iday < 1) {
            strtime.type = 2
            strtime.str = '今天' + common.dateFormat(time, 'HH:mm') + '开抢'
            strtime.time = {
              hour: h,
              min: m,
              sec: s,
            }
          }
        }

        if (skudata.showOnActiveTime) {
          strtime = {
            day: d,
            hour: h,
            min: m,
            sec: s,
          }
        }
      } else {
        // if (skudata.showOnActiveTime ){
        clearInterval(self.data.setTimeInterval)
        // if(skudata.IsInSeckill){
        //   skudata.IsInSeckill = false;
        // }
        // if(skudata.OnGroupingType == 1){
        //   skudata.OnGroupingType = 0;
        // }
        // if(skudata.OnGroupingType == 2){
        //   skudata.OnGroupingType = 1;
        // }
        // }
        self.setData({
          intervalStarted: false,
          skuInfoBoxTemp: self.addActiveMark(skudata),
          surTime: {
            day: '0',
            hour: '00',
            min: '00',
            sec: '00',
          },
        })

        this.getdetail()
      }
      self.setData({
        surTime: strtime,
        serverTime: now,
      })
    },
    time2: function(data) {
      let self = this
      //需要计算的时间
      var date = data.toString()
      var year = date.substring(0, 4)
      var month = date.substring(4, 6)
      var day = date.substring(6, 8)
      var d1 = new Date(year + '/' + month + '/' + day)
      //服务器时间
      var dd = self.data.servertimeStr
      var y = dd.getFullYear()
      var m = dd.getMonth() + 1
      var d = dd.getDate()

      var d2 = new Date(y + '/' + m + '/' + d)
      var iday = parseInt(d1 - d2) / 1000 / 60 / 60 / 24
      return iday
    },

    //获取服务器时间
    getServerTime: function(type) {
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
              self.setData({
                serverTime: serverTime,
                serverTimePre: serverTime,
                intervalStartedPre: false,
                intervalStarted: false,
                servertimeStr: new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')),
              })
              if (type == 'preSale') {
                self.handleIntervalPre()
              } else {
                self.handleInterval()
              }
            }
          },
          errorCallback: function(res) {},
        }
      )
    },

    //获取商户信息
    getShop: function() {
      let self = this
      let sid = this.data.shopdetail.ShopID
      return new Promise(function(resolve, reject) {
        var url = api.ApiRootUrl_Shopping + 'shop/GetShop?_mid=' + getApp().globalData.mallId + '&sid=' + sid
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(res) {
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
                if (res.d.ShopFloorList != null && res.d.ShopFloorList.length > 0) {
                  floor = `${res.d.ShopFloorList[0].FloorName || ''} ${res.d.ShopFloorList[0].DoorNo || ''}`
                }
                res.d.Name = common.isNullOrEmpty(res.d.Name) ? '' : res.d.Name
                var gourl =
                  self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&parentName=' + res.d.Name + '&shopID=' + res.d.ID
                self.setData({
                  shopStatus: res.d.CloseType,
                  shopName: res.d.Name,
                  shopLogo: res.d.Logo,
                  shopFloor: floor.trim(),
                  shopTelphone: res.d.Telphone,
                  shoplisturl: gourl,
                })
                let its = self.data.showTelPopData.items
                let itsinde = self.handleItemsInclude(its, 'pho')
                if (res.d.OpenShopService) {
                  let img = common.isNullOrEmpty(res.d.ServicePhoto) ? '' : common.formatImgUrl(res.d.ServicePhoto)
                  let tit = common.isNullOrEmpty(res.d.ServiceTitle) ? '' : res.d.ServiceTitle
                  if (itsinde < 0) {
                    its.push({ type: 'pho', tit: res.d.ServiceTel, img: '', url: '' })
                    its.push({ type: 'img', tit: tit, img, url: '' })
                  }
                }
                let itsindex = self.handleItemsInclude(its, 'url')
                if (!common.isNullOrEmpty(res.d.QyWxKfUrl)) {
                  if (itsindex < 0) {
                    its.push({ type: 'url', tit: '企微客服', img: '', url: res.d.QyWxKfUrl })
                  }
                }
                self.setData({
                  ['showTelPopData.items']: its,
                })
                resolve()
              }
            },
          }
        )
      })
    },
    callPhone: function(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.tel, //仅为示例，并非真实的电话号码
      })
    },
    //获取登录人信息
    getUserInfo: function() {
      let self = this
      var url = api.ApiRootUrl_User + 'user/GetUserAndMallCard'
      var data = {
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
                userAvatar: res.d.Avatar || getApp().globalData.defaultImgUrl,
                userNickName: res.d.NickName,
              })
            }
            resolve()
          },
        })
      })
    },

    //获取商场自定义商城名称
    getMallCustomName: function() {
      let self = this
      return new Promise(function(resolve, reject) {
        common.invokeAPI(
          api.ApiRootUrl_Shopping + 'Config/GetMallCustomName?_mid=' + getApp().globalData.mallId,
          {},
          {
            successCallback: function(res) {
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
            errorCallback: function(res) {
              self.setData({
                mallTitle: '到家电商',
              })
              resolve()
            },
          }
        )
      })
    },

    getCommentList: function() {
      let self = this
      var url = api.ApiRootUrl_Shopping + 'Comment/GetList?_mid=' + getApp().globalData.mallId + '&productID=' + this.data.id + '&pi=1&ps=10'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(result) {
            if (result.m == 1) {
              if (result.d && result.d.length > 0) {
                let detail = result.d[0]
                let count = detail.Count
                let countTxt = count
                if (count > 100 && count < 10000) {
                  let num = parseInt(count / 100) * 100
                  countTxt = num + '+'
                }
                if (count >= 10000) {
                  let num = count / 10000
                  num = Math.floor(num * 10) / 10
                  countTxt = num + 'W+'
                }
                detail.countTxt = countTxt
                if (common.isNullOrEmpty(detail.Avatar)) {
                  detail.Avatar = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/user-avatar.png'
                } else {
                  let avatar = self.getUrl(detail.Avatar)
                  detail.Avatar = common.getAvatar(avatar, 80, 80)
                }
                if (detail.PhotoList && detail.PhotoList.length > 0) {
                  for (var i in detail.PhotoList) {
                    let url = self.getUrl(detail.PhotoList[i].Url)
                    detail.PhotoList[i].Url = common.formatImgUrl(url)
                  }
                }
                let name = detail.NickName
                if (name.length > 1) {
                  if (name.length == 2) {
                    let end = name.substr(name.length - 1, 1)
                    name = name.replace(new RegExp('(.*)' + end), '$1*')
                  } else {
                    let start = name.substr(0, 1)
                    let end = name.substr(name.length - 1, 1)
                    name = start + '**' + end
                  }
                }
                detail.CommentTime = common.dateFormat(detail.CommentTime, 'yyyy-MM-dd')
                detail.NickName = name
                if (common.isNullOrEmpty(detail.Content)) {
                  detail.Content = '此用户未填写评价内容'
                }
                if (detail.Score <= 2) {
                  detail.scoreTxt = '非常差'
                } else if (detail.Score <= 4) {
                  detail.scoreTxt = '较差'
                } else if (detail.Score <= 6) {
                  detail.scoreTxt = '一般'
                } else if (detail.Score <= 8) {
                  detail.scoreTxt = '不错'
                } else if (detail.Score <= 10) {
                  detail.scoreTxt = '非常好'
                }

                self.setData({
                  commentShow: true,
                  comment: detail,
                })
              } else {
                self.setData({
                  commentShow: false,
                })
              }
            } else {
              self.setData({
                commentShow: false,
              })
            }
          },
          errorCallback: function(res) {
            self.setData({
              commentShow: false,
            })
          },
        }
      )
    },

    getUrl: function(url) {
      var urlold = 'i1.mallcoo.cn/'
      if (url.indexOf(urlold) != -1) {
        url = url.substring(url.indexOf(urlold) + urlold.length)
      }
      return url
    },

    //商户列表跳转
    openShop: function() {
      let url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?shopID=' + this.data.shopdetail.ShopID
      common.goRoutePage(url)
    },

    //处理商品规格
    initAttributeData: function(attrl, skul) {
      let self = this
      if (!attrl) {
        return
      }
      var num = 1
      var attributesarr = []
      //计算sku选择数据
      var skuarr = self.data.shopdetail.SkuList
      for (var i = 0; i < attrl.length; i++) {
        var arr = attrl[i]
        var index = 0
        var needpush = false //去除没有sku 的标签
        let skuMatchedItem = skuarr.find(function(item) {
          return item.PropertyValueIds.indexOf(arr.ID) != -1
        })
        
        for (var m in skuarr) {
          if (skuarr[m].PropertyValueIds.indexOf(arr.ID) != -1) {
            needpush = true
          }
        }
        if (needpush) {
          for (var j in attributesarr) {
            if (attributesarr[j].ai == arr.PropertyID) {
              index = j
            }
          }
          if (attributesarr.length > 0 && attributesarr[index].ai == arr.PropertyID) {
            attributesarr[index].pp.push({
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
              infor: [],
              StoreCount: skuMatchedItem ? skuMatchedItem.StoreCount : 0
            })
            attributesarr[index].ids.push({
              id: arr.ID,
              infor: [],
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
            })
          } else {
            attributesarr.push({
              ai: arr.PropertyID,
              an: arr.PropertyName,
              pp: [],
              ids: [],
            })
            attributesarr.length != 1 ? index++ : ''
            attributesarr[index].pp.push({
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
              StoreCount: skuMatchedItem ? skuMatchedItem.StoreCount : 0
            })
            attributesarr[index].ids.push({
              id: arr.ID,
              infor: [],
              avi: arr.ID,
              pn: arr.PropertyValue,
              img: arr.PropertyImg,
            })
          }
        }
      }
      var index = 0
      for (var i = 0; i < attributesarr.length; i++) {
        var secdata = attributesarr[i].pp
        var idsecd = attributesarr[i].ids
        for (var g in secdata) {
          var iscontainid = false
          var inforpushArray = []
          var idsg = secdata[g].avi
          for (var j in skuarr) {
            var proidia = skuarr[j].PropertyValueIds
            if (attributesarr.length < 2 && proidia.indexOf(idsg) != -1) {
              inforpushArray = attributesarr[0].pp
            }
            if (proidia.indexOf(idsg) != -1 && attributesarr.length > 1) {
              //有两种规格不销售的时候删除
              var indexi
              if (i == 1) {
                indexi = 0
              }
              if (i == 0) {
                indexi = 1
              }
              var ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
              for (var m in ppArray) {
                var secids = ppArray[m].avi
                if (proidia.indexOf(secids) != -1) {
                  ppArray[m].canSelected = true
                  inforpushArray.push(ppArray[m])
                }
              }
            }
          }
          idsecd[g].infor = inforpushArray
        }
      }
      if (attributesarr.length > 1) {
        for (var i = 0; i < attributesarr.length; i++) {
          var idsecd = attributesarr[i].ids
          var indexi
          if (i == 1) {
            indexi = 0
          }
          if (i == 0) {
            indexi = 1
          }
          var ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
          for (var m in ppArray) {
            var secids = ppArray[m].avi
            for (var w in idsecd) {
              var iscontain = false
              var inforArray = idsecd[w].infor
              for (var p in inforArray) {
                var inforAvi = inforArray[p].avi
                if (inforAvi == secids) {
                  iscontain = true
                }
                if (p == inforArray.length - 1 && !iscontain) {
                  ppArray[m].canSelected = false
                  inforArray.push(ppArray[m])
                }
              }
              idsecd[w].infor = inforArray.sort(self.compare('avi'))
            }
          }
        }
      }
      self.setData({
        attributes: attributesarr,
        copyattributes: attributesarr,
      })
    },
    compare: function(property) {
      return function(a, b) {
        var value1 = a[property]
        var value2 = b[property]
        return value1 - value2
      }
    },
    //设置默认规则自动选中
    setDefaultSku: function(skuData, propertyValueData) {
      let self = this
      var defaultSku = null
      for (var i = 0; i < skuData.length; i++) {
        if (skuData[i].isDefault) {
          defaultSku = skuData[i]
          break
        }
      }
      if (defaultSku == null) {
        return
      }
      defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.QtyLimit = common.isNullOrEmpty(defaultSku.QtyLimit) ? defaultSku.StoreCount : defaultSku.QtyLimit
      defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
      self.data.pindata.propertyValueIds = defaultSku.PropertyValueIds
      var proidArray = defaultSku.PropertyValueIds.split(',')
      if (defaultSku != null && !!defaultSku.PutInIDList && defaultSku.PutInIDList.length > 0) {
        let quanList = defaultSku.PutInIDList.map(item => {
          return {
            ID: item,
            showCustomText: true,
            quanText: 'X1',
          }
        })
        defaultSku.customQuanData = {
          maxDisplay: '', //最大展示条数
          quanList,
        }
      }
      self.setData({
        skuInfoBoxTemp: self.addActiveMark(defaultSku),
        chooseIdarr: proidArray,
        pindata: self.data.pindata,
      })
      //if(self.data.pintuanIng){
      self.selectComponent('#pintuanmc').getPinTuanOrderSummary()
      //}
      self.selectedDeal(proidArray, '')
      self.checkLimit() //查询限购条件
      self.handlemarktingF() //处理优惠活动勋章等因为勋章颗粒为SKU需要切换Sku后显示
      self.judgeShowPinOrSkill()
    },

    //处理选中的id
    chooseid: function(chooseidarr, arr) {
      let self = this
      var proidArray = chooseidarr
      var indexarr = 0
      var skuNameStr = ''
      for (var i = 0; i < proidArray.length; i++) {
        var proid = parseInt(proidArray[i])
        for (var j = 0; j < arr.length; j++) {
          var arr1 = arr[j]
          if (arr1.avi == proid) {
            indexarr = j
            skuNameStr = arr1.pn
            break
          }
        }
      }
      return {
        id: indexarr,
        skuNameStr: skuNameStr,
      }
    },
    // 选中商品处理
    selectedDeal: function(chooseidarr, nowselectindex, nowid) {
      let self = this
      var proidArray = chooseidarr
      var arr = self.data.attributes
      var indexarr = []
      var skuNameStr = []
      var skuone = self.data.skuone
      var skutwo = self.data.skutwo
      var nowindex = []
      if (!common.isNullOrEmpty(nowid)) {
        nowindex = self.checkID(nowselectindex, nowid)
      }
      if (nowselectindex[0] == 0) {
        if (!common.isNullOrEmpty(skuone[nowindex[1]].img)) {
          self.setData({
            defauleimage: common.formatImgUrl(skuone[nowindex[1]].img, 160, 160, 0, 80, 'png'),
          })
        }
        skutwo = JSON.parse(JSON.stringify(arr[0].ids[nowindex[1]].infor))
        if (chooseidarr[nowselectindex[0]] == 0) {
          skutwo.forEach(function(item) {
            if (!item.canSelected) {
              item.canSelected = true
            }
          })
          if (self.data.attributes[0].allSelect) {
            skuone.forEach(function(item) {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
          }
        }
        var datanow = self.chooseid(chooseidarr, skutwo)
        if (arr.length > 1) {
          skuNameStr = [skuone[nowselectindex[1]].pn, datanow.skuNameStr]
          indexarr = [nowselectindex[1], datanow.id]
        }
      }
      if (nowselectindex[0] == 1) {
        skuone = JSON.parse(JSON.stringify(arr[1].ids[nowindex[1]].infor))
        // if (!common.isNullOrEmpty(skuone[nowselectindex[1]].img)) {
        // 	self.setData({
        // 		defauleimage: common.formatImgUrl(skuone[nowselectindex[1]].img, 80, 80, 0, 100, 'png'),
        // 	})
        // }
        //如果关联规格全部没选中则当前规格可全部选中
        if (chooseidarr[nowselectindex[0]] == 0) {
          skuone.forEach(function(item) {
            if (!item.canSelected) {
              item.canSelected = true
            }
          })
          if (self.data.attributes[0].allSelect) {
            skutwo.forEach(function(item) {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
          }
        }
        var datanow = self.chooseid(chooseidarr, skuone)
        skuNameStr = [datanow.skuNameStr, skutwo[nowselectindex[1]].pn]
        indexarr = [datanow.id, nowselectindex[1]]
      }
      if (nowselectindex == '' || arr.length < 2) {
        for (var i = 0; i < proidArray.length; i++) {
          var proid = parseInt(proidArray[i])
          for (var j = 0; j < arr.length; j++) {
            var arr1 = arr[j].pp
            for (var k in arr1) {
              if (arr1[k].avi == proid) {
                indexarr.push(k)
                skuNameStr.push(arr1[k].pn)
                if (!common.isNullOrEmpty(arr1[k].img)) {
                  self.setData({
                    defauleimage: common.formatImgUrl(arr1[k].img, 160, 160, 0, 80, 'jpg'),
                  })
                }
                break
              }
            }
          }
        }
        skuone = arr.length > 1 ? arr[1].ids[indexarr[1]].infor : arr[0].ids //arr[1].ids[indexarr[1]].infor);
        skutwo = arr.length > 1 ? arr[0].ids[indexarr[0]].infor : []
      }
      self.setData({
        currentColor: indexarr,
        chooseStr: skuNameStr.join(';'),
        skuone: skuone,
        skutwo: skutwo,
      })
    },
    handleChooseArrayFit() {
      return this.data.chooseIdarr.findIndex(item => {
        return item == 0
      })
    },
    //商品规格选中处理
    aVSelected: function(choseidarr) {
      let self = this
      var proidstr = choseidarr.join(',')
      var arr = self.data.shopdetail.SkuList
      var defaultSku = null
      for (var i = 0; i < arr.length; i++) {
        var proid = arr[i].PropertyValueIds
        if (proidstr == proid) {
          defaultSku = arr[i]
          break
        }
      }
      if (
        defaultSku == null ||
        self.data.attributes[0].showTips ||
        self.data.attributes[0].allSelect ||
        self.data.attributes[0].showTips ||
        self.data.attributes[0].allSelect
      ) {
        self.setData({
          skuInfoBoxTemp: { notChoose: true },
        })
        return
      }
      if (self.data.attributes.length > 1) {
        var canContinue =
          self.data.attributes[0].showTips || self.data.attributes[0].allSelect || self.data.attributes[1].showTips || self.data.attributes[1].allSelect
        if (canContinue) {
          defaultSku.notChoose = true
        } else {
          defaultSku.notChoose = false
        }
      }
      defaultSku.countvalue =
        defaultSku.StoreCount < 1 ? 0 : defaultSku.StoreCount >= self.data.shopdetail.StartNum && self.data.gotoUrl != '' ? self.data.shopdetail.StartNum : 0
      defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
      self.data.pindata.propertyValueIds = defaultSku.PropertyValueIds
      if (defaultSku != null && !!defaultSku.PutInIDList && defaultSku.PutInIDList.length > 0) {
        let quanList = defaultSku.PutInIDList.map(item => {
          return {
            ID: item,
            showCustomText: true,
            quanText: 'X1',
          }
        })
        defaultSku.customQuanData = {
          maxDisplay: '', //最大展示条数
          quanList,
        }
      }
      self.setData({
        skuInfoBoxTemp: self.addActiveMark(defaultSku),
        pintuanIng: defaultSku.OnGroupingType == 1 ? true : false,
        pindata: self.data.pindata,
      })

      var allprice = self.data.sellnum * parseFloat(defaultSku.SkuPrice)
      var allbons = self.data.sellnum * parseFloat(defaultSku.Bonus)
      if (defaultSku.StoreCount < 1) {
        allbons = 0
        allprice = 0.0
      }
      if (self.data.sellnum < 1) {
        allbons = parseFloat(defaultSku.Bonus)
        allprice = parseFloat(defaultSku.SkuPrice)
      }

      self.setData({
        allprice: {
          price: allprice.toFixed(2),
          bouns: allbons.toFixed(0),
        },
      })
      if (defaultSku.OnGroupingType == 1) {
        var pinallprice = self.data.sellnum * parseFloat(defaultSku.GroupSalePrice)
        var pinallbons = self.data.sellnum * parseFloat(defaultSku.GroupPoint)
        if (self.data.sellnum < 1) {
          pinallprice = parseFloat(defaultSku.GroupSalePrice)
          pinallbons = parseFloat(defaultSku.GroupPoint)
        }
        self.setData({
          pinAllPrice: {
            price: pinallprice.toFixed(2),
            bouns: pinallbons.toFixed(0),
          },
        })
      }

      self.selectComponent('#pintuanmc').getPinTuanOrderSummary()
      self.judgeShowPinOrSkill()
    },
    //处理分秒显示
    dealtime: function(leftTime) {
      var s = leftTime % 60 //秒
      var m = parseInt((leftTime / 60) % 60) //分
      return (m < 10 ? '0' + m : m) + ':' + (s < 10 ? '0' + s : s)
    },
    //获取视频播放的时间进度
    getPlayTime: function(e) {
      let self = this
      var currenttime = e.detail.currentTime
      var alltime = e.detail.duration

      let sliderValue = (e.detail.currentTime / e.detail.duration) * 100
      this.setData({
        sliderValue: parseInt(sliderValue),
        playTimes: { nowtime: self.dealtime(parseInt(currenttime)), alltime: self.dealtime(parseInt(alltime)) },
      })
    },
    //进度条播放完成
    playComplete: function() {
      let self = this
      self.videoContext = wx.createVideoContext('video', self)
      if (self.data.isFullScreen) {
        self.videoContext.exitFullScreen() //退出全屏
      }
      self.setData({
        videoPlay: !self.data.videoPlay,
        playImage: 'https://i1.mallcoo.cn/sp_mall/63m1j608-7d16-4f1c-86a1-9c5020885b55.png',
        showCoverImg: true,
      })
    },
    playing: function(e) {
      let self = this
      //播放完成去掉封面展示

      self.setData({
        showPoster: false,
      })
    },
    playEnd: function(e) {
      let self = this
      self.videoContext = wx.createVideoContext('video', self)
      if (self.data.isFullScreen) {
        self.videoContext.exitFullScreen() //退出全屏
      }
      self.setData({
        showPoster: false,
      })
    },
    fullScreen: function(e) {
      let self = this
      var isFull = e.detail.fullScreen
      self.setData({
        isFullScreen: isFull,
      })
    },
    //播放与暂停按钮
    playvideoBtn: function() {
      let self = this
      self.videoContext = wx.createVideoContext('video')

      if (self.data.videoPlay) {
        self.videoContext.pause() //暂停播放
        self.setData({
          videoPlay: !self.data.videoPlay,
          playImage: 'https://i1.mallcoo.cn/sp_mall/63m1j608-7d16-4f1c-86a1-9c5020885b55.png',
        })
      } else {
        self.videoContext.play() //开始播放

        self.setData({
          videoPlay: !self.data.videoPlay,
          playImage: 'https://i1.mallcoo.cn/sp_mall/6emdj264-7b17-4d9e-acff-49ecd4f7a618.png',
          showCoverImg: false,
        })
      }
    },
    //静音按钮
    muteBtn: function() {
      let self = this
      // 是静音播放
      if (!self.data.videoMuted) {
        self.setData({
          mutedImage: 'https://i1.mallcoo.cn/sp_mall/69m0jb70-d996-45eb-bdac-7459f20a155b.png',
          videoMuted: !self.data.videoMuted,
        })
      } else {
        self.setData({
          mutedImage: 'https://i1.mallcoo.cn/sp_mall/60mej43c-ef03-4d63-9b6b-159e78bb0aa3.png',
          videoMuted: !self.data.videoMuted,
        })
      }
    },

    //  banner切换
    swiperChange: function(e) {
      let self = this
      this.setData({
        currentSwiper: e.detail.current,
      })

      if (self.data.shopdetail.PhotoList[e.detail.current].urlType == 2) {
      } else {
        let self = this
        self.videoContext = wx.createVideoContext('video')
        self.videoContext.pause() //暂停播放
      }
    },

    //  color选择
    checkcolor: function(e) {
      let self = this
      var defaultChooseIdArr = self.data.chooseIdarr
      var defaultChooseIndex = self.data.currentColor
      var nowdata = e.currentTarget.dataset.currentid
      var nowid = nowdata.avi
      var nowselectindex = e.currentTarget.dataset.current
      defaultChooseIdArr.splice(nowselectindex[0], 1, nowid)
      if (self.data.attributes.length > 1) {
        if (self.data.skuInfoBoxTemp.StoreCount < 0 || (!nowdata.canSelected && !self.data.skuInfoBoxTemp.notChoose) || !nowdata.canSelected) {
          return
        }
        if (nowselectindex[1] == defaultChooseIndex[nowselectindex[0]] && !self.data.attributes[nowselectindex[0]].showTips) {
          self.data.attributes[nowselectindex[0]].showTips = true
          // nowid = 0;
          defaultChooseIdArr[nowselectindex[0]] = 0
          self.data.currentColor[nowselectindex[0]] = -1
        } else {
          self.data.attributes[nowselectindex[0]].showTips = false
        }
        if (self.data.attributes[0].showTips && self.data.attributes[1].showTips) {
          self.data.attributes[0].allSelect = true
          self.data.attributes[1].allSelect = true
        } else {
          self.data.attributes[0].allSelect = false
          self.data.attributes[1].allSelect = false
        }
      } else {
        if (self.data.skuInfoBoxTemp.StoreCount < 0) {
          return
        }
      }

      self.aVSelected(defaultChooseIdArr)
      self.selectedDeal(defaultChooseIdArr, nowselectindex, nowid)
      //选择了sku 有变化并且没有不选中的情况下需要判断sku的勋章活动以及满减
      let dfuisAll = self.handleChooseArrayFit()
      this.setData({
        chooseIdarr: defaultChooseIdArr,
        attributes: self.data.attributes,
      })
      if (dfuisAll < 0) {
        self.handlemarktingF()
        self.getShoppingCanBuy(1)
      }
    },
    checkID: function(nowselectindex, nowid) {
      var self = this
      var selectedindexarr = [nowselectindex[0]]
      var arr = self.data.attributes
      var index = 0
      for (var i = 0; i < arr[nowselectindex[0]].ids.length; i++) {
        if (nowid == arr[nowselectindex[0]].ids[i].id) {
          index = i
        }
      }
      selectedindexarr.push(index)
      return selectedindexarr
    },
    //数量获取
    callbackA: function(e) {
      let self = this
      var sellnum = parseInt(e.detail.count)
      if (sellnum > self.data.skuInfoBoxTemp.maxlimit) {
        common.showToast('当前商品已达到购买上限')
      }
      var allprice = sellnum * parseFloat(self.data.skuInfoBoxTemp.SkuPrice)
      var allbons = sellnum * parseFloat(self.data.skuInfoBoxTemp.Bonus)
      if (sellnum < 1) {
        allbons = parseFloat(self.data.skuInfoBoxTemp.Bonus)
        allprice = parseFloat(self.data.skuInfoBoxTemp.SkuPrice)
      }
      self.setData({
        sellnum: sellnum,
        allprice: {
          price: allprice.toFixed(2),
          bouns: allbons,
        },
      })
    },
    // 数量-1
    cutnum: function() {
      let self = this
      var sellnum = this.data.sellnum > 1 ? this.data.sellnum - 1 : 1
      var allprice = sellnum * self.data.skuInfoBoxTemp.SkuPrice.toFixed(2)
      var allbons = sellnum * self.data.skuInfoBoxTemp.Bonus.toFixed(0)
      if (sellnum < 1) {
        allbons = parseFloat(self.data.skuInfoBoxTemp.Bonus)
        allprice = parseFloat(self.data.skuInfoBoxTemp.SkuPrice)
      }
      self.setData({
        sellnum: sellnum,
        allprice: {
          price: allprice.toFixed(2),
          bouns: allbons.toFixed(0),
        },
      })
    },
    //数量+1
    addnum: function() {
      let self = this
      var sellnum = this.data.sellnum + 1
      if (self.data.shopdetail.HasQtyLimit) {
        sellnum = this.data.sellnum > self.data.shopdetail.QtyLimit ? this.data.sellnum - 1 : this.data.sellnum
      }
      var allprice = sellnum * self.data.skuInfoBoxTemp.SkuPrice.toFixed(2)
      var allbons = sellnum * self.data.skuInfoBoxTemp.Bonus.toFixed(0)
      if (sellnum < 1) {
        allbons = parseFloat(self.data.skuInfoBoxTemp.Bonus)
        allprice = parseFloat(self.data.skuInfoBoxTemp.SkuPrice)
      }
      self.setData({
        sellnum: sellnum,
        allprice: {
          price: allprice.toFixed(2),
          bouns: allbons.toFixed(0),
        },
      })
    },
    //查询限购条件
    checkLimit() {
      if (common.isLogin()) {
        this.getShoppingCanBuy(1)
        // 去登陆界面
      } else {
        this.setData({
          memberLimitData: {
            isCanBuy: true,
          },
        })
      }
    },
    showSkuPop() {
      this.setData({
        shownorm: true,
        shownorm1: true,
        gotoUrl: '',
        showpop: true,
      })
    },
    //加入购物车
    addshopcard: function() {
      let self = this
      //加入购物车需要同步起售数量库存限购
      this.setData({
        ['skuInfoBoxTemp.countvalue']: this.data.skuInfoBoxTemp.StoreCount >= 0 ? 1 : 0,
      })
      if (common.isLogin()) {
        this.getShoppingCanBuy(3)
      } else {
        this.showSkuPop()
      }
    },
    //我要开团
    buyPinTuanNow: function() {
      this.data.pindata.pintuantype = 2 //2表示开团
      this.setData({
        pindata: this.data.pindata,
      })
      // this.setData({
      //   showpop: true
      // })
      this.selectComponent('#pintuanmc').getPinOrderDetail()
      // this.setData({
      //   showPinAlert:true
      //  })
    },
    //弹出正在拼单时候防止滑动事件穿透
    openalert: function() {
      this.setData({
        showpop: true,
      })
    },
    closepinTuanAlert: function() {
      this.setData({
        showpop: false,
      })
    },
    //立即购买
    buynow: function() {
      var url =
        this.domain +
        'a/shopping/' +
        getApp().globalData.mallId +
        '/order/confirm?productId=' +
        this.data.id +
        '&propertyValueIds=' +
        this.data.chooseIdarr.join(',') +
        '&quantity=' +
        this.data.sellnum +
        '&fx=' +
        this.data.fx +
        '&room_id=' +
        this.data.room_id
      if (this.data.disProptertyID == this.data.chooseIdarr.join(',')) {
        url = url + '&distributerNo=' + this.data.distributerNo + '&daid=' + this.data.daid
      }
      //立即购买需要同步起售数量库存限购
      this.setData({
        ['skuInfoBoxTemp.countvalue']: this.data.skuInfoBoxTemp.StoreCount >= this.data.shopdetail.StartNum ? this.data.shopdetail.StartNum : 0,
      })
      //立即购买的时候需要判断是否有权限购买
      if (common.isLogin()) {
        this.getShoppingCanBuy(2)
      } else {
        this.setData({
          shownorm: true,
          shownorm1: true,
          gotoUrl: url,
          showpop: true,
        })
      }
    },

    //选中规格确定按钮
    sure: common.throttle(function() {
      let self = this
      //如果url 为空 在加入购物车
      // if (!self.data.isBuyOK) {
      // 	common.showToast("请选择您要的商品信息!");
      // 	return;
      // }

      self.setData({
        shownorm: false,
        shownorm1: false,
        showpop: false,
      })
      if (self.data.shopdetail.OnSaleStatus != 1) {
        common.showToast('商品已下架或还未上架，无法购买!')
        return
      }
      //库存数据校验
      var checkStoreCountResult = this.checkStoreCount(this.data.sellnum)
      if (!checkStoreCountResult) {
        return false
      }

      var skuStoreCount = this.data.skuInfoBoxTemp.StoreCount
      if (skuStoreCount <= 0) {
        common.showToast('抱歉，当前规格已经没有库存了!')
        return false
      }

      if (!common.isLogin()) {
        common.goAuthPage(self.pageUrl)
        return
      }
      // self.handlemarktingF()//处理优惠活动勋章等因为勋章颗粒为SKU需要切换Sku后显示
      // Promise.all([self.getShoppingCanBuy()]).then((resolve) => {
      if (!self.data.memberLimitData.isCanBuy) return
      //加入购物车
      if (common.isNullOrEmpty(self.data.gotoUrl)) {
        let self = this
        var url =
          api.ApiRootUrl_Shopping +
          'Userinfo/AddShoppingCart?_mid=' +
          getApp().globalData.mallId +
          '&sid=' +
          this.data.shopdetail.ShopID +
          '&productId=' +
          this.data.id +
          '&propertyValueIds=' +
          this.data.chooseIdarr.join(',') +
          '&quantity=' +
          this.data.sellnum +
          '&backupfield1=' +
          this.data.fx +
          '&backupfield2=' +
          this.data.room_id
        if (this.data.skuInfoBoxTemp.IsInSeckill) {
          url = url + '&seckillid=' + this.data.skuInfoBoxTemp.SeckillID
        }
        if (this.data.disProptertyID == this.data.chooseIdarr.join(',')) {
          url = url + '&distributerNo=' + this.data.distributerNo + '&daid=' + this.data.daid
        }
        if (this.data.channelCode) {
          url += '&channelCode=' + this.data.channelCode
        }
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(result) {
              if (result.m == 1) {
                wx.showToast({
                  title: '加入购物车成功',
                })
                self.setData({
                  shopCartCount: (self.data.shopCartCount += self.data.sellnum),
                })
              } else {
                if (res.m == 320) {
                  common.goAuthPage(self.pageUrl)
                }
                common.showToast(res.e)
              }
            },
            errorCallback: function(res) {
              if (res.m == 320) {
                common.goAuthPage(self.pageUrl)
              }
              common.showToast(res.e)
            },
          }
        )
      } else {
        //立即购买
        var url =
          this.domain +
          'a/shopping/' +
          getApp().globalData.mallId +
          '/order/confirm?productId=' +
          this.data.id +
          '&propertyValueIds=' +
          this.data.chooseIdarr.join(',') +
          '&quantity=' +
          this.data.sellnum +
          '&fx=' +
          this.data.fx +
          '&room_id=' +
          this.data.room_id
        if (this.data.disProptertyID == this.data.chooseIdarr.join(',')) {
          url = url + '&distributerNo=' + this.data.distributerNo + '&daid=' + this.data.daid
        }
        if (this.data.channelCode) {
          url += '&channelCode=' + this.data.channelCode
        }
        common.goRoutePage(url)
      }
      // })
    }),

    //页面上拉触底
    onReachBottom() {
      var that = this
      if (!that.selectComponent('#shop-wf').data.loading) {
        that.selectComponent('#shop-wf').getList()
      }
    },
    //点击购物车
    gotoshopCart: function() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/user/shoppingcart'
      if (this.data.disProptertyID == this.data.chooseIdarr.join(',')) {
        url = url + '?distributerNo=' + this.data.distributerNo + '&daid=' + this.data.daid
      }
      common.goRoutePage(url)
    },
    //库存数据校验
    checkStoreCount: function(quantity) {
      if (quantity <= 0) {
        common.showToast('请选择购买的商品数量!')
        return false
      }
      var skuStoreCount = this.data.skuInfoBoxTemp.StoreCount
      if (skuStoreCount <= 0) {
        common.showToast('抱歉，当前规格已经没有库存了!')
        return false
      }
      if (quantity > skuStoreCount) {
        common.showToast('抱歉，当前规格库存不足，请重新选择要购买的库存!')
        return false
      }
      return true
    },
    //关闭规格
    closenorm: function() {
      var that = this
      that.setData({
        shownorm1: false,
      })
      setTimeout(function() {
        that.setData({
          shownorm: false,
          showpop: false,
        })
      }, 200)
    },
    recommendGoods: function() {
      //点击更多商品
      let url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?shopID=' + this.data.shopdetail.ShopID
      common.goRoutePage(url)
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.setData({
        isShowpop: false,
      })
      let self = this
      let url = ''
      if (!!self.data.gorderID && self.data.gorderID != 0) {
        url = `${this.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${this.data.id}&gorderID=${self.data.gorderID}&PropertyValueIds=${
          self.data.skuInfoBoxTemp.PropertyValueIds
        }` //跳转链接;g
      }
      //个人分销
      if (self.data.skuInfoBoxTemp.OnDisType == 1 && !!self.data.userDistribtuterNo) {
        url = `${this.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${self.data.id}&userDistribtuterNo=${
          self.data.userDistribtuterNo
        }&DAID=${self.data.skuInfoBoxTemp.DAID}&PropertyValueIds=${self.data.skuInfoBoxTemp.PropertyValueIds}&gorderID=${self.data.gorderID}`
      }
      let shareUrl = common.isNullOrEmpty(url)
        ? common.getShareUrl(
            `${this.pageUrl}&ShareSource=1&PropertyValueIds=${this.data.skuInfoBoxTemp.PropertyValueIds}&ShopId=${this.data.shopdetail.ShopID}&shareNO=${this.data.shareNumber}`
          )
        : common.getShareUrl(`${url}&ShareSource=1&ShopId=${self.data.shopdetail.ShopID}&shareNO=${self.data.shareNumber}`)
      let shareImageurl = !common.isNullOrEmpty(self.data.shopdetail.SharePhoto) ? self.data.shopdetail.SharePhoto : self.data.shopdetail.shareimge
      //分享事件添加点击埋点
      let sharePostData = {
        MallId: getApp().globalData.mallId,
        ShopId: this.data.shopdetail.ShopID,
        ProductId: this.data.id,
        PropertyValueIds: this.data.skuInfoBoxTemp.PropertyValueIds,
        ShareSource: 1,
      }
      detailExtendJS.shareBtnClickEvent(sharePostData)
      return {
        title: common.isNullOrEmpty(self.data.shopdetail.ShareTitle) ? self.data.shopdetail.Name : self.data.shopdetail.ShareTitle,
        path: shareUrl,
        imageUrl: shareImageurl,
      }
    },
    onShareTimeline: function() {
      let url = 'changeMid=' + getApp().globalData.mallId
      url += `&id=${this.data.id}&room_id=${this.data.room_id}&fx=${this.data.fx}&seckillID=${this.data.seckillID}&GAID=${this.data.GAID}&gorderNumber=${this.data.gorderNumber}&propertyValueIds=${this.data.propertyValueIds}&gorderID=${this.data.gorderID}&userDistribtuterNo=${this.data.distributerNo}&DAID=${this.data.daid}&PropertyValueIds=${this.data.disProptertyID}&ShopId=${this.data.shopId}&shareNO=${this.data.shareNO}&channelCode=${this.data.channelCode}&pageUrl=${this.options.pageUrl}`
      return {
        title: this.data.shopdetail.Name,
        query: url,
      }
    },
    imgPreview: function(e) {
      common.imgPreview(e)
    },
    gotoCommentList: function(e) {
      //点击更多商品
      let url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/commentlist?productID=' + this.data.shopdetail.ID
      common.goRoutePage(url)
    },
    handleshowServerPop() {
      this.setData({
        showServerPop: true,
        showpop: true,
      })
    },
    handleServerPopCancel() {
      this.setData({
        showServerPop: false,
        showpop: false,
      })
    },
  })
)
