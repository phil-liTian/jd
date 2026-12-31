import commonBehavior from '../commonBehavior.js'
const common = require('../../../utils/common.js')

Component({
  behaviors: [commonBehavior],
  properties: {
    data: {}
  },
  data: {
    showFollow: true,
    showOfficialAccount: false,
  },
  methods: {
    closeFollow() {
      this.setData({
        showFollow: false,
      })
    },

    // 点击关注公众号（longpress=1表示可以长按识别，该链接是从后台管理配置的：https://mp.ltzxgl.com.cn/CustomPageItem/CustomPageItemList/）
    followOfficialAccount() {
      // console.log('pageJson', this.data)
      const globalData = getApp().globalData;
      const htmlUrl = this.data?.data?.Html;
      let gotoUrl = htmlUrl || `${globalData.domain}/a/view/${globalData.mallId}/page/index?id=100000036&longpress=1`
      gotoUrl = gotoUrl.replace(/&amp;/g, '&');
      common.goRoutePage(gotoUrl);
    },
    // 组件加载成功
    onOfficialAccountLoad() {
      console.log('公众号组件加载成功');
    },

    // 组件加载失败
    onOfficialAccountError(e) {
      console.log('公众号组件加载失败', e);
      this.setData({
        showOfficialAccount: false
      });
      wx.showToast({
        title: '公众号组件加载失败，请稍后重试',
        icon: 'none'
      });
    }
  },
})