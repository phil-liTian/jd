const baseBehavior = require('../../../utils/behavior/baseBehavior.js')

Component({
  properties: {
    config: {
      type: JSON,
      value: null,
    },
    ua_page: {
      type: String,
      value: '',
    },
    idx: {
      type: Number,
      value: 0,
    },
  },
  behaviors: [baseBehavior],
  data: {
    currentIdex: '',
  },
  methods: {
    swiperChange (e) {
      this.setData({
        currentIdex: e.detail.current,
      })
    },
    gotoPage: function (e) {
      console.log(JSON.stringify(e.currentTarget))
      const route = require('../../../utils/route/route.js')
      route.goRoutePage(e.currentTarget.dataset.url)
    },
  },
})
