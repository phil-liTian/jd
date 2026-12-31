const common = require('../../utils/common.js')
const baseBehavior = require('../../utils/behavior/baseBehavior.js')
Component({
  properties:{
    btnList: {
      type: Array,
      value: [],
    },
  },
  behaviors:[baseBehavior],
  methods:{
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url,'reLaunch')
      }
    },
  },
})