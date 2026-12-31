const common = require('../../../utils/common.js')
Component({
  properties: {
    actiName: {
      type: String,
      value: '',
    },
    activityImg: {
      type: String,
      value: '',
    },
    slidesList: {
      type: Array,
      value: [],
    },
    show3D: {
      type: Boolean,
      value: true,
    },
  },
  data: {
    current: 0,
    list: [],
  },
  lifetimes: {
    ready () {
      console.log('activity', this.data.activityImg)
    },
  },
  pageLifetimes: {},
  methods: {
    // 跳转页面
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
