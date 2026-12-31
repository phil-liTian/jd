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
        var isUseGroup = formData.IsUseGroupUserAgreement == "on";

        var mallId = $("#MallID").val();

        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                id: formData.ID ? Number(formData.ID) : 0,
                mallId: mallId ? Number(mallId) : 0,
                isOpenUserAgreement: isOpen,
                isUseGroupUserAgreement: isUseGroup
            }),
            url: "/api/mp/Agreement/DoUserAgreementConfigSave",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        if (res.m === 1 || res.code == -1) {
                            window.location.reload();
                        }
                    });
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

        var rqData = "mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/mp/Agreement/UserAgreementListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#UserAgreementListTemplate').html();
                        
                        var strHtml = nunjucks.renderString(template, res.d);
                        
                        $('#list').html(strHtml);
                        
                        // 处理权限控制
                        $('[data-permission-cell]').each(function() {
                            var $element = $(this);
                            var permission = $element.data('permission');
                            if (permission) {
                                checkPermission([permission], $element[0]);
                            }
                        });
                        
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
            $("#modalID").val("0");
            // 与C#一致：使用集团协议时不显示确认按钮（C#用@if(!IsUseGroupUserAgreement)控制按钮是否渲染）
            if ($('#IsUseGroupUserAgreement').parent('div').hasClass('switch-on')) {
                $("#btnConfirm").hide();
            } else {
                $("#btnConfirm").show();
            }
            $("#AgreementVersionName").val("");
            $("#AgreementName").val("");
            $("#PrivacyAgreementName").val("");
            $("#AgreementDiyContent").val("");
            $("#contentTips").text("《用户注册协议》");
            $('#spAgerrmentCenterTips').text("");
            $("#privacyContentTips").text("");
            $("input[type='radio'][name='AgreementShowType']").attr("checked", false);
            $("input[type='radio'][name='AgreementShowType']").parent("span").removeClass("checked");
            $("input[type='radio'][name='AgreementShowType']:eq(0)").attr("checked", true);
            $("input[type='radio'][name='AgreementShowType']:eq(0)").parent("span").addClass("checked");
            $("#AgreementName").rules("remove");
            $("#AgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
            $("#AgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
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
            // C#版bool.ToString()输出"True"，nunjucks渲染JS布尔输出"true"，两者都需兼容
            // C#中btnConfirm按钮在IsUseGroupUserAgreement=true时不渲染，这里用hide模拟
            var isUseGroup = $('#IsUseGroupUserAgreement').parent('div').hasClass('switch-on');
            if (isEnable == "True" || isEnable == "true") {
                if (!isUseGroup) {
                    $("#btnConfirm").show();
                } else {
                    $("#btnConfirm").hide();
                }
            } else {
                $("#btnConfirm").hide();
            }
            var id = $(editTr).attr("data-id");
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
            if (isForcedConfirmation == "True" || isForcedConfirmation == "true") {
                $("#IsForcedConfirmation").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#IsForcedConfirmation").attr("checked", true);
            } else {
                $("#IsForcedConfirmation").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#IsForcedConfirmation").attr("checked", false);
            }
            if (isDefultChecked == "True" || isDefultChecked == "true") {
                $("#IsDefultChecked").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#IsDefultChecked").attr("checked", true);
            } else {
                $("#IsDefultChecked").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#IsDefultChecked").attr("checked", false);
            }
            if (isPrivacy == "True" || isPrivacy == "true") {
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
                $("#divUAV1").show();
                $("#divUAV2").hide();
            } else {
                $("#AgreementName").rules("remove");
                $("input[type='radio'][name='AgreementShowType']:eq(1)").attr("checked", true);
                $("input[type='radio'][name='AgreementShowType']:eq(1)").parent("span").addClass("checked");
                $("#divUAV1").hide();
                $("#divUAV2").show();
            }
            $("#modalID").val(id);
            $("#AgreementVersionName").val(agreementVersionName);
            $("#AgreementName").val(agreementName);
            $("#AgreementDiyContent").val(agreementDiyContent);
            $("#AgreementContent").xheditor().setSource(agreementContent);
            if (agreementName == null || String.prototype.trim.call(agreementName) === "") {
                $("#contentTips").text("《用户注册协议》");
            } else {
                $("#contentTips").text("《" + agreementName + "》");
            }
            
            $("#PrivacyAgreementName").val(privacyAgreementName);
            $("#PrivacyAgreementContent").xheditor().setSource(privacyAgreementContent);
            
            if (privacyAgreementName == null || String.prototype.trim.call(privacyAgreementName) === "") {
                $('#spAgerrmentCenterTips').text("");
                $("#privacyContentTips").text("");
            } else {
                $('#spAgerrmentCenterTips').html("&nbsp;&nbsp;及&nbsp;&nbsp;");
                $("#privacyContentTips").text("《" + privacyAgreementName + "》");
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
                $("#divUAV1").show();
                $("#divUAV2").hide();
                //$("#DiyContent").val("");
            } else {
                $("#AgreementName").rules("remove");
                $("#AgreementName").closest(".has-error").removeClass("has-error");
                $("#divUAV1").hide();
                $("#divUAV2").show();
            }
        });

        $("#AgreementName").blur(function () {
            var agreementName = $(this).val();
            if (agreementName != "" && agreementName != undefined) {
                $("#contentTips").text("《" + agreementName + "》");
            } else {
                $("#contentTips").text("《用户注册协议》");
            }
        });

        $("#PrivacyAgreementName").blur(function () {
            var agreementName = $(this).val();
            if (agreementName != "" && agreementName != undefined) {
                $('#spAgerrmentCenterTips').html("&nbsp;&nbsp;及&nbsp;&nbsp;");
                $("#privacyContentTips").text("《" + agreementName + "》");
            } else {
                $('#spAgerrmentCenterTips').text("");
                $("#privacyContentTips").text("");
            }
        });

        //新增编辑
        $("#btnConfirm").click(function () {
            if (form.validate().form()) {
                var formData = form.serializeObject();
                var isForcedConfirmation = formData.IsForcedConfirmation == "on";
                var isDefultChecked = formData.IsDefultChecked == "on";
                var isPrivacy = formData.IsPrivacy == "on";
                var mallId = $("#MallID").val();
                var agreementContent = formData.AgreementContent;
                var privacyAgreementContent = formData.PrivacyAgreementContent;
                var agreementDiyContent = formData.AgreementDiyContent;
                var re1 = new RegExp("<.+?>", "g");
                var msg = agreementDiyContent ? agreementDiyContent.replace(re1, '') : '';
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
                    mallId: mallId ? Number(mallId) : 0,
                    agreementName: formData.AgreementName || "",
                    agreementVersionName: formData.AgreementVersionName || "",
                    agreementShowType: formData.AgreementShowType != null ? Number(formData.AgreementShowType) : 0,
                    agreementContent: agreementContent,
                    privacyAgreementName: formData.PrivacyAgreementName || "",
                    privacyAgreementContent: privacyAgreementContent,
                    privacyTipsContent: formData.PrivacyTipsContent || "",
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
                    url: "/api/mp/Agreement/DoUserAgreementSave",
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
        addContent: addContent
    };
}();

// 加载初始化数据
function loadInitData() {
    var mallId = $('#MallID').val();
    if (!mallId) {
        return;
    }

    var pageContent = $('.page-content');
    App.blockUI(pageContent, false);

    $.ajax({
        type: "GET",
        url: "/api/mp/Agreement/UserAgreementConfig?mallId=" + mallId,
        success: function (res) {
            App.unblockUI(pageContent);
            if (res != null && res != "") {
                if (res.m === 1 && res.d) {
                    var data = res.d;
                    // 渲染操作按钮
                    var actionTemplate = document.getElementById('action-buttons-template');
                    if (actionTemplate) {
                        var groupID = Tools.GetParam('groupID');
                        var templateContent = actionTemplate.innerHTML;
                        var renderedHtml = nunjucks.renderString(templateContent, { mallID: data.mallId, mgroupID: data.groupId || '', groupID: groupID || '' });
                        document.getElementById('divActions').innerHTML = renderedHtml;
                    }
                    
                    // 填充配置表单
                    $('#ID').val(data.userAgreementConfig ? data.userAgreementConfig.id : '');
                    $('#curAgreementID').val(data.curUserAgreement ? data.curUserAgreement.id : 0);

                    // 是否开启用户协议开关
                    if (data.userAgreementConfig && data.userAgreementConfig.isOpenUserAgreement) {
                        $('#IsOpenUserAgreement').parent('div').removeClass('switch-off').addClass('switch-on');
                        $('#IsOpenUserAgreement').attr('checked', true);
                    } else {
                        $('#IsOpenUserAgreement').parent('div').removeClass('switch-on').addClass('switch-off');
                        $('#IsOpenUserAgreement').attr('checked', false);
                    }

                    // 是否使用集团用户协议开关
                    var isUseGroup = data.userAgreementConfig && data.userAgreementConfig.isUseGroupUserAgreement;
                    if (isUseGroup) {
                        $('#IsUseGroupUserAgreement').parent('div').removeClass('switch-off').addClass('switch-on');
                        $('#IsUseGroupUserAgreement').attr('checked', true);
                        // 使用集团协议时：隐藏新增按钮，显示集团协议相关按钮，隐藏模态框确认按钮
                        // 与C#版本一致：@if (isHas && !IsUseGroupUserAgreement) / @if (IsUseGroupUserAgreement) / @if (!IsUseGroupUserAgreement)
                        $('#btnAddNew').hide();
                        $('#btnGroupConfirm').show();
                        $('#btnGroupAgreement').show();
                        $('#btnGroupPrivacy').show();
                        $('#btnConfirm').hide();
                    } else {
                        $('#IsUseGroupUserAgreement').parent('div').removeClass('switch-on').addClass('switch-off');
                        $('#IsUseGroupUserAgreement').attr('checked', false);
                        // 不使用集团协议时：显示新增按钮，隐藏集团协议相关按钮，显示模态框确认按钮
                        $('#btnAddNew').show();
                        $('#btnGroupConfirm').hide();
                        $('#btnGroupAgreement').hide();
                        $('#btnGroupPrivacy').hide();
                        $('#btnConfirm').show();
                    }

                    // 填充当前生效协议信息
                    var curAgreementInfoDiv = $('#curAgreementInfo');
                    if (data.curUserAgreement && data.curUserAgreement.id > 0) {
                        var curAgreementText = '<span style="border-bottom:1px solid blue; color:blue;">' + data.curUserAgreement.agreementVersionName + '</span>（' + data.curUserAgreement.id + '）';
                        if (data.curUserAgreement.agreementShowType === 0 && data.curUserAgreement.isForcedConfirmation) {
                            curAgreementText += '需要强制用户确认新版协议';
                        }
                        curAgreementInfoDiv.html(curAgreementText);
                        curAgreementInfoDiv.siblings('a').hide();
                    } else {
                        curAgreementInfoDiv.text('未设置');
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