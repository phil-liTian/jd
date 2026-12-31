var Edit = function () {
    var form = $('#formInfo');


    //新增，编辑
    var isPostSu = false;
    var socket;
    var userMsgJson = {};
    var postData = function(x) {
        if (form.validate().form()) {
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            var postData = {};
            if ($("#UserName").val() !== undefined) {
                postData.UserName = $("#UserName").val();
            }
            if ($("#IDNum").val() !== undefined) {
                postData.IDNum = $("#IDNum").val();
            }
            if ($("#Address").val() !== undefined) {
                postData.Address = $("#Address").val();
            }
            if ($("#Business").val() !== undefined) {
                postData.Business = $("#Business").val();
            }
            if ($("#Age").val() !== undefined) {
                postData.Age = $("#Age").val();
            }
            if ($("#Email").val() !== undefined) {
                postData.Email = $("#Email").val();
            }
            if ($("#Wechat").val() !== undefined) {
                postData.Wechat = $("#Wechat").val();
            }
            if ($("#Reference").val() !== undefined) {
                postData.Reference = $("#Reference").val();
            }
            if ($("#InviteCode").val() !== undefined) {
                postData.InviteCode = $("#InviteCode").val();
            }
            if ($("#ThirdCardNo").val() !== undefined) {
                postData.ThirdCardNo = $("#ThirdCardNo").val();
            }
            if ($("#CarNO").val() !== undefined) {
                postData.CarNO = $("#CarNO").val();
            }

            if ($("#Gender").val() !== undefined) {
                postData.Gender = $("#Gender").val();
            }
            if ($("#Education").val() !== undefined) {
                postData.Education = $("#Education").val();
            }
            if ($("#Marital").val() !== undefined) {
                postData.Marital = $("#Marital").val();
            }
            if ($("#HasChildren").val() !== undefined) {
                postData.HasChildren = $("#HasChildren").val();
            }
            if ($("#Income").val() !== undefined) {
                postData.Income = $("#Income").val();
            }
            if ($("#Conveyance").val() !== undefined) {
                postData.Conveyance = $("#Conveyance").val();
            }
            if ($("#IsPostal").val() !== undefined) {
                postData.IsPostal = $("#IsPostal").val();
            }

            if ($("#Birthday").val() !== undefined) {
                postData.Birthday = $("#Birthday").val();
            }
            if ($("#ChildrenCount").val() !== undefined) {
                postData.ChildrenCount = $("#ChildrenCount").val();
            }

            if ($("#HobbyList").val() !== undefined) {
                //postData.HobbyList = $("#HobbyList").val() == "" ? [] : $("#HobbyList").val().split(",")
                postData.HobbyList = $("#HobbyList").val();
            }
            if ($("#FocusInfoList").val() !== undefined) {
                //postData.FocusInfoList = $("#FocusInfoList").val() == "" ? [] : $("#FocusInfoList").val().split(",")
                postData.FocusInfoList = $("#FocusInfoList").val();
            }
            if ($("#AcceptInfoTypeList").val() !== undefined) {
                //postData.AcceptInfoTypeList = $("#AcceptInfoTypeList").val() == "" ? [] : $("#AcceptInfoTypeList").val().split(",")
                postData.AcceptInfoTypeList = $("#AcceptInfoTypeList").val();
            }
            if ($("#ShoppingInterestList").val() !== undefined) {
                //postData.ShoppingInterestList = $("#ShoppingInterestList").val() == "" ? [] : $("#ShoppingInterestList").val().split(",")
                postData.ShoppingInterestList = $("#ShoppingInterestList").val();
            }
            if ($("#ActiveInterestList").val() !== undefined) {
                //postData.ActiveInterestList = $("#ActiveInterestList").val() == "" ? [] : $("#ActiveInterestList").val().split(",")
                postData.ActiveInterestList = $("#ActiveInterestList").val();
            }

            if ($("#ProvincialAreas").val() !== undefined) {
                postData.ProvincialAreas = $("#ProvincialAreas").val();
            }
            if ($("#CredentialsType").val() !== undefined) {
                postData.CredentialsType = $("#CredentialsType").val();
            }
            if ($("#Credentials").val() !== undefined) {
                postData.Credentials = $("#Credentials").val();
            }
            if ($("#ChildrenBirthday1").val() !== undefined) {
                postData.ChildrenBirthday1 = $("#ChildrenBirthday1").val();
            }
            if ($("#ChildrenBirthday2").val() !== undefined) {
                postData.ChildrenBirthday2 = $("#ChildrenBirthday2").val();
            }
            if ($("#ChildrenBirthday3").val() !== undefined) {
                postData.ChildrenBirthday3 = $("#ChildrenBirthday3").val();
            }

            if ($("#Remark1").val() !== undefined) {
                postData.Remark1 = getRemarkValue($("#Remark1"));
            }
            if ($("#Remark2").val() !== undefined) {
                postData.Remark2 = getRemarkValue($("#Remark2"));
            }
            if ($("#Remark3").val() !== undefined) {
                postData.Remark3 = getRemarkValue($("#Remark3"));
            }
            if ($("#Remark4").val() !== undefined) {
                postData.Remark4 = getRemarkValue($("#Remark4"));
            }
            if ($("#Remark5").val() !== undefined) {
                postData.Remark5 = getRemarkValue($("#Remark5"));
            }
            if ($("#Remark6").val() !== undefined) {
                postData.Remark6 = getRemarkValue($("#Remark6"));
            }
            if ($("#Remark7").val() !== undefined) {
                postData.Remark7 = getRemarkValue($("#Remark7"));
            }
            if ($("#Remark8").val() !== undefined) {
                postData.Remark8 = getRemarkValue($("#Remark8"));
            }
            if ($("#Remark9").val() !== undefined) {
                postData.Remark9 = getRemarkValue($("#Remark9"));
            }
            if ($("#Remark10").val() !== undefined) {
                postData.Remark10 = getRemarkValue($("#Remark10"));
            }
            if ($("#Remark11").val() !== undefined) {
                postData.Remark11 = getRemarkValue($("#Remark11"));
            }
            if ($("#Remark12").val() !== undefined) {
                postData.Remark12 = getRemarkValue($("#Remark12"));
            }
            if ($("#Remark13").val() !== undefined) {
                postData.Remark13 = getRemarkValue($("#Remark13"));
            }
            if ($("#Remark14").val() !== undefined) {
                postData.Remark14 = getRemarkValue($("#Remark14"));
            }
            if ($("#Remark15").val() !== undefined) {
                postData.Remark15 = getRemarkValue($("#Remark15"));
            }
            if ($("#Remark16").val() !== undefined) {
                postData.Remark16 = getRemarkValue($("#Remark16"));
            }
            if ($("#Remark17").val() !== undefined) {
                postData.Remark17 = getRemarkValue($("#Remark17"));
            }
            if ($("#Remark18").val() !== undefined) {
                postData.Remark18 = getRemarkValue($("#Remark18"));
            }
            if ($("#Remark19").val() !== undefined) {
                postData.Remark19 = getRemarkValue($("#Remark19"));
            }
            if ($("#Remark20").val() !== undefined) {
                postData.Remark20 = getRemarkValue($("#Remark20"));
            }
            if ($("#MemberTagIDList").val() !== undefined && $("#MemberTagIDList").val() != null && $("#MemberTagIDList").val() != "") {
                //postData.MemberTagIDList = $('#formInfo').serializeObject().MemberTagIDList.split(',');
                postData.MemberTagIDList = $('#formInfo').serializeObject().MemberTagIDList;
            } else {
                postData.MemberTagIDList = "";
            }

            var rqData = "MallID=" +
                $("#mallID").val() +
                "&Mobile=" +
                encodeURIComponent(encodeURIComponent($("#Mobile").val().trim())) +
                "&UID=" +
                $("#UID").val() +
                " &postdata=" +
                JSON.stringify(postData);
            $.ajax({
                type: "POST",
                async: x == 1 ? true : false,
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/PostUserInfoEdit"),
                success: function(res) {
                    App.unblockUI(pageContent);

                    if (res !== null && res !== "") {
                        if (res.success == true) {
                            isPostSu = true;
                            App.showTips("保存成功！",
                                1500,
                                function() {
                                    window.location.reload();
                                    //if (x==1) {
                                    //    JumpUrl("/Member/MallMemberDetail/" + $("#formInfo #ID").val() + "?mallID=" + $("#mallID").val());
                                    //}
                                });
                        } else {
                            App.showTips("保存用户信息失败！" + res.Message, 2500);
                        }
                    }
                },
                error: function(res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        } else {
            $("#divShowRank").modal("hide");
        }
        return false;
    };

    var getRemarkValue = function(element) {
        var value = "";
        if ($(element).attr("remarktype") == 1 ||
            $(element).attr("remarktype") == 6 ||
            $(element).attr("remarktype") == 9 ||
            $(element).attr("remarktype") == 10 ||
            $(element).attr("remarktype") == 11 ||
            $(element).attr("remarktype") == 13 ||
            $(element).attr("remarktype") == 2) {
            value = $(element).val();
        } else if ($(element).attr("remarktype") == 5 || $(element).attr("remarktype") == 14) {
            //value = $(element).val() == undefined || $(element).val() == "" ? [] : $(element).val().split(",");
            value = $(element).val();
        } else if ($(element).attr("remarktype") == 7 || $(element).attr("remarktype") == 4) {
            value = $(element).val();
        } else if ($(element).attr("remarktype") == 12) {
            value = $(element).val();
        } else if ($(element).attr("remarktype") == 15) {
            value = $(element).val();
        }
        return value;
    };

    var init = function(parentid, obj, index) {
        var optionStr = "";
        var childName = $("#" + obj + "_" + index).val();

        var postData = {
            parentId: parentid
        };
        if (childName !== "") {
            $("#s2id_" + obj + "s_" + index).find('.select2-chosen').text(childName);
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
            success: function(res) {
                if (res !== null && res !== "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function(i, item) {
                            if (item.Name == childName) {
                                optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                $("#" + obj + "_" + index).val(item.Name);
                                $("#" + obj + "ID_" + index).val(item.Id);
                            } else {
                                optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                            }
                            $("#" + obj + "s_" + index).html(optionStr);
                        });
                }
            }
        });
    };

    var diyinit = function (code, obj, index) {
        var optionStr = "";
        var childName = $("#" + obj + "_" + index).val();

        var postData = {};
        if (obj == "diyCity") {
            postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_"+index).val(),
                name: "Remark" + index,
                subcode: "",
                level: 1
            };
        } else {
            postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_" + index).val(),
                name: "Remark" + index,
                subcode: $("#diyCitys_" + index).val(),
                level: 2
            };
        }

        if (childName !== "") {
            $("#s2id_" + obj + "s_" + index).find('.select2-chosen').text(childName);
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List, function (i, item) {
                        if (item.Name == childName) {
                            optionStr += "<option value='" + item.Code + "' selected>" + item.Name + "</option>";
                            $("#" + obj + "_" + index).val(item.Name);
                            $("#" + obj + "ID_" + index).val(item.Code);
                        }
                        else {
                            optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                        }
                        $("#" + obj + "s_" + index).html(optionStr);
                    });
                }
            }
        });
    }

    var checkboxClick = function (name) {
        var list = [];
        $("#" + name + "s input:checkbox:checked").each(function () {
            list.push($(this).val());
        });
        if ($("#" + name + "s").attr("isPre") == 1) {
            $("#" + name + "List").val(list.join(','));
        } else {
            $("#" + name).val(list.join(','));
        }

    }

    // 手机号码验证    
    jQuery.validator.addMethod("isMobile", function (value, element) {
        var length = value.trim().length;
        return this.optional(element) || (length == 11 && /^1[3|4|5|6|7|8|9]\d{9}$/.test(value.trim()));
    }, "请正确填写您的手机号码。");

    //Remark规则验证
    jQuery.validator.addMethod("isText", function (value, element, params) {
        if (params[0] == 1 || params[0] == 2 || params[0] == 11 || params[0] == 13) {
            if (value.length > 0) {
                if (value.length < parseInt(params[1]) || value.length > parseInt(params[2])) {
                    return false;
                }
                else {
                    return true;
                }
            } else {
                if (params[3] == "True" && (value.length < parseInt(params[1]) || value.length > parseInt(params[2]))) {
                    return false;
                }
                else {
                    return true;
                }
            }
        } else {
            return true;
        }

    }, "请输入{1}到{2}个字符");
    jQuery.validator.addMethod("isNumber", function (value, element, params) {
        if (params[0] == 9) {
            if (value.length > 0) {
                if (isNaN(value)) {
                    return false;
                }
                if (value.length < parseInt(params[1]) || value.length > parseInt(params[2])) {
                    return false;
                }
            } else {
                if (params[3] == "True") {
                    if (isNaN(value)) {
                        return false;
                    }
                    if (value.length < parseInt(params[1]) || value.length > parseInt(params[2])) {
                        return false;
                    }
                }
            }
            return true;
        } else {
            return true;
        }
    }, "请输入长度为{1}到{2}的数字");
    jQuery.validator.addMethod("isSpecialCharacter", function (value, element, params) {
        if (params[0] == 1 || params[0] == 2 || params[0] == 11 || params[0] == 13) {
            return !(/[(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\')(\")(\/)(\<)(\>)(\?)(\……)(\——)]+/.test(value));
            //return !(/[(\ )(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\-)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\')(\")(\/)(\<)(\>)(\?)(\……)(\——)(\)]+/.test(value));
        }
        return true;
    }, "请勿输入特殊字符");
    jQuery.validator.addMethod("isVehicleNumber", function (value, element, params) {
        //if (params[0] == 13) {
        //    if (value.length > 0) {
        //        if (value.length == 7) {
        //            var express = /^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳]{1}$/;
        //            return express.test(value);
        //        } else if (value.length == 8) {//新能源车牌
        //            var express = /^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳]{1}[新]{1}$/;
        //            return express.test(value);
        //        }
        //    }
        //    return true;
        //} else {
        //    return true;
        //}

        return true;

    }, "请输入正确的车牌号");

    //验证名称是否重复
    $.validator.addMethod("MobileRepeat", function (value, element, param) {
        var b = false;
        $.ajax({
            type: "POST",
            async: false,
            data: "mallId=" + $("#mallID").val() + "&mobile=" + value,
            url: mpGlobalUtils.createRequestPath("/Member/CheckMemberMobileIsExist"),
            success: function (res) {
                b = res.success;
            },
            error: function (res) {

            }
        });
        return b;
    }, $.validator.format("该手机号已存在！"));

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                CardTypeID: {
                    required: true,
                },
                Mobile: {
                    required: true,
                    //mobile: true,
                    //isMobile: true,
                    MobileRepeat: $("#formInfo #ID").val() == "0" ? true : false
                },
                UserName: {
                    required: $("#UserName").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#UserName").attr("minlen")), parseInt($("#UserName").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                IDNum: {
                    required: $("#IDNum").attr("ismust") == "True" ? true : false,
                    isIDNum: $("#IDNum").val(),
                },
                CredentialsType: {
                    required: $("#Credentials").attr("ismust") == "True" ? true : false,
                    //isIDNum: $("#IDNum").val(),
                },
                Credentials: {
                    required: $("#Credentials").attr("ismust") == "True" ? true : false,
                    //isIDNum: $("#IDNum").val(),
                },
                Address: {
                    required: $("#Address").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Address").attr("minlen")), parseInt($("#Address").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                Business: {
                    required: $("#Business").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Business").attr("minlen")), parseInt($("#Business").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                Age: {
                    required: $("#Age").attr("ismust") == "True" ? true : false,
                    min: 1,
                    max: 100,
                    digits: true,
                    rangelength: [parseInt($("#Age").attr("minlen")), parseInt($("#Age").attr("maxlen"))],
                },
                Email: {
                    required: $("#Email").attr("ismust") == "True" ? true : false,
                    email: true,
                    rangelength: [parseInt($("#Email").attr("minlen")), parseInt($("#Email").attr("maxlen"))],
                },
                Wechat: {
                    required: $("#Wechat").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Wechat").attr("minlen")), parseInt($("#Wechat").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                Reference: {
                    required: $("#Reference").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Reference").attr("minlen")), parseInt($("#Reference").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                InviteCode: {
                    required: $("#InviteCode").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#InviteCode").attr("minlen")), parseInt($("#InviteCode").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                ThirdCardNo: {
                    required: $("#ThirdCardNo").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#ThirdCardNo").attr("minlen")), parseInt($("#ThirdCardNo").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                CarNO: {
                    required: $("#CarNO").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#CarNO").attr("minlen")), parseInt($("#CarNO").attr("maxlen"))],
                    isSpecialCharacter: [1],
                    isVehicleNumber: [13]
                },

                Gender: {
                    required: $("#Gender").attr("ismust") == "True" ? true : false,
                },
                Education: {
                    required: $("#Education").attr("ismust") == "True" ? true : false,
                },
                Marital: {
                    required: $("#Marital").attr("ismust") == "True" ? true : false,
                },
                HasChildren: {
                    required: $("#HasChildren").attr("ismust") == "True" ? true : false,
                },
                Income: {
                    required: $("#Income").attr("ismust") == "True" ? true : false,
                },
                Conveyance: {
                    required: $("#Conveyance").attr("ismust") == "True" ? true : false,
                },
                IsPostal: {
                    required: $("#IsPostal").attr("ismust") == "True" ? true : false,
                },
                Birthday: {
                    required: $("#Birthday").attr("ismust") == "True" ? true : false
                },
                ChildrenBirthday1: {
                    required: $("#ChildrenBirthday1").attr("ismust") == "True" ? true : false
                },
                ChildrenBirthday2: {
                    required: $("#ChildrenBirthday2").attr("ismust") == "True" ? true : false
                },
                ChildrenBirthday3: {
                    required: $("#ChildrenBirthday3").attr("ismust") == "True" ? true : false
                },
                ChildrenCount: {
                    required: $("#ChildrenCount").attr("ismust") == "True" ? true : false,
                    digits: true,
                    rangelength: [parseInt($("#ChildrenCount").attr("minlen")), parseInt($("#ChildrenCount").attr("maxlen"))]
                },

                HobbyList: {
                    required: $("#HobbyList").attr("ismust") == "True" ? true : false,
                },
                FocusInfoList: {
                    required: $("#FocusInfoList").attr("ismust") == "True" ? true : false,
                },
                AcceptInfoTypeList: {
                    required: $("#AcceptInfoTypeList").attr("ismust") == "True" ? true : false,
                },
                ShoppingInterestList: {
                    required: $("#ShoppingInterestList").attr("ismust") == "True" ? true : false,
                },
                ActiveInterestList: {
                    required: $("#ActiveInterestList").attr("ismust") == "True" ? true : false,
                },

                ProvincialAreas: {
                    required: $("#ProvincialAreas").attr("ismust") == "True" ? true : false,
                },

                //Provinces: {
                //    required: $("#Provinces").attr("ismust") == "True" ? true : false,
                //},
                //Citys: {
                //    required: $("#Provinces").attr("ismust") == "True" ? true : false,
                //},
                //Districts: {
                //    required: $("#Provinces").attr("ismust") == "True" ? true : false,
                //},


                Remark1: {
                    required: $("#Remark1").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark1").attr("remarktype"), $("#Remark1").attr("minlen"), $("#Remark1").attr("maxlen"), $("#Remark1").attr("ismust")],
                    isNumber: [$("#Remark1").attr("remarktype"), $("#Remark1").attr("minlen"), $("#Remark1").attr("maxlen"), $("#Remark1").attr("ismust")],
                    isSpecialCharacter: [$("#Remark1").attr("remarktype")],
                    isVehicleNumber: [$("#Remark1").attr("remarktype")],
                },
                Remark2: {
                    required: $("#Remark2").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark2").attr("remarktype"), $("#Remark2").attr("minlen"), $("#Remark2").attr("maxlen"), $("#Remark2").attr("ismust")],
                    isNumber: [$("#Remark2").attr("remarktype"), $("#Remark2").attr("minlen"), $("#Remark2").attr("maxlen"), $("#Remark2").attr("ismust")],
                    isSpecialCharacter: [$("#Remark2").attr("remarktype")],
                    isVehicleNumber: [$("#Remark2").attr("remarktype")]
                },
                Remark3: {
                    required: $("#Remark3").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark3").attr("remarktype"), $("#Remark3").attr("minlen"), $("#Remark3").attr("maxlen"), $("#Remark3").attr("ismust")],
                    isNumber: [$("#Remark3").attr("remarktype"), $("#Remark3").attr("minlen"), $("#Remark3").attr("maxlen"), $("#Remark3").attr("ismust")],
                    isSpecialCharacter: [$("#Remark3").attr("remarktype")],
                    isVehicleNumber: [$("#Remark3").attr("remarktype")]
                },
                Remark4: {
                    required: $("#Remark4").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark4").attr("remarktype"), $("#Remark4").attr("minlen"), $("#Remark4").attr("maxlen"), $("#Remark4").attr("ismust")],
                    isNumber: [$("#Remark4").attr("remarktype"), $("#Remark4").attr("minlen"), $("#Remark4").attr("maxlen"), $("#Remark4").attr("ismust")],
                    isSpecialCharacter: [$("#Remark4").attr("remarktype")],
                    isVehicleNumber: [$("#Remark4").attr("remarktype")]
                },
                Remark5: {
                    required: $("#Remark5").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark5").attr("remarktype"), $("#Remark5").attr("minlen"), $("#Remark5").attr("maxlen"), $("#Remark5").attr("ismust")],
                    isNumber: [$("#Remark5").attr("remarktype"), $("#Remark5").attr("minlen"), $("#Remark5").attr("maxlen"), $("#Remark5").attr("ismust")],
                    isSpecialCharacter: [$("#Remark5").attr("remarktype")],
                    isVehicleNumber: [$("#Remark5").attr("remarktype")]
                },
                Remark6: {
                    required: $("#Remark6").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark6").attr("remarktype"), $("#Remark6").attr("minlen"), $("#Remark6").attr("maxlen"), $("#Remark6").attr("ismust")],
                    isNumber: [$("#Remark6").attr("remarktype"), $("#Remark6").attr("minlen"), $("#Remark6").attr("maxlen"), $("#Remark6").attr("ismust")],
                    isSpecialCharacter: [$("#Remark6").attr("remarktype")],
                    isVehicleNumber: [$("#Remark6").attr("remarktype")]
                },
                Remark7: {
                    required: $("#Remark7").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark7").attr("remarktype"), $("#Remark7").attr("minlen"), $("#Remark7").attr("maxlen"), $("#Remark7").attr("ismust")],
                    isNumber: [$("#Remark7").attr("remarktype"), $("#Remark7").attr("minlen"), $("#Remark7").attr("maxlen"), $("#Remark7").attr("ismust")],
                    isSpecialCharacter: [$("#Remark7").attr("remarktype")],
                    isVehicleNumber: [$("#Remark7").attr("remarktype")]
                },
                Remark8: {
                    required: $("#Remark8").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark8").attr("remarktype"), $("#Remark8").attr("minlen"), $("#Remark8").attr("maxlen"), $("#Remark8").attr("ismust")],
                    isNumber: [$("#Remark8").attr("remarktype"), $("#Remark8").attr("minlen"), $("#Remark8").attr("maxlen"), $("#Remark8").attr("ismust")],
                    isSpecialCharacter: [$("#Remark8").attr("remarktype")],
                    isVehicleNumber: [$("#Remark8").attr("remarktype")]
                },
                Remark9: {
                    required: $("#Remark9").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark9").attr("remarktype"), $("#Remark9").attr("minlen"), $("#Remark9").attr("maxlen"), $("#Remark9").attr("ismust")],
                    isNumber: [$("#Remark9").attr("remarktype"), $("#Remark9").attr("minlen"), $("#Remark9").attr("maxlen"), $("#Remark9").attr("ismust")],
                    isSpecialCharacter: [$("#Remark9").attr("remarktype")],
                    isVehicleNumber: [$("#Remark9").attr("remarktype")]
                },
                Remark10: {
                    required: $("#Remark10").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark10").attr("remarktype"), $("#Remark10").attr("minlen"), $("#Remark10").attr("maxlen"), $("#Remark10").attr("ismust")],
                    isNumber: [$("#Remark10").attr("remarktype"), $("#Remark10").attr("minlen"), $("#Remark10").attr("maxlen"), $("#Remark10").attr("ismust")],
                    isSpecialCharacter: [$("#Remark10").attr("remarktype")],
                    isVehicleNumber: [$("#Remark10").attr("remarktype")]
                },
                Remark11: {
                    required: $("#Remark11").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark11").attr("remarktype"), $("#Remark11").attr("minlen"), $("#Remark11").attr("maxlen"), $("#Remark11").attr("ismust")],
                    isNumber: [$("#Remark11").attr("remarktype"), $("#Remark11").attr("minlen"), $("#Remark11").attr("maxlen"), $("#Remark11").attr("ismust")],
                    isSpecialCharacter: [$("#Remark11").attr("remarktype")],
                    isVehicleNumber: [$("#Remark11").attr("remarktype")]
                },
                Remark12: {
                    required: $("#Remark12").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark12").attr("remarktype"), $("#Remark12").attr("minlen"), $("#Remark12").attr("maxlen"), $("#Remark12").attr("ismust")],
                    isNumber: [$("#Remark12").attr("remarktype"), $("#Remark12").attr("minlen"), $("#Remark12").attr("maxlen"), $("#Remark12").attr("ismust")],
                    isSpecialCharacter: [$("#Remark12").attr("remarktype")],
                    isVehicleNumber: [$("#Remark12").attr("remarktype")]
                },
                Remark13: {
                    required: $("#Remark13").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark13").attr("remarktype"), $("#Remark13").attr("minlen"), $("#Remark13").attr("maxlen"), $("#Remark13").attr("ismust")],
                    isNumber: [$("#Remark13").attr("remarktype"), $("#Remark13").attr("minlen"), $("#Remark13").attr("maxlen"), $("#Remark13").attr("ismust")],
                    isSpecialCharacter: [$("#Remark13").attr("remarktype")],
                    isVehicleNumber: [$("#Remark13").attr("remarktype")]
                },
                Remark14: {
                    required: $("#Remark14").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark14").attr("remarktype"), $("#Remark14").attr("minlen"), $("#Remark14").attr("maxlen"), $("#Remark14").attr("ismust")],
                    isNumber: [$("#Remark14").attr("remarktype"), $("#Remark14").attr("minlen"), $("#Remark14").attr("maxlen"), $("#Remark14").attr("ismust")],
                    isSpecialCharacter: [$("#Remark14").attr("remarktype")],
                    isVehicleNumber: [$("#Remark14").attr("remarktype")]
                },
                Remark15: {
                    required: $("#Remark15").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark15").attr("remarktype"), $("#Remark15").attr("minlen"), $("#Remark15").attr("maxlen"), $("#Remark15").attr("ismust")],
                    isNumber: [$("#Remark15").attr("remarktype"), $("#Remark15").attr("minlen"), $("#Remark15").attr("maxlen"), $("#Remark15").attr("ismust")],
                    isSpecialCharacter: [$("#Remark15").attr("remarktype")],
                    isVehicleNumber: [$("#Remark15").attr("remarktype")]
                },
                Remark16: {
                    required: $("#Remark16").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark16").attr("remarktype"), $("#Remark16").attr("minlen"), $("#Remark16").attr("maxlen"), $("#Remark16").attr("ismust")],
                    isNumber: [$("#Remark16").attr("remarktype"), $("#Remark16").attr("minlen"), $("#Remark16").attr("maxlen"), $("#Remark16").attr("ismust")],
                    isSpecialCharacter: [$("#Remark16").attr("remarktype")],
                    isVehicleNumber: [$("#Remark16").attr("remarktype")]
                },
                Remark17: {
                    required: $("#Remark17").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark17").attr("remarktype"), $("#Remark17").attr("minlen"), $("#Remark17").attr("maxlen"), $("#Remark17").attr("ismust")],
                    isNumber: [$("#Remark17").attr("remarktype"), $("#Remark17").attr("minlen"), $("#Remark17").attr("maxlen"), $("#Remark17").attr("ismust")],
                    isSpecialCharacter: [$("#Remark17").attr("remarktype")],
                    isVehicleNumber: [$("#Remark17").attr("remarktype")]
                },
                Remark18: {
                    required: $("#Remark18").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark18").attr("remarktype"), $("#Remark18").attr("minlen"), $("#Remark18").attr("maxlen"), $("#Remark18").attr("ismust")],
                    isNumber: [$("#Remark18").attr("remarktype"), $("#Remark18").attr("minlen"), $("#Remark18").attr("maxlen"), $("#Remark18").attr("ismust")],
                    isSpecialCharacter: [$("#Remark18").attr("remarktype")],
                    isVehicleNumber: [$("#Remark18").attr("remarktype")]
                },
                Remark19: {
                    required: $("#Remark19").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark19").attr("remarktype"), $("#Remark19").attr("minlen"), $("#Remark19").attr("maxlen"), $("#Remark19").attr("ismust")],
                    isNumber: [$("#Remark19").attr("remarktype"), $("#Remark19").attr("minlen"), $("#Remark19").attr("maxlen"), $("#Remark19").attr("ismust")],
                    isSpecialCharacter: [$("#Remark19").attr("remarktype")],
                    isVehicleNumber: [$("#Remark19").attr("remarktype")]
                },
                Remark20: {
                    required: $("#Remark20").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark20").attr("remarktype"), $("#Remark20").attr("minlen"), $("#Remark20").attr("maxlen"), $("#Remark20").attr("ismust")],
                    isNumber: [$("#Remark20").attr("remarktype"), $("#Remark20").attr("minlen"), $("#Remark20").attr("maxlen"), $("#Remark20").attr("ismust")],
                    isSpecialCharacter: [$("#Remark20").attr("remarktype")],
                    isVehicleNumber: [$("#Remark20").attr("remarktype")]
                },

            },
            messages: {
                CardTypeID: {
                    required: "请选择会员卡",
                },
                Mobile: {
                    required: "请输入手机号码",
                    //mobile: "手机号码格式不正确",
                    isMobile: "手机号码格式不正确",
                    MobileRepeat: "该手机号已存在"
                },

                UserName: {
                    required: "请输入用户名",
                    rangelength: "请输入" + parseInt($("#UserName").attr("minlen")) + "到" + parseInt($("#UserName").attr("maxlen")) + "个字符"
                },
                IDNum: {
                    required: "请输入身份证号码",
                    isIDNum: "身份证不正确"
                },
                CredentialsType: {
                    required: "请选择证件类型",
                    //isIDNum: "身份证不正确"
                },
                Credentials: {
                    required: "请输入证件号",
                    //isIDNum: "身份证不正确"
                },
                Address: {
                    required: "请输入详细地址",
                    rangelength: "请输入" + parseInt($("#Address").attr("minlen")) + "到" + parseInt($("#Address").attr("maxlen")) + "个字符"
                },
                Business: {
                    required: "请输入职业",
                    rangelength: "请输入" + parseInt($("#Business").attr("minlen")) + "到" + parseInt($("#Business").attr("maxlen")) + "个字符"
                },
                Age: {
                    required: "请输入年龄",
                    min: "请输入大于0的整数",
                    max: "请输入小于100的整数",
                    digits: "请输入整数",
                    rangelength: "请输入" + parseInt($("#Age").attr("minlen")) + "到" + parseInt($("#Age").attr("maxlen")) + "个字符"
                },
                Email: {
                    required: "请输入邮箱",
                    email: "邮箱格式不正确",
                    rangelength: "请输入" + parseInt($("#Email").attr("minlen")) + "到" + parseInt($("#Email").attr("maxlen")) + "个字符"
                },
                Wechat: {
                    required: "请输入微信号",
                    rangelength: "请输入" + parseInt($("#Wechat").attr("minlen")) + "到" + parseInt($("#Wechat").attr("maxlen")) + "个字符"
                },
                Reference: {
                    required: "请输入推荐人",
                    rangelength: "请输入" + parseInt($("#Reference").attr("minlen")) + "到" + parseInt($("#Reference").attr("maxlen")) + "个字符"
                },
                InviteCode: {
                    required: "请输入授权码",
                    rangelength: "请输入" + parseInt($("#InviteCode").attr("minlen")) + "到" + parseInt($("#InviteCode").attr("maxlen")) + "个字符"
                },
                ThirdCardNo: {
                    required: "请输入第三方卡号",
                    rangelength: "请输入" + parseInt($("#ThirdCardNo").attr("minlen")) + "到" + parseInt($("#ThirdCardNo").attr("maxlen")) + "个字符"
                },
                CarNO: {
                    required: "请输入车牌号",
                    rangelength: "请输入" + parseInt($("#CarNO").attr("minlen")) + "到" + parseInt($("#CarNO").attr("maxlen")) + "个字符"
                },

                Gender: {
                    required: "请选择性别",
                },
                Education: {
                    required: "请选择学历",
                },
                Marital: {
                    required: "请选择婚姻状况",
                },
                HasChildren: {
                    required: "请选择是否有子女",
                },
                Income: {
                    required: "请选择收入范围",
                },
                Conveyance: {
                    required: "请选择交通工具",
                },
                IsPostal: {
                    required: "请选择是否接受邮递",
                },

                Birthday: {
                    required: "请选择生日"
                },
                ChildrenBirthday1: {
                    required: "请选择子女生日"
                },
                ChildrenBirthday2: {
                    required: "请选择子女生日"
                },
                ChildrenBirthday3: {
                    required: "请选择子女生日"
                },
                ChildrenCount: {
                    required: "请输入子女个数",
                    digits: "格式不正确",
                    rangelength: "请输入" + parseInt($("#ChildrenCount").attr("minlen")) + "到" + parseInt($("#ChildrenCount").attr("maxlen")) + "个字符"
                },

                HobbyList: {
                    required: "请选择业余爱好",
                },
                FocusInfoList: {
                    required: "请选择关注信息",
                },
                AcceptInfoTypeList: {
                    required: "请选择接收信息方式",
                },
                ShoppingInterestList: {
                    required: "请选择购物喜好",
                },
                ActiveInterestList: {
                    required: "请选择活动喜好",
                },

                ProvincialAreas: {
                    required: "请选择省市区",
                },

                //Provinces: {
                //    required: "请选择省份",
                //},
                //Citys: {
                //    required: "请选择城市",
                //},
                //Districts: {
                //    required: "请选择区县",
                //},

                Remark1: {
                    required: "请输入备注1",
                },
                Remark2: {
                    required: "请输入备注2",
                },
                Remark3: {
                    required: "请输入备注3",
                },
                Remark4: {
                    required: "请输入备注4",
                },
                Remark5: {
                    required: "请输入备注5",
                },
                Remark6: {
                    required: "请输入备注6",
                },
                Remark7: {
                    required: "请输入备注7",
                },
                Remark8: {
                    required: "请输入备注8",
                },
                Remark9: {
                    required: "请输入备注9",
                },
                Remark10: {
                    required: "请输入备注10",
                },
                Remark11: {
                    required: "请输入备注11",
                },
                Remark12: {
                    required: "请输入备注12",
                },
                Remark13: {
                    required: "请输入备注13",
                },
                Remark14: {
                    required: "请输入备注14",
                },
                Remark15: {
                    required: "请输入备注15",
                },
                Remark16: {
                    required: "请输入备注16",
                },
                Remark17: {
                    required: "请输入备注17",
                },
                Remark18: {
                    required: "请输入备注18",
                },
                Remark19: {
                    required: "请输入备注19",
                },
                Remark20: {
                    required: "请输入备注20",
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
            },

            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $('.date-picker').datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            language: 'cn',
        });

        $('#btnSave').click(function () {
            var isMustList = $("[ismust='True']");
            var isRequired = false;
            for (var i = 0; i < isMustList.length; i++) {
                var isMustItem = isMustList[i];
                if ($(isMustItem).attr("id").search("Provinces_") == -1) {
                    if ($(isMustItem).val().trim() == "") {
                        isRequired = true;
                        // break;
                    }
                    $(isMustItem).rules("add", { required: true });
                    if ($(isMustItem).attr("id").search("Remark") != -1) {
                        $(isMustItem).rules("add", { isText: [$(isMustItem).attr("remarktype"), $(isMustItem).attr("minlen"), $(isMustItem).attr("maxlen"), $(isMustItem).attr("ismust")] });
                        $(isMustItem).rules("add", { isNumber: [$(isMustItem).attr("remarktype"), $(isMustItem).attr("minlen"), $(isMustItem).attr("maxlen"), $(isMustItem).attr("ismust")] });
                    }
                }
            }

            if (isRequired) {
                if (confirm("必填字段没有填写完整，是否继续？")) {
                    for (var i = 0; i < isMustList.length; i++) {
                        var isMustItem = isMustList[i];
                        if ($(isMustItem).val().trim() == "") {
                            $(isMustItem).rules("remove", "required");
                            if ($(isMustItem).attr("id").search("Remark") != -1) {
                                $(isMustItem).rules("remove", "isText");
                                $(isMustItem).rules("remove", "isNumber");
                            }
                        }
                        //$(isMustItem).rules("add", { required: false });
                    }
                }
            }
            postData(1);
        });

        InitProCityDistrict();

        $("#btnPostRank").click(function () {
            //if ($("#edittag").val()=="edit") {
            //    $("#divSaveUser").modal("show");
            //} else {
            //    doChangeRank();
            //}
            doChangeRank();
        });

        $("#btnSaveUser").click(function () {
            postData(0);
            //if (isPostSu) {
            //    doChangeRank();
            //}
            var data = $("#tabsParameter").attr("data-data");
            var objData = eval('(' + data + ')');
            if (objData !== null && objData !== undefined) {
                switch (objData.Type) {
                    case 1:
                        window.open(objData.URL);
                        break;
                    case 3:
                        changeStatus();
                        break;
                    default:
                        break;
                }
            }
        });

        $("#btnUnSaveUser").click(function() {
            //doChangeRank();
            var data = $("#tabsParameter").attr("data-data");
            var objData = eval('(' + data + ')');
            if (objData != null && objData !== undefined) {
                switch (objData.Type) {
                case 1:
                    window.open(objData.URL);
                    break;
                case 3:
                    changeStatus();
                    break;
                default:
                    break;
                }
            }
        });
        $("#btnIDCard").click(function () {
            try {
                if (socket.readyState == 1) {
                    socket.send("EST_Reader_ReadIDCard#");
                }
                else {
                    App.showTips("未找到控件，请检查控件是否安装.");
                }
            }
            catch (ex) {
                App.showTips("连接异常,请检查是否成功安装控件.");
            }

        });

        $("#btnTxtUser").click(function () {
            if (userMsgJson) {
                $("#UserName").val(userMsgJson.name);
                $("#Gender").val(userMsgJson.sex=="男"?1:2);
                $("#Birthday").val(userMsgJson.birth);
                $("#IDNum").val(userMsgJson.certNo);
            }
        })

        $("#CredentialsType").change(function () {
            InitCredentialsValid();
        });

        //初始化证件验证
        InitCredentialsValid();
        //;
        //var objfieldlist = eval('(' + $("#hidfieldsList").val() + ')');
        //for (var i = 0; i < objfieldlist.length; i++) {
        //    var item = objfieldlist[i];
        //    if (item.Type == 15) {
        //        console.log(item);
        //        var list = JSON.parse(item.Options);
        //        for (var j = 0; j < list.length; j++) {

        //        }
        //    }
        //}

        //;
        //var objfieldlist = eval('(' + $("#hidfieldsList").val() + ')');
        //for (var i = 0; i < objfieldlist.length; i++) {
        //    var item=objfieldlist[i];
        //    if (item.Type == 15) {
        //        console.log(item);
        //        $("#" + item.Name).picker({
        //            title: item.PlaceHolder,
        //            cols: item.Options? JSON.parse(item.Options) : [],
        //            onChange(v) {
        //                console.log(v.displayValue)
        //            }
        //        });
        //    }
        //}

        //;
        //var objfieldlist = eval('(' + $("#hidfieldsList").val() + ')');
        //for (var i = 0; i < objfieldlist.length; i++) {
        //    var item = objfieldlist[i];
        //    if (item.Type == 15) {
        //        console.log(item);
        //        $("#" + item.Name).gradePicker({
        //            title: item.PlaceHolder,
        //            onChange: function (picker, values, displayValues) {
        //            console.log(values, displayValues);
        //        },
        //            data: item.Options ? JSON.parse(item.Options) : []
        //        });
        //    }
        //}
    }

    var InitCredentialsValid = function () {
        switch ($("#CredentialsType").val()) {
            case "IDCard":
                $("#Credentials").rules("remove");
                $("#Credentials").rules("add", { required: $("#Credentials").attr("ismust") == "True" ? true : false, isIDNum: $("#Credentials").val(), messages: { required: "请输入证件号", isIDNum: "身份证不正确" } });
                break;
            case "Officer":
                $("#Credentials").rules("remove");
                $("#Credentials").rules("add", { required: $("#Credentials").attr("ismust") == "True" ? true : false, isOfficerCard: $("#Credentials").val(), messages: { required: "请输入证件号", isOfficerCard: "军官证不正确" } });
                break;
            case "Passport":
                $("#Credentials").rules("remove");
                $("#Credentials").rules("add", { required: $("#Credentials").attr("ismust") == "True" ? true : false, isPassPortCard: $("#Credentials").val(), messages: { required: "请输入证件号", isPassPortCard: "护照不正确" } });
                break;
            case "HangkongAndMacaoResidentPass":
                $("#Credentials").rules("remove");
                $("#Credentials").rules("add", { required: $("#Credentials").attr("ismust") == "True" ? true : false, isHKMacaoCard: $("#Credentials").val(), messages: { required: "请输入证件号", isHKMacaoCard: "港澳居民通行证不正确" } });
                break;
            case "TaiwanResidentPass":
                $("#Credentials").rules("remove");
                $("#Credentials").rules("add", { required: $("#Credentials").attr("ismust") == "True" ? true : false, isTaiwanCard: $("#Credentials").val(), messages: { required: "请输入证件号", isTaiwanCard: "台湾居民通行证不正确" } });
                break;
            case "Other":
                $("#Credentials").rules("remove");
                $("#Credentials").rules("add", { required: $("#Credentials").attr("ismust") == "True" ? true : false, messages: { required: "请输入证件号" } });
                break;
            case "":
                $("#Credentials").rules("remove");
                break;
        };

    }
    var initIdCardMachine = function () {
        var host = "ws://localhost:33666";
        if (socket == null || socket.readyState==3) {
            try {
                socket = new WebSocket(host);
            } catch (e) {
                //setTimeout(function () {
                //    initIdCardMachine();
                //}, 1000)
            }
           
        }
        try {
            socket.onopen = function () {
                $("#btnIDCard").attr("disabled", false);
            };
            socket.onclose = function () {
                $("#btnIDCard").attr("disabled", true);
                setTimeout(function () {
                    initIdCardMachine();
                }, 1000)
            };
            socket.onerror = function () {
                $("#btnIDCard").attr("disabled", true);
                setTimeout(function () {
                    initIdCardMachine();
                }, 1000)
            };
            socket.onmessage = function (msg) {
                if (typeof msg.data == "string") {
                    var msgM = msg.data + "";
                    var msgJson = JSON.parse(msgM);
                    switch (msgJson.fun) {

                        case "EST_GetVersion#":
                            App.showTips("版本号：" + msgJson.errMsg);
                            break;

                        case "EST_Reader_ReadIDCard#":
                            if (msgJson.rCode == "0") {
                                userMsgJson = msgJson;
                                $("#txtName").html(msgJson.name);
                                $("#txtSex").html(msgJson.sex);
                                msgJson.birth = msgJson.birth.slice(0, 4) + "-" + msgJson.birth.slice(4, 6) + "-" + msgJson.birth.slice(6);
                                $("#txtBirth").html(msgJson.birth);
                                $("#txtIdCard").html(msgJson.certNo);
                                $("#divTxtUser").modal('show');
                                //document.getElementById("text_name").value = msgJson.name;  //姓名  
                                //document.getElementById("text_sex").value = msgJson.sex;  //性别             
                                //document.getElementById("text_nation").value = msgJson.nation;  //民族                      
                                //document.getElementById("text_birthday").value = msgJson.birth; //出生日期                  
                                //document.getElementById("text_address").value = msgJson.address; //住址  
                                //document.getElementById("text_idNum").value = msgJson.certNo; //身份证号码      
                                //document.getElementById("text_dept").value = msgJson.department;  //签发机关    
                                //document.getElementById("text_effDate").value = msgJson.effectData; //有效期开始
                                //document.getElementById("text_expDate").value = msgJson.expire; //有效期结束
                                //document.getElementById("PhotoID").src = "data:image/jpeg;base64," + msgJson.base64Data;  //身份证头像，base64格式数据
                                //posBeep();
                            }
                            else if (msgJson.rCode == "-2") {
                                App.showTips("请放身份证");
                            }
                            else {
                                App.showTips(msgJson.errMsg);
                            }
                            break;

                        case "EST_ReadCertID#":
                            if (msgJson.rCode == "0") {
                                //document.getElementById("text_ID").value = msgJson.UID;
                            }
                            else {
                                App.showTips(msgJson.errMsg);
                            }
                            break;

                        case "EST_ReadBankCard#":  //银行卡卡号
                            if (msgJson.rCode == "0") {
                                //document.getElementById("text_Bank_ID").value = msgJson.bankCard;
                                //posBeep();
                            }
                            else {
                                App.showTips(msgJson.errMsg);
                            }
                            break;

                        case "EST_ReadM1Card#":  //IC卡卡号
                            if (msgJson.rCode == "0") {
                                //document.getElementById("text_IC_ID").value = msgJson.UID;
                                //posBeep();
                            }
                            else {
                                App.showTips(msgJson.errMsg);
                            }
                            break;

                        case "EST_ReadSocialCard#":   //社保卡信息，支持二代芯片社保卡，三代卡无秘钥不能读取。个别地区社保卡不按国家规范来的，会读取信息不全
                            if (msgJson.rCode == "0") {
                                //document.getElementById("S_text_name").value = msgJson.XM;  //社保卡姓名  
                                //document.getElementById("S_text_sex").value = msgJson.XB;  //社保卡性别             
                                //document.getElementById("S_text_nation").value = msgJson.MZ;  //社保卡民族                      
                                //document.getElementById("S_text_birthday").value = msgJson.CSRQ; //社保卡出生日期                  
                                //document.getElementById("S_text_idNum").value = msgJson.SHBZHM; //社保卡身份证号      
                                //document.getElementById("S_text_effDate").value = msgJson.FKRQ; //社保卡有效期开始
                                //document.getElementById("S_text_expDate").value = msgJson.KYXQ; //社保卡有效期结束
                                //document.getElementById("S_text_kahao").value = msgJson.SBKH; //社保卡卡号
                                //posBeep();
                            }
                            else {
                                App.showTips(msgJson.errMsg);
                            }
                            break;

                        case "EST_IDRequest#":
                            if (msgJson.rCode == "0") {
                                App.showTips("找到身份证");
                            }
                            else {
                                App.showTips(msgJson.errMsg);
                            }
                            break;

                        default:
                            break;
                    }
                }
                else {
                    App.showTips("连接异常,请检查是否成功安装控件.");
                }
            };
        }
        catch (ex) {
            App.showTips("连接异常,请检查是否成功安装控件.");
            //setTimeout(function () {
            //    initIdCardMachine();
            //}, 1000)
        }
    };
    var InitImgUpload = function () {
        if ($("#PhotoUploadifyRemark1").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark1", "上传", 56, 25, "divQueueForUploadifyRemark1", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark1").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark1").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark1");
        }
        if ($("#PhotoUploadifyRemark2").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark2", "上传", 56, 25, "divQueueForUploadifyRemark2", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark2").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark2").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark2");
        }
        if ($("#PhotoUploadifyRemark3").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark3", "上传", 56, 25, "divQueueForUploadifyRemark3", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark3").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark3").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark3");
        }
        if ($("#PhotoUploadifyRemark4").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark4", "上传", 56, 25, "divQueueForUploadifyRemark4", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark4").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark4").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark4");
        }
        if ($("#PhotoUploadifyRemark5").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark5", "上传", 56, 25, "divQueueForUploadifyRemark5", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark5").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark5").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark5");
        }
        if ($("#PhotoUploadifyRemark6").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark6", "上传", 56, 25, "divQueueForUploadifyRemark6", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark6").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark6").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark6");
        }
        if ($("#PhotoUploadifyRemark7").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark7", "上传", 56, 25, "divQueueForUploadifyRemark7", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark7").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark7").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark7");
        }
        if ($("#PhotoUploadifyRemark8").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark8", "上传", 56, 25, "divQueueForUploadifyRemark8", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark8").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark8").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark8");
        }
        if ($("#PhotoUploadifyRemark9").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark9", "上传", 56, 25, "divQueueForUploadifyRemark9", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark9").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark9").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark9");
        }
        if ($("#PhotoUploadifyRemark10").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark10", "上传", 56, 25, "divQueueForUploadifyRemark10", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark10").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark10").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark10");
        }
        if ($("#PhotoUploadifyRemark11").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark11", "上传", 56, 25, "divQueueForUploadifyRemark11", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark11").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark11").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark11");
        }
        if ($("#PhotoUploadifyRemark12").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark12", "上传", 56, 25, "divQueueForUploadifyRemark12", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark12").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark12").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark12");
        }
        if ($("#PhotoUploadifyRemark13").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark13", "上传", 56, 25, "divQueueForUploadifyRemark13", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark13").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark13").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark13");
        }
        if ($("#PhotoUploadifyRemark14").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark14", "上传", 56, 25, "divQueueForUploadifyRemark14", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark14").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark14").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark14");
        }
        if ($("#PhotoUploadifyRemark15").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark15", "上传", 56, 25, "divQueueForUploadifyRemark15", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark15").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark15").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark15");
        }
        if ($("#PhotoUploadifyRemark16").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark16", "上传", 56, 25, "divQueueForUploadifyRemark16", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark16").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark16").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark16");
        }
        if ($("#PhotoUploadifyRemark17").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark17", "上传", 56, 25, "divQueueForUploadifyRemark17", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark17").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark17").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark17");
        }
        if ($("#PhotoUploadifyRemark18").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark18", "上传", 56, 25, "divQueueForUploadifyRemark18", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark18").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark18").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark18");
        }
        if ($("#PhotoUploadifyRemark19").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark19", "上传", 56, 25, "divQueueForUploadifyRemark19", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark19").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark19").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark19");
        }
        if ($("#PhotoUploadifyRemark20").val() !== undefined) {
            App.uploadifive("PhotoUploadifyRemark20", "上传", 56, 25, "divQueueForUploadifyRemark20", App.img_folder, App.UpLoadType.File, function () {
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                        window.alert("图片格式不正确！");
                        return false;
                    }
                    if (resJSON.err == '') {
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            $("#imgPhotoRemark20").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                            $("#Remark20").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            }, "divQueueForUploadifyRemark20");
        }

        $('#btnRemovePhotoRemark1').click(function () {
            $("#imgPhotoRemark1").attr("src", $("#imgPhotoRemark1").attr("defaultSrc"));
            $("#Remark1").val('');
        });
        $('#btnRemovePhotoRemark2').click(function () {
            $("#imgPhotoRemark2").attr("src", $("#imgPhotoRemark2").attr("defaultSrc"));
            $("#Remark2").val('');
        });
        $('#btnRemovePhotoRemark3').click(function () {
            $("#imgPhotoRemark3").attr("src", $("#imgPhotoRemark3").attr("defaultSrc"));
            $("#Remark3").val('');
        });
        $('#btnRemovePhotoRemark4').click(function () {
            $("#imgPhotoRemark4").attr("src", $("#imgPhotoRemark4").attr("defaultSrc"));
            $("#Remark4").val('');
        });
        $('#btnRemovePhotoRemark5').click(function () {
            $("#imgPhotoRemark5").attr("src", $("#imgPhotoRemark5").attr("defaultSrc"));
            $("#Remark5").val('');
        });
        $('#btnRemovePhotoRemark6').click(function () {
            $("#imgPhotoRemark6").attr("src", $("#imgPhotoRemark6").attr("defaultSrc"));
            $("#Remark6").val('');
        });
        $('#btnRemovePhotoRemark7').click(function () {
            $("#imgPhotoRemark7").attr("src", $("#imgPhotoRemark7").attr("defaultSrc"));
            $("#Remark7").val('');
        });
        $('#btnRemovePhotoRemark8').click(function () {
            $("#imgPhotoRemark8").attr("src", $("#imgPhotoRemark8").attr("defaultSrc"));
            $("#Remark8").val('');
        });
        $('#btnRemovePhotoRemark9').click(function () {
            $("#imgPhotoRemark9").attr("src", $("#imgPhotoRemark9").attr("defaultSrc"));
            $("#Remark9").val('');
        });
        $('#btnRemovePhotoRemark10').click(function () {
            $("#imgPhotoRemark10").attr("src", $("#imgPhotoRemark10").attr("defaultSrc"));
            $("#Remark10").val('');
        });
        $('#btnRemovePhotoRemark11').click(function () {
            $("#imgPhotoRemark11").attr("src", $("#imgPhotoRemark11").attr("defaultSrc"));
            $("#Remark11").val('');
        });
        $('#btnRemovePhotoRemark12').click(function () {
            $("#imgPhotoRemark12").attr("src", $("#imgPhotoRemark12").attr("defaultSrc"));
            $("#Remark12").val('');
        });
        $('#btnRemovePhotoRemark13').click(function () {
            $("#imgPhotoRemark13").attr("src", $("#imgPhotoRemark13").attr("defaultSrc"));
            $("#Remark13").val('');
        });
        $('#btnRemovePhotoRemark14').click(function () {
            $("#imgPhotoRemark14").attr("src", $("#imgPhotoRemark14").attr("defaultSrc"));
            $("#Remark14").val('');
        });
        $('#btnRemovePhotoRemark15').click(function () {
            $("#imgPhotoRemark15").attr("src", $("#imgPhotoRemark15").attr("defaultSrc"));
            $("#Remark15").val('');
        });
        $('#btnRemovePhotoRemark16').click(function () {
            $("#imgPhotoRemark16").attr("src", $("#imgPhotoRemark16").attr("defaultSrc"));
            $("#Remark16").val('');
        });
        $('#btnRemovePhotoRemark17').click(function () {
            $("#imgPhotoRemark17").attr("src", $("#imgPhotoRemark17").attr("defaultSrc"));
            $("#Remark17").val('');
        });
        $('#btnRemovePhotoRemark18').click(function () {
            $("#imgPhotoRemark18").attr("src", $("#imgPhotoRemark18").attr("defaultSrc"));
            $("#Remark18").val('');
        });
        $('#btnRemovePhotoRemark19').click(function () {
            $("#imgPhotoRemark19").attr("src", $("#imgPhotoRemark19").attr("defaultSrc"));
            $("#Remark19").val('');
        });
        $('#btnRemovePhotoRemark20').click(function () {
            $("#imgPhotoRemark20").attr("src", $("#imgPhotoRemark20").attr("defaultSrc"));
            $("#Remark20").val('');
        });
    }

    var InitProCityDistrict = function() {
        $('#Provinces_0').change(function() {
            $("#ProvinceID_0").val($(this).val());
            if ($("#Provinces_0 option:selected").val() != "") {
                $("#Province_0").val($("#Provinces_0 option:selected").text());
            } else {
                $("#Province_0").val("");
            }

            $("#Province_0").valid();

            var optionStr = "";
            var districtName = $("#City_0").val();
            $("#s2id_Citys_0").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_0").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_0").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_0").val(item.Name);
                                    $("#CityID_0").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_0").html(optionStr);
                                $("#Districts_0").html("");
                                $("#District_0").val("");
                                $("#DistrictsID_0").val("");
                            });
                    }
                }
            });
            $("#Citys_0").val("");
            $("#City_0").val("");
            RemarkChange(0);
        });
        $('#Citys_0').change(function() {
            $("#CityID_0").val($(this).val());
            if ($("#Citys_0 option:selected").val() != "") {
                $("#City_0").val($("#Citys_0 option:selected").text());
            } else {
                $("#City_0").val("");
            }

            $("#City_0").valid();

            var optionStr = "";
            var districtName = $("#District_0").val();
            $("#s2id_Districts_0").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_0").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_0").val(item.Name);
                                    $("#DistrictsID_0").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_0").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_0").html("");
            $("#Districts_0").val("");
            $("#District_0").val("");
            RemarkChange(0);
        });
        $('#Districts_0').change(function() {
            if ($("#Districts_0 option:selected").val() != "") {
                $("#District_0").val($("#Districts_0 option:selected").text());
                $("#DistrictsID_0").val($(this).val());

                $("#ProvincialAreas").val();
            } else {
                $("#District_0").val("");
                $("#DistrictsID_0").val("");
            }
            RemarkChange(0);
        });

        $('#Provinces_1').change(function() {
            $("#ProvinceID_1").val($(this).val());
            if ($("#Provinces_1 option:selected").val() != "") {
                $("#Province_1").val($("#Provinces_1 option:selected").text());
            } else {
                $("#Province_1").val("");
            }

            $("#Province_1").valid();

            var optionStr = "";
            var districtName = $("#City_1").val();
            $("#s2id_Citys_1").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_1").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_1").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_1").val(item.Name);
                                    $("#CityID_1").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_1").html(optionStr);
                                $("#Districts_1").html("");
                                $("#District_1").val("");
                                $("#DistrictsID_1").val("");
                            });
                    }
                }
            });
            $("#Citys_1").val("");
            $("#City_1").val("");
            RemarkChange(1);
        });
        $('#Citys_1').change(function() {
            $("#CityID_1").val($(this).val());
            if ($("#Citys_1 option:selected").val() != "") {
                $("#City_1").val($("#Citys_1 option:selected").text());
            } else {
                $("#City_1").val("");
            }

            $("#City_1").valid();

            var optionStr = "";
            var districtName = $("#District_1").val();
            $("#s2id_Districts_1").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_1").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_1").val(item.Name);
                                    $("#DistrictsID_1").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_1").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_1").html("");
            $("#Districts_1").val("");
            $("#District_1").val("");
            RemarkChange(1);
        });
        $('#Districts_1').change(function() {
            if ($("#Districts_1 option:selected").val() != "") {
                $("#District_1").val($("#Districts_1 option:selected").text());
                $("#DistrictsID_1").val($(this).val());

                $("#Remark1").val();
            } else {
                $("#District_1").val("");
                $("#DistrictsID_1").val("");
            }
            RemarkChange(1);
        });

        $('#Provinces_2').change(function() {
            $("#ProvinceID_2").val($(this).val());
            if ($("#Provinces_2 option:selected").val() != "") {
                $("#Province_2").val($("#Provinces_2 option:selected").text());
            } else {
                $("#Province_2").val("");
            }

            $("#Province_2").valid();

            var optionStr = "";
            var districtName = $("#City_2").val();
            $("#s2id_Citys_2").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_2").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_2").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_2").val(item.Name);
                                    $("#CityID_2").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_2").html(optionStr);
                                $("#Districts_2").html("");
                                $("#District_2").val("");
                                $("#DistrictsID_2").val("");
                            });
                    }
                }
            });
            $("#Citys_2").val("");
            $("#City_2").val("");
            RemarkChange(2);
        });
        $('#Citys_2').change(function() {
            $("#CityID_2").val($(this).val());
            if ($("#Citys_2 option:selected").val() != "") {
                $("#City_2").val($("#Citys_2 option:selected").text());
            } else {
                $("#City_2").val("");
            }

            $("#City_2").valid();

            var optionStr = "";
            var districtName = $("#District_2").val();
            $("#s2id_Districts_2").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_2").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_2").val(item.Name);
                                    $("#DistrictsID_2").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_2").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_2").html("");
            $("#Districts_2").val("");
            $("#District_2").val("");
            RemarkChange(2);
        });
        $('#Districts_2').change(function() {
            if ($("#Districts_2 option:selected").val() != "") {
                $("#District_2").val($("#Districts_2 option:selected").text());
                $("#DistrictsID_2").val($(this).val());
            } else {
                $("#District_2").val("");
                $("#DistrictsID_2").val("");
            }
            RemarkChange(2);
        });

        $('#Provinces_3').change(function() {
            $("#ProvinceID_3").val($(this).val());
            if ($("#Provinces_3 option:selected").val() != "") {
                $("#Province_3").val($("#Provinces_3 option:selected").text());
            } else {
                $("#Province_3").val("");
            }

            $("#Province_3").valid();

            var optionStr = "";
            var districtName = $("#City_3").val();
            $("#s2id_Citys_3").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_3").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_3").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_3").val(item.Name);
                                    $("#CityID_3").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_3").html(optionStr);
                                $("#Districts_3").html("");
                                $("#District_3").val("");
                                $("#DistrictsID_3").val("");
                            });
                    }
                }
            });
            $("#Citys_3").val("");
            $("#City_3").val("");
            RemarkChange(3);
        });
        $('#Citys_3').change(function() {
            $("#CityID_3").val($(this).val());
            if ($("#Citys_3 option:selected").val() != "") {
                $("#City_3").val($("#Citys_3 option:selected").text());
            } else {
                $("#City_3").val("");
            }

            $("#City_3").valid();

            var optionStr = "";
            var districtName = $("#District_3").val();
            $("#s2id_Districts_3").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_3").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_3").val(item.Name);
                                    $("#DistrictsID_3").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_3").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_3").html("");
            $("#Districts_3").val("");
            $("#District_3").val("");
            RemarkChange(3);
        });
        $('#Districts_3').change(function() {
            if ($("#Districts_3 option:selected").val() != "") {
                $("#District_3").val($("#Districts_3 option:selected").text());
                $("#DistrictsID_3").val($(this).val());
            } else {
                $("#District_3").val("");
                $("#DistrictsID_3").val("");
            }
            RemarkChange(3);
        });

        $('#Provinces_4').change(function() {
            $("#ProvinceID_4").val($(this).val());
            if ($("#Provinces_4 option:selected").val() != "") {
                $("#Province_4").val($("#Provinces_4 option:selected").text());
            } else {
                $("#Province_4").val("");
            }

            $("#Province_4").valid();

            var optionStr = "";
            var districtName = $("#City_4").val();
            $("#s2id_Citys_4").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_4").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_4").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_4").val(item.Name);
                                    $("#CityID_4").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_4").html(optionStr);
                                $("#Districts_4").html("");
                                $("#District_4").val("");
                                $("#DistrictsID_4").val("");
                            });
                    }
                }
            });
            $("#Citys_4").val("");
            $("#City_4").val("");
            RemarkChange(4);
        });
        $('#Citys_4').change(function() {
            $("#CityID_4").val($(this).val());
            if ($("#Citys_4 option:selected").val() != "") {
                $("#City_4").val($("#Citys_4 option:selected").text());
            } else {
                $("#City_4").val("");
            }

            $("#City_4").valid();

            var optionStr = "";
            var districtName = $("#District_4").val();
            $("#s2id_Districts_4").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_4").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_4").val(item.Name);
                                    $("#DistrictsID_4").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_4").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_4").html("");
            $("#Districts_4").val("");
            $("#District_4").val("");
            RemarkChange(4);
        });
        $('#Districts_4').change(function() {
            if ($("#Districts_4 option:selected").val() != "") {
                $("#District_4").val($("#Districts_4 option:selected").text());
                $("#DistrictsID_4").val($(this).val());
            } else {
                $("#District_4").val("");
                $("#DistrictsID_4").val("");
            }
            RemarkChange(4);
        });

        $('#Provinces_5').change(function() {
            $("#ProvinceID_5").val($(this).val());
            if ($("#Provinces_5 option:selected").val() != "") {
                $("#Province_5").val($("#Provinces_5 option:selected").text());
            } else {
                $("#Province_5").val("");
            }

            $("#Province_5").valid();

            var optionStr = "";
            var districtName = $("#City_5").val();
            $("#s2id_Citys_5").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_5").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_5").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_5").val(item.Name);
                                    $("#CityID_5").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_5").html(optionStr);
                                $("#Districts_5").html("");
                                $("#District_5").val("");
                                $("#DistrictsID_5").val("");
                            });
                    }
                }
            });
            $("#Citys_5").val("");
            $("#City_5").val("");
            RemarkChange(5);
        });
        $('#Citys_5').change(function() {
            $("#CityID_5").val($(this).val());
            if ($("#Citys_5 option:selected").val() != "") {
                $("#City_5").val($("#Citys_5 option:selected").text());
            } else {
                $("#City_5").val("");
            }

            $("#City_5").valid();

            var optionStr = "";
            var districtName = $("#District_5").val();
            $("#s2id_Districts_5").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_5").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_5").val(item.Name);
                                    $("#DistrictsID_5").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_5").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_5").html("");
            $("#Districts_5").val("");
            $("#District_5").val("");
            RemarkChange(5);
        });
        $('#Districts_5').change(function() {
            if ($("#Districts_5 option:selected").val() != "") {
                $("#District_5").val($("#Districts_5 option:selected").text());
                $("#DistrictsID_5").val($(this).val());
            } else {
                $("#District_5").val("");
                $("#DistrictsID_5").val("");
            }
            RemarkChange(5);
        });

        $('#Provinces_6').change(function() {
            $("#ProvinceID_6").val($(this).val());
            if ($("#Provinces_6 option:selected").val() != "") {
                $("#Province_6").val($("#Provinces_6 option:selected").text());
            } else {
                $("#Province_6").val("");
            }

            $("#Province_6").valid();

            var optionStr = "";
            var districtName = $("#City_6").val();
            $("#s2id_Citys_6").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_6").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_6").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_6").val(item.Name);
                                    $("#CityID_6").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_6").html(optionStr);
                                $("#Districts_6").html("");
                                $("#District_6").val("");
                                $("#DistrictsID_6").val("");
                            });
                    }
                }
            });
            $("#Citys_6").val("");
            $("#City_6").val("");
            RemarkChange(6);
        });
        $('#Citys_6').change(function() {
            $("#CityID_6").val($(this).val());
            if ($("#Citys_6 option:selected").val() != "") {
                $("#City_6").val($("#Citys_6 option:selected").text());
            } else {
                $("#City_6").val("");
            }

            $("#City_6").valid();

            var optionStr = "";
            var districtName = $("#District_6").val();
            $("#s2id_Districts_6").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_6").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_6").val(item.Name);
                                    $("#DistrictsID_6").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_6").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_6").html("");
            $("#Districts_6").val("");
            $("#District_6").val("");
            RemarkChange(6);
        });
        $('#Districts_6').change(function() {
            if ($("#Districts_6 option:selected").val() != "") {
                $("#District_6").val($("#Districts_6 option:selected").text());
                $("#DistrictsID_6").val($(this).val());
            } else {
                $("#District_6").val("");
                $("#DistrictsID_6").val("");
            }
            RemarkChange(6);
        });

        $('#Provinces_7').change(function() {
            $("#ProvinceID_7").val($(this).val());
            if ($("#Provinces_7 option:selected").val() != "") {
                $("#Province_7").val($("#Provinces_7 option:selected").text());
            } else {
                $("#Province_7").val("");
            }

            $("#Province_7").valid();

            var optionStr = "";
            var districtName = $("#City_7").val();
            $("#s2id_Citys_7").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_7").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_7").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_7").val(item.Name);
                                    $("#CityID_7").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_7").html(optionStr);
                                $("#Districts_7").html("");
                                $("#District_7").val("");
                                $("#DistrictsID_7").val("");
                            });
                    }
                }
            });
            $("#Citys_7").val("");
            $("#City_7").val("");
            RemarkChange(7);
        });
        $('#Citys_7').change(function() {
            $("#CityID_7").val($(this).val());
            if ($("#Citys_7 option:selected").val() != "") {
                $("#City_7").val($("#Citys_7 option:selected").text());
            } else {
                $("#City_7").val("");
            }

            $("#City_7").valid();

            var optionStr = "";
            var districtName = $("#District_7").val();
            $("#s2id_Districts_7").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_7").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_7").val(item.Name);
                                    $("#DistrictsID_7").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_7").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_7").html("");
            $("#Districts_7").val("");
            $("#District_7").val("");
            RemarkChange(7);
        });
        $('#Districts_7').change(function() {
            if ($("#Districts_7 option:selected").val() != "") {
                $("#District_7").val($("#Districts_7 option:selected").text());
                $("#DistrictsID_7").val($(this).val());
            } else {
                $("#District_7").val("");
                $("#DistrictsID_7").val("");
            }
            RemarkChange(7);
        });

        $('#Provinces_8').change(function() {
            $("#ProvinceID_8").val($(this).val());
            if ($("#Provinces_8 option:selected").val() != "") {
                $("#Province_8").val($("#Provinces_8 option:selected").text());
            } else {
                $("#Province_8").val("");
            }

            $("#Province_8").valid();

            var optionStr = "";
            var districtName = $("#City_8").val();
            $("#s2id_Citys_8").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_8").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_8").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_8").val(item.Name);
                                    $("#CityID_8").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_8").html(optionStr);
                                $("#Districts_8").html("");
                                $("#District_8").val("");
                                $("#DistrictsID_8").val("");
                            });
                    }
                }
            });
            $("#Citys_8").val("");
            $("#City_8").val("");
            RemarkChange(8);
        });
        $('#Citys_8').change(function() {
            $("#CityID_8").val($(this).val());
            if ($("#Citys_8 option:selected").val() != "") {
                $("#City_8").val($("#Citys_8 option:selected").text());
            } else {
                $("#City_8").val("");
            }

            $("#City_8").valid();

            var optionStr = "";
            var districtName = $("#District_8").val();
            $("#s2id_Districts_8").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_8").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_8").val(item.Name);
                                    $("#DistrictsID_8").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_8").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_8").html("");
            $("#Districts_8").val("");
            $("#District_8").val("");
            RemarkChange(8);
        });
        $('#Districts_8').change(function() {
            if ($("#Districts_8 option:selected").val() != "") {
                $("#District_8").val($("#Districts_8 option:selected").text());
                $("#DistrictsID_8").val($(this).val());
            } else {
                $("#District_8").val("");
                $("#DistrictsID_8").val("");
            }
            RemarkChange(8);
        });

        $('#Provinces_9').change(function() {
            $("#ProvinceID_9").val($(this).val());
            if ($("#Provinces_9 option:selected").val() != "") {
                $("#Province_9").val($("#Provinces_9 option:selected").text());
            } else {
                $("#Province_9").val("");
            }

            $("#Province_9").valid();

            var optionStr = "";
            var districtName = $("#City_9").val();
            $("#s2id_Citys_9").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_9").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_9").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_9").val(item.Name);
                                    $("#CityID_9").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_9").html(optionStr);
                                $("#Districts_9").html("");
                                $("#District_9").val("");
                                $("#DistrictsID_9").val("");
                            });
                    }
                }
            });
            $("#Citys_9").val("");
            $("#City_9").val("");
            RemarkChange(9);
        });
        $('#Citys_9').change(function() {
            $("#CityID_9").val($(this).val());
            if ($("#Citys_9 option:selected").val() != "") {
                $("#City_9").val($("#Citys_9 option:selected").text());
            } else {
                $("#City_9").val("");
            }

            $("#City_9").valid();

            var optionStr = "";
            var districtName = $("#District_9").val();
            $("#s2id_Districts_9").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_9").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_9").val(item.Name);
                                    $("#DistrictsID_9").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_9").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_9").html("");
            $("#Districts_9").val("");
            $("#District_9").val("");
            RemarkChange(9);
        });
        $('#Districts_9').change(function() {
            if ($("#Districts_9 option:selected").val() != "") {
                $("#District_9").val($("#Districts_9 option:selected").text());
                $("#DistrictsID_9").val($(this).val());
            } else {
                $("#District_9").val("");
                $("#DistrictsID_9").val("");
            }
            RemarkChange(9);
        });

        $('#Provinces_10').change(function() {
            $("#ProvinceID_10").val($(this).val());
            if ($("#Provinces_10 option:selected").val() != "") {
                $("#Province_10").val($("#Provinces_10 option:selected").text());
            } else {
                $("#Province_10").val("");
            }

            $("#Province_10").valid();

            var optionStr = "";
            var districtName = $("#City_10").val();
            $("#s2id_Citys_10").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_10").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_10").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_10").val(item.Name);
                                    $("#CityID_10").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_10").html(optionStr);
                                $("#Districts_10").html("");
                                $("#District_10").val("");
                                $("#DistrictsID_10").val("");
                            });
                    }
                }
            });
            $("#Citys_10").val("");
            $("#City_10").val("");
            RemarkChange(10);
        });
        $('#Citys_10').change(function() {
            $("#CityID_10").val($(this).val());
            if ($("#Citys_10 option:selected").val() != "") {
                $("#City_10").val($("#Citys_10 option:selected").text());
            } else {
                $("#City_10").val("");
            }

            $("#City_10").valid();

            var optionStr = "";
            var districtName = $("#District_10").val();
            $("#s2id_Districts_10").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_10").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_10").val(item.Name);
                                    $("#DistrictsID_10").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_10").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_10").html("");
            $("#Districts_10").val("");
            $("#District_10").val("");
            RemarkChange(10);
        });
        $('#Districts_10').change(function() {
            if ($("#Districts_10 option:selected").val() != "") {
                $("#District_10").val($("#Districts_10 option:selected").text());
                $("#DistrictsID_10").val($(this).val());
            } else {
                $("#District_10").val("");
                $("#DistrictsID_10").val("");
            }
            RemarkChange(10);
        });

        $('#Provinces_11').change(function() {
            $("#ProvinceID_11").val($(this).val());
            if ($("#Provinces_11 option:selected").val() != "") {
                $("#Province_11").val($("#Provinces_11 option:selected").text());
            } else {
                $("#Province_11").val("");
            }

            $("#Province_11").valid();

            var optionStr = "";
            var districtName = $("#City_11").val();
            $("#s2id_Citys_11").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_11").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_11").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_11").val(item.Name);
                                    $("#CityID_11").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_11").html(optionStr);
                                $("#Districts_11").html("");
                                $("#District_11").val("");
                                $("#DistrictsID_11").val("");
                            });
                    }
                }
            });
            $("#Citys_11").val("");
            $("#City_11").val("");
            RemarkChange(11);
        });
        $('#Citys_11').change(function() {
            $("#CityID_11").val($(this).val());
            if ($("#Citys_11 option:selected").val() != "") {
                $("#City_11").val($("#Citys_11 option:selected").text());
            } else {
                $("#City_11").val("");
            }

            $("#City_11").valid();

            var optionStr = "";
            var districtName = $("#District_11").val();
            $("#s2id_Districts_11").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_11").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_11").val(item.Name);
                                    $("#DistrictsID_11").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_11").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_11").html("");
            $("#Districts_11").val("");
            $("#District_11").val("");
            RemarkChange(11);
        });
        $('#Districts_11').change(function() {
            if ($("#Districts_11 option:selected").val() != "") {
                $("#District_11").val($("#Districts_11 option:selected").text());
                $("#DistrictsID_11").val($(this).val());
            } else {
                $("#District_11").val("");
                $("#DistrictsID_11").val("");
            }
            RemarkChange(11);
        });

        $('#Provinces_12').change(function() {
            $("#ProvinceID_12").val($(this).val());
            if ($("#Provinces_12 option:selected").val() != "") {
                $("#Province_12").val($("#Provinces_12 option:selected").text());
            } else {
                $("#Province_12").val("");
            }

            $("#Province_12").valid();

            var optionStr = "";
            var districtName = $("#City_12").val();
            $("#s2id_Citys_12").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_12").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_12").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_12").val(item.Name);
                                    $("#CityID_12").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_12").html(optionStr);
                                $("#Districts_12").html("");
                                $("#District_12").val("");
                                $("#DistrictsID_12").val("");
                            });
                    }
                }
            });
            $("#Citys_12").val("");
            $("#City_12").val("");
            RemarkChange(12);
        });
        $('#Citys_12').change(function() {
            $("#CityID_12").val($(this).val());
            if ($("#Citys_12 option:selected").val() != "") {
                $("#City_12").val($("#Citys_12 option:selected").text());
            } else {
                $("#City_12").val("");
            }

            $("#City_12").valid();

            var optionStr = "";
            var districtName = $("#District_12").val();
            $("#s2id_Districts_12").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_12").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_12").val(item.Name);
                                    $("#DistrictsID_12").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_12").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_12").html("");
            $("#Districts_12").val("");
            $("#District_12").val("");
            RemarkChange(12);
        });
        $('#Districts_12').change(function() {
            if ($("#Districts_12 option:selected").val() != "") {
                $("#District_12").val($("#Districts_12 option:selected").text());
                $("#DistrictsID_12").val($(this).val());
            } else {
                $("#District_12").val("");
                $("#DistrictsID_12").val("");
            }
            RemarkChange(12);
        });

        $('#Provinces_13').change(function() {
            $("#ProvinceID_13").val($(this).val());
            if ($("#Provinces_13 option:selected").val() != "") {
                $("#Province_13").val($("#Provinces_13 option:selected").text());
            } else {
                $("#Province_13").val("");
            }

            $("#Province_13").valid();

            var optionStr = "";
            var districtName = $("#City_13").val();
            $("#s2id_Citys_13").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_13").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_13").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_13").val(item.Name);
                                    $("#CityID_13").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_13").html(optionStr);
                                $("#Districts_13").html("");
                                $("#District_13").val("");
                                $("#DistrictsID_13").val("");
                            });
                    }
                }
            });
            $("#Citys_13").val("");
            $("#City_13").val("");
            RemarkChange(13);
        });
        $('#Citys_13').change(function() {
            $("#CityID_13").val($(this).val());
            if ($("#Citys_13 option:selected").val() != "") {
                $("#City_13").val($("#Citys_13 option:selected").text());
            } else {
                $("#City_13").val("");
            }

            $("#City_13").valid();

            var optionStr = "";
            var districtName = $("#District_13").val();
            $("#s2id_Districts_13").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_13").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_13").val(item.Name);
                                    $("#DistrictsID_13").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_13").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_13").html("");
            $("#Districts_13").val("");
            $("#District_13").val("");
            RemarkChange(13);
        });
        $('#Districts_13').change(function() {
            if ($("#Districts_13 option:selected").val() != "") {
                $("#District_13").val($("#Districts_13 option:selected").text());
                $("#DistrictsID_13").val($(this).val());
            } else {
                $("#District_13").val("");
                $("#DistrictsID_13").val("");
            }
            RemarkChange(13);
        });

        $('#Provinces_14').change(function() {
            $("#ProvinceID_14").val($(this).val());
            if ($("#Provinces_14 option:selected").val() != "") {
                $("#Province_14").val($("#Provinces_14 option:selected").text());
            } else {
                $("#Province_14").val("");
            }

            $("#Province_14").valid();

            var optionStr = "";
            var districtName = $("#City_14").val();
            $("#s2id_Citys_14").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_14").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_14").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_14").val(item.Name);
                                    $("#CityID_14").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_14").html(optionStr);
                                $("#Districts_14").html("");
                                $("#District_14").val("");
                                $("#DistrictsID_14").val("");
                            });
                    }
                }
            });
            $("#Citys_14").val("");
            $("#City_14").val("");
            RemarkChange(14);
        });
        $('#Citys_14').change(function() {
            $("#CityID_14").val($(this).val());
            if ($("#Citys_14 option:selected").val() != "") {
                $("#City_14").val($("#Citys_14 option:selected").text());
            } else {
                $("#City_14").val("");
            }

            $("#City_14").valid();

            var optionStr = "";
            var districtName = $("#District_14").val();
            $("#s2id_Districts_14").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_14").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_14").val(item.Name);
                                    $("#DistrictsID_14").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_14").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_14").html("");
            $("#Districts_14").val("");
            $("#District_14").val("");
            RemarkChange(14);
        });
        $('#Districts_14').change(function() {
            if ($("#Districts_14 option:selected").val() != "") {
                $("#District_14").val($("#Districts_14 option:selected").text());
                $("#DistrictsID_14").val($(this).val());
            } else {
                $("#District_14").val("");
                $("#DistrictsID_14").val("");
            }
            RemarkChange(14);
        });

        $('#Provinces_15').change(function() {
            $("#ProvinceID_15").val($(this).val());
            if ($("#Provinces_15 option:selected").val() != "") {
                $("#Province_15").val($("#Provinces_15 option:selected").text());
            } else {
                $("#Province_15").val("");
            }

            $("#Province_15").valid();

            var optionStr = "";
            var districtName = $("#City_15").val();
            $("#s2id_Citys_15").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_15").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_15").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_15").val(item.Name);
                                    $("#CityID_15").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_15").html(optionStr);
                                $("#Districts_15").html("");
                                $("#District_15").val("");
                                $("#DistrictsID_15").val("");
                            });
                    }
                }
            });
            $("#Citys_15").val("");
            $("#City_15").val("");
            RemarkChange(15);
        });
        $('#Citys_15').change(function() {
            $("#CityID_15").val($(this).val());
            if ($("#Citys_15 option:selected").val() != "") {
                $("#City_15").val($("#Citys_15 option:selected").text());
            } else {
                $("#City_15").val("");
            }

            $("#City_15").valid();

            var optionStr = "";
            var districtName = $("#District_15").val();
            $("#s2id_Districts_15").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_15").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_15").val(item.Name);
                                    $("#DistrictsID_15").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_15").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_15").html("");
            $("#Districts_15").val("");
            $("#District_15").val("");
            RemarkChange(15);
        });
        $('#Districts_15').change(function() {
            if ($("#Districts_15 option:selected").val() != "") {
                $("#District_15").val($("#Districts_15 option:selected").text());
                $("#DistrictsID_15").val($(this).val());
            } else {
                $("#District_15").val("");
                $("#DistrictsID_15").val("");
            }
            RemarkChange(15);
        });

        $('#Provinces_16').change(function() {
            $("#ProvinceID_16").val($(this).val());
            if ($("#Provinces_16 option:selected").val() != "") {
                $("#Province_16").val($("#Provinces_16 option:selected").text());
            } else {
                $("#Province_16").val("");
            }

            $("#Province_16").valid();

            var optionStr = "";
            var districtName = $("#City_16").val();
            $("#s2id_Citys_16").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_16").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_16").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_16").val(item.Name);
                                    $("#CityID_16").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_16").html(optionStr);
                                $("#Districts_16").html("");
                                $("#District_16").val("");
                                $("#DistrictsID_16").val("");
                            });
                    }
                }
            });
            $("#Citys_16").val("");
            $("#City_16").val("");
            RemarkChange(16);
        });
        $('#Citys_16').change(function() {
            $("#CityID_16").val($(this).val());
            if ($("#Citys_16 option:selected").val() != "") {
                $("#City_16").val($("#Citys_16 option:selected").text());
            } else {
                $("#City_16").val("");
            }

            $("#City_16").valid();

            var optionStr = "";
            var districtName = $("#District_16").val();
            $("#s2id_Districts_16").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_16").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_16").val(item.Name);
                                    $("#DistrictsID_16").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_16").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_16").html("");
            $("#Districts_16").val("");
            $("#District_16").val("");
            RemarkChange(16);
        });
        $('#Districts_16').change(function() {
            if ($("#Districts_16 option:selected").val() != "") {
                $("#District_16").val($("#Districts_16 option:selected").text());
                $("#DistrictsID_16").val($(this).val());
            } else {
                $("#District_16").val("");
                $("#DistrictsID_16").val("");
            }
            RemarkChange(16);
        });

        $('#Provinces_17').change(function() {
            $("#ProvinceID_17").val($(this).val());
            if ($("#Provinces_17 option:selected").val() != "") {
                $("#Province_17").val($("#Provinces_17 option:selected").text());
            } else {
                $("#Province_17").val("");
            }

            $("#Province_17").valid();

            var optionStr = "";
            var districtName = $("#City_17").val();
            $("#s2id_Citys_17").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_17").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_17").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_17").val(item.Name);
                                    $("#CityID_17").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_17").html(optionStr);
                                $("#Districts_17").html("");
                                $("#District_17").val("");
                                $("#DistrictsID_17").val("");
                            });
                    }
                }
            });
            $("#Citys_17").val("");
            $("#City_17").val("");
            RemarkChange(17);
        });
        $('#Citys_17').change(function() {
            $("#CityID_17").val($(this).val());
            if ($("#Citys_17 option:selected").val() != "") {
                $("#City_17").val($("#Citys_17 option:selected").text());
            } else {
                $("#City_17").val("");
            }

            $("#City_17").valid();

            var optionStr = "";
            var districtName = $("#District_17").val();
            $("#s2id_Districts_17").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_17").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_17").val(item.Name);
                                    $("#DistrictsID_17").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_17").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_17").html("");
            $("#Districts_17").val("");
            $("#District_17").val("");
            RemarkChange(17);
        });
        $('#Districts_17').change(function() {
            if ($("#Districts_17 option:selected").val() != "") {
                $("#District_17").val($("#Districts_17 option:selected").text());
                $("#DistrictsID_17").val($(this).val());
            } else {
                $("#District_17").val("");
                $("#DistrictsID_17").val("");
            }
            RemarkChange(17);
        });

        $('#Provinces_18').change(function() {
            $("#ProvinceID_18").val($(this).val());
            if ($("#Provinces_18 option:selected").val() != "") {
                $("#Province_18").val($("#Provinces_18 option:selected").text());
            } else {
                $("#Province_18").val("");
            }

            $("#Province_18").valid();

            var optionStr = "";
            var districtName = $("#City_18").val();
            $("#s2id_Citys_18").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_18").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_18").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_18").val(item.Name);
                                    $("#CityID_18").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_18").html(optionStr);
                                $("#Districts_18").html("");
                                $("#District_18").val("");
                                $("#DistrictsID_18").val("");
                            });
                    }
                }
            });
            $("#Citys_18").val("");
            $("#City_18").val("");
            RemarkChange(18);
        });
        $('#Citys_18').change(function() {
            $("#CityID_18").val($(this).val());
            if ($("#Citys_18 option:selected").val() != "") {
                $("#City_18").val($("#Citys_18 option:selected").text());
            } else {
                $("#City_18").val("");
            }

            $("#City_18").valid();

            var optionStr = "";
            var districtName = $("#District_18").val();
            $("#s2id_Districts_18").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_18").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_18").val(item.Name);
                                    $("#DistrictsID_18").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_18").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_18").html("");
            $("#Districts_18").val("");
            $("#District_18").val("");
            RemarkChange(18);
        });
        $('#Districts_18').change(function() {
            if ($("#Districts_18 option:selected").val() != "") {
                $("#District_18").val($("#Districts_18 option:selected").text());
                $("#DistrictsID_18").val($(this).val());
            } else {
                $("#District_18").val("");
                $("#DistrictsID_18").val("");
            }
            RemarkChange(18);
        });

        $('#Provinces_19').change(function() {
            $("#ProvinceID_19").val($(this).val());
            if ($("#Provinces_19 option:selected").val() != "") {
                $("#Province_19").val($("#Provinces_19 option:selected").text());
            } else {
                $("#Province_19").val("");
            }

            $("#Province_19").valid();

            var optionStr = "";
            var districtName = $("#City_19").val();
            $("#s2id_Citys_19").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_19").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_19").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_19").val(item.Name);
                                    $("#CityID_19").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_19").html(optionStr);
                                $("#Districts_19").html("");
                                $("#District_19").val("");
                                $("#DistrictsID_19").val("");
                            });
                    }
                }
            });
            $("#Citys_19").val("");
            $("#City_19").val("");
            RemarkChange(19);
        });
        $('#Citys_19').change(function() {
            $("#CityID_19").val($(this).val());
            if ($("#Citys_19 option:selected").val() != "") {
                $("#City_19").val($("#Citys_19 option:selected").text());
            } else {
                $("#City_19").val("");
            }

            $("#City_19").valid();

            var optionStr = "";
            var districtName = $("#District_19").val();
            $("#s2id_Districts_19").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_19").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_19").val(item.Name);
                                    $("#DistrictsID_19").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_19").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_19").html("");
            $("#Districts_19").val("");
            $("#District_19").val("");
            RemarkChange(19);
        });
        $('#Districts_19').change(function() {
            if ($("#Districts_19 option:selected").val() != "") {
                $("#District_19").val($("#Districts_19 option:selected").text());
                $("#DistrictsID_19").val($(this).val());
            } else {
                $("#District_19").val("");
                $("#DistrictsID_19").val("");
            }
            RemarkChange(19);
        });

        $('#Provinces_20').change(function() {
            $("#ProvinceID_20").val($(this).val());
            if ($("#Provinces_20 option:selected").val() != "") {
                $("#Province_20").val($("#Provinces_20 option:selected").text());
            } else {
                $("#Province_20").val("");
            }

            $("#Province_20").valid();

            var optionStr = "";
            var districtName = $("#City_20").val();
            $("#s2id_Citys_20").find('.select2-chosen').text("请选择");
            $("#s2id_Districts_20").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Provinces_20").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#City_20").val(item.Name);
                                    $("#CityID_20").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Citys_20").html(optionStr);
                                $("#Districts_20").html("");
                                $("#District_20").val("");
                                $("#DistrictsID_20").val("");
                            });
                    }
                }
            });
            $("#Citys_20").val("");
            $("#City_20").val("");
            RemarkChange(20);
        });
        $('#Citys_20').change(function() {
            $("#CityID_20").val($(this).val());
            if ($("#Citys_20 option:selected").val() != "") {
                $("#City_20").val($("#Citys_20 option:selected").text());
            } else {
                $("#City_20").val("");
            }

            $("#City_20").valid();

            var optionStr = "";
            var districtName = $("#District_20").val();
            $("#s2id_Districts_20").find('.select2-chosen').text("请选择");
            var postData = {
                parentId: $("#Citys_20").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                    $("#District_20").val(item.Name);
                                    $("#DistrictsID_20").val(item.Id);
                                } else {
                                    optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                                }
                                $("#Districts_20").html(optionStr);
                            });
                    }
                }
            });
            $("#Districts_20").html("");
            $("#Districts_20").val("");
            $("#District_20").val("");
            RemarkChange(20);
        });
        $('#Districts_20').change(function() {
            if ($("#Districts_20 option:selected").val() != "") {
                $("#District_20").val($("#Districts_20 option:selected").text());
                $("#DistrictsID_20").val($(this).val());
            } else {
                $("#District_20").val("");
                $("#DistrictsID_20").val("");
            }
            RemarkChange(20);
        });

        ////////////////////////////////////Start Code/////////////////////////////////////////
        $('#diyProvinces_1').change(function() {
            $('#diyProvinces_1').val($(this).val());
            if ($("#diyProvinces_1 option:selected").val() != "") {
                $("#diyProvince_1").val($("#diyProvinces_1 option:selected").text());
                $("#diyProvinceID_1").val($(this).val());
            } else {
                $("#diyProvince_1").val("");
            }

            $("#diyProvince_1").valid();

            var optionStr = "";
            var districtName = $("#diyCity_1").val();
            $("#s2id_diyCitys_1").find('.select2-chosen').text("请选择");
            $("#diyCitys_1").html("");
            $("#diyCityID_1").val("");
            $("#s2id_diyDistricts_1").find('.select2-chosen').text("请选择");
            $("#diyDistricts_1").html("");
            $("#diyDistrictsID_1").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_1").val(),
                name: "Remark1",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_1").val(item.Name);
                                    $("#diyCityID_1").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_1").val(item.Name);
                                        $("#diyCityID_1").val(item.Code);
                                        $("#s2id_diyCitys_1").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 1);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_1").html(optionStr);
                                $("#diyDistricts_1").html("");
                                $("#diyDistrict_1").val("");
                                $("#diyDistrictsID_1").val("");
                            });
                    }
                }
            });
            $("#diyCitys_1").val("");
            $("#diyCity_1").val("");
            DiyRemarkChange(1);
        });

        $('#diyCitys_1').change(function() {
            $("#diyCityID_1").val($(this).val());
            if ($("#diyCitys_1 option:selected").val() != "") {
                $("#diyCity_1").val($("#diyCitys_1 option:selected").text());
            } else {
                $("#diyCity_1").val("");
            }

            $("#diyCity_1").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_1").val();
            $("#s2id_diyDistricts_1").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_1").val("");
            $("#diyDistricts_1").html("");

            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_1").val(),
                name: "Remark1",
                subcode: $("#diyCitys_1").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_1").val(item.Name);
                                    $("#diyDistrictsID_1").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_1").val(item.Name);
                                        $("#diyDistrictsID_1").val(item.Code);
                                        $("#s2id_diyDistricts_1").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(1);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_1").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_1").html("");
            $("#diyDistricts_1").val("");
            $("#diyDistrict_1").val("");
            DiyRemarkChange(1);
        });
        $('#diyDistricts_1').change(function() {
            if ($("#diyDistricts_1 option:selected").val() != "") {
                $("#diyDistrict_1").val($("#diyDistricts_1 option:selected").text());
                $("#diyDistrictsID_1").val($(this).val());
            } else {
                $("#diyDistrict_1").val("");
                $("#diyDistrictsID_1").val("");
            }
            DiyRemarkChange(1);
        });

        if ($("#diyProvinces_1").val() !== undefined) {
            diyinit($("#diyProvinces_1").val(), "diyCity", 1);
            diyinit($("#diyCitys_1").val(), "diyDistrict", 1);
        }

        $('#diyProvinces_2').change(function() {
            $('#diyProvinces_2').val($(this).val());
            if ($("#diyProvinces_2 option:selected").val() != "") {
                $("#diyProvince_2").val($("#diyProvinces_2 option:selected").text());
                $("#diyProvinceID_2").val($(this).val());
            } else {
                $("#diyProvince_2").val("");
            }

            $("#diyProvince_2").valid();

            var optionStr = "";
            var districtName = $("#diyCity_2").val();
            $("#s2id_diyCitys_2").find('.select2-chosen').text("请选择");
            $("#diyCitys_2").html("");
            $("#diyCityID_2").val("");
            $("#s2id_diyDistricts_2").find('.select2-chosen').text("请选择");
            $("#diyDistricts_2").html("");
            $("#diyDistrictsID_2").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_2").val(),
                name: "Remark2",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_2").val(item.Name);
                                    $("#diyCityID_2").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_2").val(item.Name);
                                        $("#diyCityID_2").val(item.Code);
                                        $("#s2id_diyCitys_2").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 2);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_2").html(optionStr);
                                $("#diyDistricts_2").html("");
                                $("#diyDistrict_2").val("");
                                $("#diyDistrictsID_2").val("");
                            });
                    }
                }
            });
            $("#diyCitys_2").val("");
            $("#diyCity_2").val("");
            DiyRemarkChange(2);
        });

        $('#diyCitys_2').change(function() {
            $("#diyCityID_2").val($(this).val());
            if ($("#diyCitys_2 option:selected").val() != "") {
                $("#diyCity_2").val($("#diyCitys_2 option:selected").text());
            } else {
                $("#diyCity_2").val("");
            }

            $("#diyCity_2").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_2").val();
            $("#s2id_diyDistricts_2").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_2").val("");
            $("#diyDistricts_2").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_2").val(),
                name: "Remark2",
                subcode: $("#diyCitys_2").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_2").val(item.Name);
                                    $("#diyDistrictsID_2").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_2").val(item.Name);
                                        $("#diyDistrictsID_2").val(item.Code);
                                        $("#s2id_diyDistricts_2").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(2);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_2").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_2").html("");
            $("#diyDistricts_2").val("");
            $("#diyDistrict_2").val("");
            DiyRemarkChange(2);
        });
        $('#diyDistricts_2').change(function() {
            if ($("#diyDistricts_2 option:selected").val() != "") {
                $("#diyDistrict_2").val($("#diyDistricts_2 option:selected").text());
                $("#diyDistrictsID_2").val($(this).val());
            } else {
                $("#diyDistrict_2").val("");
                $("#diyDistrictsID_2").val("");
            }
            DiyRemarkChange(2);
        });

        if ($("#diyProvinces_2").val() !== undefined) {
            diyinit($("#diyProvinces_2").val(), "diyCity", 2);
            diyinit($("#diyCitys_2").val(), "diyDistrict", 2);
        }

        $('#diyProvinces_3').change(function() {
            $('#diyProvinces_3').val($(this).val());
            if ($("#diyProvinces_3 option:selected").val() != "") {
                $("#diyProvince_3").val($("#diyProvinces_3 option:selected").text());
                $("#diyProvinceID_3").val($(this).val());
            } else {
                $("#diyProvince_3").val("");
            }

            $("#diyProvince_3").valid();

            var optionStr = "";
            var districtName = $("#diyCity_3").val();
            $("#s2id_diyCitys_3").find('.select2-chosen').text("请选择");
            $("#diyCitys_3").html("");
            $("#diyCityID_3").val("");
            $("#s2id_diyDistricts_3").find('.select2-chosen').text("请选择");
            $("#diyDistricts_3").html("");
            $("#diyDistrictsID_3").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_3").val(),
                name: "Remark3",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_3").val(item.Name);
                                    $("#diyCityID_3").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_3").val(item.Name);
                                        $("#diyCityID_3").val(item.Code);
                                        $("#s2id_diyCitys_3").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 3);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_3").html(optionStr);
                                $("#diyDistricts_3").html("");
                                $("#diyDistrict_3").val("");
                                $("#diyDistrictsID_3").val("");
                            });
                    }
                }
            });
            $("#diyCitys_3").val("");
            $("#diyCity_3").val("");
            DiyRemarkChange(3);
        });
        var changeDiyCityDefault = function(value, i) {
            $("#diyCityID_" + i).val(value);
            $("#diyCity_" + i).valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_" + i).val();
            $("#s2id_diyDistricts_" + i).find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_" + i).val("");
            $("#diyDistricts_" + i).html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_" + i).val(),
                name: "Remark" + i,
                subcode: value,
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(j, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_" + i).val(item.Name);
                                    $("#diyDistrictsID_" + i).val(item.Code);
                                } else {
                                    if (j == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_" + i).val(item.Name);
                                        $("#diyDistrictsID_" + i).val(item.Code);
                                        $("#s2id_diyDistricts_" + i).find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(i);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_" + i).html(optionStr);
                            });
                    }
                }
            });

            $("#diyDistricts_" + i).html("");
            $("#diyDistricts_" + i).val("");
            $("#diyDistrict_" + i).val("");
            DiyRemarkChange(i);
        }
        $('#diyCitys_3').change(function() {
            $("#diyCityID_3").val($(this).val());
            if ($("#diyCitys_3 option:selected").val() != "") {
                $("#diyCity_3").val($("#diyCitys_3 option:selected").text());
            } else {
                $("#diyCity_3").val("");
            }

            $("#diyCity_3").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_3").val();
            $("#s2id_diyDistricts_3").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_3").val("");
            $("#diyDistricts_3").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_3").val(),
                name: "Remark3",
                subcode: $("#diyCitys_3").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_3").val(item.Name);
                                    $("#diyDistrictsID_3").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_3").val(item.Name);
                                        $("#diyDistrictsID_3").val(item.Code);
                                        $("#s2id_diyDistricts_3").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(3);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_3").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_3").html("");
            $("#diyDistricts_3").val("");
            $("#diyDistrict_3").val("");
            DiyRemarkChange(3);
        });
        $('#diyDistricts_3').change(function() {
            if ($("#diyDistricts_3 option:selected").val() != "") {
                $("#diyDistrict_3").val($("#diyDistricts_3 option:selected").text());
                $("#diyDistrictsID_3").val($(this).val());
            } else {
                $("#diyDistrict_3").val("");
                $("#diyDistrictsID_3").val("");
            }
            DiyRemarkChange(3);
        });

        if ($("#diyProvinces_3").val() !== undefined) {
            diyinit($("#diyProvinces_3").val(), "diyCity", 3);
            diyinit($("#diyCitys_3").val(), "diyDistrict", 3);
        }

        $('#diyProvinces_4').change(function() {
            $('#diyProvinces_4').val($(this).val());
            if ($("#diyProvinces_4 option:selected").val() != "") {
                $("#diyProvince_4").val($("#diyProvinces_4 option:selected").text());
                $("#diyProvinceID_4").val($(this).val());
            } else {
                $("#diyProvince_4").val("");
                $("#diyProvinceID_4").val("");
            }

            $("#diyProvince_4").valid();

            var optionStr = "";
            var districtName = $("#diyCity_4").val();
            $("#s2id_diyCitys_4").find('.select2-chosen').text("请选择");
            $("#diyCitys_4").html("");
            $("#diyCityID_4").val("");
            $("#s2id_diyDistricts_4").find('.select2-chosen').text("请选择");
            $("#diyDistricts_4").html("");
            $("#diyDistrictsID_4").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_4").val(),
                name: "Remark4",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_4").val(item.Name);
                                    $("#diyCityID_4").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_4").val(item.Name);
                                        $("#diyCityID_4").val(item.Code);
                                        $("#s2id_diyCitys_4").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 4);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_4").html(optionStr);
                                $("#diyDistricts_4").html("");
                                $("#diyDistrict_4").val("");
                                $("#diyDistrictsID_4").val("");
                            });
                    }
                }
            });
            $("#diyCitys_4").val("");
            $("#diyCity_4").val("");
            DiyRemarkChange(4);
        });

        $('#diyCitys_4').change(function() {
            $("#diyCityID_4").val($(this).val());
            if ($("#diyCitys_4 option:selected").val() != "") {
                $("#diyCity_4").val($("#diyCitys_4 option:selected").text());
            } else {
                $("#diyCity_4").val("");
            }

            $("#diyCity_4").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_4").val();
            $("#s2id_diyDistricts_4").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_4").val("");
            $("#diyDistricts_4").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_4").val(),
                name: "Remark4",
                subcode: $("#diyCitys_4").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_4").val(item.Name);
                                    $("#diyDistrictsID_4").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_4").val(item.Name);
                                        $("#diyDistrictsID_4").val(item.Code);
                                        $("#s2id_diyDistricts_4").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(4);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_4").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_4").html("");
            $("#diyDistricts_4").val("");
            $("#diyDistrict_4").val("");
            DiyRemarkChange(4);
        });
        $('#diyDistricts_4').change(function() {
            if ($("#diyDistricts_4 option:selected").val() != "") {
                $("#diyDistrict_4").val($("#diyDistricts_4 option:selected").text());
                $("#diyDistrictsID_4").val($(this).val());
            } else {
                $("#diyDistrict_4").val("");
                $("#diyDistrictsID_4").val("");
            }
            DiyRemarkChange(4);
        });

        if ($("#diyProvinces_4").val() !== undefined) {
            diyinit($("#diyProvinces_4").val(), "diyCity", 4);
            diyinit($("#diyCitys_4").val(), "diyDistrict", 4);
        }

        $('#diyProvinces_5').change(function() {
            $('#diyProvinces_5').val($(this).val());
            if ($("#diyProvinces_5 option:selected").val() != "") {
                $("#diyProvince_5").val($("#diyProvinces_5 option:selected").text());
                $("#diyProvinceID_5").val($(this).val());
            } else {
                $("#diyProvince_5").val("");
            }

            $("#diyProvince_5").valid();

            var optionStr = "";
            var districtName = $("#diyCity_5").val();
            $("#s2id_diyCitys_5").find('.select2-chosen').text("请选择");
            $("#diyCitys_5").html("");
            $("#diyCityID_5").val("");
            $("#s2id_diyDistricts_5").find('.select2-chosen').text("请选择");
            $("#diyDistricts_5").html("");
            $("#diyDistrictsID_5").val("");

            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_5").val(),
                name: "Remark5",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_5").val(item.Name);
                                    $("#diyCityID_5").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_5").val(item.Name);
                                        $("#diyCityID_5").val(item.Code);
                                        $("#s2id_diyCitys_5").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 5);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_5").html(optionStr);
                                $("#diyDistricts_5").html("");
                                $("#diyDistrict_5").val("");
                                $("#diyDistrictsID_5").val("");
                            });
                    }
                }
            });
            $("#diyCitys_5").val("");
            $("#diyCity_5").val("");
            DiyRemarkChange(5);
        });

        $('#diyCitys_5').change(function() {
            $("#diyCityID_5").val($(this).val());
            if ($("#diyCitys_5 option:selected").val() != "") {
                $("#diyCity_5").val($("#diyCitys_5 option:selected").text());
            } else {
                $("#diyCity_5").val("");
            }

            $("#diyCity_5").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_5").val();
            $("#s2id_diyDistricts_5").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_5").val("");
            $("#diyDistricts_5").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_5").val(),
                name: "Remark5",
                subcode: $("#diyCitys_5").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_5").val(item.Name);
                                    $("#diyDistrictsID_5").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_5").val(item.Name);
                                        $("#diyDistrictsID_5").val(item.Code);
                                        $("#s2id_diyDistricts_5").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(5);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_5").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_5").html("");
            $("#diyDistricts_5").val("");
            $("#diyDistrict_5").val("");
            DiyRemarkChange(5);
        });
        $('#diyDistricts_5').change(function() {
            if ($("#diyDistricts_5 option:selected").val() != "") {
                $("#diyDistrict_5").val($("#diyDistricts_5 option:selected").text());
                $("#diyDistrictsID_5").val($(this).val());
            } else {
                $("#diyDistrict_5").val("");
                $("#diyDistrictsID_5").val("");
            }
            DiyRemarkChange(5);
        });

        if ($("#diyProvinces_5").val() !== undefined) {
            diyinit($("#diyProvinces_5").val(), "diyCity", 5);
            diyinit($("#diyCitys_5").val(), "diyDistrict", 5);
        }

        $('#diyProvinces_6').change(function() {
            $('#diyProvinces_6').val($(this).val());
            if ($("#diyProvinces_6 option:selected").val() != "") {
                $("#diyProvince_6").val($("#diyProvinces_6 option:selected").text());
                $("#diyProvinceID_6").val($(this).val());
            } else {
                $("#diyProvince_6").val("");
            }

            $("#diyProvince_6").valid();

            var optionStr = "";
            var districtName = $("#diyCity_6").val();
            $("#s2id_diyCitys_6").find('.select2-chosen').text("请选择");
            $("#diyCitys_6").html("");
            $("#diyCityID_6").val("");
            $("#s2id_diyDistricts_6").find('.select2-chosen').text("请选择");
            $("#diyDistricts_6").html("");
            $("#diyDistrictsID_6").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_6").val(),
                name: "Remark6",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_6").val(item.Name);
                                    $("#diyCityID_6").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_6").val(item.Name);
                                        $("#diyCityID_6").val(item.Code);
                                        $("#s2id_diyCitys_6").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 6);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_6").html(optionStr);
                                $("#diyDistricts_6").html("");
                                $("#diyDistrict_6").val("");
                                $("#diyDistrictsID_6").val("");
                            });
                    }
                }
            });
            $("#diyCitys_6").val("");
            $("#diyCity_6").val("");
            DiyRemarkChange(6);
        });

        $('#diyCitys_6').change(function() {
            $("#diyCityID_6").val($(this).val());
            if ($("#diyCitys_6 option:selected").val() != "") {
                $("#diyCity_6").val($("#diyCitys_6 option:selected").text());
            } else {
                $("#diyCity_6").val("");
            }

            $("#diyCity_6").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_6").val();
            $("#s2id_diyDistricts_6").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_6").val("");
            $("#diyDistricts_6").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_6").val(),
                name: "Remark6",
                subcode: $("#diyCitys_6").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_6").val(item.Name);
                                    $("#diyDistrictsID_6").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_6").val(item.Name);
                                        $("#diyDistrictsID_6").val(item.Code);
                                        $("#s2id_diyDistricts_6").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(6);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_6").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_6").html("");
            $("#diyDistricts_6").val("");
            $("#diyDistrict_6").val("");
            DiyRemarkChange(6);
        });
        $('#diyDistricts_6').change(function() {
            if ($("#diyDistricts_6 option:selected").val() != "") {
                $("#diyDistrict_6").val($("#diyDistricts_6 option:selected").text());
                $("#diyDistrictsID_6").val($(this).val());
            } else {
                $("#diyDistrict_6").val("");
                $("#diyDistrictsID_6").val("");
            }
            DiyRemarkChange(6);
        });

        if ($("#diyProvinces_6").val() !== undefined) {
            diyinit($("#diyProvinces_6").val(), "diyCity", 6);
            diyinit($("#diyCitys_6").val(), "diyDistrict", 6);
        }

        $('#diyProvinces_7').change(function() {
            $('#diyProvinces_7').val($(this).val());
            if ($("#diyProvinces_7 option:selected").val() != "") {
                $("#diyProvince_7").val($("#diyProvinces_7 option:selected").text());
                $("#diyProvinceID_7").val($(this).val());
            } else {
                $("#diyProvince_7").val("");
            }

            $("#diyProvince_7").valid();

            var optionStr = "";
            var districtName = $("#diyCity_7").val();
            $("#s2id_diyCitys_7").find('.select2-chosen').text("请选择");
            $("#diyCitys_7").html("");
            $("#diyCityID_7").val("");
            $("#s2id_diyDistricts_7").find('.select2-chosen').text("请选择");
            $("#diyDistricts_7").html("");
            $("#diyDistrictsID_7").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_7").val(),
                name: "Remark7",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_7").val(item.Name);
                                    $("#diyCityID_7").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_7").val(item.Name);
                                        $("#diyCityID_7").val(item.Code);
                                        $("#s2id_diyCitys_7").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 7);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_7").html(optionStr);
                                $("#diyDistricts_7").html("");
                                $("#diyDistrict_7").val("");
                                $("#diyDistrictsID_7").val("");
                            });
                    }
                }
            });
            $("#diyCitys_7").val("");
            $("#diyCity_7").val("");
            DiyRemarkChange(7);
        });

        $('#diyCitys_7').change(function() {
            $("#diyCityID_7").val($(this).val());
            if ($("#diyCitys_7 option:selected").val() != "") {
                $("#diyCity_7").val($("#diyCitys_7 option:selected").text());
            } else {
                $("#diyCity_7").val("");
            }

            $("#diyCity_7").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_7").val();
            $("#s2id_diyDistricts_7").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_7").val("");
            $("#diyDistricts_7").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_7").val(),
                name: "Remark7",
                subcode: $("#diyCitys_7").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_7").val(item.Name);
                                    $("#diyDistrictsID_7").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_7").val(item.Name);
                                        $("#diyDistrictsID_7").val(item.Code);
                                        $("#s2id_diyDistricts_7").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(7);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_7").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_7").html("");
            $("#diyDistricts_7").val("");
            $("#diyDistrict_7").val("");
            DiyRemarkChange(7);
        });
        $('#diyDistricts_7').change(function() {
            if ($("#diyDistricts_7 option:selected").val() != "") {
                $("#diyDistrict_7").val($("#diyDistricts_7 option:selected").text());
                $("#diyDistrictsID_7").val($(this).val());
            } else {
                $("#diyDistrict_7").val("");
                $("#diyDistrictsID_7").val("");
            }
            DiyRemarkChange(7);
        });

        if ($("#diyProvinces_7").val() !== undefined) {
            diyinit($("#diyProvinces_7").val(), "diyCity", 7);
            diyinit($("#diyCitys_7").val(), "diyDistrict", 7);
        }

        $('#diyProvinces_8').change(function() {
            $('#diyProvinces_8').val($(this).val());
            if ($("#diyProvinces_8 option:selected").val() != "") {
                $("#diyProvince_8").val($("#diyProvinces_8 option:selected").text());
                $("#diyProvinceID_8").val($(this).val());
            } else {
                $("#diyProvince_8").val("");
            }

            $("#diyProvince_8").valid();

            var optionStr = "";
            var districtName = $("#diyCity_8").val();
            $("#s2id_diyCitys_8").find('.select2-chosen').text("请选择");
            $("#diyCitys_8").html("");
            $("#diyCityID_8").val("");
            $("#s2id_diyDistricts_8").find('.select2-chosen').text("请选择");
            $("#diyDistricts_8").html("");
            $("#diyDistrictsID_8").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_8").val(),
                name: "Remark8",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_8").val(item.Name);
                                    $("#diyCityID_8").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_8").val(item.Name);
                                        $("#diyCityID_8").val(item.Code);
                                        $("#s2id_diyCitys_8").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 8);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_8").html(optionStr);
                                $("#diyDistricts_8").html("");
                                $("#diyDistrict_8").val("");
                                $("#diyDistrictsID_8").val("");
                            });
                    }
                }
            });
            $("#diyCitys_8").val("");
            $("#diyCity_8").val("");
            DiyRemarkChange(8);
        });

        $('#diyCitys_8').change(function() {
            $("#diyCityID_8").val($(this).val());
            if ($("#diyCitys_8 option:selected").val() != "") {
                $("#diyCity_8").val($("#diyCitys_8 option:selected").text());
            } else {
                $("#diyCity_8").val("");
            }

            $("#diyCity_8").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_8").val();
            $("#s2id_diyDistricts_8").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_8").val("");
            $("#diyDistricts_8").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_8").val(),
                name: "Remark8",
                subcode: $("#diyCitys_8").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_8").val(item.Name);
                                    $("#diyDistrictsID_8").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_8").val(item.Name);
                                        $("#diyDistrictsID_8").val(item.Code);
                                        $("#s2id_diyDistricts_8").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(8);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_8").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_8").html("");
            $("#diyDistricts_8").val("");
            $("#diyDistrict_8").val("");
            DiyRemarkChange(8);
        });
        $('#diyDistricts_8').change(function() {
            if ($("#diyDistricts_8 option:selected").val() != "") {
                $("#diyDistrict_8").val($("#diyDistricts_8 option:selected").text());
                $("#diyDistrictsID_8").val($(this).val());
            } else {
                $("#diyDistrict_8").val("");
                $("#diyDistrictsID_8").val("");
            }
            DiyRemarkChange(8);
        });

        if ($("#diyProvinces_8").val() !== undefined) {
            diyinit($("#diyProvinces_8").val(), "diyCity", 8);
            diyinit($("#diyCitys_8").val(), "diyDistrict", 8);
        }

        $('#diyProvinces_9').change(function() {
            $('#diyProvinces_9').val($(this).val());
            if ($("#diyProvinces_9 option:selected").val() != "") {
                $("#diyProvince_9").val($("#diyProvinces_9 option:selected").text());
                $("#diyProvinceID_9").val($(this).val());
            } else {
                $("#diyProvince_9").val("");
            }

            $("#diyProvince_9").valid();

            var optionStr = "";
            var districtName = $("#diyCity_9").val();
            $("#s2id_diyCitys_9").find('.select2-chosen').text("请选择");
            $("#diyCitys_9").html("");
            $("#diyCityID_9").val("");
            $("#s2id_diyDistricts_9").find('.select2-chosen').text("请选择");
            $("#diyDistricts_9").html("");
            $("#diyDistrictsID_9").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_9").val(),
                name: "Remark9",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_9").val(item.Name);
                                    $("#diyCityID_9").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_9").val(item.Name);
                                        $("#diyCityID_9").val(item.Code);
                                        $("#s2id_diyCitys_9").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 9);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_9").html(optionStr);
                                $("#diyDistricts_9").html("");
                                $("#diyDistrict_9").val("");
                                $("#diyDistrictsID_9").val("");
                            });
                    }
                }
            });
            $("#diyCitys_9").val("");
            $("#diyCity_9").val("");
            DiyRemarkChange(9);
        });

        $('#diyCitys_9').change(function() {
            $("#diyCityID_9").val($(this).val());
            if ($("#diyCitys_9 option:selected").val() != "") {
                $("#diyCity_9").val($("#diyCitys_9 option:selected").text());
            } else {
                $("#diyCity_9").val("");
            }

            $("#diyCity_9").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_9").val();
            $("#s2id_diyDistricts_9").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_9").val("");
            $("#diyDistricts_9").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_9").val(),
                name: "Remark9",
                subcode: $("#diyCitys_9").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_9").val(item.Name);
                                    $("#diyDistrictsID_9").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_9").val(item.Name);
                                        $("#diyDistrictsID_9").val(item.Code);
                                        $("#s2id_diyDistricts_9").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(9);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_9").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_9").html("");
            $("#diyDistricts_9").val("");
            $("#diyDistrict_9").val("");
            DiyRemarkChange(9);
        });
        $('#diyDistricts_9').change(function() {
            if ($("#diyDistricts_9 option:selected").val() != "") {
                $("#diyDistrict_9").val($("#diyDistricts_9 option:selected").text());
                $("#diyDistrictsID_9").val($(this).val());
            } else {
                $("#diyDistrict_9").val("");
                $("#diyDistrictsID_9").val("");
            }
            DiyRemarkChange(9);
        });

        if ($("#diyProvinces_9").val() !== undefined) {
            diyinit($("#diyProvinces_9").val(), "diyCity", 9);
            diyinit($("#diyCitys_9").val(), "diyDistrict", 9);
        }

        $('#diyProvinces_10').change(function() {
            $('#diyProvinces_10').val($(this).val());
            if ($("#diyProvinces_10 option:selected").val() != "") {
                $("#diyProvince_10").val($("#diyProvinces_10 option:selected").text());
                $("#diyProvinceID_10").val($(this).val());
            } else {
                $("#diyProvince_10").val("");
            }

            $("#diyProvince_10").valid();

            var optionStr = "";
            var districtName = $("#diyCity_10").val();
            $("#s2id_diyCitys_10").find('.select2-chosen').text("请选择");
            $("#diyCitys_10").html("");
            $("#diyCityID_10").val("");
            $("#s2id_diyDistricts_10").find('.select2-chosen').text("请选择");
            $("#diyDistricts_10").html("");
            $("#diyDistrictsID_10").val("");

            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_10").val(),
                name: "Remark10",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_10").val(item.Name);
                                    $("#diyCityID_10").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_10").val(item.Name);
                                        $("#diyCityID_10").val(item.Code);
                                        $("#s2id_diyCitys_10").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 10);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_10").html(optionStr);
                                $("#diyDistricts_10").html("");
                                $("#diyDistrict_10").val("");
                                $("#diyDistrictsID_10").val("");
                            });
                    }
                }
            });
            $("#diyCitys_10").val("");
            $("#diyCity_10").val("");
            DiyRemarkChange(10);
        });

        $('#diyCitys_10').change(function() {
            $("#diyCityID_10").val($(this).val());
            if ($("#diyCitys_10 option:selected").val() != "") {
                $("#diyCity_10").val($("#diyCitys_10 option:selected").text());
            } else {
                $("#diyCity_10").val("");
            }

            $("#diyCity_10").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_10").val();
            $("#s2id_diyDistricts_10").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_10").val("");
            $("#diyDistricts_10").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_10").val(),
                name: "Remark10",
                subcode: $("#diyCitys_10").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_10").val(item.Name);
                                    $("#diyDistrictsID_10").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_10").val(item.Name);
                                        $("#diyDistrictsID_10").val(item.Code);
                                        $("#s2id_diyDistricts_10").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(10);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_10").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_10").html("");
            $("#diyDistricts_10").val("");
            $("#diyDistrict_10").val("");
            DiyRemarkChange(10);
        });
        $('#diyDistricts_10').change(function() {
            if ($("#diyDistricts_10 option:selected").val() != "") {
                $("#diyDistrict_10").val($("#diyDistricts_10 option:selected").text());
                $("#diyDistrictsID_10").val($(this).val());
            } else {
                $("#diyDistrict_10").val("");
                $("#diyDistrictsID_10").val("");
            }
            DiyRemarkChange(10);
        });

        if ($("#diyProvinces_10").val() !== undefined) {
            diyinit($("#diyProvinces_10").val(), "diyCity", 10);
            diyinit($("#diyCitys_10").val(), "diyDistrict", 10);
        }

        $('#diyProvinces_11').change(function() {
            $('#diyProvinces_11').val($(this).val());
            if ($("#diyProvinces_11 option:selected").val() != "") {
                $("#diyProvince_11").val($("#diyProvinces_11 option:selected").text());
                $("#diyProvinceID_11").val($(this).val());
            } else {
                $("#diyProvince_11").val("");
            }

            $("#diyProvince_11").valid();

            var optionStr = "";
            var districtName = $("#diyCity_11").val();
            $("#s2id_diyCitys_11").find('.select2-chosen').text("请选择");
            $("#diyCitys_11").html("");
            $("#diyCityID_11").val("");
            $("#s2id_diyDistricts_11").find('.select2-chosen').text("请选择");
            $("#diyDistricts_11").html("");
            $("#diyDistrictsID_11").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_11").val(),
                name: "Remark11",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_11").val(item.Name);
                                    $("#diyCityID_11").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_11").val(item.Name);
                                        $("#diyCityID_11").val(item.Code);
                                        $("#s2id_diyCitys_11").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 11);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_11").html(optionStr);
                                $("#diyDistricts_11").html("");
                                $("#diyDistrict_11").val("");
                                $("#diyDistrictsID_11").val("");
                            });
                    }
                }
            });
            $("#diyCitys_11").val("");
            $("#diyCity_11").val("");
            DiyRemarkChange(11);
        });

        $('#diyCitys_11').change(function() {
            $("#diyCityID_11").val($(this).val());
            if ($("#diyCitys_11 option:selected").val() != "") {
                $("#diyCity_11").val($("#diyCitys_11 option:selected").text());
            } else {
                $("#diyCity_11").val("");
            }

            $("#diyCity_11").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_11").val();
            $("#s2id_diyDistricts_11").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_11").val("");
            $("#diyDistricts_11").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_11").val(),
                name: "Remark11",
                subcode: $("#diyCitys_11").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_11").val(item.Name);
                                    $("#diyDistrictsID_11").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_11").val(item.Name);
                                        $("#diyDistrictsID_11").val(item.Code);
                                        $("#s2id_diyDistricts_11").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(11);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_11").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_11").html("");
            $("#diyDistricts_11").val("");
            $("#diyDistrict_11").val("");
            DiyRemarkChange(11);
        });
        $('#diyDistricts_11').change(function() {
            if ($("#diyDistricts_11 option:selected").val() != "") {
                $("#diyDistrict_11").val($("#diyDistricts_11 option:selected").text());
                $("#diyDistrictsID_11").val($(this).val());
            } else {
                $("#diyDistrict_11").val("");
                $("#diyDistrictsID_11").val("");
            }
            DiyRemarkChange(11);
        });

        if ($("#diyProvinces_11").val() !== undefined) {
            diyinit($("#diyProvinces_11").val(), "diyCity", 11);
            diyinit($("#diyCitys_11").val(), "diyDistrict", 11);
        }

        $('#diyProvinces_12').change(function() {
            $('#diyProvinces_12').val($(this).val());
            if ($("#diyProvinces_12 option:selected").val() != "") {
                $("#diyProvince_12").val($("#diyProvinces_12 option:selected").text());
                $("#diyProvinceID_12").val($(this).val());
            } else {
                $("#diyProvince_12").val("");
            }

            $("#diyProvince_12").valid();

            var optionStr = "";
            var districtName = $("#diyCity_12").val();
            $("#s2id_diyCitys_12").find('.select2-chosen').text("请选择");
            $("#diyCitys_12").html("");
            $("#diyCityID_12").val("");
            $("#s2id_diyDistricts_12").find('.select2-chosen').text("请选择");
            $("#diyDistricts_12").html("");
            $("#diyDistrictsID_12").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_12").val(),
                name: "Remark12",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_12").val(item.Name);
                                    $("#diyCityID_12").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_12").val(item.Name);
                                        $("#diyCityID_12").val(item.Code);
                                        $("#s2id_diyCitys_12").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 12);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_12").html(optionStr);
                                $("#diyDistricts_12").html("");
                                $("#diyDistrict_12").val("");
                                $("#diyDistrictsID_12").val("");
                            });
                    }
                }
            });
            $("#diyCitys_12").val("");
            $("#diyCity_12").val("");
            DiyRemarkChange(12);
        });

        $('#diyCitys_12').change(function() {
            $("#diyCityID_12").val($(this).val());
            if ($("#diyCitys_12 option:selected").val() != "") {
                $("#diyCity_12").val($("#diyCitys_12 option:selected").text());
            } else {
                $("#diyCity_12").val("");
            }

            $("#diyCity_12").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_12").val();
            $("#s2id_diyDistricts_12").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_12").val("");
            $("#diyDistricts_12").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_12").val(),
                name: "Remark12",
                subcode: $("#diyCitys_12").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_12").val(item.Name);
                                    $("#diyDistrictsID_12").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_12").val(item.Name);
                                        $("#diyDistrictsID_12").val(item.Code);
                                        $("#s2id_diyDistricts_12").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(12);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_12").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_12").html("");
            $("#diyDistricts_12").val("");
            $("#diyDistrict_12").val("");
            DiyRemarkChange(12);
        });
        $('#diyDistricts_12').change(function() {
            if ($("#diyDistricts_12 option:selected").val() != "") {
                $("#diyDistrict_12").val($("#diyDistricts_12 option:selected").text());
                $("#diyDistrictsID_12").val($(this).val());
            } else {
                $("#diyDistrict_12").val("");
                $("#diyDistrictsID_12").val("");
            }
            DiyRemarkChange(12);
        });

        if ($("#diyProvinces_12").val() !== undefined) {
            diyinit($("#diyProvinces_12").val(), "diyCity", 12);
            diyinit($("#diyCitys_12").val(), "diyDistrict", 12);
        }

        $('#diyProvinces_13').change(function() {
            $('#diyProvinces_13').val($(this).val());
            if ($("#diyProvinces_13 option:selected").val() != "") {
                $("#diyProvince_13").val($("#diyProvinces_13 option:selected").text());
                $("#diyProvinceID_13").val($(this).val());
            } else {
                $("#diyProvince_13").val("");
            }

            $("#diyProvince_13").valid();

            var optionStr = "";
            var districtName = $("#diyCity_13").val();
            $("#s2id_diyCitys_13").find('.select2-chosen').text("请选择");
            $("#diyCitys_13").html("");
            $("#diyCityID_13").val("");
            $("#s2id_diyDistricts_13").find('.select2-chosen').text("请选择");
            $("#diyDistricts_13").html("");
            $("#diyDistrictsID_13").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_13").val(),
                name: "Remark13",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_13").val(item.Name);
                                    $("#diyCityID_13").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_13").val(item.Name);
                                        $("#diyCityID_13").val(item.Code);
                                        $("#s2id_diyCitys_13").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 13);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_13").html(optionStr);
                                $("#diyDistricts_13").html("");
                                $("#diyDistrict_13").val("");
                                $("#diyDistrictsID_13").val("");
                            });
                    }
                }
            });
            $("#diyCitys_13").val("");
            $("#diyCity_13").val("");
            DiyRemarkChange(13);
        });

        $('#diyCitys_13').change(function() {
            $("#diyCityID_13").val($(this).val());
            if ($("#diyCitys_13 option:selected").val() != "") {
                $("#diyCity_13").val($("#diyCitys_13 option:selected").text());
            } else {
                $("#diyCity_13").val("");
            }

            $("#diyCity_13").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_13").val();
            $("#s2id_diyDistricts_13").find('.select2-chosen').text("请选择");

            $("#diyDistrictsID_13").val("");
            $("#diyDistricts_13").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_13").val(),
                name: "Remark13",
                subcode: $("#diyCitys_13").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_13").val(item.Name);
                                    $("#diyDistrictsID_13").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_13").val(item.Name);
                                        $("#diyDistrictsID_13").val(item.Code);
                                        $("#s2id_diyDistricts_13").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(13);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_13").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_13").html("");
            $("#diyDistricts_13").val("");
            $("#diyDistrict_13").val("");
            DiyRemarkChange(13);
        });
        $('#diyDistricts_13').change(function() {
            if ($("#diyDistricts_13 option:selected").val() != "") {
                $("#diyDistrict_13").val($("#diyDistricts_13 option:selected").text());
                $("#diyDistrictsID_13").val($(this).val());
            } else {
                $("#diyDistrict_13").val("");
                $("#diyDistrictsID_13").val("");
            }
            DiyRemarkChange(13);
        });

        if ($("#diyProvinces_13").val() !== undefined) {
            diyinit($("#diyProvinces_13").val(), "diyCity", 13);
            diyinit($("#diyCitys_13").val(), "diyDistrict", 13);
        }

        $('#diyProvinces_14').change(function() {
            $('#diyProvinces_14').val($(this).val());
            if ($("#diyProvinces_14 option:selected").val() != "") {
                $("#diyProvince_14").val($("#diyProvinces_14 option:selected").text());
                $("#diyProvinceID_14").val($(this).val());
            } else {
                $("#diyProvince_14").val("");
            }

            $("#diyProvince_14").valid();

            var optionStr = "";
            var districtName = $("#diyCity_14").val();
            $("#s2id_diyCitys_14").find('.select2-chosen').text("请选择");
            $("#diyCitys_14").html("");
            $("#diyCityID_14").val("");
            $("#s2id_diyDistricts_14").find('.select2-chosen').text("请选择");
            $("#diyDistricts_14").html("");
            $("#diyDistrictsID_14").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_14").val(),
                name: "Remark14",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_14").val(item.Name);
                                    $("#diyCityID_14").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_14").val(item.Name);
                                        $("#diyCityID_14").val(item.Code);
                                        $("#s2id_diyCitys_14").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 14);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_14").html(optionStr);
                                $("#diyDistricts_14").html("");
                                $("#diyDistrict_14").val("");
                                $("#diyDistrictsID_14").val("");
                            });
                    }
                }
            });
            $("#diyCitys_14").val("");
            $("#diyCity_14").val("");
            DiyRemarkChange(14);
        });

        $('#diyCitys_14').change(function() {
            $("#diyCityID_14").val($(this).val());
            if ($("#diyCitys_14 option:selected").val() != "") {
                $("#diyCity_14").val($("#diyCitys_14 option:selected").text());
            } else {
                $("#diyCity_14").val("");
            }

            $("#diyCity_14").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_14").val();
            $("#s2id_diyDistricts_14").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_14").val("");
            $("#diyDistricts_14").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_14").val(),
                name: "Remark14",
                subcode: $("#diyCitys_14").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_14").val(item.Name);
                                    $("#diyDistrictsID_14").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_14").val(item.Name);
                                        $("#diyDistrictsID_14").val(item.Code);
                                        $("#s2id_diyDistricts_14").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(14);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_14").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_14").html("");
            $("#diyDistricts_14").val("");
            $("#diyDistrict_14").val("");
            DiyRemarkChange(14);
        });
        $('#diyDistricts_14').change(function() {
            if ($("#diyDistricts_14 option:selected").val() != "") {
                $("#diyDistrict_14").val($("#diyDistricts_14 option:selected").text());
                $("#diyDistrictsID_14").val($(this).val());
            } else {
                $("#diyDistrict_14").val("");
                $("#diyDistrictsID_14").val("");
            }
            DiyRemarkChange(14);
        });

        if ($("#diyProvinces_14").val() !== undefined) {
            diyinit($("#diyProvinces_14").val(), "diyCity", 14);
            diyinit($("#diyCitys_14").val(), "diyDistrict", 14);
        }

        $('#diyProvinces_15').change(function() {
            $('#diyProvinces_15').val($(this).val());
            if ($("#diyProvinces_15 option:selected").val() != "") {
                $("#diyProvince_15").val($("#diyProvinces_15 option:selected").text());
                $("#diyProvinceID_15").val($(this).val());
            } else {
                $("#diyProvince_15").val("");
            }

            $("#diyProvince_15").valid();

            var optionStr = "";
            var districtName = $("#diyCity_15").val();
            $("#s2id_diyCitys_15").find('.select2-chosen').text("请选择");
            $("#diyCitys_15").html("");
            $("#diyCityID_15").val("");
            $("#s2id_diyDistricts_15").find('.select2-chosen').text("请选择");
            $("#diyDistricts_15").html("");
            $("#diyDistrictsID_15").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_15").val(),
                name: "Remark15",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_15").val(item.Name);
                                    $("#diyCityID_15").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_15").val(item.Name);
                                        $("#diyCityID_15").val(item.Code);
                                        $("#s2id_diyCitys_15").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 15);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_15").html(optionStr);
                                $("#diyDistricts_15").html("");
                                $("#diyDistrict_15").val("");
                                $("#diyDistrictsID_15").val("");
                            });
                    }
                }
            });
            $("#diyCitys_15").val("");
            $("#diyCity_15").val("");
            DiyRemarkChange(15);
        });

        $('#diyCitys_15').change(function() {
            $("#diyCityID_15").val($(this).val());
            if ($("#diyCitys_15 option:selected").val() != "") {
                $("#diyCity_15").val($("#diyCitys_15 option:selected").text());
            } else {
                $("#diyCity_15").val("");
            }

            $("#diyCity_15").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_15").val();
            $("#s2id_diyDistricts_15").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_15").val("");
            $("#diyDistricts_15").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_15").val(),
                name: "Remark15",
                subcode: $("#diyCitys_15").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_15").val(item.Name);
                                    $("#diyDistrictsID_15").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_15").val(item.Name);
                                        $("#diyDistrictsID_15").val(item.Code);
                                        $("#s2id_diyDistricts_15").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(15);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_15").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_15").html("");
            $("#diyDistricts_15").val("");
            $("#diyDistrict_15").val("");
            DiyRemarkChange(15);
        });
        $('#diyDistricts_15').change(function() {
            if ($("#diyDistricts_15 option:selected").val() != "") {
                $("#diyDistrict_15").val($("#diyDistricts_15 option:selected").text());
                $("#diyDistrictsID_15").val($(this).val());
            } else {
                $("#diyDistrict_15").val("");
                $("#diyDistrictsID_15").val("");
            }
            DiyRemarkChange(15);
        });

        if ($("#diyProvinces_15").val() !== undefined) {
            diyinit($("#diyProvinces_15").val(), "diyCity", 15);
            diyinit($("#diyCitys_15").val(), "diyDistrict", 15);
        }

        $('#diyProvinces_16').change(function() {
            $('#diyProvinces_16').val($(this).val());
            if ($("#diyProvinces_16 option:selected").val() != "") {
                $("#diyProvince_16").val($("#diyProvinces_16 option:selected").text());
                $("#diyProvinceID_16").val($(this).val());
            } else {
                $("#diyProvince_16").val("");
            }

            $("#diyProvince_16").valid();

            var optionStr = "";
            var districtName = $("#diyCity_16").val();
            $("#s2id_diyCitys_16").find('.select2-chosen').text("请选择");
            $("#diyCitys_16").html("");
            $("#diyCityID_16").val("");
            $("#s2id_diyDistricts_16").find('.select2-chosen').text("请选择");
            $("#diyDistricts_16").html("");
            $("#diyDistrictsID_16").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_16").val(),
                name: "Remark16",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_16").val(item.Name);
                                    $("#diyCityID_16").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_16").val(item.Name);
                                        $("#diyCityID_16").val(item.Code);
                                        $("#s2id_diyCitys_16").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 16);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_16").html(optionStr);
                                $("#diyDistricts_16").html("");
                                $("#diyDistrict_16").val("");
                                $("#diyDistrictsID_16").val("");
                            });
                    }
                }
            });
            $("#diyCitys_16").val("");
            $("#diyCity_16").val("");
            DiyRemarkChange(16);
        });

        $('#diyCitys_16').change(function() {
            $("#diyCityID_16").val($(this).val());
            if ($("#diyCitys_16 option:selected").val() != "") {
                $("#diyCity_16").val($("#diyCitys_16 option:selected").text());
            } else {
                $("#diyCity_16").val("");
            }

            $("#diyCity_16").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_16").val();
            $("#s2id_diyDistricts_16").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_16").val("");
            $("#diyDistricts_16").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_16").val(),
                name: "Remark16",
                subcode: $("#diyCitys_16").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_16").val(item.Name);
                                    $("#diyDistrictsID_16").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_16").val(item.Name);
                                        $("#diyDistrictsID_16").val(item.Code);
                                        $("#s2id_diyDistricts_16").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(16);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_16").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_16").html("");
            $("#diyDistricts_16").val("");
            $("#diyDistrict_16").val("");
            DiyRemarkChange(16);
        });
        $('#diyDistricts_16').change(function() {
            if ($("#diyDistricts_16 option:selected").val() != "") {
                $("#diyDistrict_16").val($("#diyDistricts_16 option:selected").text());
                $("#diyDistrictsID_16").val($(this).val());
            } else {
                $("#diyDistrict_16").val("");
                $("#diyDistrictsID_16").val("");
            }
            DiyRemarkChange(16);
        });

        if ($("#diyProvinces_16").val() !== undefined) {
            diyinit($("#diyProvinces_16").val(), "diyCity", 16);
            diyinit($("#diyCitys_16").val(), "diyDistrict", 16);
        }

        $('#diyProvinces_17').change(function() {
            $('#diyProvinces_17').val($(this).val());
            if ($("#diyProvinces_17 option:selected").val() != "") {
                $("#diyProvince_17").val($("#diyProvinces_17 option:selected").text());
                $("#diyProvinceID_17").val($(this).val());
            } else {
                $("#diyProvince_17").val("");
            }

            $("#diyProvince_17").valid();

            var optionStr = "";
            var districtName = $("#diyCity_17").val();
            $("#s2id_diyCitys_17").find('.select2-chosen').text("请选择");
            $("#diyCitys_17").html("");
            $("#diyCityID_17").val("");
            $("#s2id_diyDistricts_17").find('.select2-chosen').text("请选择");
            $("#diyDistricts_17").html("");
            $("#diyDistrictsID_17").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_17").val(),
                name: "Remark17",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_17").val(item.Name);
                                    $("#diyCityID_17").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_17").val(item.Name);
                                        $("#diyCityID_17").val(item.Code);
                                        $("#s2id_diyCitys_17").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 17);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_17").html(optionStr);
                                $("#diyDistricts_17").html("");
                                $("#diyDistrict_17").val("");
                                $("#diyDistrictsID_17").val("");
                            });
                    }
                }
            });
            $("#diyCitys_17").val("");
            $("#diyCity_17").val("");
            DiyRemarkChange(17);
        });

        $('#diyCitys_17').change(function() {
            $("#diyCityID_17").val($(this).val());
            if ($("#diyCitys_17 option:selected").val() != "") {
                $("#diyCity_17").val($("#diyCitys_17 option:selected").text());
            } else {
                $("#diyCity_17").val("");
            }

            $("#diyCity_17").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_17").val();
            $("#s2id_diyDistricts_17").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_17").val("");
            $("#diyDistricts_17").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_17").val(),
                name: "Remark17",
                subcode: $("#diyCitys_17").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_17").val(item.Name);
                                    $("#diyDistrictsID_17").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_17").val(item.Name);
                                        $("#diyDistrictsID_17").val(item.Code);
                                        $("#s2id_diyDistricts_17").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(17);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_17").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_17").html("");
            $("#diyDistricts_17").val("");
            $("#diyDistrict_17").val("");
            DiyRemarkChange(17);
        });
        $('#diyDistricts_17').change(function() {
            if ($("#diyDistricts_17 option:selected").val() != "") {
                $("#diyDistrict_17").val($("#diyDistricts_17 option:selected").text());
                $("#diyDistrictsID_17").val($(this).val());
            } else {
                $("#diyDistrict_17").val("");
                $("#diyDistrictsID_17").val("");
            }
            DiyRemarkChange(17);
        });

        if ($("#diyProvinces_17").val() !== undefined) {
            diyinit($("#diyProvinces_17").val(), "diyCity", 17);
            diyinit($("#diyCitys_17").val(), "diyDistrict", 17);
        }

        $('#diyProvinces_18').change(function() {
            $('#diyProvinces_18').val($(this).val());
            if ($("#diyProvinces_18 option:selected").val() != "") {
                $("#diyProvince_18").val($("#diyProvinces_18 option:selected").text());
                $("#diyProvinceID_18").val($(this).val());
            } else {
                $("#diyProvince_18").val("");
            }

            $("#diyProvince_18").valid();

            var optionStr = "";
            var districtName = $("#diyCity_18").val();
            $("#s2id_diyCitys_18").find('.select2-chosen').text("请选择");
            $("#diyCitys_18").html("");
            $("#diyCityID_18").val("");
            $("#s2id_diyDistricts_18").find('.select2-chosen').text("请选择");
            $("#diyDistricts_18").html("");
            $("#diyDistrictsID_18").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_18").val(),
                name: "Remark18",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_18").val(item.Name);
                                    $("#diyCityID_18").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_18").val(item.Name);
                                        $("#diyCityID_18").val(item.Code);
                                        $("#s2id_diyCitys_18").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 18);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_18").html(optionStr);
                                $("#diyDistricts_18").html("");
                                $("#diyDistrict_18").val("");
                                $("#diyDistrictsID_18").val("");
                            });
                    }
                }
            });
            $("#diyCitys_18").val("");
            $("#diyCity_18").val("");
            DiyRemarkChange(18);
        });

        $('#diyCitys_18').change(function() {
            $("#diyCityID_18").val($(this).val());
            if ($("#diyCitys_18 option:selected").val() != "") {
                $("#diyCity_18").val($("#diyCitys_18 option:selected").text());
            } else {
                $("#diyCity_18").val("");
            }

            $("#diyCity_18").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_18").val();
            $("#s2id_diyDistricts_18").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_18").val("");
            $("#diyDistricts_18").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_18").val(),
                name: "Remark18",
                subcode: $("#diyCitys_18").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_18").val(item.Name);
                                    $("#diyDistrictsID_18").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_18").val(item.Name);
                                        $("#diyDistrictsID_18").val(item.Code);
                                        $("#s2id_diyDistricts_18").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(18);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_18").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_18").html("");
            $("#diyDistricts_18").val("");
            $("#diyDistrict_18").val("");
            DiyRemarkChange(18);
        });
        $('#diyDistricts_18').change(function() {
            if ($("#diyDistricts_18 option:selected").val() != "") {
                $("#diyDistrict_18").val($("#diyDistricts_18 option:selected").text());
                $("#diyDistrictsID_18").val($(this).val());
            } else {
                $("#diyDistrict_18").val("");
                $("#diyDistrictsID_18").val("");
            }
            DiyRemarkChange(18);
        });

        if ($("#diyProvinces_18").val() !== undefined) {
            diyinit($("#diyProvinces_18").val(), "diyCity", 18);
            diyinit($("#diyCitys_18").val(), "diyDistrict", 18);
        }

        $('#diyProvinces_19').change(function() {
            $('#diyProvinces_19').val($(this).val());
            if ($("#diyProvinces_19 option:selected").val() != "") {
                $("#diyProvince_19").val($("#diyProvinces_19 option:selected").text());
                $("#diyProvinceID_19").val($(this).val());
            } else {
                $("#diyProvince_19").val("");
            }

            $("#diyProvince_19").valid();

            var optionStr = "";
            var districtName = $("#diyCity_19").val();
            $("#s2id_diyCitys_19").find('.select2-chosen').text("请选择");
            $("#diyCitys_19").html("");
            $("#diyCityID_19").val("");
            $("#s2id_diyDistricts_19").find('.select2-chosen').text("请选择");
            $("#diyDistricts_19").html("");
            $("#diyDistrictsID_19").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_19").val(),
                name: "Remark19",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_19").val(item.Name);
                                    $("#diyCityID_19").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_19").val(item.Name);
                                        $("#diyCityID_19").val(item.Code);
                                        $("#s2id_diyCitys_19").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 19);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_19").html(optionStr);
                                $("#diyDistricts_19").html("");
                                $("#diyDistrict_19").val("");
                                $("#diyDistrictsID_19").val("");
                            });
                    }
                }
            });
            $("#diyCitys_19").val("");
            $("#diyCity_19").val("");
            DiyRemarkChange(19);
        });

        $('#diyCitys_19').change(function() {
            $("#diyCityID_19").val($(this).val());
            if ($("#diyCitys_19 option:selected").val() != "") {
                $("#diyCity_19").val($("#diyCitys_19 option:selected").text());
            } else {
                $("#diyCity_19").val("");
            }

            $("#diyCity_19").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_19").val();
            $("#s2id_diyDistricts_19").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_19").val("");
            $("#diyDistricts_19").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_19").val(),
                name: "Remark19",
                subcode: $("#diyCitys_19").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_19").val(item.Name);
                                    $("#diyDistrictsID_19").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_19").val(item.Name);
                                        $("#diyDistrictsID_19").val(item.Code);
                                        $("#s2id_diyDistricts_19").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(19);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_19").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_19").html("");
            $("#diyDistricts_19").val("");
            $("#diyDistrict_19").val("");
            DiyRemarkChange(19);
        });
        $('#diyDistricts_19').change(function() {
            if ($("#diyDistricts_19 option:selected").val() != "") {
                $("#diyDistrict_19").val($("#diyDistricts_19 option:selected").text());
                $("#diyDistrictsID_19").val($(this).val());
            } else {
                $("#diyDistrict_19").val("");
                $("#diyDistrictsID_19").val("");
            }
            DiyRemarkChange(19);
        });

        if ($("#diyProvinces_19").val() !== undefined) {
            diyinit($("#diyProvinces_19").val(), "diyCity", 19);
            diyinit($("#diyCitys_19").val(), "diyDistrict", 19);
        }

        $('#diyProvinces_20').change(function() {
            $('#diyProvinces_20').val($(this).val());
            if ($("#diyProvinces_20 option:selected").val() != "") {
                $("#diyProvince_20").val($("#diyProvinces_20 option:selected").text());
                $("#diyProvinceID_20").val($(this).val());
            } else {
                $("#diyProvince_20").val("");
            }

            $("#diyProvince_20").valid();

            var optionStr = "";
            var districtName = $("#diyCity_20").val();
            $("#s2id_diyCitys_20").find('.select2-chosen').text("请选择");
            $("#diyCitys_20").html("");
            $("#diyCityID_20").val("");
            $("#s2id_diyDistricts_20").find('.select2-chosen').text("请选择");
            $("#diyDistricts_20").html("");
            $("#diyDistrictsID_20").val("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_20").val(),
                name: "Remark20",
                subcode: "",
                level: 1
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity_20").val(item.Name);
                                    $("#diyCityID_20").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyCity_20").val(item.Name);
                                        $("#diyCityID_20").val(item.Code);
                                        $("#s2id_diyCitys_20").find('.select2-chosen').text(item.Name);

                                        changeDiyCityDefault(item.Code, 20);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyCitys_20").html(optionStr);
                                $("#diyDistricts_20").html("");
                                $("#diyDistrict_20").val("");
                                $("#diyDistrictsID_20").val("");
                            });
                    }
                }
            });
            $("#diyCitys_20").val("");
            $("#diyCity_20").val("");
            DiyRemarkChange(20);
        });

        $('#diyCitys_20').change(function() {
            $("#diyCityID_20").val($(this).val());
            if ($("#diyCitys_20 option:selected").val() != "") {
                $("#diyCity_20").val($("#diyCitys_20 option:selected").text());
            } else {
                $("#diyCity_20").val("");
            }

            $("#diyCity_20").valid();

            var optionStr = "";
            var districtName = $("#diyDistrict_20").val();
            $("#s2id_diyDistricts_20").find('.select2-chosen').text("请选择");
            $("#diyDistrictsID_20").val("");
            $("#diyDistricts_20").html("");
            var postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_20").val(),
                name: "Remark20",
                subcode: $("#diyCitys_20").val(),
                level: 2
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
                success: function(res) {
                    if (res != null && res != "") {
                        optionStr = "<option value=''>请选择</option>";
                        $.each(res.Data.List,
                            function(i, item) {
                                if (item.Name == districtName) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict_20").val(item.Name);
                                    $("#diyDistrictsID_20").val(item.Code);
                                } else {
                                    if (i == 0) {
                                        optionStr += "<option value='" +
                                            item.Code +
                                            "' selected>" +
                                            item.Name +
                                            "</option>";
                                        $("#diyDistrict_20").val(item.Name);
                                        $("#diyDistrictsID_20").val(item.Code);
                                        $("#s2id_diyDistricts_20").find('.select2-chosen').text(item.Name);
                                        DiyRemarkChange(20);
                                    } else {
                                        optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                    }
                                }
                                $("#diyDistricts_20").html(optionStr);
                            });
                    }
                }
            });
            $("#diyDistricts_20").html("");
            $("#diyDistricts_20").val("");
            $("#diyDistrict_20").val("");
            DiyRemarkChange(20);
        });
        $('#diyDistricts_20').change(function() {
            if ($("#diyDistricts_20 option:selected").val() != "") {
                $("#diyDistrict_20").val($("#diyDistricts_20 option:selected").text());
                $("#diyDistrictsID_20").val($(this).val());
            } else {
                $("#diyDistrict_20").val("");
                $("#diyDistrictsID_20").val("");
            }
            DiyRemarkChange(20);
        });

        if ($("#diyProvinces_20").val() !== undefined) {
            diyinit($("#diyProvinces_20").val(), "diyCity", 20);
            diyinit($("#diyCitys_20").val(), "diyDistrict", 20);
        }

        ////////////////////////////////////End Code//////////////////////////////////////////

        if ($("#Provinces_0").val() !== undefined) {
            init($("#Provinces_0").val(), "City", 0);
            init($("#Citys_0").val(), "District", 0);
        }

        if ($("#Provinces_1").val() !== undefined) {
            init($("#Provinces_1").val(), "City", 1);
            init($("#Citys_1").val(), "District", 1);
        }
        if ($("#Provinces_2").val() !== undefined) {
            init($("#Provinces_2").val(), "City", 2);
            init($("#Citys_2").val(), "District", 2);
        }
        if ($("#Provinces_3").val() !== undefined) {
            init($("#Provinces_3").val(), "City", 3);
            init($("#Citys_3").val(), "District", 3);
        }
        if ($("#Provinces_4").val() !== undefined) {
            init($("#Provinces_4").val(), "City", 4);
            init($("#Citys_4").val(), "District", 4);
        }
        if ($("#Provinces_5").val() !== undefined) {
            init($("#Provinces_5").val(), "City", 5);
            init($("#Citys_5").val(), "District", 5);
        }
        if ($("#Provinces_6").val() !== undefined) {
            init($("#Provinces_6").val(), "City", 6);
            init($("#Citys_6").val(), "District", 6);
        }
        if ($("#Provinces_7").val() !== undefined) {
            init($("#Provinces_7").val(), "City", 7);
            init($("#Citys_7").val(), "District", 7);
        }
        if ($("#Provinces_8").val() !== undefined) {
            init($("#Provinces_8").val(), "City", 8);
            init($("#Citys_8").val(), "District", 8);
        }
        if ($("#Provinces_9").val() !== undefined) {
            init($("#Provinces_9").val(), "City", 9);
            init($("#Citys_9").val(), "District", 9);
        }
        if ($("#Provinces_10").val() !== undefined) {
            init($("#Provinces_10").val(), "City", 10);
            init($("#Citys_10").val(), "District", 10);
        }
        if ($("#Provinces_11").val() !== undefined) {
            init($("#Provinces_11").val(), "City", 11);
            init($("#Citys_11").val(), "District", 11);
        }
        if ($("#Provinces_12").val() !== undefined) {
            init($("#Provinces_12").val(), "City", 12);
            init($("#Citys_12").val(), "District", 12);
        }
        if ($("#Provinces_13").val() !== undefined) {
            init($("#Provinces_13").val(), "City", 13);
            init($("#Citys_13").val(), "District", 13);
        }
        if ($("#Provinces_14").val() !== undefined) {
            init($("#Provinces_14").val(), "City", 14);
            init($("#Citys_14").val(), "District", 14);
        }
        if ($("#Provinces_15").val() !== undefined) {
            init($("#Provinces_15").val(), "City", 15);
            init($("#Citys_15").val(), "District", 15);
        }
        if ($("#Provinces_16").val() !== undefined) {
            init($("#Provinces_16").val(), "City", 16);
            init($("#Citys_16").val(), "District", 16);
        }
        if ($("#Provinces_17").val() !== undefined) {
            init($("#Provinces_17").val(), "City", 17);
            init($("#Citys_17").val(), "District", 17);
        }
        if ($("#Provinces_18").val() !== undefined) {
            init($("#Provinces_18").val(), "City", 18);
            init($("#Citys_18").val(), "District", 18);
        }
        if ($("#Provinces_19").val() !== undefined) {
            init($("#Provinces_19").val(), "City", 19);
            init($("#Citys_19").val(), "District", 19);
        }
        if ($("#Provinces_20").val() !== undefined) {
            init($("#Provinces_20").val(), "City", 20);
            init($("#Citys_20").val(), "District", 20);
        }
    };
    
    //编辑会员等级
    var doChangeRank = function() {
        var postData = {
            id: $("#formInfo #ID").val(),
            mallid: $("#mallID").val(),
            cardtypeid: $("#r_cardTypeID").val(),
            cardtype: $("#r_cardTypeID").find("option:selected").text()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Member/ChangeCardType"),
            success: function(res) {
                if (res !== null && res !== "") {
                    if (res.success) {
                        App.showTips(res.success ? "会员等级修改成功！" : res.Message);
                        $("#divShowRank").modal("hide");
                        if ($("#edittag").val() == "edit") {
                            mpGlobalUtils.createPageRoutePath("/Member/MallMemberDetail/" +
                                $("#formInfo #ID").val() +
                                "?mallID=" +
                                $("#mallID").val());
                        } else {
                            window.location.reload();
                        }
                    } else {
                        App.showTips(res.Message);
                    }
                }
            },
            error: function(res) {
                App.showTips('修改失败，请重试!');
            }
        });
    };

    //执行启用操作
    var changeEnabledStatus = function(id) {
        $('#divEnabled').modal('show');        
        $("#btnEnabled").unbind().bind("click",
            (function() {
                var rqData = {
                    id: id,
                    mallID: $("#mallID").val(),
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_User"),
                    success: function(res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function() {
                                    window.location.reload();
                                },
                                3000);
                        } else {
                            window.location.reload();
                        }

                    },
                    error: function(res) {
                        App.showTips('恢复失败，请重试!');
                    }
                });
            }));

        $("#btnEnabledAll").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_All?mallId=" + $("#mallID").val()),
                    success: function (res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function () {
                                window.location.reload();
                            },
                                3000);
                        } else {
                            window.location.reload();
                        }

                    },
                    error: function (res) {
                        App.showTips('恢复失败，请重试!');
                    }
                });
            }));
    };

    //执行禁用操作
    var changeDisabledStatus = function(id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind().bind("click",
            (function() {
                var rqData = {
                    id: id,
                    mallID: $("#mallID").val(),
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_User"),
                    success: function(res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        window.location.href = "/a/user/Member/UserInfoDetail?userid=" + $("#UID").val() +"&mallID=" + $("#mallID").val();
                        //window.location.reload();
                    },
                    error: function(res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
        $("#btnEnabledAll").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_All?mallId=" + $("#mallID").val()),
                    success: function (res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        window.location.href = "/a/user/Member/UserInfoDetail?userid=" + $("#UID").val() + "&mallID=" + $("#mallID").val();
                        //window.location.reload();
                    },
                    error: function (res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
    };

    var changeStatus = function() {
        var id = $("#ID").val();
        var tag = $("#memberStatus").val();
        if (tag == 1) {
            changeDisabledStatus(id);
        } else {
            changeEnabledStatus(id);
        }
    };

    function RemarkChange(i) {
        if ($("#Province_" + i).val() == undefined || $("#Province_" + i).val() == "" || $("#City_" + i).val() == undefined || $("#City_" + i).val() == "") {
            if (i > 0) {
                $("#Remark" + i).val("");
            } else {
                $("#ProvincialAreas").val("");
            }
        } else {
            var dId = $("#DistrictsID_" + i).val();
            if (dId == undefined || dId == "" || dId == "0") {
                dId = null;
            }
            var remark = '{"ProvinceID":' + $("#ProvinceID_" + i).val() + ',"CityID":' + $("#CityID_" + i).val() + ',"DistrictsID":' + dId + ',"Province":"' + $("#Province_" + i).val() + '","City":"' + $("#City_" + i).val() + '","Districts":"' + $("#District_" + i).val() + '"}';
            if (i > 0) {
                $("#Remark" + i).val(remark);
            } else {
                $("#ProvincialAreas").val(remark);
            }
        }
    }
    
    function DiyRemarkChange(i) {
        if ($("#diyProvince_" + i).val() == undefined || $("#diyProvince_" + i).val() == "") {
            if (i > 0) {
                $("#Remark" + i).val('');
            } else {
                $("#diyProvincialAreas").val('');
            }
        } else {
            var remark = '{"ProvinceID":' + $("#diyProvinceID_" + i).val() + ',"CityID":' + ($("#diyCityID_" + i).val() == undefined || $("#diyCityID_" + i).val() == "" ? 0 : $("#diyCityID_" + i).val()) + ',"DistrictsID":' + ($("#diyDistrictsID_" + i).val() == undefined || $("#diyDistrictsID_" + i).val() == "" ? 0 : $("#diyDistrictsID_" + i).val()) + ',"Province":"' + $("#diyProvince_" + i).val() + '","City":"' + $("#diyCity_" + i).val() + '","Districts":"' + $("#diyDistrict_" + i).val() + '"}';
            if (i > 0) {
                $("#Remark" + i).val(remark);
            } else {
                $("#diyProvincialAreas").val(remark);
            }
        }
    }

    var tabsClick = function(obj, type) {
        var datas = { Type: type, URL: $(obj).attr("data-url") };
        $("#tabsParameter").attr("data-data", JSON.stringify(datas));
        $("#divSaveUser").modal('show');
    };

    var ulTabsClick = function (obj) {
        var index = $(obj).attr("data-index");
        $("li[name='liTab']").removeClass("active");
        $(obj).addClass("active");
        $("div[name='divContent']").hide();
        $("#divContent" + index).show();
    }

    //积分历史列表
    var offsetTops = 1050;
    var pageIndex = 1;
    var searchBonusData = function () {
        pageIndex = pageIndex || 1;

        var rqData = "mallid=" + $('#mallID').val();
        rqData += "&uid=" + $('#UID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;

        var pageContent = $('#bonusTable').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GetBonusHistoryListByUser"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    var bonusStr = "";
                    for (var i = 0; i < res.data.length; i++) {

                        bonusStr += "<tr class='tableTheadTbodyTr'><td>"+res.data[i].MallName+"</td><td>" + res.data[i].BonusTime + "</td><td>" + res.data[i].BonusType + "</td><td>" + res.data[i].Desc + "</td><td>" + res.data[i].Bonus + "</td></tr>";
                    }

                    if (bonusStr != "") {
                        $("#bonusTable tbody").addClass("tableTbody");
                        $("#bonusTable thead").addClass("tableThead");
                        $("#bonusTable thead").addClass("tableTheadTbodyTr");
                        $("#bonusTable tbody tr").addClass("tableTheadTbodyTr");

                        $("#bonusTable").append(bonusStr);
                        //$("#bonusTable tbody").scrollTop($("#bonusTable tbody tr:last").offset().top);
                    }

                    if (res.data.length < 20) {
                        $("#bonusTable tfoot tr td").text("已加载全部数据....");
                    }

                    $("html,body").animate({ scrollTop: offsetTops }, 0);
                    $("#bonusTable tbody").animate({ scrollTop: offsetTops }, 0);

                    pageIndex += 1;
                    offsetTops += 700;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    return {
        init: function (isShop) {
            InitImgUpload();
            handleForm();
            //initDistricts();

            window.checkboxClick = checkboxClick;

            window.changeStatus = changeStatus;
            window.tabsClick = tabsClick;
            window.ulTabsClick = ulTabsClick;
            window.searchBonusData = searchBonusData;

            initIdCardMachine();
        },
    };
}();