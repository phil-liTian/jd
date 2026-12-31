"use strict";
var struts = {
    statistics: [],
    app: {
        onLaunch: [{
                // 南京建邺吾悦埋点
                url: "../../extra/customMiniLaunch.js",
                eventName: "execute"
            }]
    },
    page: {}
};
module.exports = {
    config: struts
};
