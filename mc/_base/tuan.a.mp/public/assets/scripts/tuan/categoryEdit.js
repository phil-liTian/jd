var Edit = function () {
    var rowid = 0;
    var form = $('#formCategory');

    // 新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            var postData = {
                formData: JSON.stringify(formData),
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json;charset=UTF-8',
                url: "/api/tuan/Tuan/DoEditCategory",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.m === 1)
                        {
                            App.showTips("保存成功", 1500, function () {
                                location.href = "/a/tuan/Tuan/CategoryList" + location.search;
                            });
                        }
                        else
                        {
                            ShowError(res.err);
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

    //加载上传图片信息740*200
    var handleUploadify = function () {
        //App.uploadifive("imageUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if ((pw % 740 != 0 && 740 % pw != 0) || (ph % 200 != 0 && 200 % ph != 0)) {
        //                    ShowError('图片尺寸不符!');
        //                    return;
        //                }
        //                $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
        //                $("#image").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});
    }

    //初始化数据
    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    validInput: true,
                },
                Weight: {
                    required: true,
                    digits: true
                },
            },

            messages: {
                Name: {
                    required: "分类名称不能为空",
                    validInput: "名称不能包含特殊字符",
                },
                Weight: {
                    required: "分类排序权重不能为空",
                    digits: "只能输入大于等于0的整数"
                },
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

        $('#btnSave').click(function () {
            postData();
        });

        //$('#btnRemovePhoto').click(function () {
        //    $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
        //    $("#image").val('');
        //});

        jQuery.validator.addMethod("validInput", function (value, element) {
            var req = /^[^~!@#$%^&*()_+{}:"<>?！￥……（）——：“《》？\[\];',.\/，。、]+$/;
            if (!req.test(value)) {
                return false;
            }
            return true;
        }, "不能包含特殊字符");
    }

    return {
        init: function () {
            handleEdit();
            handleUploadify();
        },
        //ShiftTop: ShiftTop,
        //ShiftBotton: ShiftBotton,
        //ShiftUp: ShiftUp,
        //ShiftDown: ShiftDown,
        //editCategoryingCategory: editCategoryingCategory,
        //saveData: saveData
    };
}();