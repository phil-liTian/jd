// components/mc-head/mc-head.js
import { dealWidthImage } from '../../../extra/extraUtils/extraUtils'
var common = require('../../../utils/common.js')

function initData() {
  const { statusBarHeight, mallId, domain } = getApp().globalData
  return {
    statusBarHeight,
    navigationBarHeight: statusBarHeight + 44,
    searchUrl: `${domain}a/custom/${mallId}/search`,
  }
}

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      value: null,
      observer(newValue) {
        this.setData({
          bgImg: dealWidthImage(newValue?.customComponentData?.bgImg),
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    bgImg: '',
    ...initData(),
    naviLeftPhotoWidth: 0,
    naviLeftPhotoHeight: 0,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    menuTap() {
      this.triggerEvent('menutap')
    },
    naviLeftPhotoLoad(e) {
      var width = e.detail.width
      var height = e.detail.height
      this.setData({
        naviLeftPhotoHeight: 30,
        naviLeftPhotoWidth: (width * 30) / height,
      })
    },
    gotoPage: function(e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
  },
})
