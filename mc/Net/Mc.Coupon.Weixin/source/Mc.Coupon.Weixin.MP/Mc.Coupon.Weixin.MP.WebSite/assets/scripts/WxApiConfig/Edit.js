var Edit = function () {


    //检查是否已经绑定uploadfive
    var checkUploadBind = function (item) {
        return item.parent(".uploadifive-button").length > 0
    }


    //为上传文件添加事件
    var uploadFileInit = function () {

        if (!checkUploadBind($("#file_wx"))) {
            App.uploadifile("file_wx", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#wx_KeyFileName").html(sdata.FileName);
                $("textarea[name='Cert']").val(sdata.KeyContent);
            });
        }
    }

    var changeChild = function () {
        var ischecked = $("#isChildMch").attr("checked") == "checked";
        if (ischecked) {
            $("#subinfo").hide();
        } else {
            $("#subinfo").show();
        }
    }


    var handForm = function () {

        uploadFileInit();

        var form = $('#formInfo');
        $(document).delegate("#btnSave", 'click', function () {
            if (form.validate().form()) {
                var formJson = form.serializeObject();
                var pageContent = $('#formInfo');
                App.blockUI(pageContent, false);
                $("#btnSave").attr("disabled", true);
                formJson.IsChildMch = $("#isChildMch").attr("checked") == "checked";
                $.ajax({
                    url: '/WxApiConfig/PostEditAsync/',
                    type: 'post',
                    data: formJson,
                    success: function (res) {
                        if (res != null && res.Code == 1) {
                            $('#modal_tip_body').html("保存成功！");
                            $('#modal_tip').modal('show');
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                                location.reload();
                            }, 2000);
                        }
                        else {
                            $('#modal_tip_body').html(res.Message);
                            $('#modal_tip').modal('show');
                            $("#btnSave").attr("disabled", false);
                        }
                    }
                });
            }
        });

        $(document).delegate("#isChildMch", 'change', function () {
            changeChild()
        });
    }
    return {
        init: function () {
            handForm();
            changeChild();
        }
    }
}()