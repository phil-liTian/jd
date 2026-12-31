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
      thirdAppID:"",
      thirdPath:"",
      thirdUrl:"",
    },
    onShow:function(){
      let _this=this
      Promise.all([_this.getConfig(),_this.GetMallCard()]).then((res)=>{
        var config=res[0]
        var cardInfo=res[1]
        if(config.CardIds != null && config.CardIds.length > 0){
          if(config.CardIds.indexOf(cardInfo.cardTypeID)>-1){
            var h5url = config.H5URL;
            if(!common.isNullOrEmpty(h5url)){
              var execStr = /^.+\$\{(.+)\}.*$/;
              var parameters = execStr.exec(config.H5URL);
              if(parameters != null){
                for (let i = 1; i < parameters.length; i++) {
                  h5url= h5url.replace(`\$\{${parameters[i]}\}`, cardInfo[parameters[i]]);
                }
              }
            }
  
             _this.setData({
              isShowModalOauth:false,// 提示，不用弹；
              thirdAppID:config.AppID,
              thirdPath:config.Path + "" + cardInfo.cardNo,
              thirdUrl: h5url
             })
           _this.btnConfirm();

          }else{
            _this.setData({
              title:config.Title,
              isShowModalNotCard:true
           })
          }
        }else{
          var h5url = config.H5URL;
          if(!common.isNullOrEmpty(h5url)){
            var execStr = /^.+\$\{(.+)\}.*$/;
            var parameters = execStr.exec(config.H5URL);
            if(parameters != null){
              for (let i = 1; i < parameters.length; i++) {
                h5url= h5url.replace(`\$\{${parameters[i]}\}`, cardInfo[parameters[i]]);
              }
            }
          }
           _this.setData({
            isShowModalOauth:false,// 提示，不用弹；
            thirdAppID:config.AppID,
            thirdPath:config.Path + "" + cardInfo.cardNo,
            thirdUrl: h5url
           })
           _this.btnConfirm();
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
      console.log(_this.data.thirdAppID,_this.data.thirdPath)
      if(common.isNullOrEmpty(_this.data.thirdUrl)){
        wx.navigateToMiniProgram({
          appId:_this.data.thirdAppID,
          path: _this.data.thirdPath,
          success(res) {
            _this.btnCancel()
          }
        })
      }else{
        common.goRoutePage(_this.data.thirdUrl,"redirectTo")
      }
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
              resolve({ cardTypeID: res.d.CardTypeID, CardNo: res.d.CardNo })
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
          ConfigKey: "HL_HansFree"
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