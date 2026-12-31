// views/general/wecom/code/code.js
const master = require("../../../utils/app/master.js");
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')

Page(master.build({
  data: {
    headTitle: '',
    normalTitle: '',
  },
  async onLoad(options) {
    let bynPlugin
    try {
      bynPlugin = await requirePlugin.async('bynPlugin')
      bynPlugin.init({
        customNavigationStyle: true,
        // 必填，须填入必应鸟平台的应用对应的 appKey、appSecret
        appKey: 'ejbmma',
        appSecret: 'e087e5e4a927e2676c4d70af23bdd7ae',
        // wx、openid、outUid, parentUids, icode, inviteCode 的值可以是直接值或返回该值的函数，暂不支持异步
        wx: wx, // 或者 wx: () => wx，就是那个全局变量
        // 必填，String，该用户的微信 openid，用于支付相关业务
        openid() {
          return common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
        },
        // 必填，String 用户标识（一般可以是用户ID），若使用必应鸟多个端的产品（H5、小程序等）并且想打通数据，请保证该值唯一对应
        outUid: () => {
          return getApp().globalData.mallId + common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
        },
        // 可选，用户上级（们）的标识，从左到右层级由高到底，多个则以英文逗号分隔。例：'1,2,3' 1是2的上级，2是3的上级，3是该用户的上级
        parentUids: () => '',
        // 可选，联盟合作模式下推广邀请码
        icode: '',
        // 可选，邀请码
        inviteCode: '',
      })
    } catch (e) {
    }
    wx.redirectTo({
      url: decodeURIComponent(options.url)
    })
  },
}))