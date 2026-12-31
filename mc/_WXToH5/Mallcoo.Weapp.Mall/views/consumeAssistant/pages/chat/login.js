/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2024-03-29 20:02:27
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-04-09 14:53:08
 */
import wfc from '../../wfc/client/wfc'
import common from '../../../../utils/common'
const siteCommon = require('../../../../utils/config/site.js')
export default {
  debounce(fn, delay = 500) {
    let timer = null

    return function(...args) {
      const self = this

      if (timer) {
        clearTimeout(timer)
        timer = null
      }

      timer = setTimeout(() => {
        fn.apply(self, args)
      }, delay)
    }
  },
  throttle(fn, interval = 500) {
    let timer = null
    let lastTime = 0

    return function(...args) {
      const context = this
      const currentTime = Date.now()

      // 如果是第一次调用或者距离上次执行超过了时间间隔
      if (!lastTime || currentTime - lastTime >= interval) {
        fn.apply(context, args)
        lastTime = currentTime
      } else {
        // 取消上一次定时器
        clearTimeout(timer)

        // 设置定时器，确保interval时间内一定会执行一次
        timer = setTimeout(() => {
          fn.apply(context, args)
          lastTime = Date.now()
        }, interval - (currentTime - lastTime))
      }
    }
  },
  login() {
    return new Promise((resolve, reject) => {
      wfc.init()
      common.getLigthUID(async () => {
        let code = await common.getcodeSync()
        const accountInfo = wx.getAccountInfoSync()
        const appId = accountInfo.miniProgram.appId
        console.log('AppID:', appId)
        console.log(wfc.getClientId('wx'), '>>>>>', code)
        let data = {
          clientId: wfc.getClientId('wx'),
          mallId: getApp().globalData.mallId,
          platform: 6,
          uuid:
            common.getCookie(siteCommon.Cookie_LightUID) && common.getCookie(siteCommon.Cookie_LightUID) !== 'undefined'
              ? common.getCookie(siteCommon.Cookie_LightUID)
              : null,
          version: '2.0',
          code,
          appId,
        }
        let conversation = wx.getStorageSync('conversation')
        let lineMallId = wx.getStorageSync('lineMallId')
        let uid = common.getCookie('_uid')
        if (wfc.getConnectionStatus() == 1 && lineMallId == getApp().globalData.mallId && lineMallId && getApp().globalData.assistantUserUidStatus === uid) {
          console.log('已经在连接状态')
          console.log(conversation)
          resolve(conversation)
          return
        }
        console.log('login start')
        common.invokeAPI(getApp().globalData.domain + 'api/assistantstd/user/imLoginToGroup', data, {
          successCallback: res => {
            if (res.m === 1 && res.d && res.d.bizCode == 1) {
              console.log('login success')
              let loginResult = res.d.data
              let userId = loginResult.userId
              let token = loginResult.token
              let conversationData = {
                type: loginResult.type,
                line: getApp().globalData.mallId,
                conversationType: loginResult.type,
                target: loginResult.targetId,
              }
              getApp().globalData.assistantConversationData = conversationData // 有uuid是用户，没有则是游客
              let conversation = JSON.stringify(conversationData)
              console.log('userId', userId, 'token', token)
              wfc.connect(userId, token, 'wx')
              wx.setStorage({
                key: 'userId',
                data: userId,
              })
              wx.setStorage({
                key: 'token',
                data: token,
              })
              wx.setStorage({
                key: 'conversation',
                data: conversation,
              })
              wx.setStorage({
                key: 'lineMallId',
                data: data.mallId,
              })
              // 缓存下用户状态
              getApp().globalData.assistantUserUidStatus = uid // 有uuid是用户，没有则是游客
              resolve(conversation)
            } else {
              console.log('login failed')
              wx.hideLoading()
              wx.showModal({
                title: '提示',
                content: res.d.msg || '登录失败',
              })
            }
          },
        })
      })
    })
  },
}
