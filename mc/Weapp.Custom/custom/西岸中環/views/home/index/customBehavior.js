import commonBehavior from '../../../extra/components/commonBehavior'
import common from '../../../utils/common'
module.exports = Behavior({
  commonBehavior: [commonBehavior],
  data: {
    showPage: false,
  },
  methods: {
    gotoPage (e) {
      const { url, type,routeType,routetype } = e.currentTarget.dataset
      if (url) {
        const queryObj = common.queryStringToObj(url.split('?')?.[1]) || {}
        if(queryObj.callPhone) {
          wx.makePhoneCall({
            phoneNumber:queryObj.callPhone,
          })
          return
        }
        common.goRoutePage(url, type || routetype || routeType || 'navigateTo', false, this.needAuth)
      }
    },
    autologinCallback () {
      if (this.data.needRenderLoginTemps && common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      this.setData({
        isLogin: common.isLogin(),
        hasGetLoginStatus: true,
      })
    },
    hideLoading () {
      this.setData({
        showPage: true,
      })
    },
    pageRefresh () {
      this.onPullDownRefresh(true)
    },
  },
})
