// 每个字段必须填写（3.0）

// (域名抽离出来目前要视部署不同环境而定，因为有些部署站点域名和站点内的一些链接跳转、api会有不一样)
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确
var SiteHost = "//" + location.hostname;

window.MallcooApi = {
  version: 1, // 1、3.0版本；2、2.0云端 3、2.0本地
  api: SiteHost + "/api/passport/",
  gourl: SiteHost + "/a/pmsn/", // pmsn站点的域名
};
