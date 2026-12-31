
$.extend({
    Upload: {
        InitUploadifyH5: function () {
            $("#file_excel").uploadifive({
                'auto': false,
                'multi': false,
                'buttonText': "选择文件",
                'fileType': [
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "application/vnd.ms-excel"
                ], // "*.xlsx;*.xls;*.csv;",
                'width': 90,
                'height': 29,
                'queueID': "file_picture_queueID",
                'removeCompleted': true,
                'uploadScript': mpGlobalUtils.createRequestPath("/Service/ExcelUserAndMallcard"),
                //'uploadLimit': 1,    //上传文件数
                'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
                'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
                'onSelect': function (file) {
                    $('#divError').hide();
                    $("#btn_Save").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                    if ($('#file_excel').data('uploadifive').queue.errors > 0) {
                        $('#file_excel').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                        $("#file_picture_queueID").html('');
                    }

                },
                'onUpload': function (file) {

                    if (file === 0) {
                        App.showTips("请选择文件！");
                        $.Business.isSave = true;
                        $("#btn_Save").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                        return false;
                    }
                },
                'onProgress': function () {
                    //$("#msg").show().text("文件上传中...");
                    //var pageContent = $("#formInfo");
                    //App.blockUI(pageContent, false);
                },
                'onError': function () {
                    if (arguments[0] === "FORBIDDEN_FILE_TYPE") {
                        App.showTips("上传的文件格式有误");
                    } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                        App.showTips("只能上传一个文件");
                    }
                },
                'onUploadComplete': function (file, data, response) {
                    if (data !== null) {
                        data = JSON.parse(data);
                        if (data.IsSuccess) {
                            $('#divError').show();
                            if (data.err != null && data.err != "") {
                                $("#divError span").eq(1).html("成功【" + data.err + "】");
                            } else {
                                $("#divError span").eq(1).html("成功");
                            }
                        }
                        else {
                            $('#divError').show();
                            $("#divError span").eq(1).html("失败【" + data.err + "】");
                        }
                    }
                    $.Business.isSave = true;
                    $("#btn_Save").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                }
            });
            var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
            $("#uploadifive-file_excel").attr("style", $("#uploadifive-file_excel").attr("style") + uploadstyle);
        }
    },
    Business: {
        mallID: '',
        IsUploadFile: 0,
        isSave: true,
        groupid: '',
        BindClick: function () {
            $("#btn_Save").click(function () {
                if ($.Business.isSave) {
                    if ($('#file_excel').data('uploadifive').queue.count === 0) {
                        App.showTips("请选择文件");
                        return false;
                    }

                    $("#btn_Save").removeClass("btn-primary").addClass("btn-lg").addClass("active")
                        .html("加载中...");
                    $('#divError').hide();
                    $("#divError span").eq(1).html("");
                    $.Business.isSave = false;
                    $('#file_excel').data('uploadifive').settings.formData = {
                        "mallID": $.Business.mallID
                    }; //动态更改formData的值
                    javascript: $('#file_excel').uploadifive('upload');
                }
                return true;
            });
        }
    }
});

