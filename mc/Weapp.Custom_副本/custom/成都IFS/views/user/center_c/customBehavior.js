import common from '../../../utils/common'
module.exports = Behavior({
  data: {
    userLogged: false,
  },
  methods: {
    autologinCallback () {
      /* 已经登录 */
      this.setData({
        userLogged: common.isLogin(),
      })
    },

    customOnShow () {},
    openProtocolHandler () {
      common.goRoutePage('https://mallcoo.cn/a/user/10248/Register?#p=agreement')
    },
  },
})
