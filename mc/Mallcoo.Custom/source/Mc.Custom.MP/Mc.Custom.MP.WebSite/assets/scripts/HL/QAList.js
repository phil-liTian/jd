var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "OrderNo=" + $('#OrderNo').val().trim();
        rqData += "&UserName=" + $('#UserName').val().trim();
        rqData += "&UserID=" + $('#UserID').val();
        rqData += "&ProduceType=" + $('#ProduceType').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({ 
            type: "POST",
            data: rqData,
            url: "/HL/QAListView?groupID=" + App.getQueryStringByName('groupID'),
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

    var doAddConfirmContent = function () {
        var form = $("#divConfirmFrom");
        if (!form.validate().form()) {
            return
        }
        var formData = form.serializeObject();
        var paraData = {
            MallID: Menu.mallID,
            PhoneNumber: formData.PhoneNumber,
            Avatar: formData.photoImgUrl,
            NickName: formData.NickName
        };
        App.blockUI(form, false);
        console.log(paraData, "paraData")
        $.ajax({
            type: "POST",
            data: paraData,
            url: "/HL/SaveQAConfig",
            success: function (res) {
                App.unblockUI(form);
                if (res != null && res != "") {
                    App.showTips("保存成功！", 1500, function () {
                        $("#divUpdateConfig").modal("hide");
                    });
                } else {
                    App.showTips('操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(form);
                App.showTips('操作失败');
            }
        });
    }

    ///删除图片
    var delPhoto = function (obj) {
        var $imgInput = $(obj).siblings("input")
        var $img = $(obj).parent().siblings(".fileupload-new").find("img")
        $imgInput.val("");
        $img.attr("src", $img.attr("defaultsrc"))
    }
    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });

        $('#editConfig').click(function () {
            $("#divUpdateConfig").modal("show");
        });

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForPhotoUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 688) {
                        //    window.alert("请上传宽度为688px的图片");
                        //    return false;
                        //}
                        //if (ph != 1036) {
                        //    window.alert("请上传高度为1036px的图片");
                        //    return false;
                        //}
                        $("#photo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 85, 1));
                        $("#photoImgUrl").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $("#btndownload").click(function () {
            var rqData = "OrderNo=" + $('#OrderNo').val().trim();
            rqData += "&UserName=" + $('#UserName').val().trim();
            rqData += "&UserID=" + $('#UserID').val();
            rqData += "&ProduceType=" + $('#ProduceType').val();
            rqData += "&mallId=" + $('#MallID').val();
            window.open("/HL/QAListExport?" + rqData)
        });

    }     
    //数据验证
    var handleEdit = function () {
        var form = $("#divConfirmFrom");
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorPlacement: function (error, element) {
                if ($(element).attr("name") == "CountPerTimes") {
                    $(element).parent().parent().append(error)
                } else {
                    $(element).parent().append(error)
                }

            },
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                PhoneNumber: {
                    required: true,
                    maxlength: 11,
                    minlength: 6
                },
                NickName: {
                    required: true,
                },
                photoImgUrl: {
                    required: true
                }
            },

            messages: {
                PhoneNumber: {
                    required: "请输入客服电话"
                },
                NickName: {
                    required: "请输入昵称"
                },
                photoImgUrl: {
                    required: "请上传图片"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
    }
    return {
        init: function () {
            handleForm();
            handleEdit();
            searchData();
        },
        searchData: searchData,
        doAddConfirmContent: doAddConfirmContent,
        delPhoto: delPhoto,
    };
}();