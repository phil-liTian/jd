var config = function () {
    //表单处理
    var handForm = function () {
        //通知平安银行添加按钮 点击事件绑定
        $(document).delegate("#btn_wecloudx_add", "click", addRuleText);

        //通知平安银行删除按钮 点击事件绑定
        $(document).delegate("button[name='btn_wecloudx_delete']", "click", deleteRule);

        //通知平安银行保存按钮 点击事件绑定
        $(document).delegate("#btn_wecloudx_save", "click", save);

        initWecloudx();

        uploadFileInit();
    }

    //通知平安银行添加按钮功能
    var addRuleText = function () {
        var ruleCount = $("#div_unc_rule div[class='row']").length;
        if (ruleCount >= 20) {
            App.showTips("超出数量限制（最大 20 个）", 1500);
            return;
        }

        var rules = [{ ID: 0, RuleName: "", RuleNo: "" }];
        addBatchRule(rules);
    }

    //批量生成券模板自动补全控件
    var addBatchRule = function (rules) {
        if (rules == null || typeof (rules) == undefined) {
            return;
        }

        for (var i = 0; i < rules.length; i++) {
            wxcloundx_index = wxcloundx_index + 1;
            var rule = rules[i];
            rule.Index = wxcloundx_index;
            var ruleNameTempHtml = ruleNameTemp(rule);
            $("#div_unc_rule").append(ruleNameTempHtml);

            var inputAutoID = "#input_rule_" + wxcloundx_index;


            ruleNameAutoInit(inputAutoID);

            //赋值初始值
            $("#s2id_" + inputAutoID.replace("#", "")).find(".select2-chosen").text(getMarkup(rule));
            $(inputAutoID).next().val(rule.ID);
        }
    }

    //通知平安银行删除按钮功能
    var deleteRule = function () {
        $(this).parent().parent().remove();
    }

    //通知平安银行保存按钮功能
    var save = function () {
        if (handing) {
            App.showTips("正在处理中，请勿重复点击", 1500);
            return;
        }

        var data = getWecloudxConfigData();
        data.RuleIDs = getWecloudxRuleData();
        var saveHtml = $("#btn_wecloudx_save").html();
        $("#btn_wecloudx_save").html("保存中");

        var handing = true;
        $.ajax({
            type: "POST",
            async: true,
            url: "/UseNoticeConfig/SaveWxcloundx",
            data: data,
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功", 3000);
                } else {
                    App.showTips("保存失败：" + res.Message, 3000);
                }
            },
            complete: function () {
                handing = false;
                $("#btn_wecloudx_save").html(saveHtml);
            }
        });
    }

    //获取平安接口调用身份数据对象
    var getWecloudxConfigData = function () {
        var wecloudxData = {
            ID: $("#hidden_wecloudx_id").val(),
            NoticeType: 1,
            PubKey: $("#input_wecloudx_pubkey").val(),
            IdentityID: $("#input_wecloudx_identityid").val(),
            Url: $("#input_wecloudx_serviceurl").val()
        };

        return wecloudxData;
    }

    //获取需通知的微信券模板
    var getWecloudxRuleData = function () {
        var ids = [];
        var idInputs = $("input[name='input_hd_id']");
        if (idInputs == null || idInputs.length == 0) {
            return ids;
        }

        for (var i = 0; i < idInputs.length; i++) {
            var id = $(idInputs[i]).val();
            if (id > 0) {
                ids.push(id);
            }
        }

        return ids;
    }

    //初始化加载原有配置信息
    var initWecloudx = function () {
        var pageContent = $('#div_wecloudx');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            async: true,
            url: "/UseNoticeConfig/GetWxcloundx",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res.Data != null) {
                    $("#hidden_wecloudx_id").val(res.Data.ID);
                    //加载券模板信息
                    addBatchRule(res.Data.RuleInfos);
                    //加载接口调用身份
                    $("#input_wecloudx_pubkey").val(res.Data.PubKey);
                    $("#input_wecloudx_identityid").val(res.Data.IdentityID);
                    $("#input_wecloudx_serviceurl").val(res.Data.Url);
                }
            }
        });
    }

    //为上传文件添加事件
    var uploadFileInit = function () {
        App.uploadifile("file_wecloudx", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
            var sdata = $.parseJSON(data);
            $("#input_wecloudx_pubkey").val(sdata.KeyContent);
        },"/Service/ImportFotUtf8");
    }

    //初始化指定文本框为自动补全
    var ruleNameAutoInit = function (name) {
        $(name).select2({
            placeholder: "请输入券模板名称查询",
            minimumInputLength: 0,
            ajax: {
                type: "POST",
                url: "/Service/ruleNameAuto",
                dataType: 'json',
                data: function (key) {
                    return {
                        name: key
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.rules
                    };
                }
            },
            initSelection: function (element, callback) { },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (rule) {
                return getMarkup(rule);
            },
            formatSelection: function (rule) {
                $(name).next().val(rule.ID);
                return getMarkup(rule);
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) { return m; }
        });
    }

    //获取自动补全展示值
    var getMarkup = function (rule) {
        var markup = "";
        if (rule.RuleName != null && rule.RuleName.length > 0) {
            markup = rule.RuleName + "[" + rule.RuleNo + "]";
        }
        return markup;
    }

    return {
        init: function () {
            handForm();
        }
    }

}();