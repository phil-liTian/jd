Component({
  options: {
    addGlobalClass: true,
  },
  /**
   * 组件的属性列表
   */
  properties: {
    indicatorDots: {
      type: Boolean,
      value: false,
    },
    circular: {
      type: Boolean,
      value: false,
    },
    snapToEdge: {
      type: Boolean,
      value: false,
    },
    autoplay: {
      type: Boolean,
      value: false,
    },
    interval: {
      type: Number,
      value: 5000,
    },
    duration: {
      type: Number,
      value: 500,
    },
    previousMargin: {
      type: String,
      value: '0px',
    },
    nextMargin: {
      type: String,
      value: '0px',
    },
    list: {
      type: Array,
      value: [],
    },
    currentIndex: {
      type: Number,
      value: 0,
      observer: 'indexChange',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    active: 0,
    current: 0,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    indexChange(newValue) {
      const { current } = this.data
      if (current !== newValue) {
        this.setData({
          current: newValue,
        })
      }
    },
    swiperChange(e) {
      const { current } = e.detail
      this.current = current
      this.setData({
        active: current,
      })
      this.triggerEvent('change', current)
    },
  },
})
