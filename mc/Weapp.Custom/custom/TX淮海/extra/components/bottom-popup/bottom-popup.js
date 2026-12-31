Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 是否显示弹窗
    show: {
      type: Boolean,
      value: false,
    },
    // 是否显示遮罩层
    mask: {
      type: Boolean,
      value: true,
    },
    // 弹窗高度
    height: {
      type: String,
      value: '830rpx',
    },
    // 背景颜色
    bgColor: {
      type: String,
      value: '#fff',
    },
    // 圆角大小
    radius: {
      type: Number,
      value: 20,
    },
    // 是否显示头部
    showHeader: {
      type: Boolean,
      value: false,
    },
    // 标题
    title: {
      type: String,
      value: '',
    },
    // 是否显示关闭按钮
    showClose: {
      type: Boolean,
      value: true,
    },
    // 是否显示底部按钮区域
    showFooter: {
      type: Boolean,
      value: false,
    },
    // 是否显示取消按钮
    showCancel: {
      type: Boolean,
      value: true,
    },
    // 取消按钮文字
    cancelText: {
      type: String,
      value: '取消',
    },
    // 确认按钮文字
    confirmText: {
      type: String,
      value: '确定',
    },
    // 点击遮罩是否关闭
    maskClosable: {
      type: Boolean,
      value: true,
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
    // 显示弹窗
    open () {
      this.setData({ show: true })
      this.triggerEvent('open')
    },

    // 关闭弹窗
    close () {
      this.setData({ show: false })
      this.triggerEvent('close')
    },

    // 遮罩层点击事件
    onMaskTap () {
      if (this.properties.maskClosable) {
        this.close()
      }
    },

    // 关闭按钮点击事件
    onClose () {
      this.close()
    },

    // 取消按钮点击事件
    onCancel () {
      this.triggerEvent('cancel')
      this.close()
    },

    // 确认按钮点击事件
    onConfirm () {
      this.triggerEvent('confirm')
    },

    // 阻止触摸移动（防止页面滚动）
    preventTouchMove () {
      return
    },
    onTop (){},
  },
})