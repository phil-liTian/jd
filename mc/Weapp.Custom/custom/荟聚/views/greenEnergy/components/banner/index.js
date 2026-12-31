import commonBehaviors from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehaviors],
  externalClasses: ['container-class'],
  properties: {
    bannerList: {
      type: Array,
    },
    eventarg: {
      type: String,
    },
  },
  data: {
    bannerCurrent: 0,

  },
  methods: {
    bannerChange ({ detail: { current } }) {
      this.setData({
        bannerCurrent: current,
      })
    },

  },
})