import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
const baseBehavior = require('../../../utils/behavior/baseBehavior')
import { getMemberProfileV3 } from '../../apis/user'
import '../../../extra/extraUtils/polyfill'

Component({
  behaviors: [commonBehavior, baseBehavior],
  properties: {
    UnReadNoticeCount: {
      type: Number,
    },
    userInfo: {
      type: Object,
      observer(value) {
        this.setData({
          isLogin: !!value?.Mobile,
        })
        if (this.data.isLogin) {
          this.getUserBonus()
        }
      },
    },
  },
  data: {
    ...(function () {
      const { statusBarHeight, domain, mallId } = getApp().globalData
      return {
        noticelistUrl: `${domain}a/user/${mallId}/Notice/List`,
        pointsList: `${domain}a/custom/${mallId}/HL/PointWaitReview`,
        userInfoUrl: `${domain}a/user/${mallId}/center`,
        statusBarHeight,
      }
    })(),
    subscribeMessageConfig: [
      {
        msgkey: 203,
        template: null,
      },
    ],
  },

  methods: {
    gotoAuth() {
      common.goAuthPage()
    },
    getUserBonus() {
      getMemberProfileV3().then(res => {
        if (!res.d) {
          return
        }
        let { AvailablePoints, TierCode, TierName, FullName } = res.d.MemberProfile
        this.setData({
          cardLevel: TierCode === '000000000' ? 1 : +TierCode.at(-1) + 1,
          bonus: AvailablePoints,
          gotCardLevel: true,
          userName: FullName,
          TierName,
        })
      }).catch(() => {
        this.setData({
          gotCardLevel: true,
        })
      })
    },
  },
})
