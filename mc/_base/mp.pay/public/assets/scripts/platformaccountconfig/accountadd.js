var Edit = function () {
    var form = $('#formPlatForm');



    var validateForm = function () {
        if ($("#accountName").val() == "") {
            alert("请填写电商平台账号名称");
            return false;
        }
        if ($("#platformSubject").val() == "0") {
            alert("电商平台主体");
            return false;
        }
        if ($("#account").val() == "") {
            alert("请填写电商平台账号");
            return false;
        }

        if ($("#txtAppId").val() == "") {
            alert("请填写电商平台appid");
            return false;
        }
        if ($("#txtPayKey").val() == "") {
            alert("请填写支付密钥");
            return false;
        }
        if ($("#txtCert").val() == "") {
            alert("请填写证书文件");
            return false;
        }
        if ($("#txtCertificatePwd").val() == "") {
            alert("请填写证书密钥");
            return false;
        }
        if ($("#txtApiV3PayKey").val() == "") {
            alert("请填写apiv3密钥");
            return false;
        }
        if ($("#businessType").val() == "") {
            alert("请选择账号所属业务类型");
            return false;
        }

        if ($('#isUsePayPub').is(':checked')) {

            if ($("textarea[name=PlatformPayPublicKey]").val() == "") {
                alert("请填写微信支付公钥");
                return false;
            }

            if ($("#platformPayPubKeyId").val() == "") {
                alert("请填写微信支付公钥Id");
                return false;
            }


        }

        return true;
    }



    // 新增、编辑
    var doAddAccount = function () {
        if (validateForm()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);
            // 表单数据
            var formData = {};
            formData.PlatformSubject = $("#platformSubject").val();
            formData.Status = $('#cb_Status').is(':checked') ? 2 : 1;
            formData.Id = $("#hidAccountId").val();
            formData.Account = $("#account").val();
            formData.AccountName = $("#accountName").val();
            formData.AppId = $("#txtAppId").val();
            formData.PayKey = $("#txtPayKey").val();
            formData.Certificate = $("#txtCert").val();
            formData.CertificatePwd = $("#txtCertificatePwd").val();
            formData.ApiV3PayKey = $("#txtApiV3PayKey").val();
            formData.BusinessType = $('#businessType').val();
            formData.PlatformBearFee = $('input:radio[name ="platformFee"]:checked').val();

            formData.IsUsePayPub = $('#isUsePayPub').is(':checked');

            if ($('#isUsePayPub').is(':checked')) {
                formData.PlatformPayPublicKey = $("textarea[name=PlatformPayPublicKey]").val() ? $("textarea[name=PlatformPayPublicKey]").val().trim() : '';
                formData.PlatformPayPubKeyId = $("#platformPayPubKeyId").val() ? $("#platformPayPubKeyId").val().trim() : '';
            }
            else {
                formData.PlatformPayPublicKey =  '';
                formData.PlatformPayPubKeyId =  '';
            }

            var postData = {
                formData: encodeURIComponent(JSON.stringify(formData)),
                initVersion: $('#initVersion').val(),//验证多人同时修改
            };
            $.ajax({
                type: "POST",
                contentType: "application/json;charset=UTF-8",
                data: JSON.stringify(postData),
                url: mpGlobalUtils.createRequestPath("/PlatformAccount/DoAccountEdit"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.m == 1) {
                            App.showTips(res.e == undefined ? "保存成功" : res.e, 1500, function () {
                                if ($('#id').val() > 0)
                                    window.close();
                                else
                                    location.href = mpGlobalUtils.createPageRoutePath("/PlatformAccount/List" + location.search);
                            });
                        }
                        else {
                            ShowError(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }
    //检查是否已经绑定uploadfive
    var checkUploadBind = function (item) {
        return item.parent(".uploadifive-button").length > 0
    }

    //为上传文件添加时间
    var uploadFileInit = function () {

        if (!checkUploadBind($("#file_platForm"))) {
            App.uploadifile("file_platForm", "上传证书文件", 90, 25, "file_PlatformCertificate_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#Platform_KeyFileName").html(sdata.FileName);
                $("textarea[name='Certificate']").val(sdata.KeyContent);
            });
        }
    }


    //初始化数据
    var handleEdit = function () {
        uploadFileInit();
        //业务所属类型
        $('#businessType').change(function () {
            var businessType = $('#businessType').val();
            if (businessType == "3") {
                $('#platformDiv').show();
            }
            else {
                $('#platformDiv').hide();
            }
        });
    }
    return {
        init: function () {
            $('.make-switch').bootstrapSwitch('setActive', true);//启用
            handleEdit();

        },
        doAddPlatFormAccount: doAddAccount,

    };
}();