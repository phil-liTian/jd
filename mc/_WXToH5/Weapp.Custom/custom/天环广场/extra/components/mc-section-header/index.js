const common = require('../../../utils/common.js')

Component({
  properties: {
    title: {
      type: String,
      value: '',
    },
    moreUrl: {
      type: String,
      value: '',
    },
  },
  methods: {
    goMore () {
      const url = this.properties.moreUrl
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', url)
      if (url) common.goRoutePage(url)
    },
  },
})
