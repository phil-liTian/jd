// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js');

//Page Build
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      showRegionBox: false, //是否展示区域弹窗框
      showFloorBox: false, //是否展示楼层弹框窗
      showCateBox: false, //是否展示分类弹窗框
      showMask: false, //是否展示遮罩层
      navBarData: [{
        type: 'region',
        title: '区域',
        img: 'https://i1.mallcoo.cn/sp_mall/74pfg099-0bb2-42d9-baa0-43ef74af5eb3.png',
        eventName: 'showRegionData',
        selected: false,
      },
      {
        type: 'floor',
        title: '楼层',
        img: 'https://i1.mallcoo.cn/sp_mall/72p2gee2-c3e8-4c37-b200-85158d618199.png',
        eventName: 'showFloorData',
        selected: false,
      },
      {
        type: 'cate',
        title: '业态',
        img: 'https://i1.mallcoo.cn/sp_mall/71p5g335-f2f1-4d5f-be01-f3496cae9021.png',
        eventName: 'showCateData',
        selected: false,
      },],
      regionData: [], // 楼层左侧数据
      floorData: [], // 楼层右侧数据
      cateData: [], // 分类数据
      shopList: [],
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      over: false,
      loading: false,
      isNodata: false,
      regionId: '',//选中的区域id
      floorId: '',//选中的楼层id
      catalogId: '',//选中的业态id
      storeName: '',//input查询
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getRegionList()
      this.getCatalogList()
      this.getFloorList()
      this.getData()

    },

    getRegionList: function () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      //获取区域
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/GM_GetRegionList', postData, {
        successCallback: function (res) {
          let regionData = res.d.bizCode == 1 ? res.d.data : []
          regionData.unshift({
            RegionId: '',
            RegionName: "全部"
          })
          that.setData({
            regionData
          })
        },
        errorCallback: function (res) { }
      })
    },
    getFloorList: function () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      //获取楼层
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/GM_GetFloorList', postData, {
        successCallback: function (res) {
          let floorData = res.d.bizCode == 1 ? res.d.data : []
          floorData.unshift({
            FloorId: '',
            FloorName: "全部"
          })
          that.setData({
            floorData
          })
        },
        errorCallback: function (res) { }
      })
    },
    getCatalogList: function () {
      let that = this;
      let postData = {
        MallID: getApp().globalData.mallId,
      };
      //获取业态
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/GM_GetCatalogList', postData, {
        successCallback: function (res) {
          let cateData = res.d.bizCode == 1 ? res.d.data : []
          cateData.unshift({
            CatalogId: '',
            CatalogName: "全部"
          })
          that.setData({
            cateData
          })
        },
        errorCallback: function (res) { }
      })
    },
    showRegionData: function () {
      this.setData({
        showRegionBox: true, //是否展示区域弹窗框
        showFloorBox: false, //是否展示楼层弹框窗
        showCateBox: false, //是否展示分类弹窗框
        showMask: true, //是否展示遮罩层
      })
    },
    showFloorData: function () {
      this.setData({
        showRegionBox: false, //是否展示区域弹窗框
        showFloorBox: true, //是否展示楼层弹框窗
        showCateBox: false, //是否展示分类弹窗框
        showMask: true, //是否展示遮罩层
      })
    },
    showCateData: function () {
      this.setData({
        showRegionBox: false, //是否展示区域弹窗框
        showFloorBox: false, //是否展示楼层弹框窗
        showCateBox: true, //是否展示分类弹窗框
        showMask: true, //是否展示遮罩层
      })
    },
    resetBoxStatus: function () {
      this.setData({
        showRegionBox: false, //是否展示区域弹窗框
        showFloorBox: false, //是否展示楼层弹框窗
        showCateBox: false, //是否展示分类弹窗框
        showMask: false, //是否展示遮罩层
      })
    },
    regionTap: function (e) {
      let regionId = e.currentTarget.dataset.id
      let regionData = this.data.regionData
      let navBarData = this.data.navBarData
      let title = ''
      regionData.forEach(ele => {
        ele.selected = ele.RegionId == regionId
        title = ele.RegionId == regionId ? ele.RegionName : title
      })
      navBarData[0].title = title == '全部' ? '区域' : title
      navBarData[0].selected = title != '全部'
      this.setData({
        regionId,
        regionData,
        navBarData
      })
      this.resetBoxStatus()
      this.serach()
    },
    floorTap: function (e) {
      let floorId = e.currentTarget.dataset.id
      let floorData = this.data.floorData
      let navBarData = this.data.navBarData
      let title = ''
      floorData.forEach(ele => {
        ele.selected = ele.FloorId == floorId
        title = ele.FloorId == floorId ? ele.FloorName : title
      })
      navBarData[1].title = title == '全部' ? '楼层' : title
      navBarData[1].selected = title != '全部'
      this.setData({
        floorId,
        floorData,
        navBarData
      })
      this.resetBoxStatus()
      this.serach()
    },
    cateTap: function (e) {
      let catalogId = e.currentTarget.dataset.id
      let cateData = this.data.cateData
      let navBarData = this.data.navBarData
      let title = ''
      cateData.forEach(ele => {
        ele.selected = ele.CatalogId == catalogId
        title = ele.CatalogId == catalogId ? ele.CatalogName : title
      })
      navBarData[2].title = title == '全部' ? '区域' : title
      navBarData[2].selected = title != '全部'
      this.setData({
        catalogId,
        cateData,
        navBarData
      })
      this.resetBoxStatus()
      this.serach()
    },

    //关闭窗口,重置数据
    onHide: function () { },

    onShow: function () { },

    /**
     * 加载更多
     */
    loadMore: function () {
      if (!this.data.loading && !this.data.over) {
        this.getData()
      }
    },

    /**
     * 加载商户数据
     */
    getData: function () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        storeName: this.data.storeName,
        floorId: this.data.floorId,
        catalogId: this.data.catalogId,
        regionId: this.data.regionId,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }

      this.setData({
        loading: true,
      })
      common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/ShopList', postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (result == null || result.length == 0) { //没有数据的时候
              if (that.data.pageIndex == 1) {
                that.data.loadText = ""
                that.data.isNodata = true
              } else {
                that.data.loadText = "以上为全部"
              }
              that.data.over = true
            } else {
              result.forEach(ele => {
                ele.href = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/shop/detail?id=${encodeURIComponent(ele.StoreInfoId)}`
              })
              var list = that.data.shopList.concat(result)
              that.data.loadText = ""
              if (result.length < that.data.pageSize) {
                that.data.loadText = "以上为全部";
                that.data.over = true
              }
            }
            that.setData({
              pageIndex: that.data.pageIndex + 1,
              over: that.data.over,
              loadText: that.data.loadText,
              loading: false,
              isNodata: that.data.isNodata,
              shopList: list,
            })
          } else {
            that.setData({
              loading: false,
              loadText: "",
            })
            wx.showToast({
              title: res.d.msg,
              icon: 'none',
              duration: 2000
            })
          }
        },
        errorCallback: function (res) {
          that.setData({
            loading: false,
            loadText: "",
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        },
      })
    },

    inputSearch: function (e) {
      this.setData({
        storeName: e.detail.value,
      })
      if (!this.data.loading) {
        this.serach()
      }
    },

    serach: function () {
      this.setData({
        pageIndex: 1,
        over: false,
        loadText: '', //加载提醒文案
        loading: false,
        isNodata: false,
        shopList: [],
      })
      this.getData()
    },
    toNavigation: function (e) {
      let item = e.currentTarget.dataset.item
      let poi = {
        type: "poi",
        data: {
          latitude: item.Latitude,
          longitude: item.Longitude,
          name: item.StoreName,
          floorName: item.FloorName,
        }
      }
      wx.navigateToMiniProgram({
        appId: 'wxfc7ee1bf5725da30',
        path: 'pages/index/index?sencen=outJump&poi=' + encodeURIComponent(JSON.stringify(poi)),
        envVersion: 'release',
        success(res) {
          console.log(res)
        }
      })
    },
  })
)
