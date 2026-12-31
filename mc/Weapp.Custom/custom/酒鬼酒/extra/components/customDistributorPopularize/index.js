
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
    isShow: false,
    btmArr: [],
    homeURL: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index`,
    withDrawURL: `${getApp().globalData.domain}a/withdraw/${getApp().globalData.mallId}/withdraw/index`,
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
    handleGotoPage(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    getUserBasic() {
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              if (res.d.data.type === 2 || (res.d.data.type === 7 && res.d.data.secType === 2)) {
                this.setData({
                  isShow: true,
                  applyURL: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/index/index`,
                })
                this.getorInfo()

              }
            }
          },
        }
      )
    },
    getorInfo() {
      let url = `${getApp().globalData.domain}api/distribution/wallet/summary`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              const result = res.d.data
              this.setData({
                btmArr: [{
                  tit: '累计收入（元）',
                  sub: parseFloat(result.totalAmt).toFixed(2),
                  url: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/mywallet/index`,
                }, {
                  tit: '待结算收入（元）',
                  sub: parseFloat(result.awaitingAmt).toFixed(2),
                  url: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/mywallet/index`,
                }, {
                  tit: '今日收入（元）',
                  sub: parseFloat(result.todayAmt).toFixed(2),
                  url: '',
                }],

              })

            }
          },
        }
      )
    },
  },
})
