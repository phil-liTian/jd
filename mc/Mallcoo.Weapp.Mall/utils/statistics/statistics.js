const iMaster = require("../IMaster.js");
const struts = require("../struts/struts.js");
const pageviewEvent = require("../statistics/pageViewSA.js");
const clickEvent = require("../statistics/clickEventSA.js");
const globalEvent = require("../statistics/globalEventSA.js");


var sa = {
  data: {
    pageDataReady: false,
    commonDataReady: false,
    currentPage: {},
  },
  params: {
    uuidCookieName: "_uuid",
    projectCookieName: "_fullSite",
    systemInfoCookieName: "_systemInfo",
    locationCookieName: "_location",
    mobileCookieName: "_mobile",
    miniOpenIdCookieName: "_mnp_openid",
    currentPageUrlCookieName: "_pageUrl",
    currentMrkCookieName: "_currPn",
    currentViewTimeCookieName: "_currVT",
    commonData: {
      app: {
        appId: '',
        appName: ''
      },
      basic: {
        projectId: 0, //项目ID
        mid: 0, //mallid
        mallName: "",
      },
      user: {
        mobile: 0, //用户手机号码
        wxMiniOpenId: "", //微信小程序openid
        uid: 0, //用户的uid
      },
      visit: {
        csrc: 11, //当前页面的datasource
        psrc: 11, //上一个页面的datasource
        mrk: "", //当前页面的页面标记，用在mallcoo自身的平台上面，其余的业务也可以用
        pmrk: "", //上一个页面的访问标记
        pt: "", // 上一个页面的访问时间
        uuid: "", //当前用户设备的唯一身份
        pPageUrl: "", //上一个页面的H5Url
        cPageUrl: "", //当前页面的H5Url
        scene: "", //小程序启动场景
        type: 1,//标识类型 默认静态标识 1静态标识 2动态标识
      },
      page: {
        pageTitle: "", //某个具体活动或者商户的名称
        signId: 0, //某个具体活动或者商户的ID
        sid: 0, //商户id(电商详情使用)
        pageUrl: "", //当前页面的H5地址,如果涉及到解析utm等相关营销性质的东西，请用这个字段
        path: "", // 当前页面的小程序路径
      },
      // 外部渠道统计
      utm: {
        sceneSource: 0, //渠道枚举(内部0, 广点通1, 朋友圈2)
        appName: '',// 渠道二级名称（广点通A)
      },
      location: {
        latitude: 0, //经度,如果用户禁止了小程序授权位置，当前只会一直为0
        longitude: 0, //维度,如果用户禁止了小程序授权位置，当前只会一直为0
      },
      system: {
        systemVersion: "", //手机系统的版本
        modelBrand: "", //手机品牌
        mobile: "", //手机的型号
        version: "", //app的版本号
        platform: "", //客户端浏览器信息
      }
    }
  },
  getUuid: function () {
    const common = require("../../utils/common.js");
    var uuid = common.getCookie(sa.params.uuidCookieName);
    if (common.isNullOrEmpty(uuid)) {
      uuid = common.Guid.newGuid().toString("N");
      sa.setUuid(uuid);
    }
    return uuid;
  },
  setUuid: function (uuid) {
    const common = require("../../utils/common.js");
    var exp = new Date();
    exp.setYear(exp.getYear() + 50 + 1900);
    common.setCookie(sa.params.uuidCookieName, uuid, exp);
  },
  init: function (page) {
    //这种写法以后可能会遇到某些页面没有mallid的情况，到时候就很麻烦
    sa.params.commonData.basic.mid = page.mid || getApp().globalData.mallId;
    sa.params.commonData.app.appId = getApp().globalData.appId || ''
    sa.params.commonData.app.appName = getApp().globalData.appName || ''
    sa.data.currentPage = page;
    globalEvent.init(page, struts.strutsConfig.statistics);
    clickEvent.init();
    sa.eventArgs = [];
    sa.data.pageDataReady = false;
    sa.data.commonDataReady = false;
    sa.collectCommonData();
  },
  //获取project相关信息
  getProjectConfig: function () {
    let projectConfigGet = new Promise(function (resolve, reject) {
      const common = require("../../utils/common.js");
      const api = require('../../utils/config/api.js');
      // 当前域中有值，则直接取值
      //（当前方法不严谨，如果小程序涉及到不同project的切换，这边的逻辑就得改）
      if (sa.params.commonData.basic.projectId) {
        resolve();
        return;
      }
      //再从cookies里面取值，如果cookies里面取到值，则也要改掉
      var fullSite = common.getCookie(sa.params.projectCookieName);
      fullSite = common.queryStringToObj(fullSite);

      if (fullSite && fullSite['projectConfig']) {
        sa.params.commonData.basic.projectId = fullSite['projectConfig'];
        resolve();
        return;
      }
      //开始调用接口取值
      var url = api.ApiRootUrl_Home + 'Mall/GetProjectConfigIDStandard';
      var data = {
        MallID: sa.params.commonData.basic.mid
      };
      common.invokeAPI(url, data, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            fullSite = {
              'projectConfig': res.d
            };
            common.setCookie(sa.params.projectCookieName, common.objToQueryString(fullSite));
            sa.params.commonData.basic.projectId = res.d;
            resolve();
          }
        },
        errorCallback: function (res) {
          console.error("mallcoo track error!" + JSON.stringify(res));
        }
      });

    });
    return projectConfigGet;

  },
  /**获取当前网络地址 */
  getCurrentPageUrl: function () {
    return sa.data.currentPage.pageUrl || "";
  },
  /**获取当前小程序路径 */
  getCurrentPath: function () {
    return sa.data.currentPage.route || "";
  },
  /**获取系统信息 */
  getSystemInfo: function () {
    return new Promise(function (resolve, reject) {
      const common = require("../../utils/common.js");
      var systemInfo = common.getCookie(sa.params.systemInfoCookieName);
      if (systemInfo) {
        sa.params.commonData.system = JSON.parse(systemInfo);
        resolve();
        return;
      }

      //获取手机相关信息
      wx.getSystemInfo({
        success: function (systemInfo) {
          sa.params.commonData.system = {
            systemVersion: encodeURIComponent(systemInfo.system),
            mobileBrand: systemInfo.brand,
            model: encodeURIComponent(systemInfo.model),
            version: systemInfo.version,
            platform: systemInfo.platform,
          };
          common.setCookie(sa.params.systemInfoCookieName, JSON.stringify(sa.params.commonData.system));
          resolve();
        }
      });
    });

  },

  setVisitRecord: function (pageData) {
    const common = require("../../utils/common.js");
    sa.params.commonData.visit.mrk = pageData.curentpage;
    sa.params.commonData.visit.pmrk = common.getCookie(sa.params.currentMrkCookieName) || "";
    sa.params.commonData.visit.pt = common.getCookie(sa.params.currentViewTimeCookieName) || "";
    sa.params.commonData.visit.uuid = sa.getUuid();
    common.setCookie(sa.params.currentMrkCookieName, pageData.curentpage);
    common.setCookie(sa.params.currentViewTimeCookieName, common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss'));
    sa.params.commonData.visit.pPageUrl = common.getCookie(sa.params.currentPageUrlCookieName) || ""; //上一个页面的H5地址
    sa.params.commonData.visit.cPageUrl = sa.getCurrentPageUrl();
    common.setCookie(sa.params.currentPageUrlCookieName, sa.getCurrentPageUrl());
    sa.params.commonData.visit.mrk = pageData.curentpage;
    sa.params.commonData.visit.scene = wx.getLaunchOptionsSync().scene;
    sa.params.commonData.visit.type = pageData.type || 1;
  },
  setPageData: function (pageData) {
    sa.params.commonData.page.pageUrl = sa.getCurrentPageUrl();
    sa.params.commonData.page.path = sa.getCurrentPath();
    sa.params.commonData.page.signId = pageData.signId;
    sa.params.commonData.page.pageTitle = pageData.title;
    sa.params.commonData.page.sid = pageData.sid;

    sa.setVisitRecord(pageData);
    sa.setPageDataReady();
  },
  // 外部渠道
  setUtm(url) {
    const URLSearchParams = require('@ungap/url-search-params')
    if (url.indexOf('#') > -1) {
      url = url.split('#')[0]
    }
    const search = url.split('?')[1] || ''
    let params = new URLSearchParams(search);
    sa.params.commonData.utm.sceneSource = params.get('ss') || 0;
    // appName的值解释：an为写死的某个内部渠道 wxaid为微信朋友圈动态广告
    sa.params.commonData.utm.appName = params.get('an') || params.get('wxaid');
    sa.setPageData({
      curentpage: 'wsk_landing',
      signId: 0,
      title: '',
      sid: 0
    })
  },
  setUserData: function () {
    const common = require("../../utils/common.js");
    sa.params.commonData.user.mobile = common.getCookie(sa.params.mobileCookieName) || ""; //手机号码
    sa.params.commonData.user.uid = common.getUid() || 0;
    sa.params.commonData.user.wxMiniOpenId = common.getCookie(sa.params.miniOpenIdCookieName) || ""; //微信小程序openid
  },
  collectCommonData: function (page) {
    sa.setUserData();
    //获取页面的地理位置
    sa.params.commonData.location = getApp().globalData.location || {}
    Promise.all([sa.getProjectConfig(), sa.getSystemInfo()]).then(function () {
      sa.setCommonDataReady();
    }).catch(error => {
      console.log(error)
    });
  },

  isAllDateReady: function () {
    return sa.data.pageDataReady && sa.data.commonDataReady;
  },

  setCommonDataReady: function () {
    sa.data.commonDataReady = true;
    sa.dataReadyCall();
  },
  setPageDataReady: function () {
    sa.data.pageDataReady = true;
    sa.dataReadyCall();
  },
  dataReadyCall: function (s) {
    if (sa.isAllDateReady()) {
      pageviewEvent.excutePageViewEvent(struts.strutsConfig.statistics, sa.params.commonData);
      clickEvent.excuteClickEvent(struts.strutsConfig.statistics, sa.params.commonData);
      globalEvent.executeGlobalEvent(sa.params.commonData);
    }
  }
};

var statistics = iMaster.create();
statistics.prototype = {
  initialize: function (page, options) {
    sa.init(page);
  }
};

//执行事件埋点
var addEventArg = function (eventArg) {
  clickEvent.pushEventArg(eventArg);
  if (sa.isAllDateReady()) {
    clickEvent.excuteClickEvent(struts.strutsConfig.statistics, sa.params.commonData);
    return;
  }
}
// 执行外部来源埋点
function setUtmData(pageData) {
  sa.setUtm(pageData)
}

module.exports = {
  statistics: statistics,
  //触发页面埋点，只一次
  setPageData: sa.setPageData,
  //设置时间埋点，每次触发，进行一次，相关参数会代入埋点方法中
  addEventArg: addEventArg,
  // 外部来源
  setUtmData,
  // 埋点数据
  trackOpts: sa.params.commonData,
};