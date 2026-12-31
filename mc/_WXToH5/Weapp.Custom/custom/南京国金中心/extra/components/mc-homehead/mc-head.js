// components/mc-head/mc-head.js
import common from '../../../utils/common.js';

Component({
  options: {
    addGlobalClass: true,
  },
  externalClasses: ['my-class'],
  properties: {
    //标题
    title: {
      type: String,
      value: ''
    }
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44 + 56),
    homeUrl: getApp().globalData.homePageUrl
  },

  methods: {
  }
})