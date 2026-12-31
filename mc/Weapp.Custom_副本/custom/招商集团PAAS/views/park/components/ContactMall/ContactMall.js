const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
    },
    // 标题
    title: {
      type: String,
      value: '联系我们',
    },
    // 客服台电话
    tel: {
      type: String,
      value: '',
    },
    // 24小时电话
    allDayTel: {
      type: String,
      value: '',
    },
    // 服务时间
    serviceTime: {
      type: String,
      value: '',
    },
    // 客服图标
    iconUrl: {
      type: String,
      value:
        'https://i1.mallcoo.cn/sp_mall/8e9fy545-ab76-4e6c-bea3-c16a749fc1a1.png',
    },
    // 底部说明文案
    bottomTip: {
      type: String,
      value: '24小时联系电话',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},

  observers: {
    isShow: function (val) {},
  },

  /**
   * 组件的方法列表
   */
  methods: {
    callPhone (e) {
      const { type } = e.currentTarget.dataset
      const phone = type === '1' ? this.data.tel : this.data.allDayTel
      if (!phone) {
        common.showToast && common.showToast('暂无联系电话')
        return
      }
      wx.makePhoneCall({
        phoneNumber: phone,
        fail: () => {},
      })
    },
    closePopup () {
      this.triggerEvent('close')
    },
    // 阻止冒泡
    stopPropagation () {},
  },
})
