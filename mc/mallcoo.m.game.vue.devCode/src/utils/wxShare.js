/*
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2023-03-22 16:05:33
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-03-22 16:57:23
 */
const wx = require('weixin-js-sdk')
import { isMiniProgram } from './index'
export default async function () {
    if(isMiniProgram() != 2) return
    let url = window.location.href
    if (url.indexOf('#') !== -1) {
      url = url.substring(0, url.indexOf('#'))
    }
    const res = await this.$http({
      url: '/api/home/MP/GetWxConfig',
      data: {
        MallID: this.$route.query.mallId,
        SigUrl: url,
      },
    })
    if (res && res.m === 1) {
      if (!res.d.appid) {
        alert('请配置appId')
        return
      }
      // 通过config接口注入权限验证配置
      wx.config({
        debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
        appId: res.d.appid, // 必填，公众号的唯一标识
        timestamp: res.d.timestamp, // 必填，生成签名的时间戳
        nonceStr: res.d.noncestr, // 必填，生成签名的随机串
        signature: res.d.signature, // 必填，签名
        jsApiList: [
          // 必填，需要使用的JS接口列表
          'updateAppMessageShareData',
          'updateTimelineShareData',
          'scanQRCode',
          'chooseImage',
          'previewImage',
          'uploadImage',
          'openLocation',
          'startSearchBeacons',
          'stopSearchBeacons',
          'onSearchBeacons',
          'chooseCard',
          'addCard',
          'getLocation',
        ],
        openTagList: ['wx-open-launch-weapp'],
      })
    }
  }