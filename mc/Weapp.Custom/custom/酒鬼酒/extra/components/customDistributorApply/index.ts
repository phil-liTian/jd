import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
      observer: 'getUserBasic',
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`,
  },
  // ready() {
  //   this.getUserBasic()
  // },
  /**
   * 组件的方法列表
   */
  methods: {
    handleGopage() {
      if (common.isLogin()) {
        common.goRoutePage(this.data.applyURL)
      } else {
        common.goAuthPage()
      }
    },
    getUserBasic() {
      const url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              if (!(res.d.data.type === 1 || (res.d.data.type === 7 && res.d.data.secType !== 2))) {
                this.setData({
                  isShow: false,
                })
              }
              if (res.d.data.type === 7 && res.d.data.secType !== 2) {
                this.setData({
                  applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/staffapply/index`,
                })
              }
            }
          },
        },
      )
    },
  },
})
