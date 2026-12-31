// views/shopping/foodorder/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')

let scrollTimer = null

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 22,
      menuHgt: '',
      toView: '',
      shopList: null,
      isshowpop: false, // 商品弹框
      shopseachUrl: '',
      mapUrl: '',
      isShowdiscount: false, // 优惠弹框
      ShopInfo: {}, // 商户信息
      curmenu: 0,
      archtext: '',
      goodsInfo: {
        TotalCount: '',
        TotalPrice: '',
        TotalParkingFee: '',
        SkuList: [],
        CategorySummary: [],
        TotalPoints: 0,
      },
      lastdata: [],
      listdata: [],
      isshowdetail: false,
      detailId: '',
      listScrollTop: 0,
      screenWidth: 375,
      screenHeight: 750,
      isClickMenu: false,
      canScrolly: false,
    },
    onReachBottom() {
      this.setData({ canScrolly: true })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      let ht = getApp().globalData.windowHeight - 200
      this.setData({
        menuHgt: ht,
        shopseachUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/search/index?shopID=${options.id}&searchtype=1`,
        mapUrl: `${getApp().globalData.domain}a/map/${getApp().globalData.mallId}`,
        commentUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/commentlist?shopID=${options.id}&productID=0`,
        shopID: options?.id,
        screenWidth: wx.getSystemInfoSync().screenWidth,
        screenHeight: wx.getSystemInfoSync().screenHeight,
      })
    },

    // 获取商户信息
    getShopInfo() {
      var url = `${api.ApiRootUrl_Shopping}TakeOut/Get/Shop`
      let postData = {
        MallID: getApp().globalData.mallId,
        ShopID: this.data.shopID,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.ShopScore = parseFloat(result.ShopScore).toFixed(1) // Number.isInteger(result.ShopScore) ? `${result.ShopScore}.0` : result.ShopScore
            result.BackgroundUrl = result.BackgroundUrl
              ? common.formatImgUrl(result.BackgroundUrl, 750, 360, 1, 80)
              : 'https://i1.mallcoo.cn/sp_mall/75i8if41-059a-4c3d-93df-cfae78ce68ee.png'
            result.LogoUrl = result.LogoUrl ? common.formatImgUrl(result.LogoUrl, 128, 128, 1, 80) : ''
            let catedata = result.Categories.map(item => {
              return item.ID
            })
            result.TakeOutDesc = result.TakeOutDesc || ''
            result.Location = result.Location || ''
            result.TakeOutTime = result.TakeOutTime || ''
            result.Categories = result.Categories.map(m => ({ count: 0, ...m }))
            this.setData({
              ShopInfo: result,
              catedata,
            })
            this.findList()
          }
        },
      })
    },

    // 获取商户优惠券
    getShopArch() {
      var url = `${api.ApiRootUrl_Shopping}/TakeOut/Get/ShopPromotion`
      let postData = {
        MallID: getApp().globalData.mallId,
        ShopID: this.data.shopID,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d.CouponList
            if (result.length) {
              this.setData({
                archtext: result[0].CouponName,
                archdata: result,
              })
            }
          }
        },
      })
    },

    // 获取商户券
    getShopCoupon() {
      var postData = {
        shopIds: [this.data.shopID],
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Promotion/GetReceiveCouponList?_mid=${getApp().globalData.mallId}`, postData, {
        successCallback: res => {
          if (res != null && res.d != null && res.d.length > 0) {
            res.d.forEach(item => {
              item.priceClass = `${item.Price}`.length >= 5 ? 'top-moneys' : 'top-money'
            })
            this.setData({
              promotionCouponList: res.d,
              selectedPromotionCouponShopID: this.data.shopID,
            })
          } else {
            this.setData({
              promotionCouponList: [],
            })
          }
        },
        errorCallback(res) {
          this.setData({
            promotionCouponList: [],
          })
        },
      })
    },
    // 用户领取优惠券
    userGetCoupon(e) {
      var couponid = e.currentTarget.dataset.couponid
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}Promotion/UserGetCoupon?_mid=${getApp().globalData.mallId}&id=${couponid}&openid=${common.getCookie(
          siteCommon.Cookie_MiniProgramOpenIDName
        )}` || '',
        {},
        {
          successCallback: res => {
            if (res != null && res.m == 1) {
              this.getShopCoupon(this.data.selectedPromotionCouponShopID)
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

    getShopList(num) {
      var url = `${api.ApiRootUrl_Shopping}/TakeOut/Get/ProductList`
      let postData = {
        MallID: getApp().globalData.mallId,
        ShopID: this.data.shopID,
        CategoryID: num ? num : 0,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.forEach(f => {
              f.PhotoUrl = f.PhotoUrl ? common.formatImgUrl(f.PhotoUrl, 190, 190, 1, 80) : ''
            })
            this.setData({
              listdata: result,
            })
            this.findList()
          }
        },
      })
    },

    // 根据商品所属分类处理数据
    findList() {
      // arr1 左侧菜单ID列表, arr2 右侧列表数据
      const arr1 = this.data.catedata
      const arr2 = this.data.listdata
      if (!arr1?.length || !arr2?.length) return
      let arr = []
      arr2.map(bitem => {
        bitem.count = 0
        let Cate = bitem.CategoryIDList
        Cate.map(citem => {
          if (arr1.includes(citem)) {
            arr.push({ CID: citem, ...bitem })
          }
        })
      })
      console.log('arr', arr)

      // 根据cate筛选出数组
      let data = []
      arr1.map(item => {
        let filterarr = arr.filter(aitem => {
          return item == aitem.CID
        })
        data.push({ CID: item, list: filterarr })
      })

      // 把对应的catename拼上
      let newarr = []
      let Categories = this.data.ShopInfo.Categories
      let top = 0
      const ctx = this.data.screenWidth / 750
      data.map((ccitem, idx) => {
        const h = Math.round((ccitem.list.length * (190 + 48) + 58 - 10) * ctx)
        if (idx === 0) {
          top = 0
        } else {
          top += Math.round((data[idx - 1].list.length * (190 + 48) + 58 - 10) * ctx)
        }
        newarr.push(Object.assign({ Name: Categories[idx].Name, count: 0, top, height: h }, ccitem))
      })
      if (newarr.length) {
        const menuh = newarr[newarr.length - 1].top + newarr[newarr.length - 1].height
        const sh = this.data.screenHeight * 0.6
        this.setData({ menuHgt: sh })
      }
      console.log('data', data)
      console.log('newarr', newarr)
      this.setData({ lastdata: newarr })
      this.setShoped()
    },

    scrollHandle(res) {
      const self = this
      clearTimeout(scrollTimer)
      scrollTimer = setTimeout(() => {
        if (self.data.isClickMenu) {
          clearTimeout(scrollTimer)
          self.setData({ isClickMenu: false })
          return
        }
        let { scrollTop } = res.detail
        const index = self.data.lastdata.findIndex(f => f.top < scrollTop && (f.height + f.top > scrollTop))
        self.setData({ curmenu: index })
        if (scrollTop <= 5) {
          self.setData({ canScrolly: false })
        }
      }, 300)
    },

    // 点餐切换menu
    changemenu(e) {
      const { cateid, index, top } = e.currentTarget.dataset
      this.setData({
        cateid,
        curmenu: index,
        listScrollTop: `${top - 5 < 0 ? 0 : top - 5}px`,
        isClickMenu: true,
      })
    },

    getUserCart() {
      var url = `${api.ApiRootUrl_Shopping}/TakeOut/Get/UserCart`
      let postData = {
        MallID: getApp().globalData.mallId,
        ShopID: this.data.shopID,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            const { TotalCount, TotalPrice, TotalParkingFee, SkuList, CategorySummary, TotalPoints } = res.d
            if (SkuList?.length) {
              SkuList.forEach(f => {
                f.Photo = f.Photo ? common.formatImgUrl(f.Photo, 128, 128, 1, 80) : ''
              })
            }
            this.setData({
              goodsInfo: {
                TotalCount,
                TotalPrice,
                TotalParkingFee,
                SkuList,
                CategorySummary,
                TotalPoints,
              },
            })
            this.setShoped()
          }
        },
      })
    },

    setShoped() {
      const { SkuList } = this.data.goodsInfo
      const lastdata = this.data.lastdata
      const Categories = this.data.ShopInfo.Categories
      if (!lastdata?.length) return
      if (!SkuList?.length) {
        lastdata.forEach((f, index) => {
          f.list.forEach(_f => {
            _f.count = 0
          })
          Categories[index].count = 0
          Categories[index].top = f.top
        })
        this.setData({ lastdata, ['ShopInfo.Categories']: Categories })
        return
      }
      lastdata.forEach((f, index) => {
        let q = 0
        f.list.forEach(_f => {
          const i = SkuList.filter(s => s.ProductID === _f.ID)
          if (i.length) {
            const count = i.reduce((a, b) => b.Quantity + a, 0)
            _f.count = count
            q += count
          } else {
            _f.count = 0
          }
        })
        f.count = q
        Categories[index].count = q
        Categories[index].top = f.top
      })
      this.setData({ lastdata, ['ShopInfo.Categories']: Categories })
    },

    callbackA(res) {
      const id = res.currentTarget.id
      if (!id) return
      const [count, index, sindex] = id.split('_')
      const lastdata = this.data.lastdata
      const lastCount = lastdata[index].list[sindex].count
      const currCount = res.detail.count
      lastdata[index].list[sindex].count = res.detail.count
      this.setData({
        lastdata,
      })
      if (currCount > lastCount) {
        this.addCarts({
          MallID: getApp().globalData.mallId,
          ShopID: this.data.shopID,
          ProductID: lastdata[index].list[sindex].ID,
          SkuID: lastdata[index].list[sindex].SkuIDList[0],
          Quantity: 1,
        })
      } else {
        const CartID = this.data.goodsInfo.SkuList.find(f => f.ProductID === lastdata[index].list[sindex].ID)?.CartID || ''
        if (!CartID) return
        this.updateCarts({
          MallID: getApp().globalData.mallId,
          CartID,
          Quantity: -1,
        })
      }
    },

    callbackB(res) {
      console.log('callbackB', res)
      const [Quantity, index] = res.currentTarget.id.split('_')
      const ProductID = this.data.goodsInfo.SkuList[index].ProductID
      const CartID = this.data.goodsInfo.SkuList[index].CartID
      const currCount = res.detail.count
      const lastCount = this.data.goodsInfo.SkuList[index].Quantity
      if (currCount > lastCount) {
        this.updateCarts({
          MallID: getApp().globalData.mallId,
          CartID,
          Quantity: 1,
        })
      } else {
        if (!CartID) return
        this.updateCarts({
          MallID: getApp().globalData.mallId,
          CartID,
          Quantity: -1,
        })
      }
    },

    showDetails(e) {
      const { index, sindex } = e.currentTarget.dataset
      const lastdata = this.data.lastdata
      this.setData({
        detailId: lastdata[index].list[sindex].ID,
      })
      this.selectComponent('#s_detail').showSkuPop()
    },

    addCartsBySkus(val) {
      if (val.detail) {
        this.addCarts(val.detail)
      }
    },

    addCarts(data) {
      common.invokeAPI(`${api.ApiRootUrl_Shopping}/TakeOut/Add/ShoppingCart`, data, {
        successCallback: res => {
          if (res.m == 1) {
            this.getUserCart()
          }
        },
      })
    },

    updateCarts(data) {
      common.invokeAPI(`${api.ApiRootUrl_Shopping}/TakeOut/Update/Cart/Qty`, data, {
        successCallback: res => {
          if (res.m == 1) {
            this.getUserCart()
          }
        },
      })
    },

    clearShoped() {
      const self = this
      wx.showModal({
        title: '提示',
        content: '是否清空购物车？',
        success(res) {
          if (res.confirm) {
            common.invokeAPI(`${api.ApiRootUrl_Shopping}/TakeOut/Clear/UserCart`, {
              MallID: getApp().globalData.mallId,
              ShopID: self.data.shopID,
            }, {
              successCallback: res => {
                if (res.m == 1) {
                  self.getUserCart()
                  self.closeShoped()
                }
              },
            })
          } else if (res.cancel) {
            // console.log('用户点击取消')
          }
        },
      })
    },

    buynow() {
      const idlist = this.data.goodsInfo.SkuList.map(m => m.CartID)
      if (!idlist.length) return
      const url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/Order/Confirm` + `?shoppingCartIdsStr=${idlist.join(',')
        }&propertyValueIds=0`
      common.goRoutePage(url)
    },

    showShoped() {
      if (!this.data.goodsInfo.SkuList.length) return
      this.setData({ isshowpop: true })
    },

    closeShoped() {
      this.setData({ isshowpop: false })
    },

    // 更多优惠券
    showmorearch() {
      this.setData({
        isShowdiscount: true,
      })
    },

    // 关闭优惠弹框
    closediscount() {
      this.setData({
        isShowdiscount: false,
      })
    },

    // 滑动列表跟随索引
    loadMore() { },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      // 获取商户信息
      this.getShopInfo()

      // 获取商户优惠信息
      this.getShopArch()

      // 获取商品列表
      this.getShopList()

      // 获取商户券
      this.getShopCoupon()

      // 获取用户购物车
      this.getUserCart()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() { },
  })
)
