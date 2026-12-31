_id = util.getQueryString('id');
var signUp = {
    tmpUrl: $SiteDomain + $mid + '/activity/signuptmp',
    fields: [],
    mallCard: {},
    init: function () {
        this.getSignUpInfo();
    },
    loadContent: function () {
        $.get(signUp.tmpUrl, function (data) {
            $('#loadPage').html(data);
        });
    },
    getSignUpInfo: function () {
        var postData = {
            MallID: $mid,
            PromotionID: _id,
        };
        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetSignUpInfo", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    //console.log(JSON.stringify(res.d));
                    signUp.fields = res.d;
                    signUp.loadContent();
                } else {
                    lib.mcDialog("<span style='color:#2c2c2c;'>该活动未配置报名信息</span>", "确定", function () {
                        app.gotoPage($SiteDomain + $mid);
                    });
                }
            },
            errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    app.gotoPage($SiteDomain + $mid);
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
                    for (var i = 0; i < list.length ; i++) {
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
      

        $("#btnStart").attr("class", "acct-btn font16 btn-over");
        $("#btnStart").attr("disabled", "disabled");
        $("#btnStart").html("提交中…");

        var postData = {
            MallID: $mid,
            PromotionID: _id,
            SignUpInfo: signInfo
        };
        invokeAPI($SiteDomain_Promotion_API + "Promotion/SignUpWithSignInfo", postData, {
            successCallback: function (res) {
                if (res && res.d && res.d.SignResult) {
                    if (res.d && res.d.IsNeedAudit) {
                        if (res.d.IsNeedDeduBonus) {
                            lib.mcAlert("<span style='font-size:12px;color:gray'>若未通过审核，则返回所扣减的积分</span>", "报名申请已提交，请耐心等待", function () { app.backPage(); });
                        }
                        else {
                            lib.mcAlert("报名申请已提交，请耐心等待", "", function () { app.backPage(); });
                        }
                    }
                    else {
                        lib.mcDialog("恭喜报名成功", "确定", function () {
                            app.backPage();
                        });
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
            ui_ctrl.showError(errMsg(res));
        }
        $("#btnStart").attr("class", "acct-btn font16 btn-over");
        $("#btnStart").html("提交失败");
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
            for (var i = 0; i < list.length ; i++) {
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
                        case 4://radiobutton
                            val = '';
                            $("#d" + list[i].ID+" .radiobar span").each(function () {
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
                            $("#d" + list[i].ID + " li").each(function () {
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
                $("#d" + field.ID + " li").each(function () {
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
                $("#d" + field.ID + " li").each(function () {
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
}