Component({
  properties: {
    placeholder: {
      type: String,
      value: '请输入',
    },
    confirmType: {
      type: String,
      value: 'search',
    },
    value: {
      type: [String, Number],
    },
  },
  observers: {
    value (value){
      this.setData({
        localValue: value,
      })
    },
  },
  externalClasses: ['placeholder-class'],
  data: {},
  methods: {
    searchInput ({detail: {value}}) {
      this.setData({
        localValue: value,
      })
      this.triggerEvent('input', {value})
    },
    searchHandler () {
      this.triggerEvent('confirm', this.data.localValue)
    },
  },
})
