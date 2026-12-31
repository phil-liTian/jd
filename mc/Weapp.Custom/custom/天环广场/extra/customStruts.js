var struts = {
  statistics: [],
  app: {
    onLaunch: [{
      //重构globaldata中的变量整理
      url: "../../extra/customMiniLaunch.js",
      eventName: "execute"
    }]
  },
  page: {
  }
};
module.exports = {
  config: struts
}