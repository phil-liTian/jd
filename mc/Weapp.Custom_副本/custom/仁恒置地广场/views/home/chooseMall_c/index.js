const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')
const { requireScope } = require('../../../utils/app/permissionGuard.js')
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
      historyKey: 'mallhistorySeach' + getApp().globalData.mallId,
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
      locationAuth: false,
      isForceMode: false,
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let shareUrl = this.shareUrl

      return {
        title: '积分商城',
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: "积分商城",
      }
    },
  
    onUnload: function () {
      common.setCookie('isNotFirst', 1)
    },

    onLoad: function(options = {}) {
      this.setData({ isForceMode: options.force === '1' })
    },

    onShow: function() {
      const that = this
      const locate = () => {
        getLocationPoint({
          type: 'gcj02',
          convertTo: 'bd09',
          success: res => {
            that.data.latitude = res.latitude
            that.data.longitude = res.longitude
            that.setData({ locationAuth: true })
            that.getCategory()
          },
          fail: () => {
            that.loadCategoryWithoutLocation()
          },
        })
      }
      requireScope({
        scene: 'location',
        checkOnly: true,
        action: locate,
        deny: reason => {
          that.loadCategoryWithoutLocation()
          if (reason === 'firstAsk' && typeof privacyConfig.checkPrivacyAuthorized === 'function') {
            return privacyConfig
              .checkPrivacyAuthorized()
              .then(authorized => {
                if (authorized) locate()
              })
              .catch(error => {
                console.log('定位隐私预检失败', error)
              })
          }
        },
      })
    },

    loadCategoryWithoutLocation() {
      this.data.latitude = ''
      this.data.longitude = ''
      this.setData({ locationAuth: false })
      this.getCategory()
    },
    locationAuth() {
      let that = this
      getLocationPoint({type: 'gcj02', convertTo: 'bd09', complete: function(res){
          console.log('getLocation  1', res)
          if (res.errMsg == "getLocation:ok") {
            that.data.latitude = res.latitude
            that.data.longitude = res.longitude
            that.setData({
              locationAuth: true
            })
            that.getCategory()
            if(that.data.mallInfoList.length) {
              let mallId = that.data.mallInfoList[0].Mall?.[0]?.MallId
              if (!mallId) return
              var homeUrl = getApp().globalData.domain + 'a/home/' + mallId
              getApp().setMallId(mallId)
              common.switchMall()
              common.setCookie('selectMallId', mallId)
              common.goRoutePage(homeUrl, 'reLaunch') //跳转回首页
            }
          } else {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '定位授权失败，请手动开启定位'
            })
          }
        }});
    },

    SortAscending(a, b) {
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

    // 获取分类数据
    getCategory: function() {
      let self = this
      var mallInfoList = JSON.parse(JSON.stringify(getApp().globalData.mallInfoList || []))
      let malllist = []
      if (mallInfoList.length > 0){
        mallInfoList= this.getSortListNow(mallInfoList)
      }
      if(mallInfoList.length && !this.data.locationAuth&&mallInfoList[0].City!='附近') {
        console.log(1)
        mallInfoList.unshift({City: '附近'})
      }
      if(mallInfoList.length && this.data.locationAuth&&mallInfoList[0].City=='附近') {
        console.log(2)
        mallInfoList.shift()
      }
      let currentTab = 0
      mallInfoList.forEach((element,index)=>{
        element.Mall?.forEach(ele=>{
          if(ele.MallId == getApp().globalData.mallId) {
            currentTab = index
          }
        })
      })
      if (mallInfoList.length > 0){
        malllist = this.getSortList(mallInfoList[currentTab].Mall)
      }
      self.setData({
        mallInfoList: mallInfoList,
        malllist,
        currentTab,
        selectMallId: common.getCookie('selectMallId') || ''
      })
    },
    // 获取分类数据右侧
    getcategoryData: function(parentid, parentName) {
      let self = this
      var mallInfoList = getApp().globalData.mallInfoList
      self.setData({
        mallInfoList: mallInfoList,
      })
    },
    //切换左侧分类
    checkmenu: function(event) {
      var cur = event.currentTarget.dataset.current
      var parentName = this.data.mallInfoList[cur].City
      // var malllist = this.getSortList(this.data.mallInfoList[cur].Mall)
      var malllist = this.data.mallInfoList[cur].Mall
      this.setData({
        currentTab: cur,
        malllist: malllist,
      })
    },
    // 获取搜索历史数据
    getHistory: function() {

    },
    //输入框聚焦
    bindfocus: function() {
      this.searchHistoryList()
      this.setData({
        hiddenHispanel: false,
        showSearchPage: true,
        searchEnd: true,
        showPlaceholder:false
      })
    },
    // 输入框失去焦点
    bindblur: function() {
      this.setData({
        searchEnd: false,
      })
    },
    // 键盘输入触发
    bindinput: function(event) {
      var txtInput = event.detail.value
      let ishow = true
      var cancleName = '取消'
      if (txtInput) {
        ;(ishow = false), (cancleName = '取消')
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
    bindconfirm: function() {
      var searchEnd = false
      this.setData({
        searchEnd: searchEnd,
        searchList: [],
      })

      this.reachBtn()
    },
    //取消
    cancel: function() {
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
    clearSearch: function() {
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
    clearHistory: function() {
      var that = this
      wx.removeStorage({
        key: that.data.historyKey,
        success: function(res) {
          that.searchHistoryList()
        },
      })
    },
    /**
     * 显示主体内容
     */
    showShopWrap: function() {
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
    reachBtn: function() {
      let self = this
      var listOld = []
      var listNew = []
      var str = self.data.txtInput
      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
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
          listOld = JSON.parse('[' + value + ']')
        }
        var id = '',
          name = str
        var url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/searchresult/list?txtInput=' + str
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
    suggestJS: function(str) {
      var that = this
      var str = that.data.txtInput || ''
      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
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
          searchData: arrRes
        })
      } else {
        this.searchHistoryList()
        return
      }

    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function(e) {
      var listOld = []
      var listNew = []
      var self = this
      let mallId = e.currentTarget.dataset.id
      var homeUrl = getApp().globalData.domain + 'a/home/' + mallId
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
          listOld = JSON.parse('[' + value + ']')
        }

        var id = data.ID,
          name = data.Name,
          url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID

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
    searchHistoryList: function() {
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
    changeMall(e) {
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
        }catch(err){console.log(err)};
      }
      var homeUrl = getApp().globalData.domain + 'a/home/' + mallId
      getApp().setMallId(mallId)
      common.switchMall()
      common.setCookie('selectMallId', mallId)
      common.goRoutePage(homeUrl, 'reLaunch') //跳转回首页
    },
    //切换商场确认
    confirmCallBack: function() {
      this.setData({
        isShowModal: false,
      })
      let mid = this.data.nearby.nearbyLocation.MallId
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      this.onPullDownRefresh(true)
    },
    //切换商场取消
    cancelCallBack: function() {
      this.setData({
        isShowModal: false,
      })
    },
    gonextpage: function(e) {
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
    redirectTo: function(e) {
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
