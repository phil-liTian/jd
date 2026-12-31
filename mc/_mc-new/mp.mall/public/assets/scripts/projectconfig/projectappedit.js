var Edit = function () {
    var form = $('#form');

    //保存
    var saveSettings = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            var mallIdArray = [];
            if (formJson.MallIDs)
                $.each(formJson.MallIDs.split(","), function (i, item) {
                    if (item.length>0) {
                        mallIdArray.push(item);
                    }
                });
            formJson.MallIDs = mallIdArray;
            if (formJson.MallIDs.length == 0) {
                alert("请选择项目！");
                return false;
            }
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/ProjectConfig/DoSaveProjectApp",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.err, 1500, function () {

                            });
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    // 添加字段
    var addFeeType = function (obj) {
        var allmall=$("#hidRaw").val();
        if ($("#ProjectConfigID").val()!="") {
            var mids = $("#ProjectConfigID").find("option:selected").attr("mids");
            var jsonmids = JSON.parse(mids);//所有mallid对象
            var finObj = $(allmall);
            finObj.find("select[name='MallIDs'] option").each(function () {
                if ($(this).val() != "") {
                    var index = $.inArray(parseInt($(this).val()), jsonmids);
                    if (index == -1) {
                        $(this).remove();
                    }
                }
            });
            allmall = finObj;
        }

        $(obj).parents("thead").next().append(allmall);
        $("select[name='MallIDs']").select2({
            placeholder: "Select",
            allowClear: true
        });

    }

    // 删除字段
    function delFeeType(obj) {
        if (confirm("确认要删除该条数据？")) {
            $(obj).parents("tr").remove();
        }
    }

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength:30
                },
                Title: {
                    maxlength: 30
                },
                Desc: {
                    maxlength: 1000
                },
                ProjectConfigID: {
                    required:true,
                }
            },

            messages: {
                Name: {
                    required: "请填写名称",
                    maxlength:"长度不超过30个字符"
                },
                Title: {
                    maxlength: "长度不超过30个字符"
                },
                Desc: {
                    maxlength: "长度不超过1000个字符"
                },
                ProjectConfigID: {
                    required: "请选择集团项目",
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

        $('#btnSave').click(function () {
            saveSettings();
        });

        $("#ProjectConfigID").change(function () {
            var allmall = $("#hidRaw").val();
            if ($(this).val() != "") {
                var mids = $("#ProjectConfigID").find("option:selected").attr("mids");
                var jsonmids = JSON.parse(mids);//所有mallid对象
                var finObj = $(allmall);
                finObj.find("select[name='MallIDs'] option").each(function () {
                    if ($(this).val() != "") {
                        var index = $.inArray(parseInt($(this).val()), jsonmids);
                        if (index == -1) {
                            $(this).remove();
                        }
                    }
                });
                allmall = finObj;
            }
            //remove old
            $("#malltable tbody").children().remove();
            $("#malltable tbody").append(allmall);
        });

        App.uploadifive("PhotoUploadify", "上传", 56, 25, "divQueueForUploadify1", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 200 || ph != 200) {
                            window.alert("请上传200像素*200像素的图片");
                            return false;
                        }
                        $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 200, 1));
                        $("#Icon").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        }, "divQueueForUploadify1");

        $('#btnRemovePhoto').click(function () {
            $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
            $("#Icon").val('');
        });
    }

    return {
        init: function () {
            handleForm();
            window.addFeeType = addFeeType;
            window.delFeeType = delFeeType;
        },
    };
}();