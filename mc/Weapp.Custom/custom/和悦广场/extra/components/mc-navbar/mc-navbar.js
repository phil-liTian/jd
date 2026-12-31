// components/mc-head/mc-head.js
var common = require('../../../utils/common.js')

Component({
  options: {
    addGlobalClass: true,
  },
  /**
   * 组件的属性列表
   */
  properties: {
    headData: {
      type: JSON,
      value: null,
    },
    isCategoryContainerSticky: {
      type: Boolean,
      value: true,
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    naviLeftPhotoWidth: 0,
    naviLeftPhotoHeight: 0,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    toSnsSearch () {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/custom/${mallId}/sns/search`)
    },
    menuTap () {
      this.triggerEvent('menutap')
    },
    naviLeftPhotoLoad (e) {
      var width = e.detail.width
      var height = e.detail.height
      this.setData({
        naviLeftPhotoHeight: 30,
        naviLeftPhotoWidth: (width * 30) / height,
      })
    },
    gotoPage: function (e) {
      console.log(JSON.stringify(e.currentTarget))
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
    scanQRCode: function () {
      common.scanQRCode(function (res) {
        // var qrResult = res.result;
        common.checkIntegral(res.result, common)
        // if (qrResult.indexOf("http://p") != -1 && qrResult.indexOf("mallcoo.cn") != -1) {
        //   var s = qrResult.split("?");
        //   if (qrResult.indexOf(".m-t.") != -1) {
        //     qrResult = "https://m-t.mallcoo.cn/a/p/?" + s[1];
        //   } else {
        //     qrResult = "https://m.mallcoo.cn/a/p/?" + s[1];
        //   }
        //   common.goRoutePage(qrResult);
        //   return;
        // }
        // if (qrResult.indexOf("https:") != -1 && qrResult.indexOf("mallcoo.cn/a/p") != -1) {
        //   common.goRoutePage(qrResult);
        //   return;
        // }
        // if (qrResult.indexOf('http://') >= 0 || qrResult.indexOf('https://') >= 0) {
        //   common.goRoutePage(qrResult, "navigateTo", false, true);
        // } else {
        //   var siteDomain_Custom_API = getApp().globalData.domain + "api/custom/";
        //   common.invokeAPI(siteDomain_Custom_API + '/point/qrcode', {
        //     mallid: getApp().globalData.mallId,
        //     fn: qrResult
        //   }, {
        //     successCallback: function(res) {
        //       common.goRoutePage(res.d, "navigateTo", false, true);
        //     }
        //   })
        // }
      })
    },
  },
})
