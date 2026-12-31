// views/mallcoopay/components/mc-popdes/mc-popdes.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    show: {
      type: Boolean,
      value: false
    },
    title: {
      type: String,
      value: '',
    },
    subTitle: {
      type: String,
      value: '',
    },
    content: {
      type: String,
      value: '',
    },
    confirmText: {
      type: String,
      value: '确定',
    }
  },

  /**
   * 组件的初始数据
   */
  data: {

  },

  /**
   * 组件的方法列表
   */
  methods: {
    stopPageScroll() {
      return
    },
    handleConfirm() {
      this.triggerEvent("confirm");
    }
  }
})
