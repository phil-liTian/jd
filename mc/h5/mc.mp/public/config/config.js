// 每个字段必须填写（3.0不要填写appid,siteid）

// (域名抽离出来目前要视部署不同环境而定，因为有些部署站点域名和站点内的一些链接跳转、api会有不一样)
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确
var SiteHost = "//" + location.hostname;

window.MallcooApi = {
  version: 1,
  siteHost: SiteHost,
  host: SiteHost + "/a/pmsn/",
  domain: SiteHost, // 清除cookie
  pmsnapi: SiteHost + "/api/pmsn",
  homeapi: SiteHost + "/api/home",
  getCurr: "/account/get/curr",
  getMenu: "/frame/get/menu",
  getPermission: "/frame/user/get/permission",
  accountInfo: SiteHost + "/a/pmsn/account/info", // 查看个人信息
  accountEditpwd: SiteHost + "/a/pmsn/account/editpwd", // 修改密码
  logoUrl: SiteHost + "/a/pmsn/", // logo点击跳转url,
  loginOut: SiteHost + "/api/passport/home/logout?callbackUrl=" + SiteHost + "/a/pmsn/", // 退出账号url
  loginUrl: SiteHost + "/a/passport/login"
};
