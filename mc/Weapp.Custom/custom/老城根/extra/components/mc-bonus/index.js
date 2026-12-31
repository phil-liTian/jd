import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    expiredBounsTips: '',
  },
  attached () {
    this.getBonusTips()
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getBonusTips: function () {
      if (common.isLogin()) {
        var requestData = { MallID: getApp().globalData.mallId }
        let that = this
        common.invokeAPI(`${getApp().globalData.domain}api/user/Bonus/GetUserExpiredBonus`, requestData, {
          successCallback: function (res) {
            if (res != null && res != '' && res.d != null && res.d != '' && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
              that.setData({
                expiredBounsTips: res.d.ExpiredBounsTips,
              })
            }
          },
        })
      }
    },
  },
})
