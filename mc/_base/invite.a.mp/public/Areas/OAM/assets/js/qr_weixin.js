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
                console.log('success res==>', res)
                if (res.errMsg == "checkJsApi:ok") {
                    //如果支持
                    if (res.checkResult.scanQRCode || JSON.parse(res.checkResult).scanQRCode) {
                        wx.scanQRCode({
                            desc: '扫码',
                            needResult: needResult || 0, // 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
                            scanType: ["qrCode", "barCode"], // 可以指定扫二维码还是条形码，默认二者都有
                            success: function (res01) {
                                console.log('res01:', res01)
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
            },
            fail: function (error) {
                console.log('fail error:', error)
            }
        });

    },
    initWxConfig: function() {
        if (/wxworklocal/i.test(navigator.userAgent) && window.location.host.includes('joycity.mobi')) {
            invokeAPI($SiteDomain_OA_API + "api/pmsn/auth/getConfigForEPlus", { sigUrl: window.location.href }, {
                contentType: 'application/json',
                successCallback: function (res) {
                    if (res.m == 1 && res.d.appid) {
                        wx.config({
                            debug: false,
                            appId: res.d.appid,
                            timestamp: res.d.timestamp,
                            nonceStr: res.d.noncestr,
                            signature: res.d.signature,
                            jsApiList: ['scanQRCode', 'chooseImage', 'openLocation', 'getLocation', 'checkJsApi'],
                        });
                        wx.ready(function () {
                            // config信息验证后会执行ready方法，所有接口调用都必须在config接口获得结果之后，config是异步的，所以如果需要在页面加载时就调用相关接口，则需要把相关接口放在ready函数中调用。
                            console.log('wx.config is successful');
                        });
                        wx.error(function (res) {
                            // config信息验证失败会执行error函数，如缺少appId等情况
                            console.log('wx.config is failed: ', res);
                        });
                    }   
                },
                errorCallback: function (err) {}
            }, 1);
        }
    },
}