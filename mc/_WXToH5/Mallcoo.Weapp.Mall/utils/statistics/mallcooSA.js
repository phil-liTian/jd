const common = require("../common");

/**mallcoo statistics埋点 */
var sa = {
  restructData: function (commonData) {
    var data = {
      _at: commonData.basic.projectId, //15015
      mid: commonData.basic.mid, //mallid
      sid: commonData.page.sid,//shopID
      mobile: commonData.user.mobile,
      wx_oid: commonData.user.wxMiniOpenId, //微信小程序openid
      _st_sid: 0, //不知道是什么
      csrc: 11, //当前页面datasource
      psrc: 11, //上一个页面的datasource
      src: 11, //当前页面datasource
      mrk: commonData.visit.mrk,
      pmrk: commonData.visit.pmrk,
      pt: commonData.visit.pt, // 上一页面访问时间
      uuid: commonData.visit.uuid, //当前设备唯一身份
      uid: commonData.user.uid,
      _r: commonData.page.signId, //具体某个（活动、商户等）ID
      _rt: commonData.page.pageTitle, //具体某个（活动、商户等）名称
      ip: "",
      _mc: "",
      _pv: commonData.system.systemVersion, //手机系统版本
      _pm: commonData.system.model, //手机型号
      _lo: commonData.location.longitude, //百度地图经度
      _la: commonData.location.latitude, //百度地图维度
      _c: "", //城市
      _addr: "", //_addr
      _av: commonData.system.version, //app版本号
      _avn: getApp().globalData.appName, //app版本名称
      _i: "", //IMEI
      browser: commonData.system.platform, //客户端浏览器信息,
      ss: commonData.utm.sceneSource, //渠道sceneSource(广点通1、朋友圈2、)
      an: commonData.utm.appName,// 渠道AppName (广点通A广告)
      _mb: commonData.system.mobileBrand,//手机品牌
      type: commonData.visit.type,//标识类型 默认静态标识 1静态标识 2动态标识
      sc: commonData.visit.scene, // 场景值
      path: commonData.page.path, // 小程序页面路径
      _ad: commonData.app.appId, // 小程序应用ID
      _an: commonData.app.appName, // 小程序应用名称
    };
    return data;
  },
  // eventArgsArray:[
  //   { name: "DSSPXQClickCart", id: 76001 },// 电商商品详情页点击购物车
  //   { name: "DSSPXQClickAddCart", id: 76002 },//电商商品详情页点击加入购物车
  //   { name: "DSSPXQClickBuyNow", id: 76003 },//电商商品详情页点击立即购买
  //   { name: "DSSPXQskuClickOK", id: 76004 },//电商商品详情页选择SKU弹框点击确定
  //   { name: "DSCartClickBill", id: 76101 },//电商购物车点击结算
  //   { name: "DSClickImportWeChatAddress", id: 76201 },//电商点击导入微信地址
  //   { name: "DSClickAddAddress", id: 76202 },//电商点击添加收货地址
  //   { name: "DSOrderClickShippingMethod", id: 76301 },//电商订单确认信息页点击配送方式
  // ],
  getEventArgID: function (eventArg) {
    for (var item in sa.eventArgsArray) {
      if (sa.eventArgsArray[item].name == eventArg) {
        return sa.eventArgsArray[item].id;
      }
    }
    return 0;
  },

  restructDataEvent: function (commonData, eventInfo) {
    const mrk = eventInfo.eventarg
    const _iu = eventInfo.iconurl || ''
    const _in = eventInfo.iconname || ''
    // const _r = eventInfo.refid || ''
    // const _rt = eventInfo.reftit || ''
    var data = {
      _at: commonData.basic.projectId, //15015
      // _a: sa.getEventArgID(eventArg),
      mid: commonData.basic.mid, //mallid
      sid: commonData.page.sid,//shopID
      // mobile: commonData.user.mobile,
      wx_oid: commonData.user.wxMiniOpenId, //微信小程序openid
      _st_sid: 0, //不知道是什么
      csrc: 11, //当前页面datasource
      psrc: 11, //上一个页面的datasource
      src: 11, //当前页面datasource
      mrk,
      cmrk: commonData.visit.mrk, // 当前页面mrk
      uuid: commonData.visit.uuid, //当前设备唯一身份
      uid: commonData.user.uid,
      _iu, // 触发元素的目标地址
      _in, // 触发元素的名称
      _r: commonData.page.signId, //具体某个（活动、商户等）ID
      _rt: commonData.page.pageTitle, //具体某个（活动、商户等）名称
      ip: "",
      _mc: "",
      _a: 0,
      _pv: commonData.system.systemVersion, //手机系统版本
      _pm: commonData.system.model, //手机型号
      _lo: commonData.location.longitude, //百度地图经度
      _la: commonData.location.latitude, //百度地图维度
      _c: "", //城市
      _addr: "", //_addr
      _av: commonData.system.version, //app版本号
      _avn: getApp().globalData.appName, //app版本名称
      _i: "", //IMEI
      browser: commonData.system.platform, //客户端浏览器信息
      ss: commonData.utm.sceneSource, //渠道sceneSource(广点通1、朋友圈2、)
      an: commonData.utm.appName,// 渠道AppName (广点通A广告)
      _mb: commonData.system.mobileBrand,//手机品牌
      type: eventInfo.ua_type || 1,//标识类型 默认静态标识 1静态标识 2动态标识
      sc: commonData.visit.scene, // 场景值
      _ad: commonData.app.appId, // 小程序应用ID
      _an: commonData.app.appName, // 小程序应用名称
    };
    return data;
  },
};


sa.execute = function (commonData) {
  const data = sa.restructData(commonData)
  // 开始埋点前先将埋点数据设置给全局模板数据，供全局模板中埋点数据信息面板展示使用
  const curPages = getCurrentPages()
  const curPage = curPages[curPages.length - 1]
  curPage.setData({
    ['globalTplData.trackPanel.mrk']: data.mrk
  })
  // 开发环境不触发埋点接口
  if (getApp().globalData.envVersion === 'develop') {
    return
  }
  var apiUrl = getApp().globalData.domain + "api/track/api/trackpageview";
  //埋点暂时不想进日志系统，所以这边不使用common.invoke
  wx.request({
    url: apiUrl,
    data,
    method: 'GET',
    header: {
      'content-type': 'application/json' // 默认值
    },
    success(res) {
      if (res != null && res.data != null) {
        console.log(res.data)
      }
    }
  })
}

sa.executeEvent = function (commonData, eventArgs) {
  // 开发环境不触发埋点接口
  if (getApp().globalData.envVersion === 'develop') {
    return
  }
  // 拦截定制统计方案（神策）进入标准统计逻辑中
  if(eventArgs.eventargs || !eventArgs.eventarg){
    return
  }
  // eventArgs.eventarg值非字符串的全部拦截（针对标准代码车场模块中用了eventarg标识但是实际上是给定制统计方案用的埋点）
  if (Object.prototype.toString.call(eventArgs.eventarg) !== '[object String]') {
    return
  }

  var apiUrl = getApp().globalData.domain + "api/track/api/trackEvent";
  //埋点暂时不想进日志系统，所以这边不使用common.invoke
  wx.request({
    url: apiUrl,
    data: sa.restructDataEvent(commonData, eventArgs),
    method: 'GET',
    header: {
      'content-type': 'application/json' // 默认值
    },
    success(res) {
      if (res != null && res.data != null) {
        console.log(res.data)
      }
    }
  })
}

sa.executeGlobalEvent = function (commonData, eventName, data) {
  return data;
}

module.exports = sa;