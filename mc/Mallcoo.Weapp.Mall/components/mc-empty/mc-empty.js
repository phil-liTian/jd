Component({
  properties: {
    // 文字提示
    text: {
      type: String,
      value: '暂无数据',
    },
    // 图片路径(绝对路径)
    src: {
      type: String,
      value: '',
    },
    // 组件到上一个元素的间距,单位rpx
    marginTop: {
      type: [String, Number],
      value: 0,
      observer(val) {
        this.setData({
          paddingTop: typeof val === 'number' ? val + 'rpx' : val
        })
      }
    },
  },

  data: {
    paddingTop: ''
  },

  methods: {}
})