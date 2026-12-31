const suidStr = 'suid'
const { removeWxOpenId } = require('../../utils/util/util.js')
const Map = require('./map.js')



Page({
  data: {
    url: '',
    postData: {},
  },

  onUnload () {
    Map.closeBeacon.call(this)
    wx.removeStorageSync('onLine')
    wx.removeStorageSync('underLine')
  },
  onHide () {
    Map.closeBeacon.call(this)
    wx.removeStorageSync('onLine')
    wx.removeStorageSync('underLine')
  },

  onShow: function () {
  },
  /**
   * 如果options中包含options.__direct,将会直接使用h5打开页面，
   * 否则需要经过当前小程序的route，判断是否有原生承载
   */
  getIsShow (e) {
    this.data.nextPromiseResolve(e.detail)
  },
  onLoad: async function (options = {}) {
    const isShowNewModal = await new Promise(resolve => {
      this.data.nextPromiseResolve = resolve
    })
    if(isShowNewModal) {
      return
    }

    var _this = this
    var common = require('../../utils/common.js')
    this.setData({
      options,
    })
    if (options && options.url) {
      if (options.__direct) {
        let decodeUrl = decodeURIComponent(options.url)
        if (!decodeUrl.includes('a/map')) {
          _this.setData({
            url: decodeUrl,
          })
        } else {
          Map.init.call(this, decodeUrl)
        }
      } else {
        var common = require('../../utils/common.js')
        const urlRegex = /\/([\d]{5})[^?]*(\?(.*))?/
        var collect = decodeURIComponent(options.url).match(urlRegex)
        if (collect && collect.length > 2) {
          var tempMallId = parseInt(collect[1])
          getApp().setMallId(tempMallId)
          // 兼容集团版，添加直接入口更新缓存中的mallid
          common.setCookie('selectMallId', collect[1])
          common.setCookie('directMallID', collect[1])
        }

        var currentUrl = decodeURIComponent(options.url)
        if (currentUrl.startsWith('/a/')) {
          currentUrl = getApp().globalData.domain + currentUrl.substr(1)
        }
        if (options.room_id) {
          common.goRoutePage(`${decodeURIComponent(options.url)}&room_id=${options.room_id}`, 'redirectTo')
        } else {
          common.goRoutePage(currentUrl, 'redirectTo')
        }
        return false
      }
    } else if (options && options.q) {
      const q = decodeURIComponent(options.q)
      const common = require('../../utils/common.js')
      // 如果是外面的参数，修改mallid ，从参数q中获取
      const urlRegex = /\/([\d]{5})[^?]*(\?(.*))?/
      // 带参二维码
      if (q.includes('//weixin.qq.com/q/')) {
        var api = require('../../utils/config/api.js')
        common.invokeAPI(`${api.ApiRootUrl_Home}pqr/getminiprogrampath`, {
          'MallID': 10008,
          'Prefix': q,
        }, {
          successCallback: function (res) {
            if (res.m === 1) {
              fn(res.d.Path)
            }
          },
        })
      } else {
        fn(q)
      }

      function fn (path) {
        var collect = path.match(urlRegex)
        if (collect && collect.length > 2) {
          var tempMallId = parseInt(collect[1])
          getApp().setMallId(tempMallId)
          // 兼容集团版，添加直接入口更新缓存中的mallid
          common.setCookie('selectMallId', collect[1])
          common.setCookie('directMallID', collect[1])
        }
        if (options.room_id) {
          common.goRoutePage(`${path}&room_id=${options.room_id}`, 'reLaunch')
        } else {
          var weixinadinfo = options.weixinadinfo
          var wxaid = null
          if (weixinadinfo) {
            var weixinadinfoArr = weixinadinfo.split('.')
            wxaid = weixinadinfoArr[0]
          }
          common.saSetUtmData(wxaid ? `${path}&wxaid=${wxaid}` : path)
          common.goRoutePage(path, 'reLaunch')
        }
      }
    } else if (options && options.scene) { // 为了兼容小程序码，提供短域名支持
      // scene 最大32个可见字符，只支持数字，大小写英文以及部分特殊字符
      // 10008/tuan/detail?tid=66071&gid=235
      var common = require('../../utils/common.js')
      // 如果是外面的参数，修改mallid ，从参数q中获取
      var urlMatch = decodeURIComponent(options.scene)
      let urlM = new RegExp('/a\\/liteapp\\/\\d*\\/short\\/\\d*', 'i').exec(urlMatch)
      if (!common.isNullOrEmpty(urlMatch) && urlM) {
        _this.handleShortURL(urlMatch, options)
      } else {
        _this.handleNormalURL(urlMatch, options)
      }

    } else {
      var common = require('../../utils/common.js')
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    }
  },

  handleNormalURL (urlMatch, options) {
    var common = require('../../utils/common.js')
    const collect = urlMatch.match(/\/(\d{5})(?!\w)/)
    if (collect) {
      const mid = collect[1]
      getApp().setMallId(mid)
      // 兼容集团版，添加直接入口更新缓存中的mallid
      common.setCookie('selectMallId', mid)
      common.setCookie('directMallID', mid)
    }
    common.goRoutePage(decodeURIComponent(options.scene), 'reLaunch')
  },
  handleShortURL (url, options) {
    let self = this
    var api = require('../../utils/config/api.js')
    var common = require('../../utils/common.js')
    var mallLogoUrl = `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCodeOrign`
    var collect = url.match(/\d+/gi)
    var tempMallId = parseInt(collect[0])
    var keyStr = parseInt(collect[1])
    var postData = {
      MallId: tempMallId,
      Key: keyStr,
    }
    common.invokeAPI(mallLogoUrl, postData, {
      successCallback: function (res) {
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
      errorCallback: function (res) {
        self.handleNormalURL(url, options)

      },
    }
    )
  },
  // 网页向小程序 postMessage时
  bindmessage: function (options) {
    if (options && options.detail && options.detail.data) {
      if (options.detail.data.length > 0) {
        this.data.postData = options.detail.data[options.detail.data.length - 1]
      }
    }
  },

  onShareAppMessage (options) {
    var common = require('../../utils/common.js')
    // 如果页面post数据过来
    if (this.data.postData && this.data.postData.path) {
      var currentPostData = {}
      currentPostData.title = this.data.postData.title
      currentPostData.path = common.getShareUrl(this.data.postData.path)
      currentPostData.imageUrl = this.data.postData.imageUrl
      // this.data.postData.path = common.getShareUrl(this.data.postData.path);
      return currentPostData
    }

    let webViewUrl = options.webViewUrl
    console.log(`url1= ${webViewUrl}`)
    let uid = common.getUid()
    if (webViewUrl.indexOf('?') != -1) {
      if (webViewUrl.indexOf(suidStr) != -1) {
        var suidValue = common.getQueryString(webViewUrl, suidStr)
        if (!common.isNullOrEmpty(uid)) {
          webViewUrl = webViewUrl.replace(`${suidStr}=${suidValue}`, `${suidStr}=${uid}`)
        }
      } else {
        if (!common.isNullOrEmpty(uid)) {
          webViewUrl += `&${suidStr}=${uid}`
        }
      }
    } else {
      if (!common.isNullOrEmpty(uid)) {
        webViewUrl += `?${suidStr}=${uid}`
      }
    }
    console.log(`url2= ${webViewUrl}`)
    var share = common.getShareUrl(webViewUrl)
    console.log('webview',webViewUrl)
    console.log('share',share)

    const isonLine = webViewUrl.indexOf('onLine')
    const isunderLine = webViewUrl.indexOf('underLine')

    // console.log('isonLine',isonLine)

    // console.log('isunderLine',isunderLine)
    const onLine = wx.getStorageSync('onLine')
    console.log('onLine',onLine)


    if (onLine || isonLine != -1) {
      const onlineurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/nftOnline`

      share = `/pages/index/index?q=${encodeURIComponent(onlineurl)}`
      wx.removeStorageSync('onLine')
    }

    console.log('share------',share)
    const underLine = wx.getStorageSync('underLine')
    console.log('underLine',underLine)

    if (underLine ||isunderLine != -1 ) {
      const unlineurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/nftUnderline`
      share = `/pages/index/index?q=${encodeURIComponent(unlineurl)}`
      wx.removeStorageSync('underLine')
    }
    return {
      path: share,
    }
  },
  getMallId: function (url) {
    return url.match(/mallcoo\.cn[^\?]*([\d]{5})/i)[1]
  },
  loadError: function (e) {
    var common = require('../../utils/common.js')
    var error = (e && e.detail) || '网页运行出错'
    common.logError(error, 3)
  },
  bindload: function (e) {
    this.pageUrl = e && e.detail && e.detail.src
    var sa = require('../../utils/statistics/wxSA.js')
    sa.webView(this.pageUrl)
  },
})
