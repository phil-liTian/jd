const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    toolsList: {
      type: Array,
      value: [],
    },
  },
  data: {},
  lifetimes: {},
  pageLifetimes: {},
  methods: {
    // 跳转页面
    // gotoPage(e) {
    //   const { url } = e.currentTarget.dataset
    //   common.goRoutePage(url)
    // },
  },
})
