/*
 * @Author: your name
 * @Date: 2022-01-27 15:05:57
 * @LastEditTime: 2022-02-16 20:51:27
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\car-manage\index.ts
 */
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { getBlackCardInfo } from '../../extra/apis/card/index'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/xtd/blackcard',
        _signid: 0,
        _tit: '黑金卡',
      },
      scrollHeight: getApp().globalData.windowHeight,
      headBarHeight: getApp().globalData.statusBarHeight + 44,
      blackCardInfo: {},
    },
    onLoad: function(option) {
      this.getBlackCardInfo()
    },
    async getBlackCardInfo() {
      const res = await getBlackCardInfo()
      if(Array.isArray(res?.d?.BannerList)) {
        res.d.BannerList.forEach(banner => {
          banner.photo = common.formatImgUrl(banner.Picture)
        })
      }
      if(Array.isArray(res?.d?.IconList)) {
        res.d.IconList.forEach(icon => {
          icon.photo = common.formatImgUrl(icon.Picture, 80, 80, 3, 100, '_raw')
        })
      }
      this.setData({
        blackCardInfo: res?.d || {}
      })
    },
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.type || 'navigateTo')
      }
    },
    //打电话
    freeTell: function(){
      if (!this.data.blackCardInfo?.IsBlackCard || !this.data.blackCardInfo?.ServicePhone) {
        common.showToast('仅限黑金卡用户使用')
        return
      }
      wx.makePhoneCall({
        phoneNumber: this.data.blackCardInfo.ServicePhone+''
      })
    },
    gotoUserInfo: function () {
      let userinfoUrl = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/center' //跳转链接
      common.goRoutePage(userinfoUrl)
    },
    onShow: async function() {
      
    },
    onReady: function() {},
  }),
)
