import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    isCustom: {
      type: Boolean,
      value: false,
    },
    circleInfo: {
      type: Object,
      value: {},
    },
    topic: {
      type: Object,
      value: {},
    },
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      selectCircleUrl: `${domain}a/custom/${mallId}/sns/selectCircle`,
    })
  },
  data: {},
  methods: {},
})
