Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    showCheckbox: {
      type: Boolean,
      value: false,
    },
    showClose: {
      type: Boolean,
      value: true,
    },
    btnText: {
      type: String,
      value: '确定',
    },
    isShow: {
      type: Boolean,
      value: false,
      observer (val) {
        const {options, value} = this.data
        if(!val) {
          return
        }
        this.setData({
          localIndex: value || value === 0 ? options.findIndex(n => n.value === value) : '',
        })
        this.data.promise = new Promise((resolve,reject) => {
          this.data.promiseResolve = resolve
          this.data.promiseReject = reject
        })
      },
    },
    title: {
      type: String,
      value: '提示标题',
    },
    value: {
      type: [String, Number],
      observer (value) {
        const {options} = this.data
        this.setData({
          localIndex: value || value === 0 ? options.findIndex(n => n.value === value) : '',
        })
      },
    },
    options: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    localIndex: '',
  },
  /**
   * 组件的方法列表
   */
  methods: {
    close () {
      this.data.promiseReject?.()
      this.data.promiseReject = null
      this.data.promiseResolve = null
      this.triggerEvent('close', false)
    },
    change () {
      const {options, localIndex} = this.data
      let value = options?.[localIndex]?.value
      value = value || value === 0 ? value : ''
      this.triggerEvent('change', value)
      this.data.promiseResolve?.(value)
      this.close()
    },
    itemClick ({currentTarget: {dataset: { index}}}) {
      const {localIndex} = this.data
      const nextIndex = localIndex === index ? '' : index
      this.setData({
        localIndex:nextIndex,
      })
    },
  },
})
