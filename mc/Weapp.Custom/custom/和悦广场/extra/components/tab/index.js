Component({
  externalClasses: ['item-class', 'item-class-active', 'tab-list-custom'],
  properties: {
    options: {
      type: [Array, null],
    },
    index: {
      type: Number,
      observer (value) {
        this.setData({
          localIndex: value,
        })
      },
    },
  },
  data: {
    localIndex: 0,
  },
  methods: {
    changeTab (e) {
      const { index } = e.currentTarget.dataset
      if (index === this.data.localIndex) {
        return
      }
      this.setData({
        localIndex: index,
      })
      this.triggerEvent('change', index)
    },
  },
})
