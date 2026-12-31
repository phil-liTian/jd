/**
 * 老用户绑定openid
 * @author liuxiaoqing
 * @datetime 2023-06-26
 */
var common = require('../utils/common.js')
var check = {
  refreshDate: null,
  userId:null,
  execute: function(page) {
    if(check.userId!=common.getUid()){
       check.refreshDate=null
    }
    if (common.isLogin()&&check.timeDifference()>30) {
      common.invokeAPI(
        getApp().globalData.domain + 'api/customv3/XADYC/bindMiniOpenId',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if(res.m==1&&res.d&&res.d.data){
              check.refreshDate=new Date()
              check.userId=common.getUid()
            }
          },
          errorCallback: function(res) {},
          tokenInvalid: function() {},
        },
      )
    }
  },
  timeDifference: function() {
    if(check.refreshDate==null){
        return 31;
    }
    var nowDate = new Date()
    var diff = Math.floor((nowDate.getTime() - check.refreshDate.getTime()) / (24*60*60 * 1000))
    console.log(nowDate.getTime() - check.refreshDate.getTime(), diff, '-----时间差-----')
    return diff
  },
}

module.exports = check
