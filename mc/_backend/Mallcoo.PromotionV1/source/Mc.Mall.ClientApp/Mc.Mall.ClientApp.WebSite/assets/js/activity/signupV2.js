_id = util.getQueryString('id');
var _sessionid = util.getQueryString('sessionid');
var _payType, _bonus, _price, _sessionType = 1;
var promotionStartTime;
var signUp = {
    tmpUrl: $SiteDomain + $mid + '/activity/signuptmpV2',
    fields: [],
    mallCard: {},
    init: function () {
        this.getSignUpInfo();
        this.initConfirm();
    },
    loadContent: function () {
        $.get(signUp.tmpUrl, function (data) {
            $('#tempPage').html(data);
            if (_payType == 0) {
                $("#freeOrScoreForTemp").html('免费参与');
            } else if (_payType == 1) {
                //积分支付
                $("#freeOrScoreForTemp").html(_bonus);
                $("#scoreUnitForTemp").html(" 积分");
                $("#scoreUnitForTemp").show();
            } else if (_payType == 2) {
                //金额支付
                $("#freeOrScoreForTemp").hide();
                $("#priceForTemp").show();
                $("#priceUnitForTemp").show();
                $("#priceForTemp").html(_price);
            } else if (_payType == 3) {
                //混合支付
                $("#freeOrScoreForTemp").html(_bonus);
                $("#scoreUnitForTemp").show();
                $("#priceForTemp").show();
                $("#priceUnitForTemp").show();
                $("#priceForTemp").html(_price);
            }
        });
    },
    getSignUpInfo: function () {
        var postData = {
            MallID: $mid,
            PromotionID: _id,
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetSignUpInfo", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var countStr = localStorage.getItem("SelectSessionCount");
                    var choiseSessionCount = (countStr != undefined && countStr != null) ? Number(countStr) : 1;

                    _payType = res.d.PromotionPayType;
                    _sessionType = res.d.SessionType;
                    _bonus = res.d.Bonus * choiseSessionCount;
                    _price = (res.d.Amount * choiseSessionCount).toFixed(2);
                    signUp.fields = res.d.SignInfoList;
                    signUp.loadContent();
                } else {
                    lib.mcDialog("<span style='color:#2c2c2c;'>该活动未配置报名信息</span>", "确定", function () {
                        app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                    });
                }
            },
            errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                });
            }
        });
    },
    createSignForm: function () {
        var tempOC = doT.template($('#signUpInfo').html(), undefined);
        var html = tempOC(signUp.fields);
        $("#signUpField").prepend(html);
    },
    initSignFormData: function () {
        //初始化数据
        invokeAPI($SiteDomain_UserCenter_API + 'User/GetUserInfo', { MallID: _mid }, {
            successCallback: function (res) {
                signUp.mallCard = res.d;
                //console.log(JSON.stringify(signUp.mallCard))
                var list = signUp.fields;
                if (!util.isNullOrEmpty(list)) {
                    for (var i = 0; i < list.length; i++) {
                        switch (list[i].Type) {
                            case 1:
                            case 2:
                            case 3:
                            case 9:
                                $("#" + list[i].Name).val(signUp.mallCard[list[i].Name]);
                                break;
                            case 6:
                                if (signUp.mallCard[list[i].Name] != null) {
                                    $("#" + list[i].Name).val(util.dateFormat(signUp.mallCard[list[i].Name], 'yyyy-MM-dd'));
                                    var instances = mobiscrolllist.filter(function (item) {
                                        return item.Key == list[i].Name;
                                    })
                                    if (instances != null && instances.length > 0) {
                                        var instance = instances[0].Value;
                                        // 设置滚动对应值
                                        instance.mobiscroll('setVal', signUp.mallCard[list[i].Name]);
                                    }
                                }
                                break;
                            case 5://多选框
                                var listdata = signUp.mallCard[list[i].Name + "List"];
                                if (listdata != null && listdata.length > 0) {
                                    $("#d" + list[i].Name + " li").each(function () {
                                        _this = $(this);
                                        if ($.inArray(_this.attr("data-id"), listdata) > -1)
                                            _this.toggleClass('cur');
                                    });
                                }
                                break;
                            case 7:
                                var instances = mobiscrolllist.filter(function (item) {
                                    return item.Key == list[i].Name;
                                })
                                if (instances != null && instances.length > 0) {
                                    var instance = instances[0].Value;
                                    // 设置滚动对应值
                                    instance.mobiscroll('setVal', signUp.mallCard[list[i].Name]);
                                    $("#txt" + list[i].Name).attr({ "data-val": signUp.mallCard[list[i].Name], "value": signUp.getFeildDefaultData(list[i].Name, signUp.mallCard[list[i].Name]) })
                                }
                                break;
                            case 8:
                                $("#txt" + list[i].Name).val(signUp.mallCard['Province'] + " " + signUp.mallCard['City'] + " " + signUp.mallCard['Districts']);
                                $("#txt" + list[i].Name).attr("data-codes", signUp.mallCard['ProvinceID'] + "," + signUp.mallCard['CityID'] + "," + signUp.mallCard['DistrictsID']);
                                break;
                        }
                    }
                }
            }
        });
    },

    submitSignUp: function () {
        var signInfo = signUp.getReturnString(signUp.fields);
        if (!util.isNullOrEmpty(signInfo) && !signInfo) {
            return false;
        }

        $("#btnStart").addClass("disabled").html("提交中...");
        $("#btnStart").attr("disabled", "true");

        var postData = {
            MallID: $mid,
            PromotionID: _id,
            PromotionName: $('#name').html(),
            PromotionStartTime: promotionStartTime,
            SignUpInfo: signInfo,
            SessionID: _sessionid,
            ChoiseSessionList: localStorage.getItem("SelectSession")
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/ActivitySignUpWithSignInfo", postData, {
            successCallback: function (res) {
                if (res && res.d && res.d.SignResult) {
                    if (res.d.IsNeedFee) {
                        app.gotoPage(res.d.PayUrl);
                    } else {
                        var signUpResult = $SiteDomain + $mid + '/activity/SignUpResult?id=' + _id + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
                        app.gotoPage(signUpResult);
                    }
                } else {
                    signUp.ShowFail(res, "提交失败");
                }
            },
            errorCallback: function (res) {
                if (res.m == 329) {
                    ui_ctrl.mcDialog("您还没有绑定手机号，无法报名此活动。是否去绑定手机号？", "确定", function () {
                        app.gotoPage($Bindmobile);
                    });
                }
                else if (res.m == 403) {
                    ui_ctrl.mcDialog('您还不是会员，无法报名此活动。是否先去开通会员卡？', '确定', function () { app.gotoPage($ObcUrl) }, '取消');
                }
                else {
                    signUp.ShowFail(res);
                }
            }
        });
    },

    ShowFail: function (res, message) {
        if (message) {
            ui_ctrl.showError(message);
        }
        else {
            if (res.m == 505) {
                ui_ctrl.showError("所有剩余场次您均已报名参与");
            } else if (res.m == 508) {
                ui_ctrl.showError("太火爆了，名额刚刚被抢光了");
            } else if (res.m == 520) {
                ui_ctrl.showError("来晚了一步，所有场次报名时间已结束");
            } else if (res.m == 523) {
                ui_ctrl.showError("您的积分不足，无法报名");
            } else {
                ui_ctrl.showError(res.e);
            }
        }
        $("#btnStart").addClass("disabled").html("提交失败");
        $("#btnStart").attr("disabled", "true");
    },
    getFeildDefaultData: function (key, id) {
        if (signUp.fields != null && signUp.fields.length > 0) {
            var datas = signUp.fields.filter(function (item) {
                return item.ID == key;
            })
            if (datas != null && datas.length > 0) {
                var data = datas[0]['OptionsRelationsCModel'];
                if (data != null && data.length > 0) {
                    var res = data.filter(function (item) {
                        return id == item.ID;
                    });
                    return res != null && res.length > 0 ? res[0]['Name'] : '';
                }
            }
        }
    },
    //拼接回传数据,,,当开卡字段非必填时，json字符串不需传值给api
    getReturnString: function (fieldList) {
        var list = fieldList;
        var settings = [];
        if (!util.isNullOrEmpty(list)) {
            for (var i = 0; i < list.length; i++) {
                var val = $("#" + list[i].ID).val();
                if (list[i].IsMust) {
                    switch (list[i].Type) {
                        case 1:
                            val = $("#" + list[i].ID).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 2:
                            val = $("#" + list[i].ID).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 3:
                            val = '';
                            $(".radiobar span").each(function () {
                                if ($(this).hasClass("cur")) {
                                    val = $(this).attr("data-id");
                                }
                            })
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 4://radiobutton
                            val = '';
                            $("#d" + list[i].ID +" .radiobar span").each(function () {
                                if ($(this).hasClass("cur")) {
                                    val = $(this).attr("data-id");
                                }
                            })
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 6:
                        case 9:
                            val = $("#" + list[i].ID).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请输入' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 5://多选框
                            val = [];
                            $("#d" + list[i].ID + " span").each(function () {
                                if ($(this).hasClass("cur"))
                                    val.push($(this).attr("data-id"));
                            })
                            if (util.isNullOrEmpty(val) || val.length <= 0) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 7:
                            val = $("#txt" + list[i].ID).attr('data-val');
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 8:
                            val = $("#txt" + list[i].ID).val();
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 10:
                            val = $("#img" + list[i].ID).attr("data-url");
                            if (util.isNullOrEmpty(val)) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                        case 14: //checkbox
                            val = [];
                            $("#d" + list[i].ID + " div").each(function () {
                                if ($(this).hasClass("cur"))
                                    val.push($(this).attr("data-id"));
                            })
                            if (util.isNullOrEmpty(val) || val.length <= 0) {
                                ui_ctrl.mcDialog('请选择' + list[i].Desc);
                                return false;
                            }
                            break;
                    }
                }
                if (!(list[i].MaxLength == 0 && list[i].MinLength == 0)) {
                    if (!util.isNullOrEmpty(val)) {
                        if (val.length >= list[i].MinLength && val.length <= list[i].MaxLength) {

                        }
                        else {
                            ui_ctrl.mcDialog(list[i].Desc + '的指定长度为' + list[i].MinLength + '至' + list[i].MaxLength);
                            return false;
                        }
                    }
                }
                if (list[i].OpenMallCardField == 9) {//如果是邮箱，判断邮箱的正确性
                    if (!util.isNullOrEmpty(val) && !util.isEmail(val)) {
                        ui_ctrl.mcDialog('您的电子邮件格式不正确');
                        return false;
                    }
                }
                if (list[i].OpenMallCardField == 3) {//身份证
                    if (!util.isNullOrEmpty(val) && !util.isCardNo(val)) {
                        ui_ctrl.mcDialog('您的身份证格式不正确');
                        return false;
                    }
                }

                var each = {};
                each.ID = list[i].ID;
                each.Name = list[i].Name;
                each.PromotionSignFieldType = list[i].PromotionSignFieldType;
                each.Desc = list[i].Desc;
                each.Key = signUp.getKey(list[i]);
                each.Value = signUp.getValue(list[i]);
                settings.push(each);
            }
        }
        return JSON.stringify(settings);
    },
    getKey: function (field) {
        switch (parseInt(field.Type)) {
            case 1:
            case 2:
            case 3:
            case 9:
            case 10:
            case 6:            
                val = '';
                $(".radiobar span").each(function () {
                    if ($(this).hasClass("cur")) {
                        val = $(this).attr("data-id");
                    }
                })
                return val;
            case 4: //radiobutton
                val = '';
                $("#d" + field.ID +" .radiobar span").each(function () {
                    if ($(this).hasClass("cur")) {
                        val = $(this).attr("data-id");
                    }
                })
                return val;
            case 5://多选框
                var arr = [];
                $("#d" + field.ID + " span").each(function () {
                    if ($(this).hasClass("cur"))
                        arr.push($(this).attr("data-id"));
                })
                return arr.join();
            case 7: return $("#txt" + field.ID).attr('data-val') || '';
            case 8: return $("#txt" + field.ID).attr('data-codes') || '';
            case 14: //checkbox
                var arr = [];
                $("#d" + field.ID + " div").each(function () {
                    if ($(this).hasClass("cur"))
                        arr.push($(this).attr("data-id"));
                })
                return arr.join();

        }
    },
    getValue: function (field) {
        switch (parseInt(field.Type)) {
            case 1:
            case 2:
            case 3:
            case 9:
            case 6: return $("#" + field.ID).val() || '';
            case 4: //radiobutton
                val = '';
                $("#d" + field.ID +" .radiobar span").each(function () {
                    if ($(this).hasClass("cur")) {
                        val = $(this).attr("data-val");
                    }
                })
                return val;
            case 10: return $("#img" + field.ID).attr('data-url') || '';
            case 5://多选框
                var arr = [];
                $("#d" + field.ID + " span").each(function () {
                    if ($(this).hasClass("cur"))
                        arr.push($(this).attr("data-val"));
                })
                return arr.join();
            case 7: return $("#txt" + field.ID).attr('value') || '';
            case 8: return $("#txt" + field.ID).val().replace(new RegExp(/( )/g), ',') || '';
            case 14: //checkbox
                var arr = [];
                $("#d" + field.ID + " div").each(function () {
                    if ($(this).hasClass("cur"))
                        arr.push($(this).attr("data-val"));
                })
                return arr.join();


        }
    },
    initConfirm: function () {
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            SessionID: _sessionid,
            SessionListStr: localStorage.getItem("SelectSession"),
            ChoiseSessionList: localStorage.getItem("SelectSession"),
        };
        _signInfo = localStorage.getItem("SignInfo");
        invokeAPI($SiteDomain_Promotion_API + "Activity/ActivityInfoConfirm", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    $("#pic").attr("src", util.formatImgUrl(res.d.Photo, 70, 70, 1, 100, "jpg")); //头图
                    $('#name').html(res.d.PromotionName);//名称
                    promotionStartTime = res.d.StartTime;
                    var sessionStartTime = util.dateFormat(res.d.SessionStartTime, 'yyyy-MM-dd HH:mm');
                    var sessionEndTime = util.dateFormat(res.d.SessionEndTime, 'yyyy-MM-dd HH:mm');
                    if (res.d.IsMultiSession) {
                        $('#sessionTime').html("");//时间
                    } else {
                        $('#sessionTime').html(sessionStartTime + " 至 " + sessionEndTime);//时间
                    }
                    var type = res.d.PayType;
                    var countStr = localStorage.getItem("SelectSessionCount");
                    var choiseSessionCount = (countStr != undefined && countStr != null) ? Number(countStr) : 1;
                    var tips = '';
                    if (type == 0) {
                        $("#bonus").html('免费参与');
                    } else if (type == 1) {
                        //积分支付
                        $("#bonus").html(res.d.DeductionBonus * choiseSessionCount);
                        $("#scoreUnit").show();
                        $("#scoreUnit").html(" 积分");

                    } else if (type == 2) {
                        //金额支付
                        $("#bonus").hide();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#price").html(res.d.PayAmount * choiseSessionCount);


                    } else if (type == 3) {
                        //混合支付
                        $("#bonus").html(res.d.DeductionBonus * choiseSessionCount);
                        $("#scoreUnit").show();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#price").html(res.d.PayAmount * choiseSessionCount);
                    }
                }
            },
            errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                });
            }
        });
    }
}