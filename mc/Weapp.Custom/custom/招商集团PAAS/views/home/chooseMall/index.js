const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import privacyConfig from '../../../utils/app/privacyAgreement.js'
// const mallUtil = require("/MallPageData.js");
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isIphoneX: getApp().globalData.isIphoneX || false,
      showPlaceholder: true, //是否显示placeholder
      txtInput: '', //搜索框內容
      isfocus: false, //是否聚焦
      showSearchPage: false, //显示搜索页面
      searchHistoryData: [], //搜索历史
      searchData: [], //搜索结果
      searchEnd: true, //搜索结果是否有商品
      historyKey: `mallhistorySeach${getApp().globalData.mallId}`,
      categoryData: [], //分类数据左侧
      mallInfoList: [],
      malllist:[],
      currentTab: 0, //当前选中
      selectMallId: '', //当前选中商场
      searchList: [], //搜索列表
      categoryDataList: [], //分类内容数据
      tabbarList: [],
      recommendData: {}, //推荐位
      cancleName: '取消',
      nosearchdata: false, //搜索时候无数据展示
      currentMallId: getApp().globalData.mallId,
      isForceMode: false,
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      let shareUrl = this.shareUrl

      return {
        title: '积分商城',
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: '积分商城',
      }
    },
  
    

    onLoad: function (options) {
      const lastMallid = wx.getStorageSync('preMallid') || ''
      this.setData({
        lastMallid,
        currentMallId: getApp().globalData.mallId,
        isForceMode: options && options.force === '1',
      })
    },

    onShow: async function () {
      const privacyAuthorized = await privacyConfig.checkPrivacyAuthorized()
      if (this.locationPending || this.locationModalShowing) return
      if (privacyAuthorized) {
        this.locateAndLoad()
        return
      }
      this.locationModalShowing = true
      wx.showModal({
        title: '定位授权',
        content: '为了向您展示离您最近的商场，我们需要获取您的地理位置信息。请点击下方按钮前往授权页面完成授权。',
        confirmText: '前往授权',
        cancelText: '拒绝',
        success: res => {
          if (res.confirm) {
            this.locateAndLoad()
          } else {
            this.loadCategoryWithoutLocation()
          }
        },
        fail: () => {
          this.loadCategoryWithoutLocation()
        },
        complete: () => {
          this.locationModalShowing = false
        },
      })
    },
    locateAndLoad: function () {
      if (this.locationPending) return
      this.locationPending = true
      common.getLocationPoint({
        type: 'gcj02',
        convertTo: 'bd09',
        success: res => {
          this.locationPending = false
          this.data.latitude = res.latitude
          this.data.longitude = res.longitude
          this.getCategory()
        },
        fail: () => {
          this.locationPending = false
          this.loadCategoryWithoutLocation()
        },
      })
    },
    loadCategoryWithoutLocation: function () {
      this.data.latitude = ''
      this.data.longitude = ''
      this.getCategory()
    },

    SortAscending (a, b) {
      return a.distance - b.distance
    },
    getSortList (arrT) {
      let arr = arrT || []
      let that = this
      let latitude = that.data.latitude || ''
      let longitude = that.data.longitude || ''
      if (latitude == '') {
        return arr
      }
      arr.map(item => {
        item.distance = common.getDistance(
          latitude,
          longitude,
          item.Location.Latitude,
          item.Location.Longitude
        )
      })
      arr.sort(that.SortAscending)
      console.log('getSortList', arr)
      return arr
    },
    getSortListNow (arrT) {
      let arr = arrT || []
      let that = this
      let latitude = that.data.latitude || ''
      let longitude = that.data.longitude || ''
      if (latitude == '') {
        return arr
      }
      let selectMallId = common.getCookie('selectMallId') || ''
      let resultArr = []
      let curItem = null
      arr.map(item => {
        let canAdd = true
        item.Mall = item.Mall || []
        item.Mall.forEach((itemT, index) => {
          itemT.distance = common.getDistance(
            latitude,
            longitude,
            itemT.Location.Latitude,
            itemT.Location.Longitude
          )
          if (index == 0) {
            item.distance = itemT.distance
          }
          if (itemT.MallId == selectMallId) {
            curItem = item
            canAdd = false
          }
        })
        item.Mall.sort(that.SortAscending)
        if (canAdd){
          resultArr.push(item)
        }
      })
      resultArr.sort(that.SortAscending)
      if (curItem != null) {
        resultArr.unshift(curItem)
      }
      console.log('getSortList', arr, resultArr)
      return resultArr
    },
    async handlerData (mallInfoList){
      const obj = {}
      mallInfoList.forEach(i=>{
        i.Mall.forEach(j=>{
          i.City = i.City.endsWith('市') ? i.City.slice(0,-1) : i.City
          obj[j.MallId] = {
            ...j,
            city: i.City,
            parentDistance:i.distance,
          }
        })
      })
      const {d:{bizCode,data}} = await common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/CaseNameConfig/GetCaseNameConfigListByGroup`, {MallId: getApp().globalData.mallId})
      if(bizCode === 1){
        data.forEach(i=>{
          if(obj[i.mallId]){
            obj[i.mallId].picture = common.formatImgUrl(i.picture,'undefined','undefined',4,100,'_raw')
            obj[i.mallId].newAddress = i.address
            obj[i.mallId].caseName = i.caseName
          }
        })
      }
      const arr = []
      const map = {}
      for(let key in obj){
        const item = obj[key]
        if(!map[item.city] && map[item.city] != 0){
          arr.push({
            City: item.city,
            distance:item.parentDistance,
            Mall:[item],
          })
          const idx = arr.length - 1
          map[item.city] = idx
        }else{
          arr[map[item.city]].Mall.push(item)
        }
      }
      return arr
    },
    // 兜底拉取商场列表: 直接进入本页(未经首页 getLeftMenuData)时 globalData.mallInfoList 为空, 自己拉一次
    async fetchMallList () {
      try {
        const { d } = await common.invokeAPI(
          `${getApp().globalData.domain}a/liteapp/api/lapp/GetMallSidebar`,
          { MallID: getApp().globalData.mallId }
        )
        const { StyleType, PageLocations } = JSON.parse(d)
        // 与首页 getLeftMenuData 口径一致: 仅 StyleType===4 且有数据时写入
        if (StyleType === 4 && PageLocations && PageLocations.length) {
          getApp().globalData.mallInfoList = PageLocations
        }
      } catch (e) {
        console.log('fetchMallList err', e)
      }
    },
    // 获取分类数据
    getCategory: async function () {
      let self = this
      var mallInfoList = JSON.parse(JSON.stringify(getApp().globalData.mallInfoList || []))
      // 兜底: globalData.mallInfoList 为空时先拉取, 保证冷启动直达也能显示商场列表
      if (!mallInfoList.length) {
        await this.fetchMallList()
        mallInfoList = JSON.parse(JSON.stringify(getApp().globalData.mallInfoList || []))
      }
      let malllist = []
      if (mallInfoList.length > 0){
        //处理数据
        console.log(JSON.parse(JSON.stringify(mallInfoList)),'~~~~~~~~~~mallInfoList')
        const list = await this.handlerData(mallInfoList)
        // console.log(JSON.stringify(list[0].Mall),'list')
        mallInfoList = this.getSortListNow(list)
        malllist = mallInfoList.length ? mallInfoList[0].Mall || [] : []
      }
      const mallMap = {}
      const arr = []
      mallInfoList.forEach(i=>{
        i.Mall.forEach(child=>{
          mallMap[child.MallId] = child.distance
          if (child.distance != null && !isNaN(child.distance)){
            arr.push(child.distance)
          }
        })
      })
      const min = arr.length ? Math.min(...arr) : null
      let minDistanceMall = ''
      if (min != null) {
        for(const k in mallMap){
          if(min == mallMap[k]){
            minDistanceMall = k
            break
          }
        }
      }
      self.setData({
        mallInfoList: mallInfoList,
        malllist,
        currentTab: 0,
        selectMallId: common.getCookie('selectMallId') || '',
        minDistanceMall,
      })
    },
    //切换左侧分类
    checkmenu: function (event) {
      var cur = event.currentTarget.dataset.current
      var parentName = this.data.mallInfoList[cur].City
      // var malllist = this.getSortList(this.data.mallInfoList[cur].Mall)
      var malllist = this.data.mallInfoList[cur].Mall || []
      this.setData({
        currentTab: cur,
        malllist: malllist,
      })
    },
    // 获取搜索历史数据
    getHistory: function () {

    },
    //输入框聚焦
    bindfocus: function () {
      this.searchHistoryList()
      this.setData({
        hiddenHispanel: false,
        showSearchPage: true,
        searchEnd: true,
        showPlaceholder:false,
      })
    },
    // 输入框失去焦点
    bindblur: function () {
      this.setData({
        searchEnd: false,
      })
    },
    // 键盘输入触发
    bindinput: function (event) {
      var txtInput = event.detail.value
      let ishow = true
      var cancleName = '取消'
      if (txtInput) {
        (ishow = false), (cancleName = '取消')
      }
      this.setData({
        showPlaceholder: ishow,
        txtInput: txtInput,
        cancleName: cancleName,
        searchList: [],
      })
      this.suggestJS()
    },

    // 点击完成触发
    bindconfirm: function () {
      var searchEnd = false
      this.setData({
        searchEnd: searchEnd,
        searchList: [],
      })

      this.reachBtn()
    },
    //取消
    cancel: function () {
      if (this.data.showPlaceholder) {
        this.setData({
          txtInput: '',
          isfocus: false,
          showPlaceholder: true,
          showSearchPage: false,
        })
      } else {
        this.setData({
          searchList: [],
        })
        this.reachBtn()
      }
    },
    //清空搜索内容
    clearSearch: function () {
      this.setData({
        txtInput: '',
        isfocus: true,
        showPlaceholder: true,
        cancleName: '取消',
        hiddenHispanel: false,
        showSearchPage: true,
        searchEnd: true,
      })
      // this.bindfocus()
    },
    //清空历史搜索
    clearHistory: function () {
      var that = this
      wx.removeStorage({
        key: that.data.historyKey,
        success: function (res) {
          that.searchHistoryList()
        },
      })
    },
    /**
     * 显示主体内容
     */
    showShopWrap: function () {
      this.setData({
        txtInput: '',
        // isfocus: false,
        showPlaceholder: true,
        showSearchPage: false,
      })
    },
    /**
     *确认按钮
     */
    reachBtn: function () {
      let self = this
      var listOld = []
      var listNew = []
      var str = self.data.txtInput
      if (typeof str !== undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      } else {
        var v = str
      }

      self.setData({
        txtInput: '',
        isfocus: false,
        showPlaceholder: true,
        showSearchPage: false,
      })
      try {
        const value = wx.getStorageSync(this.data.historyKey)
        if (value) {
          listOld = JSON.parse(`[${value}]`)
        }
        var id = '',
          name = str
        var url = `${self.domain}a/shopping/${getApp().globalData.mallId}/searchresult/list?txtInput=${str}`
        var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`
        listNew.push(JSON.parse(itemStr))
        if (listOld.length) {
          for (var i in listOld) {
            if (listOld[i].Name == name) {
              return
            }
            listNew.push(listOld[i])
            if (i >= 9) {
              return false
            }
          }
        }
        var str = JSON.stringify(listNew)
        // wx.setStorage({
        //   key: this.data.historyKey,
        //   data: str.substr(1).substr(0, str.length - 2),
        // })
      } catch (e) {
        console.log(e)
      }
    },
    /**
     * 查询搜索结果
     */
    suggestJS: function (str) {
      var that = this
      var str = that.data.txtInput || ''
      if (typeof str !== undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      }
      if (v != '') {
        let arrRes = []
        let reg = new RegExp(v, 'i')
        that.data.mallInfoList.forEach(item => {
          let Mall = item.Mall || []
          Mall.forEach(itemD => {
            if (itemD.MallName.match(reg)){
              arrRes.push(itemD)
            }
          })
        })
        that.setData({
          searchData: arrRes,
        })
      } else {
        this.searchHistoryList()
        return
      }

    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function (e) {
      var listOld = []
      var listNew = []
      var self = this
      let mallId = e.currentTarget.dataset.id
      var homeUrl = `${getApp().globalData.domain}a/home/${mallId}`
      getApp().setMallId(mallId)
      common.switchMall()
      common.setCookie('selectMallId', mallId)
      common.goRoutePage(homeUrl, 'reLaunch') //跳转回首页

      self.setData({
        showSearchPage: false,
        showPlaceholder: true,
        txtInput: '',
      })
      try {
        const value = wx.getStorageSync(this.data.historyKey)
        if (value) {
          listOld = JSON.parse(`[${value}]`)
        }

        var id = data.ID,
          name = data.Name,
          url = `${self.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${data.ID}&sid=${data.ShopID}`

        var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`

        listNew.push(JSON.parse(itemStr))
        if (listOld.length) {
          for (var i in listOld) {
            if (listOld[i].ID == id) {
              return
            }
            listNew.push(listOld[i])
            if (i >= 9) {
              return false
            }
          }
        }
        var str = JSON.stringify(listNew)
        // wx.setStorage({
        //   key: this.data.historyKey,
        //   data: str.substr(1).substr(0, str.length - 2),
        // })
      } catch (e) {
        console.log(e)
      }
    },
    /**
     * 查询搜索记录
     */
    searchHistoryList: function () {
      var that = this
      try {
        const value = wx.getStorageSync(this.data.historyKey)
        if (value) {
          that.setData({
            searchHistoryData: JSON.parse(value),
          })
        } else {
          that.setData({
            searchHistoryData: [],
          })
        }
      } catch (e) {
        console.log(e)
      }
    },
    //切换商场
    changeMall (e) {
      let mallId = e.currentTarget.dataset.id

      let index = e.currentTarget.dataset.index
      let type = e.currentTarget.dataset.type || -1
      if (type == 0){
        try{
          const value = wx.getStorageSync(this.data.historyKey)
          let tempArr = []
          if (value){
            tempArr = JSON.parse(value)
            let hasArr = tempArr.filter(x => x.MallId == this.data.searchData[index].MallId)
            if (hasArr.length == 0){
              tempArr.unshift(this.data.searchData[index])
            }
          } else {
            tempArr.push(this.data.searchData[index])
          }
          wx.setStorageSync(this.data.historyKey, JSON.stringify(tempArr))
        }catch(err){console.log(err)}
      }
      var homeUrl = `${getApp().globalData.domain}a/home/${mallId}`
      wx.setStorageSync('preMallid', this.data.currentMallId)
      getApp().setMallId(mallId)
      common.switchMall()
      common.setCookie('selectMallId', mallId)
      common.goRoutePage(homeUrl, 'reLaunch') //跳转回首页
    },
    gonextpage: function (e) {
      let self = this
      var url = e.currentTarget.dataset.url
      common.goRoutePage(url)
      self.setData({
        showSearchPage: false,
        showPlaceholder: true,
        txtInput: '',
      })
    },
    // 跳转
    redirectTo: function (e) {
      let url = e.currentTarget.dataset.url
      //一级页redirectTo
      if (url == this.data.tabbarList[0].src) {
        common.goRoutePage(url, 'redirectTo')
      } else {
        common.goRoutePage(url)
      }
    },
  })
)
