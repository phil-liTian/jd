var struts = {
  statistics: [],
  app: {
    onShow: [{
      //重构globaldata中的变量整理
      url: "../../extra/customMiniApp.js",
      eventName: "onAppShowExecute"
    }],
    onHide:[{
      //重构globaldata中的变量整理
      url: "../../extra/customMiniApp.js",
      eventName: "onAppHideExecute"
    }]
  },
  page: {
  }
};
module.exports = {
  config: struts
}