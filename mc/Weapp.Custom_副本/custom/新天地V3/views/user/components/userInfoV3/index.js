import commonBehavior from '../../../../extra/components/commonBehavior'
import {  getMallCard, getMyCouponCount, getMallCardUpConditionV2, getUserExpiredBonus } from '../../../../extra/apis/user/index'
import { getMemberTags } from '../../../../extra/apis/memberTag'
import { getUserAndMallCard  } from '../../../../extra/apis/common'
import { getGreenUserInfo } from '../../../../extra/apis/greenEnergy/greenEnergy'
import { goRoutePage } from '../../../../utils/route/route.js'
import { getPageUrl } from '../../../../extra/extraUtils/extraUtils'

const common = require('../../../../utils/common.js')

// 顶部背景图（设计稿）
const BG_UNLOGIN = 'https://i1.mallcoo.cn/sp_mall/8fb1r896-4ad6-44d2-b2b5-1b17e9010cab.png' // 未登录
const BG_LOGINED = 'https://i1.mallcoo.cn/sp_mall/86b1rf9d-d043-40cc-b569-64e48b296dd8.png' // 已登录·无底图
const BG_MAP_L1 = 'https://i1.mallcoo.cn/sp_mall/85e3y7c3-90f9-4c42-8543-403148ee1820.png' // 已登录·卡级1银卡
const BG_MAP = 'https://i1.mallcoo.cn/sp_mall/80eb54db-1551-4d22-a727-80b3bc97a457.png' // 已登录·卡级2带底图
const BG_MAP_L3 = 'https://i1.mallcoo.cn/sp_mall/83e1xec1-d40c-41b1-b31c-08367919b341.png' // 已登录·卡级3白金卡
const BG_MAP_L4 = 'https://i1.mallcoo.cn/sp_mall/8eebx91f-be63-43db-a5d6-74e715d7f8a1.png' // 已登录·卡级4黑金卡

// 底部装饰图（按卡级区分）
const BOTTOM_IMG_L1 = 'https://i1.mallcoo.cn/sp_mall/8becyc47-bb06-4837-887e-e397864a93f6_716x201_null_1_100.png' // 卡级1·银卡
const BOTTOM_IMG_L2 = 'https://i1.mallcoo.cn/sp_mall/83ec683d-6b1d-4686-9459-da5e6ccf5d2f_716x201_null_1_100.png' // 卡级2（默认）
const BOTTOM_IMG_L3 = 'https://i1.mallcoo.cn/sp_mall/87e9xae4-e422-46a0-bb4c-7319f80b3ae6_716x201_null_1_100.png' // 卡级3·白金卡
const BOTTOM_IMG_L4 = 'https://i1.mallcoo.cn/sp_mall/86eaxa7d-147e-49fe-aad8-e316535590dd_716x201_null_1_100.png' // 卡级4·黑金卡

// 图标（按卡级区分）
const ICON_SETTING = {
  default: 'https://i1.mallcoo.cn/sp_mall/81ee0720-620e-4cac-b754-7c9defd36d9d.png',
  1: 'https://i1.mallcoo.cn/sp_mall/89e6y694-c3b2-454e-9d38-01eefee294c8.png', // 银卡
  3: 'https://i1.mallcoo.cn/sp_mall/84eayc03-fb81-4eac-91ee-e0b8316f78bc.png', // 白金
  4: 'https://i1.mallcoo.cn/sp_mall/8ee0ybd0-48f1-4cce-94ee-8f505da3266d.png', // 黑金
}
const ICON_ID = {
  default: 'https://i1.mallcoo.cn/sp_mall/82dd8773-83bd-4852-85cf-2ac64f1017ef.png',
  1: 'https://i1.mallcoo.cn/sp_mall/86e3y193-37a8-48a6-9afc-6de9aab5e828.png', // 银卡
  3: 'https://i1.mallcoo.cn/sp_mall/88eey454-f06d-4785-855f-dc236ca0c477.png', // 白金
  4: 'https://i1.mallcoo.cn/sp_mall/86e6ycb8-0243-41a8-990c-d830cf2a521f.png', // 黑金
}
const ICON_UPGRADE_ARROW = {
  default: 'https://i1.mallcoo.cn/sp_mall/84e30709-f0b0-437e-9514-a67d48b35883.png',
  1: 'https://i1.mallcoo.cn/sp_mall/8ceby05f-f4fa-4a24-9294-a4dec6b1c64b.png', // 银卡
  3: 'https://i1.mallcoo.cn/sp_mall/84e7yf49-9c14-4e69-8f82-05a2a613d449.png', // 白金
  4: 'https://i1.mallcoo.cn/sp_mall/84e30709-f0b0-437e-9514-a67d48b35883.png', // 黑金（同默认）
}

// 积分/绿心/优惠券旁的小箭头（按卡级区分）
const ICON_STAT_ARROW = {
  default: 'https://i1.mallcoo.cn/sp_mall/83e7y831-50ff-40c0-b6fd-881efa3d7cfd.png', // L2 默认
  1: 'https://i1.mallcoo.cn/sp_mall/86e4yd6c-314c-45e3-8e28-c00f01b4c433.png', // 银卡
  3: 'https://i1.mallcoo.cn/sp_mall/80e3yf04-ed0f-4193-a28a-6120160ef606.png', // 白金
  4: 'https://i1.mallcoo.cn/sp_mall/87e5ye71-ac29-4911-a569-6134fe99d933.png', // 黑金
}

// 按卡级取图标 URL
const getIconByLevel = (iconMap, level) => iconMap[level] || iconMap.default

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
    result = `,${n.slice(-3)}${result}`
    n = n.slice(0, n.length - 3)
  }
  if (n) { result = n + result }
  info[0] = result
  return sym + info.join('.')
}

// 缺失数据兜底显示 -
const dash = val => {
  if (val === null || val === undefined || val === '') return '-'
  return val
}

// 从卡片数据中取卡级名称
const pickCardLevel = d => {
  if (!d) return ''
  return d.CardTitle
}

// 格式化日期为 yyyy年mm月dd日（minusDays 可选，传 1 表示前一天，兼容 V2 的 RunTime -1 天）
const formatDateCN = (dateStr, minusDays = 0) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  if (isNaN(d.getTime())) return ''
  if (minusDays > 0) d.setDate(d.getDate() - minusDays)
  const y = d.getFullYear()
  const m = String(d.getMonth() + 1).padStart(2, '0')
  const day = String(d.getDate()).padStart(2, '0')
  return `${y}年${m}月${day}日`
}

// 计算相伴天数
const calcDays = joinDate => {
  if (!joinDate) return 0
  const start = new Date(joinDate)
  if (isNaN(start.getTime())) return 0
  return Math.max(1, Math.floor((Date.now() - start.getTime()) / 86400000))
}

Component({
  behaviors: [commonBehavior],
  properties: {
    // 是否隐藏底部装饰图（center 页面不需要显示）
    hideBottomImg: {
      type: Boolean,
      value: false,
    },
    // 是否隐藏「我们已相伴 X 天」和「当前会籍社区」（gift 页定制）
    hideMemberExtra: {
      type: Boolean,
      value: false,
    },
  },
  data: {
    isLogin: false,
    // 顶部根容器 class（由 _refreshUiBg 统一计算）
    userInfoClass: 'user-info',
    // 顶部背景图 & 高度（由 _refreshUiBg 根据 isLogin/cardFrozen/showBottomImg 统一计算）
    uiBgImg: BG_UNLOGIN,
    uiBgHeight: '480rpx',
    cardLevelNum: 0,
    isLevel3: false,
    userInfo: {
      name: '-',
      cardLevel: '-',
      cardTitle: '',
      cardMemberName: '-',
      avatar: '',
      points: '-',
      greenHeart: '-',
      coupon: '-',
      tags: [],
      days: '-',
      communityName: '',
    },
    // 升级状态: progress=有升级条件 | invite=条件已满待受邀升黑金 | maxLevel=已是最高卡级
    upgradeState: 'progress',
    // 升级进度
    upgrade: {
      current: '-',
      target: '-',
      pct: 0,
      nextName: '',
      // 等级有效期至YYYY年MM月DD日
      validity: '',
      // 升级提示文案
      upgradeTip: '',
      // 保级提示文案
      keepTip: '',
    },
    // 积分到期提醒
    expireTip: '',
    // 底部装饰图显示控制（有图 520rpx / 无图 330rpx）
    showBottomImg: false,
    // 底部装饰图 src（按卡级切换）
    bottomImg: BOTTOM_IMG_L2,
    // 图标 src（按卡级切换）
    settingIcon: ICON_SETTING.default,
    idIcon: ICON_ID.default,
    upgradeArrowIcon: ICON_UPGRADE_ARROW.default,
    statArrowIcon: ICON_STAT_ARROW.default,
    // 会员卡是否冻结（m !== 1 时隐藏第二行）
    cardFrozen: false,
    // 完善信息弹窗（mc-avatar）
    isShow: false,
    userhead: {},
  },
  lifetimes: {
    attached () {
      this._buildPageUrls()
      this._checkLogin()
    },
  },
  methods: {
    // 检查登录状态
    _checkLogin () {
      const isLogin = !!(common.isLogin && common.isLogin())
      this.setData({ isLogin })
      if (isLogin) this._loadUserInfo()
      this._refreshUiBg()
    },

    // 根据登录/冻结/底图状态统一计算顶部背景图与高度
    _refreshUiBg () {
      const { isLogin, cardFrozen, showBottomImg, cardLevelNum } = this.data
      // 未登录或会员卡冻结：走未登录样式
      if (!isLogin || cardFrozen) {
        this.setData({ uiBgImg: BG_UNLOGIN, uiBgHeight: '480rpx', userInfoClass: 'user-info' })
        return
      }
      // 已登录：按卡级选背景图，带底图 600rpx，否则 480rpx
      let bgImg = BG_MAP
      const classes = ['user-info', showBottomImg ? 'user-info--logined-map' : 'user-info--logined']
      if (cardLevelNum === 1) {
        bgImg = BG_MAP_L1
        classes.push('user-info--silver')
      } else if (cardLevelNum === 3) {
        bgImg = BG_MAP_L3
        classes.push('user-info--platinum')
      } else if (cardLevelNum === 4) {
        bgImg = BG_MAP_L4
        classes.push('user-info--blackGold')
      }
      this.setData({
        uiBgImg: bgImg,
        uiBgHeight: showBottomImg ? '600rpx' : '480rpx',
        userInfoClass: classes.join(' '),
      })
    },

    // 根据卡级刷新底部装饰图 & 图标
    _refreshBottomImg () {
      const { cardLevelNum } = this.data
      let img = BOTTOM_IMG_L2
      if (cardLevelNum === 1) img = BOTTOM_IMG_L1
      else if (cardLevelNum === 3) img = BOTTOM_IMG_L3
      else if (cardLevelNum === 4) img = BOTTOM_IMG_L4
      this.setData({
        bottomImg: img,
        settingIcon: getIconByLevel(ICON_SETTING, cardLevelNum),
        idIcon: getIconByLevel(ICON_ID, cardLevelNum),
        upgradeArrowIcon: getIconByLevel(ICON_UPGRADE_ARROW, cardLevelNum),
        statArrowIcon: getIconByLevel(ICON_STAT_ARROW, cardLevelNum),
      })
    },

    // 拉取真实会员数据（各接口独立请求，互不阻塞）
    _loadUserInfo () {
      const uid = common.getUid && common.getUid()
      // 组1：用户卡片（拼装 userInfo 核心字段）
      this._loadCardAndTags()
      // 组2：绿心积分（独立更新 greenHeart）
      this._loadGreenInfo()
      // 组3：优惠券数量（独立更新 coupon）
      this._loadCouponCount(uid)
      // 组4：升降级进度由 _loadMallCard 拿到卡级后触发（依赖 cardLevelNum，避免并行时序问题）
      // 组5：过期积分提醒（独立更新 expireTip）
      this._loadExpiredBonus()
      // 组6：会员标签（tags 数组，与 home-member-card 共用同一数据源）
      this._loadMemberTags()
    },

    // 用户卡片 → userInfo 核心字段
    // getUserAndMallCard 和 getMallCard 必须单独请求处理，否则并行会导致异常
    _loadCardAndTags () {
      this._loadUserAndMallCard()
      this._loadMallCard()
    },

    // getUserAndMallCard → userInfo 核心字段
    _loadUserAndMallCard () {
      getUserAndMallCard()
        .catch(err => { console.error('[userInfo] getUserAndMallCard 失败', err); return null })
        .then(cardRes => {
          console.log('[userInfo] getUserAndMallCard 原始响应', cardRes)

          const card = (cardRes && cardRes.d) || {}
          const cardLevel = pickCardLevel(card)

          console.log('[userInfo] 卡片数据 card:', { NickName: card.NickName, CardTitle: card.CardTitle, Bonus: card.Bonus, Avatar: card.Avatar })
          console.log('[userInfo] 卡级 cardLevel:', cardLevel)

          this.setData({
            'userInfo.name': dash(card.NickName || ''),
            'userInfo.cardLevel': dash(cardLevel),
            'userInfo.cardTitle': card.CardTitle || '',
            'userInfo.cardMemberName': cardLevel ? `${cardLevel}会员` : '-',
            'userInfo.avatar': card.Avatar || '',
            'userInfo.points': dash(card.Bonus !== null && card.Bonus !== undefined ? toThousands(card.Bonus) : ''),
          })

          // 同步一份 userhead 供「完善信息」弹窗(mc-avatar)使用
          this.setData({
            userhead: {
              Avatar: card.Avatar || '',
              NickName: card.NickName || '',
            },
          })
        })
    },

    // getMallCard → 开卡时间 & 卡级编号
    _loadMallCard () {
      getMallCard()
        .catch(err => {
          console.error('[userInfo] getMallCard 失败', err)
          // m !== 1 表示会员卡异常（如已冻结），隐藏第二行
          if (err && err.m !== 1) {
            this.setData({ cardFrozen: true }, () => this._refreshUiBg())
          }
          return null
        })
        .then(mallCardRes => {
          console.log('[userInfo] getMallCard 原始响应', mallCardRes)

          // m !== 1 表示会员卡异常（如已冻结），隐藏第二行
          if (mallCardRes && mallCardRes.m !== 1) {
            this.setData({
              cardFrozen: true,
            }, () => this._refreshUiBg())
            return
          }

          // getMallCard 返回的 ApplyTime 是准确开卡时间，优先使用
          const mallCard = (mallCardRes && mallCardRes.d) || {}
          const joinDate = mallCard.ApplyTime || mallCard.CreateTime || ''
          const days = calcDays(joinDate)
          const cardLevelNum = mallCard.CardLevel || 0

          console.log('[userInfo] 开卡时间 joinDate:', joinDate, '→ 相伴天数:', days)

          const updates = {
            cardLevelNum,
            showBottomImg: !this.data.hideBottomImg && !mallCard.UserName,
          }
          if (days > 0) {
            updates['userInfo.days'] = toThousands(days)
          }
          // cardTitle 兜底
          if (mallCard.CardTitle && !this.data.userInfo.cardTitle) {
            updates['userInfo.cardTitle'] = mallCard.CardTitle
          }
          this.setData(updates)
          // 顶部背景图/高度依赖 showBottomImg，更新后刷新
          this._refreshUiBg()
          // 卡级就绪后刷新底部装饰图（按卡级切换）
          this._refreshBottomImg()
          // 卡级就绪后再拉升降级进度，保证升级判断能读到准确的 cardLevelNum/isLevel3
          this._loadUpgradeConfig()
        })
    },

    // 绿心积分 → greenHeart
    _loadGreenInfo () {
      getGreenUserInfo()
        .catch(err => { console.error('[userInfo] getGreenUserInfo 失败', err); return null })
        .then(greenRes => {
          console.log('[userInfo] getGreenUserInfo 原始响应', greenRes)
          const green = (greenRes && greenRes.d && greenRes.d.data) || {}
          console.log('[userInfo] 绿心数据:', { UsableIntegral: green.UsableIntegral, Avatar: green.Avatar, NickName: green.NickName })

          const updates = {
            'userInfo.greenHeart': dash(
              green.UsableIntegral !== null && green.UsableIntegral !== undefined
                ? toThousands(green.UsableIntegral)
                : ''
            ),
          }
          // 头像兜底：绿心接口也可能返回头像
          if (green.Avatar && !this.data.userInfo.avatar) {
            updates['userInfo.avatar'] = green.Avatar
          }
          // 昵称兜底
          if (green.NickName && this.data.userInfo.name === '-') {
            updates['userInfo.name'] = green.NickName
          }
          this.setData(updates)
        })
    },

    // 优惠券数量 → coupon
    _loadCouponCount (uid) {
      getMyCouponCount({ UID: uid })
        .catch(err => { console.error('[userInfo] getMyCouponCount 失败', err); return null })
        .then(couponRes => {
          console.log('[userInfo] getMyCouponCount 原始响应', couponRes)
          this.setData({
            'userInfo.coupon': dash(
              couponRes && couponRes.d !== null && couponRes.d !== undefined ? toThousands(couponRes.d) : ''
            ),
          })
        })
    },

    // 会员标签 → tags（与 home-member-card 的 member-tag 共用同一数据源）
    _loadMemberTags () {
      getMemberTags()
        .catch(err => { console.error('[userInfoV2] getMemberTags 失败', err); return null })
        .then(res => {
          if (!res) return
          this.setData({ 'userInfo.tags': Array.isArray(res.tags) ? res.tags : [] })
        })
    },

    // 升降级进度 → upgrade（参照 V2 mc-card：GetMallCardUpConditionV2）
    _loadUpgradeConfig () {
      getMallCardUpConditionV2()
        .catch(err => { console.error('[userInfo] getMallCardUpConditionV2 失败', err); return null })
        .then(res => {
          console.log('[userInfo] getMallCardUpConditionV2 原始响应', res)
          if (!res || !res.d) {
            this.setData({ upgradeState: 'maxLevel' })
            return
          }
          const condition = res.d

          const changeDesc = item => {
            if (item.ConditionTitle === '最近一年累计基础消费积分') {
              item.ConditionTitle = '1年内还需累计获得'
              item.unit = '消费积分'
            } else if (item.ConditionTitle === '今日累计基础消费积分') {
              item.ConditionTitle = '当天还需累计获得'
              item.unit = '消费积分'
            } else if (item.ConditionTitle === '变为当前等级之日起1年内累计基础消费积分') {
              item.ConditionTitle = '卡级有效期内还需累计获得'
              item.unit = '消费积分'
            } else if (item.ConditionTitle === '变为当前等级之日起1年内累计到访频次') {
              item.ConditionTitle = '卡级有效期内还需累计消费'
              item.unit = '天'
            } else if (item.ConditionTitle === '最近一年累计到访频次') {
              item.ConditionTitle = '1年内还需累计消费'
              item.unit = '天'
            }
            return item
          }

          const gradeList = condition.GradeConditionList?.map(changeDesc) || []
          const gradeListAnd = condition.GradeConditionListAnd?.map(n => n.map(changeDesc)) || []
          const upList = gradeList.length ? gradeList : (gradeListAnd[0] || [])

          // 黑金卡(cardLevel 4)无升级条件，用保级条件填充 current/target
          if (this.data.cardLevelNum === 4) {
            const gradingList = condition.GradingGradeConditionList?.map(changeDesc) || []
            const gradingAndList = condition.GradingGradeConditionListAnd?.map(n => n.map(changeDesc)) || []
            const gradingList2 = gradingList.length ? gradingList : (gradingAndList[0] || [])
            // 保级条件也为空 → 真正的最高卡级
            if (!gradingList2.length) {
              this.setData({ upgradeState: 'maxLevel' })
              return
            }
            const gCond = gradingList2[0] || {}
            const gCurrent = gCond.CurrentValue || 0
            const gTotal = gCond.ConditionNumberValue || 0
            this.setData({
              upgradeState: 'progress',
              upgrade: {
                current: toThousands(Math.round(gCurrent)),
                target: gTotal > 0 ? toThousands(gTotal) : '-',
                unit: gCond.unit || '消费积分',
                pct: gTotal > 0 ? Math.min(Math.round((gCurrent / gTotal) * 100), 100) : 100,
                nextName: '',
                validity: condition.RunTime ? `等级有效期至${formatDateCN(condition.RunTime, 1)}` : '',
                upgradeTip: '',
                keepTip: condition.IsGraded ? '恭喜您，保级成功' : '',
              },
            })
            return
          }

          // 无升级条件 → 已是最高卡级
          if (!upList.length) {
            this.setData({ upgradeState: 'maxLevel' })
            return
          }

          // 判断是否所有条件已满足（ProgressRate === 360）
          const allMet = upList.every(n => n.ProgressRate === 360)
          const andAllMet = !gradeListAnd.length || gradeListAnd.every(group => group.every(n => n.ProgressRate === 360))
          const canUp = allMet && andAllMet
          const nextName = condition.NextMemberCardName || ''
          // 条件已满且当前为 Level3（第3级）→ 受邀升级
          if (canUp && this.data.cardLevelNum === 3) {
            const cond = upList[0] || {}
            const currentVal = cond.CurrentValue || 0
            const total = cond.ConditionNumberValue || 0
            this.setData({
              upgradeState: 'invite',
              'upgrade.nextName': nextName,
              'upgrade.current': toThousands(currentVal),
              'upgrade.target': toThousands(total),
              'upgrade.unit': cond.unit || '消费积分',
            })
            return
          }

          // 正常升级进度
          const cond = upList[0] || {}
          const currentVal = cond.CurrentValue || 0
          const total = cond.ConditionNumberValue || 0
          const pct = total > 0 ? Math.min(Math.round((currentVal / total) * 100), 100) : 100

          // 等级有效期（RunTime -1 天，参照 V2 raiders）
          const validity = condition.RunTime ? `等级有效期至${formatDateCN(condition.RunTime, 1)}` : ''

          // 升级提示：{deadline}前再消费满{remaining}{unit}，即可升级为{nextName}哦!
          const remaining = Math.max(total - currentVal, 0)
          const unit = cond.unit || '消费积分'
          // 升级截止日期优先取条件项 EndDate，兜底 RunTime -1 天
          const upgradeDeadline = formatDateCN(cond.EndDate, 1) || formatDateCN(condition.RunTime, 1)
          const upgradeTip = upgradeDeadline
            ? `${upgradeDeadline}前再消费满${toThousands(Math.round(remaining))}${unit}，即可升级为${nextName}哦!`
            : `再消费满${toThousands(Math.round(remaining))}${unit}，即可升级为${nextName}哦!`

          // 保级提示（参照 V2 raiders：GradingGradeConditionList / GradingGradeConditionListAnd）
          let keepTip = ''
          // IsCardAutoDegrade 关闭时不展示保级提示
          if (condition.IsCardAutoDegrade) {
            // IsGraded=true 表示保级条件已全部满足
            if (condition.IsGraded) {
              keepTip = '恭喜您，保级成功'
            } else {
              const gradingList = condition.GradingGradeConditionList?.map(changeDesc) || []
              const gradingAndList = condition.GradingGradeConditionListAnd?.map(n => n.map(changeDesc)) || []
              // V2 raiders：NextGradingMemberCardName 不为白金卡时只取第一条
              let gradingList2 = gradingList.length ? gradingList : (gradingAndList[0] || [])
              if (condition.NextGradingMemberCardName !== '白金卡') {
                gradingList2 = gradingList2.slice(0, 1)
              }
              if (gradingList2.length) {
                const gCond = gradingList2[0]
                const gRemaining = Math.max((gCond.ConditionNumberValue || 0) - (gCond.CurrentValue || 0), 0)
                const gUnit = gCond.unit || '消费积分'
                // 保级截止日期优先取条件项 EndDate，兜底 RunTime -1 天
                const gDeadline = formatDateCN(gCond.EndDate, 1) || formatDateCN(condition.RunTime, 1)
                keepTip = gDeadline
                  ? `${gDeadline}前再消费满${toThousands(Math.round(gRemaining))}${gUnit}\n即可完成保级哦!`
                  : `再消费满${toThousands(Math.round(gRemaining))}${gUnit}\n即可完成保级哦!`
              }
            }
          }

          console.log('[userInfo] 升降级进度 currentVal:', currentVal, 'total:', total, 'pct:', pct)
          this.setData({
            upgradeState: 'progress',
            upgrade: {
              current: toThousands(Math.round(currentVal)),
              target: total > 0 ? toThousands(total) : '-',
              unit,
              pct,
              nextName,
              validity,
              upgradeTip,
              keepTip,
            },
          })
        })
    },

    // 过期积分提醒 → expireTip（GetUserExpiredBonus）
    _loadExpiredBonus () {
      getUserExpiredBonus()
        .catch(err => { console.error('[userInfo] getUserExpiredBonus 失败', err); return null })
        .then(res => {
          console.log('[userInfo] getUserExpiredBonus 原始响应', res)
          let tip = res && res.d && res.d.ExpiredBounsTips
          if (tip) {
            // UI 仅展示到「日」，去掉日期后的 时:分(:秒) 部分
            tip = tip.replace(/\s+\d{1,2}:\d{2}(:\d{2})?/g, '')
            this.setData({ expireTip: tip })
          }
        })
    },

    // 点击「完善信息」-打开头像昵称弹窗
    changeAvtar () {
      if (!(common.isLogin && common.isLogin())) {
        this.onLoginTap()
        return
      }
      this.setData({ isShow: true })
    },

    // mc-avatar 确认回调：更新头像昵称并关闭弹窗
    getuserInfo (e) {
      const detail = (e && e.detail) || {}
      const userhead = this.data.userhead || {}
      const nextAvatar = detail.Avatar || detail.avatarUrl || userhead.Avatar
      const nextName = detail.NickName || detail.NickName1 || userhead.NickName
      this.setData({
        isShow: false,
        'userhead.Avatar': nextAvatar,
        'userhead.NickName': nextName,
        'userInfo.avatar': nextAvatar,
        'userInfo.name': dash(nextName || ''),
      })
    },

    // 未登录-点击登录
    onLoginTap () {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', 11)
      if (!common.goLogin) common.goAuthPage()
    },

    // 点击用户信息区域 → 跳转用户信息页
    onUserTap () {
      const { userInfoUrl } = this._pageUrls
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', userInfoUrl)
      if (userInfoUrl) goRoutePage(userInfoUrl, 'navigateTo')
      this.triggerEvent('usertap')
    },

    // 点击会员码图标
    onQrCodeTap () {
      this.triggerEvent('qrcodetap')
    },

    // 点击设置图标 → 跳转用户信息页
    onSettingTap () {
      const { userInfoUrl } = this._pageUrls
      if (userInfoUrl) goRoutePage(userInfoUrl, 'navigateTo')
      this.triggerEvent('settingtap')
    },

    // 点击底部装饰图 → 跳转完善用户资料页(cardInfo)
    onCardInfoTap () {
      const { cardInfoUrl } = this._pageUrls
      if (cardInfoUrl) goRoutePage(cardInfoUrl, 'navigateTo')
      this.triggerEvent('cardinfotap')
    },

    // 点击去升级：跳升降级攻略页
    onUpgradeTap () {
      const { upgradeUrl } = this._pageUrls
      if (upgradeUrl) goRoutePage(upgradeUrl, 'navigateTo')
      this.triggerEvent('upgradetap')
    },

    // 统一按规范拼装所有跳转 URL（不在调用处硬编码 domain / mallId）
    _buildPageUrls () {
      this._pageUrls = getPageUrl([
        { name: 'userInfo', pre: 'user',   next: 'info' },
        { name: 'cardInfo', pre: 'user',   next: 'cardinfo' },
        { name: 'upgrade',  pre: 'user',   next: 'right/raiders' },
        { name: 'points',   pre: 'user',   next: 'point/list' },
        { name: 'green',    pre: 'custom', next: 'greenEnergy/valueDetail' },
        { name: 'coupon',   pre: 'coupon', next: 'mycoupon/index' },
      ])
    },

    // 点击积分
    onPointsTap () {
      const { pointsUrl } = this._pageUrls
      if (pointsUrl) goRoutePage(pointsUrl, 'navigateTo')
      this.triggerEvent('pointstap')
    },

    // 点击绿心
    onGreenTap () {
      const { greenUrl } = this._pageUrls
      if (greenUrl) goRoutePage(greenUrl, 'navigateTo')
      this.triggerEvent('greentap')
    },

    // 点击优惠券
    onCouponTap () {
      const { couponUrl } = this._pageUrls
      if (couponUrl) goRoutePage(couponUrl, 'navigateTo')
      this.triggerEvent('coupontap')
    },
  },
})