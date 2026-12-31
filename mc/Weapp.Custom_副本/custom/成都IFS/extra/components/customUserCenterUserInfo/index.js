import { getUserInfo, getMallCard } from '../../apis/user/index'
import { getMallExtentionConfig } from '../../apis/common'
import { getMallConfig } from '../../apis/home'
import common from '../../../utils/common'
Component({
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
      observer: 'getData',
    },
  },
  data: {
    mallConfig: {},
    userInfo: {},
    cardInfo: {},
    showPanel: false,
  },
  pageLifetimes: {
    show () {
      if (this.properties.userLogged) {
        this.getData()
      }
    },
  },
  ready () {
    const { domain, mallId, jifen } = getApp().globalData
    this.setData({
      jifen,
      raidersUrl: `${domain}a/user/${mallId}/right/raiders`,
      pointListUrl: `${domain}a/user/${mallId}/point/list`,
      settingUrl: `${domain}a/user/${mallId}/info`,
      customSettingUrl: `${domain}a/custom/${mallId}/csifs/setting`,
    })
    this.getRaidersUrl()
    this.getMallConfig()
  },
  methods: {
    getMallConfig () {
      const { mallId } = getApp().globalData
      getMallConfig(
        {
          ID: mallId,
        },
        { isShowLoading: false }
      ).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          mallConfig: res.d,
        })
      })
    },
    getRaidersUrl () {
      getMallExtentionConfig(
        {
          ConfigKey: 'IFSUserRaidersButtonUrl',
        },
        { isShowLoading: false }
      ).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          raidersUrl: res.d.ConfigValue,
        })
      })
    },
    getData () {
      this.getUserInfo()
      this.getMallCard()
    },
    getMallCard () {
      getMallCard({}, { isShowLoading: false }).then(res => {
        if (!res.d) {
          return
        }

        const { mallId, domain } = getApp().globalData

        this.setData({
          cardInfo: {
            ...res.d,
            barCodeUrl: `${domain}a/home/${mallId}/service/CreateBarCode?code=${res.d.BarCode}&w=534&h=112`,
            qrCodeUrl: `${domain}a/home/${mallId}/service/CreateQrCode?code=${res.d.QrCode}&w=458&h=458`,
          },
        })
      })
    },
    getUserInfo () {
      const { mallId } = getApp().globalData

      getUserInfo(
        {
          mid: mallId,
        },
        { isShowLoading: false }
      )
        .then(res => {
          this.dealWidthUserData(res)
        })
        .catch(res => {
          this.dealWidthUserData(res)
        })
    },
    dealWidthUserData (res) {
      if (res.d) {
        const { d } = res
        d.CardNo = d?.CardNo?.replace(/\d{4}/g, str => {
          return `${str} `
        })
        this.setData({
          userInfo: {
            ...d,
            ProgressRate: (d.ConsumeAmount / d.UpConsumeAmount) * 100,
            ExpirationDate: d.CardLevel === 1 ? '永久有效' : d.ExpirationDate,
          },
        })
      }
    },
    refreshData () {
      this.getData()
    },
    gotoLogin () {
      const { domain, mallId } = getApp().globalData
      let url = `${domain}a/user/${mallId}/center`
      common.goAuthPage(url)
    },
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      if (!url) {
        return
      }
      common.goRoutePage(url)
    },
    closePanel () {
      this.setData({
        showPanel: false,
      })
    },
    openPanel () {
      this.setData({
        showPanel: true,
      })
      this.getMallCard()
    },
  },
})
