// views/content/service/index/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const {getCustomConfig} = require('../../../../extra/apis/common')
const { slice, find } = require('../../../../utils/route/shop.js')

const app = getApp()
const customDataKey = {
  //电话配置项的key
  customerPhone: 'phone',
  customerTime:'time',
  customerTitle:'title',
  orderPhone:'phone',
  orderTitle:'title',
}
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    svLists: [],//业态列表
    svData: [],//详细信息
    svDataFloorList: [],//初始化的具体地理信息
    scrollLeft: 0,
    itemID: 0,//业态id
    hasNoDataText: false,//暂无数据
    isServiceEmpty: false,//敬请期待
    allTopFloorListChecked: true,//楼层全部高亮
    curBlockID: 0, //当前显示的街区id
    sidebarHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    topValue: getApp().globalData.statusBarHeight + 44,
    showHotlinePopup: false,
    hotlineBgImg: 'https://i1.mallcoo.cn/sp_mall/8d9au31d-5edc-41a1-99f6-aee4bfb684b4.png',
    phonesList:[],
    headTitle: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    //获取页面高度用于scroll分页加载
    let self = this
    this.setData({
      svLists: [],
    })
    this.getHomeData()
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getList()
  },
  stopPropagation () { return false },
  //获取左边类别列表
  getList: function () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_Content}Common/GetMallServiceModules`, { 'MallID': getApp().globalData.mallId }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var list = res.d
          for (let i = 0; i < list.length; i++) {
            var arrdata = list[i]
            var img = common.formatImgUrl(arrdata.Icon, 106, 106, 3, 100, 'png')
            arrdata.Icon = img
            if (i == 0) {
              arrdata.isChecked = true
            } else {
              arrdata.isChecked = false
            }
            list[i] = arrdata
          }
          self.setData({
            svLists: list,
            itemID: list.length > 0 ? list[0].ItemID : 0,
          })
          self.gotoDetail()
        }
      }, errorCallback: function (res) {
        if (res.Code == 320) { common.goAuthPage(this.pageUrl); return false }
        // 接口返回 m 非 1 或异常，展示「敬请期待」
        self.setData({ isServiceEmpty: true, headTitle: '敬请期待' })
      },

    })
  },
  //显示服务详情
  gotoDetail: function (e) {
    let self = this
    let itemID = 0
    if (typeof e === 'undefined') {
      itemID = self.data.itemID
    } else {
      itemID = e.currentTarget.dataset.svid
    }
    //修改左侧类别选中项的属性值
    let svLists = self.data.svLists
    for (let i = 0; i < svLists.length; i++) {
      var arrdata = svLists[i]
      if (itemID == arrdata.ItemID) {
        arrdata.isChecked = true
      } else {
        arrdata.isChecked = false
      }
      svLists[i] = arrdata
    }
    self.setData({
      svLists: svLists,
      allTopFloorListChecked: true,
    })
    //获取当前业态下的所有楼层信息
    common.invokeAPI(`${api.ApiRootUrl_Content}Common/GetMallModuleItem`, { 'MallID': getApp().globalData.mallId, 'ItemID': itemID }, {
      successCallback: function (res) {
        // 接口返回异常或无数据，展示「敬请期待」
        if (res == null || res.m !== 1 || res.d == null) {
          self.setData({ isServiceEmpty: true, headTitle: '敬请期待' })
          return
        }
        self.setData({ isServiceEmpty: false, headTitle: '公共服务' })
        let item = res.d
        //修改选中街区的属性
        let bindex = 0
        let bid = 0
        let topBlockModels = item.BlockModels
        for (let i = 0; i < topBlockModels.length; i++) {
          if (bindex == i) {
            bid = topBlockModels[i].ID
            topBlockModels[i].isChecked = true
            item.FloorItems = topBlockModels[i].FloorItems
            // self.setData({
            //   curBlockIndex: bindex
            // })
          } else {
            topBlockModels[i].isChecked = false
          }
        }
        item.BlockModels = topBlockModels
        if (item.IsUseBlock) {
        }
        //拼接电话号码
        let strPhoneArr = item.ServiceLineItems.map(item => {
          // 移除CallNum中的所有连字符
          return item.CallNum.replace(/-/g, '')
        }).join(',')
        item.strPhoneArr = strPhoneArr
        let floorList = item.IsUseFloor ? item.LocationItems.sort((a, b) => a.FloorID - b.FloorID) : []
        floorList = self.dealFloorListData(floorList)
        item.floorList = floorList.length > 0 ? floorList.filter(a => a.BlockID == bid) : []
        item.Photo = !common.isNullOrEmpty(item.Photo) ? common.formatImgUrl(item.Photo, 640, 300, 1) : ''
        item.Icon = common.formatImgUrl(item.Icon, 106, 106, 3, 100, 'png')
        item.RelatedServiceContent = item.RelatedServiceType == 2 ? common.formatImgUrl(item.RelatedServiceContent, 'undefined', 'undefined', 1) : item.RelatedServiceContent
        self.setData({
          curBlockID:bid,
          svData: item,
          itemID: itemID,
          svDataFloorList: floorList,
        })
        console.log(item)
      }, errorCallback: function (res) {
        self.setData({ isServiceEmpty: true, headTitle: '敬请期待'})
      },

    })
  },
  //处理公共设施地理位置数据
  dealFloorListData: function (locations) {
    // 辅助对象，用于跟踪每个FloorID的出现次数
    const floorIDCount = {}
    // 遍历数组，为具有相同FloorID的第二条数据添加isHideFloorID属性
    if (!!locations) {
      return locations.map(item => {
        //地图的URL
        if (item.IsHasLocationInfo) {
          item.mapUrl = `${getApp().globalData.domain}a/map/${getApp().globalData.mallId}/shop/p0#p=p1&mode=shop&fid=${item.FloorID}&searchType=3&searchVal=${item.ShopID}`
        }
        // 如果当前FloorID未出现过，初始化计数为1 ShopID
        if (!floorIDCount[`${item.BlockID}-${item.FloorID}`]) {
          floorIDCount[`${item.BlockID}-${item.FloorID}`] = 1
          return item
        } else {
          // 如果FloorID已出现过，增加计数
          floorIDCount[`${item.BlockID}-${item.FloorID}`] += 1
          // 当计数为2时，表示这是第二次出现，添加isHideFloorID属性
          if (floorIDCount[`${item.BlockID}-${item.FloorID}`] >= 2) {
            return { ...item, isHideFloorID: true }
          } else {
            return item
          }
        }
      })
    } else {
      return null
    }
  },
  //点击街区显示该街区所有楼层及设施
  gotoBlockDetail: function (e) {
    let self = this
    let bindex = 0//街区index
    let bid = 0
    let fid = 0
    let curData = self.data.svData
    let curFloorList = self.data.svDataFloorList
    if (typeof e === 'undefined') {

    } else {
      bindex = e.currentTarget.dataset.bindex
      bid = e.currentTarget.dataset.bid
    }
    self.setData({
      allTopFloorListChecked: true,
    })
    //修改街区选中心的属性值
    let topBlockModels = self.data.svData.BlockModels
    curFloorList = curFloorList.filter(item => item.BlockID == bid)
    for (let i = 0; i < topBlockModels.length; i++) {
      if (bindex == i) {
        topBlockModels[i].isChecked = true
        curData.FloorItems = topBlockModels[i].FloorItems.length > 0 ? topBlockModels[i].FloorItems.map(item => {
          // 返回一个新的对象，其中isChecked属性被设置为false
          return { ...item, isChecked: false }
        }) : []
        curData.floorList = curData.floorList.length > 0 ? curData.floorList.filter(item => item.BlockID == topBlockModels[i].ID) : curFloorList
      } else {
        topBlockModels[i].isChecked = false
        curData.floorList = curFloorList
      }
    }
    //初始化楼层的数据
    let thisFloorList = curData.floorList.map((item, index) => {
      // 给第一条数据添加属性isCheck: true
      if (index === 0) {
        return { ...item, isCheck: true }
      } else {
        // 给其他数据添加属性isCheck: false
        return { ...item, isCheck: false }
      }
    })
    curData.floorList = thisFloorList

    curData.BlockModels = topBlockModels
    self.setData({
      curBlockID: bid,
      svData: curData,
    })
  },
  //点击楼层显示该楼层所有设施
  gotoFloorDetail: function (e) {
    let self = this
    let findex = 0//楼层id
    let fid = 0
    let bid = self.data.curBlockID
    let curData = self.data.svData
    let curFloorList = self.data.svDataFloorList
    if (typeof e === 'undefined') {

    } else {
      fid = e.currentTarget.dataset.flid
      findex = e.currentTarget.dataset.flindex
      bid = self.data.curBlockID
      // bindex = self.data.curBlockIndex;
    }
    //修改选中楼层的属性
    let topFloorList = self.data.svData.FloorItems
    for (let i = 0; i < topFloorList.length; i++) {
      if (findex === i) {
        topFloorList[i].isChecked = true
        self.setData({
          allTopFloorListChecked: false,
        })
      } else {
        topFloorList[i].isChecked = false
      }
    }
    //当点击全部楼层时，高亮显示全部
    if (common.isNullOrEmpty(findex)) {
      self.setData({
        allTopFloorListChecked: true,
      })
    }

    curData.FloorItems = topFloorList

    // //修改街区选中心的属性值
    // let topBlockModels = self.data.svData.BlockModels;
    // for (let i = 0; i < topBlockModels.length; i++) {
    //   if (bindex == topBlockModels[i].ID) {
    //     topBlockModels[i].isChecked = true;
    //   } else {
    //     topBlockModels[i].isChecked = false;
    //   }
    // }
    // curData.BlockModels = topBlockModels;
    curFloorList = curFloorList.filter(item => item.BlockID == bid)
    let floorList = !common.isNullOrEmpty(fid) ? curFloorList.filter(item => item.FloorID == fid) : curFloorList
    curData.floorList = floorList
    self.setData({
      svData: curData,
    })
  },
  // 打开电话弹窗
  openPhoneModal: function () {
    this.setData({
      isShowPhoneModal: true,
    })
  },
  // 关闭电话弹窗
  closePhoneModal: function () {
    this.setData({
      isShowPhoneModal: false,
    })
  },
  serverPhone (){
    this.setData({ showHotlinePopup: true })
  },
  //获取首页配置数据
  async getHomeData (){
    const {d:{bizCode,data:{configValuesJson}}} = await getCustomConfig({key: 'zsHomeConfig'})
    if(bizCode == 1){
      const config = JSON.parse(configValuesJson || '{}')
      console.log(config,'gggggggggg')
      //收集 客服电话  和 其他电话信息 
      const obj1 = {}
      const obj2 = {}
      for(let k in config){
        const str = k.charAt(k.length - 1)
        const key = k.slice(0, -1) // 做映射用 统一数据的key值
  
        if(k.startsWith('customer')){
          //customDataKey
          (obj1[str] ??= {})[customDataKey[key]] = config[k]
        }
        if(k.startsWith('order')){
          (obj2[str] ??= {})[customDataKey[key]] = config[k]
        }
      }
      const customers = Object.values(obj1).map(i=>{
        return {
          ...i,
          isCall:true,
          icon:'https://i1.mallcoo.cn/sp_mall/8fadc931-9487-4097-a99a-4b5fe22598ce.png',
        }
      }).filter(i=>i.phone)
      const order = Object.values(obj2).map(i=>({...i,icon:'https://i1.mallcoo.cn/sp_mall/82aac80d-8e6e-470b-b436-ae8eb82129c4.png'})).filter(i=>i.phone)
      const arr = [...customers,...order] // 过滤掉没有电话的数据
      this.setData({
        phonesList: arr,
      })
    }
  },
  closeHotlinePopup () {
    this.setData({ showHotlinePopup: false })
  },
  callPhone (e) {
    const {phone,iscall} = e.currentTarget.dataset
    if(!phone) return 
    if(iscall){
      wx.makePhoneCall({ phoneNumber: phone })
    }else{
      this.copyContent(phone)
    }
  },
  copyContent (content) {
    if (!content && content !== 0) {
      wx.showToast({ title: '复制内容不能为空', icon: 'none' })
      return
    }
    wx.setClipboardData({
      data: String(content),
      success () {
        wx.showToast({ title: '复制成功', icon: 'success' })
      },
      fail () {
        wx.showToast({ title: '复制失败，请重试', icon: 'none' })
      },
    })
  },
}))