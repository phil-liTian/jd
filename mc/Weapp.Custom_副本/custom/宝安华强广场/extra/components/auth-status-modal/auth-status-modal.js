Component({
  properties: {
    show: {
      type: Boolean,
      value: false,
    },
    status: {
      type: String,
      value: 'pending', // success, failed, pending
    },
    failedReason: {
      type: String,
      value: '',
    },
    maskClosable: {
      type: Boolean,
      value: false,
    },
  },

  data: {
    successIcon: 'https://i1.mallcoo.cn/sp_mall/894cfa9c-6195-427f-b211-f6d26758d1b4.png',
    pendingIcon: 'https://i1.mallcoo.cn/sp_mall/8446f051-8812-464b-a4ea-a580fb0339f9.png',
    failedIcon: 'https://i1.mallcoo.cn/sp_mall/8e43f11b-a17d-47f5-9739-7cf8922d2d4f.png',
  },

  methods: {
    onMaskTap () {
      if (this.properties.maskClosable) {
        this.hideModal()
      }
    },

    onConfirm () {
      this.triggerEvent('confirm', {
        status: this.properties.status,
      })
      this.hideModal()
    },

    onCancel () {
      this.triggerEvent('cancel', {
        status: this.properties.status,
      })
      this.hideModal()
    },

    onRetry () {
      this.triggerEvent('retry', {
        status: this.properties.status,
      })
      this.hideModal()
    },

    hideModal () {
      this.triggerEvent('close')
    },

    showModal (status = 'pending', failedReason = '') {
      this.setData({
        show: true,
        status,
        failedReason,
      })
    },
  },

  lifetimes: {
    attached () {
      // 组件实例被放到页面节点树后执行
    },

    detached () {
      // 组件实例被从页面节点树移除后执行
    },
  },
})