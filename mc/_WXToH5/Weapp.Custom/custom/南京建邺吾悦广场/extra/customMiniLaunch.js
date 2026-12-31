/**
 * 南京建邺埋点
 * @datetime 2021-12-06
 */
var common = require("../utils/common.js");
import { addPvUv } from "./apis/buriedPoint/index";
var launchUtil = {
    execute: null
};
launchUtil.execute = function (app) {
    const isLogin = common.isLogin();
    if (isLogin) {
        const data = {
            UID: common.getUid(),
            MallId: app.globalData.mallId,
        };
        // const SystemInfo = wx.getSystemInfoSync()
        const header = {
            Token: common.getAuthToken(),
            'content-type': 'application/json',
            // systemInfo: JSON.stringify({
            //   model: SystemInfo.model,
            //   SDKVersion: SystemInfo.SDKVersion,
            //   system: SystemInfo.system,
            //   version: SystemInfo.version,
            //   miniVersion: app.globalData.currentVersion,
            // })
        };
        addPvUv(app.globalData.domain, data, header);
    }
};
module.exports = launchUtil;
