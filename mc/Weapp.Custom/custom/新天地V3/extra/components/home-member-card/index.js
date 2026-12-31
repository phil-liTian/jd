import commonBehavior from '../commonBehavior'
import { getHomeConfig } from '../../apis/config'
import { getMallCard, getMyCouponCount } from '../../apis/user/index'
import { getMemberTags } from '../../apis/memberTag'
import { getUserAndMallCard } from '../../apis/common'
import { getGreenUserInfo } from '../../apis/greenEnergy/greenEnergy'
import { goRoutePage } from '../../../utils/route/route.js'
import { getPageUrl } from '../../extraUtils/extraUtils'

const common = require('../../../utils/common.js')

// 默认卡片背景图（外层）
const BG_IMG = 'https://i1.mallcoo.cn/sp_mall/82b7z5eb-d823-4ebc-bcaa-2dba7d602923.png'
// 默认头像框图
const AVATAR_FRAME_IMG = 'https://i1.mallcoo.cn/sp_mall/85behe6e-896a-45f2-b1cb-e33ca597b505.png'

// 各卡级默认配色（未在配置中心配置时使用，来自设计稿）
const DEFAULT_CARD_THEMES = {
  '1': { // 银卡
    bgImg:            'https://i1.mallcoo.cn/sp_mall/82b7z5eb-d823-4ebc-bcaa-2dba7d602923.png',
    textColor:        'rgb(0,0,0)',
    textGradient:     '',
    moreBtnImg:       'https://i1.mallcoo.cn/sp_mall/8eb4rc79-2bec-4766-9e40-a4c6c50e585b.png',
  },
  '2': { // 金卡
    bgImg:            'https://i1.mallcoo.cn/sp_mall/83b0zcdc-ce7f-4302-92ab-388743984b3d.png',
    textColor:        'rgb(99,59,27)',
    textGradient:     '',
    moreBtnImg:       'https://i1.mallcoo.cn/sp_mall/89bbr510-ee69-4a98-b443-9904b83fa949.png',
  },
  '3': { // 白金卡
    bgImg:            'https://i1.mallcoo.cn/sp_mall/85bbzda7-174e-4dc5-a1ab-4e85cf6d7b1b.png',
    textColor:        '#8B634A',
    textGradient:     '',
    moreBtnImg:       'https://i1.mallcoo.cn/sp_mall/8fber5c4-f426-4454-9cf5-3a8ccced9d2f.png',
  },
  '4': { // 黑金卡
    bgImg:            'https://i1.mallcoo.cn/sp_mall/87ea59bd-e28a-4177-a5de-7765ba975d59.png',
    textColor:        '',
    textGradient:     'linear-gradient(137deg, rgba(111, 66, 8, 1) 0%, rgba(253, 243, 224, 1) 80.77%, rgba(175, 127, 69, 1) 100%);',
    moreBtnImg:       'https://i1.mallcoo.cn/sp_mall/86bcr45b-00f0-4a73-945b-0b2ee7daecda.png',
  },
}


// 千分位格式化（纯字符串实现，兼容所有机型；与 common.wxs toThousands 算法一致）
const toThousands = val => {
  const num = Number(val)
  if (isNaN(num)) return val === null || val === undefined ? '0' : String(val)
  if (num === 0) return '0'
  let sym = ''
  let n = num
  if (n < 0) { sym = '-'; n = 0 - n }
  let info = n.toFixed(0).toString().split('.')
  n = info[0]
  let result = ''
  while (n.length > 3) {
    result = ',' + n.slice(-3) + result
    n = n.slice(0, n.length - 3)
  }
  if (n) { result = n + result }
  info[0] = result
  return sym + info.join('.')
}

// 从 MallCard/Get 返回中取卡级数值（CardLevel: 1=银卡/2=金卡/3=白金卡/4=黑金卡）
const pickCardLevelNum = d => {
  if (!d) return 0
  const n = Number(d.CardLevel)
  return isNaN(n) ? 0 : n
}
// 从 MallCard/Get 返回中取卡级名称（CardTitle 是明确的卡级名称字段）
const pickCardLevel = d => {
  if (!d) return ''
  return d.CardTitle || d.GradeName || d.CardLevelName || d.LevelName || ''
}

Component({
  behaviors: [commonBehavior],
  properties: {
    tabType: { type: String, value: 'social' },
  },
  data: {
    bgImg: BG_IMG,
    bgColor: '',
    textColor: '',
    textGradient: '',
    moreBtnImg: '',
    avatarFrameImg: AVATAR_FRAME_IMG,
    cardLevelNum: 0,
    isLogin: false,
    userInfo: {
      name: '',
      cardLevel: '',
      cardTitle: '',
      avatar: '',
      points: '0',
      greenHeart: '0',
      coupon: '0',
      tags: [],
    },
  },
  observers: {
    // 卡级数值变化时根据配置刷新背景
    'cardLevelNum' () {
      this._applyCardBg()
    },
  },
  lifetimes: {
    attached () {
      this._buildPageUrls()
      this._loadUserInfo()
    },
  },
  methods: {
    // 点击"立即转换"：跳转到积分转换页面
    onConvertTap () {
      const { convertUrl } = this._pageUrls
      if (convertUrl) goRoutePage(convertUrl, 'navigateTo')
    },

    // 点击"探索更多权益"：跳转到会员权益中心
    // 点击"探索更多权益"：跳转到会员权益中心
    onMoreBtnTap () {
      const { moreUrl } = this._pageUrls
      if (moreUrl) goRoutePage(moreUrl, 'navigateTo')
    },

    // 点击头像 / 会员信息行：跳转到个人中心
    onUserTap () {
      // 未登录时跳转登录页
      if (!this.data.isLogin) {
        if (common.gotoLogin) common.gotoLogin()
        else if (common.goLogin) common.goLogin()
        else if (common.goAuthPage) common.goAuthPage()
        return
      }
      const { userCenterUrl } = this._pageUrls
      if (userCenterUrl) goRoutePage(userCenterUrl, 'navigateTo')
    },

    // 点击积分：跳积分列表
    onPointsTap () {
      const { pointsUrl } = this._pageUrls
      if (pointsUrl) goRoutePage(pointsUrl, 'navigateTo')
    },

    // 点击绿心：跳绿心明细
    onGreenHeartTap () {
      const { greenUrl } = this._pageUrls
      if (greenUrl) goRoutePage(greenUrl, 'navigateTo')
    },

    // 点击优惠券：跳我的优惠券
    onCouponTap () {
      const { couponUrl } = this._pageUrls
      if (couponUrl) goRoutePage(couponUrl, 'navigateTo')
    },

    // 统一按规范拼装所有跳转 URL（不在调用处硬编码 domain / mallId）
    _buildPageUrls () {
      this._pageUrls = getPageUrl([
        { name: 'more',       pre: 'custom', next: 'memberRights/center' },
        { name: 'userCenter', pre: 'user',   next: 'center' },
        { name: 'points',     pre: 'user',   next: 'point/list' },
        { name: 'green',      pre: 'custom', next: 'greenEnergy/valueDetail' },
        { name: 'coupon',     pre: 'coupon', next: 'mycoupon/index' },
        { name: 'convert',    pre: 'custom', next: 'pointsExchange/index' },
      ])
    },

    // 拉取真实会员数据（各接口独立请求，互不阻塞）
    _loadUserInfo () {
      if (!common.isLogin || !common.isLogin()) {
        // 未登录：显示卡级1（银卡）样式，标记未登录状态
        this.setData({ isLogin: false, cardLevelNum: 1 })
        return
      }
      this.setData({ isLogin: true })

      const uid = common.getUid && common.getUid()
      // getUserAndMallCard 和 getMallCard 必须单独请求处理，否则并行会导致异常
      this._loadUserAndMallCard()
      this._loadMallCard()
      this._loadGreenInfo()
      this._loadCouponCount(uid)
      this._loadMemberTags()
    },

    // getUserAndMallCard → 昵称 + 头像（头像口径与个人中心 userInfo 一致，以本接口 Avatar
    // 为准；getMallCard 不再覆盖头像，绿心接口 Avatar 仅作兜底）
    _loadUserAndMallCard () {
      getUserAndMallCard()
        .catch(() => null)
        .then(userCardRes => {
          const userCard = (userCardRes && userCardRes.d) || {}
          const updates = {}
          const name = userCard.NickName || ''
          if (name) updates['userInfo.name'] = name
          const avatar = userCard.Avatar || ''
          if (avatar) updates['userInfo.avatar'] = avatar
          if (Object.keys(updates).length) this.setData(updates)
        })
    },

    // getMallCard → 卡级/卡标题/积分/cardLevelNum（头像由 getUserAndMallCard 提供）
    _loadMallCard () {
      getMallCard()
        .catch(() => null)
        .then(mallCardRes => {
          if(mallCardRes.m !== 1) {
            this.setData({
              noCard: true,
            })
            return 
          }
          const card = (mallCardRes && mallCardRes.d) || {}
          const cardLevelNum = pickCardLevelNum(card)

          // 头像不在此取（与 userInfo 一致，由 getUserAndMallCard 提供、绿心兜底）
          this.setData({
            'userInfo.cardLevel': pickCardLevel(card),
            'userInfo.cardTitle': card.CardTitle || '',
            'userInfo.points': toThousands(card.Bonus || 0),
            cardLevelNum,
          })
          // 通知父页面卡级，cardLevelNum 为数值（1=银/2=金/3=白金/4=黑金）
          this.triggerEvent('cardlevelchange', { cardLevel: this.data.userInfo.cardLevel, cardLevelNum })
        })
    },

    // getGreenUserInfo → 绿心积分（兜底 avatar/name）
    _loadGreenInfo () {
      getGreenUserInfo()
        .catch(() => null)
        .then(greenRes => {
          const green = (greenRes && greenRes.d && greenRes.d.data) || {}
          const updates = {
            'userInfo.greenHeart': toThousands(green.UsableIntegral || 0),
          }
          // 头像兜底
          if (green.Avatar && !this.data.userInfo.avatar) {
            updates['userInfo.avatar'] = green.Avatar
          }
          // 昵称兜底
          if (green.NickName && !this.data.userInfo.name) {
            updates['userInfo.name'] = green.NickName
          }
          this.setData(updates)
        })
    },

    // getMyCouponCount → 优惠券数量
    _loadCouponCount (uid) {
      getMyCouponCount({ UID: uid })
        .catch(() => null)
        .then(couponRes => {
          const couponCount = couponRes && couponRes.d !== null && couponRes.d !== undefined ? couponRes.d : 0
          this.setData({ 'userInfo.coupon': toThousands(couponCount || 0) })
        })
    },

    // getMemberTags → 会员标签数组（与 userInfo/userInfoV2 的机构标签共用同一数据源）
    _loadMemberTags () {
      getMemberTags()
        .catch(() => null)
        .then(res => {
          if (!res) return
          this.setData({ 'userInfo.tags': Array.isArray(res.tags) ? res.tags : [] })
        })
    },

    // 根据卡级数值从配置中心读取配置，未命中时回退设计稿默认配色
    _applyCardBg () {
      const cardLevelNum = this.data.cardLevelNum
      if (!cardLevelNum) {
        return
      }

      getHomeConfig()
        .then(cfg => {
          const list = (cfg && cfg.memberCardBgMap) || []
          // 配置中心每项 { cardLevel, bgImg, bgGradient, textColor, moreBtnImg, bgColor, textGradient }
          // 按数值 cardLevel 匹配
          const bg = Array.isArray(list)
            ? list.find(item => String(item.cardLevel) === String(cardLevelNum))
            : list[0]

          // 有配置时用配置，否则兜底设计稿默认主题
          const theme = DEFAULT_CARD_THEMES[String(cardLevelNum)] || {}
          const patch = {}

          // 背景图：配置 bgImg 优先，否则用 bgColor
          if (bg && bg.bgImg) {
            patch.bgImg = common.formatImgUrl(bg.bgImg, null, null, null, null, '_raw')
            patch.bgColor = ''
          } else if (bg && bg.bgGradient) {
            patch.bgImg = ''
            patch.bgColor = bg.bgGradient
          } else if (theme.bgImg) {
            patch.bgImg = common.formatImgUrl(theme.bgImg, null, null, null, null, '_raw')
            patch.bgColor = ''
          } else {
            patch.bgImg = ''
            patch.bgColor = (bg && bg.bgColor) || theme.bgColor || ''
          }

          // 文字：渐变 > 纯色 > 默认纯色
          patch.textGradient = (bg && bg.textGradient) || theme.textGradient || ''
          patch.textColor    = (bg && bg.textColor)    || theme.textColor    || ''

          // 按钮图片：配置优先，无配置用默认
          patch.moreBtnImg = (bg && bg.moreBtnImg) ? common.formatImgUrl(bg.moreBtnImg, null, null, null, null, '_raw') : (theme.moreBtnImg || '')

          this.setData(patch)
        })
        .catch(() => {
          // 失败时也应用设计稿默认主题
          const theme = DEFAULT_CARD_THEMES[String(cardLevelNum)]
          if (theme) {
            const fallbackPatch = {
              bgImg: theme.bgImg ? common.formatImgUrl(theme.bgImg, null, null, null, null, '_raw') : '',
              bgColor: theme.bgImg ? '' : (theme.bgColor || ''),
              textGradient: theme.textGradient || '',
              textColor: theme.textColor || '',
              moreBtnImg: theme.moreBtnImg || '',
              avatarFrameImg: AVATAR_FRAME_IMG,
            }
            this.setData(fallbackPatch)
          }
        })
    },
  },
})