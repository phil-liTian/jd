import common from '../../../../../utils/common'
// 上传凭证弹窗组件
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    show: {
      type: Boolean,
      value: false,
    },
    order: {
      type: Object,
      observer: 'initOrderData',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    uploadList1: [],
    uploadList2: [],
  },


  methods: {
    // 关闭弹窗
    onClose () {
      // 清空上传列表数据，销毁 mc-uploadImg 组件的内部状态
      this.setData({
        uploadList1: [],
        uploadList2: [],
      })
      this.triggerEvent('close')
    },

    // 初始化订单数据
    initOrderData (order) {
      if (order) {
        this.setData({
          uploadList1: order.uploadList1 || [],
          uploadList2: order.uploadList2 || [],
        })
      }
    },

    uploadevent ({
      detail,
      currentTarget: {
        dataset: {
          key,
        },
      },
    }) {
      this.setData({
        [key]: detail.pics,
      })
    },
    onCloseHandler () {
      this.triggerEvent('cancel')
      this.onClose()
    },
    // 保存
    onSave () {
      const {uploadList1, uploadList2} = this.data
      if(uploadList1.length === 0 ) {
        common.showToast('请上传销售小票')
        return
      }
      if(uploadList2.length === 0 ) {
        common.showToast('请上传支付凭证')
        return
      }
      this.triggerEvent('change', {
        uploadList1,
        uploadList2,
      })
      this.onClose()
    },
  },
})