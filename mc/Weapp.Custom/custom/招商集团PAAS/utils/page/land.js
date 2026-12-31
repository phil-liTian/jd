const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const { deepDecodeURIComponent } = require('../../utils/util/util.js')
const { runLandInterceptors } = require('../../utils/page/landInterceptors.js')

exports.page = function() {
  return Page({
    data: {
      url: '',
      postData: {},
    },

    onUnload() {},
    onHide() {},

    onShow: function() {},
    /**
     * 如果options中包含options.__direct,将会直接使用h5打开页面，
     * 否则需要经过当前小程序的route，判断是否有原生承载
     */
    onLoad: async function(options = {}) {
      const self = this
      this.setData({
        options,
      })
      try {
        const intercepted = await runLandInterceptors(options)
        if (intercepted) {
          common.logInfo(`land-options:${JSON.stringify(options)}`, 1)
          return
        }
      } catch (error) {
        common.logError(`land-interceptors:${error?.message || error}`, 1)
      }
      const newUrlRegex = /a\/code\/v2(?!pos)\/\d+\/(\d+)\/(\d+)/
      let url = ''

      if (options.url) {
        url = deepDecodeURIComponent(options.url)
      } else if (options.q) {
        url = deepDecodeURIComponent(options.q)
      } else if (options.scene) {
        url = decodeURIComponent(options.scene)
      }

      if (url && newUrlRegex.test(url)) {
        await common.handleNewUrlFormat(url)
        return
      }
      if (options && options.url) {
        if (options.__direct) {
          let decodeUrl = url
          //招商游戏分享落地问题fix
          if (url.includes('zssk.eqxiu.cn/v')) {
            common.goRoutePage(url,'reLaunch',true)
            return
          }
          this.setData({
            url: decodeUrl,
          })
        } else {
          var currentUrl = url
          await this.matchUrlMid(url)
          if (currentUrl.startsWith('/a/')) {
            currentUrl = getApp().globalData.domain + currentUrl.substr(1)
          }
          common.saSetUtmData(currentUrl)
          common.goRoutePage(currentUrl, 'redirectTo')
          return false
        }
      } else if (options && options.q) {
        const q = url
        //如果是外面的参数，修改mallid ，从参数q中获取
        // 带参二维码
        if (q.includes('//weixin.qq.com/q/')) {
          common.invokeAPI(
            `${api.ApiRootUrl_Home}pqr/getminiprogrampath`,
            {
              MallID: 10008,
              Prefix: q,
            },
            {
              successCallback: async function(res) {
                if (res.m === 1) {
                  await self.matchUrlMid(res.d.Path)
                  fn(res.d.Path)
                }
              },
            }
          )
        } else {
          await self.matchUrlMid(q)
          fn(q)
        }
        function fn(path) {
          var weixinadinfo = options.weixinadinfo
          var wxaid = null
          if (weixinadinfo) {
            var weixinadinfoArr = weixinadinfo.split('.')
            wxaid = weixinadinfoArr[0]
          }
          common.saSetUtmData(wxaid ? path + '&wxaid=' + wxaid : path)
          common.goRoutePage(path, 'reLaunch')
        }
      } else if (options && options.scene) {
        //为了兼容小程序码，提供短域名支持
        //scene 最大32个可见字符，只支持数字，大小写英文以及部分特殊字符
        //10008/tuan/detail?tid=66071&gid=235
        //如果是外面的参数，修改mallid ，从参数q中获取
        var urlMatch = url
        let urlM = new RegExp('/a\\/liteapp\\/\\d*\\/short\\/\\d*', 'i').exec(urlMatch)
        if (!common.isNullOrEmpty(urlMatch) && urlM) {
          this.handleShortURL(urlMatch, options)
        } else {
          this.handleNormalURL(urlMatch, options)
        }
      } else {
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      }
    },
    // 匹配url mid（兼容旧版H5、v站点）
    async matchUrlMid(url) {
      if (common.isLocalDomain(url)) {
        const urlRegex = /(?:^\/|\/[^?]*)(\d{5})/
        // https://{domain}/v/view/survey/Index?mid=10700&wid=UZBZJvDo3xx
        const urlRegex2 = /\/v\/.*mid=(\d{5})/
        var collect = deepDecodeURIComponent(url).match(urlRegex)
        var collect1 = deepDecodeURIComponent(url).match(urlRegex2)
        var tempMallId = undefined
        if (collect && collect.length > 1) {
          tempMallId = parseInt(collect[1])
          getApp().globalData.notSwitchMallByLocation = true
        }
        if (collect1 && collect1.length > 1) {
          tempMallId = parseInt(collect1[1])
          getApp().globalData.notSwitchMallByLocation = true
        }
      }
      const urlRegex3 = /mcmid=(\d{5})/
      var collect3 = deepDecodeURIComponent(url).match(urlRegex3)
      if (collect3 && collect3.length > 1) {
        tempMallId = parseInt(collect3[1])
        getApp().globalData.notSwitchMallByLocation = true
      }
      //兼容集团版，添加直接入口更新缓存中的mallid
      return new Promise(resolve => {
        if (tempMallId && +tempMallId != getApp().globalData.mallId) {
          getApp().setMallId(tempMallId)
          common.setCookie('selectMallId', tempMallId)
          return common.switchMall(resolve, url)
        }
        resolve()
      })
    },
    async handleNormalURL(urlMatch, options) {
      await this.matchUrlMid(urlMatch)
      const collect = urlMatch.match(/\/(\d{5})(?!\w)/)
      // 集团版会员卡短链中带0表示任意当前mid
      const collect1 = urlMatch.match(/\/(\d)(?!\w)/)
      if (collect && collect1?.[1] !== '0') {
        const mid = collect[1]
        getApp().setMallId(mid)
        //兼容集团版，添加直接入口更新缓存中的mallid
        common.setCookie('selectMallId', mid)
      } else if (urlMatch.includes('/0/')) {
        urlMatch = urlMatch.replace('/0/', `/${getApp().globalData.mallId}/`)
      }
      common.saSetUtmData(urlMatch)
      if (urlMatch.indexOf('views/') === 0 || urlMatch.indexOf('pages/') === 0) {
        wx.reLaunch({
          url: '/' + urlMatch,
        })
        return
      }
      common.goRoutePage(urlMatch, 'reLaunch')
    },
    handleShortURL(url, options) {
      let self = this
      var mallLogoUrl = `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCodeOrign`
      var collect = url.match(/\d+/gi)
      var tempMallId = parseInt(collect[0])
      var keyStr = parseInt(collect[1])
      var postData = {
        MallId: tempMallId,
        Key: keyStr,
      }
      common.invokeAPI(mallLogoUrl, postData, {
        successCallback: function(res) {
          if (!!res && !!res.d && !!res.d.OrignText) {
            let t = res.d.OrignText
            let deCodeTxt = t
            if (t.indexOf('https%3A%2F') !== 0) {
              t = encodeURIComponent(res.d.OrignText)
            } else {
              deCodeTxt = decodeURIComponent(deCodeTxt)
            }
            options.scene = t
            self.handleNormalURL(deCodeTxt, options)
          }
        },
        errorCallback: function(res) {
          self.handleNormalURL(url, options)
        },
      })
    },
    //网页向小程序 postMessage时
    bindmessage: function(options) {
      if (options && options.detail && options.detail.data) {
        if (options.detail.data.length > 0) {
          this.data.postData = options.detail.data[options.detail.data.length - 1]
        }
      }
    },

    onShareAppMessage(options) {
      //如果页面post数据过来
      if (this.data.postData && this.data.postData.path) {
        var currentPostData = {}
        currentPostData.title = this.data.postData.title
        currentPostData.path = common.getShareUrl(this.data.postData.path)
        currentPostData.imageUrl = this.data.postData.imageUrl
        return currentPostData
      }

      let webViewUrl = options.webViewUrl
      let uid = common.getUid()
      const suidStr = 'suid'
      if (webViewUrl.indexOf('?') != -1) {
        if (webViewUrl.indexOf(suidStr) != -1) {
          var suidValue = common.getQueryString(webViewUrl, suidStr)
          if (!common.isNullOrEmpty(uid)) {
            webViewUrl = webViewUrl.replace(suidStr + '=' + suidValue, suidStr + '=' + uid)
          }
        } else {
          if (!common.isNullOrEmpty(uid)) {
            webViewUrl += '&' + suidStr + '=' + uid
          }
        }
      } else {
        if (!common.isNullOrEmpty(uid)) {
          webViewUrl += '?' + suidStr + '=' + uid
        }
      }
      var share = common.getShareUrl(webViewUrl)
      return {
        path: share,
      }
    },
    loadError: function(e) {
      var error = (e && e.detail) || '网页运行出错'
      common.logError(error, 3)
    },
    bindload: function(e) {
      this.pageUrl = e && e.detail && e.detail.src
      var sa = require('../../utils/statistics/wxSA.js')
      sa.webView(this.pageUrl)
    },
  })
}
