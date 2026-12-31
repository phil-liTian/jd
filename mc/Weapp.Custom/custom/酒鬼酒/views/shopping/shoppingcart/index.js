const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      shopCartList: [], //页面显示列表
      // settleList: [], //结算列表
      deleteList: [], //编辑删除列表
      ischeckall: true, //全选
      isEdit: false, //是否编辑状态
      shownorm: false, //是否显示规格弹框
      shownorm1: false,
      currentColor: 0, //颜色选择
      showDelete: false, //删除弹框
      showErrorModel: false, //提示弹框
      title: '积分不足，无法购买',
      title2: '确认删除这4件商品吗？',
      con: '提示内容2',
      shopTotalPrice: 0,
      shopTotalPriceShow: [],
      shopTotalBonus: 0,
      shopTotalCount: 0,
      attributes: [],
      currentColor: [], //颜色选择
      chooseIdarr: [], //选中的id
      chooseStr: '',
      shopdetail: {},
      id: '',
      shopItemdata: {},
      minLimit: 1,
      maxLimit: 9999,
      islimite: false,
      userBouns: 0,
      nowcurrentindexs: [],
      delBtnWidth: 180, //删除按钮的宽度
      startX: '', //触摸开始滑动的位置
      ishowdata: false,
      disablecoutn: 0,
      defauleimage: '',
      skuone: [],
      skutwo: [],
      deletedType: 1, //1.编辑底部删除按钮2一键清理失效商品3 左滑删除
      deletedlistLeft: [], //左滑删除数据只有一条
      disablelist: [], //失效商品数组
      typeclass: '',
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 90+ 56 * 2),
      statusBarHeight: getApp().globalData.statusBarHeight,
      isShowdiscount: false,
      promotionCouponList: [], //优惠券
      selectedPromotionCouponShopID: 0,
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      discountItemData: {}, //满减弹框
      CheckBonus: true, //用于积分抵扣是否检查当前积分
      quanHeight: 0,
      systemScreen: {},
      toastData: {},
      quanHeightNew: 0,
      channelCode: '', //用于卓越大屏显示id
      istab: true, //区分是否显示固底
      showTransferData: { isShow: false, shopID: '' }, //下单前选择配送方式
      boundingBtnPosiont: '',
      discountDesc: '', //总价折扣描述
      cardidsArr: [], //
      distributionCode: '',
    },
    handleRefresh() {
      if (!this.data.isEdit) {
        this.loadfun()
      }
      this.pullDownComponent.loadingStatus(2, false)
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
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      wx.getSystemInfo({
        success: result => {
          this.setData({
            systemScreen: result,
          })
        },
      })
      this.loadfun()

      // this.getUserAndMallCard();
    },
    loadfun() {
      //获取用户积分
      if (common.isLogin()) {
        this.getUserbonus()
        // 去登陆界面
      }

      this.initEleWidth()
      this.getShopList(true)
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    //点击弹框隐藏
    showAlert() {
      this.setData({
        shownorm: false,
      })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    /**
     * 生命周期函数--监听页面加载
     */

    onLoad: function(option) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        channelCode: option?.channelCode || '',
        title: getApp().globalData.jifen + '不足，无法购买',
        jifen: getApp().globalData.jifen,
        shopdata: option?.data ? { ...options.data } : '',
        istab: option?.istab || true,
      })
      let sysss = wx.getMenuButtonBoundingClientRect()
      this.setData({
        boundingBtnPosiont: `top:${sysss.top}px;height:${sysss.height}px;left:${sysss.left - sysss.width + 39}px`,
      })
    },
    gotoDiscountShopList: function(e) {
      let self = this
      if (common.isNullOrEmpty(e.currentTarget.dataset.url)) {
        return
      }
      common.goRoutePage(e.currentTarget.dataset.url)
      self.setData({
        isShowdiscount: false,
      })
    },
    //获取商户券
    getShopCoupon: function(shopid) {
      let self = this
      var shopids = []
      shopids.push(shopid)
      var postData = {
        shopIds: shopids,
      }
      common.invokeAPI(api.ApiRootUrl_Shopping + 'Promotion/GetReceiveCouponList?_mid=' + getApp().globalData.mallId, postData, {
        successCallback: function(res) {
          if (res != null && res.d != null && res.d.length > 0) {
            res.d.forEach(item => {
              item.priceClass = (item.Price + '').length >= 5 ? 'top-moneys' : 'top-money'
            })
            self.setData({
              promotionCouponList: res.d,
              selectedPromotionCouponShopID: shopid,
            })
            //promotionCouponList
          } else {
            self.setData({
              promotionCouponList: [],
            })
          }
        },
        errorCallback(res) {
          self.setData({
            promotionCouponList: [],
          })
        },
      })
    },
    //用户领取优惠券
    userGetCoupon: function(e) {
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
              self.getShopCoupon(self.data.selectedPromotionCouponShopID)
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
        },
      )
    },
    //优惠弹框
    discountbar(e) {
      let self = this
      self.getShopCoupon(e.currentTarget.dataset.shopids)
      var itemdata = self.data.shopCartList[e.currentTarget.dataset.index].shopList[0]
      this.setData({
        isShowdiscount: true,
        discountItemData: itemdata,
      })
    },
    closediscount() {
      this.setData({
        isShowdiscount: false,
      })
    },
    gohome: function() {
      common.goRoutePage(`${this.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade`, 'reLaunch')
    },
    //判断用户是否是会员
    getUserAndMallCard: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallCard', postData, {
        successCallback: function(res) {
          if (res.d !== null) {
            let info = res.d
            if (info.SyncState != 2) {
              var redirect = self.pageUrl
              var obcUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
              common.goRoutePage(obcUrl, 'redirectTo')
            } else {
              //获取用户积分
              if (common.isLogin()) {
                self.getUserbonus()
                // 去登陆界面
              }
              // self.setData({
              // 	userBouns: res.d.Bonus
              // })
              self.initEleWidth()
              self.getShopList(true)
            }
          }
        },
        errorCallback: function(res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          wx.navigateBack({})
        },
      })
    },
    //获取用户积分
    getUserbonus: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'UserInfo/GetUserAndBonus?_mid=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              self.setData({
                userBouns: res.d.Bonus,
              })
            }
          },
        },
      )
    },

    //获取购物列表
    getShopList: function(isfirst) {
      let self = this
      wx.showLoading({
        title: '加载中...',
        mask: true,
      })
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}DShoppingCart/GetShoppingCartList?_mid=${getApp().globalData.mallId}` + '&supportSeckill=true',
        {},
        {
          successCallback: function(res) {
            var resData = {}
            wx.hideLoading()
            var cartlist = []
            var setlist = []
            if (res.d != null && res.d.ShoppingCartList != null && res.d.ShoppingCartList.length > 0) {
              var urlold = 'i1.mallcoo.cn/'
              // 计算总价
              var shopTotalPrice = 0
              var shopTotalBonus = 0
              var shopTotalCount = 0
              var isHaveSeckill = false
              var isHaveNoSeckill = false //是否有非秒杀商品
              let cartids = [] //
              self.setData({
                CheckBonus: res.d.CheckBonus,
                ['showTransferData.shopID']: res.d.ShoppingCartList[0].ShopID,
              })
              for (var i = 0; i < res.d.ShoppingCartList.length; i++) {
                var arr = res.d.ShoppingCartList[i]

                if (arr.IsInSeckill) {
                  isHaveSeckill = true
                } else {
                  isHaveNoSeckill = true
                }
                var index = 0
                var url = arr.Photo
                if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                  url = url.substring(url.indexOf(urlold) + urlold.length)
                }
                // arr.maxlimit = 20;
                arr.maxlimit = Math.min(arr.StoreCount, arr.QtyLimit)
                if (arr.StoreCount > 0 && arr.IsValid && arr.Quantity <= arr.StoreCount) {
                  if (arr.Quantity >= arr.StoreCount) {
                    shopTotalCount += arr.StoreCount
                  } else {
                    shopTotalCount += arr.Quantity
                  }
                  //shopTotalCount += arr.Quantity;
                }
                arr.Photo = common.isNullOrEmpty(url) ? '' : common.formatImgUrl(url, 750, 750, 0, 100, 'jpg')
                //arr.PropertyValueNames = arr.PropertyValueNames.join('');
                arr.Price = parseFloat(arr.Price).toFixed(2)
                arr.subdes = `${arr.PropertyValueName}｜${arr.Property2ValueName}｜${arr.WineLabelName} >`
                arr.line2 = false
                let subwidth = arr.subdes.length * 22
                if (subwidth > 390) {
                  arr.line2 = true
                  subwidth = 390
                }
                arr.subwidth = subwidth
                arr.PriceShow = common.numSeparateFormat(parseFloat(arr.Price).toFixed(2)).split('.')
                arr.Bonus = parseFloat(arr.Bonus).toFixed(0)
                //再来一单去预览页面
                arr.previewURL = `${self.domain}a/view/shopping/newpreview?fixtype=shopcartangain&shopcartid=${arr.ID}&ShopID=${arr.ShopID}&mallId=${
                  getApp().globalData.mallId
                }&isauth=${common.isLogin() ? 'login' : 'none'}`
                //编辑修改当前酒体酒风酒体寄语
                arr.fixPreviewURL =
                  arr.ActType == 2
                    ? ''
                    : `${self.domain}a/view/shopping/newpreview?fixtype=fixshopcart&shopcartid=${arr.ID}&ShopID=${arr.ShopID}&&mallId=${
                        getApp().globalData.mallId
                      }&isauth=${common.isLogin() ? 'login' : 'none'}`
                arr.url = self.domain + 'a/custom/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + arr.ProductID + '&sid=' + arr.ShopID
                if (arr.IsValid && arr.StoreCount > 0 && arr.Quantity <= arr.StoreCount) {
                  //在售 并且有库存且选中的数量大于库存才计算总价arr.Quantity <= arr.StoreCount
                  isfirst ? (arr.ischeckshop = true) : ''
                  isfirst ? setlist.push(arr.ID) : ''
                  if (((arr.ExpensesType & 1) == 1 || arr.ExpensesType == 4) && arr.Price > 0) {
                    shopTotalPrice += arr.Price * arr.Quantity
                    cartids.push(arr.ID)
                  }
                  if (((arr.ExpensesType & 2) == 2 || arr.ExpensesType == 4) && arr.Bonus > 0) {
                    shopTotalBonus += arr.Bonus * arr.Quantity
                  }
                }
                // 分类处理数据
                for (var j in cartlist) {
                  if (cartlist[j].shopid == arr.ShopID) {
                    index = j
                  }
                }
                if (cartlist.length > 0 && cartlist[index].shopid == arr.ShopID) {
                  cartlist[index].shopList.push(arr)
                } else {
                  isfirst
                    ? cartlist.push({
                        shopid: arr.ShopID,
                        shopList: [],
                        ischeckstore: true,
                      })
                    : cartlist.push({
                        shopid: arr.ShopID,
                        shopList: [],
                      })
                  cartlist.length != 1 ? (index = cartlist.length - 1) : ''
                  cartlist[index].shopList.push(arr)
                }
              }
              //计算失效商品
              var countdis = 0
              var disablelist = []
              for (var i in cartlist) {
                var secdata = cartlist[i].shopList
                let discountStr = ''
                let discountID = []
                let couponarry = []
                // 有优惠去获取商户的券
                for (var j in secdata) {
                  let arr = secdata[j]
                  if (arr.PromotionTypeList != null) {
                    for (var promotion in arr.PromotionTypeList) {
                      var itemPro = arr.PromotionTypeList[promotion]
                      if (itemPro.PromotionType == 200) {
                        couponarry.push(itemPro)
                      }
                      if (itemPro.PromotionType == 300) {
                        discountStr += itemPro.PromotionName
                        discountID.push(itemPro.RefId)
                      }
                    }
                  }
                  if (!secdata[j].IsValid || secdata[j].StoreCount < 1) {
                    //下架或者没有库存的时候 禁用冻结时候
                    countdis++
                    disablelist.push(secdata[j])
                  }
                }
                secdata[0].couponarry = couponarry
                secdata[0].discountStr = discountStr
                secdata[0].discountPageUrl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?refids=' + JSON.stringify(discountID)
              }

              self.setData({
                ishowdata: false,
                disablecoutn: countdis,
                shopCartList: cartlist,
                shopTotalBonus: shopTotalBonus.toFixed(0),
                shopTotalPrice: common.numSeparateFormat(shopTotalPrice.toFixed(2)),
                // shopTotalPriceShow: common.numSeparateFormat(shopTotalPrice.toFixed(2)).split('.'),
                shopTotalCount: shopTotalCount,
                disablelist: disablelist,
                isHaveNoSeckill: isHaveNoSeckill,
                // discountDesc: shopTotalPrice > 0 ? '已享6折优惠' : '',
              })
              self.gettotalapi(cartids)
              //console.log(JSON.stringify(self.data.shopCartList))
              if (isHaveSeckill) {
                self.getServerTime()
              }
            } else {
              self.setData({
                ishowdata: true,
                shopCartList: [],
              })
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            self.setData({
              ishowdata: true,
              shopCartList: [],
            })
          },
        },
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
    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    //倒计时处理
    countdown: function() {
      //obj:dom对象 end:过期时间
      let self = this
      let shopCartList = this.data.shopCartList
      var now = self.data.serverTime
      for (var i in shopCartList) {
        for (var n in shopCartList[i].shopList) {
          let item = shopCartList[i].shopList[n]
          if (item.IsInSeckill) {
            let endTime = item.SeckillEndTime
            var end = +new Date(common.dateFormat(endTime, 'yyyy/MM/dd HH:mm:ss'))
            //var now = +new Date();
            if (now < end) {
              var leftTime = parseInt((end - now) / 1000)
              var s = Math.floor(leftTime % 60)
              var m = Math.floor((leftTime / 60) % 60)
              var h = Math.floor((leftTime / 60 / 60) % 24)
              var d = Math.floor(leftTime / 60 / 60 / 24)
              if (h < 10) {
                h = '0' + h
              }
              if (s < 10) {
                s = '0' + s
              }
              if (m < 10) {
                m = '0' + m
              }
              let surTime = {}
              surTime.hour = h
              surTime.min = m
              surTime.sec = s
              surTime.day = d
              item.surTime = surTime
            } else {
              item.IsInSeckill = false
              this.setData({
                intervalStarted: false,
              })
              clearInterval(this.data.setTimeInterval)
              this.getShopList(true)
            }
          }
          shopCartList[i].shopList[n] = item
        }
      }
      now += 1000
      this.setData({
        shopCartList: shopCartList,
        serverTime: now,
      })
      // if (isHaveSeckill) {
      //   //如果所有秒杀都结束则关闭倒计时
      //   this.setData({
      //     intervalStarted: false,
      //   })
      //   clearInterval(this.data.setTimeInterval);
      // }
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
              self.setData({
                serverTime: serverTime,
              })
              self.handleInterval()
            }
          },
          errorCallback: function(res) {},
        },
      )
    },

    //一键清理失效商品
    dealdisabledBtn: function() {
      let self = this
      if (self.data.disablecoutn > 0) {
        self.setData({
          showDelete: true,
          deletedType: 2,
          title2: '确定删除这' + self.data.disablecoutn + '件商品吗?',
        })
      }
    },

    //计算总价
    countTotallparametes: function(shopCartList) {
      let self = this
      var shopTotalPrice = 0
      var shopTotalBonus = 0
      var shopTotalCount = 0
      var deledatearr = []
      let cardids = []
      for (var i in shopCartList) {
        var data = shopCartList[i].shopList
        for (var j in data) {
          var listdata = data[j]
          if (listdata.IsValid && listdata.StoreCount > 0 && listdata.Quantity <= listdata.StoreCount) {
            if (((listdata.ExpensesType & 1) == 1 || listdata.ExpensesType == 4) && listdata.Price > 0) {
              if (listdata.ischeckshop) {
                //选中
                shopTotalPrice += parseFloat(listdata.Price) * listdata.Quantity
              }
            }
            if (((listdata.ExpensesType & 2) == 2 || listdata.ExpensesType == 4) && listdata.Bonus > 0) {
              if (listdata.ischeckshop) {
                //选中
                shopTotalBonus += parseFloat(listdata.Bonus) * listdata.Quantity
              }
            }
            if (listdata.ischeckshop) {
              //选中)
              shopTotalCount += listdata.Quantity
              cardids.push(listdata.ID)
            }
          }
          if (self.data.isEdit && listdata.ischeckshop) {
            deledatearr.push({
              indexitem: shopCartList[i].shopList[j],
              id: shopCartList[i].shopList[j].ID,
              index: [i, j],
            })
          }
          data[j] = listdata
        }
        shopCartList[i].shopList = data
      }
      self.setData({
        deleteList: deledatearr,
      })
      this.setData({
        shopTotalBonus: shopTotalBonus.toFixed(0) > 0 ? shopTotalBonus.toFixed(0) : 0,
        shopTotalPrice: shopTotalPrice.toFixed(2) > 0 ? shopTotalPrice.toFixed(2) : 0.0,
        //  shopTotalPriceShow: common.numSeparateFormat(shopTotalPrice.toFixed(2)).split('.'),
        shopTotalCount: shopTotalCount > 0 ? shopTotalCount : 0,
        //  discountDesc: shopTotalPrice > 0 ? '已享6折优惠' : '',
      })
      this.gettotalapi(cardids)
    },
    //选中商品后根据接口获取优惠价格
    gettotalapi(cardids) {
      this.setData({
        cardidsArr: cardids,
      })
      if (cardids.length < 1) {
        let shopTotalPrice = 0
        this.setData({
          shopTotalPrice: shopTotalPrice.toFixed(2) > 0 ? shopTotalPrice.toFixed(2) : 0.0,
          shopTotalPriceShow: common.numSeparateFormat(shopTotalPrice.toFixed(2)).split('.'),
          discountDesc: '',
        })
        return
      }
      var postData = {
        CartIds: cardids,
        MallID: getApp().globalData.mallId,
      }
      wx.showLoading()
      var url = `${api.ApiRootUrl_Shopping}DShoppingCart/GetCartProductPrice?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.m == 1) {
            let result = res.d
            result.Amount = parseFloat(result.Amount).toFixed(2)
            // if (result.IsOpenCLDiscount) {
            this.setData({
              shopTotalPrice: result.Amount > 0 ? result.Amount : 0.0,
              shopTotalPriceShow: common.numSeparateFormat(result.Amount).split('.'),
              discountDesc: result.DiscountDesc,
            })
            // }
          }
        },
        errorCallback: () => {
          wx.hideLoading()
        },
      })
    },
    //店铺选择
    checkstore: function(e) {
      let self = this
      var storeidx = e.currentTarget.dataset.curstore
      var status = e.currentTarget.dataset.curstatus //当前状态
      var shopCartList = this.data.shopCartList
      status ? (shopCartList[storeidx].ischeckstore = false) : (shopCartList[storeidx].ischeckstore = true)
      var checkall = true
      var deletelist = []
      var shopTotalPrice = parseFloat(self.data.shopTotalPrice)
      var shopTotalBonus = parseFloat(self.data.shopTotalBonus)
      var shopTotalCount = self.data.shopTotalCount
      for (var i = 0; i < shopCartList.length; i++) {
        var data = shopCartList[i].shopList
        checkall = checkall && shopCartList[i].ischeckstore
        var checkstore = shopCartList[i].ischeckstore
        for (var j in data) {
          var listdata = data[j]
          if (listdata.IsValid && listdata.StoreCount > 0 && listdata.Quantity <= listdata.StoreCount) {
            if (storeidx == i) {
              listdata.ischeckshop = checkstore
            }
          }
          if (self.data.isEdit) {
            listdata.ischeckshop = checkstore
          }

          data[j] = listdata
        }
        shopCartList[i].shopList = data
      }

      this.setData({
        shopCartList: shopCartList,
        ischeckall: checkall,
      })
      self.countTotallparametes(shopCartList) //计算总价格
    },

    storeFunc: function(arr, store) {
      if (arr[store].ischeckstore) {
        arr[store].shopList.forEach(item => {
          item.ischeckshop = false
        })
      } else {
        arr[store].shopList.forEach(item => {
          item.ischeckshop = true
        })
      }
      arr[store].ischeckstore = !arr[store].ischeckstore
      return arr
    },
    //编辑状态删除某项
    editDelete: function(shopCartList, storeidx, shopidx) {
      let self = this
      var data = self.data.deleteList
      if (data.length < 1) {
        data.push({
          indexitem: shopCartList[storeidx].shopList[shopidx],
          id: shopCartList[storeidx].shopList[shopidx].ID,
          index: [storeidx, shopidx],
        })
      } else {
        var ishave = false
        for (var i in data) {
          var idstr = data[i].id
          if (shopCartList[storeidx].shopList[shopidx].ID == idstr) {
            ishave = true
            //if (!shopCartList[storeidx].shopList[shopidx].ischeckshop){
            data.splice(i, 1)
            //}
            break
          }
        }
        if (!ishave) {
          data.push({
            indexitem: shopCartList[storeidx].shopList[shopidx],
            id: shopCartList[storeidx].shopList[shopidx].ID,
            index: [storeidx, shopidx],
          })
        }
      }

      self.setData({
        deleteList: data,
      })
    },
    //商品选择
    checkshop: function(e) {
      let self = this
      var storeidx = e.currentTarget.dataset.curstore
      var shopidx = e.currentTarget.dataset.curshop
      var shopCartList = this.data.shopCartList
      var status = e.currentTarget.dataset.curstatus //当前状态
      status ? (shopCartList[storeidx].shopList[shopidx].ischeckshop = false) : (shopCartList[storeidx].shopList[shopidx].ischeckshop = true)
      status ? '' : (shopCartList[storeidx].ischeckstore = false)
      var checkall = true
      var deleteList = this.data.deleteList
      this.shopFunc(shopCartList, storeidx, shopidx)
      this.ischeckallshop(shopCartList)
      this.setData({
        shopCartList: shopCartList,
      })
      // 计算总价
      self.countTotallparametes(shopCartList) //选中删除项
    },
    shopFunc: function(arr, store, stop) {
      //若全部选中 店铺选中 否则店铺不选中
      var notcheck = arr[store].shopList.find(item => {
        return item.ischeckshop == false
      })
      if (notcheck) {
        arr[store].ischeckstore = false
      } else {
        arr[store].ischeckstore = true
      }
      return arr
    },
    // 全选
    checkallbtn: function() {
      let self = this
      var ischeckall = this.data.ischeckall
      var shopCartList = this.data.shopCartList
      var deleteList = this.data.deleteList
      //是否编辑状态 true编辑deleteList false编辑settleList
      shopCartList = this.checkallFun(shopCartList)
      ischeckall = !ischeckall
      this.setData({
        shopCartList: shopCartList,
        ischeckall: ischeckall,
      })

      this.countTotallparametes(shopCartList) //计算总价
    },
    checkallFun: function(arr) {
      var ischeckall = this.data.ischeckall
      if (ischeckall) {
        arr.forEach(store => {
          store.ischeckstore = false
          store.shopList.forEach(shop => {
            if (shop.IsValid && shop.StoreCount > 0 && shop.Quantity <= shop.StoreCount) {
              shop.ischeckshop = false
            }
          })
        })
      } else {
        arr.forEach(store => {
          store.ischeckstore = true
          store.shopList.forEach(shop => {
            if (shop.IsValid && shop.StoreCount > 0 && shop.Quantity <= shop.StoreCount) {
              shop.ischeckshop = true
            }
          })
        })
      }
      return arr
    },

    //检查是否全部选中
    ischeckallshop: function(arr) {
      var ischeckall = this.data.ischeckall
      var itemcheck = true
      var notcheckall = arr.find(item => {
        return item.ischeckstore == false
      })
      if (notcheckall) {
        ischeckall = false
      } else {
        ischeckall = true
      }
      this.setData({
        ischeckall: ischeckall,
      })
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
        if (self.data.shopItemdata.StoreCount < 0 || (!nowdata.canSelected && !self.data.shopItemdata.notChoose) || !nowdata.canSelected) {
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
        if (self.data.shopItemdata.StoreCount < 0) {
          return
        }
      }

      self.aVSelected(defaultChooseIdArr)
      self.selectedDeal(defaultChooseIdArr, nowselectindex, nowid)
      this.setData({
        chooseIdarr: defaultChooseIdArr,
        attributes: self.data.attributes,
      })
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
      var storeidx = e.currentTarget.dataset.curstore
      var shopidx = e.currentTarget.dataset.curshop
      var quantity = parseInt(e.detail.count)
      var nowdata = self.data.shopCartList[storeidx].shopList[shopidx]
      var oldquantity = nowdata.Quantity

      if (quantity != 0 && quantity != oldquantity && nowdata.IsValid && nowdata.StoreCount > 0) {
        self.updateQuantity(storeidx, shopidx, quantity)
      }
    },

    //更新购物车数量
    updateQuantity: function(storeidx, shopidx, quantity) {
      let self = this
      var shopCartList = this.data.shopCartList
      var data = shopCartList[storeidx].shopList[shopidx]
      shopCartList[storeidx].shopList[shopidx] = data
      // if (quantity < 1 ){
      // 	common.showToast("不能再减少了");
      // 	return;
      // }
      if (quantity > data.StoreCount) {
        common.showToast('当前商品已超出库存')
        return
      }
      if (quantity > data.QtyLimit) {
        common.showToast('当前商品已到达购买上限')
        return
      }
      var oldquantity = data.Quantity
      var id = self.data.shopCartList[storeidx].shopList[shopidx].ID
      var acid = self.data.shopCartList[storeidx].shopList[shopidx].ActID
      var url =
        api.ApiRootUrl_Shopping + 'DShoppingCart/UpdateQuantity?_mid=' + getApp().globalData.mallId + '&actID=' + acid + '&quantity=' + quantity + '&id=' + id
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            var margin = quantity - oldquantity
            data.Quantity = quantity
            if (shopCartList[storeidx].shopList[shopidx].ischeckshop) {
              var shopTotalPrice = parseFloat(self.data.shopTotalPrice) + parseFloat(data.Price) * margin
              var shopTotalBonus = parseFloat(self.data.shopTotalBonus) + parseFloat(data.Bonus) * margin
              var shopTotalCount = self.data.shopTotalCount + margin
              self.setData({
                shopTotalPrice: shopTotalPrice.toFixed(2),
                // shopTotalPriceShow: common.numSeparateFormat(shopTotalPrice.toFixed(2)).split('.'),
                shopTotalBonus: shopTotalBonus.toFixed(0),
                shopTotalCount: shopTotalCount,
                // discountDesc: shopTotalPrice > 0 ? '已享6折优惠' : '',
              })
            }
            self.setData({
              shopCartList: shopCartList,
            })
            self.gettotalapi(self.data.cardidsArr)
          },
          errorCallback: function(res) {
            self.setData({
              shopCartList: shopCartList,
            })
            common.showToast(res.e)
          },
        },
      )
    },

    //编辑
    cartedit: function() {
      let self = this
      var isEdit = !this.data.isEdit
      var shopCartList = this.data.shopCartList
      //var settleList = this.data.settleList
      var deleteList = this.data.deleteList
      //切换编辑后时 更新显示列表 检查是否全选
      if (isEdit) {
        this.setData({
          ischeckall: true,
          deleteList: [],
        })
        //this.getShopList();
        this.checkallbtn() //点击编辑会默认全部未选中此时不计算价格
      } else {
        //编辑模式选中失效商品后点击完成需要把选中去掉
        var shopCartList = self.data.shopCartList
        for (var i in shopCartList) {
          var data = shopCartList[i].shopList
          var shopindex = 0
          for (var j in data) {
            var listdata = data[j]
            if (!listdata.IsValid || listdata.StoreCount < 1 || listdata.Quantity > listdata.StoreCount) {
              listdata.ischeckshop = false
              shopindex++
            }
            data[j] = listdata
          }
          if (shopindex == data.length) {
            shopCartList[i].ischeckstore = false
          }
          shopCartList[i].shopList = data
        }
        self.setData({
          shopCartList: shopCartList,
        })
      }
      this.setData({
        isEdit: isEdit,
      })
    },

    //删除
    deleteBtn: function(e) {
      let self = this
      var count = self.data.deleteList.length
      if (count < 1) {
        common.showToast('请选择要删除的商品')
        return
      }
      this.setData({
        showDelete: true,
        title2: '确定删除这' + count + '件商品吗?',
        deletedType: 1,
      })
    },
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == 'cancelCallBack') {
        self.setData({
          showDelete: false,
        })
        return
      }
      if (self.data.deletedType == 2) {
        //一键删除失效商品
        common.invokeAPI(
          api.ApiRootUrl_Shopping + 'UserInfo/OneClearFail?_mid=' + getApp().globalData.mallId,
          {},
          {
            successCallback: function(res) {
              var data = self.data.shopCartList
              var deepData = JSON.parse(JSON.stringify(data))
              var disbelid = []
              var isAllEmpty = false //是否所有商户下的商品都失效
              for (var i = deepData.length - 1; i >= 0; i--) {
                var secdata = deepData[i].shopList
                for (var j = secdata.length - 1; j >= 0; j--) {
                  if (!secdata[j].IsValid || secdata[j].StoreCount < 1) {
                    //下架或者没有库存的时候
                    data[i].shopList.splice(j, 1)
                    disbelid.push(secdata[j].ID)
                  }
                }
                if (data[i].shopList.length < 1) {
                  data.splice(i, 1)
                }
              }
              // 编辑选中的删除数组中是否包含失效商品如果清理了需要从编辑的删除数组中删除
              for (var i in disbelid) {
                var letfid = disbelid[i]
                for (var j in self.data.deleteList) {
                  var id = self.data.deleteList[j].id
                  if (id == letfid) {
                    self.data.deleteList.splice(j, 1)
                  }
                }
              }

              self.setData({
                shopCartList: data,
                disablecoutn: 0,
                deletedType: 1,
                deleteList: self.data.deleteList,
              })
              if (data.length < 1) {
                self.setData({
                  ishowdata: true,
                  shopCartList: [],
                })
              }
            },
          },
        )
        self.setData({
          showDelete: false,
        })
        return
      }
      if (self.data.deletedType == 3) {
        //左滑删除
        self.countdeledataparamets(self.data.deletedlistLeft)
        for (var i in self.data.deleteList) {
          //编辑数组冲删除此项
          var id = self.data.deleteList[i].id
          if (self.data.deletedlistLeft.length > 0) {
            var letfid = self.data.deletedlistLeft[0].id
            if (id == letfid) {
              self.data.deleteList.splice(i, 1)
            }
          }
        }
        for (var i in self.data.disablelist) {
          //失效商品中删除此项
          var id = self.data.disablelist[i].ID
          if (self.data.deletedlistLeft.length > 0) {
            var letfid = self.data.deletedlistLeft[0].id
            if (id == letfid) {
              self.data.disablelist.splice(i, 1)
            }
          }
        }
        self.setData({
          deleteList: self.data.deleteList,
          deletedlistLeft: [],
          disablelist: self.data.disablelist,
          disablecoutn: self.data.disablelist.length,
        })
      }

      if (self.data.deletedType == 1) {
        //编辑选中删除
        self.countdeledataparamets(self.data.deleteList)
        self.setData({
          deletedlistLeft: [],
        })
      }
    },
    // 左滑删除 跟编辑模式选中删除
    countdeledataparamets: function(arr) {
      //编辑后的删除按钮
      let self = this
      var id = ''
      var count = arr.length
      var nowprice = 0.0
      var nowbonus = 0
      var nowcount = 0
      if (count == 1) {
        id = arr[0].id
        nowprice = arr[0].indexitem.Price * arr[0].indexitem.Quantity
        nowbonus = arr[0].indexitem.Bonus * arr[0].indexitem.Quantity
        nowcount = arr[0].indexitem.Quantity
      } else {
        for (var i in arr) {
          id += arr[i].id + (i == count - 1 ? '' : ',')
          nowprice += arr[i].indexitem.Price * arr[i].indexitem.Quantity
          nowbonus += arr[i].indexitem.Bonus * arr[i].indexitem.Quantity
          nowcount += arr[0].indexitem.Quantity
        }
      }
      var url = api.ApiRootUrl_Shopping + 'DShoppingCart/DeleteShoppingCart?_mid=' + getApp().globalData.mallId + '&ids=' + id
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            var data = self.data.shopCartList
            var deledata = arr
            for (var g in deledata) {
              var firdata = deledata[g].id
              for (var i in data) {
                var shoplist = data[i].shopList
                for (var j in shoplist) {
                  var secdata = shoplist[j]
                  if (firdata == secdata.ID) {
                    shoplist.splice(j, 1)
                  }
                }
                if (shoplist.length < 1) {
                  data.splice(i, 1)
                }
              }
            }
            var isHaveNoSeckill = false //是否有非秒杀商品
            //console.log(JSON.stringify(data))
            for (var i in data) {
              var shoplist = data[i].shopList
              for (var j in shoplist) {
                if (!shoplist[j].IsInSeckill) {
                  isHaveNoSeckill = true
                }
              }
            }
            if (data.length < 1) {
              self.setData({
                isEdit: false,
                ischeckall: false,
                isHaveNoSeckill: isHaveNoSeckill,
              })
            }
            //console.log(isHaveNoSeckill)
            var shopTotalPrice = parseFloat(self.data.shopTotalPrice)
            var shopTotalBonus = parseFloat(self.data.shopTotalBonus)
            var shopTotalCount = self.data.shopTotalCount
            if (self.data.deletedType == 3 && arr.length > 0 && arr[0].indexitem.ischeckshop) {
              //不是编辑模式并且是左滑删除没有选中的商品时候 1编辑删除 2 失效商品删除 3 左滑删除
              shopTotalPrice = parseFloat(self.data.shopTotalPrice) - parseFloat(nowprice)
              shopTotalBonus = parseFloat(self.data.shopTotalBonus) - parseFloat(nowbonus)
              shopTotalCount = self.data.shopTotalCount - nowcount
            }
            if (self.data.deletedType == 2 || self.data.deletedType == 1) {
              shopTotalPrice = parseFloat(self.data.shopTotalPrice) - parseFloat(nowprice)
              shopTotalBonus = parseFloat(self.data.shopTotalBonus) - parseFloat(nowbonus)
              shopTotalCount = self.data.shopTotalCount - nowcount
            }

            self.setData({
              shopCartList: data,
              shopTotalPrice: shopTotalPrice > 0 ? shopTotalPrice.toFixed(2) : 0.0,
              // shopTotalPriceShow: common.numSeparateFormat(shopTotalPrice.toFixed(2)).split('.'),
              shopTotalBonus: shopTotalBonus > 0 ? shopTotalBonus.toFixed(0) : 0,
              shopTotalCount: shopTotalCount > 0 ? shopTotalCount : 0,
              showDelete: false,
              // discountDesc: shopTotalPrice > 0 ? '已享6折优惠' : '',
            })
            if (data.length < 1) {
              self.setData({
                ishowdata: true,
                shopCartList: [],
              })
            } else {
              let cardids = []
              data.forEach(items => {
                items.shopList.forEach(item => {
                  if (((item.ExpensesType & 1) == 1 || item.ExpensesType == 4) && item.Price > 0) {
                    cardids.push(item.ID)
                  }
                })
              })
              self.gettotalapi(cardids)
            }
          },
        },
      )
    },
    handleConfirmTransferType(e) {
      let self = this
      this.setData({
        ['showTransferData.isShow']: false,
      })
      var idlist = []
      for (var i in self.data.shopCartList) {
        for (var j in self.data.shopCartList[i].shopList) {
          var data = self.data.shopCartList[i].shopList[j]
          if (data.ischeckshop && data.StoreCount > 0 && data.IsValid) {
            idlist.push(data.ID)
          }
        }
      }
      var url =
        this.domain +
        'a/shopping/' +
        getApp().globalData.mallId +
        '/Order/Confirm' +
        '?shoppingCartIdsStr=' +
        JSON.stringify(idlist) +
        '&propertyValueIds=0' +
        '&transfer=' +
        e.detail.transfer
      if (!common.isNullOrEmpty(this.data.distributionCode)) {
        url += '&distributionCode=' + self.data.distributionCode
      }
      if (!common.isNullOrEmpty(e.detail.UniqueID)) {
        url += `&uniqueID=${e.detail.UniqueID}`
      }
      common.goRoutePage(url)
    },
    canleTransferType() {
      this.setData({
        ['showTransferData.isShow']: false,
      })
    },
    //结算
    settleBtn: function() {
      let self = this
      if (self.data.CheckBonus && self.data.userBouns < self.data.shopTotalBonus) {
        this.setData({
          showErrorModel: true,
        })
      } else {
        self.setData({
          ['showTransferData.isShow']: true,
        })
      }
    },
    hideErrModel: function() {
      let self = this
      this.setData({
        showDelete: false,
        showErrorModel: false,
      })
    },
    //获取元素自适应后的实际宽度
    getEleWidth: function(w) {
      var real = 0
      try {
        var res = wx.getSystemInfoSync().windowWidth
        var scale = 750 / 2 / (w / 2) //以宽度750px设计稿做宽度的自适应
        real = Math.floor(res / scale)
        return real
      } catch (e) {
        return false
      }
    },
    initEleWidth: function() {
      // var delBtnWidth = this.getEleWidth(this.data.delBtnWidth)
      var that = this
      const query = wx.createSelectorQuery()
      query.select('#w').boundingClientRect()
      query.exec(function(res) {
        that.setData({
          delBtnWidth: res[0].width,
        })
      })
    },
    touchS: function(e) {
      if (e.touches.length == 1) {
        this.setData({
          //设置触摸起始点水平方向位置
          startX: e.touches[0].clientX,
        })
      }
    },
    touchM: function(e) {
      if (e.touches.length == 1) {
        //手指移动时水平方向位置
        var moveX = e.touches[0].clientX
        //手指起始点位置与移动期间的差值
        var disX = this.data.startX - moveX
        var delBtnWidth = this.data.delBtnWidth
        var txtStyle = ''
        if (disX == 0 || disX < 0) {
          //如果移动距离小于等于0，说明向右滑动，文本层位置不变
          txtStyle = 'left:0px'
        } else if (disX > 0) {
          //移动距离大于0，文本层left值等于手指移动距离
          txtStyle = `transform: translateX(-${disX}px)`
        }
        //获取手指触摸的是哪一项
        var storeidx = e.currentTarget.dataset.storeidx
        var shopidx = e.currentTarget.dataset.shopidx
        // console.log(storeidx + '...' + shopidx)
        var list = this.data.shopCartList
        list[storeidx].shopList[shopidx].txtStyle = txtStyle
        //更新列表的状态
        this.setData({
          shopCartList: list,
        })
      }
    },
    touchE: function(e) {
      if (e.changedTouches.length == 1) {
        //手指移动结束后水平位置
        var endX = e.changedTouches[0].clientX
        //触摸开始与结束，手指移动的距离
        var disX = this.data.startX - endX
        var delBtnWidth = this.data.delBtnWidth
        //如果距离小于删除按钮的1/2，不显示删除按钮
        var txtStyle = disX > delBtnWidth / 2 ? `transform: translateX(-${delBtnWidth}px)` : `transform: translateX(0px)`
        var marStyle = disX > delBtnWidth / 2 ? 'margin-left:-16rpx' : 'margin-left:0'
        //获取手指触摸的是哪一项
        var storeidx = e.currentTarget.dataset.storeidx
        var shopidx = e.currentTarget.dataset.shopidx
        var shopCartList = this.data.shopCartList
        shopCartList[storeidx].shopList[shopidx].txtStyle = txtStyle
        shopCartList[storeidx].shopList[shopidx].marStyle = marStyle
        //更新列表的状态
        this.setData({
          shopCartList: shopCartList,
        })
      }
    },
    delShopItem: function(e) {
      //获取手指触摸的是哪一项
      var storeidx = e.currentTarget.dataset.storeidx
      var shopidx = e.currentTarget.dataset.shopidx
      var shopCartList = this.data.shopCartList

      //编辑和结算的都要删除
      var deleteList = []
      deleteList.push({
        indexitem: shopCartList[storeidx].shopList[shopidx],
        id: shopCartList[storeidx].shopList[shopidx].ID,
        index: [storeidx, shopidx],
      })
      this.setData({
        deletedlistLeft: deleteList,
        deletedType: 3,
      })

      let self = this
      if (self.data.deletedlistLeft.length > 0) {
        self.setData({
          showDelete: true,
          title2: '确定删除这' + self.data.deletedlistLeft.length + '件商品吗?',
        })
      }

      //this.hideRefuseConModal({ type:"confirmCallBack"});
    },
  }),
)
