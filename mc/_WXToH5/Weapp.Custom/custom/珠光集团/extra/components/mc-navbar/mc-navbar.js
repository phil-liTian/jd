// components/mc-navbar/mc-navbar.js
// 珠光集团定制版：集成切换商场功能
const app = getApp()
var common = require('../../../utils/common.js')

Component({
  /** 组件的属性列表 */
  properties: {
    headData: {
      type: JSON,
      value: null,
    },
  },

  /** 组件的初始数据 */
  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    naviLeftPhotoWidth: 0,
    naviLeftPhotoHeight: 0,
    // 切换商场相关
    showMallList: false,
    mallInfoList: [],
    currentMallName: '',
  },

  lifetimes: {
    attached () {
      this._initMallInfo()
    },
  },

  /** 组件的方法列表 */
  methods: {
    /** 初始化商场信息 */
    _initMallInfo () {
      var globalData = getApp().globalData
      // 从 globalData 获取当前商场名
      if (globalData.mallName) {
        this.setData({
          currentMallName: globalData.mallName,
        })
      }
      // 获取集团下商场列表
      this._getMallInfoList()
    },

    /** 获取商场列表 */
    _getMallInfoList () {
      var globalData = getApp().globalData
      if (globalData.mallInfoList && globalData.mallInfoList.length > 0) {
        this.setData({
          mallInfoList: globalData.mallInfoList,
        })
      }
    },

    /** 切换商场按钮点击 */
    onSwitchMallTap () {
      if (this.data.mallInfoList.length > 0) {
        this.setData({
          showMallList: !this.data.showMallList,
        })
      }
    },

    /** 选择商场 */
    onMallSelect (e) {
      var mall = e.currentTarget.dataset.mall
      var mallId = mall.MallId
      var that = this
      that.setData({
        showMallList: false,
      })
      // 设置当前商场
      getApp().setMallId(mallId)
      common.setCookie('selectMallId', mallId)
      that.setData({
        currentMallName: mall.MallName,
      })
      // 执行切换商场
      common.switchMall()
      // 触发事件通知父组件
      that.triggerEvent('switchmall', { mall: mall })
    },

    /** 关闭商场列表弹窗 */
    onCloseMallList () {
      this.setData({
        showMallList: false,
      })
    },

    menuTap () {
      this.triggerEvent('menutap')
    },

    naviLeftPhotoLoad (e) {
      var width = e.detail.width
      var height = e.detail.height
      this.setData({
        naviLeftPhotoHeight: 30,
        naviLeftPhotoWidth: width * 30 / height,
      })
    },

    gotoPage: function (e) {
      console.log(JSON.stringify(e.currentTarget))
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },

    scanQRCode: function (e) {
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },
  },
})