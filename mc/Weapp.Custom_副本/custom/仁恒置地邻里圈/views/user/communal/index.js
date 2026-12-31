import master from '../../../utils/app/master.js'
import {getCommunityList,selectCommunity} from '../../../extra/apis/communal'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import common from '../../../utils/common'

Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      return {
        navbarHeight: statusBarHeight + 44,
      }
    })(),
    list: [],
    cityList:[],
    cityActive: 0,
    selectedIndex: '',
    pageSize: 20,
    pageIndex: 1,
    keyword: '',
  },
  onLoad () {
    this.getCity()
  },
  getCity (){
    getCommunityList({
      ParentId: 0,
      PageIndex: 0,
    }).then(res=> {
      if(res.d.bizCode !== 1){
        return
      }
      const {data} = res.d.data
      this.setData({
        cityList: data,
      })
      this.initList()

    })
  },
  initList () {
    this.data.pageIndex = 1
    this.data.list = []
    this.setData({
      selectedIndex: '',
    })
    this.getList()
  },
  cityChange (e) {
    const {index} = e.currentTarget.dataset
    this.setData({
      cityActive: index,
    })
    this.data.cityActive === index
    this.initList()
  },
  selectedHandler (e) {
    const {index, id} = e.currentTarget.dataset
    this.setData({
      selectedIndex: index,
      selectCommunityId: id,
    })
  },
  inputHandler ({detail: {value}}) {
    this.setData({
      keyword: value,
    })
    this.data.keyword = value
  },
  searchHandler () {
    this.setData({
      isSearch: this.data.keyword.length > 0,
    })
    this.initList()
  },
  async getListApi ({pageIndex, pageSize}) {
    const {cityList,cityActive,keyword} = this.data
    const selectedCity = cityList[cityActive]
    const res = await getCommunityList({
      PageIndex: pageIndex,
      PageSize: pageSize,
      CommunityName: keyword,
      ParentId: this.data.isSearch? null: selectedCity.Id,
    })
    if(res.d.bizCode !== 1){
      return []
    }
    const {data} = res.d.data
    return data
  },
  getMore (){
    if(!this.data.isAll){
      this.data.pageIndex += 1
      this.getList()
    }
  },
  confirmHandler () {
    const {list,selectedIndex} = this.data
    if(!selectedIndex){
      common.showToast('请选择社区')
    }
    const selectedItem = list[selectedIndex]
    selectCommunity({
      CommunityName: selectedItem?.CommunityName,
      CityName: selectedItem?.CityName,
    }).then(res => {
      if(res.d.bizCode === 1){
        this.goBack()
      }
    })
  },
  goBack: function () {
    if (getCurrentPages().length === 1) {
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    } else {
      wx.navigateBack({
        delta: 1,
      })
    }
  },
}))
