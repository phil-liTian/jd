// // 每个字段必须填写（3.0私有化不要填写appid,siteid,但groupApp,projectApp必须要有，isHasChangle是true）
// // (域名抽离出来目前要视部署不同环境而定，因为有些部署站点域名和站点内的一些链接跳转、api会有不一样)
// // 请仔细对照部署站点域名和一些跳转、api的域名是否正确

// var SiteHost = 'http://mp.intra.panasonic.cn';
// var CustomSiteHost = SiteHost + "/api/crmext";

// // 风控中心3.0可以完全抽离出来，风控中心2.0云和私有化要注意，有些链接地址、api url和站点域名是不一样的；请仔细配置；
// window.MallcooApi = {
//   version: 1, // 1、3.0版本；2、2.0云端 3、2.0本地 4、3.0 saas
//   siteid: 60, // 会涉及到权限点判断和获取菜单
//   isHasChange: true,
//   host: SiteHost + "/a/crm", // 末尾不需要加'/'
//   domain: '.mp.intra.panasonic.cn', // 清除cookie,
//   api: SiteHost + "/api",
//   crmapi: SiteHost + "/api/crm",
//   pmsnapi: SiteHost + "/api/pmsn",
//   riskapi: SiteHost + "/api/crmrisk",
//   getCurr: "/api/pmsn/account/get/curr",
//   getMenu: "/api/pmsn/frame/get/menu",
//   getPermission: "/api/pmsn/frame/user/get/permission",
//   accountInfo: SiteHost + "/a/pmsn/account/info", // 查看个人信息
//   accountEditpwd: SiteHost + "/a/pmsn/account/editpwd", // 修改密码
//   logoUrl: SiteHost + "/a/crm", // logo点击跳转url,
//   loginOut: SiteHost + "/api/passport/home/logout?callbackUrl=" + SiteHost + "/a/pmsn", // 退出账号url
//   loginUrl: SiteHost + "/a/passport/login?callbackUrl=" + encodeURIComponent(location.href),
//   groupApp: { appid: "", siteid: "" },
//   projectApp: { appid: "", siteid: "" },
//   customlist: {
//     "/members/page": CustomSiteHost,
//     "/userinfo/byuserid": CustomSiteHost,
//     "/userinfo/byuserid2": CustomSiteHost,
//     "/membercardconfig/bygroupid": CustomSiteHost,
//     "/members/projectlevel/page": CustomSiteHost,
//     "/membercardconfig/bypoolid": CustomSiteHost
//   }
// };
