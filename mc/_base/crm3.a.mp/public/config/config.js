// 每个字段必须填写（3.0私有化不要填写appid,siteid,但groupApp,projectApp必须要有，isHasChangle是true）
// (域名抽离出来目前要视部署不同环境而定，因为有些部署站点域名和站点内的一些链接跳转、api会有不一样)
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确
var SiteHost = "//" + location.host;
var UrlAgent = "/a/crm3"; // 前面加'/'，末尾不加'/'

window.MallcooApi = {
  version: 1, // 1、3.0版本；2、2.0云 3、2.0本地
  isHasChange: true,
  urlAgent: UrlAgent,
  host: SiteHost + UrlAgent, // 末尾不需要加'/'
  domain: "mp-t.mallcoo.cn", // 清除cookie
  api: "//mp-t.mallcoo.cn/api",
  crmapi: SiteHost + "/api/crm3",
  pmsnapi: "//mp-t.mallcoo.cn/api/pmsn",
  riskapi: SiteHost + "/api/crmrisk3",
  getCurr: "/pmsn/account/get/curr",
  getMenu: "/pmsn/frame/get/menu",
  getPermission: "/pmsn/frame/user/get/permission",
  accountInfo: "//mp-t.mallcoo.cn/a/pmsn/account/info", // 查看个人信息
  accountEditpwd: "//mp-t.mallcoo.cn/a/pmsn/account/editpwd", // 修改密码
  logoUrl: SiteHost + UrlAgent, // logo点击跳转url,
  loginOut: "//mp-t.mallcoo.cn/api/passport/home/logout?callbackUrl=//crm.mp-t.mallcoo.cn" + UrlAgent, // 退出账号url
  loginUrl: "//mp-t.mallcoo.cn/a/passport/login?callbackUrl=" + encodeURIComponent(location.href),
  groupApp: { appid: "5", siteid: "" },
  projectApp: { appid: "5", siteid: "" },
  customlist: {},
  esSearch: true, // 是否开启es查询功能
  showAdvancedSettingGroupIds: [2004, 2104, 2207],
  isCustomizedHiden: true, //是否隐藏自定义功能，如set.vue中的定制升级规则开关，默认不隐藏
};
