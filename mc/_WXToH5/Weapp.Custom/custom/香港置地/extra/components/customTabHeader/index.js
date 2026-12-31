// components/mc-head/mc-head.js
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    tabData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {
        if (Object.keys(newVal).length > 0) {
          this.data.tabData = newVal
        }
      }
    }
  },

  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    homeUrl: getApp().globalData.homePageUrl,
    tabData: [],
  },

  methods: {

    /**
     * 返回之前的某个页面
     */
    back: function () {
      var that = this;
      //内部强制规定，如果是当前页面是第一页，回退功能将不会回到上一页，将会重置到首页
      if (getCurrentPages().length == 1) { //说明当前是第一页
        common.goRoutePage(that.data.homeUrl, "reLaunch");
      } else {
        wx.navigateBack({
          delta: 1
        })
      }
    },
    tabTap: function (e) {
      let select = e.currentTarget.dataset.select
      let url = e.currentTarget.dataset.url
      if (!select) {
        common.goRoutePage(url);
      }
    },
    stopPageScroll() {
      return;
    }
  }
})