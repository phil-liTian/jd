var struts = {
  statistics: [
    'googleAnalytics.js', //google分析
    'mallcooSA.js', //猫酷BI
    'wxSA.js', //新版日志分析，不走wx.request
  ],

  /**
   * 全局性事件,全局性事件尽量少用，请用页面级事件
   * 如果涉及到全局只想使用一次，请在页面级事件中使用全局变量标识，参照userAuth.js
   */
  //
  app: {
    onLaunch: [{
      //提供项目级变量初始化，比如ext.json的整合，globaldata中的变量整理
      url: './miniLaunch.js',
      eventName: 'execute',
    },
    {
      url: '../api/api.js',
      eventName: 'execute',
    }],
  },
  //页面级事件
  page: {
    afterShow: [{
      url: '../statistics/statistics.js',
      eventName: 'statistics',
    },
    ],
    preLoad: [{
      //初始化页面级通用方法和事件
      url: '../app/pageExt.js',
      eventName: 'pageExt',
    },

      // {
      //   //检验用户token是否正确
      //   url: "../app/userAuth.js",
      //   eventName: "execute"
      // },
    ],
    afterLoad: [
      {
        //集团版进行验证openid是否满足
        url: '../auth/auth.js',
        eventName: 'auth',
      },
      {
        //检验隐私协议版本
        url: '../app/privacyAgreement.js',
        eventName: 'execute',
        // 回调事件函数
        callbackEvents: [
          {
            //根据定位提示用户切换商场
            url: '../app/changeMall.js',
            eventName: 'execute',
          },
          {
            //根据定位提示用户切换商场
            url: '../app/homeAnimal.js',
            eventName: 'execute',
          },
        ],
      },
      {
        //检验用户协议版本
        url: '../app/userAgreement.js',
        eventName: 'execute',
      },
      {
        //晚上用户基础数据
        url: '../app/basicData.js',
        eventName: 'execute',
      },
      // {
      //   //根据定位提示用户切换商场
      //   url: "../app/changeMall.js",
      //   eventName: "execute"
      // },
    ],
  },
}
module.exports = {
  config: struts,
}
