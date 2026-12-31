import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    item: {
      type: Object,
    },
    type: {
      type: 'detail',
    },
  },
  options: {
    addGlobalClass: true,
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      circleDetailUrl: `${domain}a/custom/${mallId}/sns/circleDetail?id=`,
      userUrl: `${domain}a/custom/${mallId}/sns/user?userId=`,
    })
  },
  data: {},
  methods: {},
})
