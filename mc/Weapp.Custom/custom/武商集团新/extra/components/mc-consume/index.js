const common = require('../../../utils/common.js')
const app = getApp()
const thousandSeparator = require('../../common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    groupamt: 0,
    bound: '',
    consumeUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/consume`,
    rightsUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/myRights?bound=0`,
  },

  attached() {
    if (common.isLogin()) {
      this._getgroupDetail()
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _getgroupDetail() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/WuShang/groupamt`, params, {
        successCallback: res => {
          if (res.d.data) {
            const groupamt = thousandSeparator.thousandSeparator(JSON.parse(res.d.data).groupamt)
            const bound = JSON.parse(res.d.data).bound || '0'

            this.setData({
              groupamt,
              rightsUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/myRights?bound=${bound}`,
            })
          }
        },
      })
    },
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
