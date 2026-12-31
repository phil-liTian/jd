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
    current: 0,
  },
  lifetimes: {
    attached() {},
    ready() {},
  },
  pageLifetimes: {},
  methods: {
    swipChange(e) {
      const current = e.detail.current
      this.setData({
        current,
      })
    },
    slideLeft() {
      let { current, list } = this.data
      if (current === 0) {
        this.setData({
          current: list.length - 1,
        })
      } else {
        current--
        this.setData({
          current,
        })
      }
    },
    slideRight() {
      let { list, current } = this.data
      if (current === list.length - 1) {
        this.setData({
          current: 0,
        })
      } else {
        current++
        this.setData({
          current,
        })
      }
    },
    // 跳转页面
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
  },
})
