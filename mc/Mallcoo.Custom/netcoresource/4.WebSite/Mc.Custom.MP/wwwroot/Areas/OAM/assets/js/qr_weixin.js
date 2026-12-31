;
var qr_mp = {
    //needResult: 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
    //t: 默认为0，直接返回url；1则返回带返回接口参数的url;2则返回callback
    //url: 当needResult 为 1 时，扫码返回的结果
    scanQRCode: function (needResult, t, url, callback) {
        //if (_platform == 1) {
        //    //alert(" call platform" + _platform)
        //    var params = { text_title: "" }
        //    cloudSky.zBar.scan(callback, function (error) { alert("error = " + error); }, params);
        //    return;
        //}
        //if (_platform == 2) {
        //    window.callback = function (result) { callback(result); delete window.callback };
        //    window.webkit.messageHandlers.callQRScan.postMessage({ callbackfunction: "callback" });
        //    return;
        //}
        if (_platform == 1 || _platform == 2) {
            appbridge.scanQRCode(callback)
            return;
        }

        if ($IsFromMp == "False") {
            return;
        }
        //检查微信客户端是否支持该api
        wx.checkJsApi({
            jsApiList: [
              'scanQRCode'
            ],
            success: function (res) {
                if (res.errMsg == "checkJsApi:ok") {
                    //如果支持
                    if (res.checkResult.scanQRCode || JSON.parse(res.checkResult).scanQRCode) {
                        wx.scanQRCode({
                            desc: '扫码',
                            needResult: needResult || 0, // 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
                            scanType: ["qrCode", "barCode"], // 可以指定扫二维码还是条形码，默认二者都有
                            success: function (res01) {
                                var result = res01.resultStr; // CODE_128,957019614694219
                                var isbc = 0;
                                if (result.indexOf(',') > -1 && result.substr(0, 5).toLowerCase() == 'code_') {//条形码
                                    result = result.substr(result.indexOf(',') + 1);
                                }
                                callback(result);
                            }
                        });
                    }
                    else {
                        //ui_ctrl.mcDialog("您的微信客户端版本不支持该操作");
                    }
                }
                else if (res.errMsg == 'config:invalid appid') {
                    return;
                }
                else {
                }
            }
        });

    }
}