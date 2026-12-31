
import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },
  /**
   * 组件的初始数据
   */
  data: {
    isShow: true,
    applyURL: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`,
  },
  ready() {
    if (common.isLogin()) {
      this.getUserBasic()
    }

  },
  /**
   * 组件的方法列表
   */
  methods: {
    handleGopage() {
      if (common.isLogin()) {
        common.goRoutePage(this.data.applyURL)
      } else {
        const urln = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/apply/index`
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${encodeURIComponent(urln)}`
        )
      }
    },
    getUserBasic() {
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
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
        }
      )
    },
  },
})
