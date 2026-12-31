// 每个字段必须填写
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname
window.MallcooApi = {
  tenantMode: 'Mallcoo', // 环境：云、新鸿基、。。。。
  isproxy: true, // 是否代理
  SiteHost,
  biapi: '//bi.mp.mallcoo.cn/biapi/api',
  aiapi: '//aigcstream.mallcoo.cn/mp/biapi/api',

  domain: '.mp.mallcoo.cn', // 清除cookie,
  accountEditpwd: 'https://pmsn.mp.mallcoo.cn/Account/Password', // 修改密码
  loginUrl: 'https://passport.mp.mallcoo.cn/Login', // 登录
  bimUrl: 'https://bim.mp.mallcoo.cn',
  mpUrl: 'https://mp.mallcoo.cn',
  mpmanage: 'https://mp.mallcoo.cn',
  analysisUrl: 'https://bi.mp.mallcoo.cn',
  dashboardUrl: 'https://bi.mp.mallcoo.cn',
  docsUrl: 'https://mp.mallcoo.cn/a/mdocs/Support/Detail?docType=2&docID=247',
}
