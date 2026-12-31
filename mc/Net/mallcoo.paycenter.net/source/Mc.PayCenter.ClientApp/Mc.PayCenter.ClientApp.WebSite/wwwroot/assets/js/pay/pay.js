/**
 * 支付渠道
 */
var payChannel = {
    /**
     * 微信公众号
     */
    WxMpPay: 8,
    /**
     * 支付宝新版网页
     */
    AliWapPay: 89,
    /**
     * 微信开放平台
     */
    WxOpenPay: 9,
    /**
     * 支付宝移动支付
     */
    AliAppPay: 88,
    /**
     * 支付宝H5旧版
     */
    AliWapPayV1: 10,
    /**
     * 支付宝移动支付旧版
     */
    AliAppPayV1: 2,
    /**
     * 银联全渠道支付
     */
    UnionPay: 13,
    /**
     * 平安付支付
     */
    PaPay: 18,
    /**
     * 银联商务支付
     */
    UmsPay: 19,
    /**
     * 支付宝免密支付
     */
    AliNoSec: 20,
    /**
     * 支付宝Js支付
     */
    AliJsPay: 21,
    /**
     * 威富通微信支付
     */
    WftWx: 22,
    /**
     * 微信免密支付
     */
    WxNosec: 23,
    /**
     * 银联商务支付宝
     */
    UmsAliPay: 24,
    /**
     * 微信小程序
     **/
    WxMin: 25,

    /**
    * 招商银行一网通
    */
    CmbPay: 26,
    /**
   * 招行无感停车
   */
    CmbNoSecPay: 29,

    /**
   * 京东支付
   */
    JdPay: 32,

    /**
    * 京东无感支付
    */
    JdNoSecPay: 34,

    /**
    * 通联支付
    */
    AllInWxPay: 36,
    /**
    * 招商银行一网通二维码支付
    */
    CmbQRPay: 31,
    /**
    * 江苏银行微信支付
    */
    JsbWxPay: 48,
    /**
    * 微信支付分免密支付
    */
    WxPointNoSec: 49,

    /**
    * 全民付微信公众号支付
    */
    QmfWxPay: 53,
};

var pay = {
    /**
     * 调起支付
    * @param {} id 订单号
    * @param {} channel 支付方式
     * @param {} returnUrl 支付完成时跳转链接（可不传）
     * @param {} payButton 支付按钮 $(this) //用于置灰支付按钮
     * @returns {} 
     */
    invoke: function (id, channel, useNewExecute, executeType, returnUrl, payButton) {
        if (payButton) {
            var disabled = $(payButton).attr('disabled');
            if (disabled)
                return;
            $(payButton).attr('disabled', 'disabled');
            $(payButton).attr('style', 'background-color:#DDDDDD');
        }

        //如果使用新版本的支付方式
        if (useNewExecute) {
            switch (executeType) {
                case 1:
                    pay.redirectPayType(id, channel, returnUrl, payButton);
                    break;
                case 2:
                    pay.htmlSubmitPayType(id, returnUrl, channel);
                    break;
                case 3:
                    pay.wxJsSDKPayType(id, returnUrl, channel);
                    break;
                case 4:
                    pay.aliJsSDKPayType(id, channel, returnUrl, payButton);
                    break;
                default:
                //页面跳转到对应的的功能中转页去使用
            }
            return;
        }

        switch (channel) {
            case payChannel.AliWapPay:
            case payChannel.AliWapPayV1:
            case payChannel.UmsPay:
            case payChannel.UmsAliPay:
                pay.alipaywap(id, channel, returnUrl, payButton);
                break;
            case payChannel.AliNoSec:
            case payChannel.WxNosec:
            case payChannel.CmbNoSecPay:
            case payChannel.JdNoSecPay:
            case payChannel.WxPointNoSec:
                pay.nosecpay(id, channel, returnUrl, payButton);
                break;
            case payChannel.AliAppPay:
            case payChannel.AliAppPayV1:
                pay.alipayapp(id, channel, returnUrl);
                break;
            case payChannel.WxMpPay:
            case payChannel.WftWx:
            case payChannel.AllInWxPay:
            case payChannel.QmfWxPay:
                pay.mppay(id, returnUrl, channel);
                break;
            case payChannel.WxOpenPay:
                pay.wxOpenPay(id, channel, returnUrl);
                break;
            case payChannel.UnionPay:
                pay.unpay(id);
                break;
            case payChannel.PaPay:
                pay.papay(id);
                break;
            case payChannel.AliJsPay:
                pay.alijspay(id, payButton, returnUrl);
                break;
            case payChannel.WxMin:
                pay.minpay(id, returnUrl, channel);
                break;
            case payChannel.CmbPay:
                pay.cmbpay(id, returnUrl);
                break;
            case payChannel.JdPay:
                pay.jdpay(id, returnUrl);
                break;

            case payChannel.CmbQRPay:
                pay.cmbqrpay(id, returnUrl, channel);
                break;

            case payChannel.JsbWxPay:
                pay.jsbwxpay(id, returnUrl);
                break;


        }
    },
     /**
     * redirect类型支付
     * @param {} id 订单号
     * @param {} channel 支付方式
     * @param {} returnUrl 支付完成时返回的URL
     * @param {} payButton 支付按钮
     */
    redirectPayType: function (id, channel, returnUrl, payButton) {
        var postData = {
            MallId: $mid,
            Id: id,
            Channel: channel,
            ResultUrl: returnUrl,
        };
        invokeAPI($SiteDomain_Pay_API + "Pay/GetPaySign", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    //todo 因为银联商务支付链接里含有空格，且不能去除，这里不能使用app.gotoPage，它会去除链接中的空格
                    window.location.href = res.d.PayRedirectUrl;
                } else {
                    ui_ctrl.showError(res.d.e);
                    if (payButton) {
                        $(payButton).removeAttr('disabled');
                        $(payButton).removeAttr('style');
                    }
                }
            },
            errorCallback: function (res) {
                var msg = res.e + "\r\n(code:" + res.m + ")";
                ui_ctrl.showError(msg);
                if (payButton) {
                    $(payButton).removeAttr('disabled');
                    $(payButton).removeAttr('style');
                }
            }
        });
        return false;
    },

     /**
     * 支付宝JsSDK支付类型
     * @param {} id 订单号
     * @param {} channel 支付方式
     * @param {} returnUrl 支付完成时返回的URL
     * @param {} payButton 支付按钮
     */
    aliJsSDKPayType: function (id, channel, returnUrl, payButton) {
        var postData = {
            MallId: $mid,
            Id: id,
            Channel: channel,
            ResultUrl: returnUrl,
            openid: util.getCookie('_wx_authid')
        };
        if (!postData.openid) {
            app.gotoPage($SiteDomain_Pay + $mid + "/Pay/AliJsPay?id=" + id + "&orderurl=" + encodeURIComponent(returnUrl));
            return false;
        }
        invokeAPI($SiteDomain_Pay_API + "Pay/GetPaySign", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    // 通过传入交易号唤起快捷调用方式(注意tradeNO大小写严格)
                    AlipayJSBridge.call("tradePay", {
                        tradeNO: res.d.sn
                    }, function (data) {
                        //log(JSON.stringify(data));
                        if ("9000" == data.resultCode) {
                            if (returnUrl)
                                app.gotoPage(returnUrl);
                            else
                                app.gotoPage(res.d.OrderResultUrl);
                        } else {
                            if (payButton) {
                                $(payButton).removeAttr('disabled');
                                $(payButton).removeAttr('style');
                            }
                        }
                    });
                } else {
                    ui_ctrl.showError(res.d.e);
                    if (payButton) {
                        $(payButton).removeAttr('disabled');
                        $(payButton).removeAttr('style');
                    }
                    //app.backPage();
                }
            },
            errorCallback: function (res) {
                var msg = res.e + "\r\n(code:" + res.m + ")";
                ui_ctrl.showError(msg);
                //app.backPage();
                if (payButton) {
                    $(payButton).removeAttr('disabled');
                    $(payButton).removeAttr('style');
                }
            }
        });
        return false;
    },

     /**
     * 微信JsSDK支付类型
     * @param {} id 订单号
     * @param {} returnUrl 支付完成时返回的URL
     */
    wxJsSDKPayType: function (id, returnUrl, channel) {
        var strUrl = $SiteDomain + "Execute/WxJsSdk?mallId=" + $mid + "&id=" + id + "&resultUrl=" + encodeURIComponent(returnUrl) + "&returnUrl=" + encodeURIComponent(window.location.href) + "&channel=" + channel;
        app.gotoPage(strUrl);
        return false;
    },
    /**
    * 页面提交支付类型
    */
    htmlSubmitPayType: function (id, returnUrl, channel) {
        var strUrl = $SiteDomain_Pay + $mid + "/Execute/Submit?id=" + id + "&returnUrl=" + encodeURIComponent(returnUrl) + "&channel=" + channel;
        window.location.replace(strUrl);
        return false;
    },
    /**
     * 支付宝app支付
     * @param {} id 订单号
     * @param {} channel 支付方式
     * @param {} returnUrl 支付完成时返回的URL
     * @returns {} 
     */
    alipayapp: function (id, channel, returnUrl) {
        var curHttpProtocol = window.location.protocol;
        var resultUrl = encodeURIComponent(returnUrl);
        var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Pay/GetPaySign?MallId=' + $mid + '&Id=' + id + '&Channel=' + channel + '&ResultUrl=' + resultUrl);
        appNative.pay.alipay(strUrl, resultUrl);
        return false;
    },
    /**
     * 支付宝wap支付
    * @param {} id 订单号
    * @param {} channel 支付方式
    * @param {} returnUrl 支付完成时返回的URL
     * @param {} payButton 支付按钮
     */
    alipaywap: function (id, channel, returnUrl, payButton) {
        var postData = {
            MallId: $mid,
            Id: id,
            Channel: channel,
            ResultUrl: returnUrl,
        };
        invokeAPI($SiteDomain_Pay_API + "Pay/GetPaySign", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    //todo 因为银联商务支付链接里含有空格，且不能去除，这里不能使用app.gotoPage，它会去除链接中的空格
                    window.location.href = res.d.sn;
                } else {
                    ui_ctrl.showError(res.d.e);
                    if (payButton) {
                        $(payButton).removeAttr('disabled');
                        $(payButton).removeAttr('style');
                    }
                }
            },
            errorCallback: function (res) {
                var msg = res.e + "\r\n(code:" + res.m + ")";
                ui_ctrl.showError(msg);
                if (payButton) {
                    $(payButton).removeAttr('disabled');
                    $(payButton).removeAttr('style');
                }
            }
        });
        return false;
    },

    /**
     * 微信公众号支付
    * @param {} id 订单号
    * @param {} returnUrl 支付完成时返回的URL
     */

    mppay: function (id, returnUrl, channel) {
        var strUrl = $SiteDomain + "mppay?mallId=" + $mid + "&id=" + id + "&resultUrl=" + encodeURIComponent(returnUrl) + "&returnUrl=" + encodeURIComponent(window.location.href) + "&channel=" + channel;
        app.gotoPage(strUrl);
        return false;
    },
    /**
     * 微信开放平台支付
    * @param {} id 订单号
    * @param {} channel 支付方式
    * @param {} returnUrl 支付完成时返回的URL
     */
    wxOpenPay: function (id, channel, returnUrl) {
        var curHttpProtocol = window.location.protocol;
        var resultUrl = encodeURIComponent(returnUrl);
        var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Pay/GetPaySign?MallId=' + $mid + '&Id=' + id + '&Channel=' + channel + '&ResultUrl=' + resultUrl);
        appNative.pay.weixinpay(strUrl, resultUrl);
        return false;
    },
    /**
    * 银联支付
    * @param {} id 订单号
    */
    unpay: function (id) {
        var strUrl = $SiteDomain_Pay + $mid + "/unionpay?mallId=" + $mid + "&id=" + id + "&returnUrl=" + encodeURIComponent(window.location.href);
        app.gotoPage(strUrl);
        return false;
    },
    /**
 * 平安付支付
    * @param {} id 订单号
 */
    papay: function (id) {
        var strUrl = $SiteDomain_Pay + $mid + "/papay?id=" + id + "&returnUrl=" + encodeURIComponent(window.location.href);
        window.location.replace(strUrl);
        return false;
    },
    /**
* 京东支付
* @param {} id 订单号
*/
    jdpay: function (id) {
        var strUrl = $SiteDomain_Pay + $mid + "/jdpay?id=" + id + "&returnUrl=" + encodeURIComponent(window.location.href);
        window.location.replace(strUrl);
        return false;
    },
    /**
     * 当面付js
    * @param {} id 订单号
    * @param {} payButton 支付按钮
    * @param {} returnUrl 支付完成时返回的URL
     */
    alijspay: function (id, payButton, returnUrl) {
        var postData = {
            MallId: $mid,
            Id: id,
            Channel: 21,
            ResultUrl: returnUrl,
            openid: util.getCookie('_wx_authid')
        };
        if (!postData.openid) {
            app.gotoPage($SiteDomain_Pay + $mid + "/Pay/AliJsPay?id=" + id + "&orderurl=" + encodeURIComponent(returnUrl));
            return false;
        }
        invokeAPI($SiteDomain_Pay_API + "Pay/GetPaySign", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    // 通过传入交易号唤起快捷调用方式(注意tradeNO大小写严格)
                    AlipayJSBridge.call("tradePay", {
                        tradeNO: res.d.sn
                    }, function (data) {
                        //log(JSON.stringify(data));
                        if ("9000" == data.resultCode) {
                            if (returnUrl)
                                app.gotoPage(returnUrl);
                            else
                                app.gotoPage(res.d.OrderResultUrl);
                        } else {
                            if (payButton) {
                                $(payButton).removeAttr('disabled');
                                $(payButton).removeAttr('style');
                            }
                        }
                    });
                } else {
                    ui_ctrl.showError(res.d.e);
                    if (payButton) {
                        $(payButton).removeAttr('disabled');
                        $(payButton).removeAttr('style');
                    }
                    //app.backPage();
                }
            },
            errorCallback: function (res) {
                var msg = res.e + "\r\n(code:" + res.m + ")";
                ui_ctrl.showError(msg);
                //app.backPage();
                if (payButton) {
                    $(payButton).removeAttr('disabled');
                    $(payButton).removeAttr('style');
                }
            }
        });
        return false;
    },
    /**
     * 免密支付
     * @param {} id 
     * @param {} returnUrl 
     * @param {} payButton 
     * @returns {} 
     */
    nosecpay: function (id, channel, returnUrl, payButton) {
        var postData = {
            MallId: $mid,
            Id: id,
            Channel: channel,
            ResultUrl: returnUrl,
        };
        invokeAPI($SiteDomain_Pay_API + "Pay/GetPaySign", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    if (returnUrl)
                        app.gotoPage(returnUrl);
                    else
                        app.gotoPage(res.d.OrderResultUrl);
                } else {
                    ui_ctrl.showError(res.d.e);
                    if (payButton) {
                        $(payButton).removeAttr('disabled');
                        $(payButton).removeAttr('style');
                    }
                }
            },
            errorCallback: function (res) {
                var msg = res.e + "\r\n(code:" + res.m + ")";
                ui_ctrl.showError(msg);
                if (payButton) {
                    $(payButton).removeAttr('disabled');
                    $(payButton).removeAttr('style');
                }
            }
        });
        return false;
    },
    /**
 * 微信公众号支付
* @param {} id 订单号
* @param {} returnUrl 支付完成时返回的URL
 */

    minpay: function (id, returnUrl, channel) {
        var curHttpProtocol = window.location.protocol;
        var resultUrl = encodeURIComponent(returnUrl);
        var strUrl = encodeURIComponent(curHttpProtocol + $SiteDomain_API + 'Pay/GetPaySign?MallId=' + $mid + '&Id=' + id + '&Channel=' + channel + '&ResultUrl=' + resultUrl);
        window.wx.miniProgram.navigateTo({
            url: "../pay/pay?payurl=" + strUrl + "&resulturl=" + resultUrl,
        });
        return false;
    },

    /**
    * 招行一网通支付
    */
    cmbpay: function (id, returnUrl) {
        var strUrl = $SiteDomain_Pay + $mid + "/cmbpay?id=" + id + "&returnUrl=" + encodeURIComponent(returnUrl);
        window.location.replace(strUrl);
        return false;
    },
    /**
    * 招行一网通二维码支付
   */
    cmbqrpay: function (id, returnUrl, channel) {
        var strUrl = $SiteDomain_Pay + $mid + "/cmbpay?id=" + id + "&returnUrl=" + encodeURIComponent(returnUrl) + '&Channel=' + channel;
        window.location.replace(strUrl);
        return false;
    },
    /**
* 江苏银行微信支付
* @param {} id 订单号
*/
    jsbwxpay: function (id) {
        var strUrl = $SiteDomain_Pay + $mid + "/JsbPay?id=" + id + "&returnUrl=" + encodeURIComponent(window.location.href);
        window.location.replace(strUrl);
        return false;
    },

}