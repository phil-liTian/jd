// 每个字段必须填写
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname
window.midendConfig = {
  baseUrl: 'https://uat-rewards-admin.thepoint.com.hk',
  baseApi: 'https://uat-rewards-admin.thepoint.com.hk/api',  
  loginUrl: 'https://uat-rewards-admin.thepoint.com.hk/a/passport/Login',
  uploadApi: 'https://uat-rewards-upload.thepoint.com.hk',
  pictureUrl: 'https://uat-rewards-cdn-i.thepoint.com.hk',
  docUrl:'https://uat-rewards-admin.thepoint.com.hk/a/mdocs/docDetail?docID=',
  bzlogUrl: 'https://bzlog.uat-rewards-admin.thepoint.com.hk/BzLog/List?mallID=0&groupID=11',
  domain: 'thepoint.com.hk',
  openApiUrl:'https://uat-rewards-admin.thepoint.com.hk/open',
  getCurr: "/pmsn/account/get/curr",
  getMenu: "/pmsn/frame/get/menu2",
  getPermission: "/pmsn/frame/user/get/permission",
  accountInfo: SiteHost + "/a/pmsn/account/info", // 查看个人信息
  accountEditpwd: SiteHost + "/a/pmsn/account/editpwd", // 修改密码
  logoUrl: SiteHost + "/a/pmsn/", // logo点击跳转url,
  loginOut: SiteHost + "/api/passport/home/logout?callbackUrl=" + SiteHost + "/a/pmsn/", // 退出账号url
  publicKey:'your publicKey',
  privateKey:'your privateKey',
  appId:'your appId',
  
  midend_t: {
    baseUrl: 'https://mp-midend-t.mallcoo.net',
    baseApi: 'https://mp-midend-t.mallcoo.net/api',
    loginUrl: 'https://mp-midend-t.mallcoo.net/a/passport/login',
    uploadApi: 'https://upload-midend-t.mallcoo.net',
    pictureUrl: 'https://i1-t.mallcoo.cn',
    docUrl:'https://mp-midend-t.mallcoo.net/a/mdocs/docDetail?docID=',
    bzlogUrl: 'https://bzlog.mp-t.mallcoo.cn/BzLog/List?mallID=0&groupID=11',
    domain: 'mp-midend-t.mallcoo.net',
    openApiUrl:'https://openapi-midend-t.mallcoo.net/open',
    publicKey:'OTEzOT',
    privateKey:'bf81d9e91b4c20f9',
    appId:'62a97fff99d2221f18ed8737',
  },

}
