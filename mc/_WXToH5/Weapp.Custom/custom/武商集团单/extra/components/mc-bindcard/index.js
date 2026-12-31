const common = require('../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    bound: '',
  },

  attached () {
    if (common.isLogin()) {
      this._getGrade()
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _getGrade () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/WuShang/groupamt`, params, {
        successCallback: res => {
          const bound = JSON.parse(res.d.data).bound
          this.setData({
            bound,
          })
        },
      })
    },
    gotoObc: function () {
      const {domain, mallId} = getApp().globalData
      common.goRoutePage(`${domain}a/user/${mallId}/cardinfo`)
    },
  },
})
