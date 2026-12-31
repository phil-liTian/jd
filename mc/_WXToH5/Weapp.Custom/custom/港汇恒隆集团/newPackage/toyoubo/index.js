const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      isShowModalOauth:false,
      isShowModalNotCard:false,
      title:"",
      thridAppID:"",
      thridPath:"",
    },
    onShow:function(){
      let _this=this
      Promise.all([_this.getConfig(),_this.GetMallCard()]).then((res)=>{
        var config=res[0]
        var cardTypeID=res[1]
        if(config.CardIds.indexOf(cardTypeID)>-1){
           _this.setData({
            isShowModalOauth:true,
            thridAppID:config.AppID,
            thridPath:config.Path
           })
        }else{
          _this.setData({
            title:config.Title,
            isShowModalNotCard:true
         })
        }
      }).catch(error => {
        _this.setData({
           title:error||"网络异常,请重试",
           isShowModalNotCard:true
        })
      })
    },
    //取消
    btnCancel:function(){
      common.goRoutePage(getApp().globalData.homePageUrl, "redirectTo");
    }
    ,
    btnConfirm:function(){
      let _this=this;
      console.log(_this.data.thridAppID,_this.data.thridPath)
      wx.navigateToMiniProgram({
        appId:_this.data.thridAppID,
        path: _this.data.thridPath,
        success(res) {
          _this.btnCancel()
        }
      })
    },
    //获取用户信息
    GetMallCard: function() {
      let _this = this;
      let res=new Promise(function(resolve, reject) {
        var postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetMallCard', postData, {
          successCallback: function(res) 
          {
            if(res && res.d && res.d.CardNo && !common.isNullOrEmpty(res.d.CardNo)){
              resolve(res.d.CardTypeID)
            }else 
            {
              common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(_this.pageUrl)}`, "redirectTo")
              reject(0)
            }
          },
          errorCallback: function(res) {
            resolve(0)
          }
        });
      })
      return res
    },
    getConfig:function(){
      var _this=this;
      let res=new Promise(function(resolve, reject){
        var postData = {
          MallID: getApp().globalData.mallId,
          ConfigKey: "HL_YouBo"
          }
          common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
            successCallback: function (res) {
                var ConfigValue = res.d.ConfigValue;
                resolve(JSON.parse(ConfigValue))
            },
            errorCallback: function (res) {
              reject('未配置第三方小程序')
            }
        });
      });
      return res;
    },
  }))