import common from '../common'
Component({
  behaviors: [],
  properties: {
    menuList: {
      type: Array,
      value: [],
    },
    imageWH: {
      type: String,
      value: '36rpx',
    },
    bgColor: {
      type: String,
      value: '#FFFFFF',
    },
    activeFontColor: {
      type: String,
      value: '#A88235',
    },
    fontColor: {
      type: String,
      value: '#A4A6A7',
    },
    height: {
      type: String,
      value: '100rpx',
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
    ...common.methods,
  },
})
