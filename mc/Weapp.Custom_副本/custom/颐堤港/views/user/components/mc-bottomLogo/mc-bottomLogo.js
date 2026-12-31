const common = require('../../../../utils/common.js')
Component({
  properties: {
    bottomImg: {
      type: String,
      value: '',
    },
  },
  data: {},
  lifetimes: {
    ready() {},
  },
  pageLifetimes: {},
  methods: {
    // 跳转页面
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
