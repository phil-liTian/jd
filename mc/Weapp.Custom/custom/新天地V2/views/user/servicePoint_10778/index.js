/**
 * @describe: 岭南新天地客服积分
 * @user: holmes
 * @date: 2026/11/23 11:01:56
 */
import master from '../../../utils/app/master.js'
import common from '../../../utils/common.js'

Page(master.build({
  data: {
    guideUrl: '',
    userdef: '',
    userInfo: {},
  },

  onLoad () {
    this.loadContactInfo()
    this.loadGuideUrl()
  },

  loadContactInfo () {
    const { mallId, domain } = getApp().globalData
    const requestData = { MallID: mallId }

    common.invokeAPI(`${domain}api/user/user/GetMallCardInfo`, requestData, {
      successCallback: ({ d }) => {
        if (!d) return
        this.setData({ userdef: `${mallId}-${d.UID}` })
      },
      errorCallback: () => {
        console.log('GetMallCardInfo----获取用户信息失败')
      },
      tokenInvalid: () => {
        console.log('GetMallCardInfo----tokenInvalid获取用户信息失败')
      },
    })

    common.invokeAPI(`${domain}api/custom/xtd/GetHeaderComponentUser`, requestData, {
      successCallback: ({ d }) => {
        if (!d) return
        this.setData({
          userInfo: {
            ...d,
            Avatar: common.formatImgUrl(d.Avatar, 164, 164, 1, 100, '_raw'),
          },
        })
      },
      errorCallback: ({ e, errMsg }) => {
        wx.showToast({ icon: 'none', duration: 2000, title: e || errMsg })
      },
    })
  },

  loadGuideUrl () {
    const { mallId, domain } = getApp().globalData
    common.invokeAPI(`${domain}api/user/user/GetConsumeConfig`, { MallID: mallId }, {
      successCallback: ({ d }) => {
        if (!d) return
        const { ConsumeCenterDesc: desc, ConsumeCenterDescURL: url } = d
        let guideUrl = `${domain}a/user/${mallId}/SelfintegralGuide`

        if (desc) {
          const start = desc.indexOf('{')
          const end = desc.lastIndexOf('}')
          const label = start >= 0 && end > start ? desc.slice(start + 1, end).replace(/[{}]/g, '') : ''
          guideUrl = url && label ? url : ''
        }

        this.setData({ guideUrl })
      },
    })
  },
}))
