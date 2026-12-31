const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      tpURL:"",
    },
    //https://m.mallcoo.cn/a/custom/10008/Common/ToThirdParty?tpurl=URI编码后地址 
    //https://hfs-p66-h5-test.hanglung.com.cn/#/?cardNo=${CardNo}
    onLoad: function(options) {
      if(!options.tpurl)
      {
        common.showToast('未传递第三方链接')
      }
      var _this=this;
      _this.setData({
        tpURL: decodeURIComponent(options.tpurl)
      })
      console.log("第三方链接：" + _this.data.tpURL)
      Promise.all([_this.getUserAndMallCard()]).then((res)=>{
        var url = _this.data.tpURL
        var userInfo=res[0]
        // var execStr= /\$\{(.+?)\}/gi;
        var execStr = /^.+\$\{(.+)\}.*$/
        var parameters=url.match(execStr);
        if(parameters != null && parameters.length >= 2){
          url = url.replace(`\$\{${parameters[1]}\}`, userInfo[parameters[1]])
          console.log("有卡号：" + url)
          common.goRoutePage(url,"redirectTo")
        }else{
          url= url.replace(`\$\{CardNo\}`, "");
          console.log("无卡号：" + url)
          common.goRoutePage(url,"redirectTo")
        }
      }).catch(error => {
        console.log(error)
        var url = _this.data.tpURL
        url= url.replace(`\$\{CardNo\}`, "");
        console.log("无卡号：" + url)
        common.goRoutePage(url,"redirectTo")
      })
    },
    //显示
    onShow: function() {},
    //获取用户信息
    getUserAndMallCard: function() {
      let res=new Promise(function(resolve, reject) {
        // if(!common.isLogin()){
        //   reject('未登录')
        // }
        var postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
          successCallback: function(res) 
          {
            var userInfo=res.d
            if(!common.isNullOrEmpty(userInfo.CardNo))
            { 
              // var url=`https://demo-wizarpos-com.mallcoo.co/wizarMallWx/picPointSH/toChooseMrt?gid=M0051&memberId=${CardNo}&phone=${Mobile}`
              // common.goRoutePage(url,"redirectTo")
               resolve(userInfo)
            }else{
              reject('用户信息错误,无卡号')
            }
          },
          errorCallback: function(res) {
            reject('用户信息错误')
          }
        });
      })
      return res
    },
  }
))
