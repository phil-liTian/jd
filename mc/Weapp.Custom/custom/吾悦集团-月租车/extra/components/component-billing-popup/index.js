/*
 * @Author: your name
 * @Date: 2022-02-08 12:04:01
 * @LastEditTime: 2022-02-25 10:59:27
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\component-billing-popup\index.js
 */
import common from '../common'
Component({
  properties: {},
  data: {
    flag: false,
    wrapAnimate: 'wrapAnimate',
    bgOpacity: 0,
    frameAnimate: 'frameAnimate',
    lists: [
      {
        img: 'https://i1.mallcoo.cn/sp_mall/7820p7b3-1c0a-40c6-9606-cb3f3d4a36a1.png',
        name: '申请开票',
        url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wyyzc/billingList`,
      },
      {
        img: 'https://i1.mallcoo.cn/sp_mall/7b28p8e3-7eba-42e1-9e2d-a1915ca175d8.png',
        name: '开票历史',
        url: `${getApp().globalData.domain}a/invoicecenter/${getApp().globalData.mallId}/Invoice/List`,
      },
    ],
  },
  // eslint-disable-next-line no-dupe-keys
  properties: {
    showPopup: {
      type: Boolean,
      value: false,
      observer: function(v) {
        this.setData({
          flag: v,
        })
      },
    },
    frameTitle: {
      type: String,
      value: '标题',
    },
  },

  methods: {
    ...common.methods,
    showFrame() {
      this.setData({ flag: true, wrapAnimate: 'wrapAnimate', frameAnimate: 'frameAnimate' })
    },
    hideFrame() {
      const that = this
      that.setData({ wrapAnimate: 'wrapAnimateOut', frameAnimate: 'frameAnimateOut' })
      setTimeout(() => {
        that.setData({ flag: false })
      }, 400)
    },
    catchNone() {
      //阻止冒泡
    },
    _showEvent() {
      this.triggerEvent('showEvent')
    },
    _hideEvent() {
      this.triggerEvent('hideEvent')
    },
    goRoute(e) {
      this.hideFrame()
      this.tapProxy(e)
    },
  },
})
