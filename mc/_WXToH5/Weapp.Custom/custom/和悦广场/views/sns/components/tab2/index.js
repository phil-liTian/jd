Component({
  externalClasses: ['item-class', 'item-class-active', 'tab-list-custom'],
  properties: {
    options: {
      type: Array,
    },
    value: {
      type: [String, Array],
      observers: 'valueChange',
      immediate: true,
    },
  },
  data: {
    localValue: 0,
  },
  ready () {
    this.setData({
      localValue: this.data.value,
    })
  },
  methods: {
    valueChange (value) {

      this.setData({
        localValue: value,
      })
      this.triggerEvent('change', value)
    },
    changeTab (e) {
      const {key} = e.currentTarget.dataset
      this.setData({
        localValue: key,
      })
      this.triggerEvent('change', key)
    },
  },
})
