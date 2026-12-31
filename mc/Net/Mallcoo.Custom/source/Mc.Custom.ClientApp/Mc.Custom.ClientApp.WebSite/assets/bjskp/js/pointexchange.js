var page = {
    para: {},
    minPoint: 1000,
    maxPoint: 299000,
    grade: 1000,
    isExchanging: false,
    isExchangeConfiming: false,
    init: function () {
        var postData = { MallID: $mid };
        var that = this;
        $("#s-inpu").val(this.minPoint);
        invokeAPI($SiteDomain_API + "bjskp/ExchangeDetail", postData, {
            successCallback: function (res) {
                var currPoint = res.d.CurrentPoint;
                $("#curPoint").text(currPoint);
                if (currPoint >= that.minPoint) {
                    //$('#coupon_lab').show();
                    var _tryuse = parseInt(currPoint / that.grade) * that.grade;
                    $('#s-inpu').val(Math.min(_tryuse, that.maxPoint));
                    that.exChangeValid();
                    //自动预计算
                    //that.exChangeConfirm();
                } else {
                    //没有足够积分
                    //$('#coupon_lab').hide();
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
    exChangeValid: function () {
        var point = $("#s-inpu").val();
        if (point % this.grade != 0) {
            $("#message1").hide();
            $("#message2").html("请输入" + this.grade + "的倍数").show();
            $("#exchange").addClass("disabled").attr('disabled', 'disabled');
            return;
        }
        if (point > this.maxPoint){
            $("#message1").hide();
            $("#message2").html("超过单次可兑换上限").show();
            $("#exchange").addClass("disabled").attr('disabled', 'disabled');
        }
        else {
            $("#message2").hide();
        }
        $("#exchange").removeClass("disabled").removeAttr('disabled');
    },
    exChangeConfirm: function (cb) {
        var that = this;
        var point = $("#s-inpu").val();
        //if (cb == undefined && typeof that.para.minMoney != "undefined") {
        //    that.para.point = point;
        //    that.para.money = that.para.minMoney * point / that.minPoint;
        //    $("#message2").hide();
        //    $('#all-price').html(that.para.money).parents("#message1").show();
        //    return;
        //}

        var postData = { MallID: $mid, UID: util.getCookie("_uid"), Point: point };
        invokeAPI($SiteDomain_API + "bjskp/PrepareVipProcPointCoupon", postData, {
            successCallback: function (res) {
                //console.log(res);
                var data = res.d;
                //$('#coupon_lab').show();

                var str = doT.template($('#coupon_temp').html())(data);
                //$('#coupon_tag').html(str);
                $('#coupon_use_bonus').html(point);
                $('#coupon_tag_modal').html(str);
                if (data.ProcType === "3") {
                    //多券打包
                    //that.para.CouponType = data.CentToCouponlist.CentToCoupon[0].CouponType;
                    that.para.CouponType = data.CouponType;
                } else if (data.ProcType === "4") {
                    //多券单选-默认值
                    if (that.para.CouponType !== undefined) {
                        //page.switchCouponType($('#coupon_tag input[value="' + that.para.CouponType + '"]').parent().parent()[0]);
                        page.switchCouponType($('#coupon_tag_modal input[value="' + that.para.CouponType + '"]').parent().parent()[0]);
                    } else {
                        //page.switchCouponType($('#coupon_tag span')[0]);
                        page.switchCouponType($('#coupon_tag_modal span')[0]);
                    }
                }

                ui_ctrl.mcDialogCustom($('#coupon_lab_modal').html(),
                    "是",
                    function () {
                        that.getUserInfo(data.Mobile);
                        that.showCheckCode();
                        page.isExchangeConfiming = false;
                    },
                    "否",
                    function () {
                        page.isExchangeConfiming = false;
                    }
                );

                //if (that.para.minMoney == undefined) {
                //    that.para.minMoney = res.d;
                //}

                that.para.point = point;
                //$("#message2").hide();
                //$('#all-price').html(res.d).parents("#message1").show();
                if (typeof cb == "function") {
                    cb();
                }
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
                page.isExchangeConfiming = false;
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
        var postData = { MallID: $mid };
        invokeAPI($SiteDomain_API + "bjskp/GetCode", postData, {
            successCallback: function (res) {
                page.isGetCode = false;
                if ($(this).text().indexOf("秒") > -1) {
                    return;
                }
                var start = 60;
                $(".getcode").eq(1).text(start + "秒后重试").addClass('disabled').attr('disabled', 'disabled');
                count(start);

                function count(val) {
                    var $getCode = $(".getcode").eq(1);
                    if (val === 0) {
                        $getCode.text("获取验证码").removeClass('disabled').removeAttr('disabled');
                        return;
                    } else {
                        if (!$getCode.hasClass('disabled')) {
                            $getCode.addClass('disabled').attr('disabled', 'disabled');
                        }
                    }
                    $getCode.text(val + "秒后再试");
                    val--;
                    setTimeout(function () { count(val--); }, 1000);
                }
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
                page.isGetCode = false;
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    doExchange: function (isAsync) {
        var result = true;
        if (isAsync === undefined) {
            isAsync = true;
        }
        var that = this;
        var code = $(".setcode").eq(1).val();
        var postData = { MallID: $mid, UsePoint: this.para.point, Code: code, CouponType: this.para.CouponType };
        invokeAPI($SiteDomain_API + "bjskp/DoExchange", postData, {
            async: isAsync,
            successCallback: function (res) {
                //that.dialog.close();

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
                //刷新
                setTimeout(function () {
                    location.href = location.href;
                }, 2000);
                result = true;
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showError(res.e);
                page.isExchanging = false;
                result = false;
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
        return result;
    },
    eventBind: function () {
        var that = this;

        $('.mc_count').mcCount({
            grade: that.grade,
            max: that.maxPoint,
            min: that.minPoint,
            v: that.minPoint,
            callback: function (v) {
                that.exChangeValid();
                //that.exChangeConfirm();
            }
        });

        $(document).on("click", ".getcode", function () {
            if (!page.isGetCode) {
                page.isGetCode = true;
                that.getCode();
            }
        });

        $("#exchange").click(function () {
            if (page.isExchangeConfiming) {
                return;
            }
            page.isExchangeConfiming = true;

            that.exChangeValid();
            that.exChangeConfirm();

            //var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
            //$(".bounced .tel").text("请使用" + userInfo.mobile.substring(0, 3) + "****" + userInfo.mobile.substring(7) + "手机接收验证码");
            //that.exChangeConfirm(function () {
            //    ui_ctrl.mcDialog("您当前需要兑换积分为" + that.para.point + "，是否确认兑换？",
            //        "确定",
            //        function () {
            //            that.showCheckCode();
            //            page.isExchangeConfiming = false;
            //        },
            //        "取消",
            //        function () {
            //            page.isExchangeConfiming = false;
            //        });
            //});
        });
    },
    showCheckCode: function () {
        var that = this;
        page.isExchanging = false;

        $(".ZebraDialog").remove();
        ui_ctrl.mcDialogCustom($('.customer_pop2').html(), '确定', function () {
            var code = $(".setcode").eq(1).val();
            if (code.trim() == "") {
                lib.showError("验证码不能为空");
                return false;
            }
            if (page.isExchanging) {
                return false;
            }
            page.isExchanging = true;
            lib.showLoading();
            return that.doExchange(false);
        }, '取消', function () { });
        //this.dialog = $.Zebra_Dialog('', {
        //    'source': { 'inline': $('.customer_pop2').html() },
        //    'buttons': [
        //        {
        //            caption: '确定', callback: function () {
        //                var code = $(".setcode").eq(1).val();
        //                if (code.trim() == "") {
        //                    lib.showError("验证码不能为空");
        //                    return false;
        //                }
        //                if (page.isExchanging) {
        //                    return false;
        //                }
        //                page.isExchanging = true;
        //                lib.showLoading();
        //                that.doExchange();
        //                return false;
        //            }
        //        },
        //        { caption: '取消', callback: function () { } }],
        //    'custom_class': 'customer_prompt',
        //    'show_close_button': false,
        //    'onClose': function () {
        //        page.isExchanging = false;
        //    }
        //});
    },
    getUserInfo: function (mobile) {
        //var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
        $(".bounced .tel").text("请使用" + mobile + "手机接收验证码");
        //that.exChangeValid();
        //that.exChangeConfirm(function () {
        //    ui_ctrl.mcDialog("您当前需要兑换积分为" + that.para.point + "，是否确认兑换？",
        //        "确定",
        //        function () {
        //            that.showCheckCode();
        //            page.isExchangeConfiming = false;
        //        },
        //        "取消",
        //        function () {
        //            page.isExchangeConfiming = false;
        //        });
        //});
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
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        });
    },
    switchCouponType(obj) {
        var _this = $(obj);
        var _radio = _this.find('input').first();
        _radio[0].checked = true;
        _radio.parent().prev().removeClass('Sicon-nocheck').addClass('Sicon-check').parent().siblings().children().first().addClass('Sicon-nocheck').removeClass('Sicon-check');
        page.para.CouponType = _radio.val();
    }
};