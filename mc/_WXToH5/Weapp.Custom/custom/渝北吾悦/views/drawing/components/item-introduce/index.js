import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    detail: {
      type: Object,
    },
  },
  ready() {},
  data: {
    jifen: getApp().globalData.jifen,
  },
  methods: {},
})
