var _tid = util.getQueryString('tid');//团购编号
var payTypeDict = {};//支付类型
var btnCommit = false;//是否提交了订单
var maxLimit = 100;
var _r = Guid.newGuid();//订单生成码
var orderData = {};//订单数据
var version = 0;
var confirm = {
    get: function () {
        var postData = {
            MallID: _mid,
            TuanId: _tid
        };
        invokeAPI($SiteDomain_API + "Tuan/DetailConfirm", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    data = res.d;
                    version = res.d.Tuan.Version;
                    var imgSrc = '';
                    if (!util.isNullOrEmpty(data.Tuan.SmallImage))
                        imgSrc = util.formatImgUrl(data.Tuan.SmallImage, 160, 160,1);
                    else
                        imgSrc = util.formatImgUrl(data.Tuan.BigImage, 160, 160, 1);
                    $('#pic').attr("src", imgSrc);
                    $('#tuan_name').text(data.Tuan.Name);
                    $('#price').text('￥' + data.Tuan.Price.toFixed(2));
                    $('#price').attr("data-value", data.Tuan.Price);

                    $("#buyerMsgDiv").hide();
                    if (data.IsOpenBuyerMsg) {
                        $("#buyerMsgDiv").show();
                        if (data.Tuan.BuyerMsgTitle != null && data.Tuan.BuyerMsgTitle != '')
                            $('#buyerMsgTitle').text(data.Tuan.BuyerMsgTitle);
                        if (data.Tuan.BuyerMsgTip != null && data.Tuan.BuyerMsgTip != '')
                            $('#buyerMsg').attr('placeholder', data.Tuan.BuyerMsgTip);
                    }

                    $('#dis_box').attr("data-href", $SiteDomain + $mid + '/tuan/detail?tid=' + data.Tuan.Id + '&_st_rid' + data.Tuan.Id);
                    var bLiParams = data.Tuan.BuyLimitParams
                    if (bLiParams.IsOpenLimit) {
                        //最大可购买数量
                        var maxLimitNum = data.IsBuyChanceLimit && data.CanUseBuyChance < bLiParams.BuyableQuantity ? data.CanUseBuyChance : bLiParams.BuyableQuantity;
                        maxLimit = maxLimitNum > 100 ? 100 : maxLimitNum
                        var limitStr = bLiParams.DayBuyLimit > 0 ? '每日限购' + bLiParams.DayBuyLimit + '件' : ''
                        limitStr = bLiParams.WeekBuyLimit > 0 ? '每周限购' + bLiParams.WeekBuyLimit + '件' : limitStr
                        limitStr = bLiParams.MonthBuyLimit > 0 ? '每月限购' + bLiParams.MonthBuyLimit + '件' : limitStr
                        limitStr += bLiParams.SingleBuyLimit > 0 ? limitStr ? '，单笔限购' + bLiParams.SingleBuyLimit + '件' : '单笔限购' + bLiParams.SingleBuyLimit + '件' : limitStr
                        var max = '最多可购买' + bLiParams.GeneralBuyLimit + '件'
                        limitStr += bLiParams.GeneralBuyLimit > 0 ? limitStr ? ',' + max : max : ''
                        $('#limit').html('(' + limitStr + ')');     
                    }
                    else if (bLiParams.GeneralBuyLimit == 0) {
                        maxLimit = data.IsBuyChanceLimit ? data.CanUseBuyChance > 100 ? 100 : data.CanUseBuyChance : 100
                        if (data.IsBuyChanceLimit) {
                            $('#limit').html('(最多可购买' + maxLimit + '件)');
                        }
                    }

                    var minLimit = data.Tuan.BuyMinLimit;
                    $('#s-inpu').attr("data-maxcount", maxLimit);
                    $('#s-inpu').attr("data-mincount", minLimit);
                    $('#s-inpu').val(minLimit);
                    $('#all-price').html(data.Tuan.Price.toFixed(2));
                    $('#apply').html('￥' + data.Tuan.Price.toFixed(2));
                    $('#mc_count').mcCount({//计算总价
                        max: maxLimit,
                        min: minLimit,
                        callback: function (v) {
                            calculate(v);
                        }
                    });
                    calculate(minLimit);
                }
            },
            errorCallback: function (res) {
                ui_ctrl.showError(errMsg(res));
                if (res != null) {
                    if (res.m == 1601 || res.m == 1602 || res.m == 1607) {
                        app.gotoPage($SiteDomain + $mid + '/tuan/index');
                    }
                }
            }
        });
    },
    createOrder: function () {
        if (util.isNullOrEmpty($token)) {
            ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
                app.gotoPage($LoginUrl);
            })
        }
        if (btnCommit)
            return;

        //下单
        var postData = {
            Count: $('#s-inpu').val(),
            TuanId: _tid,
            TuanPrice: $('#price').data('value'),
            Channel: $('.Sicon-radio').parent().parent().data('paytype'),
            MallId: $mid,
            datasource: _type,
            TuanVersion: version,
            SSL: 'https:' == document.location.protocol,
            CaptchKey: $('#captchkey').val(),
            Captch: $('#captch').val(),
            BuyerMessage:$('#buyerMsg').val(),
        };
        if (!isObjectValueEqual(postData, orderData)) {//订单数据不一样
            _r = Guid.newGuid().toString();
            orderData = $.extend(true, {}, postData);
        }
        postData._R = _r;
        var btn = $('#btnTuan');
        $(btn).css("background-color", "#cccccc !important");
        btnCommit = true;
        invokeAPI($SiteDomain_API + "Order/CreateNew", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.m == 1) {
                    if (res.d.PayOrderCreated) {
                        var href = GetNewPayUri(res.d.OrderId);//跳转支付页
                        app.gotoPage(href);
                    } else {
                        //支付单创建失败，底部下单按钮变成支付
                        $('#orderid').val(res.d.OrderId);
                        $(document).tapUnDelegate('#btnTuan');
                        $(document).tapDelegate('#btnTuan', createpayorder);
                        btnCommit = false;
                        $(btn).html('支付').removeAttr("style");
                        ui_ctrl.showError('创建支付单失败');
                    }
                }
            },
            errorCallback: function (res) {
                if (res && res.m) {
                    if (res.m == 1529) {//需要验证码
                        btnCommit = false;
                        $(btn).removeAttr("style");
                        confirm.showCaptch(res);
                    } else if (res.m == 1530) {//验证码错误
                        btnCommit = false;
                        $(btn).removeAttr("style");
                        ui_ctrl.showError(errMsg(res));
                        confirm.showCaptch(res);
                    } else if (res.m == 1602 || res.m == 1603 || res.m == 1604 || res.m == 1601 || res.m == 1605) {//团购（不存在、冻结、未开始、结束、卖光）
                        ui_ctrl.showError(errMsg(res));
                    } else if (res.m == 1502 || res.m == 1501) {//团购库存不足，团购价格变更
                        ui_ctrl.showError(errMsg(res));
                        setTimeout(function () {
                            app.pageRefresh();
                        }, 3000);//页面刷新
                    } else if (res.m == 1405) {//用户未验证手机号
                        ui_ctrl.mcDialog("你尚未验证手机号", "确定", function () {
                            //app.gotoPage($SiteDomain_UserCenter + $mid + "/bindmobile");
                            app.gotoPage($Bindmobile);
                        });
                    } else {
                        ui_ctrl.showError(res.e);
                        btnCommit = false;
                        $(btn).removeAttr("style")
                    }
                } else {
                    ui_ctrl.showError(res.e);
                    btnCommit = false;
                    $(btn).removeAttr("style")
                }
            }
        });

    },
    refreshCaptch: function () {
        var postData = {
            MallId: $mid,
        };
        invokeAPI($SiteDomain_API + "Order/RefreshCaptch", postData, {
            successCallback: confirm.onRefreshCaptchResponse
        });
    },
    onRefreshCaptchResponse: function (res) {
        if (res != null && res.d != null) {
            $('#captchkey').val(res.d.CaptchKey);
            $('#code').attr('src', res.d.Captch);
        }
    },
    showCaptch: function (res) {
        $('#captchkey').val(res.d.CaptchKey);
        var template = doT.template($('#captchtemplate').html());
        var html = template(res.d);
        ui_ctrl.mcConfirm(html, "输入验证码", confirm.createOrder, "提交", function () {
            $('#captchkey').val('');
            $('#captch').val('');
        }, "取消");
    }
};

$(document).tapDelegate('#btnTuan', confirm.createOrder);

//创建支付单
function createpayorder() {
    if (util.isNullOrEmpty($token)) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    }
    if (btnCommit)
        return;
    var postData = {
        MallId: $mid,
        SSL: 'https:' == document.location.protocol,
        Id: $('#orderid').val(),
    };
    var btn = this;
    $(btn).css("background-color", "#cccccc !important");
    btnCommit = true;
    invokeAPI($SiteDomain_API + "Order/CreatePayOrder", postData, {
        successCallback: function (res) {
            if (res != null && res.m == 1) {
                var href = GetNewPayUri($('#orderid').val());//跳转支付页
                app.gotoPage(href);
            } else {
                btnCommit = false;
                $(btn).removeAttr("style");
            }
        },
        errorCallback: function (res) {
            btnCommit = false;
            $(btn).removeAttr("style");
        }
    });
}

//计算价格
function calculate(v) {
    var price = $('#price').data('value');
    var total = (v * price).toFixed(2);
    $('#all-price').html(total);
    $('#apply').html('￥' + total);
};

//检查对象是否相等
function isObjectValueEqual(a, b) {
    var aProps = Object.getOwnPropertyNames(a);
    var bProps = Object.getOwnPropertyNames(b);
    if (aProps.length != bProps.length) {
        return false;
    }
    for (var i = 0; i < aProps.length; i++) {
        var propName = aProps[i];
        if (a[propName] !== b[propName]) {
            return false;
        }
    }
    return true;
}
