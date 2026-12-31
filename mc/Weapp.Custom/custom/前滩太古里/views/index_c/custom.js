const common = require('../../utils/common.js')
module.exports = Behavior({
  methods: {
    setExpiredBounsTips (e) {
      this.setData({
        expiredBounsTips: e.detail,
      })
    },
    autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
        jifen: getApp().globalData.jifen,
      })
    },
  },
})
