Component({
  /**
   * 组件的属性列表
   */
  externalClasses: ['custom-panel'],
  properties: {
    show: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},

  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    stopPageScroll: () => {},
    close() {
      this.triggerEvent('close', false)
    },
  },
})
