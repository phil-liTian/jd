var Edit = function () {
    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    //图片初始化
    var imageInit = function () {
        //初始化封面图片上传
        App.uploadifive("fileImg", "上传", 56, 25, "fileImg", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 900 || ph != 500) {
                        //    ShowError("请上传900像素*500像素的图片");
                        //    return false;
                        //}
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        $("#imgImg").attr("src", src);
                        $("#Img").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    ShowError(resJSON.err);
                }
            }
        });
    }

    var dataSubmit = function () {
        if(formTips())
        {
            var form = $("#formInfo");
            App.blockUI(form, false);
            if (form.validate().form) {
                var formData = form.serializeObject();

                var postData = {
                    strform: JSON.stringify(formData)
                }

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PaperTemp/FormCommit",
                    success: function (res) {
                        App.unblockUI(form);
                        if (!res.IsSuccess) {
                            alert(res.mess);
                        } else {
                            window.location.href = '/PaperTemp/List?mallid=' + $("#hidMallID").val();
                        }
                    },
                    error: function (res) {
                        App.unblockUI(form);
                    }
                });
            }
        }
    }

    var formTips = function () {
        if($("#Sel_Type").val()=="0")
        {
            alert("请选择模板类型");
            return false;
        }
        var reg = /^[1-9]\d*$/;

        if($("#txt_TicketWidth").val()==""|| $("#txt_TicketWidth").val()=="0")
        {
            alert("请输入模板宽度");
            return false;
        }
        if (!reg.test($("#txt_TicketWidth").val()))
        {
            alert("请输入正确的模板宽度");
            return false;
        }
        if ($("#txt_TicketHeight").val() == "" || $("#txt_TicketHeight").val() == "0") {
            alert("请输入模板高度");
            return false;
        }
        if (!reg.test($("#txt_TicketHeight").val())) {
            alert("请输入正确的模板高度");
            return false;
        }
        if ($("#Img").val() == "")
        {
            alert("请上传纸张模板图片");
            return false;
        }

        return true;
    }

    var handleForm = function () {
        imageInit();
        $("#btn_Save").click(function () {
            dataSubmit();
        });
    }

    return {
        init: function () {
            handleForm();
            window.PositiveInteger = PositiveInteger;
        }
    }
}();