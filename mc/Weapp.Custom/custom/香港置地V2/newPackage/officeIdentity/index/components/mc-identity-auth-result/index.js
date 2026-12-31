// 身份核验结果弹框（办公 / 公寓共用）：成功 / 失败两种形态，按钮动作通过事件交回页面处理
Component({
  properties: {
    // '' | 'success' | 'failure'，为空时不渲染
    result: {
      type: String,
      value: '',
    },
    message: {
      type: String,
      value: '',
    },
    // 失败态固定文案（设计稿写死，不使用接口返回文案）
    failureText: {
      type: String,
      value: '',
    },
    // 成功态默认文案，message 有值时优先展示 message
    successText: {
      type: String,
      value: '',
    },
  },

  methods: {
    stop () {
      // 阻止弹框内点击 / 滑动冒泡到遮罩
    },

    onClose () {
      this.triggerEvent('close')
    },

    onHome () {
      this.triggerEvent('home')
    },

    onServices () {
      this.triggerEvent('services')
    },

    onRetry () {
      this.triggerEvent('retry')
    },
  },
})
