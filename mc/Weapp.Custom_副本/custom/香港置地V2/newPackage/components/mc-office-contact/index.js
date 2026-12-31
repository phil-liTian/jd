const ANIMATION_DURATION = 220

Component({
  properties: {
    visible: {
      type: Boolean,
      value: false,
    },
    phone: {
      type: String,
      value: '',
    },
    email: {
      type: String,
      value: '',
    },
    phoneIcon: {
      type: String,
      value: '',
    },
    copyIcon: {
      type: String,
      value: '',
    },
  },

  data: {
    dragging: false,
    dragOffset: 0,
    maskOpacity: 0.5,
  },

  observers: {
    visible (visible) {
      this.clearTimers()
      if (!visible) return this.resetDrag()
      // 首帧：面板置于屏幕外、蒙层透明；下一帧回到原位，以触发 CSS 过渡
      this.resetDrag()
      this._sheetHeight = 0
      this.setData({ dragging: false, dragOffset: this.getHiddenOffset(), maskOpacity: 0 })
      this._enterTimer = setTimeout(() => {
        this._enterTimer = null
        this.setData({ dragOffset: 0, maskOpacity: 0.5 })
      }, 50)
      wx.nextTick(() => {
        this.createSelectorQuery().select('.contact-sheet').boundingClientRect(rect => {
          this._sheetHeight = rect ? rect.height : 0
        }).exec()
      })
    },
  },

  lifetimes: {
    attached () {
      this._windowHeight = wx.getSystemInfoSync().windowHeight
    },
    detached () {
      this.clearTimers()
    },
  },

  methods: {
    clearTimers () {
      if (this._enterTimer) clearTimeout(this._enterTimer)
      if (this._closeTimer) clearTimeout(this._closeTimer)
      this._enterTimer = null
      this._closeTimer = null
    },

    getHiddenOffset () {
      return this._sheetHeight || this._windowHeight || wx.getSystemInfoSync().windowHeight
    },

    close () {
      if (this._closeTimer) return
      if (this._enterTimer) {
        clearTimeout(this._enterTimer)
        this._enterTimer = null
      }
      this.animateOut(this.data.dragOffset)
    },

    // 播放退出动画，结束后再通知父级关闭
    animateOut (startOffset) {
      this.setData({ dragging: false, dragOffset: startOffset || 0, maskOpacity: startOffset ? this.data.maskOpacity : 0.5 })
      const sheetHeight = this.getHiddenOffset()
      this._closeTimer = setTimeout(() => {
        this._closeTimer = null
        this.setData({ dragOffset: sheetHeight, maskOpacity: 0 })
        this._closeTimer = setTimeout(() => {
          this._closeTimer = null
          this.resetDrag()
          this.triggerEvent('close')
        }, ANIMATION_DURATION)
      }, 16)
    },

    resetDrag () {
      this._dragStartY = 0
      this._dragStartTime = 0
      this.setData({ dragging: false, dragOffset: 0, maskOpacity: 0.5 })
    },

    onDragStart (event) {
      const touch = event.touches && event.touches[0]
      if (!touch) return
      if (this._closeTimer) return
      if (this._enterTimer) {
        clearTimeout(this._enterTimer)
        this._enterTimer = null
        this.setData({ dragOffset: 0, maskOpacity: 0.5 })
      }
      this._dragStartY = touch.clientY
      this._dragStartTime = Date.now()
      this.setData({ dragging: true })
    },

    onDragMove (event) {
      const touch = event.touches && event.touches[0]
      if (!touch || !this.data.dragging) return
      const dragOffset = Math.max(0, touch.clientY - this._dragStartY)
      const sheetHeight = this._sheetHeight || this._windowHeight
      const maskOpacity = Math.max(0, 0.5 * (1 - dragOffset / sheetHeight))
      this.setData({ dragOffset, maskOpacity })
    },

    onDragEnd (event) {
      if (!this.data.dragging) return
      const touch = event.changedTouches && event.changedTouches[0]
      const duration = Math.max(Date.now() - this._dragStartTime, 1)
      const distance = touch ? Math.max(0, touch.clientY - this._dragStartY) : this.data.dragOffset
      const velocity = distance / duration
      const sheetHeight = this._sheetHeight || this._windowHeight
      const closeThreshold = Math.min(120, Math.max(64, sheetHeight * 0.25))
      if (distance >= closeThreshold || (distance >= 24 && velocity >= 0.6)) {
        this.animateOut(distance)
        return
      }
      this.setData({ dragging: false, dragOffset: 0, maskOpacity: 0.5 })
    },

    onDragCancel () {
      if (this.data.dragging) this.setData({ dragging: false, dragOffset: 0, maskOpacity: 0.5 })
    },

    stopPropagation () {
      return false
    },

    callPhone () {
      const phoneNumber = this.data.phone.trim()
      if (!phoneNumber) return
      wx.makePhoneCall({ phoneNumber })
    },

    copyEmail () {
      const email = this.data.email.trim()
      if (!email) return
      wx.setClipboardData({
        data: email,
        success () {
          wx.showToast({ title: '复制成功', icon: 'none' })
        },
      })
    },
  },
})