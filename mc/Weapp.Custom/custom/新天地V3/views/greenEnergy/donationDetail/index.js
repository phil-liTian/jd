const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { setUrl } from '../index/config'
import { getDonationProject, getGreenUserInfo, donateSubmit } from '../../../extra/apis/greenEnergy/greenEnergy'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      donationValue: '1',
      showPopup: false,
      ...setUrl(),
    },
    onLoad() {},
    onShow() {
      this.init()
      this.getGreenUserInfo()
    },
    valueInput(e) {
      const donationValue = Math.max(1, Math.min(+e.detail.value, +this.data.userInfo.UsableIntegral))
      this.setData({
        donationValue: donationValue,
        donationValueWidth: ('' + donationValue).length * 28,
      })
    },
    async init() {
      return await this.getDetail()
    },
    submit() {
      const {
        donationValue,
        userInfo: { UsableIntegral },
        detail: { HasUpperLimit, HasUserUpperLimit },
      } = this.data
      if (HasUpperLimit) {
        common.showToast('活动结束，不再接受捐赠')
        return
      }
      if (HasUserUpperLimit) {
        common.showToast('您本次活动的助力值已达上限，感谢参与')
        return
      }

      if (UsableIntegral < donationValue) {
        common.showToast('没有足够的绿色能量值')
        return
      }
      wx.showLoading({
        mask: true,
      })
      donateSubmit({
        ProjectId: this.options.id,
        Integral: donationValue,
      })
        .then(res => {
          wx.hideLoading()

          if (res.d?.bizCode) {
            this.setData({
              showPopup: true,
            })
            this.getDetail()
            this.getGreenUserInfo()
          } else {
            common.showToast(res.d?.msg)
          }
        })
        .catch(wx.hideLoading)
    },
    getGreenUserInfo() {
      const { donationValue } = this.data
      getGreenUserInfo().then(res => {
        if (res.d.data) {
          const { UsableIntegral } = res.d.data
          const donationValueData = donationValue < UsableIntegral ? donationValue : UsableIntegral
          this.setData({
            donationValue: donationValueData,
            donationValueWidth: ('' + donationValueData).length * 28,
            userInfo: res.d.data,
          })
        }
      })
    },
    async getDetail() {
      return await getDonationProject({ id: this.options.id }).then(res => {
        if (!res.d.data) {
          return
        }
        this.setData({
          detail: res.d.data,
        })
      })
    },
    changeValueHandler(e) {
      const { type } = e.currentTarget.dataset
      const { donationValue } = this.data
      let calcRes = +donationValue + (type === 'plus' ? 1 : -1)
      this.setData({
        donationValue: Math.max(1, calcRes),
        donationValueWidth: ('' + calcRes).length * 28,
      })
    },
    viewMyCertificate(e) {
      this.setData({
        showPopup: false,
      })
      this.gotoPage(e)
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
  }),
)
