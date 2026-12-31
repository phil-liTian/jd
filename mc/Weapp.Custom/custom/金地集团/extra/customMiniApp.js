const common = require('../utils/common') //git
var AppUtil = {
  data: {
    app: {}
  },
  /**
   * app执行onShow
   */
  onAppShowExecute: function (app,res) {
    AppUtil.data.app = app;
    console.log(app,res)
    if (app&&res.path=="pages/index/index"&&app.globalData&&!app.globalData.IsNotswitchMall) {
      app.globalData.IsNotswitchMall=true
    }
    console.log(app,"app.globalData")
  },
  /**
   * app执行onHide
   */
  onAppHideExecute:function(app){
    AppUtil.data.app = app;
    if (app&&app.globalData&&app.globalData.IsNotswitchMall) {
      app.globalData.IsNotswitchMall=false
    }
    console.log(app,"app.globalData")
  }
};
module.exports = {
  onAppShowExecute: AppUtil.onAppShowExecute,
  onAppHideExecute:AppUtil.onAppHideExecute
};