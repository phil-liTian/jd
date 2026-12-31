// views/park/components/mc-park-agreement/index.js
// 车场协议弹窗：配置中心 WBCParkAgreement 的 { title, content } 展示层，content 为富文本
Component({
  properties: {
    isShow: {
      type: Boolean,
      value: false,
    },
    title: {
      type: String,
      value: '',
    },
    // 富文本 HTML，交给 mc-richtext 渲染
    content: {
      type: String,
      value: '',
    },
    confirmText: {
      type: String,
      value: '确定',
    },
  },

  methods: {
    preventTouchMove () {
      // 空实现：仅用于 catchtouchmove 拦截，弹窗打开时锁住页面滚动
    },

    handleConfirm () {
      this.triggerEvent('confirm')
    },
  },
})
