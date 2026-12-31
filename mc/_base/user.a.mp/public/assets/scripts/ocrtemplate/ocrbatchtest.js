var BatchTest = function () {
    var form = $('#formTest');
    //新增、编辑
    var postData = function () {
        var pageContent = $('#formTest');
       
        var formData = form.serializeObject();
        if (formData.SampleRangeType == 2 || formData.SampleRangeType == 3) {
            if (formData.SampleFilePath == "" || formData.SampleFilePath == undefined) {
                App.showTips('请上传样本');
                return ;
            }
        }
        if (formData.TemplateType == 2 ) {
            if (formData.TemplateFilePath == "" || formData.TemplateFilePath == undefined) {
                App.showTips('请上传模版');
                return;
            }
        }
        App.blockUI(pageContent, false);
        console.log(formData);
        if(formData.SubmitTimeStart) formData.SubmitTimeStart = formData.SubmitTimeStart + ' 00:00:00'
        if(formData.SubmitTimeEnd) formData.SubmitTimeEnd = formData.SubmitTimeEnd + ' 23:59:59'

        $.ajax({
            type: "POST",
            data: formData,
            url: "/api/user/OCRTemplate/OCRBatchTestTaskSave",
            success: function (res) {
                if (res.success == true) {
                    App.showTips("提交成功！", 3000, function () {
                        App.unblockUI(pageContent);
                        window.location.reload();
                    });
                }
                else {
                    App.unblockUI(pageContent);
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallId=" + $('#MallID').val();
        rqData += "&shopId=" + $("#ShopID").val();
        rqData += "&shopName=" + $("#ShopName").val();
        rqData += "&missConfigItem=" + $("#MissConfigItem").val();
        rqData += "&templateStatus=" + $("#TemplateStatus").val();
        rqData += "&shopBonusType=" + $("#ShopBonusType").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OCRTemplate/OCRTemplateListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableLeftColumn('', '', 6);

            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "mallId=" + $('#MallID').val().trim();
        rqData += "&shopId=" + $("#ShopID").val();
        rqData += "&shopName=" + $("#ShopName").val();
        rqData += "&missConfigItem=" + $("#MissConfigItem").val();
        rqData += "&templateStatus=" + $("#TemplateStatus").val();
        rqData += "&shopBonusType=" + $("#ShopBonusType").val();
        rqData += "&exportTime=" + $("#ExportTime").val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/api/user/OCRTemplate/ExportOCRShopTemplateList?" + rqData,

            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsgd").html(res.Message);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsgd").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }
    //导出自动化运维商户识别符
    var showShopAliasExport = function () {
        var rqData = "mallId=" + $('#MallID').val().trim();
        rqData += "&shopId=" + $("#ShopID").val();
        rqData += "&shopName=" + $("#ShopName").val();
        rqData += "&exportTime=" + $("#ShopAliasExportTime").val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/api/user/OCRTemplate/ExportOcrTemplateShopAlias?" + rqData,

            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsgd").html(res.Message);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsgd").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }

    var sampleChange = function () {
        var sample = $("input[type='radio'][name='SampleRangeType']:checked").val();
        if (sample == 1) {
            $("#div_submitTime").show();
            $(".div_uploadFile").hide();
        }
        if (sample == 2 || sample == 3) {
            $("#div_submitTime").hide();
            $(".div_uploadFile").show();
        }

    }
    var templateTypeChange = function () {
        var template = $("input[type='radio'][name='TemplateType']:checked").val();
        if (template == 1) {
            $(".div_templateTime").show();
            $(".div_uploadTemplate").hide();
        }
        if (template == 2) {
            $(".div_templateTime").hide();
            $(".div_uploadTemplate").show();
        }
    }

    var handleForm = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $("#divSubmitTime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            //clearBtn: true,
            language: 'cn'
        });
        $("#templateTime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii:ss',
            pickerPosition: 'bottom-left',
            minuteStep: 1,
            minView: 0,
            clearBtn: true,
            language: 'cn'
        });

        $('#btn_FileSave').click(function () {
            postData();
        });

        $("#ImportOcrSample").click(function () {
            $('#divError').hide();
            $("#divError span").eq(1).html("");
            $("#divImportOcrSample").modal("show");
        });
        //导出
        $('#ExportOcrTemplate').click(function () {
            $("#ExportTime").val("");
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });

        //导出
        $('#ExportOcrTemplateShopAlias').click(function () {
            $("#ShopAliasExportTime").val("");
            $("#divExportShopAliasForm").modal('show');
        });
        $('#btnShopAliasExportOK').click(function () {
            showShopAliasExport();
        });
        $('#btnShopAliasExportCancel').click(function () {
            $("#divExportShopAliasForm").modal("hide");
        });
    }
    return {
        init: function () {
            handleForm();
            //window.showChangeEnable = showChangeEnable;
            window.showExport = showExport;
            window.showShopAliasExport = showShopAliasExport;
            window.sampleChange = sampleChange;
            window.templateTypeChange = templateTypeChange;
        }
    };
}();

$.extend({
    Upload: {
        InitUploadifyH5: function () {

            $("#file_OcrSample").uploadifive({
                'auto': true,//是否自动上传
                'multi': true,//是否允许多文件上传
                'buttonText': "选择文件",//定义上传按钮显示的文字
                'fileType': [
                    "application/zip",
                    "application/x-zip-compressed"
                ],
                //"*.xlsx;*.xls;*.csv;",//允许上传的文件类型。
                'width': 90,
                'height': 29,
                'queueID': "file_picture_queueID",
                'removeCompleted': true,
                'uploadScript': "/OCRTemplate/UploadBatchTestFile",//定义服务器访问路径
                'uploadLimit': 10,    //上传文件数
                'queueSizeLimit': 10, //一次可以在队列中拥有的最大文件数
                'simUploadLimit': 10,//一次可上传的文件数量
                'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
                'fileSizeLimit': 29300,//上传文件大小设置 最大设置30M
                'formData': {},
                'onAddQueueItem': function (file) {
                    console.log(file.name);
                },

                'onSelect': function (file) {
                    $('#divError').hide();
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                    if ($('#file_OcrSample').data('uploadifive').queue.errors > 0) {
                        $('#file_OcrSample').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                        $("#file_picture_queueID").html('');
                    }

                },
                'onUpload': function (file) {

                    if (file === 0) {
                        App.showTips("请选择文件！");
                        $.Business.isSave = true;
                        $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                        return false;
                    }
                },
                'onProgress': function (file, evenet) {
                    console.log(file.name);
                    console.log(event.lengthComputable ? "文件上传进度可计算" : "文件上传进度不可计算");
                    console.log("文件已上传" + evenet.loaded + "字节");
                    console.log("文件总共" + evenet.total + "字节");
                },
                'onError': function () {
                    if (arguments[0] === "FORBIDDEN_FILE_TYPE") {
                        App.showTips("上传的文件格式有误");
                    } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                        App.showTips("只能上传一个文件");
                    } else if (arguments[0] === "FILE_SIZE_LIMIT_EXCEEDED") {
                        App.showTips("上传的文件整体大小不能超过30M");
                    } else if (arguments[0] == "404_FILE_NOT_FOUND") {
                        App.showTips("文件未上传成功或服务器存放文件的文件夹不存在");
                    }
                    else {
                        $('#divError').show();
                        $("#divError span").eq(1).html(arguments[0] + "：" + arguments[1].xhr.responseText);
                    }

                    $.Business.isSave = true;
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                },
                'onUploadComplete': function (file, data, response) {
                    if (data !== null) {
                        data = JSON.parse(data);
                        if (data.success) {
                            $("#SampleFilePath").val(data.filePath);
                            $("#SampleFileName").val(data.fileName);
                            $("#file_name").html(data.fileName);
                            //$('#divError').show();
                            //$("#divError span").eq(1).html("成功");
                        }
                        else {
                            //App.showTips("失败【" + data.err + "】");
                            $('#divError').show();
                            $("#divError span").eq(1).html("失败【" + data.err + "】");
                        }
                    }
                    $.Business.isSave = true;
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                }
            });

            $("#file_OcrTemplate").uploadifive({
                'auto': true,//是否自动上传
                'multi': true,//是否允许多文件上传
                'buttonText': "选择文件",//定义上传按钮显示的文字
                'fileType': [
                    "application/zip",
                    "application/x-zip-compressed"
                ],
                //"*.xlsx;*.xls;*.csv;",//允许上传的文件类型。
                'width': 90,
                'height': 29,
                'queueID': "file_template_queueID",
                'removeCompleted': true,
                'uploadScript': "/OCRTemplate/UploadBatchTestFile",//定义服务器访问路径
                'uploadLimit': 10,    //上传文件数
                'simUploadLimit': 10,//一次可上传的文件数量
                'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
                'fileSizeLimit': 29300,//上传文件大小设置 最大设置30M
                'onAddQueueItem': function (file) {
                    console.log(file.name);
                },

                'onSelect': function (file) {
                    $('#divError').hide();
                    $("#btn_TemplateSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                    if ($('#file_OcrTemplate').data('uploadifive').queue.errors > 0) {
                        $('#file_OcrTemplate').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                        $("#file_picture_queueID").html('');
                    }

                },
                'onUpload': function (file) {

                    if (file === 0) {
                        App.showTips("请选择文件！");
                        $.Business.isSave = true;
                        $("#btn_TemplateSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                        return false;
                    }
                },
                'onProgress': function (file, evenet) {
                    console.log(file.name);
                    console.log(event.lengthComputable ? "文件上传进度可计算" : "文件上传进度不可计算");
                    console.log("文件已上传" + evenet.loaded + "字节");
                    console.log("文件总共" + evenet.total + "字节");
                },
                'onError': function () {
                    if (arguments[0] === "FORBIDDEN_FILE_TYPE") {
                        App.showTips("上传的文件格式有误");
                    } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                        App.showTips("只能上传一个文件");
                    } else if (arguments[0] === "FILE_SIZE_LIMIT_EXCEEDED") {
                        App.showTips("上传的文件整体大小不能超过30M");
                    } else if (arguments[0] == "404_FILE_NOT_FOUND") {
                        App.showTips("文件未上传成功或服务器存放文件的文件夹不存在");
                    } else if (arguments[0] == "UPLOAD_LIMIT_EXCEEDED") {
                        App.showTips("上传的文件数量已经超出系统限制的文件！");
                    }

                    else {
                        $('#divError').show();
                        $("#divError span").eq(1).html(arguments[0] + "：" + arguments[1].xhr.responseText);
                    }

                    $.Business.isSave = true;
                    $("#btn_TemplateSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                },
                'onUploadComplete': function (file, data, response) {
                    if (data !== null) {
                        data = JSON.parse(data);
                        if (data.success) {
                            //App.showTips("成功！");
                            $("#TemplateFilePath").val(data.filePath);
                            $("#TemplateFileName").val(data.fileName);
                            $("#file_templatename").html(data.fileName);

                            //window.location.reload();
                            //$('#divError').show();
                            //$("#divError span").eq(1).html("成功");
                        }
                        else {
                            //App.showTips("失败【" + data.err + "】");
                            $('#divError').show();
                            $("#divError span").eq(1).html("失败【" + data.err + "】");
                        }
                    }
                    $.Business.isSave = true;
                    $("#btn_TemplateSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                }
            });

            var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
            $("#uploadifive-file_ShopRule").attr("style", $("#uploadifive-file_ShopRule").attr("style") + uploadstyle);
        }
    },
    Business: {
        IsUploadFile: 0,
        isSave: true,
        groupid: '',
        BindClick: function () {
            $("#btn_FileSave").click(function () {
                if ($.Business.isSave) {
                    if ($('#file_OcrSample').data('uploadifive').queue.count === 0) {
                        App.showTips("请选择文件");
                        return false;
                    }

                    $("#btn_FileSave").removeClass("btn-primary").addClass("btn-lg").addClass("active")
                        .html("加载中...");
                    $('#divError').hide();
                    $("#divError span").eq(1).html("");
                    $.Business.isSave = false;

                    javascript: $('#file_OcrSample').uploadifive('upload');
                }
                return true;
            });
        }
    }
});