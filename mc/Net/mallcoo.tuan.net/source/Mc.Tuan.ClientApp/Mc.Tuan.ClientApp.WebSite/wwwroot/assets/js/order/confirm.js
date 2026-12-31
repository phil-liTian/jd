var _tid = util.getQueryString('tid');//团购编号
var payTypeDict = {};//支付类型
var btnCommit = false;//是否提交了订单
var maxLimit = 99;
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
                        imgSrc = util.formatImgUrl(data.Tuan.BigImage, 750, 312, 1);
                    $('#pic').attr("src", imgSrc);
                    $('#tuan_name').text(data.Tuan.Name);
                    $('#price').text('￥' + data.Tuan.Price.toFixed(2));
                    $('#price').attr("data-value", data.Tuan.Price);
                    $('#dis_box').attr("data-href", $SiteDomain + $mid + '/tuan/detail?tid=' + data.Tuan.Id);
                    if (data.IsLimit) {
                        $('#limit').html('限购' + data.BuyLimit + '件');
                        maxLimit = data.BuyLimit;
                    }
                    $('#s-inpu').attr("data-maxcount", maxLimit);
                    $('#all-price').html(data.Tuan.Price.toFixed(2));
                    $('#apply').html('￥' + data.Tuan.Price.toFixed(2));
                    $('#mc_count').mcCount({//计算总价
                        max: maxLimit,
                        callback: function (v) {
                            calculate(v);
                        }
                    });
                    calculate($("#s-inpu").val());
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
    getPayType: function () {//获取支付类型
        var postData = {
            MallId: $mid,
            datasource: _type //数据来源
        };
        invokeAPI($SiteDomain_API + "Order/GetPayType", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var data = res.d;
                    if (data.length > 0) {
                        payTypeDict = {};
                        for (var i in data) {
                            payTypeDict[data[i].PayType] = data[i].PayTypeName;
                        }
                        initPayType();
                    }
                }
                else{
                    dialog("加载失败，请重试");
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
            CaptchKey: $('#captchkey').val(),
            Captch: $('#captch').val(),
        };
        if (!isObjectValueEqual(postData, orderData)) {//订单数据不一样
            _r = Guid.newGuid().toString();
            orderData = $.extend(true, {}, postData);
        }
        postData._R = _r;
        var btn = $('#btnTuan');
        $(btn).css("background-color", "#cccccc !important");
        btnCommit = true;
        invokeAPI($SiteDomain_API + "Order/Create", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.m == 1) {
                    var href = $SiteDomain + $mid + '/order/payment?oid=' + res.d.OrderId;//跳转支付页
                    app.gotoPage(href);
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
    },
};

var initPayType = function () {//初始化支付方式
    if (!payTypeDict) {
        return;
    }
    var html = '';
    for (var k = 0; k < dataConfig.payTypeSort.length; k++) {
        var i = dataConfig.payTypeSort[k];

        if (!payTypeDict.hasOwnProperty(i)) {
            continue;
        }

        if (_type == 1 || _type == 2)//从APP中打开，则只显示支付宝或微信的APP支付
        {
            if (i != 9 && i != 2 && i != 13) {
                continue;
            }
        }
        else {//从网站打开
            //在微信浏览器打开，则只显示微信公众平台支付（Wap）
            if ($IsFromMp == 'True') {
                if (i != 8 && i != 13) {
                    continue;
                }
            } else {
                //非微信内置浏览器打开，则只显示支付宝wap支付
                if (i != 10 && i != 13) {
                    continue;
                }
            }
        }

        var ptName = payTypeDict[i];
        var className = "";
        if (dataConfig.payType[i]) {
            ptName = dataConfig.payType[i].name;
            className = dataConfig.payType[i].className;
        }
        html += '<li data-paytype="' + i + '"><i class="' + className + '"></i>' + ptName + '<span class="fr"><i class="Sicon-nocheck"></i></span></li>';
    }

    $('#paytype').html('<ul>' + html + '</ul>');
    $('.Sicon-nocheck:first').addClass('Sicon-radio');
};

$(document).tapDelegate('#paytype li', function () {
    var _this = $(this);
    $('.Sicon-nocheck').removeClass('Sicon-radio');
    _this.find('.Sicon-nocheck').addClass('Sicon-radio');
});

$(document).tapDelegate('#btnTuan', confirm.createOrder)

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
