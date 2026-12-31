Component({
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: Array,
      value: [],
    },
    bottom: {
      type: String,
      value: '30rpx',
    },
    current: {
      type: Number,
      value: 0,
    },
    length: {
      type: Number,
      value: 0,
    },
    dotsColor: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},

  /**
   * 组件的方法列表
   */
  methods: {},
})
