const master = require('../../../utils/app/master')
import {getCouponByType, getShopListByIds} from './api'
import {getModulesByName} from '../../../extra/apis/common'
import '../../../extra/extraUtils/polyfill'
function setMapItem (map,shop, item) {
  const {ID} = shop
  const shopItem = map.get(ID)
  if(!shopItem){
    map.set(ID, {
      ...shop,
      couponList: [item],
    })
  }else {
    if(!shopItem?.couponList ) {
      shopItem.couponList = [item]
    }else {
      shopItem.couponList.push(item)
    }
  }
}

Page(master.build({
  data: {
    ...(function () {
      const {statusBarHeight,domain,mallId} = getApp().globalData
      return {
        isLoading: false,
        switchList: [{
          label: '关键字',
        },{label: '券类型'}],
        switchValue: 0,
        navigationBarHeight: statusBarHeight + 44,
        tabValue: 'shop',
        pageSize: 20,
        pageIndex: 1,
        pageIndexLast: 1,
        list: [],
        lastList: [],
        tabOptions: [
          {label: '找商户', value: 'shop'},
          {label: '搜券名', value: 'name'},
        ],
        typeSelected: '',
        detailUrl: `${domain}a/coupon/${mallId}/MyCoupon/Details?couponID=`,
        typeList: [
           {
            name: '代金券',
            val: 1,
          }, {
            name: '折扣券',
            val: 2,
          }, {
            name: '兑换券',
            val: 3,
          }, {
            name: '优惠券',
            val: 4,
          }, {
            name: '停车券',
            val: 5,
          }, {
            name: '入场券',
            val: 7,
          },
        ],
      }
    }()),
  },
  changeSwitch (e){
    const {index} = e.currentTarget.dataset
    this.setData({
      switchValue: index,
      keyword: '',
    })
    this.clearGetList()
  },
  tabChange (e) {
    const {value} = e.currentTarget.dataset
    this.setData({
      tabValue: value,
    })
    if(value === 'name') {
      this.data.pageIndex = 1
      this.data.list = []
      this.setData({
      isLoadAllLastList: false,
      isLoadAllList: false
    })
      this.getList()
    }
  },
  onLoad () {
    this.getShopCoupon()
    /* 设置typeList */
    getModulesByName({  templateName: '券包优驻圈配置'}).then(res => {
      if(!res.d.bizCode) {
        return
      }
      const {elementList} = res.d.data?.[0] || {}
      const keywordsList = elementList.map(({name}) => ({
        name,
        val: name,
      }))
      this.setData({
        keywordsList,
      })
    })
  },
  getShopCoupon () {
    this.setData({
      isLoadAllLastList: true,
      isLoadAllList: true,
       isLoading: true
    })
  
    getCouponByType({
      SearchType: 1,
      PageType: 2,
      PageSize: 200,
      PageIndex: 1,
    }).then(res => {
         this.setData({
      isLoading: false
    })
      if(!res.d) {
        return
      }
      const list = res.d || []
      let mallItem = {
        couponList: [],
      }
      const shopMap = list.reduce((shopMap, n) => {
        const {JoinShopList, JoinMallList, ...rest } = n
        /* 商场券 */
        if(!JoinShopList?.length) {
          if(mallItem.couponList.length === 0 ) {
            mallItem =  {
              couponList: [rest],
              type: 'mall',
              ...JoinMallList[0],
            }
          }else {
            mallItem.couponList.push(rest)
          }
        }else {
          JoinShopList.forEach(n => {
            setMapItem(shopMap, n, rest )
          })
        }
        return shopMap

      }, new Map())
      const shopList =  [...(mallItem?.couponList?.length ? [mallItem] : []), ...[...shopMap]?.map(n => n[1]) ]
      /* 总数据 */
      this.data.shopList = shopList
      this.getShopListDetail()
    }).catch(() => {
         this.setData({
      isLoading: false
    })
    })
  },
  /* 获取店铺数据 */
  getShopListDetail () {
    const {shopList} = this.data
    getShopListByIds({
      shopIds: shopList?.filter(n => !n.type && n.ID).map((n) => n.ID),
    }).then(res => {
      if(!res.d.bizCode) {
        return
      }
      const {data: list} = res.d
      list.forEach(n => {
        let index = shopList?.findIndex(m => m.ID === n.ShopID)
        if(index === -1) {
          return
        }
        shopList[index] = {
          ...(shopList[index] || {}),
          ...n,
        }
      })
      this.data.shopList = shopList
      this.setData({
        /* 展示的 */
        showShopList: shopList,
      })
    })
  },
  /* 展开店铺券 */
  showMoreList (e) {
    const {index} = e.currentTarget.dataset
    const item = this.data.showShopList[index]
    this.setData({
      [`showShopList[${index}].open`]: !item.open,
    })
  },
  searchNameHandler (val) {
    this.data.keyword = val
    /* 优驻圈 */
    if(typeof this.data.typeSelected !== 'number') {
      this.setData({
        typeSelected: '',
      })
      this.data.typeSelected = ''
      // this.getYZQ()
      // return
    }
    this.clearGetList()
  },
  /* 搜索店铺券 */
  searchHandler (e){
    const {value} = e.detail
    const {shopList, tabValue} = this.data
    this.data.keyword = value
    if(tabValue === 'name') {
      this.searchNameHandler(value)
      return
    }
    const showShopList = shopList.filter(n => n.Name?.toLowerCase()?.includes(value?.toLowerCase()))
    // const showShopList = shopList.reduce((res, n) => {
    //   const couponList = n.couponList.filter(n => n.Name.includes(value))
    //   if(couponList.length > 0) {
    //     res.push({
    //       ...n,
    //       couponList,
    //     })
    //   }
    //   return res
    // }, [])
    this.setData({
      showShopList,
    })
  },

  /* 选择券类型 */
  selectType (e) {
    const {val} = e.currentTarget.dataset
    const {typeSelected,switchValue} = this.data
    this.data.typeSelected = val === typeSelected ? '': val
    this.setData({
      typeSelected: val === typeSelected ? '': val,
    })
    if(switchValue === 0) {
      this.data.keyword= val === typeSelected ? '': val
      this.setData({
        keyword: val === typeSelected ? '': val,
      })
    }
    // /* 优驻圈 */
    // if(typeof val !== 'number') {
    //   this.getYZQ()
    //   return
    // }
    this.clearGetList()
  },
  getYZQ () {
    this.data.list = []
    this.data.lastList = []
    this.data.isLoadAllList = false
    this.data.isLoadAllLastList = false
       this.setData({
      isLoading: true
    })
    getCouponByType({
      SearchType: 1,
      PageSize: 200,
      PageIndex: 1,
      PageType: 2,
      Keyword: this.data.typeSelected,
    }).then(couponRes => {
         this.setData({
      isLoading: false
    })
      if(!couponRes.d) {
        return
      }
      const {d: couponList} = couponRes
      // const {typeSelected} = this.data
      this.setData({
        list: couponList,
        lastList: [],
      })

    }).catch(() => {
         this.setData({
      isLoading: false
    })
    })
  },

  clearGetList () {
    this.setData({
      list: [],
      lastList: []
    })
    this.data.pageIndex = 1
    this.data.pageIndexLast = 1
    this.data.isLoadAllList = false
    this.data.isLoadAllLastList = false
    this.getList()
  },
  /* 加载更多 */
  onReachBottom () {
    const { isLoadAllList, isLoadAllLastList } = this.data
    if (!isLoadAllList || !isLoadAllLastList) {
      if (!isLoadAllList) {
        this.data.pageIndex += 1
      } else {
        this.data.pageIndexLast += 1
      }
      this.getList()
    }
  },
  getList () {
    this.setData({
      isLoading: true
    })
    const {switchValue, typeSelected, pageSize, pageIndex, pageIndexLast, list, lastList, isLoadAllList,keyword: Keyword} = this.data
    getCouponByType({
      PageSize: pageSize,
      CouponTypeList:switchValue === 0 || !typeSelected ? [] : [typeSelected],
      pageIndex: !isLoadAllList ? pageIndex : pageIndexLast,
      SearchType: !isLoadAllList ? 1 : 3, // 1可用， 3历史券
      Keyword,
      PageType: 2,
    })
      .then(res => {
         this.setData({
          isLoading: false
        })
        wx.stopPullDownRefresh()
        const data = res.d || []
        if (isLoadAllList) {
          this.setData({
            lastList: lastList.concat(data),
            isLoadAllLastList: data?.length < pageSize,
          })
        } else {
          this.setData({
            list: list.concat(data),
            isLoadAllList: data?.length < pageSize,
          })
          if (data.length <= 15) {
            this.getList()
          }
        }
      })
      .catch(() => {
        this.setData({
          isLoading: false
        })
        wx.stopPullDownRefresh()
      })
  },
}))
