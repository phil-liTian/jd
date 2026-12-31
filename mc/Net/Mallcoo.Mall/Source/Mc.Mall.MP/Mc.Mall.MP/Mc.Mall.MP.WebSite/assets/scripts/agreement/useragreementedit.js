var CustomAgreementList = [];
var List = function () {
    var form = $('#formInfo');
    var formCustom = $('#formCustomInfo');

    var removeRulesByID = function (obj) {
        $("#" + obj).rules("remove");
        $("#" + obj).closest(".has-error").removeClass("has-error");
    }

    var resetForm = function () {
        form.validate().resetForm();
    }

    var postData = function () {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            if (formData.IsForcedConfirmation == "on") {
                formData.IsForcedConfirmation = true;
            }
            if (formData.IsDefultChecked == "on") {
                formData.IsDefultChecked = true;
            }
            if (formData.IsPrivacy == "on") {
                formData.IsPrivacy = true;
            }
            formData.MallID = $("#MallID").val();
            var agreementContent = window.filterXSSVal(formData.AgreementContent);//XSS过滤
            delete formData.AgreementContent;
            var privacyAgreementContent = window.filterXSSVal(formData.PrivacyAgreementContent);//XSS过滤
            delete formData.PrivacyAgreementContent;
            var agreementDiyContent = window.filterXSSVal(formData.AgreementDiyContent);//XSS过滤
            var re1 = new RegExp("<.+?>", "g");//匹配html标签的正则表达式，"g"是搜索匹配多个符合的内容
            var msg = agreementDiyContent.replace(re1, '');
            if (formData.AgreementShowType == 1 && msg.length > 150) {
                App.showTips("自定义提示文案最多填写150个字");
                return;
            }

            if (formData.AgreementShowType == 2 &&(CustomAgreementList == null || CustomAgreementList.length == 0)) {
                App.showTips("请添加自定义2.0协议！");
                return;
            }

            if (formData.AgreementShowType == 2
                && formData.IsPrivacy == true
                && (CustomAgreementList.find(t => t.IsPrivacy == true) == undefined)) {
                App.showTips("至少需要有一份协议开启了是否需游客隐私授权开关！");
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
                privacyAgreementContent: privacyAgreementContent,
                customAgreementData: JSON.stringify(CustomAgreementList)
            };

            $.ajax({
                type: "POST",
                data: data,
                url: "/Agreement/DoUserAgreementSave",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                //window.location.reload();
                                window.location.href = "/Agreement/UserAgreementConfig" + "?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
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
                },
                AgreementName: {
                    required: true,
                }
            },

            messages: {
                AgreementVersionName: {
                    required: "请输入协议版本名称",
                },
                AgreementName: {
                    required: "请输入协议名称",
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

        initXheditor();

        var showTypeValue = $("input[type='radio'][name='AgreementShowType']:checked").val();
        initAgreementShowType(showTypeValue);
        //$("#divIsDefultChecked").show();
        $("input[type='radio'][name='AgreementShowType']").click(function () {
            initAgreementShowType($(this).val());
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

        $("#btnSave").click(function () {
            postData();
        });

        $("#IsPrivacy").change(function () {
            privacyTipsContentRules($(this).is(':checked'));
        });
    }

    var customHandleForm = function () {
        var error1 = $('.alert-danger', form);
        var success1 = $('.alert-success', form);
        formCustom.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Weight: {
                    digits: true,
                }
            },

            messages: {
                Weight: {
                    digits: "请输入不小于0的整数",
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

        $("#Weight").inputmask("decimal", { digits: 0, allowMinus: false });
        //新增编辑
        $("#btnConfirm").click(function () {
            if (formCustom.validate().form()) {
                var pageContent = $('.page-content');
                App.blockUI(pageContent, false);
                $("#btnConfirm").attr("disabled", true);
                var formData = formCustom.serializeObject();
                var addData = {};
                addData.IsForcedConfirmation = false;
                if (formData.CustomIsForcedConfirmation == "on") {
                    addData.IsForcedConfirmation = true;
                }
                addData.IsDefultChecked = false;
                if (formData.CustomIsDefultChecked == "on") {
                    addData.IsDefultChecked = true;
                }
                addData.IsAgreementContent = false;
                if (formData.IsAgreementContent == "on") {
                    addData.IsAgreementContent = true;
                }
                addData.IsPrivacy = false;
                if (formData.CustomIsPrivacy == "on") {
                    addData.IsPrivacy = true;
                }
                addData.IsSmsAgreement = false;
                if (formData.CustomIsSmsAgreement == "on") {
                    addData.IsSmsAgreement = true;
                }
                addData.MallID = $("#MallID").val();
                addData.AgreementName = formData.CustomAgreementName;
                addData.AgreementContent = window.filterXSSVal(formData.CustomAgreementContent);//XSS过滤
                addData.TipsCopywritingPrefix = formData.TipsCopywritingPrefix;
                addData.Weight = formData.Weight;
                addData.Creator = $("#HandleUser").val();
                var customAgreementID = $("#formCustomInfo #ID").val();
                if (customAgreementID > 0) {
                    var customAgreementIndex = CustomAgreementList.findIndex((ele) => { return ele.ID == customAgreementID });
                    addData.ID = customAgreementID;
                    CustomAgreementList[customAgreementIndex] = addData;

                    var editTR = $("#divCustomList table tbody tr[name='yesData']")[$("#CustomTrIndex").val()];
                    $($(editTR).find("td")[1]).text(addData.TipsCopywritingPrefix);
                    $($(editTR).find("td")[1]).attr("title",addData.TipsCopywritingPrefix);
                    $($(editTR).find("td")[2]).text(addData.AgreementName);
                    $($(editTR).find("td")[3]).text(addData.IsForcedConfirmation ? "是" : "否");
                    $($(editTR).find("td")[4]).text(addData.Weight);
                    $($(editTR).find("td")[5]).text(addData.Creator);
                    $($(editTR).find("td")[6]).text(moment().format('YYYY-MM-DD HH:mm:ss'));
                } else {
                    //var num = $("#divCustomList table tbody tr[name='yesData']").length;
                    var num = CustomAgreementList.map(x => x.ID);
                    var numValue =1;
                    if (num != "") {
                        numValue = Math.max.apply(Math, num);
                        numValue++;
                    }

                    addData.ID = numValue;
                    CustomAgreementList.push(addData);
                    
                    //删除“无数据”行
                    if ($("#divCustomList table tbody tr.nodata").length > 0) {
                        $("#divCustomList table tbody tr.nodata").remove();
                    }

                    var template = $("#customAgreementTemplate").html();
                    var html = new EJS({ text: template }).render({ data: addData, dataIndex: numValue, num: numValue });
                    $("#divCustomList table tbody").append(html);

                    reflashCustomAgreementItems();
                }

                App.unblockUI(pageContent);
                $("#btnConfirm").attr("disabled", false);

                $("#divCustomAgreement").modal("hide");
            }
        });

        $("#IsAgreementContent").change(function () {
            if ($(this).is(":checked") == true) {
                $("#divCustomAgreementCentent").show();
                customAgreementRules(true);
                //$("#CustomAgreementName").rules("remove");
                //$("#CustomAgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
            } else {
                $("#CustomContentTips").text("");
                $("#divCustomAgreementCentent").hide();
                customAgreementRules(false);
                // $("#CustomAgreementName").rules("remove");
            }
        });

        $("#TipsCopywritingPrefix").blur(function () {
            var tipsCopywritingPrefix = $(this).val();
            if (tipsCopywritingPrefix != "" && tipsCopywritingPrefix != undefined) {
                $("#TipsCopywritingPrefixTips").text(tipsCopywritingPrefix);
            } else {
                $("#TipsCopywritingPrefixTips").text("我已阅读并同意");
            }
        });

        $("#CustomAgreementName").blur(function () {
            var customAgreementName = $(this).val();
            if (customAgreementName != "" && customAgreementName != undefined) {
                $("#CustomContentTips").text("《" + customAgreementName + "》");
            } else {
                $("#CustomContentTips").text("");
            }
        });
    }

    $('#divCustomAgreement').on('hide.bs.modal', function () {
        $('#CustomAgreementContent').xheditor(false)
    })

    var initXheditor = function () {
        $('#AgreementContent').xheditor({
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

        if ($("#AgreementContent").val().trim() == "" || $("#AgreementContent").val() == undefined) {
            $("#AgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
        }

        $('#PrivacyAgreementContent').xheditor({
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

        $('#AgreementDiyContent').xheditor({
            tools: 'Bold,Italic,Link,Unlink',
            width: '720px',
            height: '80px',
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
        });
    };

    var initAgreementShowType = function (showTypeValue) {
        if (showTypeValue == 0) {
            $("#AgreementName").rules("remove");
            $("#AgreementName").closest(".has-error").removeClass("has-error");
            $("#AgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
            $("#divForcedConfirmation").show();
            $("#divIsDefultChecked").show();
            $("#divUAV1").show();
            $("#divUAV2").hide();
            $("#divUAV3").hide();
            //$("#DiyContent").val("");
        } else if (showTypeValue == 1) {
            $("#AgreementName").rules("remove");
            $("#AgreementName").closest(".has-error").removeClass("has-error");
            $("#divForcedConfirmation").hide();
            $("#divIsDefultChecked").show();
            $("#divUAV1").hide();
            $("#divUAV2").show();
            $("#divUAV3").hide();
        } else if (showTypeValue == 2) {
            $("#AgreementName").rules("remove");
            $("#AgreementName").closest(".has-error").removeClass("has-error");
            $("#divForcedConfirmation").show();
            $("#divIsDefultChecked").hide();
            $("#divUAV1").hide();
            $("#divUAV2").hide();
            $("#divUAV3").show();
        }

        initPrivacyByType();
    }

    var addContent = function (elem, isSel) {

        var itemCount = $("#divCustomList table tbody tr[name='yesData']").length;
        if (itemCount >= 10) {
            App.showTips("操作已取消，最多支持添加10个协议，无法再添加！");
            return;
        }

        formCustom.validate().resetForm();
        $("#CustomAgreementName").closest(".has-error").removeClass("has-error");
        $("#divCustomAgreement").modal("show");

        $('#CustomAgreementContent').xheditor({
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
        $("#btnConfirm").show();
        var userAgrID = $("#ID").val();
        if (isSel && userAgrID>0) {
            $("#btnConfirm").hide();
        }
        if (elem == undefined) {//新增
            $("#formCustomInfo #ID").val("0");
            $("#CustomAgreementName").val("");
            $("#TipsCopywritingPrefixTips").text("我已阅读并同意");
            $("#TipsCopywritingPrefix").val("我已阅读并同意");
            $("#CustomContentTips").text("");
            //$("#CustomAgreementName").rules("remove");
            //$("#CustomAgreementName").rules("add", { required: true, messages: { required: "请输入协议名称" } });
            customAgreementRules(true);
            $("#CustomAgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
            $("#CustomIsForcedConfirmation").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#CustomIsForcedConfirmation").attr("checked", false);
            $("#CustomIsDefultChecked").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#CustomIsDefultChecked").attr("checked", false);
            $("#IsAgreementContent").parent("div").removeClass("switch-off").addClass("switch-on");
            $("#IsAgreementContent").attr("checked", true);
            $("#CustomIsPrivacy").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#CustomIsPrivacy").attr("checked", false);
            $("#CustomIsSmsAgreement").parent("div").removeClass("switch-on").addClass("switch-off");
            $("#CustomIsSmsAgreement").attr("checked", false);
            $("#Weight").val("0");
            $("#divCustomAgreementCentent").show();
            // $.uniform.update($("#IsAgreementContent").attr("checked", false));
        } else {
            $("#formCustomInfo #ID").val(elem.ID);
            $("#CustomAgreementName").val(elem.AgreementName);
            $("#TipsCopywritingPrefixTips").val(elem.TipsCopywritingPrefix);
            $("#TipsCopywritingPrefix").val(elem.TipsCopywritingPrefix);
            $("#CustomContentTips").text(elem.TipsCopywritingPrefix);
            if (elem.IsAgreementContent) {
                $("#IsAgreementContent").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#IsAgreementContent").attr("checked", true);

                $("#divCustomAgreementCentent").show();
                customAgreementRules(true);

            } else {
                $("#IsAgreementContent").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#IsAgreementContent").attr("checked", false);

                $("#CustomContentTips").text("");
                $("#divCustomAgreementCentent").hide();
                customAgreementRules(false);
            }
            if (elem.IsForcedConfirmation) {
                $("#CustomIsForcedConfirmation").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#CustomIsForcedConfirmation").attr("checked", true);
            } else {
                $("#CustomIsForcedConfirmation").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#CustomIsForcedConfirmation").attr("checked", false);
            }
            if (elem.IsDefultChecked) {
                $("#CustomIsDefultChecked").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#CustomIsDefultChecked").attr("checked", true);
            } else {
                $("#CustomIsDefultChecked").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#CustomIsDefultChecked").attr("checked", false);
            }
            if (elem.IsPrivacy) {
                $("#CustomIsPrivacy").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#CustomIsPrivacy").attr("checked", true);
            } else {
                $("#CustomIsPrivacy").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#CustomIsPrivacy").attr("checked", false);
            }
            if (elem.IsSmsAgreement) {
                $("#CustomIsSmsAgreement").parent("div").removeClass("switch-off").addClass("switch-on");
                $("#CustomIsSmsAgreement").attr("checked", true);
            } else {
                $("#CustomIsSmsAgreement").parent("div").removeClass("switch-on").addClass("switch-off");
                $("#CustomIsSmsAgreement").attr("checked", false);
            }
            var agreementName = elem.AgreementName;
            //fix:删除掉decodeURIComponent，否则如果有%号时，内容将无法展示
            $("#CustomAgreementContent").xheditor().setSource(elem.AgreementContent);
            if (agreementName == null || String.prototype.trim.call(agreementName) === "") {
                $("#CustomContentTips").text("");
            } else {
                $("#CustomContentTips").text("《" + agreementName + "》");
            }

            $("#Weight").val(elem.Weight);
        }
    }

    var customAgreementRules = function (isAdd) {
        if (isAdd) {
            $("#CustomAgreementName").rules("remove");
            $("#CustomAgreementName").rules("add", { required: true, messages: { required: "请输入协议内容" } });
            $("#CustomAgreementContent").rules("remove");
            $("#CustomAgreementContent").rules("add", { required: true, messages: { required: "请输入协议内容" } });
        } else {
            $("#CustomAgreementName").rules("remove");
            $("#CustomAgreementContent").rules("remove");
        }
    }

    var delCustomAgreement = function (obj) {
        var $tr = $(obj).parents("tr");
        var num = $tr.find("td:eq(0)").text();

        CustomAgreementList.forEach(function (value, index) {
            if (value.ID == num) {
                CustomAgreementList.splice(index, 1);
            }
        });

        $tr.remove();
        reflashCustomAgreementItems();
    }

    var selCustomAgreement = function (obj) {
        var $tr = $(obj).parents("tr");
        var num = $tr.find("td:eq(0)").text();
        $("#CustomTrIndex").val($tr.attr("data-Num"));
        
        var customAgreement = CustomAgreementList.find((ele) => { return ele.ID == num });
        if (customAgreement != null && customAgreement != undefined) {
            addContent(customAgreement, true);
        }
    }

    var privacyTipsContentRules = function (isAdd) {
        if (isAdd) {
            $("#PrivacyTipsContent").rules("remove");
            $("#PrivacyTipsContent").rules("add", { required: true, messages: { required: "请输入隐私提示文案" } });
            $("#lbPrivacyTipsContent").html('<span class="required">*</span>提示文案：');
        } else {
            $("#PrivacyTipsContent").rules("remove");
            $("#lbPrivacyTipsContent").html('提示文案：');
        }

        initPrivacyByType();
    }

    var initPrivacyByType = function () {
        var showTypeValue = $("input[type='radio'][name='AgreementShowType']:checked").val();
        var isPrivacy= $("#IsPrivacy").is(':checked');
        
        removeRulesByID("PrivacyAgreementName");
        removeRulesByID("PrivacyAgreementContent");
        removeRulesByID("AgreementDiyContent");
        
        if (showTypeValue == 0 && isPrivacy) {
            $("#PrivacyAgreementName").rules("add", { required: true, messages: { required: "请输入用户隐私政策" } });
            $("#PrivacyAgreementContent").rules("add", { required: true, messages: { required: "请输入用户隐私协议内容" } });
           
        } else if (showTypeValue == 1 && isPrivacy) {
            $("#AgreementDiyContent").rules("add", { required: true, messages: { required: "请输入自定义提示文案" } });
        }
        resetForm();
    }

    //移动、删除时重新展现列表项
    var reflashCustomAgreementItems = function() {
        var dataTr = $("#divCustomList table tbody tr[name='yesData']");
        var num = 0;
        if (dataTr.length > 0) {
            $(dataTr).each(function () {
                $(this).attr("data-Num", num);
                num++;
            });
        }
    }

    return {
        init: function (customAgreementListArr) {
            if (customAgreementListArr != null && customAgreementListArr.length > 0) {
                customAgreementListArr.forEach(function (value, index) {
                    value.IsAgreementContent = value.IsAgreementContent == "True" ? true : false;
                    value.IsForcedConfirmation = value.IsForcedConfirmation == "True" ? true : false;
                    value.IsDefultChecked = value.IsDefultChecked == "True" ? true : false;
                    value.IsPrivacy = value.IsPrivacy == "True" ? true : false;
                    value.IsSmsAgreement = value.IsSmsAgreement == "True" ? true : false;
                });
            }
            CustomAgreementList = customAgreementListArr;
            handleForm();
            customHandleForm();

            window.addContent = addContent;
            window.delCustomAgreement = delCustomAgreement;
            window.selCustomAgreement = selCustomAgreement;
        },

        addContent: addContent,
        delCustomAgreement: delCustomAgreement,
        selCustomAgreement: selCustomAgreement,
    };
}();