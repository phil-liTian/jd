import {goBack} from '../../../../extra/extraUtils/extraUtils'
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
    
    errorMsg: {
      type: String,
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
     * 关闭取消确认弹窗
     */
    closeCancelConfirm () {
      goBack()
      this.triggerEvent('close')
    },

    /**
     * 确认取消预约
     */
    onConfirmCancel () {
      goBack()
      this.closeCancelConfirm()
    },
  },
})