var Edit = function () {
    var form = $('#formAdvertisement');
    //var formCondition = $('#formCondition');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formData = form.serializeObject();

            var postData = {
                formData: JSON.stringify(formData)
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/Advertisement/DoSaveAdvertisement_Group",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            window.location.reload();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //加载上传图片信息
    var handleUploadify = function () {
        //操作停车票号说明
        App.uploadifive("AdvertisementPhotoUploadify", "上传", 56, 25, "divAdvertisementPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (!(pw == 640 && ph == 1368)) {
                        //    window.alert("图片宽度为640px并且高度为1368px");
                        //    return false;
                        //}
                        $("#imgAdvertisementPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#AdvertisementPhoto").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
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
                AdvertisementName: {
                    required: true,
                    //判断广告名称不能相同
                    remote: {
                        url: "/Advertisement/CheckAdvertisementName_Group", //后台处理程序
                        async: false,
                        type: "Post",  //数据发送方式 
                        dataType: "json",
                        data: {
                            Mall_ID: function () { return $("#mallID").val(); },
                            AdvertisementName: function () { return $("#AdvertisementName").val(); },
                            ID: function () { return $("#id").val(); }
                        }
                    }
                },
                StartTime: {
                    required: true,
                    //判断开始时间必须大于数据库中最新一条广告的结束时间
                    remote: {
                        url: "/Advertisement/CheckStartTime_Group", //后台处理程序
                        async: false,
                        type: "Post",  //数据发送方式 
                        dataType: "json",
                        data: {
                            Mall_ID: function () { return $("#mallID").val(); },
                            StartTime: function () { return $("#StartTime").val(); },
                            EndTime: function () { return $("#EndTime").val(); },
                            ID: function () { return $("#id").val(); },
                            //Operate: function () { return $("#operate").val(); }
                        }
                    }//"/Advertisement/CheckStartTime?Mall_ID=" + $("#mallID").val() + "&StartTime=" + $("#StartTime").val()
                },
                EndTime: {
                    compareEndTime: true
                },
                AdvertisementPhoto: {
                    required: true
                },
                BGColor: {
                    required: true
                },
                ProjectAppID: {
                    required: true
                }
            },

            messages: {
                AdvertisementName: {
                    required: "广告名称不能为空",
                    remote: "广告名称已经存在，请重新填写"
                },
                StartTime: {
                    required: "开始时间不能为空",
                    remote: "已经存在一条广告的下线时间晚于该广告的上线时间，请重新设置"
                },
                EndTime: {
                    compareEndTime: "广告下线时间不能小于上线时间",
                },
                AdvertisementPhoto: {
                    required: "广告图不能为空"
                },
                BGColor: {
                    required: "背景颜色不能为空",
                },
                ProjectAppID: {
                    required: "请选择App名称"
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

        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        }
);

        jQuery.validator.addMethod("compareEndTime", function (value, element) {
            return !App.compareDateTime($("#StartTime").val(), value);
        }, "广告下线时间不能小于上线时间");

        //保存
        $('#btnSave').click(function () {
            postData();
        });


        //删除广告图片
        $('#btnAdvertisement').click(function () {
            $("#imgAdvertisementPhoto").attr("src", $("#imgAdvertisementPhoto").attr("defaultSrc"));
            $("#AdvertisementPhoto").val('');
        });

        //设置颜色显示格式
        $('#BGColor').colorpicker({
            format: 'hex'
        });

        //设置背景颜色
        $("#lbBGColor").css("background-color", $('#BGColor').val());
    }

    return {
        init: function () {
            handleEdit();
            handleUploadify();
        },
    };

}();