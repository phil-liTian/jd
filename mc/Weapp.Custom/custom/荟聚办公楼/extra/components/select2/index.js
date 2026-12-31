Component({
  externalClasses: ['input-class'],
  properties: {
    options: {
      type: Array,
    },
    placeholder: {
      type: String,
    },
    placeholderStyle: {
      type: String,
    },
    value: {
      type: [String, Number],
    },
    title: {
      type: String,
    },
    subTitle: {
      type: String,
    },
  },
  data: {
    isShow: false,
    localValue: '',
    localName: '',
    dis: 'bottom',
    ...(function () {
      const { screenHeight } = wx.getSystemInfoSync()
      return {
        screenHeight,
      }

    }()),
  },
  observers: {
    value (value) {
      if (value !== this.data.localValue) {
        const {options} = this.data
        this.setData({
          localValue: value,
          localName: options.find(n => n.value === value)?.label || '',
        })
      }
    },
    options (options) {
      if (options?.length > 0) {
        const {value} = this.data
        this.setData({
          localName: options.find(n => n.value === value)?.label || '',
        })
      }
    },
  },
  methods: {
    close () {
      this.setData({
        isShow: false,
      })
    },
    show () {
      this.setData({
        isShow: true,
      })
    },
    selectHandler ({ currentTarget: { dataset: { index, item } } }) {
      this.setData({
        localValue: item.value,
        localName: item.label,
      })
      this.triggerEvent('change', { index, value: item.value })
      this.close()

    },

    loadMore () {
      this.triggerEvent('loadMore')
    },
  },
})
