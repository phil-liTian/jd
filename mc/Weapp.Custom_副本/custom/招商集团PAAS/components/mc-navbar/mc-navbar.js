// components/mc-head/mc-head.js
const app = getApp()

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    headData: {
      type: JSON,
      value: null,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    naviLeftPhotoWidth: 0,
    naviLeftPhotoHeight: 0,
  },
  pageLifetimes:{
    show (){
      setTimeout(() => {
        this.getCurrentMall()
      },3000)
    },
  },
  lifetimes:{
    attached () {
      setTimeout(() => {
        this.getCurrentMall()
      },3000)
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 当前城市 商场
    getCurrentMall (){
      console.log(getApp().globalData)
      let city = ''
      let mallName = ''
      const  {mallId,mallInfoList} = getApp().globalData

      for(let i = 0;i < mallInfoList.length;i++){
        const item = mallInfoList[i]
        for(let j = 0;j < item.Mall.length;j++){
          const child = item.Mall[j]
          if(child.MallId == mallId){
            mallName = child.MallName
            city = item.City
            break 
          }
        }
      }
      this.setData({
        city,
        mallName,
      })
    },
    menuTap () {
      this.triggerEvent('menutap')
    },
    naviLeftPhotoLoad (e){
      var width = e.detail.width
      var height = e.detail.height
      this.setData({
        naviLeftPhotoHeight: 30,
        naviLeftPhotoWidth: width * 30 / height,
      })
    },
    gotoPage: function (e) {
      console.log(JSON.stringify(e.currentTarget))
      var common = require('../../utils/common.js')
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
    scanQRCode: function (e) {
      var common = require('../../utils/common.js')
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },
  },
})