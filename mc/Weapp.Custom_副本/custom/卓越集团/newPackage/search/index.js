import {getPageUrl} from '../../extra/extraUtils/extraUtils'
import {getProductList, getTuanListByKeyWord,getShopList, getGiftInfoList, GetSearchFoundList} from '../../extra/apis/search'
import paginationBehaviors from '../../extra/behaviors/paginationBehaviors'
const master = require('../../utils/app/master')
const common = require('../../utils/common')
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    hasSearched: false,
    jifen: getApp().globalData.jifen,
    tabList: [
      {key: 'shopping', name: '电商'},
      {key: 'tuan', name: '团购'},
      {key: 'shop',name: '商户' },
      {key: 'gift', name: '积分换礼'},
    ],
    currentTab: 'shopping',
    pageSize: 10,
    pageIndex: 1,
    ...getPageUrl([
      {pre: 'shopping', next: 'product/list?cateID=""&parentName=', name: 'shop'},
      {pre: 'tuan', next: 'tuan/detail?tid=', name: 'tuan'},
      {pre: 'shopping', next: 'product/detail?id=', name: 'shopping'},
      {pre: 'gift', next: 'detail?gid=', name: 'gift'},
    ]),
  },
  onLoad () {
    const {keyword} = this.options
    if (keyword) {
      this.setData({
        keyword: keyword,
      })
      this.init()
    }
    this.GetSearchFoundList()
  },
  GetSearchFoundList () {
    GetSearchFoundList().then(res => {
      this.setData({
        tagList: res.d.data,
      })
    })
  },
  async getProductList ({pageIndex, pageSize}) {
    const {keyword} = this.data
    const res = await getProductList({
      KeyWord: keyword || '',
      PageIndex: pageIndex,
      PageSize: pageSize,
      SortType: 1,
      sourceType: '0',
    })
    return res.d.Products?.map(n => ({
      ...n,
      PhotoDefault: n.PhotoDefault?.replace(/\/\/i1.mallcoo.cn/g, ''),
    }))
  },
  async getTuanListByKeyWord ({pageIndex, pageSize}) {
    const {keyword} = this.data
    const res = await getTuanListByKeyWord({
      KeyWord: keyword,
      ShowLimit: false,
      pageIndex,
      pageSize,
    })
    return res.d.TuanList
  },
  async getShopList ({pageIndex, pageSize}) {
    const {keyword} = this.data
    const res = await getShopList({
      Key: keyword,
      OrderField: 1,
      pageIndex: pageIndex,
      pageSize: pageSize,
    })
    return res.d.ShopList
  },
  async getGiftInfoList ({pageIndex, pageSize}) {
    const {keyword} = this.data
    const res = await getGiftInfoList({
      KeyWord: keyword,
      pi: pageIndex,
      ps: pageSize,
      cid: '',
      bs: '',
      ce: 0,
    })
    return res.d?.map(n => {
      const integralOrg = n.IsVipPrice ? n.DiscountBonus : n.b
      const payMoneys =n.IsVipPrice ? n.DiscountPayMoney : n.PayMoney
      return {
        ...n,
        integralOrg,
        integral: common.numSeparateFormat(integralOrg),
        payMoneys,
        payMoney: common.numSeparateFormat(payMoneys),
        marketPrice: common.numSeparateFormat(n.marketPrice),
      }
    })
  },
  async searchHandler (params) {
    this.setData({
      loading: true,
    })
    const {currentTab} = this.data
    let res = []
    if(currentTab === 'shopping') {
      res = await this.getProductList(params)
    }
    if(currentTab === 'tuan') {
      res = await this.getTuanListByKeyWord(params)
    }
    if(currentTab === 'shop') {
      res = await this.getShopList(params)
    }
    if(currentTab === 'gift') {
      res = await this.getGiftInfoList(params)
    }
    this.setData({
      loading: false,
    })
    return res || []
  },
  init () {
    this.setData({
      hasSearched: true,
    })
    this.data.pageIndex = 1
    this.setData({
      list: [],
    })
    this.getList()
  },
  getListApi (params) {
    return this.searchHandler(params)
  },
  changeTap ({currentTarget: {dataset: {key}}}) {
    this.setData({
      currentTab: key,
    })
    this.init()
  },
  inputHandler ({detail: {value}}) {
    this.data.keyword = value
    if(!value) {
      this.setData({
        hasSearched: false,
      })
    }
  },
  tagTapHandler ({currentTarget: {dataset: {item}}}) {
    if(item.url) {
      this.gotoPage({
        currentTarget: {dataset: {url: item.url}},
      })
    }else {
      this.setData({
        keyword: item.content,
      })
      this.init()
    }
  },
}))
