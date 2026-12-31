var AccountEdit = function () {

    /* 加载付款渠道类型数据 */
    var getChannelType = function () {


        $("#selTransferChannelType").empty();

        var postData = {
            ChannelOrg: $("#selChannelOrg").val(),
        };
        // 调用方法
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Account/GetChannelTypeListByOrg"),
            success: function (res) {
                if (res && res.m == 1) {
                    var strHtml = doT.template($("#transferChannelTypeTemplate").html())(res.d);
                    $('#selTransferChannelType').html(strHtml);
                }
            },
            error: function (res) {

            }
        });
    }




    /* 业务节点变更时 */
    var BusinessNodesChanges = function () {

        $("input:checkbox[name='BusinessNodes']").change(function () {
            // 获取选择数据
            var selDataValue = $(this).attr("data-value");
            // 判断此次操作是选中还是取消
            if ($(this).is(":checked")) {
                // 选中
                OperatorBusinessNode(1, selDataValue);
            } else {
                // 取消
                OperatorBusinessNode(2, selDataValue);
            }
        })
    }


    var ChannelOrgChanges = function () {

        $("select[name='ChannelOrg']").change(function () {
            // 获取选择数据
            var selChannelOrg = $(this).val();
            //微信
            if (selChannelOrg == "1") {
                $(".wxTransfer").show();
                $(".yzhTransfer").hide();
            }
            else {
                //云账户
                $(".yzhTransfer").show();
                $(".wxTransfer").hide();
            }

            //加载付款渠道类型
            getChannelType();
        })
    }

    /* 选中或取消 */
    var OperatorBusinessNode = function (type, name) {
        if (type == 1) {
            // 选中
            $("input:checkbox[name='BusinessNodes']").each(function (i) {
                var thisValue = $(this).attr("data-value").toLowerCase();
                if (thisValue.indexOf(name.toLowerCase()) > -1) {
                    if ($(this).is(":checked") == false) {
                        $(this).click();
                    }
                }
            });
        } else {
            // 取消
            $("input:checkbox[name='BusinessNodes']").each(function (i) {
                var thisValue = $(this).attr("data-value").toLowerCase();
                if (thisValue.indexOf(name.toLowerCase()) > -1) {
                    if ($(this).is(":checked")) {
                        $(this).click();
                    }
                }
            });
        }
    }

    /* 必填项 */
    var validateInit = function () {
        if ($("#txtAccountName").val().replace(/\s/g, "") == "") {
            $("#div_Message").html("请输入账号名称");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if ($("#selMallID").val() == "") {
            $("#div_Message").html("请选择适用项目");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if ($("#selChannelOrg").val() == "") {
            $("#div_Message").html("请选择付款机构");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if ($("#selTransferChannel").val() == "") {
            $("#div_Message").html("请选择付款渠道");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }

        //微信机构
        if ($("#selChannelOrg").val()=="1" && $("#txtMchId").val().replace(/\s/g, "") == "") {
            $("#div_Message").html("请输入微信商户号");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if ($("#selChannelOrg").val() == "1" && $("#txtCertificateString").val().replace(/\s/g, "") == "") {
            $("#div_Message").html("请上传证书文件");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if ($("#selChannelOrg").val() == "1" &&$("#txtApiKey").val().replace(/\s/g, "") == "") {
            $("#div_Message").html("请输入API秘钥");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }
        if ($("#selChannelOrg").val() == "1" &&$("#txtApiV3Key").val().replace(/\s/g, "") == "") {
            $("#div_Message").html("请输入APIv3秘钥");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }

        if ($("#selChannelOrg").val() == "1" && $("#txtAppId").val().replace(/\s/g, "") == "") {
            $("#div_Message").html("请输入APPId");
            $("#div_Msg").modal('show');
            $("#btnSave").attr("disabled", false);
            return false;
        }

        // 支付公钥
        if ($("#selChannelOrg").val() == "1" && $('#isUsePayPub').is(':checked')) {
            if ($("textarea[name=PlatformPayPublicKey]").val() == "") {
                $("#div_Message").html("请填写微信支付公钥");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }

            if ($("#platformPayPubKeyId").val() == "") {
                $("#div_Message").html("请填写微信支付公钥Id");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
        }

        if ($("#selChannelOrg").val() == "2" ) {
            if ($("#txtYzhDealerId").val().replace(/\s/g, "") == "") {
                $("#div_Message").html("请输入平台企业ID");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
            if ($("#txtYzhBrokerId").val().replace(/\s/g, "") == "") {
                $("#div_Message").html("请输入综合服务主体ID");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }

            if ($("#txtYzhAppKey").val().replace(/\s/g, "") == "") {
                $("#div_Message").html("请输入云账户AppKey");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }

            if ($("#txtYzhThreeDesKey").val().replace(/\s/g, "") == "") {
                $("#div_Message").html("请输入云账户3DES Key");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
            if ($("#txtYzhPriCertString").val().replace(/\s/g, "") == "") {
                $("#div_Message").html("请上传云账户企业私钥");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }
            if ($("#txtYzhPlatformPubCertString").val().replace(/\s/g, "") == "") {
                $("#div_Message").html("请上传云账户公钥");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }


            if ($('input:radio[name ="YzhChargeBearType"]:checked').val() == "1" && ($("#txtYzhChargeRate").val().replace(/\s/g, "") == "" || parseFloat($("#txtYzhChargeRate").val())<=0)) {
                $("#div_Message").html("请输入云账户服务费费率");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }

            if ($("input[name='yzhSupportChannelList']:checked").length<=0) {
                $("#div_Message").html("请选择提现方式");
                $("#div_Msg").modal('show');
                $("#btnSave").attr("disabled", false);
                return false;
            }


        }
        return true;
    }

    var formInfoBequired = function () {
        var form1 = $('#formInfo');
        var error = $('.alert-danger', form1);
        var success = $('.alert-success', form1);

        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                AccountName: {
                    required: true
                },
                MallId: {
                    required: true
                },
                ChannelOrg: {
                    required: true
                },
                TransferChannel: {
                    required: true
                }
            },

            messages: {
                AccountName: {
                    required: "请输入账号名称"
                },
                MallId: {
                    required: "请选择使用项目"
                },
                ChannelOrg: {
                    required: "请选择付款机构"
                },
                TransferChannel: {
                    required: "请选择付款渠道"
                }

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
            ///* 失去焦点时不验证 */
            onfocusout: false

        });
    }





    /* 保存数据 */
    var PostData = function () {
        $("#btnSave").attr("disabled", true);
        if (!validateInit()) {
            return;
        }
        var formData = $('#formInfo').serializeObject();
        formData.ID = $("#lblAccountID").html();
        formData.AccountName = $("#txtAccountName").val();
        formData.MallId = $("#selMallID").val();
        var mallNameStr = $("#selMallID").find("option:selected").text();
        if (mallNameStr.split('|').length == 2) {
            formData.MallName = mallNameStr.split('|')[1];
        }
        formData.ChannelOrg = $("#selChannelOrg").val();
        formData.TransferChannelType=$("#selTransferChannelType").val();
        

        //平台
        formData.DataSources = [];
        $("[name='cbDataSource']:checked").each(function (index, item) { formData.DataSources.push($(item).val()); })
        var channelOrg = $("#selChannelOrg").val();

        //微信渠道
        formData.MchId = channelOrg == "1" ? $("#txtMchId").val() : "";
        // 证书文件byte数组 
        formData.CertificateString = channelOrg == "1" ?  $("#txtCertificateString").val():"";
        formData.ApiKey = channelOrg == "1" ? $("#txtApiKey").val() : "";
        formData.ApiV3Key = channelOrg == "1" ? $("#txtApiV3Key").val() : "";
        formData.AppId = channelOrg == "1" ? $("#txtAppId").val() : "";

        //云账户
        formData.YunZhangHuConfig = {};

        formData.YunZhangHuConfig.DealerId = channelOrg == "2" ? $("#txtYzhDealerId").val() : "";
        formData.YunZhangHuConfig.BrokerId = channelOrg == "2" ? $("#txtYzhBrokerId").val() : "";

        formData.YunZhangHuConfig.ProjectId = channelOrg == "2" ? $("#txtYzhProjectId").val() : "";
        formData.YunZhangHuConfig.AppKey = channelOrg == "2" ? $("#txtYzhAppKey").val() : "";
        formData.YunZhangHuConfig.ThreeDesKey = channelOrg == "2" ? $("#txtYzhThreeDesKey").val() : "";

        //支持的提现方式
        var transferChannelList = [];
        if (channelOrg == "2") {
            $("input[name='yzhSupportChannelList']:checked").each(function (i, o) {
                transferChannelList.push($(this).val());
            });
        }
        else {
            if (formData.TransferChannelType == "1") {
                transferChannelList.push("1");
            }
            else if (formData.TransferChannelType == "2") {
                transferChannelList.push("2");
            }
        }

        formData.TransferChannelList = transferChannelList;

        formData.YunZhangHuConfig.ChargeBearType = channelOrg == "2" ? $('input:radio[name ="YzhChargeBearType"]:checked').val() : "0";

        formData.YunZhangHuConfig.ChargeRate = channelOrg == "2" && formData.YunZhangHuConfig.ChargeBearType == 1 ? $("#txtYzhChargeRate").val() : "0";

         // 证书文件byte数组 
        formData.YunZhangHuConfig.PlatformPubCertString = channelOrg == "2" ? $("#txtYzhPlatformPubCertString").val() : "";
        // 证书文件byte数组 
        formData.YunZhangHuConfig.PriCertString = channelOrg == "2" ? $("#txtYzhPriCertString").val() : "";

        // 支付公钥
        formData.IsUsePayPub = $('#isUsePayPub').is(':checked');
        if ($('#isUsePayPub').is(':checked')) {
            formData.PlatformPayPublicKey = $("textarea[name=PlatformPayPublicKey]").val() ? $("textarea[name=PlatformPayPublicKey]").val().trim() : '';
            formData.PlatformPayPubKeyId = $("#platformPayPubKeyId").val() ? $("#platformPayPubKeyId").val().trim() : '';
        }
        else {
            formData.PlatformPayPublicKey = '';
            formData.PlatformPayPubKeyId = '';
        }
        formData.IsUseUserConfirmMode = $('#isUseUserConfirmMode').is(':checked');

        // 调用方法
        $.ajax({
            type: "POST",
            data: JSON.stringify(formData),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/api/Account/PostEdit"),
            success: function (res) {
                if (res && res.m == 1) {
                    $("#btnSave").attr("disabled", false);
                    window.location.href = mpGlobalUtils.createPageRoutePath("/Account/List");
                } else {
                    alert((res && res.e) || "系统异常，请稍后再试");
                    $("#btnSave").attr("disabled", false);
                }
            },
            error: function (res) {
                $("#btnSave").attr("disabled", false);
            }
        });

    }

    var uploadFileInit = function () {
        uploadfile("file_wx", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, { UploadBaseURL: mpGlobalUtils.createRequestPath("/Service/Import") }, function (file, data) {
            var sdata = $.parseJSON(data);
            if (sdata.m === 1) {
                $("#wx_KeyFileName").html(sdata.d.fileName);
                $("textarea[name='txtCertificateString']").val(sdata.d.keyContent);
            }
        });

           //云账户公钥
        uploadfile("file_yzh", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, { UploadBaseURL: mpGlobalUtils.createRequestPath("/Service/Import") }, function (file, data) {
            var sdata = $.parseJSON(data);
            if (sdata.m === 1) {
                $("#yzhPlatform_KeyFileName").html(sdata.d.fileName);
                $("textarea[name='txtPlatformPubCertString']").val(sdata.d.keyContent);
            }
        });

    //云账户企业私钥
        uploadfile("file_yzhPri", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, { UploadBaseURL: mpGlobalUtils.createRequestPath("/Service/Import") }, function (file, data) {
            var sdata = $.parseJSON(data);
            if (sdata.m === 1) { 
                $("#yzhPri_KeyFileName").html(sdata.d.fileName);
                $("textarea[name='txtYzhPriCertString']").val(sdata.d.keyContent);
            }
        });
    }

    /**
        * 上传文件H5版
        * @param {} fileId 
        * @param {} btnText 
        * @param {} btnW 
        * @param {} btnH 
        * @param {} queueId 
        * @param {} fileType 
        * @param {} onComplete 
        * @returns {} 
        */
    var uploadfile = function (fileId, btnText, btnW, btnH, queueId, fileType, options, onComplete) {
        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                $("#" + fileId).uploadify({
                    "auto": true,
                    "multi": false,
                    "width": 90,
                    "height": 25,
                    "queueID": "file_certificates_queueID",
                    "swf": "/assets/plugins/uploadify/uploadify.swf",
                    "uploader": options.UploadBaseURL ? options.UploadBaseURL : App.UploadBaseURL,
                    "buttonText": "上传证书文件",
                    "fileTypeDesc": "certificates",
                    "onSelect": function () {
                    },
                    "onUploadSuccess": function (file, data) {
                        onComplete(file, data);
                    }
                });
            } else {
                alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");
            }
        } else {
            $('#' + fileId).uploadifive({
                'auto': true,
                'multi': false,
                'buttonText': btnText,
                'buttonClass': 'button-size',//自定义样式
                'width': btnW,
                'height': btnH,
                'queueID': queueId,
                'removeCompleted': true,
                'uploadScript': options.UploadBaseURL ? options.UploadBaseURL : App.UploadBaseURL,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[0] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[0]);
                    }
                },
                'onUploadComplete': function (file, data) {
                    onComplete(file, data);
                }
            });
        }
    };

    /* 初始加载 */
    var handForm = function () {
        BusinessNodesChanges();
        ChannelOrgChanges();
        formInfoBequired();
        uploadFileInit();

        $("#btnSave").click(function () {
            PostData();
        });
    }

    return {
        init: function () {
            handForm();
        },
        getChannelType: getChannelType
    }
}();