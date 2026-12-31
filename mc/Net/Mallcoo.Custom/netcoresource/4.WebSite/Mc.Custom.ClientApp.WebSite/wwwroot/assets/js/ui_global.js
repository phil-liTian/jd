;
var global = {
    //倒计时（登陆、注册）
    countdown: function () {
        var n = 60;
        lib.hideError();
        $("#input_mobile").parent().removeClass("errorbor");
        $('#get_code').addClass('disabled');
        var t = setInterval(function () {
            if (n == 0) {
                clearInterval(t);
                $('#get_code').html('发送验证码');
                $('#get_code').removeClass('disabled');
                n = 60;
                return false;
            }
            $('#get_code').html(' ' + n-- + ' 秒后重试');
        }, 1000);
    },
    countdown_base: function (codeBtn) {
        var n = 60;
        lib.hideError();
        $("#input_mobile").parent().removeClass("errorbor");
        $('#' + codeBtn).addClass('disabled');
        var t = setInterval(function () {
            if (n == 0) {
                clearInterval(t);
                $('#' + codeBtn).html('发送验证码');
                $('#' + codeBtn).removeClass('disabled');
                n = 60;
                return false;
            }
            $('#' + codeBtn).html(' ' + n-- + ' 秒后重试');
        }, 1000);
    },
    //注册成功页倒计时，返回上一页
    countRegistDown: function (backUrl) {
        var n = 5;
        var t1 = setInterval(function () {
            if (n == 0) {
                clearInterval(t1);
                ui_ctrl.showLoading("页面跳转中...")
                app.gotoPage(backUrl);
                return false;
            }
            $('#backBtn').html('返回(' + n-- + ')');
        }, 1000);
    },
    //个人中心开卡中 刷新按钮 倒计时
    countCardProgressingdown:function(){
        var n = 30;
        $('#refres').addClass('disabled');
        var t = setInterval(function () {
            if (n == 0) {
                clearInterval(t);
                $('#refres').html('刷新');
                $('#refres').removeClass('disabled');
                n = 60;
                return false;
            }
            $('#refres').html(' ' + n-- + ' 秒后重试');
        }, 1000);
    },
    /******************************弹出层 begin********************************/
    //消息提示（简单的消息提示：一句提示，一（两）个按钮）
    mcDialog: function (message, yesButtonName, callbackYes, noButtonName, callbackNo) {
        //判断是否有确定按钮，如果有确定按钮，则显示两个（确定、取消），否则默认显示一个按钮。
        if (!yesButtonName) {
            yesButtonName = "好的";
        } else {
            yesButtonName = yesButtonName;
        }
        var buttonArr = [{ caption: yesButtonName, callback: callbackYes }];

        if (noButtonName) {
            buttonArr.push({ caption: noButtonName, callback: callbackNo });
        }
        new $.Zebra_Dialog("<p class='taC f_tipcolor' style='padding:20px 0;'>" + message + "</p>", {
            'buttons': true,//是否有button按钮
            'modal': false,
            'buttons': buttonArr,//按钮
            'custom_class': 'customer_pop',//自定义样式
            'show_close_button': false,//是否显示关闭按钮
        });
    },
    //模拟带回执的Alert
    mcAlert: function (message, title, callbackYes, yesButtonName) {
        if (!message) {
            message = "";
        }
        if (!title) {
            title = "提示";
        }
        else if ($.isFunction(title)) {
            if (callbackYes) {
                yesButtonName = callbackYes;
            }

            callbackYes = title;
            title = "提示";
        }
        if (!yesButtonName) {
            yesButtonName = "好的";
        }
        var option = {
            title: title,
            callbackYes: callbackYes,
            buttonYes: yesButtonName,
            message: message,
        }
        lib.alertCommon(option);
    },
    //模拟带回执的Confirm
    mcConfirm: function (message, title, callbackYes, yesButtonName, callbackNo, noButtonName, closeYesButtonHideDiv) {
        if (!message) {
            message = "";
        }
        //判断是否关闭YES按钮点击后立刻隐藏DIV功能
        closeYesButtonHideDiv = (closeYesButtonHideDiv == undefined ? false : closeYesButtonHideDiv);

        if (!title) {
            title = "提示";
        }
        else if ($.isFunction(title)) {//未输入title
            if (callbackYes) {
                if ($.isFunction(callbackYes)) {
                    callbackNo = callbackYes
                    if (yesButtonName) {
                        noButtonName = yesButtonName;
                    }
                }
                else {
                    if (yesButtonName) {
                        if ($.isFunction(yesButtonName)) {
                            callbackNo = yesButtonName
                        }
                        else {
                            noButtonName = yesButtonName
                        }
                    }
                    yesButtonName = callbackYes;
                }
            }
            callbackYes = title;
            title = "提示";
        }

        if (!yesButtonName) {
            yesButtonName = "好的";
        }
        else if ($.isFunction(yesButtonName)) {
            callbackNo = yesButtonName;
            yesButtonName = "好的";
        }
        if (!noButtonName) {
            noButtonName = "取消";
        }

        var option = {
            title: title,
            callbackYes: callbackYes,
            callbackNo: callbackNo,
            buttonYes: yesButtonName,
            buttonNo: noButtonName,
            message: message,
            closeYesButtonHideDiv: closeYesButtonHideDiv
        }
        lib.alertCommon(option)
    },
    alertCommon: function (option) {
        var title = option.title;
        var callbackYes = option.callbackYes;
        var callbackNo = option.callbackNo;
        var buttonYes = option.buttonYes;
        var buttonNo = option.buttonNo;
        var message = option.message;


        if ($('#mcDialog').length > 0) {
            $('#mcDialog').remove();
            $('.alertBoxPop').remove();
        }
        $(alertBox_str).appendTo($("body"));

        $(".alertBoxMask").css({
            "position": "fixed",
            "left": "0px",
            "top": "0px",
            "opacity": 0.9,
            "display": "block"
        });
        $(".alertBoxPop .ZebraDialog_Title").html(title);
        $(".alertBoxPop .ZebraDialog_Button_0").html(buttonYes);
        $(".alertBoxPop .con").html(message);
        $(".alertBoxPop").css({
            "position": "fixed",
            "visibility": "visible",
            "opacity": 1,
            "display": "block"
        });

        $(".alertBoxPop .ZebraDialog_Button_0").click(function () {
            if (!option.closeYesButtonHideDiv) {
                $(".alertBoxMask").css({ "display": "none" });
                $(".alertBoxPop").css({ "display": "none" });
            }
            if (callbackYes) {
                callbackYes();
            }
        });
        if (buttonNo) {
            $(".alertBoxPop .ZebraDialog_Button_1").html(buttonNo);
            $(".alertBoxPop .ZebraDialog_Button_1").click(function () {
                $(".alertBoxMask").css({ "display": "none" });
                $(".alertBoxPop").css({ "display": "none" });
                if (callbackNo) {
                    callbackNo();
                }
            });
        }
        else {
            $(".alertBoxPop .ZebraDialog_Button_1").css('display', "none!important");
        }
    },
    /****************************** 弹出层 end ********************************/
}