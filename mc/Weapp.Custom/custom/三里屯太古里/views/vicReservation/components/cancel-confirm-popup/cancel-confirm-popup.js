Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 显示取消确认弹窗
    showCancelConfirm: {
      type: Boolean,
      value: false,
    },
    // 预约数据
    reservationData: {
      type: Object,
      value: {
     
      },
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
     * 关闭取消确认弹窗
     */
    closeCancelConfirm () {
      this.triggerEvent('close')
    },

    /**
     * 保持预约
     */
    onKeepReservation () {
      this.triggerEvent('keepreservation')
      this.closeCancelConfirm()
    },

    /**
     * 确认取消预约
     */
    onConfirmCancel () {
      this.triggerEvent('confirmcancel', {
        reservationData: this.properties.reservationData,
      })
      this.closeCancelConfirm()
    },
  },
})