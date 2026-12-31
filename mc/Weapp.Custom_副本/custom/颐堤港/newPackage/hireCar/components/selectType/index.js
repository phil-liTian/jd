import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    typeList: {
      type: Array,
      value: [],
    },
    userType: {
      type: Number,
    },
    invalidMonthTime: {
      type: String,
    },
    plateList: {
      type: String,
    },
    hasWaitOrEffect: {
      type: Boolean,
    },
  },
  data: {
    ...(function (){
      const {domain, mallId } =getApp().globalData
      return {
        applyUrl: `${domain}a/custom/${mallId}/ydg/applyHire?id=`,
      }
    }()),
  },
  methods: {},
})
