const util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    data: {
      headTitle: '',
      parkIndexLogo: '',
      parkIndexLogoHref: '',
      pid: 0,
      list: [
        {
          title: '直接缴费',
          url: `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}?mode=peace`,
        },
        {
          title: '会员优惠缴费',
          url: `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}`,
        },
      ],
      isLogin: false,
    },
    onLoad() {
      this.setData({
        isLogin: !!common.getAuthToken(),
      })
      this.getIndexList()
    },
    getIndexList() {
      common.invokeAPI(
        util.apiPrefix('/Park/IndexList'),
        {
          mallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m == 1 && res.d) {
              let result = res.d
              this.setData({
                pid: result[0].ID,
                headTitle: util.toNullTrim(result[0].MallName),
              })
              wx.setNavigationBarTitle({
                title: util.toNullTrim(result[0].MallName),
              })
              this.switchPark()
            }
          },
        }
      )
    },
    switchPark() {
      const openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || ''
      common.invokeAPI(
        util.apiPrefix('/Park/SwitchPark'),
        {
          MallID: getApp().globalData.mallId,
          PID: this.data.pid,
          UID: this.data.isLogin ? common.getUid() : 0,
          OpenID: openid,
          UUID: common.getLigthUID(),
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              const result = res.d
              this.setData({
                parkIndexLogo:
                  result.ParkIndexLogo != ''
                    ? common.formatImgUrl(result.ParkIndexLogo, 750, 420, 3, 80, '_raw')
                    : 'https://i1.mallcoo.cn/mc/6673o81f-4c1e-4023-8020-c2ba584fd4d4_800x1_3_0_0.png',
                parkIndexLogoHref: result.ParkIndexLogoHref || '',
              })
            }
          },
        }
      )
    },
  })
)
