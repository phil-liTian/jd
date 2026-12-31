const common = require('../../../../utils/common.js')
const { getMemberRaidersCard, getMallCardUpCondition, getNewMallCardPreDeCondition } = require('../../../../extra/apis/user/index')
const { getAppConfig } = require('../../../../extra/apis/commonConfig')

Component({
  options: {
    addGlobalClass: true,
  },
  data: {
    levels: [],
    displayLevels: [],
    currentIndex: 0,
    viewIndex: 0,
    conditionText: '',
    conditionLabel: '',
    isHighest: false,
    isSecondHighest: false,
    customText: '邀约制',
    canSlideLeft: false,
    canSlideRight: false,
    // 缓存接口原始数据，供切换焦点时重新计算信息
    _conditionData: null,
    _preDeData: null,
  },
  lifetimes: {
    ready () {
      if (common.isLogin()) {
        this.init()
      }
    },
  },
  methods: {
    init () {
      Promise.all([getMemberRaidersCard(), getMallCardUpCondition(), getAppConfig('THUserCenterConfig')])
        .then(([cardRes, conditionRes, config]) => {
          const customText = config?.memberLevelCustomText
          if (customText) this.setData({ customText })
          this._processData(cardRes, conditionRes)
        })
        .catch(err => {
          console.warn('[mc-member-level] init failed', err)
        })
    },

    _emitChange (extra = {}) {
      const { levels, currentIndex } = this.data
      const current = levels[currentIndex]
      if (!current) return
      const detail = {
        cardLevel: current.CardLevel,
        cardName: current.CardName,
        index: currentIndex,
        isHighest: this.data.isHighest,
        isSecondHighest: this.data.isSecondHighest,
        ...extra,
      }
      this.triggerEvent('change', detail)
    },

    _processData (cardRes, conditionRes) {
      if (cardRes.m !== 1) return
      const cardData = cardRes.d
      const allLevels = cardData.MemberCardConfigList || []
      const currentConfigId = cardData.MenberCardConfigID
      const conditionData = conditionRes.d || {}

      const currentItem = allLevels.find(item => item.ID === currentConfigId)
      const currentCardLevel = currentItem ? currentItem.CardLevel : null

      const levelMap = new Map()
      allLevels.forEach(item => levelMap.set(item.CardLevel, item))
      const levels = [...levelMap.values()].map(item => ({
        CardLevel: item.CardLevel,
        CardName: item.Title,
        ID: item.ID,
      }))

      const currentIndex = levels.findIndex(l => l.CardLevel === currentCardLevel)
      if (currentIndex < 0) return

      levels[currentIndex].isCurrent = true

      this.setData({
        levels,
        currentIndex,
        viewIndex: currentIndex,
        _conditionData: conditionData,
      })
      this.initCanvas()
      this._emitChange({ isInit: true })

      const isHighest = currentIndex === levels.length - 1
      const isSecondHighest = currentIndex === levels.length - 2
      if (isHighest || isSecondHighest) {
        this._loadPreDeCondition(() => this._updateView())
      } else {
        this._updateView()
      }
      this.initCanvas()
    },

    // 构造完整过渡窗口：含双侧 far 项，供拖拽/动画时任意方向自然滑入
    _buildFullWindow (viewIndex) {
      const { levels } = this.data
      const win = []
      if (viewIndex - 2 >= 0) win.push({ ...levels[viewIndex - 2], position: 'far-left' })
      if (viewIndex - 1 >= 0) win.push({ ...levels[viewIndex - 1], position: 'left' })
      win.push({ ...levels[viewIndex], position: 'center' })
      if (viewIndex + 1 <= levels.length - 1) win.push({ ...levels[viewIndex + 1], position: 'right' })
      if (viewIndex + 2 <= levels.length - 1) win.push({ ...levels[viewIndex + 2], position: 'far-right' })
      return win
    },

    // 切换焦点等级（点击箭头触发）：跟手动画由触摸事件处理
    _switchView (delta) {
      const { viewIndex, levels } = this.data
      const next = viewIndex + delta
      if (next < 0 || next > levels.length - 1) return
      if (this._animating || this._dragging) return

      this._transitionLevels = this._buildFullWindow(viewIndex)
      // delta > 0 看下一等级，内容整体向左滑(偏移 -1)；delta < 0 反之
      this._animateTo(0, -delta, () => {
        this._transitionLevels = null
        this.setData({ viewIndex: next })
        this._updateView()
      })
    },

    // 通用滑动补间：将 _slideOffset 从 from 平滑过渡到 to，结束后回调
    _animateTo (from, to, done) {
      const canvas = this._canvas
      const ctx = this._ctx
      if (!canvas || !ctx || typeof canvas.requestAnimationFrame !== 'function') {
        this._slideOffset = to
        done && done()
        return
      }
      this._animating = true
      const dist = Math.abs(to - from)
      // 时长随剩余距离缩放，跟手松开时更跟脚
      const DURATION = Math.max(120, Math.round(260 * dist))
      const startTs = Date.now()
      const easeOut = p => 1 - Math.pow(1 - p, 3)

      const step = () => {
        const elapsed = Date.now() - startTs
        const p = Math.min(1, elapsed / DURATION)
        const eased = easeOut(p)
        this._slideOffset = from + (to - from) * eased
        this.rerender()
        if (p < 1) {
          canvas.requestAnimationFrame(step)
        } else {
          this._slideOffset = to
          this.rerender()
          this._animating = false
          done && done()
        }
      }
      canvas.requestAnimationFrame(step)
    },

    onSlideLeft () {
      this._switchView(-1)
    },

    onSlideRight () {
      this._switchView(1)
    },

    // === 跟手拖拽（手指粘连感）===
    onTouchStart (e) {
      if (this._animating) return
      this._touchStartX = e.touches[0].clientX
      this._dragging = true
      // 预置完整过渡窗口，拖拽时任意方向都有滑入项
      this._transitionLevels = this._buildFullWindow(this.data.viewIndex)
    },

    onTouchMove (e) {
      if (!this._dragging || this._touchStartX === null || this._touchStartX === undefined) return
      const curX = e.touches[0].clientX
      const dx = curX - this._touchStartX
      // 一个槽位对应的手指位移距离（约半个画布宽），dx 右移为正 -> 内容右移(看上一级)
      const unit = (this._canvasW || 300) * 0.5
      let offset = dx / unit
      // 边界阻尼：到达首/末等级继续拖拽会“粘住”，产生橡皮筋回弹感
      const { viewIndex, levels } = this.data
      const atStart = viewIndex === 0
      const atEnd = viewIndex === levels.length - 1
      if ((offset > 0 && atStart) || (offset < 0 && atEnd)) {
        offset *= 0.3
      }
      // 限制单次拖拽最多跨越一个等级
      offset = Math.max(-1, Math.min(1, offset))
      this._slideOffset = offset
      this.rerender()
    },

    onTouchEnd (e) {
      if (!this._dragging) return
      this._dragging = false
      const startX = this._touchStartX
      this._touchStartX = null
      if (startX === null || startX === undefined) {
        this._transitionLevels = null
        return
      }
      const endX = (e.changedTouches && e.changedTouches[0].clientX) || startX
      const dx = endX - startX
      const unit = (this._canvasW || 300) * 0.5
      const offset = dx / unit
      const { viewIndex, levels } = this.data
      // 松手判定：拖动超过 30% 槽位即翻页，否则回弹
      const TRIGGER = 0.3
      let delta = 0
      if (offset <= -TRIGGER && viewIndex < levels.length - 1) delta = 1
      else if (offset >= TRIGGER && viewIndex > 0) delta = -1

      const from = this._slideOffset || 0
      if (delta === 0) {
        // 回弹到当前等级
        this._animateTo(from, 0, () => {
          this._transitionLevels = null
        })
        return
      }
      // 补齐到目标等级（内容再滑到 ±1）
      const next = viewIndex + delta
      this._animateTo(from, -delta, () => {
        this._slideOffset = 0
        this._transitionLevels = null
        // 仅切换查看焦点；currentIndex 始终保持用户真实卡级，不随滑动改变
        this.setData({ viewIndex: next })
        this._updateView()
        // 通知外部（升级礼/背景）联动，按正在查看的卡级触发
        const nextLevel = levels[next]
        if (nextLevel) {
          this.triggerEvent('change', {
            cardLevel: nextLevel.CardLevel,
            cardName: nextLevel.CardName,
            index: next,
            isHighest: next === levels.length - 1,
            isSecondHighest: next === levels.length - 2,
          })
        }
      })
    },

    // 根据 viewIndex 更新弧线显示与信息区
    _updateView () {
      const { levels, viewIndex } = this.data
      if (!levels.length) return

      const displayLevels = []
      if (viewIndex > 0) displayLevels.push({ ...levels[viewIndex - 1], position: 'left' })
      displayLevels.push({ ...levels[viewIndex], position: 'center' })
      if (viewIndex < levels.length - 1) displayLevels.push({ ...levels[viewIndex + 1], position: 'right' })

      this.setData({
        displayLevels,
        canSlideLeft: viewIndex > 0,
        canSlideRight: viewIndex < levels.length - 1,
        isHighest: viewIndex === levels.length - 1,
        isSecondHighest: viewIndex === levels.length - 2,
      })

      this._refreshCondition()
      this.rerender()
    },

    // 依据查看焦点（viewIndex）与用户真实卡级（currentIndex）刷新信息文案
    _refreshCondition () {
      const { levels, currentIndex, viewIndex, _conditionData, _preDeData, customText } = this.data
      if (!levels.length) return

      const lastIdx = levels.length - 1
      const userIsHighest = currentIndex === lastIdx
      const userIsSecondHighest = currentIndex === lastIdx - 1
      const viewingHighest = viewIndex === lastIdx

      // 邀约制（VIC）用户：无论查看哪个等级都展示自定义文案
      if (userIsHighest) {
        this.setData({ conditionLabel: customText, conditionText: '' })
        return
      }

      // 查看最高级（邀约制 VIC）：未达标，展示自定义文案
      if (viewingHighest) {
        this.setData({ conditionLabel: customText, conditionText: '' })
        return
      }

      // 次高级（白金卡）用户：当前及更低等级均展示保级条件
      if (userIsSecondHighest && _preDeData) {
        this._processPreDeCondition(_preDeData)
        return
      }

      // 微会员 / 金卡 用户：展示升级到下一级的条件（含实际进度）
      // 信息区按用户真实卡级展示，不随滑动查看的卡级变化；只有 VIC 卡例外
      this._processUpCondition(_conditionData || {})
    },

    _processUpCondition (data) {
      const nextCardName = (data && data.NextMemberCardName) || this.data.levels[this.data.currentIndex + 1]?.CardName || ''
      const { GradeConditionList } = data || {}
      if (!GradeConditionList || GradeConditionList.length === 0) {
        this.setData({ conditionLabel: '', conditionText: '' })
        return
      }
      const conditionText = this._formatConditionText(GradeConditionList)
      this.setData({
        conditionLabel: `升级 ${nextCardName} 还需消费：`,
        conditionText,
      })
    },

    _processPreDeCondition (data) {
      const { MallCardPreDeDetailList, TitleBefore } = data
      if (!MallCardPreDeDetailList || MallCardPreDeDetailList.length === 0) {
        this.setData({ conditionLabel: '', conditionText: '' })
        return
      }
      const currentName = TitleBefore || this.data.levels[this.data.currentIndex]?.CardName || ''
      const conditionText = this._formatPreDeText(MallCardPreDeDetailList)
      this.setData({
        conditionLabel: `保留 ${currentName} 还需消费：`,
        conditionText,
      })
    },

    _loadPreDeCondition (cb) {
      getNewMallCardPreDeCondition()
        .then(res => {
          if (res.m === 1) {
            const data = res.d?.data || res.d
            if (data) this.setData({ _preDeData: data })
          }
        })
        .catch(err => {
          console.warn('[mc-member-level] getNewMallCardPreDeCondition failed', err)
        })
        .finally(() => {
          if (typeof cb === 'function') cb()
        })
    },

    _formatPreDeText (list) {
      const parts = []
      for (const item of list) {
        const needValue = Math.max(0, (item.ConditionValue || 0) - (item.MallCardConditionValue || 0))
        // 天环保级规则为「变为当前等级之日起一年内」，统一展示该周期
        parts.push(`¥${this._formatNum(needValue)}(自升级之日起一年内)`)
      }
      return parts.join(' 或 ')
    },

    _formatConditionText (list) {
      const parts = []
      for (const item of list) {
        const numStr = (item.ConditionNumberValue || '').replace(/[^0-9.]/g, '')
        const total = parseFloat(numStr) || 0
        const current = parseFloat(item.CurrentValue) || 0
        const needValue = Math.max(0, total - current)

        const title = item.ConditionTitle || ''
        if (title.includes('今日')) {
          parts.push(`¥${this._formatNum(needValue)}(今日内)`)
        } else if (title.includes('一年') || title.includes('年内')) {
          parts.push(`¥${this._formatNum(needValue)}(自升级之日起一年内)`)
        } else if (title.includes('本月') || title.includes('当月') || title.includes('财年')) {
          parts.push(`¥${this._formatNum(needValue)}(本月内)`)
        } else {
          parts.push(`¥${this._formatNum(needValue)}(${title.replace('消费', '')})`)
        }
      }
      return parts.join(' 或 ')
    },

    _formatNum (num) {
      // 使用统一的千分号格式化工具
      return common.numSeparateFormat(num)
    },

    initCanvas () {
      wx.createSelectorQuery()
        .in(this)
        .select('#levelBar')
        .fields({ node: true, size: true }, res => {
          if (!res) return
          const { width, height, node: canvas } = res
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)
          this._ctx = ctx
          this._canvas = canvas
          this._canvasW = width
          this._canvasH = height
          this._slideOffset = 0
          this.render(ctx, width, height)
        })
        .exec()
    },

    // 焦点切换后重新绘制
    rerender () {
      const ctx = this._ctx
      if (!ctx) return
      ctx.clearRect(0, 0, this._canvasW, this._canvasH)
      this.render(ctx, this._canvasW, this._canvasH)
    },

    render (ctx, W, H) {
      const { displayLevels } = this.data
      if (displayLevels.length === 0) return

      const svgW = 752
      const svgH = 139
      const sx = W / svgW
      const sy = H / svgH

      // 动画期间使用扩展窗口，保证滑入项从对侧自然进入
      const levelsToDraw = this._transitionLevels || displayLevels

      this._drawTrackLine(ctx, sx, sy)
      this._drawLevelDots(ctx, sx, sy, levelsToDraw)
      this._drawLevelNames(ctx, sx, sy, levelsToDraw)
      this._drawCurrentLabel(ctx, sx, sy, levelsToDraw)
    },

    _getPointOnArc (t, sx, sy) {
      const startX = 50
      const endX = 700
      const topY = 45
      const dipY = 78
      const offsetY = 1 // 整体内容下移 10px

      const x = startX + (endX - startX) * t
      // 钳制 sin 输入到 [0,1]，避免滑动外延时弧线上翘
      const ct = Math.max(0, Math.min(1, t))
      const y = topY + (dipY - topY) * Math.sin(ct * Math.PI)

      return { x: x * sx, y: y * sy + offsetY }
    },

    _getPositionT (position) {
      if (position === 'left') return 0.08
      if (position === 'right') return 0.928
      return 0.5
    },

    // 将 position 转为槽位数值：left=-1, center=0, right=1
    _positionToSlot (position) {
      if (position === 'far-left') return -2
      if (position === 'left') return -1
      if (position === 'right') return 1
      if (position === 'far-right') return 2
      return 0
    },

    // 由槽位数值（含滑动偏移，可为小数）映射到弧线参数 t
    // 槽位 -1 -> 0.08，0 -> 0.5，1 -> 0.928，两端外做线性外延
    _slotToT (slot) {
      const T_LEFT = 0.08
      const T_CENTER = 0.5
      const T_RIGHT = 0.928
      if (slot <= 0) {
        return T_CENTER + (T_CENTER - T_LEFT) * slot
      }
      return T_CENTER + (T_RIGHT - T_CENTER) * slot
    },

    // 计算某项在当前滑动状态下的显示槽位与透明度
    // 返回 { slot, alpha, isCenter }
    _resolveSlot (position) {
      const baseSlot = this._positionToSlot(position)
      const offset = this._slideOffset || 0
      const slot = baseSlot + offset
      const dist = Math.abs(slot)
      let alpha = 1
      if (dist > 1) alpha = Math.max(0, 1 - (dist - 1) / 0.6)
      const isCenter = dist < 0.5
      return { slot, alpha, isCenter }
    },

    _drawTrackLine (ctx, sx, sy) {
      const steps = 100
      const gradient = ctx.createLinearGradient(76 * sx, 0, 689 * sx, 0)
      gradient.addColorStop(0, 'rgba(255,255,255,0)')
      gradient.addColorStop(0.55, 'rgba(255,255,255,0.6)')
      gradient.addColorStop(1, 'rgba(255,255,255,0)')

      ctx.beginPath()
      for (let i = 0; i <= steps; i++) {
        const t = i / steps
        const pt = this._getPointOnArc(t, sx, sy)
        if (i === 0) ctx.moveTo(pt.x, pt.y)
        else ctx.lineTo(pt.x, pt.y)
      }
      ctx.strokeStyle = gradient
      ctx.lineWidth = 2 * sx
      ctx.stroke()
    },

    _drawLevelDots (ctx, sx, sy, displayLevels) {
      for (let i = 0; i < displayLevels.length; i++) {
        const item = displayLevels[i]
        const { slot, alpha, isCenter } = this._resolveSlot(item.position)
        if (alpha <= 0) continue
        const t = this._slotToT(slot)
        const pt = this._getPointOnArc(t, sx, sy)
        // 半径随是否为视觉中心平滑过渡
        const radius = (isCenter ? 12 : 7) * sx

        ctx.save()
        ctx.globalAlpha = alpha
        ctx.shadowColor = 'rgba(255,255,255,0.8)'
        ctx.shadowBlur = (isCenter ? 6 : 4) * sx
        ctx.beginPath()
        ctx.arc(pt.x, pt.y, (isCenter ? 6 : 4) * sx, 0, Math.PI * 2)
        ctx.fillStyle = 'rgba(255,255,255,0.8)'
        ctx.fill()
        ctx.restore()

        ctx.save()
        ctx.globalAlpha = 0.5 * alpha
        ctx.beginPath()
        ctx.arc(pt.x, pt.y, radius, 0, Math.PI * 2)
        ctx.fillStyle = '#ffffff'
        ctx.fill()
        ctx.restore()

        ctx.save()
        ctx.globalAlpha = 0.5 * alpha
        ctx.beginPath()
        ctx.arc(pt.x, pt.y, radius * 0.6, 0, Math.PI * 2)
        ctx.fillStyle = 'rgba(255,255,255,1)'
        ctx.fill()
        ctx.restore()
      }
    },

    _drawLevelNames (ctx, sx, sy, displayLevels) {
      ctx.textAlign = 'center'
      ctx.textBaseline = 'middle'

      for (let i = 0; i < displayLevels.length; i++) {
        const item = displayLevels[i]
        const { slot, alpha, isCenter } = this._resolveSlot(item.position)
        if (alpha <= 0) continue
        const t = this._slotToT(slot)
        const pt = this._getPointOnArc(t, sx, sy)
        const fontSize = (isCenter ? 26 : 20) * sx

        const dt = 0.01
        const t1 = Math.max(0, t - dt)
        const t2 = Math.min(1, t + dt)
        const p1 = this._getPointOnArc(t1, sx, sy)
        const p2 = this._getPointOnArc(t2, sx, sy)
        const angle = Math.atan2(p2.y - p1.y, p2.x - p1.x)

        const offsetY = -(38 * sy)

        ctx.save()
        ctx.globalAlpha = alpha
        ctx.translate(pt.x, pt.y + offsetY)
        ctx.rotate(angle)
        ctx.font = `600 ${fontSize}px PingFang-SC`
        ctx.fillStyle = '#ffffff'
        ctx.fillText(item.CardName, 0, 0)
        ctx.restore()
      }
    },

    _drawCurrentLabel (ctx, sx, sy, displayLevels) {
      const current = displayLevels.find(l => l.position === 'center')
      if (!current) return
      const { viewIndex, currentIndex } = this.data
      // 查看等级 <= 用户真实卡级：当前等级；更高等级：未达标
      const label = viewIndex <= currentIndex ? '当前等级' : '未达标'
      // 跟随中心点的滑动偏移平移，并做淡出，保证滑动过渡自然
      const offset = this._slideOffset || 0
      const t = this._slotToT(offset)
      const pt = this._getPointOnArc(t, sx, sy)
      const alpha = Math.max(0, 1 - Math.abs(offset) / 0.6)
      if (alpha <= 0) return

      const labelY = pt.y + 34 * sy
      ctx.save()
      ctx.globalAlpha = alpha
      ctx.textAlign = 'center'
      ctx.textBaseline = 'top'
      ctx.font = `600 ${22 * sx}px PingFang-SC`
      ctx.fillStyle = '#ffffff'
      ctx.fillText(label, pt.x, labelY)
      ctx.restore()
    },
  },
})
