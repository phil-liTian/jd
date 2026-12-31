import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getMemberCardConfigsAndPrivilegeStyle, getCardList } from '../../apis/user'
import { getUserAndMallCard } from '../../apis/common'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer(value) {
        if (!value) {
          return
        }
        const isLogin = common.isLogin()
        this.setData({
          isLogin: common.isLogin(),
        })
        if (isLogin) {
          this.getUserAndMallCard()
          this.getMemberCardConfigsAndPrivilegeStyle()
        }
        this.getCardList()
      },
    },
  },
  data: { gradeConditionList: [], firstCard: {} },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      quanUrl: `${domain}a/coupon/${mallId}`,
    })
  },
  methods: {
    gotoOBC() {
      const { domain, mallId } = getApp().globalData
      const pageUrl = `${domain}a/user/${mallId}/center`
      const url = `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(pageUrl)}`
      common.goRoutePage(url, 'reLaunch')
    },

    gotoUserInfo() {
      const { homePageUrl } = getApp().globalData
      if (common.isLogin()) {
        common.goRoutePage(this.properties.urlJson.userinfoUrl + '?redirectUrl=' + encodeURIComponent(homePageUrl))
      } else {
        common.goAuthPage(homePageUrl)
      }
    },
    getCardList() {
      getCardList().then(res => {
        if (res.d) {
          const firstCard = res.d?.find(n => n.CardLevel === 1) || {}
          this.setData({
            cardImage: firstCard.Photo,
            firstCard,
          })
        }
      })
    },
    getMemberCardConfigsAndPrivilegeStyle() {
      getMemberCardConfigsAndPrivilegeStyle().then(res => {
        if (res.d.data) {
          this.setData({
            gradeConditionList:
              res.d.data?.GradeConditionList?.map(n => {
                if (n.ConditionTitle?.includes('今日')) {
                  n.ConditionTitle = '今日内再消费'
                }
                if (n.ConditionTitle?.includes('最近一年')) {
                  n.ConditionTitle = '当年内再消费'
                }

                return {
                  value: n.ConditionValue?.replace(/[^\d/.]/g, ''),
                  ...n,
                }
              }) || [],
          })
        }
      })
    },
    getUserAndMallCard() {
      getUserAndMallCard().then(res => {
        if (!res.d) {
          return
        }
        const d = res.d || {}
        this.setData({
          userInfo: {
            ...d,
            Bonus: String(d.Bonus),
          },
        })
      })
    },
  },
})
