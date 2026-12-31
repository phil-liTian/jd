var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&createTimeStart=" + $("#CreateTimeStart").val();
        rqData += "&createTimeEnd=" + $("#CreateTimeEnd").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/BatchUploadUpdateMemberListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#list').html(res);
                    const { Data, PageIndex, PageSize, TotalCount } = res.Data
                    const mockData = {
                        list: Data,
                        totalCount: TotalCount,
                        pageIndex: PageIndex,
                        pageSize: PageSize
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'list',
                        templateId: 'b-template',
                        data: mockData
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex || mockData.pageIndex,
                        pageSize: mockData.pageSize || 10,
                        totalPageCount:mockData.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //处理表单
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

        //initUploadFile();

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnAdd").click(function () {
            //意外关闭窗口后不需要保留之前上传的文件的话放开下面代码
            //$('#file_Member').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
            //$("#file_picture_queueID").html('');
            $("#divImportMember").modal('show');
        });
    }

    var changeTaskExecuteStatus = function (id) {
        $("#divExecuteTips").modal('show');

        $("#btnExecuteTask").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/MemberBatch/ChangeTaskExecuteStatus_BatchUpload?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.showTips(res.success ? "执行成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('执行失败，请重试!');
                }
            });
        }));
    }

    var changeTaskCancelStatus = function (id) {
        $("#divCancelTips").modal('show');

        $("#btnCancelTask").unbind().bind("click", (function () {
            var rqData = {
                id: id
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/MemberBatch/ChangeTaskCancelStatus_BatchUpload?mallID=" + $("#MallID").val()),
                success: function (res) {
                    App.showTips(res.success ? "取消成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.showTips('取消失败，请重试!');
                }
            });
        }));
    }

    var showBatchUploadTaskLog = function (id) {
        var pageContent = $('#list').closest('.portlet');
        //var pageContent = $('#TaskLogList');
        App.blockUI(pageContent, false);
        var rqData = {
            taskID: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/BatchUploadTaskLogByTaskIDListView?groupID=" + App.getQueryStringByName('groupID') + "&mallID=" + $("#MallID").val()),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divShowLog").modal('show');
                if (res != null && res != "") {
                    // $('#TaskLogList').html(res);
                    const mockData = {
                        list: res.Data
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'TaskLogList',
                        templateId: 'c-template',
                        data: mockData
                    });

                    $("#divShowLog").modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }

    ///下载异常TXT文件
    var downloadTxt = function (id) {
        window.location.href = mpGlobalUtils.createRequestPath("/Member/BatchUploadTaskDownloadTxt?id=" + id + "&mallID=" + $("#MallID").val());
        // $.ajax({
        //     type: "POST",
        //     url: mpGlobalUtils.createRequestPath("/Member/BatchUploadTaskDownloadTxt?id=" + id+ "&mallID=" + $("#MallID").val()),
        //     success: function (res) {
        //         window.open(res.data)
        //     },
        //     error: function (res) {
        //         App.showTips('操作失败，请重试!');
        //     }
        // });
    }
    //初始化文件上传
    var initUploadFile = function () {
        App.uploadMediaFile("file_Member", "选择文件", 56, 25, "file_picture_queueID", App.file_folder, App.UpLoadMediaType.BigFile,function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileType != "zip") {
                        App.showTips("只能上传zip格式文件");
                        return false;
                    }
                    //var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    $("#btn_FileSave").unbind().bind("click", (function () {
                        if ($('#file_Member').data('uploadifive').queue.count === 0) {
                            App.showTips("请选择文件");
                            return false;
                        }
                        var rqData = "mallID=" + $('#MallID').val();
                        rqData += "&fileName=" + resJSON.fileName+ "." + resJSON.fileType;
                        rqData += "&busType=" + 1;
                        rqData += "&fileUrl=" + App.file_folder + "/" + resJSON.filePath;

                        $.ajax({
                            type: "POST",
                            data: rqData,
                            url: mpGlobalUtils.createRequestPath("/Member/addBatchUploadTask"),
                            success: function (res) {
                                App.showTips(res.success ? "创建成功！" : res.Message, 2000, function () {
                                    window.location.reload();
                                });
                            },
                            error: function (res) {
                                App.showTips('创建失败，请重试!');
                            }
                        });
                    }));
                }
                else {
                    App.showTips(resJSON.err);
                    //window.alert(resJSON.err);
                }
            }
        });
    }

    //下载文件
    var downloadOSSFile = function (url) {
        window.open(mpGlobalUtils.createRequestPath("/MemberBatch/DownLoadOSSFile?mallID=" + $("#MallID").val() +"&url=" + getBigFileByUrl(url)));
        // $.ajax({
        //     type: "POST",
        //     data:{
        //         url: getBigFileByUrl(url)
        //     },
        //     url: mpGlobalUtils.createRequestPath("/MemberBatch/DownLoadOSSFile?url=" + getBigFileByUrl(url)),
        //     success: function (res) {
        //         window.open(res.data)
        //     },
        //     error: function (res) {
        //         App.showTips('操作失败，请重试!');
        //     }
        // });
    }

    //下载文件
    var downloadFailDataFile = function (id) {
        window.open(mpGlobalUtils.createRequestPath("/MemberBatch/BatchUploadTaskFailDataFileDownload?mallID=" + $("#MallID").val() +"&id=" + id));
        // $.ajax({
        //     type: "POST",
        //     url: mpGlobalUtils.createRequestPath("/MemberBatch/BatchUploadTaskFailDataFileDownload?mallID=" + $("#MallID").val() +"&id=" + id),
        //     success: function (res) {
        //         window.open(res.data)
        //     },
        //     error: function (res) {
        //         App.showTips('操作失败，请重试!');
        //     }
        // });
    }

    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData,
        changeTaskExecuteStatus: changeTaskExecuteStatus,
        changeTaskCancelStatus: changeTaskCancelStatus,
        showBatchUploadTaskLog: showBatchUploadTaskLog,
        downloadTxt: downloadTxt,
        downloadOSSFile: downloadOSSFile,
        downloadFailDataFile: downloadFailDataFile
    };
}();

$.extend({
    Upload: {
        InitUploadifyH5: function () {
            $("#file_Member").uploadifive({
                'auto': false,//是否自动上传
                'multi': false,//是否允许多文件上传
                'buttonText': "选择.zip格式文件",//定义上传按钮显示的文字
                'fileType': [
                    "application/zip",
                    "application/x-zip-compressed"
                ], // "*.xlsx;*.xls;*.csv;",//允许上传的文件类型。
                'width': 110,
                'height': 29,
                'queueID': "file_picture_queueID",
                'removeCompleted': true,
                'formData': { 'folder': App.file_folder, 'UpLoadFileType': App.UpLoadMediaType.BigFile },
                'uploadScript': App.UploadFileBaseURL,// "/Member/UploadExcelUserAndMallcard",//定义服务器访问路径
                //'uploadLimit': 1,    //上传文件数
                'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
                'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
                'fileSizeLimit': 51200, //30720,//上传文件大小设置 最大设置50M
                'onSelect': function (file) {
                    $('#divError').hide();
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                    if ($('#file_Member').data('uploadifive').queue.errors > 0) {
                        $('#file_Member').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                        $("#file_picture_queueID").html('');
                    }

                },
                'onUpload': function (file) {

                    if (file === 0) {
                        App.showTips("请选择文件！");
                        $.Business.isSave = true;
                        $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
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
                        //App.showTips("上传的文件格式有误");
                        App.showTips("请上传.zip格式文件");
                    } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                        App.showTips("只能上传一个文件");
                    } else if (arguments[0] === "FILE_SIZE_LIMIT_EXCEEDED") {
                        App.showTips("上传的文件整体大小不能超过50M");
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
                    if (data != null && file != null) {
                        var resJSON = eval('(' + data + ')');
                        if (resJSON.err == '') {
                            var rqData = "mallID=" + $('#MallID').val();
                            rqData += "&fileName=" + resJSON.fileName + "." + resJSON.fileType;
                            rqData += "&busType=" + 1;
                            rqData += "&fileUrl=" + App.file_folder + "/" + resJSON.filePath;

                            $.ajax({
                                type: "POST",
                                data: rqData,
                                url: mpGlobalUtils.createRequestPath("/Member/addBatchUploadTask"),
                                success: function (res) {
                                    App.showTips(res.success ? "创建成功！" : res.Message, 2000, function () {
                                        window.location.reload();
                                    });
                                },
                                error: function (res) {
                                    App.showTips('创建失败，请重试!');
                                }
                            });
                        }
                        else {
                            App.showTips(resJSON.err);
                            //window.alert(resJSON.err);
                        }
                    }

                    $.Business.isSave = true;
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                }
            });
            var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
            $("#uploadifive-file_Member").attr("style", $("#uploadifive-file_Member").attr("style") + uploadstyle);
        }
    },
    Business: {
        mallID: '',
        IsUploadFile: 0,
        isSave: true,
        groupid: '',
        BindClick: function () {
            $("#btn_FileSave").click(function () {
                if ($.Business.isSave) {
                    if ($('#file_Member').data('uploadifive').queue.count === 0) {
                        App.showTips("请选择文件");
                        return false;
                    }

                    $("#btn_FileSave").removeClass("btn-primary").addClass("btn-lg").addClass("active")
                        .html("加载中...");
                    $('#divError').hide();
                    $("#divError span").eq(1).html("");
                    $.Business.isSave = false;
                    //$('#file_Member').data('uploadifive').settings.formData = {
                    //    "mallID": $.Business.mallID
                    //}; //动态更改formData的值
                    javascript: $('#file_Member').uploadifive('upload');
                }
                return true;
            });
        }
    }
});