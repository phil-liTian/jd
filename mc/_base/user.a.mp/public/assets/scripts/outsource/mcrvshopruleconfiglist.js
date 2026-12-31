var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        let mallID = $('#MallID').val() || ''
        var rqData = "mallID=" + mallID;
        rqData += "&shopID=" + $("#ShopID").val();
        rqData += "&shopName=" + $("#ShopName").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/McRVShopRuleConfigListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    const { RvShopRuleConfigList, TotalCount } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: RvShopRuleConfigList
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
                    document.querySelectorAll('.ocr-template-btn').forEach(function(el) {
                        checkPermission(['OCRTemplateList'], el);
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

    //修改上线状态
    var showChangeEnable = function (id, type) {
        $("#selShopRuleID").val(id);
        $("#isEnable").val(type);
        if (type == 0) {
            $("#isEnableTips").text("禁用");
        } else {
            $("#isEnableTips").text("启用");
        }

        $("#divIsEnable").modal("show");
    }

    var changeEnable = function () {
        var rqData = "id=" + $("#selShopRuleID").val();
        rqData += "&type=" + $("#isEnable").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OutSource/UpdateShopRuleIsEnable",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.Message);
                    if (res.success) {
                        searchData();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }
    //导出
    var showExport = function () {
        let mallID = $('#MallID').val() || ''
        var rqData = "mallID=" + mallID;
        rqData += "&shopID=" + $("#ShopID").val();
        rqData += "&shopName=" + $("#ShopName").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            //data: rqData,
            url: "/api/user/OutSource/ExportRVShopRuleByCondition?" + rqData,

            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess || res.Message);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }
    var download = function () {
        var mallId = $("#MallID").val();
        if (!mallId || mallId == null || mallId == "")
            mallId = 0;
        var url = Menu.$SiteDomain_Home + "export/mlist?mallID=" + mallId;
        window.open(url);
    }
    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#btnConfirm").click(function () {
            changeEnable();
        });

        $("#InportShopRule").click(function () {
            $('#divError').hide();
            $("#divError span").eq(1).html("");
            $("#divImportShopRule").modal("show");
        });
        $('#ExportShopRule').click(function () {
            showExport();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showChangeEnable = showChangeEnable;
            window.showExport = showExport;
        },
        download: download
    };
}();

$.extend({
    Upload: {
        InitUploadifyH5: function () {
            $("#file_ShopRule").uploadifive({
                'auto': false,//是否自动上传
                'multi': false,//是否允许多文件上传
                'buttonText': "选择文件",//定义上传按钮显示的文字
                'fileType': [
                    "application/zip",
                    "application/x-zip-compressed"
                ], // "*.xlsx;*.xls;*.csv;",//允许上传的文件类型。
                'width': 90,
                'height': 29,
                'queueID': "file_picture_queueID",
                'removeCompleted': true,
                'uploadScript': "/api/user/OutSource/UploadRVShopRule",//定义服务器访问路径
                //'uploadLimit': 1,    //上传文件数
                'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
                'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
                'fileSizeLimit': 29300,//上传文件大小设置 最大设置30M
                'onSelect': function (file) {
                    $('#divError').hide();
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                    if ($('#file_ShopRule').data('uploadifive').queue.errors > 0) {
                        $('#file_ShopRule').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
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
                        if (data.IsSuccess) {
                            App.showTips("成功！");
                            window.location.reload();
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
                    if ($('#file_ShopRule').data('uploadifive').queue.count === 0) {
                        App.showTips("请选择文件");
                        return false;
                    }

                    $("#btn_FileSave").removeClass("btn-primary").addClass("btn-lg").addClass("active")
                        .html("加载中...");
                    $('#divError').hide();
                    $("#divError span").eq(1).html("");
                    $.Business.isSave = false;
                    //$('#file_ShopRule').data('uploadifive').settings.formData = {
                    //    "mallID": $.Business.mallID
                    //}; //动态更改formData的值
                    javascript: $('#file_ShopRule').uploadifive('upload');
                }
                return true;
            });
        }
    }
});