import { getMallCardUpConditionV2 } from '../../../../../extra/apis/user/index'

const common = require('../../../../../utils/common.js')

// 卡级 badge 图片（按索引0~3对应卡级1~4）
const BADGE_IMGS = [
  'https://i1.mallcoo.cn/sp_mall/8eca7ee8-99bb-433f-a885-76c073549ac9.png',
  'https://i1.mallcoo.cn/sp_mall/85bfo7c5-329e-4f38-800f-a7b8060d3572.png',
  'https://i1.mallcoo.cn/sp_mall/84bbo4fc-e05d-4e7f-912b-025b4e909f16.png',
  'https://i1.mallcoo.cn/sp_mall/8cb5of23-f0ed-4edd-91b8-c910fdb24b93.png',
]

// 卡级背景图（按索引0~3对应卡级1~4，写死）
const PHOTO_IMGS = [
  'https://i1.mallcoo.cn/sp_mall/85dccbca-93e7-4d49-8076-293942b28ace.png',
  'https://i1.mallcoo.cn/sp_mall/86d0c0ad-feaa-4d75-8747-4c78014c6b6c.png',
  'https://i1.mallcoo.cn/sp_mall/89d6c722-aa51-4dd1-b2b1-888333320d0c.png',
  'https://i1.mallcoo.cn/sp_mall/86d2c233-bbe1-405b-a81c-3290c57cbd7a.png',
]

// 黑卡等高卡级用图片代替文字
const NAME_IMGS = [
  null,
  null,
  null,
  '//i1.mallcoo.cn/sp_mall/81c8731d-e04c-444d-95b4-34c1a9715e10.png',
]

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

// 升级条件标题归一化（参照 raiders_c / userInfo changeDesc，仅处理积分/到访两类）
const normalizeCond = item => {
  const t = item.ConditionTitle
  if (
    t === '最近一年累计基础消费积分' ||
    t === '最近一年消费' ||
    t === '最近一年消费积分' ||
    t === '变为当前等级之日起1年内累计基础消费积分'
  ) {
    item.ConditionTitle = '再消费满'
    item.unit = '积分'
  } else if (
    t === '今日累计基础消费积分' ||
    t === '今日消费' ||
    t === '今日消费积分'
  ) {
    item.ConditionTitle = '当天消费满'
    item.unit = '积分'
  } else if (
    t === '变为当前等级之日起1年内累计到访频次' ||
    t === '最近一年累计到访频次'
  ) {
    item.ConditionTitle = '还需到访'
    item.unit = '次'
  }
  return item
}

Component({
  properties: {
    cardLevels: {
      type: Array,
      value: [],
    },
    currentCardLevelId: {
      type: String,
      value: '',
    },
    selectedCardLevelId: {
      type: String,
      value: '',
    },
  },

  data: {
    currentSwiperIndex: 0, // 当前激活卡索引（驱动导航激活态 + cs-card--active 视觉态 + swiper current）
    currentCardLevelSort: 0, // 用户当前卡级的 sort 值（驱动状态标签/有效期/升级区判断）
    displayLevels: [], // 含 badgeImg/nameImg 的渲染用列表
    // 用户当前卡级升级信息（仅当前卡级渲染：有效期 + 升级进度）
    upgradeInfo: null, // { expireDate, nextLevelPoints, progressPct }
  },

  lifetimes: {
    attached () {
      this._loadUpgradeInfo()
    },
  },

  observers: {
    'selectedCardLevelId, cardLevels' (id, levels) {
      if (!levels || !levels.length) return
      const matchIdx = levels.findIndex(l => l.id === id)
      const swiperIdx = matchIdx >= 0 ? matchIdx : 0
      const displayLevels = this._calcNavPositions(levels)
      this.setData({ currentSwiperIndex: swiperIdx, displayLevels })
    },
    'currentCardLevelId, cardLevels' (id, levels) {
      if (!id || !levels || !levels.length) return
      const matchIdx = levels.findIndex(l => l.id === id)
      const currentCardLevelSort = matchIdx >= 0 ? levels[matchIdx].sort : 0
      this.setData({ currentCardLevelSort })
    },
  },

  methods: {
    // 为每个级别添加 badgeImg / nameImg / photoImg（按 sort 而非 index）
    // 升级进度信息(upgradeInfo)合并到每个卡级，使 cs-up 升级区在每个卡级都展示；
    // cs-expire 有效期仍由 WXML wx:if 限定在当前卡级
    _calcNavPositions (levels) {
      const up = this.data.upgradeInfo
      return levels.map(item => {
        const i = item.sort !== null && item.sort !== undefined ? item.sort : 0
        const badgeImg =
          i < BADGE_IMGS.length
            ? BADGE_IMGS[i]
            : BADGE_IMGS[BADGE_IMGS.length - 1]
        const nameImg = i < NAME_IMGS.length && NAME_IMGS[i] ? NAME_IMGS[i] : ''
        const photoImg =
          i < PHOTO_IMGS.length
            ? PHOTO_IMGS[i]
            : PHOTO_IMGS[PHOTO_IMGS.length - 1]
        return {
          ...item,
          badgeImg,
          nameImg,
          photoImg,
          // 升级进度合并到每个卡级，cs-up 在每个卡级都展示；最高级无升级条件时 nextLevelPoints 为空，wx:if 自动隐藏
          ...(up || {}),
        }
      })
    },

    // 拉取当前卡级升级条件（参照 raiders_c / userInfo：GetMallCardUpConditionV2）
    // 计算：有效期(GradeChangeTime + 1 年) + 升级进度(积分条件)
    _loadUpgradeInfo () {
      // 未登录不请求（页面层已 wx:if=isLogin，此处兜底）
      if (!(common.isLogin && common.isLogin())) return
      getMallCardUpConditionV2()
        .catch(err => {
          console.error(
            '[card-level-swiper] getMallCardUpConditionV2 失败',
            err
          )
          return null
        })
        .then(res => {
          if (!res || !res.d) return
          const upgradeInfo = this._buildUpgradeInfo(res.d)
          const patch = { upgradeInfo }
          // 已有 displayLevels 时，重新合并 upgradeInfo 到当前卡级
          if (this.data.displayLevels && this.data.displayLevels.length) {
            patch.displayLevels = this._calcNavPositions(this.data.cardLevels)
          }
          this.setData(patch)
        })
    },

    // 由升级条件计算当前卡级的有效期 + 升级进度信息
    _buildUpgradeInfo (condition) {
      const info = { expireDate: '', nextLevelPoints: '', progressPct: '0%' }
      // 有效期 = 卡等级变更时间 + 1 年（参照 raiders_c deadlineText 计算）
      if (condition.GradeChangeTime) {
        const base = new Date(
          String(condition.GradeChangeTime)
            .replace(/-/g, '/')
            .replace('T', ' ')
        )
        if (!isNaN(base.getTime())) {
          base.setFullYear(base.getFullYear() + 1)
          info.expireDate = common.dateFormat(base, 'yyyy年MM月dd日')
        }
      }
      // 升级进度：取或关系(GradeConditionList) / 且关系(GradeConditionListAnd 第一组)，优先「积分」条件
      const gradeList = (condition.GradeConditionList || []).map(normalizeCond)
      const gradeListAnd = (condition.GradeConditionListAnd || []).map(g =>
        (g || []).map(normalizeCond)
      )
      const upList = gradeList.length ? gradeList : gradeListAnd[0] || []
      if (!upList.length) {
        // 已是最高卡级，无升级条件：仅展示有效期，隐藏升级区
        return info
      }
      const cond = upList.find(n => n.unit === '积分') || upList[0]
      const target = Number(cond.ConditionNumberValue) || 0
      const current = Number(cond.CurrentValue) || 0
      const remaining = Math.max(target - current, 0)
      const pct =
        target > 0 ? Math.min(Math.round((current / target) * 100), 100) : 0
      info.progressPct = `${pct}%`
      info.nextLevelPoints = `${cond.ConditionTitle || ''}${toThousands(
        Math.round(remaining)
      )}${cond.unit || ''}`
      return info
    },

    onSwiperChange (e) {
      const idx = e.detail.current
      const { displayLevels } = this.data
      const level = displayLevels[idx]
      // swiper 滑动时同步 currentSwiperIndex，驱动导航激活态
      this.setData({ currentSwiperIndex: idx })
      if (level) this.triggerEvent('cardlevelchange', { cardLevelId: level.id })
    },

    onLevelItemTap (e) {
      const idx = parseInt(e.currentTarget.dataset.index, 10)
      const { displayLevels } = this.data
      const level = displayLevels[idx]
      // 点击导航时驱动 swiper 跳转
      this.setData({ currentSwiperIndex: idx })
      if (level) this.triggerEvent('cardlevelchange', { cardLevelId: level.id })
    },
  },
})
