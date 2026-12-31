/**
 * 通用用户头像组件
 *
 * 首页用户信息（wbc-home-userinfo）与个人中心共用。
 * 头像 URL 有值时用 mc-image 渲染，无值时回退默认头像图
 * （homeConstants.DEFAULT_AVATAR，未登录/无头像兑底），两者均空时才用 CSS 占位。
 * 会员等级徽标按 cardLevel 从 MEMBER_BADGE_IMAGES 取图，尺寸随头像等比缩放。
 */

import { DEFAULT_AVATAR, MEMBER_BADGE_IMAGES } from '../../config/homeConstants'

Component({
  properties: {
    src: {
      type: String,
      value: '',
    },
    cardLevel: {
      type: Number,
      value: 0,
    },
    size: {
      type: Number,
      value: 134,
    },
    badgeInset: {
      type: Number,
      value: -1,
    },
  },

  data: {
    badge: '',
    badgeSize: 48,
    badgeOffset: -4,
    /* 默认头像（homeConstants.DEFAULT_AVATAR）：src 为空时的兑底图 */
    defaultAvatar: DEFAULT_AVATAR,
  },

  lifetimes: {
    attached () {
      this.calcBadge()
    },
  },

  observers: {
    'cardLevel, size, badgeInset' () {
      this.calcBadge()
    },
  },

  methods: {
    /* 徽标图 = MEMBER_BADGE_IMAGES[cardLevel]；徽标尺寸 = 头像 × 0.34，偏移 = 头像 × -0.03 */
    calcBadge () {
      const s = this.data.size || 140
      const lv = this.data.cardLevel || 0
      this.setData({
        badge: MEMBER_BADGE_IMAGES[lv] || '',
        badgeSize: Math.round(s * 0.34),
        badgeOffset: this.data.badgeInset >= 0 ? this.data.badgeInset : Math.round(s * -0.03),
      })
    },
  },
})
