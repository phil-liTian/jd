/**
 * 全局写入api接口前缀
 */
const common = require("../util/util.js");
var execute = function (app) {
    let domainArr = common.getDomainArr(app.globalData.domain);
    let domain = domainArr.f_domain;
    let env = domainArr.env; 
    app.globalData.ApiRootUrl_Home = `${app.globalData.domain}api/home/`
    app.globalData.ApiRootUrl_Hui = `https://huiapi${env}.${domain}/`
    app.globalData.ApiRootUrl_Tuan = `https://tuanapi${env}.${domain}/`
    app.globalData.ApiRootUrl_LiteApp = `${app.globalData.domain}a/liteapp/api/`
    app.globalData.ApiRootUrl_User = `${app.globalData.domain}api/user/`
}

module.exports = {
    execute
};