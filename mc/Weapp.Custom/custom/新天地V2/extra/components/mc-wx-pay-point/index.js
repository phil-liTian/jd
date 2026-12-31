// components/mc-poppay/mc-poppay.js
import utils from '../../../utils/util/dateUtil'
import common from '../../../utils/common'
import { getXTDComponents } from '../../apis/home'
Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    isOtherPopShow: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    checked: false,
    isShow: false,
  },
  ready() {
    const lastShowDate = wx.getStorageSync('wxPayPointModal')
    const today = utils.dateFormat(new Date(), 'yyyy/MM/dd')
    /* 当天展示过了 */
    if (lastShowDate === today) {
      return
    }
    getXTDComponents({
      ComponentCode: '新天地-小程序-首页-头部组件',
    }).then(res => {
      if (!res.d) {
        return
      }
      const ComponentContent = JSON.parse(res.d?.ComponentContent || '{}')
      this.setData({
        isShow: ComponentContent?.isShowAuthWechatPoints,
      })
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    changeHandler() {
      this.setData({
        checked: !this.data.checked,
      })
    },
    openHandler() {
      const { mallId, domain } = getApp().globalData
      this.setData({
        isShow: false,
      })
      common.goRoutePage(`${domain}a/home/${mallId}/general/wxBusinessCircle`)

      wx.setStorage({
        key: 'wxPayPointModal',
        data: utils.dateFormat(new Date(), 'yyyy/MM/dd'),
      })
    },
    closePopupHandler() {
      const { checked } = this.data
      this.setData({
        isShow: false,
      })
      if (checked) {
        wx.setStorage({
          key: 'wxPayPointModal',
          data: utils.dateFormat(new Date(), 'yyyy/MM/dd'),
        })
      }
    },
  },
})
