const common = require('../../../utils/common.js')
module.exports = Behavior({
  behaviors: [],
  data: {
    myBehaviorData: '',
  },
  methods: {
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
