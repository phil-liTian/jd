const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      configKey:'' //WeApp_ToHandsFree
    },
    //https://m.mallcoo.cn/a/custom/10008/Common/ToThirdParty?tpurlkey=WeApp_ToHandsFree 
    //配置：https://hfs-p66-h5-test.hanglung.com.cn/#/?cardNo=${CardNo}
    //https://hfs-p66-h5-hanglung-com-cn.mallcoo.co/?cardNo=${CardNo}
    onLoad: function(options) {
      if(!options.tpurlkey)
      {
        common.showToast('未传递第三方链接')
      }
      this.setData({
        configKey:options.tpurlkey
      })
      var _this=this;
      Promise.all([_this.getConfig(),_this.getUserAndMallCard()]).then((res)=>{
        var userInfo=res[1]
        var url=res[0]
        var execStr=/^.+\$\{(.+)\}.*$/;
        var parameters=execStr.exec(url);
        if(parameters != null && parameters.length >= 2){
          // for (let i = 1; i < parameters.length; i++) {
          //   url= url.replace(`\$\{${parameters[i]}\}`, userInfo[parameters[i]]);
          // }
          url = url.replace(`\$\{${parameters[1]}\}`, userInfo[parameters[1]])
        }
        common.goRoutePage(url,"redirectTo")
      }).catch(error => {
        common.showToast(error||"网络异常,请重试")
      })
    },
    //显示
    onShow: function() {},
    getConfig:function(){
      var _this=this;
      let res=new Promise(function(resolve, reject){
        var postData = {
          MallID: getApp().globalData.mallId,
          ConfigKey: _this.data.configKey
          }
          common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
            successCallback: function (res) {
                var ConfigValue = res.d.ConfigValue;
                resolve(ConfigValue)
            },
            errorCallback: function (res) {
              reject('未配置第三方链接')
            }
        });
      });
      return res;
    },
    //获取用户信息
    getUserAndMallCard: function() {
      let _this = this;
      let res=new Promise(function(resolve, reject) {
        var postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
          successCallback: function(res) 
          {
            var userInfo=res.d
            if(!common.isNullOrEmpty(userInfo.CardNo))
            { 
              // var url=`https://demo-wizarpos-com.mallcoo.co/wizarMallWx/picPointSH/toChooseMrt?gid=M0051&memberId=${userInfo.CardNo}&phone=${userInfo.Mobile}`
              // common.goRoutePage(url,"redirectTo")
               resolve(userInfo)
            }else{
              reject('用户信息错误')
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
