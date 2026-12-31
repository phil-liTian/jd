const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')

Page(
  master.build({
    data: {
      windowHeight:  getApp().globalData.windowHeight -  getApp().globalData.statusBarHeight - 44,
      bid:'',//券批次
      isShowComfirm:false,
      comfirmTitle:"",
    },
    //
    onLoad: function(options) {
      if(!options.batchid)
      {
        this.setData({
          isShowComfirm:true,
          comfirmTitle:"参数错误"
        })
        return
      }
      this.setData({
        bid:options.batchid
      })
      this.GetCouponse();
    },
    //显示
    onShow: function() {},
    hideComformModel:function(){
      common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`, "redirectTo");
    },
    GetCouponse:function(){
      let _this=this;
      var postData = {
        MallID: getApp().globalData.mallId,
        BatchID: _this.data.bid
        }
        common.invokeAPI(getApp().globalData.domain+"api/custom/Deposit/ScanCodeCollectLectronicCouponse", postData, {
          successCallback: function (res) {
             common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/deposit/storedvaluecard`, "redirectTo");
          },
          errorCallback: function (res) {
            _this.setData({
              isShowComfirm:true,
              comfirmTitle:res.e||"网络异常请重试"
            })
          }
      });
    }
  }
))
