var xheditor_Content, xheditor_PrivacyContent, xheditor_DiyContent
var List = function () {
    var formConfig = $('#formConfig');
    var form = $('#formInfo');

    var postData = function () {
        var formData = formConfig.serializeObject();
        var isOpen = formData.IsOpenUserAgreement == "on";
        if (isOpen && $("#curAgreementID").val() == "0") {
            App.showTips("未设置用户注册协议！");
            return;
        }

        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                id: formData.ID ? Number(formData.ID) : 0,
                groupId: formData.GroupID ? Number(formData.GroupID) : 0,
                isOpenUserAgreement: isOpen
            }),
            url: "/api/mp/GroupAgreement/DoUserAgreementConfigSave",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.m === 1) {
                        App.showTips("保存成功！", 1500, function () {
                            window.location.reload();
                        });
                    } else {
                        App.showTips(res.e || "保存失败");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mgroupId=" + $('#GroupID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/GroupAgreement/GroupUserAgreementListView?mgroupId=" + App.getQueryStringByName('mgroupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#GroupUserAgreementListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        $('#list').html(strHtml);
                        
                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "searchData({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#list').html(res);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    $('#divUserAgreement').on('hide.bs.modal', function () {
        $('#AgreementContent').xheditor(false)
        $('#PrivacyAgreementContent').xheditor(false)
        $('#AgreementDiyContent').xheditor(false)
    })
    var addContent = function (elem) {
        form.validate().resetForm();
        $("#AgreementName").closest(".has-error").removeClass("has-error");
        $("#PrivacyAgreementName").closest(".has-error").removeClass("has-error");
        $("#AgreementVersionName").closest(".has-error").removeClass("has-error");
        $("#divUserAgreement").modal("show");
        //$(".tooltips").tooltip();
        //jQuery('.tooltips').tooltip({ html: true, container: $('form') });
        xheditor_Content = $('#AgreementContent').xheditor({
            tools: 'skin1',
            width: '720px',
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
        });

        xheditor_PrivacyContent = $('#PrivacyAgreementContent').xheditor({
            tools: 'skin1',
            width: '720px',
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
        });

        xheditor_DiyContent = $('#AgreementDiyContent').xheditor({
            tools: 'Bold,Italic,Link,Unlink',
            width: '720px',
            height: '80px',
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
        });

        if (elem == undefined) {//新增
            $("#divUAV1").show();
            $("#divUAV2").hide();
            $("#formInfo #ID").val("0");
            $("#AgreementVersionName").val("");
            $("#AgreementName").val("");
            $("#PrivacyAgreementName").val("");
            $("#AgreementDiyContent").val("");
            $("#contentTips").text("用户注册协议");
            $("#privacyContentTips").text("用户隐私政策");
            $("input[type='radio'][name='AgreementShowType']").attr("checked", false);
            $("input[type='radio'][name='AgreementShowType']").parent("span").removeClass("checked");
            $("input[type='radio'][name='AgreementShowType']:eq(0)").attr("checked", true);
            $("input[type='radio'][name='AgreementShowType']:eq(0)").parent("span").addClass("checked");
            $("#AgreementName").rules("remove");
            $("#AgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
            $("#AgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
            $("#PrivacyAgreementName").rules("remove");
            $("#PrivacyAgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
            $("#PrivacyAgreementContent").xheditor().setSource("");
            $("#IsForcedConfirmation").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#IsForcedConfirmation").attr("checked", false);
            $.uniform.update($("#IsDefultChecked").attr("checked", false));
            $("#IsPrivacy").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#IsPrivacy").attr("checked", false);
        } else {
            $("input[type='radio'][name='AgreementShowType']").attr("checked", false);
            $("input[type='radio'][name='AgreementShowType']").parent("span").removeClass("checked");
            var editTr = $(elem).parent("td").parent("tr");
            var isEnable = $(editTr).attr("data-isEnable");
            if (isEnable == "True") {
                $("#btnConfirm").show();
            } else
            {
                $("#btnConfirm").hide();
            }
            var id = $(editTr).attr("data-ID");
            var showType = $(editTr).attr("data-agreementShowType");
            var agreementVersionName = $(editTr).attr("data-agreementVersionName");
            var agreementName = $(editTr).attr("data-agreementName");
            var agreementContent = $(editTr).attr("data-agreementContent");
            var privacyAgreementName = $(editTr).attr("data-privacyAgreementName");
            var privacyAgreementContent = $(editTr).attr("data-privacyAgreementContent");
            var agreementDiyContent = $(editTr).attr("data-agreementDiyContent");
            var isForcedConfirmation = $(editTr).attr("data-isForcedConfirmation");
            var isDefultChecked = $(editTr).attr("data-isDefultChecked");
            var isPrivacy = $(editTr).attr("data-isPrivacy");
            if (isForcedConfirmation == "True") {
                $("#IsForcedConfirmation").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#IsForcedConfirmation").attr("checked", true);
            } else {
                $("#IsForcedConfirmation").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#IsForcedConfirmation").attr("checked", false);
            }
            if (isDefultChecked == "True") {
                $("#IsDefultChecked").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#IsDefultChecked").attr("checked", true);
            } else {
                $("#IsDefultChecked").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#IsDefultChecked").attr("checked", false);
            }
            if (isPrivacy == "True") {
                $("#IsPrivacy").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#IsPrivacy").attr("checked", true);
            } else {
                $("#IsPrivacy").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#IsPrivacy").attr("checked", false);
            }
            if (showType == "0") {
                $("input[type='radio'][name='AgreementShowType']:eq(0)").attr("checked", true);
                $("input[type='radio'][name='AgreementShowType']:eq(0)").parent("span").addClass("checked");
                $("#AgreementName").rules("remove");
                $("#AgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
                $("#PrivacyAgreementName").rules("remove");
                $("#PrivacyAgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
                $("#divUAV1").show();
                $("#divUAV2").hide();
            } else {
                $("#AgreementName").rules("remove");
                $("#PrivacyAgreementName").rules("remove");
                $("input[type='radio'][name='AgreementShowType']:eq(1)").attr("checked", true);
                $("input[type='radio'][name='AgreementShowType']:eq(1)").parent("span").addClass("checked");
                $("#divUAV1").hide();
                $("#divUAV2").show();
            }
            $("#formInfo #ID").val(id);
            $("#AgreementVersionName").val(agreementVersionName);
            $("#AgreementName").val(agreementName);
            $("#AgreementDiyContent").val(agreementDiyContent);
            $("#AgreementContent").xheditor().setSource(agreementContent);
            if (agreementName == null || String.prototype.trim.call(agreementName) === "") {
                $("#contentTips").text("用户注册协议");
            } else {
                $("#contentTips").text(agreementName);
            }
            
            $("#PrivacyAgreementName").val(privacyAgreementName);
            $("#PrivacyAgreementContent").xheditor().setSource(privacyAgreementContent);
            
            if (privacyAgreementName == null || String.prototype.trim.call(privacyAgreementName) === "") {
                $("#privacyContentTips").text("用户隐私政策");
            } else {
                $("#privacyContentTips").text(privacyAgreementName);
            }
        }
    }

    //处理表单
    var handleForm = function () {
        var error1 = $('.alert-danger', form);
        var success1 = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AgreementVersionName: {
                    required: true,
                }
            },

            messages: {
                AgreementVersionName: {
                    required: "请输入协议版本名称",
                }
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
            submitHandler: function (formother) {
                success1.show();
                error1.hide();
            }
        });



        $("#IsDefaultUserAgreementContent").change(function () {
            if ($(this).is(":checked")) {
                $("#UserAgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
                $("#divUserAgreementConfig").show();
            } else {
                $("#UserAgreementContent").xheditor().setSource("");
                $("#divUserAgreementConfig").hide();
            }
        });

        $("input[type='radio'][name='AgreementShowType']").click(function () {
            if ($(this).val() == 0) {
                $("#AgreementName").rules("remove");
                $("#AgreementName").closest(".has-error").removeClass("has-error");
                $("#AgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
                $("#PrivacyAgreementName").rules("remove");
                $("#PrivacyAgreementName").closest(".has-error").removeClass("has-error");
                $("#PrivacyAgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
                $("#divUAV1").show();
                $("#divUAV2").hide();
                //$("#DiyContent").val("");
            } else {
                $("#AgreementName").rules("remove");
                $("#AgreementName").closest(".has-error").removeClass("has-error");
                $("#PrivacyAgreementName").rules("remove");
                $("#PrivacyAgreementName").closest(".has-error").removeClass("has-error");
                $("#divUAV1").hide();
                $("#divUAV2").show();
            }
        });

        $("#AgreementName").blur(function () {
            var agreementName = $(this).val();
            if (agreementName != "" && agreementName != undefined) {
                $("#contentTips").text(agreementName);
            } else {
                $("#contentTips").text("用户注册协议");
            }
        });

        $("#PrivacyAgreementName").blur(function () {
            var agreementName = $(this).val();
            if (agreementName != "" && agreementName != undefined) {
                $("#privacyContentTips").text(agreementName);
            } else {
                $("#privacyContentTips").text("用户隐私政策");
            }
        });

        //新增编辑
        $("#btnConfirm").click(function () {
            if (form.validate().form()) {
                var formData = form.serializeObject();
                var isForcedConfirmation = formData.IsForcedConfirmation == "on";
                var isDefultChecked = formData.IsDefultChecked == "on";
                var isPrivacy = formData.IsPrivacy == "on";
                var groupId = $("#GroupID").val();
                var agreementContent = formData.AgreementContent;
                var privacyAgreementContent = formData.PrivacyAgreementContent;
                var agreementDiyContent = formData.AgreementDiyContent;
                var re1 = new RegExp("<.+?>", "g");
                var msg = agreementDiyContent.replace(re1, '');
                if (formData.AgreementShowType == 1 && msg.length > 50) {
                    App.showTips("自定义提示文案最多填写50个字");
                    return;
                }

                if (formData.AgreementShowType == 1) {
                    isForcedConfirmation = false;
                }

                var pageContent = $('.page-content');
                App.blockUI(pageContent, false);

                var requestData = {
                    id: formData.ID ? Number(formData.ID) : 0,
                    groupId: groupId ? Number(groupId) : 0,
                    agreementName: formData.AgreementName || "",
                    agreementVersionName: formData.AgreementVersionName || "",
                    agreementShowType: formData.AgreementShowType != null ? Number(formData.AgreementShowType) : 0,
                    agreementContent: agreementContent,
                    privacyAgreementName: formData.PrivacyAgreementName || "",
                    privacyAgreementContent: privacyAgreementContent,
                    agreementDiyContent: agreementDiyContent,
                    isForcedConfirmation: isForcedConfirmation,
                    isDefultChecked: isDefultChecked,
                    isPrivacy: isPrivacy
                };

                $("#btnConfirm").attr("disabled", true);
                $.ajax({
                    type: "POST",
                    contentType: "application/json",
                    data: JSON.stringify(requestData),
                    url: "/api/mp/GroupAgreement/DoUserAgreementSave",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        $("#btnConfirm").attr("disabled", false);
                        if (res != null && res != "") {
                            if (res.m === 1) {
                                App.showTips("保存成功！", 1500, function () {
                                    window.location.reload();
                                });
                            } else {
                                App.showTips(res.e || "保存失败");
                            }
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips('处理失败，请重试!');
                        $("#btnConfirm").attr("disabled", false);
                    }
                });
            }
        });
        $("#btnSave").click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleForm();
            loadInitData();
            searchData();
            window.searchData = searchData;
            window.addContent = addContent;
            //$(".tooltips").tooltip();
        },
        addContent: addContent,
    };
}();

// 加载初始化数据
function loadInitData() {
    var mgroupID = $('#GroupID').val();
    if (!mgroupID) {
        return;
    }

    var pageContent = $('.page-content');
    App.blockUI(pageContent, false);

    $.ajax({
        type: "GET",
        // data: JSON.stringify({ mgroupID: mgroupID }),
        // contentType: "application/json",
        url: "/api/mp/GroupAgreement/GroupUserAgreementConfig?mgroupId=" + mgroupID,
        success: function (res) {
            App.unblockUI(pageContent);
            if (res != null && res != "") {
                if (res.m === 1 && res.d) {
                    var data = res.d;
                    // 填充配置表单
                    $('#ID').val(data.userAgreementConfig.id);
                    $('#curAgreementID').val(data.curUserAgreement ? data.curUserAgreement.id : 0);
                    if (data.userAgreementConfig.isOpenUserAgreement) {
                        $('#IsOpenUserAgreement').parent('div').removeClass('switch-off').addClass('switch-on');
                        $('#IsOpenUserAgreement').attr('checked', true);
                    } else {
                        $('#IsOpenUserAgreement').parent('div').removeClass('switch-on').addClass('switch-off');
                        $('#IsOpenUserAgreement').attr('checked', false);
                    }

                    // 填充当前生效协议信息
                    var curAgreementInfoDiv = $('#curAgreementInfo');
                    if (data.curUserAgreement && data.curUserAgreement.id > 0) {
                        var curAgreementText = '<span style="border-bottom:1px solid blue; color:blue;">' + data.curUserAgreement.agreementVersionName + '</span>（' + data.curUserAgreement.id + '）';
                        if (data.curUserAgreement.agreementShowType === 0 && data.curUserAgreement.isForcedConfirmation) {
                            curAgreementText += '需要强制用户确认新版协议';
                        }
                        curAgreementInfoDiv.html(curAgreementText);
                        // 隐藏"去设置"链接
                        curAgreementInfoDiv.siblings('a').hide();
                    } else {
                        curAgreementInfoDiv.text('未设置');
                        // 显示"去设置"链接
                        curAgreementInfoDiv.siblings('a').show();
                    }
                }
            }
        },
        error: function (res) {
            App.unblockUI(pageContent);
            App.showTips('加载初始化数据失败！');
        }
    });
}