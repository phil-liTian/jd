// 成就徽章组件
Component({
  properties: {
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
      value: '成就'
    },
    description: {
      type: String,
      value: ''
    },
    unlocked: {
      type: Boolean,
      value: false
    },
    type: {
      type: String,
      value: 'basic' // basic, advanced, ai
    }
  },

  data: {
    typeClass: ''
  },

  lifetimes: {
    attached() {
      this.setData({
        typeClass: this.properties.type
      })
    }
  }
})
