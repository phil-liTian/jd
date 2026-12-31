const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      configKey: '',
    },
    //
    onLoad: function(options) {
      if (!options.tpurlkey) {
        common.showToast('未传递第三方链接')
      }
      this.setData({
        configKey: options.tpurlkey,
      })
      var _this = this
      Promise.all([_this.getConfig(), _this.getUserAndMallCard()])
        .then(res => {
          var userInfo = res[1]
          var url = res[0]
          var execStr = /^.+\$\{(.+)\}.+\$\{(.+)\}.*$/
          var parameters = execStr.exec(url)
          for (let i = 1; i < parameters.length; i++) {
            url = url.replace(`\$\{${parameters[i]}\}`, userInfo[parameters[i]])
          }
          common.goRoutePage(url, 'redirectTo')
        })
        .catch(error => {
          common.showToast(error || '网络异常,请重试')
        })
    },
    //显示
    onShow: function() {},
    getConfig: function() {
      var _this = this
      let res = new Promise(function(resolve, reject) {
        var postData = {
          MallID: getApp().globalData.mallId,
          ConfigKey: _this.data.configKey,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
          successCallback: function(res) {
            var ConfigValue = res.d.ConfigValue
            resolve(ConfigValue)
          },
          errorCallback: function(res) {
            reject('未配置第三方链接')
          },
        })
      })
      return res
    },
    //获取用户信息
    getUserAndMallCard: function() {
      let _this = this
      let res = new Promise(function(resolve, reject) {
        var postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
          successCallback: function(res) {
            var userInfo = res.d
            if (!common.isNullOrEmpty(userInfo.CardNo) && !common.isNullOrEmpty(userInfo.Mobile)) {
              userInfo.Mobile = _this.encodeMobile(common.getCookie(siteCommon.Cookie_Mobile))
              // var url=`https://demo-wizarpos-com.mallcoo.co/wizarMallWx/picPointSH/toChooseMrt?gid=M0051&memberId=${userInfo.CardNo}&phone=${userInfo.Mobile}`
              // common.goRoutePage(url,"redirectTo")
              resolve(userInfo)
            } else {
              reject('用户信息错误')
            }
          },
          errorCallback: function(res) {
            reject('用户信息错误')
          },
        })
      })
      return res
    },
    //加密手机号
    encodeMobile: function(str) {
      //加密字符串
      //定义密钥，36个字母和数字
      var key = '0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ'
      var keyLength = key.length //获取密钥的长度
      var a = key.split('') //把密钥字符串转换为字符数组
      var s = '',
        b,
        b1,
        b2,
        b3 //定义临时变量
      for (var i = 0; i < str.length; i++) {
        //遍历字符串
        b = str.charCodeAt(i) //逐个提取每个字符，并获取Unicode编码值
        b1 = b % keyLength //求Unicode编码值得余数
        b = (b - b1) / keyLength //求最大倍数
        b2 = b % keyLength //求最大倍数的于是
        b = (b - b2) / keyLength //求最大倍数
        b3 = b % keyLength //求最大倍数的余数
        s += a[b3] + a[b2] + a[b1] //根据余数值映射到密钥中对应下标位置的字符
      }
      return s //返回这些映射的字符
    },
  }),
)
