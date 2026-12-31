import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getUserAndMallCard, getModulesByName } from '../../apis/common'

function setUrl() {
  const { domain, mallId } = getApp().globalData
  return {
    infoUrl: `${domain}a/user/${mallId}/cardinfo`,
  }
}

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer: 'init',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    userInfo: {},
    ...setUrl(),
    isLogin: false,
    mallLogo: 'https://i1.mallcoo.cn/sp_mall/7da1g3e6-f388-4a13-94e7-adadf33ac3d8_undefinedxundefined_0_0_100.png',
  },
  ready() {
    this.getModulesByName()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getModulesByName() {
      getModulesByName({
        templateName: '尚嘉中心首页',
      }).then(res => {
        if (!res?.d?.data) {
          return
        }
        const rightIcons = res.d.data?.[0]?.elementList?.map(n => {
          const { linkConfig, property } = n
          return {
            url: linkConfig?.url,
            icon: property?.icon?.value,
          }
        })
        this.setData({ rightIcons })
      })
    },
    gotoLogin() {
      common.goAuthPage()
    },

    init() {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
      })
      if (isLogin) {
        this.getUserInfo()
      }
    },
    getUserInfo() {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          userInfo: res.d,
        })
      })
    },
    showQrcode() {
      this.triggerEvent('showQrcode')
    },
  },
})
