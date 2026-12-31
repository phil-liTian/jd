var page = {
    para: null,
    minPoint: 1000,
    maxPoint: 299000,
    grade: 1000,
    isExchanging: false,
    init: function () {
        var postData = { MallID: $mid };
        var that = this;
        var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
        if (userInfo != null && userInfo.mobile != undefined) {
            that.para = { mobile: userInfo.mobile };
        }
        else {
            that.para = { mobile: "" };
        }
        $("#s-inpu").val(this.minPoint);
        invokeAPI($SiteDomain_API + "PointExchange/ExchangeDetail", postData, {
            successCallback: function (res) {
                var currPoint = res.d.CurrentPoint;
                $("#curPoint").text(currPoint);
                if (currPoint >= that.minPoint) {
                    that.exChangeConfirm();
                }
                lib.hideLoading();
                $("#exchangeRuleDesc").html(res.d.ExchangeRuleDesc.replace(new RegExp("\\n", "g"), "<br/>").replace(new RegExp("\\n\\r", "g"), "<br/>").replace(new RegExp("\\r", "g"), "<br/>"));
            },
            errorCallback: function (res) {
                lib.hideLoading();
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                //lib.hideLoading();
            }
        }, 1);


    },
    exChangeConfirm: function (cb) {
        var point = $("#s-inpu").val();
        if (point % this.minPoint != 0) {
            $("#message1").hide();
            $("#message2").html("请输入" + this.minPoint + "的倍数").show();
            $("#exchange").addClass("disabled");
            return;
        }
        else {
            $("#message2").hide();
        }
        var that = this;
        $("#exchange").removeClass("disabled");
        //if (cb == undefined && typeof that.para.minMoney != "undefined") {
        //    that.para.point = point;
        //    that.para.money = that.para.minMoney * point / that.minPoint;
        //    $("#message2").hide();
        //    $('#all-price').html(that.para.money).parents("#message1").show();
        //    return;
        //}

        var postData = { MallID: $mid, UID: util.getCookie("_uid"), UsePoint: point };
        invokeAPI($SiteDomain_API + "PointExchange/DoExchangeConfirm", postData, {
            successCallback: function (res) {
                if (that.para.minMoney == undefined) {
                    that.para.minMoney = res.d;
                }

                that.para.money = res.d;
                that.para.point = point;
                $("#message2").hide();
                $('#all-price').html(res.d).parents("#message1").show();
                if (typeof cb == "function") {
                    cb();
                }
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                //if (typeof cb == "function") {
                lib.showLoading();
                //}
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    getCode: function () {
        var postData = { MallID: $mid, SMSType: 6, Mobile: this.para.mobile };
        invokeAPI($SiteDomain_API + "PointExchange/GetCode", postData, {
            successCallback: function (res) {
                if ($(this).text().indexOf("秒") > -1) {
                    return;
                }
                var start = 60;
                $(".getcode").eq(1).text(start + "秒后重试");
                count(start);

                function count(val) {
                    var $getCode = $(".getcode").eq(1);
                    if (val == 0) {
                        $getCode.text("获取验证码");
                        return;
                    }
                    $getCode.text(val + "秒后再试");
                    val--;
                    setTimeout(function () { count(val--) }, 1000);
                }
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading("验证码发送中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    doExchange: function () {
        var that = this;
        var code = $(".setcode").eq(1).val();
        var postData = { MallID: $mid, SMSType: 6, Mobile: this.para.mobile, UID: util.getCookie("_uid"), UsePoint: this.para.point, Code: code };
        that.isExchanging = true;
        invokeAPI($SiteDomain_API + "PointExchange/DoExchange", postData, {
            successCallback: function (res) {
                that.isExchanging = false;
                that.dialog.close();

                var remainPoint = parseInt($("#curPoint").text()) - parseInt(that.para.point)
                $("#curPoint").text(remainPoint);
                lib.showError("兑换成功");

                $("#s-inpu").val(that.minPoint);
                if (remainPoint >= that.minPoint) {
                    $('#all-price').html(that.para.minMoney).parents("#message1").show();
                }
                else {
                    $('#all-price').html("--").parents("#message1").show();
                }
            },
            errorCallback: function (res) {
                that.isExchanging = false;
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    eventBind: function () {
        var that = this;

        $('.mc_count').mcCount({
            grade: that.grade,
            max: that.maxPoint,
            min: that.minPoint,
            v: that.minPoint,
            callback: function (v) {
                that.exChangeConfirm();
            }
        });

        $(document).on("click", ".getcode", function () {
            that.getCode();
        })

        $("#exchange").click(function () {
            $(".tel").text("请使用" + that.para.mobile.substring(0, 3) + "****" + that.para.mobile.substring(7) + "手机接收验证码");
            that.exChangeConfirm(function () {
                ui_ctrl.mcConfirm("您当前需要兑换积分为" + that.para.point + "，可兑换礼金" + that.para.money + "，是否确认兑换？", "积分换礼金", function () {
                    that.showCheckCode();
                })
            });
        });
    },
    showCheckCode: function () {
        var that = this;
        this.dialog = $.Zebra_Dialog('', {
            'source': { 'inline': $('.customer_pop2').html() },
            'buttons': [
                {
                    caption: '确定', callback: function () {
                        if (that.isExchanging) {
                            return false;
                        }
                        var code = $(".setcode").eq(1).val();
                        if (code.trim() == "") {
                            lib.showError("验证码不能为空");
                            return false;
                        }
                        that.doExchange();
                        return false;
                    }
                },
                { caption: '取消', callback: function () { } }],
            'custom_class': 'customer_prompt',
            'show_close_button': false,
        });
    },
    getMallExtentionConfig: function () {
        var that = this;
        var postData = {
            MallID: $mid,
            ConfigKey: "PointExchangeMinMaxGrade"
        }
        invokeAPI($SiteDomain_API + "MallExtentionConfig/GetMallExtentionConfig", postData, {
            successCallback: function (res) {
                ///有配置项，读取配置项内容
                var ConfigValue = res.d.ConfigValue;
                if (ConfigValue != null) {
                    var configData = JSON.parse(ConfigValue);
                    that.minPoint = configData.min;
                    that.maxPoint = configData.max;
                    that.grade = configData.grade;
                    that.eventBind();
                    that.init();
                }
            },
            errorCallback: function (err) {
                ///无配置项，使用默认数据
                that.eventBind();
                that.init();
            }
        });
    }
}