import commonBehavior from '../../commonBehavior'
import homeRefreshBehavior from '../homeRefreshBehavior'
import { getUserIdentity, refreshUserIdentity } from '../../../apis/userIdentity'
import {
  GREETINGS,
  ROUTES,
  USERINFO_ICONS
} from '../../../config/homeConstants'
import { getUserAndMallCard } from '../../../apis/user'

const common = require('../../../../utils/common.js')

Component({
  behaviors: [commonBehavior, homeRefreshBehavior],

  properties: {
    /* 登录完成后的返回地址。默认空 = 回首页（首页行为不变）；
     * 个人中心复用本组件时传自己的路径，否则登录完会被带回首页。 */
    backUrl: { type: String, value: '' },
    /* 深色背景模式：个人中心会员信息区铺卡级底色，文字/分割线切白 */
    dark: { type: Boolean, value: false },
    /* 是否显示昵称旁的会员码 icon（个人中心/首页开启；与问候语/昵称同属一块点击区域，点击弹出会员码弹窗） */
    showQrcode: { type: Boolean, value: false },
  },

  data: {
    greeting: '',
    isLogin: false,
    nickName: '',
    avatar: '',
    bonus: '',
    cardNo: '',
    cardLevel: 0,
    allCertified: false,
    identityTags: [],
    pointUrl: ROUTES.pointDetail,
    certUrl: ROUTES.certification,
    userInfoUrl: ROUTES.userInfo,
    centerUrl: ROUTES.center,
    pointIcon: USERINFO_ICONS.points,
    arrowIcon: USERINFO_ICONS.arrow,
    qrCodeIcon: USERINFO_ICONS.qrcodeHome,
  },

  /* 深色模式换反色白版 icon（积分/箭头）；会员码 icon 个人中心用白底成图版 */
  observers: {
    dark (v) {
      this.setData({
        pointIcon: v ? USERINFO_ICONS.pointsDark : USERINFO_ICONS.points,
        arrowIcon: v ? USERINFO_ICONS.arrowDark : USERINFO_ICONS.arrow,
        qrCodeIcon: v ? USERINFO_ICONS.qrcode : USERINFO_ICONS.qrcodeHome,
      })
    },
  },

  lifetimes: {
    attached () {
      this.setData({ greeting: this.pickGreeting() })
      this.load()
    },
  },

  /* 从子页面返回时身份可能已变（刚登录 / 刚完成认证），重新拉一次。
   * refreshUserIdentity 保证同一 tick 内多个组件只触发一次请求。 */
  pageLifetimes: {
    show () {
      this.load(refreshUserIdentity())
    },
  },

  methods: {
    load (identityPromise) {
      return (identityPromise || getUserIdentity())
        .then(identity => {
          if (!identity.isLogin) {
            this.setData({ isLogin: false, identityTags: [] })
            return null
          }
          const tags = this.buildTags(identity)
          this.setData({
            isLogin: true,
            identityTags: tags,
            allCertified: tags.every(t => t.active),
          })
          return this.loadUserCard()
        })
        .catch(() => {})
    },

    loadUserCard () {
      return getUserAndMallCard()
        .then(res => {
          const d = res && res.d
          if (!d) return
          const cardLevel = Number(d.CardLevel)
          this.setData({
            nickName: d.NickName || '',
            avatar: d.Avatar || '',
            bonus: this.formatBonus(d.Bonus),
            cardNo: d.CardNo || '',
            cardLevel,
          })
        })
        .catch(() => {})
    },

    buildTags (identity) {
      return [
        {
          text: '公寓',
          active: !!identity.hasApartment,
          icon: USERINFO_ICONS.tagApartment,
        },
        {
          text: '办公',
          active: !!identity.hasOffice,
          icon: USERINFO_ICONS.tagOffice,
        },
      ]
    },

    /* 积分千分位，设计稿样例「1,680」，用公共方法 numSeparateFormat */
    formatBonus (v) {
      const n = Number(v)
      if (!Number.isFinite(n)) return ''
      return common.numSeparateFormat(n)
    },

    pickGreeting () {
      const h = new Date().getHours()
      const hit = GREETINGS.find(g => h >= g.from && h <= g.to)
      return hit ? hit.text : ''
    },

    onLoginTap () {
      // 登录完成后原路返回，页面 onShow 会调 refresh 刷新身份
      common.goAuthPage(this.data.backUrl || getApp().globalData.homePageUrl)
    },

    /* 文字区域（问候语 + 昵称 + 会员码 icon）整体为同一可点击区域：
     * showQrcode 时向父组件抛 qrcode 事件弹出会员码弹窗，否则跳个人中心 */
    onTextTap (e) {
      if (this.data.showQrcode) {
        this.triggerEvent('qrcode')
      } else {
        this.gotoPage(e)
      }
    },
  },
})
