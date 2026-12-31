var Edit = function () {

    //图片初始化
    var imageInit = function () {
        //初始化封面图片上传
        App.uploadifive("fileReplyImg", "上传", 56, 25, "fileReplyImg", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw >500 || ph > 500) {
                            App.showTips("请上传宽、高不超过500PX，大小在 2MB 以内的图片.建议尺寸200PX*200PX；");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 850, 1);
                        $("#imgReply").attr("src", src);
                        $("#ReplyImg").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    App.showTips(resJSON.e || resJSON.d.msg);
                }
            }
        });
    }

    var callInterface = function (id) {
        id = id || 0;
        var type = 0;
        var jumpTypeValue = $("#JumpType").val();
        switch (jumpTypeValue) {
            case "4":
                type = 1;
                break;
            case "5":
                type = 2;
                break;
        }
        var postData = {
            MallID: $("#hidMallID").val(),
            CategoryType: type,
            CategoryID: id
        }
        var pageContent = $('#selListOrDetail');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            url: "/api/mp/Promotion/GetCategoryTypeList",
            // url: Menu.siteUrl_API_Home10 + "Promotion/GetCategoryTypeList",
            success: function (res) {
                if (res.m == 1) {
                    if (id == 0) {
                        var str = "";
                        if ($("#hidselOneID").val() == "0") {
                            str = '<option value="0" selected>--请选择--</option>';
                        } else {
                            str = '<option value="0">--请选择--</option>';
                        }
                        if (res.d.length > 0) {
                            res.d.forEach(function (item) {
                                if ($("#hidselOneID").val() == item.CategoryID) {
                                    str += '<option selected value="' + item.CategoryID + '">' + item.CategoryName + '</option>';
                                } else {
                                    str += '<option value="' + item.CategoryID + '">' + item.CategoryName + '</option>';
                                }
                            });
                        }

                        if ($("#hidselOneID").val() != "0" && $("#hidselTwoID").val() != "0") {
                            callInterface($("#hidselOneID").val());
                        }

                        $("#selOneID").html(str);

                    } else {
                        var str = "";
                        if ($("#hidselTwoID").val() == "0") {
                            str = '<option value="0" selected>--请选择--</option>';
                        } else {
                            str = '<option value="0">--请选择--</option>';
                        }
                        if (res.d.length > 0) {
                            res.d.forEach(function (item) {
                                if ($("#hidselTwoID").val() == item.CategoryID) {
                                    str += '<option selected value="' + item.CategoryID + '">' + item.CategoryName + '</option>';
                                } else {
                                    str += '<option value="' + item.CategoryID + '">' + item.CategoryName + '</option>';
                                }
                                //str += '<option value="' + item.CategoryID + '">' + item.CategoryName + '</option>';
                            });
                        }
                        $("#selTwoID").html(str);
                    }
                }
            },
            error: function (res) {

                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    var dataSubmit = function () {
        if (formTips()) {
            var form = $("#formInfo");
            App.blockUI(form, false);
            if (form.validate().form) {
                // 临时启用 disabled 字段，确保 serializeObject 能收集到值
                var disabledFields = form.find('select:disabled, input:disabled');
                disabledFields.prop('disabled', false);

                var formData = form.serializeObject();

                // 恢复 disabled 状态
                disabledFields.prop('disabled', true);

                var msgType = $("#selMessageType").val();
                if (msgType == "3") {
                    formData.replyDesc = formData.Content;
                }

                // V2 接口：POST + JSON，请求体为 { ticket: formData }
                var postData = {
                    ticket: formData
                }

                $.ajax({
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    url: "/api/mp/PQRTCodeV2/ticketModifyPost",
                    success: function (res) {
                        App.unblockUI(form);
                        if (res.m !== 1) {
                            alert("修改失败！");
                        } else {
                            alert("修改成功！");
                            window.location.href = '/a/mp/PQR/PQRTCode/List?groupID=1&mallid=' + $("#hidMallID").val();
                        }
                    },
                    error: function (res) {
                        App.unblockUI(form);
                    }
                });
            }
            App.unblockUI(form);
        }
    }

    var formTips = function () {

        // 回复内容类型
        var msgType = $("#selMessageType").val();       
        if (msgType == 1 || msgType == "2") {
            if ($("#txt_ReplyTitle").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length == 0 || $("#txt_ReplyTitle").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length > 128) {
                alert("回复内容标题必须64个汉字以内");
                return false;
            }
            if ($("#ReplyImg").val() == "") {
                alert("请上传回复封面图片");
                return false;
            }
        }
        if (msgType == "3") {
            if ($("#txtContent").val().trim().replace(/[^\u0000-\u00ff]/g, "aa").length == 0) {
                alert("请填写小程序文本消息的文本内容");
                return false;
            }
        }
        return true;
    }

    //导出数据
    var dataExport = function () {
        if (confirm("确定导出全部数据吗")) {
            var pageContent = $('#formInfo');
            App.blockUI(pageContent, false);
            // V2 接口：POST + JSON，参数为 mallId、ticketId
            var postData = {
                mallId: $("#hidMallID").val(),
                ticketId: $("#hidID").val()
            }
            $.ajax({
                type: "Post",
                data: JSON.stringify(postData),
                contentType: 'application/json',
                url: "/api/mp/PQRTCodeV2/deliveryPointExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $("#divMsg2").html(res.d.message);
                        $('#divShow').modal('show');
                    } else {
                        $("#divMsg2").html(res.d.message);
                        $('#divShow').modal('show');
                    }
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    var handleForm = function () {
        imageInit();

        if ($("#selListOrDetail").val() == "1") {
            callInterface();
        }

        //导出数据
        $("#btnExport").click(function () {
            dataExport();
        });

        //修改
        $("#btn_Save").click(function () {
            dataSubmit();
        });
    }

    return {
        init: function () {
            handleForm();
        },
        callInterface: callInterface
    }
}();