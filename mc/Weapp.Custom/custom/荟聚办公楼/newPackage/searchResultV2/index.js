import utils from '../../extra/util'
import { getMallExtentionConfig } from '../../extra/apis/common'

const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      searchInputFocus: false,
      homeTextConfigs: {},
      // 导航栏高度
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,

      // 控制显示/隐藏
      hiddenSearch: true,

      // 搜索历史
      searchHistoryData: [],

      // 搜索字段
      key: '',

      // 分类列表
      categoryList: [
        {
          name: '全部',
          label: 'all',
          event: 'getAllData',
        },
        {
          name: '活动',
          name1: '会员互动课堂',
          name2: '荟聚会员免费领',
          label: 'activity',
          event: 'getDataByActivity',
          url1: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`,
          url2: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=2`,
          isExpand1: true,
          isExpand2: true,
        },
        {
          name: '商户',
          label: 'shop',
          event: 'getDataByShop',
          url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,
        },
        {
          name: '地图',
          label: 'map',
        },
        {
          name: '礼品',
          name1: '积分商城',
          name2: '积分兑礼',
          label: 'gift',
          event: 'getDataByPoint',
          url2: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`,
        },
        {
          name: '团购',
          label: 'tuan',
          event: 'getDataByTuan',
          url: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`,
        },
        {
          name: '其他',
          label: 'content',
          event: 'getDataByContent',
          url: `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/category/List`,
        },
      ],
      curIndex: 0,
      hasSingleData: true, //单分类 是否有数据
      hasDoubleData: true, //双分类 是否有数据
      hasdata_all: true, //全部分类 有无数据
      showAll:true,
      showContact:0,
      contactUrl:`${getApp().globalData.domain}a/customerservice/${getApp().globalData.mallId}`
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.searchHistoryList()
      this._isShowAll()
    },
    _isShowAll () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '武汉荟聚超级搜索'
      }
      common.invokeAPI(`${this.domain}api/customv3/CustomPage/getModulsByName`, params,{
        successCallback:res => {
          console.log('模板数据',res)
          const module1 = res.d.data.filter(ele => ele.moduleId == 'module1')
          const moduleValue = +(module1[0].elementList[0].property.module1ele0.value);

          const module3 = res.d.data.filter(ele => ele.moduleId == 'module3')
          const moduleValue3 = +(module3[0].elementList[0].property.module3ele0.value);
          
          const module2 = res.d.data.filter(ele => ele.moduleId == 'module2')
          const tabs = module2[0].elementList
          this.setData({
            showContact:moduleValue3,
            showAll:moduleValue
          })
          let {categoryList} = this.data;
          if (!this.data.showAll) {
            categoryList.shift()
            this.setData({
              categoryList
            })
          }
          this.handelSortData(tabs)
        }
      })
       
      
    },
    handelSortData (tabs) {
      const categoryList = this.data.categoryList;
      for (const item of categoryList) {
        for (const ele of tabs) {
          if (item.name == ele.name) {
            item.weight = ele.weight
          }
        }
      }
      categoryList.sort((a,b) => {
        return b.weight - a.weight
      })
      this.setData({
        categoryList
      })
      
    },
    _setKey(key, hasResult = false,from='') {
      console.log('是否有数据来源',from)
      const params = {
        MallID: getApp().globalData.mallId,
        keyWorlds: key,
        userId: common.getUid(),
        hasResult,
      }
      common.invokeAPI(`${this.domain}api/customv3/HJ/SaveSearcKey`, params, {
        successCallback: res => {
          console.log('关键字走索', res)
        },
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.getHomeTextConfigs()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},
    getHomeTextConfigs() {
      getMallExtentionConfig({
        ConfigKey: 'HJ_HOME_TEXT_CONFIGS',
      }).then(res => {
        if (res.d) {
          this.setData({
            homeTextConfigs: JSON.parse(res.d.ConfigValue || '{}'),
          })
        }
      })
    },

    getSearchType(type) {
      let str = ''
      switch (type) {
        case 'shop':
          str = '商户'
          break
        case 'gift':
          str = '礼品'
          break
        case 'activity':
          str = '活动'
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

    // 查询搜索历史
    searchHistoryList() {
      var that = this
      try {
        let value = wx.getStorageSync('storeSearch' + getApp().globalData.mallId)

        if (value) {
          value = Array.from(new Set(value))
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

    // 清除搜索历史
    removeLocalShop() {
      wx.showModal({
        title: '温馨提示',
        content: '确认要清除历史搜索记录吗?',
        success: res => {
          if (res.confirm) {
            wx.removeStorageSync(`storeSearch${getApp().globalData.mallId}`)
            this.searchHistoryList()
          }
        },
      })
    },

    //点击搜索 默认搜索推荐词
    searchPlaceholder() {
      const {
        key,
        showAll,
        categoryList,
        homeTextConfigs: { hotSearch },
      } = this.data
      if (!key) {
        this.setData({
          curIndex: 0,
          key: hotSearch,
          hiddenSearch: false,
        })
        this.setShopLocal(hotSearch)
        if (showAll) {
          this.getAllData()
        } else {
         const eventname = categoryList[0].name;
         this._getcateData(eventname)
        }
      } else {
        this.setData({
          curIndex: 0,
          key,
          hiddenSearch: false,
        })
        if (showAll) {
          this.getAllData()
        } else {
         const eventname = categoryList[0].name;
         this._getcateData(eventname)
        }
      }
    },
    _getcateData (name) {
      this.setData({
        ['categoryList[0].selected']: true,
      })
      switch (name) {
        case '活动':
            this.getDataByActivity()
            break;
         case '其他':
            this.getDataByContent()
            break;
          case '礼品':
            this.getDataByPoint()
            break;
          case '商户':
            this.getDataByShop()
            break;
          case '团购':
            this.getDataByTuan()
            break;
      }
    },
    // 点击搜索历史
    chooseKey(e) {
      console.log(e)
      this.setData({
        curIndex: 0,
        key: e.currentTarget.dataset.name,
        hiddenSearch: false,
      })
      const {showAll,categoryList} = this.data;
      if (showAll) {
        this.getAllData()
      } else {
       const eventname = categoryList[0].name;
       this._getcateData(eventname)
      }
    },
    bindInput (e) {
      const value = e.detail.value;
      this.setData({
        key:value
      })
    },
    // 监听输入框确定
    inputConfirm(e) {
      if (!common.isNullOrEmpty(e.detail.value)) {
        this.setData({
          curIndex: 0,
          key: e.detail.value,
          hiddenSearch: false,
        })
        this.setShopLocal(e.detail.value)

        const {showAll,categoryList} = this.data;
        if (showAll) {
          this.getAllData()
        } else {
         const eventname = categoryList[0].name;
         this._getcateData(eventname)
        }
      }
    },

    // 取消搜索
    cancelSearch(e) {
      const { focus } = e.currentTarget.dataset

      const list = this.data.categoryList
      list.forEach(item => {
        item.selected = false
        item.list = []
      })
      this.setData({
        key: '',
        hiddenSearch: true,
        categoryList: list,
      })

      if (focus === 'true') {
        wx.nextTick(() => {
          this.setData({
            searchInputFocus: true,
          })
        })
      }
    },

    // 分类选择
    selectCategory(e) {
      const index = e.currentTarget.dataset.index
      let data = this.data.categoryList
      data.forEach((item, itemIndex) => {
        if (index === itemIndex) {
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

    // 设置搜索历史
    setShopLocal(val) {
      let his = [val]
      const value = wx.getStorageSync('storeSearch' + getApp().globalData.mallId)
      if (value) {
        his = [...his, ...value]
      }
      wx.setStorageSync(`storeSearch${getApp().globalData.mallId}`, his)
      this.searchHistoryList()
    },
    setHasData() {
      this.setData({
        hasSingleData: true,
        hasDoubleData: true,
      })
    },

    // 查询全部
    getAllData() {
      this.setHasData()
      Promise.all([ this.getDataByActivity(),this.getDataByShop(), this.getDataByPoint(), this.getDataByTuan(), this.getDataByContent()]).then(() => {
        this.setData({
          ['categoryList[0].selected']: true,
        })
      })
      setTimeout(() => {
        const categoryList = JSON.parse(JSON.stringify(this.data.categoryList))
        console.log('categoryList', categoryList)
        const hasResult = categoryList.filter(ele => ele.list && ele.list.length > 0)
        if (hasResult.length > 0) {
          this._setKey(this.data.key, true,'全部有数据')
          this.setData({
            hasdata_all: true,
          })
        } else {
          this.setData({
            hasdata_all: false,
          })
          this._setKey(this.data.key, false,'全部无数据')
        }
      }, 1000)
    },

    // 查询活动&优惠
    getDataByActivity(e) {
      const {categoryList } = this.data;
      const actIndex = categoryList.findIndex(ele => ele.name == '活动')
      console.log('actIndex',actIndex)
      this.setHasData()
      // this.setData({
      //   ['categoryList[1].selected']: true,
      // })
      if (e) {
        console.log('点击活动', e)
        this.setData({
          curIndex: e.currentTarget.dataset.index,
        })
      }
      const that = this
      // 活动
      const postData1 = {
        CategoryID: -2,
        KeyWord: that.data.key,
        MallID: getApp().globalData.mallId,
        Type: 1,
        dataType: 0,
        OrderField: 1,
        pageIndex: 1,
        pageSize: 50,
      }
      const api1 = `${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`
      common.invokeAPI(api1, postData1, {
        successCallback: res1 => {
          const arr1 = res1.d?.PromotionModelList || []
          if (arr1.length <= 50) {
            const postData1_1 = {
              CategoryID: -2,
              KeyWord: that.data.key,
              MallID: getApp().globalData.mallId,
              Type: 1,
              dataType: 1,
              OrderField: 5,
              pageIndex: 1,
              pageSize: 50 - arr1.length,
            }
            const api1_1 = `${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`
            common.invokeAPI(api1_1, postData1_1, {
              successCallback: res1_1 => {
                const arr2 = res1_1.d?.PromotionModelList || []
                const arr = arr1.concat(arr2)
                let result = []
                arr &&
                  arr.forEach(item => {
                    // 状态
                    let tagClassName = ''
                    switch (item.Status) {
                      case 1:
                        tagClassName = 'flag2'
                        break
                      case 2:
                        tagClassName = 'flag1'
                        break
                      case 3:
                        tagClassName = 'flag3'
                        break
                      default:
                        break
                    }
                    // 跳转地址
                    let url = ''
                    if (item.Version === 2) {
                      url = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + item.ID
                    } else {
                      url = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detail?id=' + item.ID
                    }
                    result.push({
                      id: item.ID,
                      image: common.formatImgUrl(item.Photo, 100, 100, 0, 100, '_raw'),
                      tagClassName,
                      name: item.Name,
                      time: common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(item.EndTime, 'yyyy.MM.dd'),
                      sub: item.SubTitle,
                      url,
                    })
                  })
                that.setData({
                  [`categoryList[${actIndex}].list1`]: result,
                })
              },
              errorCallback: err => {
                common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
              },
            })
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
      // 优惠
      const postData2 = {
        CategoryID: -2,
        KeyWord: that.data.key,
        MallID: getApp().globalData.mallId,
        Type: 2,
        dataType: 0,
        OrderField: 1,
        pageIndex: 1,
        pageSize: 50,
      }
      const api2 = `${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`
      common.invokeAPI(api2, postData2, {
        successCallback: res1 => {
          const arr1 = res1.d?.PromotionModelList || []
          if (arr1.length <= 50) {
            const postData2_1 = {
              CategoryID: -2,
              KeyWord: that.data.key,
              MallID: getApp().globalData.mallId,
              Type: 2,
              dataType: 1,
              OrderField: 5,
              pageIndex: 1,
              pageSize: 50 - arr1.length,
            }
            const api2_1 = `${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`
            common.invokeAPI(api2_1, postData2_1, {
              successCallback: res1_1 => {
                const arr2 = res1_1.d?.PromotionModelList || []
                const arr = arr1.concat(arr2)
                let result = []
                arr &&
                  arr.forEach(item => {
                    // 状态
                    let tagClassName = ''
                    switch (item.Status) {
                      case 1:
                        tagClassName = 'flag2'
                        break
                      case 2:
                        tagClassName = 'flag1'
                        break
                      case 3:
                        tagClassName = 'flag3'
                        break
                      default:
                        break
                    }
                    // 跳转地址
                    const url = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/detail?id=' + item.ID
                    result.push({
                      id: item.ID,
                      image: common.formatImgUrl(item.Photo, 100, 100, 0, 100, '_raw'),
                      tagClassName,
                      name: item.Name,
                      time: common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(item.EndTime, 'yyyy.MM.dd'),
                      url,
                    })
                  })
                this.setData({
                  [`categoryList[${actIndex}].list2`]: result,
                })
                const giftsList1 = this.data.categoryList[`${actIndex}`]
                if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)) {
                  if (giftsList1.list1?.length > 0 || giftsList1.list2?.length > 0) {
                    this.setData({
                      hasDoubleData: true,
                    })
                    that._setKey(that.data.key, true,'活动有数据')
                  } else {
                    console.log('活动无数据')
                    this.setData({
                      hasDoubleData: false,
                    })
                    that._setKey(that.data.key, false,'活动无数据')
                  }
                }
                 
              },
              errorCallback: err => {
                common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
              },
            })
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    queryHasMap() {
      return new Promise(resolve => {
        const postData = {
          Key: this.data.key,
          MallID: getApp().globalData.mallId,
          OrderField: 1,
          pageSize: 50,
        }
        const api = `${getApp().globalData.domain}api/home/shop/GetList`
        common.invokeAPI(api, postData, {
          successCallback: res => {
            resolve(res.d.HasMap)
          },
          errorCallback: err => {
            common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
          },
        })
      })
    },
    getDataByShopPromise() {
      return new Promise((resolve, reject) => {
        const postData = {
          keywords: this.data.key,
          MallID: getApp().globalData.mallId,
          pageindex: 1,
          pagesize: 50,
          statusList: [1],
        }
        const api = `${getApp().globalData.domain}api/custom/yjhj/GetShopList`
        common.invokeAPI(api, postData, {
          successCallback: res => {
            if (res.d) {
              resolve(res.d)
            }
          },
          errorCallback: err => {
            this.setData({
              hasSingleData: false,
            })
            if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)){
              this._setKey(this.data.key, false,'商户无数据1')
            }
            
            reject(err)
          },
        })
      })
    },
    // 查询商户
    getDataByShop(e) {
      this.setHasData()
      if (e) {
        console.log('点击商户', e)
        this.setData({
          curIndex: e.currentTarget.dataset.index,
        })
      }
      const categoryList = this.data.categoryList;
      const shopIndex = categoryList.findIndex(ele => ele.name == '商户')
      console.log('shopIndex',shopIndex)
      Promise.all([this.queryHasMap(), this.getDataByShopPromise()]).then(res => {
        const [hasMap, data] = res
        console.log('商户', data)
        if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll))  {
          if (data?.length > 0) {
            this.setData({
              hasSingleData: true,
            })
            this._setKey(this.data.key, true,'商户有数据')
          } else {
            this.setData({
              hasSingleData: false,
            })
            this._setKey(this.data.key, false,'商户无数据2')
          }
        }

        const { domain, mallId } = getApp().globalData
        let result = []
        data.forEach(item => {
          item.ID = item.ShopID
          if (hasMap) {
            item.iconAddress = 'Siconv2-address'
            var floorID = item.FloorID === null ? 0 : item.FloorID
            item.mapURL = `${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${item.ID}`
          }
          const obj = {
            id: item.ID,
            mapUrl: item.mapURL ? item.mapURL : '',
            image: item.Logo ? common.formatImgUrl(item.Logo, 296, 296, 1, 100) : common.formatImgUrl(item.Photo, 296, 296, 1, 100),
            name: item.ShopName,
            subName: item.SubCommercialTypeName,
            address: item.Address,
            url: `${domain}a/home/${mallId}/shop/detail?id=${item.ID}`,
            ID: item.ID,
          }

          this.getShopFourGoods(obj,shopIndex)
          result.push(obj)
        })
        this.setData({
          [`categoryList[${shopIndex}].list`]: result,
        })
      })
    },

    // 获取商户配置固定4个商品数据
    getShopFourGoods(shop,shopIndex) {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        ShopID: shop.id,
      }
      common.invokeAPI(`${this.domain}api/custom/whhj/GetGoodsPic`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            const data = res.d
            const shopFourGoodsArr =
              data?.Goods?.map(item => {
                return {
                  cover: common.formatImgUrl(item.ImageUrl, 392, 584, 0, 100, '_raw'),
                  title: item.Title,
                }
              }) || []
            const shopFourGoodsArrLength = shopFourGoodsArr.length
            if (shopFourGoodsArrLength > 0 && shopFourGoodsArrLength < 4) {
              for (let i = 0; i < 4 - shopFourGoodsArrLength; i++) {
                shopFourGoodsArr.push({
                  cover: 'https://i1.mallcoo.cn/sp_mall/62y59710-2430-4851-abf2-c2666842a0a6.png',
                })
              }
            }
            shop.goods = shopFourGoodsArr
            that.setData({
              [`categoryList[${shopIndex}].list`]: that.data.categoryList[`${shopIndex}`].list,
            })
          }
        },
      })
    },

    // 查询积分商城&积分兑礼
    getDataByPoint(e) {
      const categoryList = this.data.categoryList;
      const giftIndex = categoryList.findIndex(ele => ele.name == '礼品')
      this.setHasData()
      if (e) {
        const index = e.currentTarget.dataset.index
        this.setData({
          curIndex: index,
        })
      }

      // 积分商城
      const postData1 = {
        MallID: getApp().globalData.mallId,
        GoodsMallId: '45',
        SearchWord: this.data.key,
        PageNum: 1,
        PageSize: 3,
      }
      const api1 = `${getApp().globalData.domain}api/customv2/IKEAGather/QueryGoodsList`
      common.invokeAPI(api1, postData1, {
        successCallback: res => {
          if (res.d) {
            const data = res.d
            let result = []
            data.mallGoodsList &&
              data.mallGoodsList.forEach(item => {
                result.push({
                  image: item.goodsMainimagepath,
                  name: item.goodsProductname,
                  discountBonus: item.credits,
                  goodspoolId: item.goodspoolId,
                  isEcard: item.isEcard,
                  rechargeType: item.rechargeType,
                  id: item.id,
                })
              })
            this.setData({
              [`categoryList[${giftIndex}].list1`]: result,
            })
            this._queryGift(result,giftIndex)
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    //积分换礼
    _queryGift(reqults,giftIndex) {
      const postData2 = {
        KeyWord: this.data.key,
        mid: getApp().globalData.mallId,
        ps: 50,
      }
      const api2 = `${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`
      common.invokeAPI(api2, postData2, {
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
                url: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${item.id}`,
              })
            })
            this.setData({
              [`categoryList[${giftIndex}].list2`]: result,
            })
            if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)) {
              if (reqults?.length > 0 || result?.length > 0) {
                this.setData({
                  hasDoubleData: true,
                })
                this._setKey(this.data.key, true,'积分有数据')
              } else {
                console.log('积分无数据')
                this.setData({
                  hasDoubleData: false,
                })
                this._setKey(this.data.key, false,'积分无数据')
              }
            }
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },
    // 查询团购
    getDataByTuan(e) {
      const {categoryList } = this.data;
      const tuanIndex = categoryList.findIndex(ele => ele.name == '团购')
      console.log('tuanIndex',tuanIndex)

      this.setHasData()

      if (e) {
        console.log('点击团购', e)
        this.setData({
          curIndex: e.currentTarget.dataset.index,
        })
      }
      const postData = {
        KeyWord: this.data.key,
        MallID: getApp().globalData.mallId,
        ShowLimit: false,
        pageSize: 50,
      }
      const api = `${getApp().globalData.domain}api/custom/Internal/GetTuanListByKeyWord`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d && res.d.TuanList) {
            const data = res.d.TuanList
            let result = []
            data.forEach(item => {
              // 状态
              let tagClassName = ''
              const now = new Date().getTime()
              const start = new Date(item.StartTime.replace(/\./g, '/')).getTime()
              const end = new Date(item.EndTime.replace(/\./g, '/')).getTime()
              if (now < start) {
                tagClassName = 'flag1'
              } else if (now > end) {
                tagClassName = 'flag3'
              } else {
                tagClassName = 'flag2'
              }
              result.push({
                id: item.ID,
                image: common.formatImgUrl(item.BigImage, 296, 296, 1, 100),
                tagClassName,
                name: item.Name,
                price: item.Price,
                marketPrice: (item.MarketPrice * 1).toFixed(2) || '-',
                url: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${item.ID}`,
              })
            })
            this.setData({
              [`categoryList[${tuanIndex}].list`]: result,
            })
            console.log('result5', result)
            if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)) {
              if (result?.length > 0) {
                this._setKey(this.data.key, true,'团购有数据')
                this.setData({
                  hasSingleData: true,
                })
              } else {
                console.log('团购无数据1')
                this.setData({
                  hasSingleData: false,
                })
                this._setKey(this.data.key, false,'团购无数据')
              }
            }
          } else {
            if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)) {
              console.log('团购无数据2')
              this.setData({
                hasSingleData: false,
              })
              this._setKey(this.data.key, false,'团购无数据')
            }
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    // 查询其他
    getDataByContent(e) {
      const {categoryList } = this.data;
      const otherIndex = categoryList.findIndex(ele => ele.name == '其他')
      console.log('otherIndex',otherIndex)
      this.setHasData()
      if (e) {
        console.log('点击团购', e)
        this.setData({
          curIndex: e.currentTarget.dataset.index,
        })
      }
      const { domain, mallId } = getApp().globalData
      const postData = {
        Name: this.data.key,
        MallID: mallId,
        PS: 50,
      }
      const api = `${domain}api/content/Article/GetListByName`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d && res.d.l) {
            const data = res.d.l
            if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)) {
              if (data?.length > 0) {
                this.setData({
                  hasSingleData: true,
                })
                this._setKey(this.data.key, true,'其他有数据')
              } else {
                console.log('其他无数据1')
                this.setData({
                  hasSingleData: false,
                })
                this._setKey(this.data.key, false,'其他无数据')
              }
            }
            let result = []
            data.forEach(item => {
              result.push({
                id: item.ID,
                image: item.ps ? common.formatImgUrl(item.ps, 296, 296, 2, 100) : common.formatImgUrl(item.p, 296, 296, 2, 100),
                name: item.t,
                url: item.iol ? item.olu : `${domain}a/content/${mallId}/article/detail?id=${item.ID}&t=${item.t}`,
                subName: item.st,
              })
            })
            this.setData({
              [`categoryList[${otherIndex}].list`]: result,
            })
          } else {
            if (this.data.curIndex != 0 || (this.data.curIndex ==0 && !this.data.showAll)) {
              console.log('其他无数据2')
              this.setData({
                hasSingleData: false,
              })
              this._setKey(this.data.key, false,'其他无数据')
            }
          }
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    // 跳转页面
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },

    // 跳转到第三方积分商城详情
    gotoPointMallDetail(e) {
      const { item } = e.currentTarget.dataset
      const label = e.currentTarget.dataset.label

      const title = item.name
      const id = item.id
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

      let path = ''
      if (item.isEcard === '0') {
        path = `pages/commodityDetails/commodityDetails?goodsId=${item.goodspoolId}&isEcard=${item.isEcard}`
      }
      if (item.isEcard === '3') {
        path = `pages/thirdRechargeCenter/thirdRechargeCenter?goodsId=${item.goodspoolId}&rechargeType=${item.rechargeType}`
      }
      wx.navigateToMiniProgram({
        appId: 'wxa49f39edfcbab61c',
        path,
      })
    },

    // 跳转到第三方积分商城列表
    gotoPointMallList() {
      wx.navigateToMiniProgram({
        appId: 'wxa49f39edfcbab61c',
        path: `pages/product/product?keyword=${this.data.key}`,
      })
    },

    // 列表数据展开/收起
    handleToggleList(e) {
      const { index, key } = e.currentTarget.dataset
      const categoryList = this.data.categoryList.map((categoryItem, categoryIndex) => {
        if (categoryIndex === index) {
          categoryItem[key] = !categoryItem[key]
        }
        return categoryItem
      })
      this.setData({
        categoryList,
      })
    },

    // 跳转百度地图
    goBaiduMap(e) {
      const { type, mcshopid, search } = e.currentTarget.dataset
      const params = {
        MallID: getApp().globalData.mallId,
        checkedTitle: '地图',
        chekedId: 1,
        keyWorlds: this.data.key,
        searchType: '地图',
        userId: common.getUid(),
      }
      common.invokeAPI(`${this.domain}api/customv3/HJ/SaveSearcType`, params, {
        successCallback: () => {},
      })
      utils.goBaiduMap({
        mid: getApp().globalData.mallId,
        Type: type,
        McShopID: mcshopid,
        search: search,
      })
    },
  }),
)
