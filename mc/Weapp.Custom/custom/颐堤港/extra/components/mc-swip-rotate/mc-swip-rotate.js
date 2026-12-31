const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    pageName:{
      type: String,
      value: 'center',
    },
    activityImg: {
      type: String,
      value: '',
    },
    list: {
      type: Array,
      value: [],
    },
  },
  data: {
    swiperIndex: 1,
  },
  lifetimes: {
    attached() {
      console.log('rotate-list', this.properties)
    },
    ready() {},
  },
  pageLifetimes: {},
  methods: {
    swiperChange(e) {
      const index = e.detail.current
      this.setData({
        swiperIndex: index,
      })
    },

   
  },
})
