import utils from '../../extra/util'

const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

var $mid = 0 //10008;
var $Domain_Home_API = ''
var $Domain_Home_WebSite = '' //'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' //'https://m-t.mallcoo.cn/a/map/';
Page(
  master.build({
    data: {
      categoryList: [
        {
          name: '全部',
          label: 'all',
          event: 'getAllData',
        },
        {
          name: '商户',
          label: 'shop',
          event: 'getDataByShop',
        },
        {
          name: '积分兑礼',
          label: 'gift',
          event: 'getDataByPoint',
        },
        {
          name: '团购',
          label: 'tuan',
          event: 'getDataByTuan',
        },
        {
          name: '其他',
          label: 'content',
          event: 'getDataByContent',
        },
      ], // 分类list
      key: '', // 搜索字段
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      hiddenSearch: true,
      searchHistoryData: [],
      curIndex: 0,
    },

    onLoad: function() {
      $mid = getApp().globalData.mallId
      //重置数据
      $Domain_Home_WebSite = getApp().globalData.domain + 'a/home/' //home_website;
      $Domain_Map_WebSite = getApp().globalData.domain + 'a/map/' //map_website;

      this.searchHistoryList()
    },
    //历史搜索
    searchHistoryList: function() {
      var that = this
      try {
        const value = wx.getStorageSync('storeSearch' + $mid)
        if (value) {
          that.setData({
            searchHistoryData: value,
          })
        } else {
          that.setData({
            searchHistoryData: [],
          })
        }
      } catch (e) {
        console.log('历史记录', e)
      }
    },
    chooseKey(e) {
      this.setData({
        curIndex: 0,
        key: e.currentTarget.dataset.name,
        hiddenSearch: false,
      })
      this.getAllData()
    },

    inputConfirm(e) {
      if (!common.isNullOrEmpty(e.detail.value)) {
        this.setData({
          curIndex: 0,
          key: e.detail.value,
          hiddenSearch: false,
        })
        this.setShopLocal(e)
        this.getAllData()
      }
    },
    _setKey(key, hasResult = false) {
      const params = {
        MallID: getApp().globalData.mallId,
        keyWorlds: key,
        userId: common.getUid(),
        hasResult,
      }
      common.invokeAPI(`${this.domain}api/customv3/HJ/SaveSearcKey`, params, {
        successCallback: () => {},
      })
    },
    getSearchType(type) {
      let str = ''
      switch (type) {
        case 'shop':
          str = '商户'
          break
        case 'gift':
          str = '积分兑礼'
          break
        case 'tuan':
          str = '团购'
          break
        case 'content':
          str = '其他'
          break
      }
      return str
    },
    goPage(e) {
      console.log(e)
      const url = e.currentTarget.dataset.url
      const label = e.currentTarget.dataset.label
      const title = e.currentTarget.dataset.title
      const id = e.currentTarget.dataset.id
      const searchType = this.getSearchType(label)
      const params = {
        MallID: getApp().globalData.mallId,
        checkedTitle: title,
        chekedId: id,
        keyWorlds: this.data.key,
        searchType,
        userId: common.getUid(),
      }
      common.invokeAPI(`${this.domain}api/customv3/HJ/SaveSearcType`, params, {
        successCallback: () => {},
      })
      common.goRoutePage(url)
    },
    setShopLocal(e) {
      const val = e.detail.value
      let his = [val]
      const value = wx.getStorageSync('storeSearch' + $mid)
      if (value) {
        his = [...value, ...his]
      }
      wx.setStorageSync(`storeSearch${$mid}`, his)
      this.searchHistoryList()
    },
    removeLocalShop() {
      wx.showModal({
        title: '温馨提示',
        content: '确认要清除历史搜索记录吗?',
        success: res => {
          if (res.confirm) {
            wx.removeStorageSync(`storeSearch${$mid}`)
            this.searchHistoryList()
          }
        },
      })
    },

    // 取消搜索
    cancelSearch() {
      const list = this.data.categoryList
      list.forEach(item => {
        // eslint-disable-next-line prettier/prettier
        (item.selected = false), (item.list = [])
      })

      this.setData({
        hiddenSearch: true,
        categoryList: list,
        key: '',
      })
    },

    // 分类选择
    selectCategory(e) {
      const index = e.currentTarget.dataset.index
      let data = this.data.categoryList
      data.forEach((item, itemIndex) => {
        if (index == itemIndex) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      this.setData({
        curIndex: index,
        categoryList: data,
      })
    },
    getDataByShop(e) {
      if (e) {
        console.log('点击商户', e)
        this.setData({
          curIndex: e.currentTarget.dataset.index,
        })
      }
      const postData = {
        Key: this.data.key,
        MallID: app.globalData.mallId,
        OrderField: 1,
        pageSize: 50,
      }
      const api = `${app.globalData.domain}api/home/shop/GetList`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d && res.d.ShopList) {
            const data = res.d.ShopList
            var hasMap = res.d.HasMap
            let result = []
            data.forEach(item => {
              if (hasMap) {
                item.iconAddress = 'Siconv2-address'
                var floorID = item.FloorID == null ? 0 : item.FloorID
                item.mapURL = $Domain_Map_WebSite + $mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + item.ID
              }
              result.push({
                mapUrl: item.mapURL ? item.mapURL : '',
                image: item.Logo ? common.formatImgUrl(item.Logo, 296, 296, 1, 100) : common.formatImgUrl(item.Photo, 296, 296, 1, 100),
                name: item.Name,
                subName: item.SubCommercialTypeName,
                address: item.AddressExt,
                url: `${app.globalData.domain}a/home/${app.globalData.mallId}/shop/detail?id=${item.ID}`,
                ID: item.ID,
                id: item.ID,
              })
            })

            this.setData({
              ['categoryList[1].list']: result,
            })
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
      const catList1 = this.data.categoryList[1].list
      if (this.data.curIndex != 0) {
        if (catList1?.length > 0) {
          this._setKey(this.data.key, true)
        } else {
          this._setKey(this.data.key, false)
        }
      }
    },

    getDataByPoint(e) {
      if (e) {
        const index = e.currentTarget.dataset.index
        this.setData({
          curIndex: index,
        })
      }
      const postData = {
        KeyWord: this.data.key,
        mid: app.globalData.mallId,
        ps: 50,
      }
      const api = `${app.globalData.domain}api/gift/giftmanager/GetGiftInfoList`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d) {
            const data = res.d
            let result = []
            data.forEach(item => {
              result.push({
                image: item.tn ? common.formatImgUrl(item.tn, 296, 296, 1, 100) : common.formatImgUrl(item.p, 296, 296, 1, 100),
                name: item.n,
                id: item.id,
                discountBonus: item.DiscountBonus,
                marketPrice: (item.MarketPrice * 1).toFixed(2) || '-',
                url: `${app.globalData.domain}a/gift/${app.globalData.mallId}/detail?gid=${item.id}`,
              })
            })

            this.setData({
              ['categoryList[2].list']: result,
            })
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })

      const catList2 = this.data.categoryList[2].list
      if (this.data.curIndex != 0) {
        if (catList2?.length > 0) {
          this._setKey(this.data.key, true)
        } else {
          this._setKey(this.data.key, false)
        }
      }
    },

    getDataByTuan(e) {
      if (e) {
        const index = e.currentTarget.dataset.index
        this.setData({
          curIndex: index,
        })
      }
      const postData = {
        KeyWord: this.data.key,
        MallID: app.globalData.mallId,
        ShowLimit: true,
        pageSize: 50,
      }
      const api = `${app.globalData.domain}api/custom/Internal/GetTuanListByKeyWord`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d && res.d.TuanList) {
            const data = res.d.TuanList
            let result = []
            data.forEach(item => {
              result.push({
                id: item.ID,
                image: common.formatImgUrl(item.BigImage, 296, 296, 1, 100),
                name: item.Name,
                price: item.Price,
                marketPrice: (item.MarketPrice * 1).toFixed(2) || '-',
                url: `${app.globalData.domain}a/tuan/${app.globalData.mallId}/tuan/detail?tid=${item.ID}`,
              })
            })

            this.setData({
              ['categoryList[3].list']: result,
            })
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
      const catList3 = this.data.categoryList[3].list
      if (this.data.curIndex != 0) {
        if (catList3?.length > 0) {
          this._setKey(this.data.key, true)
        } else {
          this._setKey(this.data.key, false)
        }
      }
    },

    getDataByContent(e) {
      if (e) {
        const index = e.currentTarget.dataset.index
        this.setData({
          curIndex: index,
        })
      }
      const postData = {
        Name: this.data.key,
        MallID: app.globalData.mallId,
        PS: 50,
      }
      const api = `${app.globalData.domain}api/content/Article/GetListByName`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d && res.d.l) {
            const data = res.d.l
            let result = []
            data.forEach(item => {
              result.push({
                id: item.ID,
                image: item.ps ? common.formatImgUrl(item.ps, 296, 296, 2, 100) : common.formatImgUrl(item.p, 296, 296, 2, 100),
                name: item.t,
                url: item.olu,
                subName: item.st,
              })
            })

            this.setData({
              ['categoryList[4].list']: result,
            })
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
      const catList4 = this.data.categoryList[4].list
      if (this.data.curIndex != 0) {
        if (catList4?.length > 0) {
          this._setKey(this.data.key, true)
        } else {
          this._setKey(this.data.key, false)
        }
      }
    },

    // 获取全部数据
    getAllData() {
      Promise.all([this.getDataByShop(), this.getDataByPoint(), this.getDataByTuan(), this.getDataByContent()]).then(() => {
        this.setData({
          ['categoryList[0].selected']: true,
        })
      })
      setTimeout(() => {
        const categoryList = JSON.parse(JSON.stringify(this.data.categoryList))
        const hasResult = categoryList.filter(ele => ele.list && ele.list.length > 0)
        if (hasResult.length > 0) {
          this._setKey(this.data.key, true)
        } else {
          this._setKey(this.data.key, false)
        }
      }, 1000)
    },

    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },

    // 跳转百度地图
    goBaiduMap(e) {
      const { type, mcshopid } = e.currentTarget.dataset
      utils.goBaiduMap({
        mid: $mid,
        Type: type,
        McShopID: mcshopid,
      })
    },
  }),
)
