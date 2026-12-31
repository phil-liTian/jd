// 打卡卡片组件
Component({
  properties: {
    type: {
      type: String,
      value: ''
    },
    id: {
      type: Number,
      value: 0
    },
    icon: {
      type: String,
      value: '⭐'
    },
    title: {
      type: String,
      value: '打卡'
    },
    description: {
      type: String,
      value: ''
    },
    stars: {
      type: Number,
      value: 1
    },
    color: {
      type: String,
      value: 'sleep'
    },
    checked: {
      type: Boolean,
      value: false
    },
    progress: {
      type: Number,
      value: 0
    }
  },

  data: {
    showAnimation: false,
    colorClass: ''
  },

  lifetimes: {
    attached() {
      this.setData({
        colorClass: this.properties.color
      })
    }
  },

  methods: {
    handleCheckIn(e) {
      if (this.properties.checked) return

      // 显示动画
      this.setData({ showAnimation: true })

      // 触发父组件事件
      this.triggerEvent('checkin', {
        id: this.properties.id,
        type: this.properties.type,
        stars: this.properties.stars,
        isVoice: false
      })

      // 动画结束后隐藏
      setTimeout(() => {
        this.setData({ showAnimation: false })
      }, 1500)
    },

    handleVoiceCheckIn(e) {
      e.stopPropagation()
      if (this.properties.checked) return

      // 显示动画
      this.setData({ showAnimation: true })

      // 触发父组件事件
      this.triggerEvent('checkin', {
        id: this.properties.id,
        type: this.properties.type,
        stars: this.properties.stars,
        isVoice: true
      })

      // 动画结束后隐藏
      setTimeout(() => {
        this.setData({ showAnimation: false })
      }, 1500)

      wx.showToast({
        title: '语音打卡成功！额外+1⭐',
        icon: 'success'
      })
    }
  }
})
