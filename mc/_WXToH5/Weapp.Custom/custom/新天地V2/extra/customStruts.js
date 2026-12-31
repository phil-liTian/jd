var struts = {
  statistics: [
    "../../extra/saUtil/scSA.js", //神策埋点
  ],
  app: {
  },
  page: {
    afterShow:{
      //验证mallid
      url: "../../extra/checkMallId.js",
      eventName: "execute"
    }
  }
};
module.exports = {
  config: struts
}