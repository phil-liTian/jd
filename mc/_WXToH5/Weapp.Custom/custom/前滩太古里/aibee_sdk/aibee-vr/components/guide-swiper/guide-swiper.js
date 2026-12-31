// aibee-vr/components/guide-swiper/guide-swiper.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    items: {
      type: Array,
      value: () => []
    },
    title: {
      type: String
    },
    desc: {
      type: String
    },
    showJump: {
      type: Boolean,
      value: true
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    current: 0
  },

  /**
   * 组件的方法列表
   */
  methods: {
    handleChange(e) {
      const { current } = e.detail
      this.setData({
        current
      })
    },
    handleJump() {
      this.triggerEvent("jump")
    },
    handleClickDot(e) {
      console.log(e)
      const { index } = e.target.dataset;
      if (index === this.data.current) { return }
      this.setData({
        current: index
      })
    }
  }
})
