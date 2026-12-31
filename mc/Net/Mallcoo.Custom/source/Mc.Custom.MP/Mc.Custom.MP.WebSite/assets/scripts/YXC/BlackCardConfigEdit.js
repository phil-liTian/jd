var edit = function () {
    var init = function () {
        //图片 初始化
        App.uploadifive("BGImageUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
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
                        $("#imgBGImage").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#BGImage").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        handleEdit()

        //时间初始化
        dateTimeInit()


        $('#btnSave').click(function () {
            postData();
        });

        $("#MemberTagName").focus(function () {
            selectShop()
        });

    };

    //新增、编辑
    var postData = function () {
        var pageContent = $('#formData');
        if (pageContent.validate().form()) {
            var postData = $("#formData").serializeObject()
            if (isNullOrEmpty(postData.MemberTagID) || isNullOrEmpty(postData.CRMTagID)) {
                App.showTips('请配置相应标签!');
                return;
            }
            // 活动时间
            var timeArea = postData.TimeArea.split('~');
            postData.StartTime = timeArea[0];
            postData.EndTime = timeArea[1];
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: postData,
                url: "/YXC/SaveBlackCardConfig?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功！', 2000, function () {
                            window.location.href = "/YXC/BlackCardConfigList?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                        });
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });

        }
    };

    //时间初始化
    var dateTimeInit = function () {


        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(1, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD HH:mm:ss'), moment().format('YYYY-MM-DD HH:mm:ss')],
                '后7天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(7, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '后30天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(30, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '这个月': [moment().format('YYYY-MM') + '-01 00:00:00', moment().format('YYYY-MM') + '-' + moment().daysInMonth() + " 00:00:00"],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01' + " 00:00:00", moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 00:00:00"],
            },
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));

        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

    }


    var delBGImage = function () {
        $("#imgBGImage").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#BGImage").val("");
    }
    var handleEdit = function () {
        var form = $("#formData")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        handleEdit1Validate = form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true
                },
                TimeArea: {
                    required: true
                },
                MemberTagID: {
                    MemberTagID: true
                },
                CRMTagID: {
                    CRMTagID: true
                },
                BGImage: {
                    required: true
                }
            },
            messages: {
                Name: {
                    required: "请输入活动名称"
                },
                TimeArea: {
                    required: '请选择活动时间',
                },
                BGImage: {
                    required: "请上传页面背景图"
                },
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
        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("MemberTagID", function (value, element) {
            return value
        }, "请选择标签");
        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("CRMTagID", function (value, element) {
            return value
        }, "请输入标签");
    }

    var selectShop = function () {
        var MemberTagID = $("#MemberTagID").val();
        seller_shopIdList = [];
        if (MemberTagID) {
            seller_shopIdList.push(MemberTagID)
        }
        App.blockUI($("#formData"), false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/XTD/SelectMemberTagView?mallID=" + Tools.GetParam("mallid"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI($("#formData"));
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI($("#formData"));
            }
        });
    };
    var addTag = function (shops, sids) {
        $(shops).each(function (index, item) {
            $("#MemberTagName").val(item.Name);
            $("#MemberTagID").val(item.ID);
        })
    };
    var ChangeStatus = function (id,status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定禁用吗?" : "确定删除吗?");
        if(confirm(msg))
        {

        }
    }

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }

    var ConfirmClose = function () {
        location.href = Menu.siteUrl + "YXC/BlackCardConfigList?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
    };
    return {
        init: init,
        addTag: addTag,
        ChangeStatus: ChangeStatus,
        delBGImage: delBGImage,
        postData: postData,
        ConfirmClose: ConfirmClose,
    };
}();