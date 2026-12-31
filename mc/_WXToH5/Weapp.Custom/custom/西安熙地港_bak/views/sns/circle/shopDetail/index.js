const master = require('../../../../utils/app/master.js')
import {getShopDetail} from '../../../../extra/apis/shop'
import {getCommunityContentList, getCommunityUser} from './api'

Page(master.build({
  data: {
    list: [],
    setData: {},
    pageIndex: 1,
    pageSize: 6,
  },
  onLoad: function () {
    this.getShopDetail()
    const {mallId, domain} = getApp().globalData
    this.setData({
      shopDetailUrl: `${domain}a/home/${mallId}/shop/detail?id=${this.options.id}`,
    })
    this.getList()
    this.getCommunityUser()
  },
  getCommunityUser () {
    getCommunityUser({
      Type: 2,
      CommunityUserID: this.options.id,
    }).then(res => {
      if(res.d){
        const {LikeCount} = res.d
        this.setData({
          LikeCount: LikeCount > 5000? parseFloat((LikeCount/ 10000).toFixed(2)): LikeCount,
          hasUnit: LikeCount > 5000,
        })
      }
    })
  },
  getShopDetail () {
    getShopDetail({
      ID: this.options.id,
    }).then(res => {
      if(res.d) {
        this.setData({
          shopDetail: res.d,
        })
      }
    })
  },
  startSearchHandler () {
    this.setData({
      searching: true,
    })
  },
  clearHandler () {
    this.setData({
      searching: false,
    })
  },
  inputHandler (e) {
    this.setData({
      keyword: e.detail.value,
    })
  },
  searchHandler () {
    this.data.pageIndex = 1
    this.data.list = []
    this.data.isAll = false
    this.getList()
  },
  getList () {
    const {pageIndex,pageSize, list,keyword} = this.data
    const {id} = this.options
    getCommunityContentList({
      ShopID: id,
      pageIndex,
      pageSize,
      Keyword: keyword,
      Type: 2,
    }).then(res => {
      if(res.d){
        const currentList = res.d
        this.setData({
          list: list.concat(currentList),
          isAll: currentList.length < pageSize,
        })
      }
    })
  },
  onReachBottom () {
    if(!this.data.isAll) {
      this.data.pageIndex += 1
      this.getList()
    }
  },
}))
