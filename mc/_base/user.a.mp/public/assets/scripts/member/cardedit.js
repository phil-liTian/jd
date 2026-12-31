var CardList = function () {
    var delCard = function (id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").one("click", function () {
            var rqData = {
                id: id,
                mallID:$("#MallID").val()
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/DeleteCard?mallID=" + $("#MallID").val()),
                success: function (res) {
                    if (res.success) {
                        App.showTips("删除成功！");
                        window.location.reload();
                    } else {
                        App.showTips(res.Message);
                    }
                    
                },
                error: function (res) {
                    App.showTips('删除失败，请重试!');
                }
            });
        });
    }
    return {
        init: function () {
            // window.delCard = delCard;
        },
        delCard: delCard
    };
}();


var CardEdit = function () {
    var form = $('#formInfo');
    var pageContent = $('.portlet-body');

    //保存数据
    var postData = function () {
        if (form.validate().form()) {

            var formJson = form.serializeObject();
            if (formJson.IsDefault == "on") {
                formJson.IsDefault = true;
            }
            formJson.Title = formJson.Title.replace(/\'|\’|\‘|\"|\”|\“|\^|\.|\*|\?|\!|\！|\/|\\|\%|\￥|\$|\#|\&|\||,|\[|\]|\{|\}|\(|\)|\<|\>|\-|\@|\=|\……|\——/g, '');
            App.blockUI(pageContent, false);

            var data = {};
            data.postData = JSON.stringify(formJson);
            $.ajax({
                type: "POST",
                data: data,
                url: mpGlobalUtils.createRequestPath("/Member/PostCardEdit?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips("操作成功！" , 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
    }

    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 710 || ph != 420) {
                        //    window.alert("请上传710像素*420像素的图片");
                        //    return false;
                        //}
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#photo").val($("#photoUrl").attr("defaultSrc"));
        });
    }

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: {
                    required: true,
                    maxlength: 20
                },
                Code:{
                    maxlength:50
                },
                Photo: {
                    required: true
                },
                CardLevel: {
                    required:true
                }
            },

            messages: {
                Title: {
                    required: "请填写名称",
                    maxlength: "最多输入20个字符"
                },
                Code: {
                    maxlength: "最多输入50个字符"
                },
                Photo: {
                    required: "请上传会员卡"
                },
                CardLevel: {
                    required: "请选择会员等级"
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
            }
        });

        $('#bgColor').colorpicker({
            format: 'hex'
        });

        $('#fontColor').colorpicker({
            format: 'hex'
        });

        $('#btnSave').click(function () {
            postData();
        });

        $("input[name='IsDefault']").click(function(){
            if ($(this).is(':checked')) {
                App.showTips("将该会员卡设为新会员等级！");
            } else {
                App.showTips("取消该会员卡作为新会员等级！");
            }
        });

        //提示
        $("p.frm_tips").hover(function () {
            $(this).siblings("a.frm_tips").show();
        }, function () {
            $(this).siblings("a.frm_tips").hide();
        });
    }

    return {
        init: function () {
            handleForm();
            handleUploadify();
            App.scrollTop();
        }
    };
}();