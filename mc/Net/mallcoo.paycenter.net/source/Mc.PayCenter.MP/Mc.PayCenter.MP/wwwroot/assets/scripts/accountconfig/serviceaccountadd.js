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

        //检查是否已经绑定uploadfive
        var checkUploadBind = function (item) {
            return item.parent(".uploadifive-button").length > 0
        }

        //上传证书文件
        if (!checkUploadBind($("#file_wx"))) {
            App.uploadifile("file_wx", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var data = $.parseJSON(data);
                $("#wx_KeyFileName").html(data.FileName);
                $("textarea[name='CertificateStr']").val(data.KeyContent);
            });
        }

        $("#btnSave").click(function () {
            if (!validateForm())
                return;
            var postData = $("#formInfo").serialize();
            if ($('#isUsePayPub').is(':checked')) {
                postData = postData.replace("IsUsePayPub=on", "IsUsePayPub=true")
            }

            $.ajax({
                url: '/ServiceAccount/Add/',
                type: 'post',
                data: postData,
                success: function (res) {
                    if (res != null && res.Code == 1) {
                        $('#modal_tip_body').html("保存成功！");
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.href = '/ServiceAccount/List';
                        }, 2000);
                    }
                    else {
                        $('#modal_tip_body').html(res.Message);
                        $('#modal_tip').modal('show');
                    }
                }
            });
        });
    }
    return {
        init: handForm
    }
}()