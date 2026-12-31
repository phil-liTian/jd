const { formatMoney, formatNonZeroMoney } = require('../../../../../extra/extraUtils/money')
import {
  getDynamicMallCard,
  getMallCardUpCondition,
  getMemberPrivilegesByCardConfig
} from '../../../../../extra/apis/user'
import { GREETINGS, MEMBER_BADGE_IMAGES, MEMBER_TIER_BACKGROUNDS } from '../../../../../extra/config/homeConstants'
import { MEMBER_TIER_INFO, PRIVILEGE_IMAGES, PRIVILEGE_TEXTS } from './index.config'

const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')

const formatAmount = value => {
  const parts = String(formatNonZeroMoney(value)).split('.')
  parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',')
  return parts.join('.')
}

const hasMemberSuffix = name => /会员$/.test(name || '')

Page(master.build({
  data: {
    isLogin: false,
    greeting: '',
    guestAvatar: PRIVILEGE_IMAGES.guestAvatar,
    levels: [],
    selectedIndex: 0,
    currentLevelIndex: -1,
    heroLayers: [
      { slot: 0, key: 0, src: '', color: 'transparent' },
      { slot: 1, key: 1, src: '', color: 'transparent' },
    ],
    activeHeroLayer: 0,
    rights: [],
    availableRightCount: 0,
    rightTotal: 0,
    levelRightCount: 0,
    rightsLoading: false,
    emptyText: '该等级暂未开放，敬请期待！',
    emptyImage: PRIVILEGE_IMAGES.rightsEmpty,
    introLines: [],
    upgradeCurrent: '',
    upgradeTip: '',
    headCapsuleConfig: {
      preset: 'light',
    },
  },

  onLoad () {
    this._pageRequestId = 0
    this._preloadedHeroImages = Object.create(null)
    this._heroLayerKey = 1
    this._pendingHero = null
    this._disposed = false
    this.pageUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    const levels = this.buildLevels([], 0, false)
    const heroStyle = this.getHeroStyle(levels[0], false)
    this.preloadHeroImages(levels)
    this.setData({
      greeting: this.pickGreeting(),
      levels,
      heroLayers: this.createHeroLayers(heroStyle),
      activeHeroLayer: 0,
    })
    this._skipNextShowLoad = true
    this.loadPage()
  },

  onShow () {
    if (this._skipNextShowLoad) {
      this._skipNextShowLoad = false
      return
    }
    this.loadPage()
  },

  onUnload () {
    this._disposed = true
    this._pageRequestId += 1
  },

  async loadPage () {
    const requestId = ++this._pageRequestId
    const isLogin = common.isLogin()
    // 从权益详情返回(onShow)触发的刷新：已有数据时保留旧内容，不进入 loading 态，避免权益区域闪动
    const hasRendered = this.data.levels.length > 0
    const refreshPatch = { isLogin }
    const greeting = this.pickGreeting()
    if (greeting !== this.data.greeting) refreshPatch.greeting = greeting
    if (!hasRendered) refreshPatch.rightsLoading = true
    this.setData(refreshPatch)

    const cardPromise = isLogin
      ? getDynamicMallCard().catch(() => {
        return null
      })
      : Promise.resolve(null)
    const upgradePromise = isLogin
      ? getMallCardUpCondition().catch(() => {
        return null
      })
      : Promise.resolve(null)

    try {
      const [privilegeRes, cardRes, upgradeRes] = await Promise.all([
        getMemberPrivilegesByCardConfig(),
        cardPromise,
        upgradePromise,
      ])
      if (this._disposed || requestId !== this._pageRequestId) return

      const privilegeGroups = this.getPrivilegeGroups(privilegeRes)
      const cardData = cardRes && cardRes.d
      const cardLevel = Number(cardData && cardData.CardLevel) || 0
      const levels = this.buildLevels(privilegeGroups, cardLevel, isLogin)
      const currentLevelIndex = isLogin
        ? this.findCurrentLevel(levels, cardLevel)
        : -1
      // 用户已手动切到其他等级且该等级仍存在时保持不动，避免返回时 swiper 回跳
      const keepIndex = hasRendered
        && this.data.selectedIndex < levels.length
        && this.data.levels[this.data.selectedIndex]
        && this.data.levels[this.data.selectedIndex].level === levels[this.data.selectedIndex].level
      const selectedIndex = keepIndex ? this.data.selectedIndex : (currentLevelIndex > -1 ? currentLevelIndex : 0)
      const currentLevel = currentLevelIndex > -1 ? levels[currentLevelIndex] : null
      const upgrade = this.getUpgradeCopy(upgradeRes && upgradeRes.d, currentLevel)
      const introLines = this.getIntroLines(upgradeRes && upgradeRes.d)
      const heroStyle = this.getHeroStyle(levels[selectedIndex], isLogin)

      this.preloadHeroImages(levels)
      // 数据未变化时不 setData，避免 swiper / 权益网格无意义重渲染
      const patch = {}
      if (JSON.stringify(levels) !== JSON.stringify(this.data.levels)) patch.levels = levels
      if (JSON.stringify(introLines) !== JSON.stringify(this.data.introLines)) patch.introLines = introLines
      if (upgrade.current !== this.data.upgradeCurrent) patch.upgradeCurrent = upgrade.current
      if (upgrade.tip !== this.data.upgradeTip) patch.upgradeTip = upgrade.tip
      if (currentLevelIndex !== this.data.currentLevelIndex) patch.currentLevelIndex = currentLevelIndex
      if (selectedIndex !== this.data.selectedIndex) patch.selectedIndex = selectedIndex
      if (Object.keys(patch).length) this.setData(patch)
      this.switchHero(heroStyle)
      this.loadRights(selectedIndex)
    } catch {
      if (this._disposed || requestId !== this._pageRequestId) return
      // 刷新失败时保留已展示的内容，仅在首屏无数据时回退到空态
      if (hasRendered) {
        this.setData({ rightsLoading: false })
        return
      }
      const levels = this.buildLevels([], 0, isLogin)
      const heroStyle = this.getHeroStyle(levels[0], isLogin)
      this.setData({
        levels,
        selectedIndex: 0,
        currentLevelIndex: -1,
        rights: [],
        rightsLoading: false,
        availableRightCount: 0,
        levelRightCount: 0,
        introLines: [],
      })
      this.switchHero(heroStyle)
    }
  },

  getPrivilegeGroups (res) {
    const data = res && res.d
    if (!res || res.m !== 1 || !data || data.bizCode !== 1 || !Array.isArray(data.data)) return []
    return data.data
      .filter(item => item && Number.isFinite(Number(item.CardLevel)))
      .sort((a, b) => Number(a.CardLevel) - Number(b.CardLevel))
  },

  buildLevels (privilegeGroups, cardLevel, isLogin) {
    const groups = Array.isArray(privilegeGroups) ? privilegeGroups : []
    const levels = groups.map(config => {
      const level = Number(config.CardLevel)
      const tier = MEMBER_TIER_INFO[level] || {
        name: config.MemberCardConfigTitle || '',
        levelLabel: `等级${level}`,
      }
      const background = MEMBER_TIER_BACKGROUNDS[level] || MEMBER_TIER_BACKGROUNDS[1]
      const title = config.MemberCardConfigTitle || tier.name
      return {
        id: config.MemberCardConfigID || 0,
        level,
        title,
        memberName: hasMemberSuffix(title) ? title : `${title}会员`,
        levelLabel: tier.levelLabel,
        cardImage: config.Photo || '',
        badgeImage: MEMBER_BADGE_IMAGES[level] || '',
        heroImage: background.image,
        heroColor: background.color,
        privileges: Array.isArray(config.Privileges) ? config.Privileges : [],
        isCurrent: isLogin && cardLevel === level,
        accessible: false,
      }
    })
    const currentIndex = levels.findIndex(level => level.isCurrent)
    // 每个卡级的权益 = 全部卡级配置权益的集合（按 ID 去重）
    const allPrivileges = this.getAllPrivileges(levels)
    return levels.map((item, index) => {
      return {
        ...item,
        privileges: allPrivileges,
        accessible: isLogin && currentIndex > -1 && index <= currentIndex,
      }
    })
  },

  findCurrentLevel (levels, cardLevel) {
    return levels.findIndex(item => item.level === cardLevel)
  },

  getHeroStyle (level, isLogin = this.data.isLogin) {
    if (!isLogin) {
      const guestTier = MEMBER_TIER_BACKGROUNDS[1]
      return {
        heroImage: guestTier.image,
        heroColor: guestTier.color,
      }
    }
    const tier = level || MEMBER_TIER_BACKGROUNDS[1]
    return {
      heroImage: tier.heroImage || tier.image,
      heroColor: tier.heroColor || tier.color,
    }
  },

  createHeroLayers (heroStyle) {
    const firstKey = ++this._heroLayerKey
    const secondKey = ++this._heroLayerKey
    return [
      { slot: 0, key: firstKey, src: heroStyle.heroImage, color: heroStyle.heroColor },
      { slot: 1, key: secondKey, src: heroStyle.heroImage, color: heroStyle.heroColor },
    ]
  },

  switchHero (heroStyle) {
    const { activeHeroLayer, heroLayers } = this.data
    const currentLayer = heroLayers[activeHeroLayer]
    // 背景图相同时不切层：各卡级目前共用同一张图，仅 tint 底色不同，而 tint 在 wxml 中未渲染。
    // 若因底色变化仍走「换 key 重建 mc-image → 等待 load → 淡入」流程，同图也会闪一下。
    if (currentLayer && currentLayer.src === heroStyle.heroImage) {
      this._pendingHero = null
      // 底色只更新数据，不触发图层切换；后续若恢复 tint 渲染也能正确显示
      if (currentLayer.color !== heroStyle.heroColor) {
        const nextLayers = heroLayers.map(layer => (layer.slot === activeHeroLayer
          ? { ...layer, color: heroStyle.heroColor }
          : layer))
        this.setData({ heroLayers: nextLayers })
      }
      return
    }

    const nextSlot = activeHeroLayer === 0 ? 1 : 0
    const nextKey = ++this._heroLayerKey
    const nextLayers = heroLayers.map(layer => layer.slot === nextSlot
      ? { slot: nextSlot, key: nextKey, src: heroStyle.heroImage, color: heroStyle.heroColor }
      : layer)
    this._pendingHero = { key: nextKey, slot: nextSlot }
    this.setData({ heroLayers: nextLayers })
  },

  onHeroImageLoad (event) {
    const key = Number(event.currentTarget.dataset.key)
    const slot = Number(event.currentTarget.dataset.slot)
    if (!this._pendingHero || key !== this._pendingHero.key || slot !== this._pendingHero.slot) return
    this._pendingHero = null
    this.setData({ activeHeroLayer: slot })
  },

  onHeroImageError (event) {
    const key = Number(event.currentTarget.dataset.key)
    if (this._pendingHero && key === this._pendingHero.key) this._pendingHero = null
  },

  preloadHeroImages (levels) {
    levels.forEach(level => {
      const src = level && level.heroImage
      if (!src || this._preloadedHeroImages[src]) return
      this._preloadedHeroImages[src] = true
      wx.getImageInfo({
        src,
        success: () => true,
        fail: () => false,
      })
    })
  },

  /* 卡片右下角的进度文案：
   * - 有下一级：展示升级进度
   * - 已是最高级（接口无 NextMemberCardName）：展示保级进度，见 getKeepCopy */
  getUpgradeCopy (data, currentLevel) {
    if (!data) return { current: '', tip: '' }
    if (!data.NextMemberCardName) return this.getKeepCopy(data, currentLevel)
    // 升级条件 = 或关系 GradeConditionList + 且关系 GradeConditionListAnd（后者可能二维嵌套），
    // 与保级共用同一套展开 / 取数逻辑，优先按年口径的消费条件
    const upgrade = this.pickConsumeCondition(
      this.flattenConditionItems(data.GradeConditionList)
        .concat(this.flattenConditionItems(data.GradeConditionListAnd))
    )
    if (!upgrade) return { current: '', tip: '' }
    const nextName = hasMemberSuffix(data.NextMemberCardName)
      ? data.NextMemberCardName
      : `${data.NextMemberCardName}会员`
    return {
      current: this.formatConsumedLine(upgrade.current),
      tip: PRIVILEGE_TEXTS.upgradeTip
        .replace('{amount}', formatAmount(upgrade.remaining))
        .replace('{level}', nextName),
    }
  },

  /* 最高等级没有升级目标，参考个人中心 wbc-center-member-info 的口径展示保级信息：
   * 保级条件取 GradingGradeConditionList / GradingGradeConditionListAnd 中的消费类条件，
   * 优先「财年 / 一年内 / 年度」的按年口径（接口会同时返回「今日消费」等短期条件）。
   * - 已保级（IsGraded，接口缺失时按 current >= total 兜底）：提示继续尊享
   * - 未保级：提示再消费差额即可保级
   * 没有可量化的消费条件时不编数字，返回空文案不展示 */
  getKeepCopy (data, currentLevel) {
    const keep = this.pickConsumeCondition(
      this.flattenConditionItems(data.GradingGradeConditionList)
        .concat(this.flattenConditionItems(data.GradingGradeConditionListAnd))
    )
    if (!keep) return { current: '', tip: '' }
    const isKeepReached = typeof data.IsGraded === 'boolean'
      ? data.IsGraded
      : keep.current >= keep.total
    const current = this.formatConsumedLine(keep.current)
    if (isKeepReached) {
      // 卡名不带「会员」后缀时补上，与升级文案的下一级卡名口径一致
      const memberName = (currentLevel && currentLevel.memberName) || ''
      const levelName = hasMemberSuffix(memberName) ? memberName : `${memberName}会员`
      return {
        current,
        tip: PRIVILEGE_TEXTS.topKeepTip.replace('{level}', levelName),
      }
    }
    return {
      current,
      tip: PRIVILEGE_TEXTS.keepTip.replace('{amount}', formatAmount(keep.remaining)),
    }
  },

  // 卡片进度第一行：本年度已消费金额，升级 / 保级共用
  formatConsumedLine (current) {
    return PRIVILEGE_TEXTS.consumedTip.replace('{amount}', formatAmount(current))
  },

  // 条件列表可能是一层或两层嵌套，统一展开为一维
  flattenConditionItems (list) {
    if (!Array.isArray(list)) return []
    return list.reduce((result, item) => (
      Array.isArray(item) ? result.concat(this.flattenConditionItems(item)) : (item ? result.concat([item]) : result)
    ), [])
  },

  // 取消费类条件，优先按年口径；数值不可用时返回 null
  pickConsumeCondition (conditions) {
    const isConsume = item => /消费/.test((item && item.ConditionTitle) || '')
    const isAnnual = item => /财年|一年|年内|年度/.test((item && item.ConditionTitle) || '')
    const hit = conditions.find(item => isConsume(item) && isAnnual(item)) || conditions.find(isConsume)
    if (!hit) return null
    const current = Number(hit.CurrentValue)
    const total = Number(hit.ConditionNumberValue)
    if (!Number.isFinite(current) || !Number.isFinite(total) || total <= 0) return null
    return {
      current,
      total,
      remaining: Math.max(0, Number((total - current).toFixed(2))),
    }
  },

  getIntroLines (primaryData) {
    const sources = [primaryData]
    for (const data of sources) {
      if (!data) continue
      const upgradeText = this.formatConditionText(
        data.GradeConditionList,
        data.GradeConditionListAnd,
        data.GradeConditionType
      )
      const gradingText = this.formatConditionText(
        data.GradingGradeConditionList,
        data.GradingGradeConditionListAnd,
        data.GradingGradeConditionType
      )
      const lines = [upgradeText, gradingText]
        .filter(Boolean)
        .map(text => /[；;。]$/.test(text) ? text : `${text}；`)
      if (lines.length) return lines
    }
    return []
  },

  formatConditionText (conditionList, andList, conditionType) {
    const sections = []
    const conditions = this.getConditionTexts(conditionList)
    if (conditions.length) sections.push(conditions.join(Number(conditionType) === 2 ? '，且' : '，或'))

    if (Array.isArray(andList) && andList.length) {
      const groups = andList.some(Array.isArray) ? andList : [andList]
      groups.forEach(group => {
        const andConditions = this.getConditionTexts(group)
        if (andConditions.length) sections.push(andConditions.join('，且'))
      })
    }
    return Array.from(new Set(sections)).join('，或')
  },

  getConditionTexts (list) {
    if (!Array.isArray(list)) return []
    return list.reduce((texts, item) => {
      if (Array.isArray(item)) return texts.concat(this.getConditionTexts(item))
      if (!item) return texts
      const text = `${item.ConditionTitle || ''}${this.formatConditionValue(item.ConditionValue)}`
      if (text && !texts.includes(text)) texts.push(text.trim())
      return texts
    }, [])
  },

  // 会籍介绍中的金额保留两位小数（如「50000元」→「50000.00元」），与升级文案口径一致。
  // ConditionValue 是后端拼好的展示串（数字 + 单位），只处理金额：
  // ① 数字后紧跟「元」的金额；② 整串都是数字的金额（无单位）。
  // 带其他单位的（如「3次」「365天」）保持原样，避免把次数/天数误格式化。
  formatConditionValue (value) {
    const text = value === null || value === undefined ? '' : String(value).trim()
    if (!text) return ''
    // 数字部分允许带千分位（如「1,000.5元」），格式化前去掉逗号
    const numReg = /(?:\d{1,3}(?:,\d{3})+|\d+)(?:\.\d+)?/
    if (new RegExp(`^${numReg.source}$`).test(text)) {
      return this.formatConditionMoney(text)
    }
    return text.replace(new RegExp(`${numReg.source}(?=\\s*元)`, 'g'), num => this.formatConditionMoney(num))
  },

  // 原值带千分位（如「1,000.5元」）时保留千分位风格，否则不加
  formatConditionMoney (num) {
    const money = formatMoney(num.replace(/,/g, ''))
    if (!num.includes(',')) return money
    const parts = String(money).split('.')
    parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, ',')
    return parts.join('.')
  },

  // 权益排序值：取 SortNo，缺失或非数字按 0 处理
  getPrivilegeSortNo (item) {
    const value = Number(item && item.SortNo)
    return Number.isFinite(value) ? value : 0
  },

  // 权益排序：SortNo 大的在前，SortNo 相同时 ID 大的在前
  comparePrivilege (a, b) {
    const sortDiff = this.getPrivilegeSortNo(b) - this.getPrivilegeSortNo(a)
    if (sortDiff !== 0) return sortDiff
    return (Number(b.ID) || 0) - (Number(a.ID) || 0)
  },

  // 汇总所有等级配置的权益（按 ID 去重，低等级优先），每个等级卡片下都展示全量权益。
  // 汇总完成后统一排序（见 comparePrivilege）。
  // 同时记录每项权益配置所在的全部等级序号 levelIndexes 与来源配置 ID，供判断当前卡片下是否高亮
  getAllPrivileges (levels) {
    const result = []
    const seen = Object.create(null)
    const allLevels = Array.isArray(levels) ? levels : []
    allLevels.forEach((level, levelIndex) => {
      const privileges = Array.isArray(level.privileges) ? level.privileges : []
      privileges.forEach(item => {
        if (!item) return
        const key = item.ID ? `id_${item.ID}` : `title_${item.Title || ''}`
        if (!key) return
        // 同一权益配置在多个卡级下时，记录全部所在等级
        if (seen[key]) {
          seen[key].levelIndexes.push(levelIndex)
          return
        }
        const privilege = { ...item, levelIndexes: [levelIndex], memberId: level.id || 0 }
        seen[key] = privilege
        result.push(privilege)
      })
    })
    return result.sort((a, b) => this.comparePrivilege(a, b))
  },

  loadRights (index) {
    const level = this.data.levels[index]
    if (!level) {
      this.setData({
        rights: [],
        rightsLoading: false,
        availableRightCount: 0,
        rightTotal: 0,
        levelRightCount: 0,
      })
      return
    }
    // level.privileges 已在 buildLevels 中合并为全部卡级权益的集合
    const privileges = Array.isArray(level.privileges) ? level.privileges : []
    const rights = privileges.map(item => ({
      id: item.ID,
      mallId: item.MallID,
      sortNo: item.SortNo || 0,
      // 详情接口按权益所属的卡级配置 ID 查询
      memberId: item.memberId || level.id || 0,
      title: item.Title || '',
      subTitle: item.SubTitle || '',
      content: item.Content || '',
      privilegeType: Number(item.PrivilegeType) || 0,
      // 权益高亮/可点击 = 已登录 && 该权益配置在当前滑到的卡级下（仅高亮该卡片自己配置的权益，与本人卡级无关）
      available: this.data.isLogin
        && Array.isArray(item.levelIndexes)
        && item.levelIndexes.indexOf(Number(index)) > -1,
      icon: item.IconUrl
        ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw')
        : PRIVILEGE_IMAGES.defaultRight,
      thirdPrivilegeId: item.ThirdPrivilegeId || '',
      thirdPrivilegeName: item.ThirdPrivilegeName || '',
      thirdPrivilegeUrl: item.ThirdPrivilegeUrl || '',
    }))
    // “本会籍可享”按当前高亮（可点击）的权益数量统计
    const availableRightCount = rights.filter(item => item.available).length
    // 当前滑到的卡级下自己配置的权益条数（与登录态无关），为 0 时展示空态
    const levelRightCount = privileges.filter(item => {
      return Array.isArray(item.levelIndexes) && item.levelIndexes.indexOf(Number(index)) > -1
    }).length
    // 总项数 = 实际渲染的权益条数，与网格一致
    const rightTotal = rights.length
    // 返回页面刷新时权益数据通常不变，跳过 setData 避免网格重新渲染
    if (
      JSON.stringify(rights) === JSON.stringify(this.data.rights)
      && availableRightCount === this.data.availableRightCount
      && rightTotal === this.data.rightTotal
      && levelRightCount === this.data.levelRightCount
      && !this.data.rightsLoading
    ) {
      return
    }
    this.setData({
      rights,
      rightsLoading: false,
      availableRightCount,
      rightTotal,
      levelRightCount,
    })
  },

  pickGreeting () {
    const hour = new Date().getHours()
    const matched = GREETINGS.find(item => hour >= item.from && hour <= item.to)
    return matched ? matched.text : GREETINGS[GREETINGS.length - 1].text
  },

  onSwiperChange (event) {
    const selectedIndex = Number(event.detail.current)
    if (selectedIndex === this.data.selectedIndex) return
    const level = this.data.levels[selectedIndex]
    if (!level) return
    this.setData({ selectedIndex })
    this.switchHero(this.getHeroStyle(level))
    this.loadRights(selectedIndex)
  },

  onLoginTap () {
    if (!this.data.isLogin) common.goAuthPage(this.pageUrl)
  },

  onRightTap (event) {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    const id = event.currentTarget.dataset.id
    const memberId = event.currentTarget.dataset.memberId || 0
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/user/${mallId}/Rightdetail/PrivilegeDetail?id=${id}&MemberCardConfigID=${memberId}`)
  },
}))
