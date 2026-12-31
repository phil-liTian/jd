Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  behaviors: [],
  properties: {
    pxMargin: {
      type: String,
      value: '60rpx',
    },
    current: {
      type: Number,
      value: 0,
    },
    swiperData: {
      type: Array,
      value: [],
    },
    spacing: {
      type: Number,
      value: 0,
    },
  },
  data: {},
  lifetimes: {
    created() {},
    attached() {},
    moved() {},
    detached() {},
  },
  methods: {
    swiperChange(e) {
      // 防止非用户触发
      if (!e.detail.source) return
      this.triggerEvent('swiperChange', e.detail.current)
    },
  },
})
