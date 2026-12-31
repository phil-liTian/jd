var Edit = function () {
    var Save = function () {
        $("#btnSave").attr("disabled", true);
        $.ajax({
            type: "POST",
            //data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
            url: "/QrCodeBuild/GenterQrCode",
            success: function (res) {
                if (res != null && res != "") {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                    if (res.isSuccess) {
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                    }
                    if(res.isSuccess==false)
                    {
                        $("#btnSave").attr("disabled", false);
                    }
                }
            },
            error: function (res) {
                $('#modal_tip_body').html('保存失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                    $("#btnSave").attr("disabled", false);
                }, 2000);
            }
        });
    }

    //初始化
    var handForm = function () {
        $("#btnSave").click(function () {
            Save();
        });
    };

    return {
        init: function () {
            handForm();
        }
    }
}();