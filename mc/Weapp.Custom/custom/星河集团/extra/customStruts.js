var struts = {
  // statistics: ['../../extra/srSdk/sa.js'],
  app: {
    afterLoad: {
      url: '../../extra/srSdk/init',
      eventName: 'init',
    },
    onShow: {
      url: '../../extra/srSdk/init',
      eventName: 'setOpenId',
    },
  },
  page: {},
}
module.exports = {
  config: struts,
}
