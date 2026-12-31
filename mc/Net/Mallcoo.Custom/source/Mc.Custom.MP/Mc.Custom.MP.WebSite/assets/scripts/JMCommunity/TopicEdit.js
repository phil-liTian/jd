var Edit = function () {
    var topicModel = JSON.parse($("#hidModel").val());
    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#SmallImage").val(App.img_folder + "/" + resJSON.filePath);
                        $("#photoUploadify").parent("div").siblings("span").remove();
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("ThumbnailPhotoUploadify", "上传", 56, 25, "divThumbnailQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#ThumbnailPhotoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#BackGroundImage").val(App.img_folder + "/" + resJSON.filePath);
                        $("#ThumbnailPhotoUploadify").parent("div").siblings("span").remove();
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#SmallImage").val('');
        });

        $('#btnThumbnailRemovePhoto').click(function () {
            $("#ThumbnailPhotoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#BackGroundImage").val('');
        });


    }
    var AddPhoto = function () {
        App.uploadifive("photoCircleCouponUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#pic").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#SmallImage").val(App.img_folder + "/" + resJSON.filePath);
                    });

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    };


    $('#btnSave').click(function () {
        var form = $('#formMedal');
        if (form.validate().form()) {
            var pageContent = $('form');
            var timeArayy = $("#StartTime").val().split("~");
            var startTime = timeArayy[0];
            var endTime = $.trim(timeArayy[1]);
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            var id = $(this).attr("data-id");
            topicModel.Id= id,
            topicModel.MallID=Menu.mallID,
            topicModel.Name=formData.Name,
            topicModel.Desc= formData.Desc,
            topicModel.SmallImage=formData.SmallImage,
            topicModel.BackGroundImage=formData.BackGroundImage,
            topicModel.BaseJoinCount= formData.BaseJoinCount,
            topicModel.Rank=formData.Rank,
            topicModel.StartTime=startTime,
            topicModel.EndTime=endTime
            $.ajax({
                type: "Post",
                xhrFields: { withCredentials: true },
                url: "/JMCommunity/SaveTopic",
                data: topicModel,
                success: function (res) {
                    if (res.status) {
                        App.showTips('操作成功！', 2000, function () {
                            window.location.href = "/JMCommunity/TopicList?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');
                        });
                        App.unblockUI(pageContent);
                    } else {
                        alert("保存数据失败");
                        App.unblockUI(pageContent);
                    }
                },
                error: function (res) {
                    App.showTips('保存数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        }
    });
    //$("#btnCancel").on("click", function () {
    //    window.close();
    //});

    $('#StartTime').daterangepicker({
        "timePicker": true,
        "timePicker24Hour": true,
        "timePickerSeconds": true,
        "autoUpdateInput": false,
        "locale": {
            "separator": "~",
            "applyLabel": "确认",
            "cancelLabel": "删除",
            "format": "YYYY-MM-DD HH:mm:ss"
        }
    }
    );
    $('#StartTime').on('apply.daterangepicker', function (ev, picker) {
        $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
    });

    $('#StartTime').on('cancel.daterangepicker', function (ev, picker) {
        $(this).val('');
    });

    function GetCicleNameLength(that, maxLenth) {
        //当前输入字数
        var currentInputLength = $(that).val().length;
        $("#ciclenameLenth").html("当前已经输入" + currentInputLength + "字");
        if (currentInputLength > maxLenth) {
            var rangeoutlenth = currentInputLength - maxLenth;
            $(that).parent().find(".ciclenameLenth").html("当前输入" + currentInputLength + "字,超出<span style='color:red;'>" + rangeoutlenth + "</span>字");
        } else {
            $(that).parent().find(".ciclenameLenth").html("当前已经输入" + currentInputLength + "字");
        }
    }

    function HideInputLenth() {
        $(".ciclenameLenth").html("");
    }

    return {
        init: function () {
            handleUploadify();
            validateForm();
        },
        addPhoto: AddPhoto,
        getCicleNameLength: GetCicleNameLength,
        hideInputLenth: HideInputLenth
    };
    //表单校验
    function validateForm() {
        var form = $("#formMedal");
        //validate初始化
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        $(form).validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: true,
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    minlength: 5,
                    maxlength: 40
                },
                Desc: {
                    required: true,
                    maxlength: 40
                },
                SmallImage: {
                    required: true
                },
                BackGroundImage: {
                    required: true
                },
                StartTime: {
                    required: true
                },
                EndTime: {
                    required: true
                }
            },
            messages: {
                Name:
                {
                    required: "请填写话题名称",
                    minlength: jQuery.format("话题名称只能输入 5 到 40个文字"),
                    maxlength: jQuery.format("话题名称只能输入 5 和 40个文字"),
                },
                Desc:
                {
                    required: "请输入简介",
                    maxlength: jQuery.format("简介最多输入{0}个文字")
                },
                SmallImage: "请上传话题缩略图",
                BackGroundImage: "请上传话题背景图",
                StartTime: "请选择有效开始日期",
                EndTime: "请选择有效结束日期"
            },
            invalidHandler: function (event, validator) {
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) {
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
}();