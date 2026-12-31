const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isFirstIn: true,
      showConfirm: false,
      homeUrl: getApp().globalData.homePageUrl,
    },
    onShow () {
      if(!common.isLogin()) {
        this.setData({
          showConfirm: true,
        })
      }else {
        this.jumpToThird()
      }
    },
    jumpToThird () {
      const {appId, path} = this.options
      const {
        // miniProgram: { envVersion },
      } = wx.getAccountInfoSync()
      wx.navigateToMiniProgram({
        appId: appId,
        // envVersion: envVersion === 'develop' ? 'trial' : envVersion,
        path: decodeURIComponent(path),
        success: () => {
          this.setData({
            showConfirm: false,
          })
          this.backHandler()
        },
        fail: (e) =>{
          this.backHandler()
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
        },
      })
    },
    backHandler () {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.data.prePageUrl)
      if (getCurrentPages().length === 1) {
        // 说明当前是第一页
        common.goRoutePage( this.options.prePageUrl?decodeURIComponent(this.options.prePageUrl): this.data.homeUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      const pages = getCurrentPages()
      this.data.prePageUrl = pages?.[pages.length - 2]?.pageUrl
      if(this.data.prePageUrl) {
        this.pageUrl = this.addQuery(this.pageUrl, {name: 'prePageUrl', value: encodeURIComponent(this.data.prePageUrl)})
      }
    },
    confirmHandler () {
      common.goAuthPage(this.pageUrl)
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })
      this.backHandler()
    },
    addQuery (urlString, {name, value}) {
      const urlParts = urlString.split('?')
      if (urlParts.length > 1) {
        urlParts[1] += `&${name}=${value}`
      } else {
        urlParts[1] = `?${name}=${value}`
      }
      return urlParts.join('?')
    },
  })
)
