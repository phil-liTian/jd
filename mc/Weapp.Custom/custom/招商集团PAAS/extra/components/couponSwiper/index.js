/**
 * couponSwiper —— 3D 卡券轮播组件
 *
 * 每张卡片保持固定 DOM 节点，通过更新 slot 位置类 + CSS transition
 * 实现连续补位动画（向左划走，右边的卡片顺势补上来）。
 *
 * list 每项需含 image 字段。
 * 外部事件：tap -> { item, index }
 */

const SWIPE_THRESHOLD = 50
const ANIM_DURATION   = 380

const SLOTS = ['far-left', 'left', 'center', 'right', 'far-right']

// 各 slot 的基础 translateX (rpx) 和 scale，用于跟手计算
const SLOT_BASE = {
  'far-left':  { tx: -560, scale: 0.65, ry: 14 },
  'left':      { tx: -380, scale: 0.82, ry: 8  },
  'center':    { tx: 0,    scale: 1,    ry: 0  },
  'right':     { tx: 380,  scale: 0.82, ry: -8 },
  'far-right': { tx: 560,  scale: 0.65, ry: -14},
}

// dragX 跟手权重（中心100%，往外递减）
const DRAG_WEIGHT = {
  'far-left': 0.3, 'left': 0.6, 'center': 1, 'right': 0.6, 'far-right': 0.3,
}

function buildStyle (slot, dragX, isDragging) {
  const b = SLOT_BASE[slot]
  if (!b) return ''
  // rpx 转 px：1rpx = 0.5px（750rpx = 375px 设计稿）
  const basePx = b.tx / 2
  const extraPx = isDragging ? dragX * DRAG_WEIGHT[slot] : 0
  const totalPx = basePx + extraPx
  return `transform: translateX(${totalPx}px) scale(${b.scale}) rotateY(${b.ry}deg);`
}

Component({
  properties: {
    list: {
      type: Array,
      value: [],
      observer: '_onListChange',
    },
  },

  data: {
    cards: [],         // [{ id, image, slot, style }]
    currentIndex: 0,
    dragX: 0,
    isDragging: false,
    locked: false,
  },

  lifetimes: {
    attached () { this._build(0) },
  },

  methods: {
    _onListChange () { this._build(0) },

    _safe (n) {
      const len = this.data.list.length
      return ((n % len) + len) % len
    },

    /** 初始化构建 cards 数组 */
    _build (centerIdx) {
      const list = this.data.list
      const len  = list.length
      if (!len) { this.setData({ cards: [], currentIndex: 0 }); return }

      const slotCount = Math.min(5, len)
      const usedSlots = SLOTS.slice(0, slotCount)
      const offset    = Math.floor(slotCount / 2)

      const cards = usedSlots.map((slot, si) => {
        const idx = this._safe(centerIdx - offset + si)
        return {
          id:    idx,
          image: list[idx].image,
          slot,
          style: buildStyle(slot, 0, false),
        }
      })
      this.setData({ cards, currentIndex: centerIdx, dragX: 0 })
    },

    /** 刷新所有卡片的 style（跟手/回弹时调用） */
    _refreshStyles (dragX, isDragging) {
      const cards = this.data.cards.map(c => ({
        ...c,
        style: buildStyle(c.slot, dragX, isDragging),
      }))
      this.setData({ cards, dragX, isDragging })
    },

    /** 切换到下一张/上一张 */
    _switchTo (dir) {
      if (this.data.locked) return
      const list = this.data.list
      const len  = list.length
      if (len <= 1) return

      const cur  = this.data.currentIndex
      const next = this._safe(dir === 'next' ? cur + 1 : cur - 1)

      // delta: next 方向 slot 下标偏移
      const delta      = dir === 'next' ? -1 : 1
      const exitSlot   = dir === 'next' ? 'far-left'  : 'far-right'
      const enterSlot  = dir === 'next' ? 'far-right' : 'far-left'
      const enterIdx   = dir === 'next' ? this._safe(next + 2) : this._safe(next - 2)

      // 先把即将飞出的那张替换内容为新进入的卡
      let cards = this.data.cards.map(c => {
        if (c.slot === exitSlot) {
          return {
            id:    enterIdx,
            image: list[enterIdx].image,
            slot:  enterSlot,
            style: buildStyle(enterSlot, 0, false),
          }
        }
        return c
      })

      // 再整体移动 slot（加动画 transition）
      cards = cards.map(c => {
        const si    = SLOTS.indexOf(c.slot)
        const newSi = si + delta
        const newSlot = SLOTS[newSi] ?? c.slot
        return {
          ...c,
          slot:  newSlot,
          style: buildStyle(newSlot, 0, false),
        }
      })

      this.setData({ cards, currentIndex: next, locked: true, isDragging: false, dragX: 0 })

      setTimeout(() => {
        this.setData({ locked: false })
      }, ANIM_DURATION)
    },

    /** 回弹 */
    _springBack () {
      this._refreshStyles(0, false)
      this.setData({ locked: true, isDragging: false })
      setTimeout(() => this.setData({ locked: false }), 350)
    },

    // ---- 触摸事件 ----
    onTouchStart (e) {
      if (this.data.locked) return
      this._startX       = e.touches[0].clientX
      this._startY       = e.touches[0].clientY
      this._isHorizontal = null
      this.setData({ isDragging: true, dragX: 0 })
    },

    onTouchMove (e) {
      if (!this.data.isDragging) return
      const dx = e.touches[0].clientX - this._startX
      const dy = e.touches[0].clientY - this._startY

      if (this._isHorizontal === null) {
        this._isHorizontal = Math.abs(dx) >= Math.abs(dy)
      }
      if (!this._isHorizontal) return

      const len = this.data.list.length
      const realDx = len <= 1 ? dx * 0.2 : dx
      this._refreshStyles(realDx, true)
    },

    onTouchEnd (e) {
      if (!this.data.isDragging) return
      const dx = e.changedTouches[0].clientX - this._startX
      this.setData({ isDragging: false })

      if (this.data.list.length <= 1) {
        this._springBack()
        return
      }
      if (dx < -SWIPE_THRESHOLD) {
        this._switchTo('next')
      } else if (dx > SWIPE_THRESHOLD) {
        this._switchTo('prev')
      } else {
        this._springBack()
      }
    },

    onTouchCancel () {
      if (!this.data.isDragging) return
      this.setData({ isDragging: false })
      this._springBack()
    },

    // ---- 点击 ----
    onCardTap (e) {
      if (this.data.locked || Math.abs(this.data.dragX) > 5) return
      const { slot } = e.currentTarget.dataset
      if (slot === 'left' || slot === 'far-left') {
        this._switchTo('prev')
      } else if (slot === 'right' || slot === 'far-right') {
        this._switchTo('next')
      } else {
        const item = this.data.list[this.data.currentIndex]
        this.triggerEvent('tap', { item, index: this.data.currentIndex })
      }
    },
  },
})