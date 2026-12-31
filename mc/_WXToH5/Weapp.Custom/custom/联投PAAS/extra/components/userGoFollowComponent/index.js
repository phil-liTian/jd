import commonBehavior from '../commonBehavior.js'
Component({
  behaviors: [commonBehavior],
  properties: {
   
  },
  data: {
    showOfficialAccount: false
  },
  methods: {
    // 点击关注公众号
    followOfficialAccount() {
      this.setData({
        showOfficialAccount: true
      });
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
