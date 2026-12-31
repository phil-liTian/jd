
var Edit = function () {

    var form = $('#form');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();
    var _Saving = false;
    var _marketingRules = [];

    //保存
    var doSave = function () {

        var formJson = form.serializeObject();
        formJson.ProgressBarVisible = $("#ProgressBarVisible").is(":checked");
        formJson.BottomMenuVisible = $("#BottomMenuVisible").is(":checked");
        formJson.AutoMarketingRules = _marketingRules;
        if (formJson.Content) {
            formJson.Content = encodeURIComponent(formJson.Content);
            formJson.Content = window.filterXSSVal(formJson.Content);
        }

        if (!validEx(formJson)) {
            _Saving = false;
            return;
        }

        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(formJson),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/vip/api/memberPlusPrivilegeAPI/doSave",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m === 1) {
                    App.showTips(res.e ? "保存成功！" : res.err, 1500, function () {
                        window.location.href = "/MemberPlusPrivilege/List?mallID=" + _MallID + "&groupID=" + Tools.GetParam('groupID');
                    });
                } else {
                    App.showTips(res.err, 1500, function () {
                        _Saving = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
                _Saving = false;
            }
        });
    }

    //处理表单
    var handleForm = function () {

        //photo init
        ImgUploader.Create(1, $("#divPhoto"), "Photo", 1, 60, 60, 4);
        $("#divPhoto .thumbnail").css("width", 100);
        if ($("#divPhoto").data("photo")) {
            MpTools.setPhotoVal("Photo", $("#divPhoto").data("photo"));
        }

        $("#ProgressBarVisible").change(function (e) {
            showProgressBarCount();
        });

        $("#BottomMenuVisible").change(function (e) {
            showBottomMenuNameUrl();
        });

        $("#PrivilegeType").change(function (e) {
            var vObj = showRows();
            if (vObj.Processbar) {
                showProgressBarCount();
            }
            if (vObj.Bottommenu) {
                showBottomMenuNameUrl();
            }
        });

        $("#divPageType").change(function (e) {
            var vObj = showRows();
            if (vObj.Processbar) {
                showProgressBarCount();
            }
            if (vObj.Bottommenu) {
                showBottomMenuNameUrl();
            }
        });

        $('#divAddRule').on('hidden.bs.modal', function (e) {
            $("#RuleID").val("");
            $("#RuleCost").val("");
        })

        $("#btnOK").click(function () {
            addRule();
        });

        $('#btnSave').click(function () {
            if (_Saving) {
                return;
            }
            _Saving = true;
            doSave();
        });

    }

    var showProgressBarCount = function () {
        var visible = $("#ProgressBarVisible").is(":checked");
        if (visible) {
            $("#ProgressBarCount").closest(".row").show();
        }
        else {
            $("#ProgressBarCount").closest(".row").hide();
        }
    }

    var showBottomMenuNameUrl = function () {
        var visible = $("#BottomMenuVisible").is(":checked");
        if (visible) {
            $("#BottomMenuName").closest(".row").show();
            $("#BottomMenuUrl").closest(".row").show();
        }
        else {
            $("#BottomMenuName").closest(".row").hide();
            $("#BottomMenuUrl").closest(".row").hide();
        }
    }

    var showRows = function () {
        var rightType = parseInt($("#PrivilegeType").val());
        var pageType = $("#divPageType [name=PageType]:checked").val();

        /*
        只有自运化营销没有PageType可选；
        所有权益类型都有：权益详情、底部菜单；
        进度条除了只展示类型没有，其他都有；
        只有自运化营销有 营销规则；
        外部页面地址 当pageType=2时显示；
        */
        var bPagetype = false;
        var bContent = false;
        var bProcessbar = false;
        var bBottommenu = false;
        var bThirdpageurl = false;
        var bAutomarketing = false;

        bPagetype = true;
        bContent = true;
        bBottommenu = true;
        bProcessbar = true;
        switch (rightType) {
            case 0:
                bPagetype = false;
                bContent = false;
                bBottommenu = false;
                bProcessbar = false;
                break;

            case 1://只展示
                if (pageType == 2) {
                    bContent = true;
                    bBottommenu = false;
                    bThirdpageurl = true;
                }
                bProcessbar = false;
                break;

            case 2://第三方权益
                if (pageType == 2) {
                    bContent = true;
                    bBottommenu = false;
                    bThirdpageurl = true;
                    bProcessbar = false;
                }
                break;

            case 3://智能营销
                bPagetype = false;
                bAutomarketing = true;
                break;

            default:
                break;
        }

        //show
        showEx($(".pagetype"), bPagetype);
        showEx($(".content"), bContent);
        showEx($(".processbar"), bProcessbar);
        showEx($(".bottommenu"), bBottommenu);
        showEx($(".thirdpageurl"), bThirdpageurl);
        showEx($(".automarketing"), bAutomarketing);


        var visibleObj = {
            Pagetype: bPagetype,
            Content: bContent,
            Processbar: bProcessbar,
            Bottommenu: bBottommenu,
            Thirdpageurl: bThirdpageurl,
            Automarketing: bAutomarketing,
        };
        return visibleObj;
    }

    var showEx = function (obj, visible) {
        if (visible) {
            obj.show();
        }
        else {
            obj.hide();
        }
    }

    var validEx = function (formJson) {
        var flag = false;
        var err = "";

        if (!formJson.Name || formJson.Name.length > 7) {
            err = "请输入权益名称，最多7个字!";
        }
        else if (formJson.SubName.length > 15) {
            err = "副标题最多15个字!";
        }
        else if (!formJson.Photo) {
            err = "请上传权益图标!";
        }
        else if (!formJson.SupportCardList || formJson.SupportCardList.split(',').length < 1) {
            err = "至少选择一个支持的付费会员卡级";
        }
        else {
            flag = true;
        }

        if (!flag) {
            App.showTips(err);
        }

        return flag;
    }

    var removeRule = function (i) {
        _marketingRules.splice(i, 1);
        showRules();
    }

    var beginAddRule = function () {
        $("#divAddRule").modal("show");
    }

    var confirmAddRule = function () {
        debugger
        var ruleID = $("#RuleID").val().trim();
        var ruleCost = $("#RuleCost").val().trim();
        //valid
        if (ruleID.trim().length == 0) {
            App.showTips("请填写规则id");
            return false;
        }
        if (ruleCost != "") {
            if (isNaN(ruleCost) || ruleCost <= 0 || ruleCost > 9999.99) {
                App.showTips("请输入正数，小数点后最多两位，不超过9999.99");
                return false;
            }
            else {
                var costDotArr = ruleCost.split(".");
                if (costDotArr.length > 1 && costDotArr[1].length > 2) {
                    App.showTips("请输入正数，小数点后最多两位，不超过9999.99");
                    return false;
                }
            }
        }

        _marketingRules.push({ RuleID: ruleID, Cost: ruleCost });
        showRules();
        $("#divAddRule").modal("hide");
        $("#RuleID").val("");
        $("#RuleCost").val("");
    }

    var showRules = function () {
        var html = new EJS({ text: $("#ejsRules").html() }).render({ data: _marketingRules });
        $("#AutoMarketingRules").html(html);
    }


    var initEdit = function () {
        var vObj = showRows();
        if (vObj.Processbar) {
            showProgressBarCount();
        }
        if (vObj.Bottommenu) {
            showBottomMenuNameUrl();
        }

        //marketing rules
        _marketingRules = ($("#RulesJson").val() ? JSON.parse($("#RulesJson").val()) : []) || [];
        showRules();
    }

    return {
        init: function () {
            handleForm();
            initEdit();
        },
        removeRule: removeRule,
        beginAddRule: beginAddRule,
        confirmAddRule: confirmAddRule,

    };
}();