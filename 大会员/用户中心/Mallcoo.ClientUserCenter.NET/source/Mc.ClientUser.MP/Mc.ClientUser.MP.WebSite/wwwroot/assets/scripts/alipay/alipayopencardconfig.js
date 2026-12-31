﻿var Edit = function () {
    var form = $('#formInfo');
    var form1 = $('#formAliPayTemplateID');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();
    var indexNum = 100;

    function doEdit() {
        var formData = form.serializeObject();
        var pageContent = $('form');
        var openCardFieldList = [];
        //$("input[type='checkbox'][name='AliPayOpenCardField']:checked").each(function () {
        //    openCardFieldList.push($(this).val());
        //});
        $("#AliPayFieldTable tbody tr").each(function () {
            openCardFieldList.push({
                Field: $(this).attr("Data-Field"),
                IsOpenCard: $(this).find("input[type='checkbox'][name='IsOpenCard']").is(":checked"),
                IsMust: $(this).find("input[type='checkbox'][name='IsMust']").is(":checked")
            });
        });
        formData.AliPayOpenCardFieldList = openCardFieldList;
        console.log(formData);
        App.blockUI(pageContent, false);
        var postData = "formData=" + encodeURIComponent(JSON.stringify(formData));
        $.ajax({
            type: "POST",
            data: postData,
            url: "/AliPay/AliPayOpenCardConfigDoEdit?mallID=" + $("#MallID").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        var tip = $("#IsNewUi").val() == "true" ? "本页仅维护开卡参数并展示模板 ID，不创建或修改支付宝卡模板。" : "保存成功！";
                        App.showTips(res.success ? tip : res.err, 1500, function () {
                            window.location.reload();
                        });
                    }
                    else {
                        App.showTips(res.err, 5000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    function handleEdit() {

        var error1 = $('.alert-danger', form);
        var success1 = $('.alert-success', form);

        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success1.hide();
                error1.show();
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
                success1.show();
                error1.hide();
            }
        });

        $("#aEditAlipayTemplate").click(function () {
            setTemplateSectionExpanded($("#aliPayLegacyTemplate"), true);
            $(this).hide();
            $("#aSaveAlipayTemplate").show();
            $.each($("div[name='divAlipayCardTemplateID']"), function (i, value) {
                var alipayTemplateID = $(value).attr("data-AlipayCardTemplateID");
                var newRowID = indexNum = indexNum + 1;
                var alipayTemplateID_newRowID = "AlipayCardTemplateID_" + newRowID;
                $(value).html("<div class='form-group col-md-5'><input type='text' name='" + alipayTemplateID_newRowID + "' value='" + alipayTemplateID + "'  class='form-control'></div>");

                validAliPayTemplateID($(value).find("[name='" + alipayTemplateID_newRowID + "']"));
            });
        });

        bindNewLayout();

        $("#aSaveAlipayTemplate").click(function () {
            setTemplateSectionExpanded($("#aliPayLegacyTemplate"), true);
            //$(this).hide();
            var pageContent = $('#formAliPayTemplateID');

            if (form1.validate().form()) {
                App.blockUI(pageContent, false);
                var mccSnsDataList = [];
                $.each($("div[name='divAlipayCardTemplateID']"), function (i, value) {
                    mccSnsDataList.push({
                        ID: $(value).attr("data-MemberCardConfigSNSID"),
                        MemberCardConfigID: $(value).attr("data-MemberCardConfigID"),
                        RefID: $(value).find("div input").val(),
                    });
                });

                $.ajax({
                    type: "POST",
                    data: "&mallID=" + $("#MallID").val() + "&mccSnsDataList=" + encodeURIComponent(JSON.stringify(mccSnsDataList)),
                    url: "/AliPay/DoEditAlipayTemplateID",
                    success: function (res) {
                        if (res.success == true) {
                            App.showTips("支付宝卡模板ID配置提交成功！", 3000, function () {
                                App.unblockUI(pageContent);
                                window.location.reload();
                            });
                        }
                        else {
                            App.unblockUI(pageContent);
                            App.showTips(res.err);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips('处理失败，请重试!');
                    }
                });
            }
        });

    };

    //添加规则

    function bindNewLayout() {
        var root = $("#formInfo.ali-open-card-v31");
        if (!root.length) {
            return;
        }

        function syncRedirect(name, hint, urlInput) {
            var val = root.find("input[name='" + name + "']:checked").val();
            root.find(hint).toggle(val === "2");
            root.find(urlInput).toggleClass("is-visible", val === "3");
        }

        root.on("click change", "input[name='KouBeiOpenCardRedirect']", function () {
            syncRedirect("KouBeiOpenCardRedirect", "#koubeiDetailHint", "#RedirectUrl");
        });
        root.on("click change", "input[name='CloudMallOpenCardRedirect']", function () {
            syncRedirect("CloudMallOpenCardRedirect", "#cloudDetailHint", "#CloudMallRedirectUrl");
        });
        syncRedirect("KouBeiOpenCardRedirect", "#koubeiDetailHint", "#RedirectUrl");
        syncRedirect("CloudMallOpenCardRedirect", "#cloudDetailHint", "#CloudMallRedirectUrl");

        root.on("change", "#AliPayFieldTable input[name='IsOpenCard']", function () {
            if ($(this).is(":disabled")) {
                return;
            }
            if (!$(this).is(":checked")) {
                var must = $(this).closest("tr").find("input[name='IsMust']");
                must.prop("checked", false);
                if ($.uniform) {
                    $.uniform.update(must);
                }
            }
        });

    }

    function validAliPayTemplateID(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "支付宝卡模板ID不能为空" } });
    }

    function bindProjectTemplateEditor() {
        var editor = $("#aliPayProjectTemplateEditor");
        var input = editor.find("#AliPayProjectTemplateID");
        var editButton = editor.find("#aEditAlipayProjectTemplate");
        var saveButton = editor.find("#aSaveAlipayProjectTemplate");
        var feedback = editor.find("#aliPayProjectTemplateEditFeedback");
        var saving = false;
        if (!input.length || !editButton.length || !saveButton.length) {
            return;
        }

        editButton.on("click", function () {
            setTemplateSectionExpanded($("#aliPayProjectTemplate"), true);
            editButton.hide();
            saveButton.show();
            editor.find("#aliPayProjectTemplateDisplay").hide();
            input.prop("disabled", false).show().focus();
        });

        saveButton.on("click", function () {
            if (saving) {
                return;
            }
            setTemplateSectionExpanded($("#aliPayProjectTemplate"), true);
            var templateId = $.trim(input.val());
            if (!templateId || templateId.length > 256 || /[\s\x00-\x1f\x7f-\x9f]/.test(templateId)) {
                feedback.text("请输入有效的支付宝 3.1 模板 ID，最多 256 个字符，不能包含内部空白或控制字符。").show();
                input.focus();
                return;
            }
            saving = true;
            feedback.text("").hide();
            saveButton.prop("disabled", true);
            input.prop("disabled", true);
            App.blockUI(editor, false);
            $.ajax({
                type: "POST",
                url: "/AliPay/DoEditAlipayProjectTemplateID",
                data: {
                    MallID: $("#MallID").val(),
                    MemberCardConfigSNSID: editor.attr("data-record-id"),
                    ExpectedTemplateID: editor.attr("data-template-id"),
                    TemplateID: templateId,
                    UpgradeTaskID: editor.attr("data-upgrade-task-id")
                },
                success: function (res) {
                    if (res && res.success === true) {
                        window.location.reload();
                    } else {
                        feedback.text(res && (res.err || res.msg) || "保存失败，请刷新核对配置后重试。").show();
                    }
                },
                error: function () {
                    feedback.text("处理失败，请稍后重试。").show();
                },
                complete: function () {
                    saving = false;
                    saveButton.prop("disabled", false);
                    input.prop("disabled", false);
                    App.unblockUI(editor);
                }
            });
        });
    }

    function setTemplateSectionExpanded(section, expanded) {
        var toggle = section.find(".ali-template-toggle");
        toggle.attr("aria-expanded", expanded ? "true" : "false");
        toggle.find(".ali-template-toggle-label").text(expanded ? "收起" : "展开");
        toggle.find("i").toggleClass("fa-angle-down", !expanded).toggleClass("fa-angle-up", expanded);
        section.find(".ali-template-section-body").toggle(expanded);
    }

    function bindCardTemplateSections() {
        $(".ali-card-templates").on("click", ".ali-template-toggle", function () {
            var toggle = $(this);
            setTemplateSectionExpanded(toggle.closest(".ali-template-section"), toggle.attr("aria-expanded") !== "true");
        });
    }

    function bindOpenCardParameters() {
        $(".ali-open-card-parameters").each(function () {
            var root = $(this);
            var toggle = root.find(".ali-parameters-toggle");
            var body = root.find(".ali-parameters-body");
            var content = root.find(".ali-parameters-content");
            var status = root.find(".ali-parameters-status");
            var loading = false;
            var loaded = false;

            function load() {
                if (loading) return;
                loading = true;
                loaded = false;
                content.empty();
                status.removeClass("is-error").text("正在获取配置参数…");
                root.find(".ali-parameters-refresh").prop("disabled", true);
                $.ajax({
                    type: "POST",
                    url: "/AliPay/AliPayOpenCardParametersView",
                    data: { mallID: $("#MallID").val(), cardVersion: root.attr("data-card-version") },
                    success: function (res) {
                        if (typeof res === "string" && res.indexOf("ali-parameters-table") >= 0) {
                            content.html(res);
                            loaded = true;
                            status.removeClass("is-error").text("已获取配置参数");
                        } else {
                            status.addClass("is-error").text(res && res.err || "获取失败，请重新获取或刷新页面。");
                        }
                    },
                    error: function () {
                        status.addClass("is-error").text("获取失败，请稍后重新获取。");
                    },
                    complete: function () {
                        loading = false;
                        root.find(".ali-parameters-refresh").prop("disabled", false);
                    }
                });
            }

            toggle.on("click", function () {
                var expanded = toggle.attr("aria-expanded") !== "true";
                toggle.attr("aria-expanded", expanded ? "true" : "false");
                toggle.find("i").toggleClass("fa-caret-right", !expanded).toggleClass("fa-caret-down", expanded);
                body.toggle(expanded);
                if (expanded && !loaded) load();
            });
            root.on("click", ".ali-parameters-refresh", load);
            root.on("click", ".ali-parameter-copy", function () {
                var button = $(this);
                var input = button.closest("tr").find(".ali-parameter-value");
                if (loading || button.prop("disabled") || !input.val()) return;
                button.prop("disabled", true);
                function finish(copied) {
                    button.prop("disabled", false);
                    status.toggleClass("is-error", !copied).text(copied ? "参数已复制" : "自动复制失败，请选中参数手动复制");
                }
                function fallback() {
                    try {
                        input[0].focus();
                        input[0].select();
                        input[0].setSelectionRange(0, input.val().length);
                        finish(document.execCommand("copy"));
                    } catch (e) { finish(false); }
                }
                if (window.isSecureContext && navigator.clipboard && navigator.clipboard.writeText) {
                    try {
                        navigator.clipboard.writeText(input.val()).then(function () { finish(true); }, fallback);
                    } catch (e) { fallback(); }
                } else { fallback(); }
            });
            load();
        });
    }

    return {
        init: function () {
            bindCardTemplateSections();
            handleEdit();
            bindProjectTemplateEditor();
            bindOpenCardParameters();
        },
        doEdit: doEdit
    };
}();
