const common = require('../../../utils/common.js')
import { getUserInfoUpCondition } from '../../apis/vip'
Component({
  behaviors: [],
  properties: {
    upgradeAlert: {
      type: Boolean,
      value: false,
      observer(v) {
        if (v && common.isLogin()) {
          this.getUserInfoUpCondition()
        }
      },
    },
  },
  data: {
    icons: [],
    showAlert: false, // 上次弹窗时间是否超过一个月
    userInfo: null,
  },
  lifetimes: {
    created() {
      // this.getUserInfoUpCondition()
    },
    attached() {},
    moved() {},
    detached() {},
  },

  methods: {
    greaterOneMounth(cardTypeID) {
      const upgradeInfo = JSON.parse(wx.getStorageSync('upgradeInfo') || '{}')
      // 初次弹窗，直接弹
      if (!upgradeInfo.preTime) return true
      // 存在弹窗记录，判断是否一个月之内弹过或者不是同一个卡片等级
      const now = Date.parse(new Date()),
        mounthTime = 86400000 * 30
      return now - parseInt(upgradeInfo.preTime) > mounthTime || cardTypeID !== upgradeInfo.cardTypeID
    },
    showAlert() {
      this.setData({
        showAlert: true,
      })
    },
    closesAlert() {
      this.setData({
        showAlert: false,
      })
    },
    gotoVipPrivilege() {
      const { domain, mallId } = getApp().globalData
      let url = `${domain}a/custom/${mallId}/njjywy/vipPrivilege?cardId=${this.data.userInfo.cardTypeID}`
      common.goRoutePage(url)
    },
    // 获取用户会员信息
    async getUserInfoUpCondition() {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      const res = await getUserInfoUpCondition(postData)
      if (res.d) {
        const showAlert = this.greaterOneMounth(res.d.cardTypeID)
        // 是否符合弹出条件
        if (showAlert) {
          let icons = []
          res.d.cardImg = common.formatImgUrl(res.d.cardPhoto)
          res.d.avatar = common.formatImgUrl(res.d.avatar)
          if (Array.isArray(res.d.memberRight)) {
            res.d.memberRight.forEach(icon => {
              icon.upDiagram = common.formatImgUrl(icon.upDiagram, 80, 80, 1, 80, '_raw')
              icons.push(icon)
            })
          }
          // 弹出升级框同事存储弹出框时间等级信息
          this.setData({
            userInfo: res?.d,
            icons: icons.length > 4 ? icons.slice(0, 4) : icons, // 大于4个特权截取4个显示
            showAlert: true,
          })
          const upgradeInfo = {
            cardTypeID: res?.d?.cardTypeID,
            preTime: Date.parse(new Date()),
          }
          wx.setStorage({
            data: JSON.stringify(upgradeInfo),
            key: 'upgradeInfo',
          })
          this.triggerEvent('getStatus', true)
        }
      }
    },
  },
})
