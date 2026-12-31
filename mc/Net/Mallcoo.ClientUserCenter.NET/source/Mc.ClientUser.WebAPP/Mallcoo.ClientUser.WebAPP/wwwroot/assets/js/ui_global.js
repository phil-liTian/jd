;
var global = {

    //拼接回传数据,,,当开卡字段非必填时，json字符串不需传值给api
    getReturnString: function (fieldList) {
        var list = fieldList;
        var settings = "";
        if (!util.isNullOrEmpty(list)) {
            settings = "{";
            for (var i = 0; i < list.length ; i++) {
                var val = $("#" + list[i].Name).val();
                var each = "";
                //验证非空
                if (list[i].IsMust) {
                    switch (list[i].Type) {
                        case 1:
                        case 2:
                        case 3:
                        case 9://数字
                        case 11://密码
                            val = $("#" + list[i].Name).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                                break;
                            }
                            break;
                        case 6://日期
                            val = $("#" + list[i].Name).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                                break;
                            }
                            break;
                        case 4://Radiobutton 单选
                        case 5://多选框
                        case 14://多选类（CheckBox）
                            val = $('#' + list[i].Name).data('id');
                            if (util.isNullOrEmpty(val) || val.length <= 0) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                                break;
                            }
                            //$("#" + list[i].Name + " li").each(function () {
                            //    if (!$(this).hasClass("cur"))
                            //        val.push($(this).data("id"));
                            //})
                            //if (util.isNullOrEmpty(val) || val.length <= 0) {
                            //    ui_ctrl.mcDialog('请选择' + list[i].Desc);
                            //    return false;
                            //    break;
                            //}
                            break;
                        case 7://单选类 Dropdownbox下拉框
                            val = $("#txt" + list[i].Name).attr('data-val');
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                                break;
                            }
                            break;
                        case 8://(util.isNullOrEmpty($("#txtProvince").data('val')) || $("#txtProvince").data('val') == 0) || (util.isNullOrEmpty($("#txtCity").data('val')) || $("#txtCity").data('val') == 0) || 
                            if ((util.isNullOrEmpty($("#txtDistricts").data('val')) || $("#txtDistricts").data('val') == '0|0|0|')) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                                break;
                            }
                            break;
                        case 12://省市区
                        case 15://多级联动下拉框
                            var pcdVal = $('#txt' + list[i].Name).val();//$('.region_N').val();
                            var pcdCodes = $('#txt' + list[i].Name).attr('data-codes');
                            if (!(pcdVal && pcdCodes)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 10://图片
                            var imgVal = $('#' + list[i].Name).attr('data-url');
                            if (!imgVal) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 13://车牌号
                            val = '';
                            $('#' + list[i].Name).children('div').each(function () {
                                val += $(this).html();
                            })
                            if (val.length < 7) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 16://证件
                            val = $("#txtCredentialsType").attr('data-val');
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择证件类型');
                                return false;
                                break;
                            }
                            val = $("#" + list[i].Name).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                                break;
                            }
                            break;
                        //case 15://多级联动下拉框
                        //    val = $("#txt" + list[i].Name).val();
                        //    if (util.isNullOrEmpty(val)) {
                        //        ui_ctrl.mcDialog('请选择' + list[i].Desc);
                        //        return false;
                        //    }
                        //    break;
                    }
                }

                //验证数据的正确性
                switch (list[i].Type) {
                    case 1:
                    case 2:
                    case 3:
                    case 9://数字
                    case 11://密码
                        val = $("#" + list[i].Name).val();
                        //是否含有特殊字符
                        if (!util.isNullOrEmpty(val) && util.isSpecialChars(val)) {
                            ui_ctrl.mcDialog('不能输入含有特殊字符的 ' + list[i].Desc);
                            return false;
                            break;
                        }
                        break;
                    case 13://判断 车牌号 的正确性
                        val = '';
                        $('#' + list[i].Name).children('div').each(function () {
                            val += $(this).html();
                        })
                        if (val && !util.isVehicleNumber(val)) {
                            ui_ctrl.mcDialog('您的车牌号格式不正确');
                            return false;
                            break;
                        }
                        break;
                }

                if (!(list[i].MaxLength == 0 && list[i].MinLength == 0)) {
                    if (!util.isNullOrEmpty(val)) {
                        val += '';
                        if (list[i].Type == 10 || list[i].Type == 4 || list[i].Type == 5 || list[i].Type == 7 || list[i].Type == 14) { }
                        else if (val.length >= list[i].MinLength && val.length <= list[i].MaxLength) {

                        }
                        else {
                            ui_ctrl.mcDialog(list[i].Desc + '的指定长度为' + list[i].MinLength + '至' + list[i].MaxLength);
                            return false;
                            break;
                        }
                    }
                }
                if (list[i].OpenMallCardField == 9) {//如果是邮箱，判断邮箱的正确性
                    if (!util.isNullOrEmpty(val) && !util.isEmail(val)) {
                        ui_ctrl.mcDialog('您的电子邮件格式不正确');
                        return false;
                        break;
                    }
                }
                if (list[i].OpenMallCardField == 3) {//判断 身份证 的正确性
                    //if (!util.isNullOrEmpty(val) && !util.isCardNo(val)) {
                    //    ui_ctrl.mcDialog('您的身份证格式不正确');
                    //    return false;
                    //    break;
                    //}
                    if (!util.isNullOrEmpty(val)) {
                        if (util.isCardNo(val)) {
                        }
                        else {
                            if (val.length == 8 && !util.isCardNoForHK(val)) {
                                ui_ctrl.mcDialog('您的身份证格式不正确');
                                return false;
                                break;
                            }
                            if (!(val.length == 8 || val.length == 10)) {
                                ui_ctrl.mcDialog('您的身份证格式不正确');
                                return false;
                                break;
                            }
                        }
                    }
                }

                if (list[i].OpenMallCardField == 48) {//判断 证件 的正确性
                    if (!util.isNullOrEmpty(val)) {
                        var cType = $("#txtCredentialsType").attr('data-val');
                        if (cType == "1") {
                            if (util.isCardNo(val)) {
                            }
                            else {
                                if (val.length == 8 && !util.isCardNoForHK(val)) {
                                    ui_ctrl.mcDialog('您的身份证格式不正确');
                                    return false;
                                    break;
                                }
                                if (!(val.length == 8 || val.length == 10)) {
                                    ui_ctrl.mcDialog('您的身份证格式不正确');
                                    return false;
                                    break;
                                }
                            }
                        } else if (cType == "2" && !util.isOfficerCard(val)) {
                            ui_ctrl.mcDialog('您的军官证格式不正确');
                            return false;
                            break;
                        } else if (cType == "3" && !util.isPassPortCard(val)) {
                            ui_ctrl.mcDialog('您的护照格式不正确');
                            return false;
                            break;
                        } else if (cType == "4" && !util.isHKMacaoCard(val)) {
                            ui_ctrl.mcDialog('您的港澳居民通行证格式不正确');
                            return false;
                            break;
                        } else if (cType == "5" && !util.isTaiwanCard(val)) {
                            ui_ctrl.mcDialog('您的台湾居民通行证格式不正确');
                            return false;
                            break;
                        }
                        
                    }
                }

                //获取值
                switch (list[i].Type) {
                    case 8://省市区
                        each = global.getValue(list[i]) + ',';
                        break;
                    case 12://省市区
                    case 15://多级联动下拉框
                        if (global.getValue(list[i])) {
                            each = '"' + list[i].Name + '":\'' + global.getValue(list[i]) + '\',';
                        }
                        break;
                    case 5://多选框
                    case 14://多选类（CheckBox）
                        var contName = list[i].Name;
                        if (contName.indexOf('Remark') == 0) {
                            each = '"' + contName + '":"' + global.getValue(list[i]) + '",';
                        }
                        else {
                            each = '"' + contName + 'List":"' + global.getValue(list[i]) + '",';
                        }
                        break;
                    case 7:
                    case 13://车牌号
                        var val7 = global.getValue(list[i]);
                        //if (!util.isNullOrEmpty(val7)) {
                        //}
                        each = '"' + list[i].Name + '":"' + global.getValue(list[i]) + '",';
                        break;
                    case 16:
                        var cType = global.getValue(list[i]).split(',')[0];
                        var cValue = global.getValue(list[i]).split(',')[1];
                        each = '"CredentialsType":"' + cType + '",';
                        each += '"Credentials":"' + cValue + '",';
                        break;
                    default:
                        each = '"' + list[i].Name + '":"' + global.getValue(list[i]) + '",';
                        break;
                }
                settings += each;// + ",";
            }
            settings = settings.lastIndexOf(",") > -1 ? settings.substring(0, settings.lastIndexOf(",")) + "}" : '{ }';
        }
        return settings;
    },
    getValue: function (field) {
        switch (parseInt(field.Type)) {
            case 1://文本类
            case 2://文本类（多行）
            case 3://Suggest输入框
            case 9://Number数字类型
            case 6://Datepicker日期类型
            case 11://密码
                return $("#" + field.Name).val() || '';
                //case 4: return $("#txt" + field.Name).val() || '';
            case 4://Radiobutton 单选钮
            case 5://多选框
            case 14://多选类（CheckBox）
                return $('#' + field.Name).data('id')+'' || [];
                //var arr = [];
                //$("#p" + field.Name + " li").each(function () {
                //    arr.push($(this).data("id")); 
                //})
                //return arr;//arr.join("|");
            case 7: // 单选类 Dropdownbox下拉框
                return $("#txt" + field.Name).attr('data-val') || '';//$("#" + field.Name + "_scroll .cur").data("value") || "";
            case 8:
                var pro = $("#txtProvince").data('val') + '';
                var city = $("#txtCity").data('val') + '';
                var dis = $("#txtDistricts").data('val') + '';
                return '"ProvinceID":"' + ((pro.indexOf('|') && pro.split('|').length >= 3) ? pro.split('|')[0] : pro || '0') + '","CityID":"' + (city.indexOf('|') && city.split('|').length >= 3 ? city.split('|')[1] : city || '0') + '","DistrictsID":"' + (dis.indexOf('|') && dis.split('|').length >= 3 ? dis.split('|')[2] : dis || '0') + '","Province":"' + ($("#txtProvince").attr('value') || '') + '","City":"' + ($("#txtCity").attr('value') || '') + '","Districts":"' + ($("#txtDistricts").attr('value') || '') + '"';
                //return $("#txt" + field.Name).data('val') || '';
                //return $("#txtProvince").data('val') + "|" + $("#txtCity").data('val') + "|" + $("#txtArea").data('val');
            case 10: return $("#" + field.Name).attr('data-url') || '';
            case 12://省市区
            case 15://多级联动下拉框
                var addressIDs = $("#txt" + field.Name).attr('data-codes') || '';
                var addressVals = $("#txt" + field.Name).val() || '';
                if (addressIDs != '') {
                    var arrAddressID = addressIDs.split(',');
                    var arrAddressVal = addressVals.split(' ');
                    return '{"ProvinceID":' + arrAddressID[0] + ',"CityID":' + arrAddressID[1] + ',"DistrictsID":' + (arrAddressID[2] || arrAddressID[1]) + ',"Province":"' + arrAddressVal[0] + '","City":"' + arrAddressVal[1] + '","Districts":"' + arrAddressVal[2] + '"}'
                    //return '"ProvinceID":"' + arrAddressID[0] + '","CityID":"' + arrAddressID[1] + '","DistrictsID":"' + arrAddressID[2] + '","Province":"' + arrAddressVal[0] + '","City":"' + arrAddressVal[1] + '","Districts":"' + arrAddressVal[2] + '"';
                };
            case 13://车牌号
                var vehicleVal = '';
                $('#' + field.Name).children('div').each(function () {
                    vehicleVal += $(this).html();
                })
                if (vehicleVal.length >= 7) {
                    return vehicleVal;
                }
                return '';
            case 16://证件
                var cType = $("#txtCredentialsType").attr('data-val') || '';
                var cValue = $("#" + field.Name).val() || '';
                return cType +","+ cValue;
            //case 15://多级联动下拉框
            //    return $("#txt" + field.Name).val() || '';
        }
    },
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
    countCardProgressingdown: function () {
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