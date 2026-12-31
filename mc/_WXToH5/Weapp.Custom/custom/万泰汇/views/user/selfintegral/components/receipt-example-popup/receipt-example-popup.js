// 小票图例弹窗组件
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 是否显示弹窗
    showReceiptExample: {
      type: Boolean,
      value: false,
    },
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
    /**
     * 关闭弹窗
     */
    closeReceiptExample () {
      this.triggerEvent('close')
    },

    /**
     * 确认按钮点击事件
     */
    onConfirm () {
      this.triggerEvent('confirm')
      this.closeReceiptExample()
    },
  },
})