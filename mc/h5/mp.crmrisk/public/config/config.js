//每个字段必须填写（3.0私有化不要填写appid,siteid,但groupApp,projectApp必须要有，isHasChangle是true）

//(域名抽离出来目前要视部署不同环境而定，因为有些部署站点域名和站点内的一些链接跳转、api会有不一样)
//请仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname;

//风控中心3.0可以完全抽离出来，风控中心2.0云和私有化要注意，有些链接地址、api url和站点域名是不一样的；请仔细配置；

window.MallcooApi = {
  version: 1,//1、3.0版本；2、2.0云端 3、2.0本地
  siteid: 75,//会涉及到权限点判断和获取菜单
  isHasChange: true,
  host: SiteHost + '/a/crm3',//末尾不需要加'/'
  domain: SiteHost,//清除cookie,
  api: SiteHost + '/api',
  crmapi: SiteHost + '/api/crm3',
  pmsnapi: '//mp-t.mallcoo.cn/api',
  riskapi: SiteHost + '/api/crmrisk3',
  getCurr: '/pmsn/account/get/curr',
  getMenu: '/pmsn/frame/get/menu',
  getPermission: '/pmsn/frame/user/get/permission',
  accountInfo: SiteHost + '/a/pmsn/account/info',//查看个人信息
  accountEditpwd: SiteHost + '/a/pmsn/account/editpwd',//修改密码
  logoUrl: SiteHost + '/a/crm',//logo点击跳转url,
  loginOut: '//mp-t.mallcoo.cn/api/passport/home/logout?callbackUrl=//crm.mp-t.mallcoo.cn/a/crm3',//退出账号url，saas用不上
  loginUrl: '//mp-t.mallcoo.cn/a/passport/login?callbackUrl=' + encodeURIComponent(location.href),
  groupApp: { appid: '', siteid: '' },
  projectApp: { appid: '', siteid: '' }
}