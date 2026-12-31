var Edit = function () {

    var form = $('#formInfo');

    var handleBasicInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        var ruleList = {
            Photo: {
                required: true
            },
            Url: {
                required: true,
                UrlVadilate:true,
            },
            Rank: {
                required: true,
                min:0,
                digits: true,
            }
        };

        var messageList = {
            Photo: {
                required: "请选择推荐位图片"
            },
            Url: {
                required: "请输入推荐位链接地址",
                UrlVadilate: "链接地址不合法",
            },
            Rank: {
                required: "请填写权重",
                digits: "请输入整数",
                min: "权重必须为大于等于0的整数"
            }
        };

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: ruleList,
            messages: messageList,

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
            }
        });

        jQuery.validator.addMethod("UrlVadilate", function (value, element) {//地址
            var regex = /(http|https):\/\/[^\s]*/i;
            return regex.test(value);
        }, "链接地址不合法");

        $("#btnSave").click(function () {
            save();//保存
        });

    }

    var save = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                postData: JSON.stringify(data)
                
            };

            $.ajax({
                url: "/Gift/FocusPhoto/SaveFocusPhoto",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            setTimeout(function () { window.location.href = "/Gift/FocusPhoto/Edit?mallID=" + $("#MallID").val() + "&ID=" + res.aid + "&groupID=" + Menu.groupID(); }, 500);
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var handleUploadify = function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的礼品图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 750) {
                        //    window.alert("请上传宽度为750px的图片");
                        //    return false;
                        //}
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 300, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var delPhoto = function () {
        $("#imgLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Photo").val("");
    }

    return {
        init: function () {
            handleBasicInfo();
            handleUploadify();
        },
        delPhoto: delPhoto
    }
}();
