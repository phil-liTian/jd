var serviceAccountAdd = function () {
    var validateForm = function () {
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

    var handForm = function () {
        var checkUploadBind = function (item) {
            return item.parent(".uploadifive-button").length > 0
        }

        if (!checkUploadBind($("#file_wx"))) {
            App.uploadifile("file_wx", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var data = $.parseJSON(data);
                $("#wx_KeyFileName").html(data.d.FileName);
                $("textarea[name='CertificateStr']").val(data.d.KeyContent);
            });
        }

        $("#btnSave").click(function () {
            if (!validateForm())
                return;
            var formParams = new URLSearchParams($("#formInfo").serialize());
            var postData = {};
            formParams.forEach(function (v, k) { postData[k] = v; });
            if ($('#isUsePayPub').is(':checked')) {
                postData['IsUsePayPub'] = 'true';
            }

            $.ajax({
                url: mpGlobalUtils.createRequestPath('/ServiceAccount/Add'),
                type: 'post',
                contentType: 'application/json;charset=UTF-8',
                data: JSON.stringify(postData),
                success: function (res) {
                    if (res && res.m === 1) {
                        App.showTips((res.d && res.d.Message) || '保存成功！', 1500, function () {
                            setTimeout(function () {
                                window.location.href = mpGlobalUtils.createPageRoutePath('/ServiceAccount/List');
                            }, 500);
                        });
                    } else {
                        App.showTips(res.d ? res.d.Message : (res.e || '保存失败'));
                    }
                }
            });
        });
    }

    return {
        init: handForm
    }
}();
