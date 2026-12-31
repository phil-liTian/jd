Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 显示取消确认弹窗
    show: {
      type: Boolean,
      value: false,
    },
    maskTapClose: {
      type: Boolean,
      value: false,
    },
    message: {
      type: String,
      value: ''},
    btnText: {
      type: String,
      value: ''},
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
     * 关闭取消确认弹窗
     */
    closeHandler () {
      this.triggerEvent('close')
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', 'close')
    },
    closeCancelConfirm () {
      this.triggerEvent('cancel')
    },
  },
})