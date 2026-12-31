import { getUserInfo, getMallCard } from '../../apis/user/index'
import { getMallExtentionConfig } from '../../apis/common'
import { getMallConfig } from '../../apis/home'
import common from '../../../utils/common'
import {getNewMallCardPreDeCondition,getMallCardUpConditionStandard } from '../../apis/user/user'

Component({
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
    },
  },
  data: {
    mallConfig: {},
    userInfo: {},
    cardInfo: {},
    showPanel: false,
    progress: 0,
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
        { noShowLoading: true }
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
        { noShowLoading: true}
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
      getMallCard({}, { noShowLoading: true }).then(res => {
        if (!res.d) {
          return
        }
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)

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
        { noShowLoading: true }
      )
        .then(res => {
          this.dealWidthUserData(res)
        })

      getNewMallCardPreDeCondition().then(res => {
        const { EndTime, ConditionValue, MallCardConditionValue } = res.d.data || {}
        const progress = parseFloat(((MallCardConditionValue / ConditionValue) * 100).toFixed(2))
        this.setData({
          ExpirationDate: EndTime ? common.dateFormat(EndTime || '', 'yyyy-MM-dd') : '永久有效',
          deConsumeAmount: +ConditionValue,
          deCurrentValue: +MallCardConditionValue,
        })
        if (progress) { 
          this.setData({
            progress,
          })
        }
      })
      getMallCardUpConditionStandard().then(res => {
        const { GradeConditionList, NextMemberCardName } = res.d || {}
        const upItem = GradeConditionList?.[0] || {}
        this.setData({
          upItem,
          UpCardTitle: NextMemberCardName,
          CurrentValue: +upItem.CurrentValue,
          UpConsumeAmount: +upItem.ConditionNumberValue,
          progress: parseFloat(((+upItem.CurrentValue / +upItem.ConditionNumberValue) * 100).toFixed(2 )),
        })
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
