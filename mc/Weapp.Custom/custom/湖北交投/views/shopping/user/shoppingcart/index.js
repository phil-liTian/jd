const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')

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
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44 + 68),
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
      gohomeBtnURL: '',
    },
    handleRefresh () {
      if (!this.data.isEdit) {
        this.loadfun()
      }
      this.pullDownComponent.loadingStatus(2, false)
    },

    //获取规格弹框高度计算
    getquanHeight: function (e) {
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
                    : `height:${parseFloat(quanheight).toFixed(0)}px`,
              })
            }
          })
          .exec()
      })
    },
    // 券弹框
    showQuanToast: function (e) {
      this.setData({
        toastData: e.detail,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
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
    loadfun () {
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
    onHide: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    //点击弹框隐藏
    showAlert () {
      this.setData({
        shownorm: false,
      })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    /**
     * 生命周期函数--监听页面加载
     */

    onLoad: function (option) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        channelCode: option?.channelCode || '',
        title: `${getApp().globalData.jifen}不足，无法购买`,
        jifen: getApp().globalData.jifen,
      })
      this.setData({
        gohomeBtnURL: `${this.domain}a/shopping/${getApp().globalData.mallId}`,
      })
      this.getMallConfig()
    },
    //获取商场配置gohome 按钮点击跳转地址
    getMallConfig () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}Config/GetMallConfigByMallID?_mid=${getApp().globalData.mallId}`,
        {},
        {
          successCallback: function (res) {
            if (!common.isNullOrEmpty(res?.d.CartGuideLink)) {
              self.setData({
                gohomeBtnURL: res?.d.CartGuideLink,
              })
            }
          },
        }
      )
    },
    gotoDiscountShopList: function (e) {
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
    getShopCoupon: function (shopid) {
      let self = this
      var shopids = []
      shopids.push(shopid)
      var postData = {
        shopIds: shopids,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Promotion/GetReceiveCouponList?_mid=${getApp().globalData.mallId}`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null && res.d.length > 0) {
            res.d.forEach(item => {
              item.priceClass = (`${item.Price}`).length >= 5 ? 'top-moneys' : 'top-money'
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
        errorCallback (res) {
          self.setData({
            promotionCouponList: [],
          })
        },
      })
    },
    //用户领取优惠券
    userGetCoupon: function (e) {
      let self = this
      var couponid = e.currentTarget.dataset.couponid
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping 
        }Promotion/UserGetCoupon?_mid=${ 
          getApp().globalData.mallId 
        }&id=${ 
          couponid 
        }&openid=${ 
          common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}` || '',
        {},
        {
          successCallback: function (res) {
            if (res != null && res.m == 1) {
              self.getShopCoupon(self.data.selectedPromotionCouponShopID)
              common.showToast('领取成功')
            } else {
              var errTip = common.isNullOrEmpty(res.e) ? '领取失败' : res.e
              common.showToast(errTip)
            }
          },
          errorCallback: function (res) {
            var errTip = common.isNullOrEmpty(res.e) ? '领取失败' : res.e
            common.showToast(errTip)
          },
        }
      )
    },
    //优惠弹框
    discountbar (e) {
      let self = this
      self.getShopCoupon(e.currentTarget.dataset.shopids)
      var itemdata = self.data.shopCartList[e.currentTarget.dataset.index].shopList[0]
      this.setData({
        isShowdiscount: true,
        discountItemData: itemdata,
      })
    },
    closediscount () {
      this.setData({
        isShowdiscount: false,
      })
    },
    gohome: function () {
      let self = this
      common.goRoutePage(self.data.gohomeBtnURL, 'reLaunch')
    },
    //判断用户是否是会员
    getUserAndMallCard: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let info = res.d
            if (info.SyncState != 2) {
              var redirect = self.pageUrl
              var obcUrl = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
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
        errorCallback: function (res) {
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
    getUserbonus: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}UserInfo/GetUserAndBonus?_mid=${getApp().globalData.mallId}`,
        {},
        {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              self.setData({
                userBouns: res.d.Bonus,
              })
            }
          },
        }
      )
    },
    //获取商品详情
    getdetail: function (id, defaultData) {
      let self = this
      var postData = { id: id, mallId: getApp().globalData.mallId,supportSeckill:true }

      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}product/get/detail` ,
        postData,
        {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              var data = res.d
              self.setData({
                shopdetail: data,
              })
              var urlold = 'i1.chudy.cn/'
              var url = data.PhotoDefault
              if (url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              self.setData({
                defauleimage: common.formatImgUrl(url, 160, 160, 0, 80, 'jpg'),
              })
              var skuList = data.SkuList
              self.initAttributeData(data.PropertyValueList, data.SkuList)
              //设置默认规则自动选中
              self.setDefaultSku(res.d.SkuList, defaultData)
            }
          },
          errorCallback: function (res) {},
        }
      )
    },
    //处理商品规格
    initAttributeData: function (attrl, skul) {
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
    compare: function (property) {
      return function (a, b) {
        var value1 = a[property]
        var value2 = b[property]
        return value1 - value2
      }
    },

    //设置默认规则自动选中
    setDefaultSku: function (skuData, propertyValueData) {
      let self = this
      var defaultSku = null
      var provalueids = propertyValueData.propertyValueIds

      for (var i = 0; i < skuData.length; i++) {
        if (skuData[i].PropertyValueIds.indexOf(provalueids) != -1) {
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
      self.data.shopItemdata.Bonus = defaultSku.Bonus
      self.data.shopItemdata.Price = defaultSku.SkuPrice
      var indexcur = self.data.nowcurrentindexs
      var proidArray = defaultSku.PropertyValueIds.split(',')
      if (defaultSku != null && !!defaultSku.PutInIDList && defaultSku.PutInIDList.length > 0) {
        let quanList = defaultSku.PutInIDList.map(item => {
          return {
            ID: item,
            showCustomText: true,
            quanText: 'X1',
          }
        })
        self.data.shopItemdata.customQuanData = {
          maxDisplay: '', //最大展示条数
          quanList,
        }
      }
      self.setData({
        shopItemdata: self.data.shopItemdata,
        chooseIdarr: proidArray,
      })
      self.selectedDeal(proidArray, '')
    },
    //处理选中的id
    chooseid: function (chooseidarr, arr) {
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
            // if (!common.isNullOrEmpty(arr1.img)) {
            // 	self.setData({
            // 		defauleimage: common.formatImgUrl(arr1.img, 80, 80, 0, 100, 'png'),
            // 	})
            // }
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
    selectedDeal: function (chooseidarr, nowselectindex, nowid) {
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
            defauleimage: common.formatImgUrl(skuone[nowindex[1]].img, 160, 160, 0, 80, 'jpg'),
          })
        }
        skutwo = JSON.parse(JSON.stringify(arr[0].ids[nowindex[1]].infor))
        if (chooseidarr[nowselectindex[0]] == 0) {
          skutwo.forEach(function (item) {
            if (!item.canSelected) {
              item.canSelected = true
            }
          })
          if (self.data.attributes[0].allSelect) {
            skuone.forEach(function (item) {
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
          skuone.forEach(function (item) {
            if (!item.canSelected) {
              item.canSelected = true
            }
          })
          if (self.data.attributes[0].allSelect) {
            skutwo.forEach(function (item) {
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
      self.data.shopItemdata.PropertyValueNames = skuNameStr.join('')
      self.setData({
        shopItemdata: self.data.shopItemdata,
        currentColor: indexarr,
        chooseStr: skuNameStr.join(';'),
        skuone: skuone,
        skutwo: skutwo,
      })
    },

    //商品规格选中处理
    aVSelected: function (choseidarr) {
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
      if (defaultSku == null) {
        self.setData({
          shopItemdata: {
            notChoose: true,
          },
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
      defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
      defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
      defaultSku.Bonus = defaultSku.Bonus
      defaultSku.Price = defaultSku.SkuPrice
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
        shopItemdata: defaultSku,
      })
    },
    //获取 活动商品
    async getActivityShops (ProductIDList){
      try{
        const url = `${api.ApiRootUrl_Shopping}/product/GetPointsCash`
        const {m,d} = await common.invokeAPI(url,{mallId:getApp().globalData.mallId ,IsCart:true,ProductIDList})
        if(m === 1){
          return d.map(i=>{
            return {
              activityPoints:i.Points,
              activityPrice:i.Price,
              activityProductID:i.ProductID,
              activityPropertyValueIds:i.PropertyValueIds,
              isActivityShop:!!(i.Points && i.Price),
            }
          })
        }
      }catch(e){
        return []
      }
    },
    //获取购物列表
    getShopList: function (isfirst) {
      let self = this
      wx.showLoading({
        title: '加载中...',
        mask: true,
      })
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}UserInfo/GetListShoppingCart?_mid=${getApp().globalData.mallId}&supportSeckill=true`,
        {},
        {
          successCallback: async function (res) {
            var resData = {}
            wx.hideLoading()
            var cartlist = []
            var setlist = []
            if (res.d != null && res.d.ShoppingCartList != null && res.d.ShoppingCartList.length > 0) {
              //处理积分抵现 商品
              const r = await self.getActivityShops(res.d.ShoppingCartList.map(i=>i.ProductID))
              // res.d.ShoppingCartList.forEach(item=>{
              //   const aItem = r.find(i=>i.ProductID == item.ProductID)
              //   if(aItem){
              //     item = Object.assign(item,aItem)
              //   }
              // })
              var urlold = 'i1.chudy.cn/'
              // 计算总价
              var shopTotalPrice = 0
              var shopTotalBonus = 0
              var shopTotalCount = 0
              var isHaveSeckill = false
              var isHaveNoSeckill = false //是否有非秒杀商品
              self.setData({
                CheckBonus: res.d.CheckBonus,
              })
              for (var i = 0; i < res.d.ShoppingCartList.length; i++) {
                var arr = res.d.ShoppingCartList[i]
                const aItem = r.find(i=>i.activityProductID == arr.ProductID)
                if(aItem){
                  Object.assign(arr,aItem)
                }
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
                if (arr.OnSaleStatus == 1 && arr.StoreCount > 0 && arr.Status == 1 && arr.Quantity <= arr.StoreCount && arr.CloseType == 0) {
                  if (arr.Quantity >= arr.StoreCount) {
                    shopTotalCount += arr.StoreCount
                  } else {
                    shopTotalCount += arr.Quantity
                  }
                  //shopTotalCount += arr.Quantity;
                }
                arr.Photo = common.isNullOrEmpty(url) ? '' : common.formatImgUrl(url, 146 * 2, 134 * 2, 0, 80, 'jpg')
                //arr.PropertyValueNames = arr.PropertyValueNames.join('');
                arr.Price = arr.Price.toFixed(2)
                arr.Bonus = arr.Bonus.toFixed(0)
                arr.url = `${self.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${arr.ProductID}&sid=${arr.ShopID}`
                if (arr.OnSaleStatus == 1 && arr.Status == 1 && arr.StoreCount > 0 && arr.Quantity <= arr.StoreCount && arr.CloseType == 0) {
                  //在售 并且有库存且选中的数量大于库存才计算总价arr.Quantity <= arr.StoreCount
                  isfirst ? (arr.ischeckshop = true) : ''
                  isfirst ? setlist.push(arr.ID) : ''
                  if (((arr.ExpensesType & 1) == 1 || arr.ExpensesType == 4) && arr.Price > 0) {
                    shopTotalPrice += arr.Price * arr.Quantity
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
                  if (secdata[j].OnSaleStatus != 1 || secdata[j].StoreCount < 1 || secdata[j].Status != 1 || secdata[j].CloseType != 0) {
                    //下架或者没有库存的时候 禁用冻结时候
                    countdis++
                    disablelist.push(secdata[j])
                  }
                }
                secdata[0].couponarry = couponarry
                secdata[0].discountStr = discountStr
                secdata[0].discountPageUrl = `${self.domain}a/shopping/${getApp().globalData.mallId}/product/list?refids=${JSON.stringify(discountID)}`
              }
              console.log(cartlist,'cartlist')
              self.setData({
                disablecoutn: countdis,
                shopCartList: cartlist,
                shopTotalBonus: shopTotalBonus.toFixed(0),
                shopTotalPrice: shopTotalPrice.toFixed(2),
                shopTotalCount: shopTotalCount,
                disablelist: disablelist,
                isHaveNoSeckill: isHaveNoSeckill,
              })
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
          errorCallback: function (res) {
            wx.hideLoading()
            self.setData({
              ishowdata: true,
              shopCartList: [],
            })
          },
        }
      )
    },

    //处理定时器
    handleInterval: function () {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    timeInterval: function () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    //倒计时处理
    countdown: function () {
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
                h = `0${h}`
              }
              if (s < 10) {
                s = `0${s}`
              }
              if (m < 10) {
                m = `0${m}`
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
    getServerTime: function () {
      let self = this
      let url = `${api.ApiRootUrl_Shopping}seckill/getservertime`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            if (res.d != null) {
              let time = res.d
              let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
              self.setData({
                serverTime: serverTime,
              })
              self.handleInterval()
            }
          },
          errorCallback: function (res) {},
        }
      )
    },

    //一键清理失效商品
    dealdisabledBtn: function () {
      let self = this
      if (self.data.disablecoutn > 0) {
        self.setData({
          showDelete: true,
          deletedType: 2,
          title2: `确定删除这${self.data.disablecoutn}件商品吗?`,
        })
      }
    },

    //计算总价
    countTotallparametes: function (shopCartList) {
      let self = this
      var shopTotalPrice = 0
      var shopTotalBonus = 0
      var shopTotalCount = 0
      var deledatearr = []
      for (var i in shopCartList) {
        var data = shopCartList[i].shopList
        for (var j in data) {
          var listdata = data[j]
          if (
            listdata.OnSaleStatus == 1 &&
            listdata.Status == 1 &&
            listdata.StoreCount > 0 &&
            listdata.Quantity <= listdata.StoreCount &&
            listdata.CloseType == 0
          ) {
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
        shopTotalCount: shopTotalCount > 0 ? shopTotalCount : 0,
      })
    },
    //店铺选择
    checkstore: function (e) {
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
          if (
            listdata.OnSaleStatus == 1 &&
            listdata.Status == 1 &&
            listdata.StoreCount > 0 &&
            listdata.Quantity <= listdata.StoreCount &&
            listdata.CloseType == 0
          ) {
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

    storeFunc: function (arr, store) {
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
    editDelete: function (shopCartList, storeidx, shopidx) {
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
    checkshop: function (e) {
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
    shopFunc: function (arr, store, stop) {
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
    checkallbtn: function () {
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
    checkallFun: function (arr) {
      var ischeckall = this.data.ischeckall
      if (ischeckall) {
        arr.forEach(store => {
          store.ischeckstore = false
          store.shopList.forEach(shop => {
            if (shop.OnSaleStatus == 1 && shop.Status == 1 && shop.StoreCount > 0 && shop.Quantity <= shop.StoreCount && shop.CloseType == 0) {
              shop.ischeckshop = false
            }
          })
        })
      } else {
        arr.forEach(store => {
          store.ischeckstore = true
          store.shopList.forEach(shop => {
            if (shop.OnSaleStatus == 1 && shop.Status == 1 && shop.StoreCount > 0 && shop.Quantity <= shop.StoreCount && shop.CloseType == 0) {
              shop.ischeckshop = true
            }
          })
        })
      }
      return arr
    },

    //检查是否全部选中
    ischeckallshop: function (arr) {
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
    checkcolor: function (e) {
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
    checkID: function (nowselectindex, nowid) {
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
    callbackA: function (e) {
      let self = this
      var storeidx = e.currentTarget.dataset.curstore
      var shopidx = e.currentTarget.dataset.curshop
      var quantity = parseInt(e.detail.count)
      var nowdata = self.data.shopCartList[storeidx].shopList[shopidx]
      var oldquantity = nowdata.Quantity

      if (quantity != 0 && quantity != oldquantity && nowdata.OnSaleStatus == 1 && nowdata.Status == 1 && nowdata.StoreCount > 0) {
        self.updateQuantity(storeidx, shopidx, quantity)
      }
    },

    //更新购物车数量
    updateQuantity: function (storeidx, shopidx, quantity) {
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
      var url = `${api.ApiRootUrl_Shopping}UserInfo/UpdateQuantityShoppingCart?_mid=${getApp().globalData.mallId}&id=${id}&quantity=${quantity}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            var margin = quantity - oldquantity
            data.Quantity = quantity
            if (shopCartList[storeidx].shopList[shopidx].ischeckshop) {
              var shopTotalPrice = parseFloat(self.data.shopTotalPrice) + parseFloat(data.Price) * margin
              var shopTotalBonus = parseFloat(self.data.shopTotalBonus) + parseFloat(data.Bonus) * margin
              var shopTotalCount = self.data.shopTotalCount + margin
              self.setData({
                shopTotalPrice: shopTotalPrice.toFixed(2),
                shopTotalBonus: shopTotalBonus.toFixed(0),
                shopTotalCount: shopTotalCount,
              })
            }
            self.setData({
              shopCartList: shopCartList,
            })
          },
          errorCallback: function (res) {
            self.setData({
              shopCartList: shopCartList,
            })
            common.showToast(res.e)
          },
        }
      )
    },
    //显示规格
    shownorm: function (e) {
      let self = this
      var currentdata = e.currentTarget.dataset.currentdata
      var nowcurrentindexs = e.currentTarget.dataset.nowcurrentindexs
      currentdata.Bonus = currentdata.Bonus
      currentdata.Price = currentdata.Price
      self.getdetail(currentdata.ProductID, {
        propertyValueIds: currentdata.PropertyValueIds,
      })
      this.setData({
        shownorm: true,
        shownorm1: true,
        shopItemdata: currentdata,
        nowcurrentindexs: nowcurrentindexs,
      })
    },
    //关闭规格
    closenorm: function () {
      var that = this
      that.setData({
        shownorm1: false,
      })
      setTimeout(function () {
        that.setData({
          shownorm: false,
        })
      }, 200)
    },
    //确认更改所选规格
    makesurechoose: function () {
      let self = this
      var currentindex = self.data.nowcurrentindexs
      var propertyValuesid = self.data.chooseIdarr.join(',')
      var dealdata = self.data.shopCartList[currentindex[0]].shopList
      var olddata = dealdata[currentindex[1]]
      var data = self.data.shopItemdata
      var productid = olddata.ProductID
      var shopid = olddata.ShopID
      var id = olddata.ID
      //选中规格与当前规格相同直接关闭规格弹框
      if (olddata.PropertyValueIds == propertyValuesid) {
        self.setData({
          shownorm: false,
        })
        return
      }
      var quantity = olddata.Quantity
      var nowprice = common.isNullOrEmpty(data.SkuPrice) ? 0 : data.SkuPrice
      var nowBonus = common.isNullOrEmpty(data.Bonus) ? 0 : data.Bonus
      var url =
        `${api.ApiRootUrl_Shopping 
        }UserInfo/UpdateSku/?_mid=${ 
          getApp().globalData.mallId 
        }&productID=${ 
          productid 
        }&shopID=${ 
          shopid 
        }&id=${ 
          id 
        }&propertyvalueIds=${ 
          propertyValuesid 
        }&quantity=${ 
          quantity}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            olddata.StoreCount = data.StoreCount
            olddata.minLimit = olddata.StoreCount < 1 ? 0 : 1
            olddata.QtyLimit = common.isNullOrEmpty(olddata.QtyLimit) ? olddata.StoreCount : olddata.QtyLimit
            olddata.maxlimit = olddata.StoreCount < 1 ? 0 : Math.min(olddata.StoreCount, olddata.QtyLimit)
            //如果选择规格后现有购物车里面有当前规格则合并，没有则执行以下操作
            var iscontainNowPropertys = false
            var sameIndex = 0
            var checkshopIsChoose = false
            var isallCheck = false
            var quantityNew = 0
            // 当前选中的商品 ProductID 与列表中的ProductID相同 并且当前选中的 PropertyValueIds 与当前列表中的PropertyValueIds相同，则认定为选中的规格与当前列表有相同规格的商品 需要合并
            for (var m in dealdata) {
              if (dealdata[m].ProductID == dealdata[currentindex[1]].ProductID && dealdata[m].PropertyValueIds == propertyValuesid) {
                iscontainNowPropertys = true
                sameIndex = m
                quantityNew += dealdata[m].Quantity
                if (dealdata[m].ischeckshop || olddata.ischeckshop) {
                  checkshopIsChoose = true
                }
                if (dealdata[m].ischeckshop && olddata.ischeckshop) {
                  isallCheck = true
                }
              }
            }
            var oldprice = common.isNullOrEmpty(olddata.Price) ? 0 : olddata.Price
            var oldBonus = common.isNullOrEmpty(olddata.Bonus) ? 0 : olddata.Bonus
            var marginprice = nowprice - oldprice
            var marginBouns = nowBonus - oldBonus
            if (olddata.ischeckshop) {
              var shopTotalPrice = parseFloat(self.data.shopTotalPrice) + parseFloat(marginprice) * quantity
              var shopTotalBonus = parseFloat(self.data.shopTotalBonus) + parseFloat(marginBouns) * quantity
              self.setData({
                shopTotalPrice: shopTotalPrice.toFixed(2),
                shopTotalBonus: shopTotalBonus.toFixed(0),
              })
            }

            if (checkshopIsChoose && !isallCheck) {
              var shopTotalPrice =
                parseFloat(self.data.shopTotalPrice) + (olddata.ischeckshop ? parseFloat(nowprice) * quantityNew : parseFloat(nowprice) * quantity)
              var shopTotalBonus =
                parseFloat(self.data.shopTotalBonus) + (olddata.ischeckshop ? parseFloat(nowBonus) * quantityNew : parseFloat(nowBonus) * quantity)
              self.setData({
                shopTotalPrice: shopTotalPrice.toFixed(2),
                shopTotalBonus: shopTotalBonus.toFixed(0),
                shopTotalCount: self.data.shopTotalCount + (olddata.ischeckshop ? quantityNew : quantity),
              })
            }
            olddata.Price = nowprice
            olddata.Bonus = nowBonus
            olddata.IsInSeckill = data.IsInSeckill
            olddata.SeckillBeginTime = data.SeckillBeginTime
            olddata.SeckillEndTime = data.SeckillEndTime
            olddata.SeckillID = data.SeckillID

            if (iscontainNowPropertys) {
              self.data.shopCartList[currentindex[0]].shopList[sameIndex].ischeckshop = checkshopIsChoose
              self.data.shopCartList[currentindex[0]].shopList[sameIndex].Quantity = quantity + quantityNew
              self.data.shopCartList[currentindex[0]].shopList[sameIndex].ID = self.data.shopCartList[currentindex[0]].shopList[currentindex[1]].ID
              self.data.shopCartList[currentindex[0]].shopList.splice(currentindex[1], 1)
            } else {
              olddata.PropertyValueNames = self.data.chooseStr
              olddata.Photo = self.data.defauleimage
              olddata.PropertyValueIds = propertyValuesid
              self.data.shopCartList[currentindex[0]].shopList[currentindex[1]] = olddata
            }
            self.setData({
              shopCartList: self.data.shopCartList,
            })
            if (iscontainNowPropertys) {
              var shoplistnew = self.shopFunc(self.data.shopCartList, currentindex[0])
              self.ischeckallshop(shoplistnew)
              self.setData({
                shopCartList: shoplistnew,
              })
            }
            if (data.IsInSeckill) {
              self.getServerTime()
            }

            self.setData({
              shownorm: false,
            })
            // //确认更改以后如果在售默认数量为1
            // self.updateQuantity(currentindex[0], currentindex[1], 1 - quantity, 1);
          },
          errorCallback: function (res) {
            common.showToast(res.e)
          },
        }
      )
    },
    //商品规格更改后去重 // 目前不做处理
    removeSameSKUinShopCardList: function (olddata) {
      let self = this
      var iscontain = false
      var data = self.data.shopCartList
      for (var i in data) {
        var secdata = data[i].shopList
        for (var j in secdata) {
          var nowdata = secdata[j]
          var nowPropertyValueIds = secdata[j].PropertyValueIds
          if (olddata.PropertyValueIds == nowPropertyValueIds) {
            //之前列表包含相同规格的,删除现在操作的项，并在之前商品数量加一，库存减一 ，如果当前项没选中，相同项为选中状态 ,库存库存库存库存库存
            iscontain = true
            secdata[j].Quantity += olddata.Quantity
          }
        }
      }
      if (iscontain) {
        var currentindex = self.data.nowcurrentindexs
        self.data.shopCartList[currentindex[0]].shopList.splice(currentindex[1], 1)
      }

      self.setData({
        shopCartList: data,
      })
      return iscontain
    },
    //编辑
    cartedit: function () {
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
            if (
              listdata.OnSaleStatus != 1 ||
              listdata.Status != 1 ||
              listdata.StoreCount < 1 ||
              listdata.Quantity > listdata.StoreCount ||
              listdata.CloseType != 0
            ) {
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
    deleteBtn: function (e) {
      let self = this
      var count = self.data.deleteList.length
      if (count < 1) {
        common.showToast('请选择要删除的商品')
        return
      }
      this.setData({
        showDelete: true,
        title2: `确定删除这${count}件商品吗?`,
        deletedType: 1,
      })
    },
    hideRefuseConModal: function (e) {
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
          `${api.ApiRootUrl_Shopping}UserInfo/OneClearFail?_mid=${getApp().globalData.mallId}`,
          {},
          {
            successCallback: function (res) {
              var data = self.data.shopCartList
              var deepData = JSON.parse(JSON.stringify(data))
              var disbelid = []
              var isAllEmpty = false //是否所有商户下的商品都失效
              for (var i = deepData.length - 1; i >= 0; i--) {
                var secdata = deepData[i].shopList
                for (var j = secdata.length - 1; j >= 0; j--) {
                  if (secdata[j].Status != 1 || secdata[j].OnSaleStatus != 1 || secdata[j].StoreCount < 1 || secdata[j].CloseType != 0) {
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
          }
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
    countdeledataparamets: function (arr) {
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
      var url = `${api.ApiRootUrl_Shopping}UserInfo/deleteShoppingCart?_mid=${getApp().globalData.mallId}&ids=${id}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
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
              shopTotalBonus: shopTotalBonus > 0 ? shopTotalBonus.toFixed(0) : 0,
              shopTotalCount: shopTotalCount > 0 ? shopTotalCount : 0,
              showDelete: false,
            })
            if (data.length < 1) {
              self.setData({
                ishowdata: true,
                shopCartList: [],
              })
            }
          },
        }
      )
    },
    //结算
    settleBtn: function () {
      let self = this
      if (self.data.CheckBonus && self.data.userBouns < self.data.shopTotalBonus) {
        this.setData({
          showErrorModel: true,
        })
      } else {
        var idlist = []
        for (var i in self.data.shopCartList) {
          for (var j in self.data.shopCartList[i].shopList) {
            var data = self.data.shopCartList[i].shopList[j]
            if (data.ischeckshop && data.OnSaleStatus == 1 && data.StoreCount > 0 && data.Status == 1 && data.CloseType == 0) {
              idlist.push(data.ID)
            }
          }
        }
        var url =
          `${this.domain}a/shopping/${getApp().globalData.mallId}/Order/Confirm` + `?shoppingCartIdsStr=${idlist.join(',')}&propertyValueIds=0`
        if (this.data.channelCode) {
          url += `channelCode=${channelCode}`
        }
        common.goRoutePage(url)
      }
    },
    hideErrModel: function () {
      let self = this
      this.setData({
        showDelete: false,
        showErrorModel: false,
      })
    },
    //获取元素自适应后的实际宽度
    getEleWidth: function (w) {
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
    initEleWidth: function () {
      // var delBtnWidth = this.getEleWidth(this.data.delBtnWidth)
      var that = this
      const query = wx.createSelectorQuery()
      query.select('#w').boundingClientRect()
      query.exec(function (res) {
        that.setData({
          delBtnWidth: res[0].width,
        })
      })
    },
    touchS: function (e) {
      if (e.touches.length == 1) {
        this.setData({
          //设置触摸起始点水平方向位置
          startX: e.touches[0].clientX,
        })
      }
    },
    touchM: function (e) {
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
          // txtStyle = 'left:-' + disX + 'px'
          // if (disX >= delBtnWidth) {
          //   //控制手指移动距离最大值为删除按钮的宽度
          //   txtStyle = 'left:-' + delBtnWidth + 'px'
          // }
          // txtStyle = 'left:-' + disX + 'px'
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
    touchE: function (e) {
      if (e.changedTouches.length == 1) {
        //手指移动结束后水平位置
        var endX = e.changedTouches[0].clientX
        //触摸开始与结束，手指移动的距离
        var disX = this.data.startX - endX
        var delBtnWidth = this.data.delBtnWidth
        //如果距离小于删除按钮的1/2，不显示删除按钮
        var txtStyle = disX > delBtnWidth / 2 ? `transform: translateX(-${delBtnWidth}px)` : 'transform: translateX(0px)'
        //获取手指触摸的是哪一项
        var storeidx = e.currentTarget.dataset.storeidx
        var shopidx = e.currentTarget.dataset.shopidx
        var shopCartList = this.data.shopCartList
        shopCartList[storeidx].shopList[shopidx].txtStyle = txtStyle
        //更新列表的状态
        this.setData({
          shopCartList: shopCartList,
        })
      }
    },
    delShopItem: function (e) {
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
          title2: `确定删除这${self.data.deletedlistLeft.length}件商品吗?`,
        })
      }

      //this.hideRefuseConModal({ type:"confirmCallBack"});
    },
  })
)
