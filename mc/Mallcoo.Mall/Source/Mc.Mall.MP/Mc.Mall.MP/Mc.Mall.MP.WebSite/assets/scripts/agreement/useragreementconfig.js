var xheditor_Content, xheditor_PrivacyContent, xheditor_DiyContent
var List = function () {
    var formConfig = $('#formConfig');
    var form = $('#formInfo');

    var postData = function () {
        var formData = formConfig.serializeObject();
      /*  if (formData.IsOpenUserAgreement == "on" && $("#curAgreementID").val() == "0") {
            App.showTips("未设置用户注册协议！");
            return;
        }*/
        if (formData.IsOpenUserAgreement == "on") {
            formData.IsOpenUserAgreement = true;
        }
        if (formData.IsUseGroupUserAgreement == "on") {
            formData.IsUseGroupUserAgreement = true;
        }

        var mgroupID = $("#GroupID").val();

        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        var data = {
            postData: JSON.stringify(formData)
        };
        $.ajax({
            type: "POST",
            data: data,
            url: "/Agreement/DoUserAgreementConfigSave?mgroupID=" + mgroupID,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success || res.code == -1) {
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

        var rqData = "mallid=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Agreement/UserAgreementListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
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
            $("#formInfo #ID").val("0");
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
        } else {
            $("input[type='radio'][name='AgreementShowType']").attr("checked", false);
            $("input[type='radio'][name='AgreementShowType']").parent("span").removeClass("checked");
            var editTr = $(elem).parent("td").parent("tr");
            var isEnable = $(editTr).attr("data-IsEnable");
            if (isEnable == "True") {
                $("#btnConfirm").show();
            } else
            {
                $("#btnConfirm").hide();
            }
            var id = $(editTr).attr("data-ID");
            var showType = $(editTr).attr("data-AgreementShowType");
            var agreementVersionName = $(editTr).attr("data-AgreementVersionName");
            var agreementName = $(editTr).attr("data-AgreementName");
            var agreementContent = $(editTr).attr("data-AgreementContent");
            var privacyAgreementName = $(editTr).attr("data-PrivacyAgreementName");
            var privacyAgreementContent = $(editTr).attr("data-PrivacyAgreementContent");
            var agreementDiyContent = $(editTr).attr("data-AgreementDiyContent");
            var isForcedConfirmation = $(editTr).attr("data-IsForcedConfirmation");
            var isDefultChecked = $(editTr).attr("data-IsDefultChecked");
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
            $("#formInfo #ID").val(id);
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
                if (formData.IsForcedConfirmation == "on") {
                    formData.IsForcedConfirmation = true;
                }
                if (formData.IsDefultChecked == "on") {
                    formData.IsDefultChecked = true;
                }
                formData.MallID = $("#MallID").val();
                var agreementContent = formData.AgreementContent;
                delete formData.AgreementContent;
                var privacyAgreementContent = formData.PrivacyAgreementContent;
                delete formData.PrivacyAgreementContent;
                var agreementDiyContent = formData.AgreementDiyContent;
                var re1 = new RegExp("<.+?>", "g");//匹配html标签的正则表达式，"g"是搜索匹配多个符合的内容
                var msg = agreementDiyContent.replace(re1, '');
                if (formData.AgreementShowType == 1 && msg.length > 50) {
                    App.showTips("自定义提示文案最多填写50个字");
                    return;
                }

                if (formData.AgreementShowType == 1) {
                    formData.IsForcedConfirmation = false;
                }

                delete formData.AgreementDiyContent;
                var pageContent = $('.page-content');
                App.blockUI(pageContent, false);
                var data = {
                    postData: JSON.stringify(formData),
                    agreementContent: agreementContent,
                    agreementDiyContent: agreementDiyContent,
                    privacyAgreementContent: privacyAgreementContent
                };
                $("#btnConfirm").attr("disabled", true);
                $.ajax({
                    type: "POST",
                    data: data,
                    url: "/Agreement/DoUserAgreementSave",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        $("#btnConfirm").attr("disabled", false);
                        if (res != null && res != "") {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                if (res.success) {
                                    window.location.reload();
                                }
                            });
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

    //显示集团用户协议弹出层
    var showGroupAgreement = function () {
        var mallID = $("#MallID").val();
        var data = {
            mallID: mallID
        }
        $.ajax({
            type: "POST",
            data: data,
            url: "/Agreement/GetGroupUserAgreementConfig",
            success: function (res) {
                /*App.unblockUI(pageContent);*/
                if (res != null && res != "") {
                    showAgreementCore(res.data);
                }
            },
            error: function (res) {
               /* App.unblockUI(pageContent);*/
                App.showTips('处理失败，请重试!');
            }
        });
    }

    var showAgreementCore = function (data) {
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

        $("input[type='radio'][name='AgreementShowType']").attr("checked", false);
        $("input[type='radio'][name='AgreementShowType']").parent("span").removeClass("checked");
        
        var id = data.ID;
        var showType = data.AgreementShowType;
        var agreementVersionName = data.AgreementVersionName;
        var agreementName = data.AgreementName;
        var agreementContent = data.AgreementContent;
        var privacyAgreementName = data.PrivacyAgreementName;
        var privacyAgreementContent = data.PrivacyAgreementContent;
        var agreementDiyContent = data.AgreementDiyContent;
        var isForcedConfirmation = data.IsForcedConfirmation;
        var isDefultChecked = data.IsDefultChecked;
        if (isForcedConfirmation) {
            $("#IsForcedConfirmation").parent("div").removeClass("switch-off").addClass("switch-on");
            $("#IsForcedConfirmation").attr("checked", true);
        } else {
            $("#IsForcedConfirmation").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#IsForcedConfirmation").attr("checked", false);
        }
        if (isDefultChecked) {
            $("#IsDefultChecked").parent("div").removeClass("switch-off").addClass("switch-on");
            $("#IsDefultChecked").attr("checked", true);
        } else {
            $("#IsDefultChecked").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#IsDefultChecked").attr("checked", false);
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
  
    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.addContent = addContent;
            //$(".tooltips").tooltip();
        },
        addContent: addContent,
        showGroupAgreement: showGroupAgreement
    };
}();