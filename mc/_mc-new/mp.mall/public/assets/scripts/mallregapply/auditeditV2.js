var AuditEditV2 = function () {
    var form = $('#formInfo2');

    var LoadAdvancedConfig = function () {
        var rqData = "mid=" + $("#MallID").val();
        var pageContent = $('#advancedconfig');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/Mall/AuditConfig",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#advancedconfig").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("页面加载失败!");
            }
        });
    }

    //保存
    var saveInfo = function (state) {
        if (form.validate().form()) {
            var pageContent = $('form');
            //App.blockUI(pageContent, false);
            var formJson = form.serializeObject();
            formJson.AreaID = $("#AreaID").val();
            formJson.AreaName = $("#AreaID option:selected").text();
            formJson.CityAreaID = $("#AreaID").val() != 3 ? "" : $("#CityAreaID").val();
            formJson.CityAreaName = $("#AreaID").val() != 3 ? "" : ($("#CityAreaID").val() == "" ? "" : $("#CityAreaID option:selected").text());
            formJson.GroupID = !!$("#GroupID").val() ? $("#GroupID").val().split("_")[0] : $("#GroupID").val();
            formJson.MemberBonusOrMemberPoolID = !!$("#MemberBonusOrMemberPoolID").val() ? $("#MemberBonusOrMemberPoolID").val().split("_")[0] : $("#MemberBonusOrMemberPoolID").val();
            console.log(formJson);
            //GroupBonusType

            var data = {
                mid: $("#MallID").val(),
                auditAdvice: $("#AuditAdvice").val(),
                applyState: state,
                param: formJson
            };

            $.ajax({
                type: "POST",
                data: data,
                url: "/MallRegApply/SaveAuditInfo",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("提交成功！", 1500, function () {
                                setTimeout(function () {
                                    JumpUrl("/MallRegApply/List");
                                });
                            })
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("提交失败，请重试!");
                }
            });
        }
    }

    var getMallApply = function () {
        var data = {
            id: $("#ID").val()
        };

        $.ajax({
            type: "POST",
            data: data,
            url: "/MallRegApply/GetMallApply",
            success: function (res) {
                if (res != null && res != "") {
                    //debugger
                    if (res.success == true && res.mallApply != null) {
                        var mallApply = res.mallApply;
                        if (mallApply.ProjectType == 1) {//单项目
                            $("#GroupCRMTypeStyle").show();
                            if (mallApply.CRMType == 4 || mallApply.CRMType == 5 || mallApply.CRMType == 2) {
                                $("#PrivateCRMMallIDStyle").show();
                            }
                            if (mallApply.CRMType == 4 || mallApply.CRMType == 5) {
                                $("#PrivateGroupCodeStyle").show();
                            }
                        } else if (mallApply.ProjectType == 2) {//集团项目
                            if (!!mallApply.GroupID && mallApply.GroupID == -1) {//新增
                                $("#AddGroupNameStyle").show();
                                $("#GroupCRMTypeStyle").show();
                                $("#GroupCRMTypeValue1").hide(); //云单项目不可点击
                                $("#GroupCRMTypeValue2").css({ "margin-left": "-21px" });
                                //$("input[name='GroupCRMType']:checked").attr("checked", false);//清空值

                                if (mallApply.CRMType == 3) {
                                    $("#UserBusinessMemberBonusPoolNameStyle").show();
                                } else if (mallApply.CRMType == 4) {
                                    $("#UserBusinessMemberBonusPoolNameStyle").show();
                                    $("#PrivateCRMMallIDStyle").show();
                                } else if (mallApply.CRMType == 5) {
                                    if (mallApply.GroupBonusType == 1) {
                                        $("#UserBusinessMemberBonusPoolNameStyle").show();
                                        $("#PrivateCRMMallIDStyle").show();
                                    } else if (mallApply.GroupBonusType == 2) {
                                        $("#BusinessTypeStyle").show();
                                        if (mallApply.BusinessPoolType == 1) {
                                            $("#UserBusinessMemberBonusPoolNameStyle").show();
                                            $("#PrivateCRMMallIDStyle").show();
                                        } else if (mallApply.BusinessPoolType == 2) {
                                            $("#UserBusinessMemberPoolNameStyle").show();
                                            $("#UserBusinessBonusPoolNameStyle").show();
                                            $("#PrivateCRMMallIDStyle").show();
                                        }

                                    } else if (mallApply.GroupBonusType == 3) {
                                        $("#UserBusinessMemberBonusPoolNameStyle").show();
                                        $("#PrivateCRMMallIDStyle").show();
                                    }
                                } else if (mallApply.CRMType == 2) {
                                    $("#UserBusinessMemberBonusPoolNameStyle").show();
                                    $("#PrivateCRMMallIDStyle").show();
                                }


                            } else {//选择集团
                                $("#DescStyle").hide();
                                if (mallApply.GroupIDType == 3) {
                                    $("#MemberBonusPoolIDStyle").show();
                                } else if (mallApply.GroupIDType == 4) {
                                    $("#MemberBonusPoolIDStyle").show();
                                    $("#PrivateCRMMallIDStyle").show();
                                } else if (mallApply.GroupIDType == 5) {
                                    if (mallApply.GroupIDBonusType == 1) {
                                        $("#MemberBonusPoolIDStyle").show();
                                        $("#PrivateCRMMallIDStyle").show();
                                    } else if (mallApply.GroupIDBonusType == 2) {
                                        $("#MemberBonusOrMemberPoolIDStyle").show();
                                        if (mallApply.MemberBonusOrMemberPoolID == 1) {
                                            $("#PrivateCRMMallIDStyle").show();
                                        } else if (mallApply.MemberBonusOrMemberPoolID == 2) {
                                            $("#BonusPoolIDStyle").show();
                                            $("#PrivateCRMMallIDStyle").show();
                                        }
                                    } else if (mallApply.GroupIDBonusType == 3) {
                                        //$("#UserBusinessMemberBonusPoolNameStyle").show();
                                        $("#PrivateCRMMallIDStyle").show();
                                    }
                                } else if (mallApply.GroupIDType == 2) {
                                    $("#MemberBonusPoolIDStyle").show();
                                    $("#PrivateCRMMallIDStyle").show();
                                }

                            }
                        }
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("查询数据失败!");
            }
        });
    }

    var TabPageClick = function (index) {
        for (var i = 0; i <= index; i++) {
            $('#AddLi' + i).addClass("active");
        }
        for (var i = (index + 1); i < 4; i++) {
            $('#AddLi' + i).removeClass();
        }
    }
    var findExamineHistory = function () {
        $("#divExamineHistory").modal('show');
    }

    //选择 项目类型
    var selectProjectType = function (type) {
        if (type == 1) {
            $("#GroupCRMTypeValue1").show(); //云单项目可点击
            $("#GroupCRMTypeValue2").css({ "margin-left": "0px" });

            $("#GroupCRMTypeStyle").show();
            $("#DescStyle").show();
            $("#GroupIDStyle").hide()
            $(".ProjectType2").hide();//集团项目内容全隐藏

        } else if (type == 2) {
            $('#GroupID').val(null).trigger("change");//集团重置
            $("#GroupCRMTypeValue1").hide(); //云单项目不可点击
            $("#GroupCRMTypeValue2").css({ "margin-left": "-21px" });
            $(".ProjectType2").hide();
            $("#GroupCRMTypeStyle").hide();
            $("#GroupIDStyle").show()
        }

    }
    //选择 集团CRM类型
    var selectGroupCRMType = function (type) {
        if ($("input[name='ProjectType']:checked").val() == "1") {//单项目
            if (type == 1 || type == 3) {
                $("#PrivateCRMMallIDStyle").hide();
                $("#PrivateGroupCodeStyle").hide();

            } else if (type == 4 || type == 5) {
                $("#PrivateCRMMallIDStyle").show();
                $("#PrivateGroupCodeStyle").show();

            }
            else {
                $("#PrivateCRMMallIDStyle").show();
                $("#PrivateGroupCodeStyle").hide();

            }
        } else if ($("input[name='ProjectType']:checked").val() == "2") {//集团项目
            if (type == 3) {
                $("#PrivateGroupCodeStyle").hide();
                $("#GroupBonusTypeStyle").hide();
                $("#UserBusinessMemberBonusPoolNameStyle").show();
                $("#PrivateCRMMallIDStyle").hide();
                $("#BusinessTypeStyle").hide();
                $("#UserBusinessMemberPoolNameStyle").hide();
                $("#UserBusinessBonusPoolNameStyle").hide();
            } else if (type == 4) {
                $("#PrivateGroupCodeStyle").show();
                $("#GroupBonusTypeStyle").hide();
                $("#UserBusinessMemberBonusPoolNameStyle").show();
                $("#PrivateCRMMallIDStyle").show();
                $("#BusinessTypeStyle").hide();
                $("#UserBusinessMemberPoolNameStyle").hide();
                $("#UserBusinessBonusPoolNameStyle").hide();
            } else if (type == 5) {
                $("#PrivateGroupCodeStyle").show();
                $("#GroupBonusTypeStyle").show();
                $("#UserBusinessMemberBonusPoolNameStyle").hide();
                $("#PrivateCRMMallIDStyle").hide();
                $.uniform.update($("input[name='GroupBonusType']:checked").attr("checked", false));
            
            } else if (type == 2) {
                $("#PrivateGroupCodeStyle").hide();
                $("#GroupBonusTypeStyle").hide();
                $("#UserBusinessMemberBonusPoolNameStyle").show();
                $("#PrivateCRMMallIDStyle").show();
                $("#BusinessTypeStyle").hide();
                $("#UserBusinessMemberPoolNameStyle").hide();
                $("#UserBusinessBonusPoolNameStyle").hide();
            }
        }

    }

    var getUserBusinessPool = function (groupID) {
        var data = {
            groupID: groupID
        };

        $.ajax({
            type: "POST",
            data: data,
            url: "/MallRegApply/getUserBusinessPoolByGroupID",
            success: function (res) {
                if (res != null && res != "") {
                    var optionStr1 = "<option value=''>选择会员池</option>";
                    var optionStr2 = "<option value=''>选择积分池</option>";
                    var optionStr3 = "<option value=''>选择会员积分池</option>";
                    var optionStr4 = "<option value=''>选择会员池(会员积分池)</option>";
                    if (res.success == true && res.userBusinessPoolList != null && res.userBusinessPoolList.length > 0) {
                        //会员池
                        $.each(res.userBusinessPoolList.filter(t => t.BusinessType == 1), function (i, item) {
                            optionStr1 += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        });

                        //积分池
                        $.each(res.userBusinessPoolList.filter(t => t.BusinessType == 2), function (i, item) {
                            optionStr2 += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        });

                        //会员积分池
                        $.each(res.userBusinessPoolList.filter(t => t.BusinessType == 3), function (i, item) {
                            optionStr3 += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        });

                        //会员池或会员积分池
                        $.each(res.userBusinessPoolList.filter(t => t.BusinessType == 1 || t.BusinessType == 3), function (i, item) {
                            optionStr4 += "<option value='" + item.ID + "_" + item.BusinessType + "'>" + item.Name + "</option>";
                        });
                    }
                    $('#UserBusinessMemberPoolID').val(null).trigger("change");
                    $("#UserBusinessMemberPoolID").html(optionStr1);

                    $('#UserBusinessBonusPoolID').val(null).trigger("change");
                    $("#UserBusinessBonusPoolID").html(optionStr2);

                    $('#UserBusinessMemberBonusPoolID').val(null).trigger("change");
                    $("#UserBusinessMemberBonusPoolID").html(optionStr3);

                    $('#MemberBonusOrMemberPoolID').val(null).trigger("change");
                    $("#MemberBonusOrMemberPoolID").html(optionStr4);
                }
            },
            error: function (res) {
                App.showTips("查询数据失败!");
            }
        });

    }

    //选择 集团
    var selectGroupID = function () {
        var groupID = $("#GroupID").val().split("_")[0];
        var groupCRMType = $("#GroupID").val().split("_")[1];
        var groupBonusType = $("#GroupID").val().split("_")[2];

        $(".ProjectType2").hide();
        $("#GroupIDStyle").show()

        if (groupID == "-1") {
            $("#GroupCRMTypeStyle").show();
            $("#AddGroupNameStyle").show();
            $("#DescStyle").show();
            $.uniform.update($("input[name='GroupCRMType']:checked").attr("checked", false));
        } else if (!groupID) {
            $("#GroupCRMTypeStyle").hide();
            $("#AddGroupNameStyle").hide();

        } else {
            $("#GroupCRMTypeStyle").hide();
            $("#AddGroupNameStyle").hide();
            $("#DescStyle").hide();
            $("#Desc").val("");
            getUserBusinessPool(groupID);
        }
   
        if (groupCRMType == "3") {
            $("#MemberBonusPoolIDStyle").show();
            $("#PrivateCRMMallIDStyle").hide();
            $("#MemberBonusOrMemberPoolIDStyle").hide();
        } else if (groupCRMType == "4") {
            $("#MemberBonusPoolIDStyle").show();
            $("#PrivateCRMMallIDStyle").show();
            $("#MemberBonusOrMemberPoolIDStyle").hide();
        } else if (groupCRMType == "5") {
            if (groupBonusType == "1") {
                $("#MemberBonusPoolIDStyle").show();
                $("#PrivateCRMMallIDStyle").show();
                $("#MemberBonusOrMemberPoolIDStyle").hide();
            } else if (groupBonusType == "2") {
                $("#MemberBonusPoolIDStyle").hide();
                $("#MemberBonusOrMemberPoolIDStyle").show();//会员池(会员积分池)
                $('#MemberBonusOrMemberPoolID').val(null).trigger("change");
                $("#PrivateCRMMallIDStyle").hide();

            } else if (groupBonusType == "3") {
                $("#MemberBonusPoolIDStyle").hide();
                $("#PrivateCRMMallIDStyle").show();
                $("#MemberBonusOrMemberPoolIDStyle").hide();
            }

        } else if (groupCRMType == "2") {
            $("#MemberBonusPoolIDStyle").show();
            $("#PrivateCRMMallIDStyle").show();
            $("#MemberBonusOrMemberPoolIDStyle").hide();
        }

    }

    //会员积分池或会员池
    var selectMemberBonusOrMemberPoolID = function () {
        var businessType = $("#MemberBonusOrMemberPoolID").val().split("_")[1];
        if (businessType == "3") {
            $("#BonusPoolIDStyle").hide();
            $("#PrivateCRMMallIDStyle").show();
        }
        else if (businessType == "1") {
            $("#BonusPoolIDStyle").show();
            $("#PrivateCRMMallIDStyle").show();

        }
    }

    var selectGroupBonusType = function (type) {
        if (type == 1 || type == 3) {
            $("#UserBusinessMemberBonusPoolNameStyle").show();
            $("#PrivateCRMMallIDStyle").show();
            $("#BusinessTypeStyle").hide();
            $("#UserBusinessMemberPoolNameStyle").hide();
            $("#UserBusinessBonusPoolNameStyle").hide();
        } else if (type == 2) {
            $("#UserBusinessMemberBonusPoolNameStyle").hide();
            $("#PrivateCRMMallIDStyle").hide();
            $("#BusinessTypeStyle").show();
            $.uniform.update($("input[name='BusinessPoolType']:checked").attr("checked", false));
        }
    }

    //业务池类型
    var selectBusinessType = function (type) {
        var groupID = $("#GroupID").val().split("_")[0];
        if (groupID == -1) {
        }

        if (type == 1) {
            $("#UserBusinessMemberBonusPoolNameStyle").show();
            $("#UserBusinessMemberPoolNameStyle").hide();
            $("#UserBusinessBonusPoolNameStyle").hide();
            $("#PrivateCRMMallIDStyle").show();
        } else if (type == 2) {
            $("#UserBusinessMemberBonusPoolNameStyle").hide();
            $("#UserBusinessMemberPoolNameStyle").show();
            $("#UserBusinessBonusPoolNameStyle").show();
            $("#PrivateCRMMallIDStyle").show();
        }
    }

    var createUserBusinessPool = function () {
        var groupID = $("#GroupID").val().split("_")[0];
        if (!!groupID && groupID != -1) {
            var url = Menu.siteUrl + "ProjectConfig/GroupBusinessPoolEdit?gId=" + groupID
            window.open(url);
        }


    }

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            },
            errorPlacement: function (error, element) {
                if (element.is(":radio") || element.is(":checkbox")) {
                    error.appendTo(element.parent().parent().parent().parent());
                } else {
                    error.appendTo(element.parent());//默认，这个必须些，不写会影响其他样式问题
                }
            }



        });
    }


    return {
        //main function to initiate the module
        init: function () {
            LoadAdvancedConfig();
            handleBasicInfo();
            getMallApply();
            $("#btnAudit").click(function () {
                if ($("#ApplyState").val() == 3) {
                    if (!$("#AreaID").val()) {
                        App.showTips("请选择运营区域!");
                        return;
                    } else if ($("#AreaID").val() == 3 && !$("#CityAreaID").val()) {
                        App.showTips("请选择运营片区!");
                        return;
                    }
                } else if ($("#ApplyState").val() == 4 && !$("#ProjectManager").val()) {
                    App.showTips("请填写项目经理!");
                    return;
                }
                else if ($("#ApplyState").val() == 5 && !$("#CustomerManager").val()) {
                    App.showTips("请填写客户经理!");
                    return;
                }

                if ($("#ApplyState").val() == 4 || $("#ApplyState").val() == 5) {

                    if (!$("input[name='ProjectType']:checked").val()) {
                        App.showTips("请选择项目类型!");
                        return;
                    }
                    if ($("input[name='ProjectType']:checked").val() == "1") {
                        if (!$("input[name='GroupCRMType']:checked").val()) {
                            App.showTips("请选择集团CRM类型!");
                            return;
                        }

                    } else if ($("input[name='ProjectType']:checked").val() == "2") {
                        if (!$("#GroupID").val()) {
                            App.showTips("请选择所属集团!");
                            return;
                        }
                        var groupID = $("#GroupID").val().split("_")[0];
                        var groupCRMType = $("#GroupID").val().split("_")[1];
                        var groupBonusType = $("#GroupID").val().split("_")[2];
                        if ((groupCRMType == 3 || groupCRMType == 4 || groupCRMType == 2) && !$("#UserBusinessMemberBonusPoolID").val()) {
                            App.showTips("请选择会员积分池!");
                            return;
                        }
                        if (groupID != -1) {
                            if (groupCRMType == 5) {
                                if (groupBonusType == 1 && !$("#UserBusinessMemberBonusPoolID").val()) {
                                    App.showTips("请选择会员积分池!");
                                    return;
                                } else if (groupBonusType == 2) {
                                    if (!$("#MemberBonusOrMemberPoolID").val()) {
                                        App.showTips("请选择会员池(会员积分池)!");
                                        return;
                                    }
                                    var businessType = $("#MemberBonusOrMemberPoolID").val().split("_")[1];
                                    if (businessType == 1 && !$("#UserBusinessBonusPoolID").val()) {
                                        App.showTips("请选择积分池!");
                                        return;
                                    }
                                }
                            }
                        } else {
                            
                            if (!$("#AddGroupName").val()) {
                                App.showTips("请输入新增集团名称!");
                                return;
                            }
                            if (!$("input[name='GroupCRMType']:checked").val() || $("input[name='GroupCRMType']:checked").val()=="1") {
                                App.showTips("请选择集团CRM类型!");
                                return;
                            }
                            var groupCRMType = $("input[name='GroupCRMType']:checked").val();
                            if (groupCRMType == 3 || groupCRMType == 4 || groupCRMType == 2) {
                                if (!$("#UserBusinessMemberBonusPoolName").val()) {
                                    App.showTips("请输入会员积分池名称!");
                                    return;
                                }
                            } else if (groupCRMType == 5) {
                                if (!$("input[name='GroupBonusType']:checked").val()) {
                                    App.showTips("请选择集团会员积分模式!");
                                    return;
                                }
                                if ($("input[name='GroupBonusType']:checked").val() == 1 || $("input[name='GroupBonusType']:checked").val() == 1) {
                                    if (!$("#UserBusinessMemberBonusPoolName").val()) {
                                        App.showTips("请会员积分池名称!");
                                        return;
                                    }
                                } else if ($("input[name='GroupBonusType']:checked").val() == 2) {
                                    if (!$("input[name='BusinessPoolType']:checked").val()) {
                                        App.showTips("请选择业务池模式!");
                                        return;
                                    }
                                    if ($("input[name='BusinessPoolType']:checked").val() == 1) {
                                        if (!$("#UserBusinessMemberBonusPoolName").val()) {
                                            App.showTips("请输入会员积分池名称!");
                                            return;
                                        }
                                    } else if ($("input[name='BusinessPoolType']:checked").val() == 2) {
                                        if (!$("#UserBusinessMemberPoolName").val()) {
                                            App.showTips("请输入会员池名称!");
                                            return;
                                        }
                                        if (!$("#UserBusinessBonusPoolName").val()) {
                                            App.showTips("请输入积分池名称!");
                                            return;
                                        }

                                    }
                                }
                            }
                        }
                    }

                }


                if (confirm("确认审核通过？")) {
                    var status = "";
                    if (!!$("#ApplyState").val()) {
                        switch ($("#ApplyState").val()) {
                            case "3":
                                status = 4;
                                break;
                            case "4":
                                status = 5;
                                break;
                            case "5":
                                status = 2;
                                break;
                            default:
                        }
                        saveInfo(status);
                    } else {
                        App.showTips("未获取到项目状态");
                        return;
                    }

                }
            });
            $("#btnReject").click(function () {
                saveInfo(1);//驳回
            });
            $("#btnEdit").click(function () {
                if (!!Tools.GetParam("status") && !!$("#ID").val()) {
                    JumpUrl("/MallRegApply/ApplyInfoEditV2/" + $("#ID").val() + "?status=" + Tools.GetParam("status"));
                }

            });
            $('#AreaID').change(function () {
                if ($("#AreaID").val() == "3") {
                    $("#cityArea").show();
                } else {
                    $("#cityArea").hide();
                }

            });
            if (!!Tools.GetParam("isLook") && Tools.GetParam("isLook") == "1") {
                $("#examine").hide();
                $("#formInfo2 *").attr("disabled", "disabled");
                $("#title").text("查看工单")
            }
            var page = 0;
            switch ($("#ApplyState").val()) {
                case "3":
                    page = 0;
                    break;
                case "4":
                    page = 1;
                    break;
                case "5":
                    page = 2;
                    break;
                case "2":
                    page = 4;
                    break;
                default:
            }
            TabPageClick(page);


        },
        findExamineHistory: findExamineHistory,
        selectProjectType: selectProjectType,
        selectGroupCRMType: selectGroupCRMType,
        selectGroupID: selectGroupID,
        selectMemberBonusOrMemberPoolID: selectMemberBonusOrMemberPoolID,
        selectGroupBonusType: selectGroupBonusType,
        selectBusinessType: selectBusinessType,
        createUserBusinessPool: createUserBusinessPool
    };

}();