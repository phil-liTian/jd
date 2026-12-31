// 身份认证弹框（办公 / 公寓共用）：只负责展示与事件上报，弹框显隐 / 资料加载 / 核验逻辑由页面持有
Component({
  properties: {
    title: {
      type: String,
      value: '身份认证',
    },
    visible: {
      type: Boolean,
      value: false,
    },
    profile: {
      type: Object,
      value: { mobile: '', name: '' },
    },
    // 接口报错文案，为空时不渲染
    error: {
      type: String,
      value: '',
    },
    // 核验中：禁用验证按钮并切换按钮文案
    submitting: {
      type: Boolean,
      value: false,
    },
  },

  methods: {
    stop () {
      // 阻止弹框内点击 / 滑动冒泡到遮罩
    },

    onClose () {
      this.triggerEvent('close')
    },

    onVerify () {
      if (this.data.submitting) return
      this.triggerEvent('verify')
    },
  },
})
