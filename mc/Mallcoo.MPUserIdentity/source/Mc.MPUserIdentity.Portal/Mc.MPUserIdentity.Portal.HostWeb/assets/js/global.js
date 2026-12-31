
    //显示loading
    function showLoading() {
        if (!Zebra_loading) {
            Zebra_loading = new $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
        }
    }

    var hideLoadingFlag = true;
    //隐藏loading
    function hideLoading() {
        if (Zebra_loading && hideLoadingFlag) {
            Zebra_loading.close();
            Zebra_loading = null;
        }
    }

    //消息提示
    function dialog(str, onClose) {
        new $.Zebra_Dialog(str, {
            'buttons': false,
            'modal': false,
            'auto_close': 2000,
            'onClose': onClose || undefined
        });
    }

    //弹出层样式
    var alertBox_str = '<div id="mcDialog" class=\"ZebraDialogOverlay alertBoxMask\"></div>'
        + '<div class=\"ZebraDialog customer_pop alertBoxPop\">'
       + '<h3 class=\"ZebraDialog_Title\">'
     + '</h3><div class=\"ZebraDialog_BodyOuter\">'
            + '<div class=\"ZebraDialog_Body ZebraDialog_Icon ZebraDialog_Information\">'
                 + '<div class=\"conbox\">'
                      + '<div class=\"con\">'
                        + '</div>'
                        + '</div>'
                   + '</div>'
      + '</div><div class=\"ZebraDialog_ButtonsOuter\"><div class=\"ZebraDialog_Buttons\"><a href=\"javascript:void(0)\" class=\"ZebraDialog_Button_1\">取消</a>'
      + '<a href=\"javascript:void(0)\" class=\"ZebraDialog_Button_0\">确定</a></div></div>'
    + '</div>';

    var lib = {
        //带蒙版的loading 显示loading
        showLoadingMask: function (msg) {
        },
        //带蒙版的loading 隐藏loading
        hideLoadingMask: function () {
        },
        //显示loading
        showLoading: function (msg) {
            if (!util.isNullOrEmpty(msg)) {
                $('#loadon').show().find('span').html(msg);
            } else {
                $('#loadon').show();
            }
        },
        //隐藏loading
        hideLoading: function () {
            $('#loadon').hide();
        },
        //错误提示
        showError: function (msg) {
            $('#error').show().html(msg);
            //3秒钟后 隐藏错误提示
            setTimeout(function () {
                $('#error').hide();
            }, 3000)
        },
        showTip: function (msg) {//重命名 showError
            ui_ctrl.showError(msg);
        },
        hideError: function () {//隐藏错误提示
            $('#error').hide();
        },
        hideTip: function () {//重命名 hideError
            ui_ctrl.hideTip();
        },
        /******************************弹出层 begin********************************/
        //消息提示（简单的消息提示：一句提示，一（两）个按钮）
        mcDialog: function (message, yesButtonName, callbackYes, noButtonName, callbackNo) {
            //判断是否有确定按钮，如果有确定按钮，则显示两个（确定、取消），否则默认显示一个按钮。
            if (!yesButtonName) {
                yesButtonName = "确定";
            } else {
                yesButtonName = yesButtonName;
            }
            var buttonArr = [{ caption: "<span class='fc_default'>" + yesButtonName + "</span>", callback: callbackYes }];

            if (noButtonName) {
                buttonArr.push({ caption: "<span class='f_color333'>" + noButtonName + "</span>", callback: callbackNo });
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
                yesButtonName = "确定";
            }
            var option = {
                title: title,
                callbackYes: callbackYes,
                buttonYes: yesButtonName,
                message: message,
            }
            ui_ctrl.alertCommon(option);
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
                yesButtonName = "确定";
            }
            else if ($.isFunction(yesButtonName)) {
                callbackNo = yesButtonName;
                yesButtonName = "确定";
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
            ui_ctrl.alertCommon(option)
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
                //$(".alertBoxPop .ZebraDialog_Button_1").css('display', "none!important");
                $(".alertBoxPop .ZebraDialog_Button_1").attr('style', "display:none!important");
            }
        },
        /****************************** 弹出层 end ********************************/
        calendarInit: function () {
            $('#Birthday').mobiscroll().date({
                theme: 'ios',     // Specify theme like: theme: 'ios' or omit setting to use default
                mode: 'mixed',       // Specify scroller mode like: mode: 'mixed' or omit setting to use default
                display: 'bottom', // Specify display mode like: display: 'bottom' or omit setting to use default
                lang: 'zh',        // Specify language like: lang: 'pl' or omit setting to use default
                'dateFormat': "yy-mm-dd"
            });
        }
    };