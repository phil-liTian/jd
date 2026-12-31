var List = function () {
    let testResultText = "";
    let traceId = "";
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallId=" + Tools.GetParam('mid');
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
                if (res?.success) {
                    const { Data, TotalCount } = res.Data
                    var container = document.getElementById('list');
                    var template = document.getElementById('listview-template').innerHTML;
                    var data = {
                        list: Data,
                        ocrMallLock: {
                            IsLockTemplateLevel: false,
                            IsLockShopAlias: false,
                            IsLockInvoiceAlias: false,
                            IsLockTradeAmountPrefix: false,
                            AutomationAmountMode: 0,
                            IsLockTradeDatePrefix: false,
                            IsLockTradeTimePrefix: false,
                            IsLockTradeNoPrefix: false
                        },
                        mallID: Tools.GetParam('mid')
                    };
                    container.innerHTML = nunjucks.renderString(template, data);
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: 20,
                        totalPageCount: TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.searchData({0})"
                    });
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
        var rqData = "mallId=" + Tools.GetParam('mid').trim();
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
        var rqData = "mallId=" + Tools.GetParam('mid').trim();
        rqData += "&shopId=" + $("#ShopID").val();
        rqData += "&shopName=" + $("#ShopName").val();
        rqData += "&exportTime=" + $("#ShopAliasExportTime").val();
        rqData += "&exportType=" + $("#ExportType").val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/api/user/OCRTemplate/ExportOcrTemplateAutoMation?" + rqData,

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
    //删除
    var removeTemplate = function (templateId) {
        $('#divConfirm').modal('show');
        $("#btnConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                templateId: templateId
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/RemoveOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "删除成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('删除失败，请重试!');
                }
            });
        }));
    };
    //启用禁用(1启用，0禁用)
    var updateStatusTemplate = function (templateId, status) {
        $('#divStatusConfirm').modal('show');
        $("#btnStatusConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                templateId: templateId,
                status: status
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/UpdateStatusOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "操作成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    };
    //更新模板锁定状态(1:模板等级2:商户一级识别符3:商户二级识别符4:发票识别符)
    var updateOcrTemplatelock = function (mallId, shopId, templateId, locktype, status) {
        $('#divLockStatusConfirm').modal('show');
        $("#btnLockStatusConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                mallId: mallId,
                shopId: shopId,
                templateId: templateId,
                locktype: locktype,
                status: status
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/UpdateOcrTemplateLock",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "操作成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    };
    var updateAutomationAmountMode = function (mallId, shopId, templateId, mode) {
        $('#divUpdateAmountModeConfirm').modal('show');
        $("#btnUpdateAmountModeConfirm").one("click", (function () {
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            var rqData = {
                mallId: mallId,
                shopId: shopId,
                templateId: templateId,
                mode: mode
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/UpdateAutomationAmountMode",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "操作成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }));
    };
    //测试
    var testOcrTemplate = function (mallId) {
        $('#divTestBox').modal('show');
        $("#testResult").text("");
        $("#TestUrl").val("");
        $("#btnTest").unbind("click").click(function () {
            $("#testResult").text("");
            var pageContent = $('#divTestBox').closest('.portlet');
            App.blockUI(pageContent, false);
            var url = $("#TestUrl").val();
            if (!url) {
                $("#testResult").text('URL不能为空!');
                return;
            }
            var rqData = {
                mallId: mallId,
                url: url
            };
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/TestOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    testResultText = res.Data;
                    traceId = res.traceId;
                    $("#testResult").text(res.Data);
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $("#testResult").text(res.Message);
                }
            });
        });
    };
    var OcrText = function (detailType) {
        if (traceId == "")
            return;
        $("#testResult").text("");

        var rqData = {
            traceId: traceId,
            detailType: detailType
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/user/OCRTemplate/GetOCRDiscernResultDetail",
            success: function (res) {
                if (detailType == 5 || detailType == 6) {
                    var data = res.Data.replace(/\[\r\n/g, "").replace(/,\r\n/g, "").replace(/]/g, "");
                    $("#testResult").text(data);
                }
                else { $("#testResult").text(res.Data); }
            },
            error: function (res) {
                $("#testResult").text(res.Message);
            }
        });
    };
    //同步
    var syncOcrTemplate = function (mallId) {
        $('#divSyncBox').modal('show');
        $("#btnSync").unbind("click").click(function () {
            var pageContent = $('#divSyncBox').closest('.portlet');
            App.blockUI(pageContent, false);
            var syncType = $("#syncType").val();
            if (!syncType || syncType == "0") {
                App.showTips('请选择同步模式!');
                return;
            }
            var rqData = {
                mallId: mallId,
                syncType: $("#syncType").val()
            };
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/OCRTemplate/SyncOCRShopTemplate",
                success: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.success ? "操作成功！" : res.Message);
                    searchData();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        });
    };
    var handleForm = function () {

        $('#btnSearch').click(function () {
            searchData();
        });
        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii:ss',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            minuteStep: 1,
            minView: 0,
            clearBtn: true,
            language: 'cn'
        });
        $(".form_date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            minuteStep: 1,
            minView: "month",
            clearBtn: true,
            language: 'cn'
        });
        //$("#btnConfirm").click(function () {
        //    removeTemplate();
        //});
        //$("#btnStatusConfirm").click(function () {
        //    updateStatusTemplate();
        //});
        $("#ImportOcrTemplate").click(function () {
            $('#divError').hide();
            $("#divError span").eq(1).html("");
            $("#divImportOcrTemplate").modal("show");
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

        $('.btn_tab').click(function () {
            $('.btn_tab').removeClass("green");
            $(this).addClass("green");
            if ($(this).data("id") == 1) { $("#testResult").text(testResultText); }
            if ($(this).data("id") == 2) { OcrText(5); }
            if ($(this).data("id") == 3) { OcrText(6); }

            if ($(this).data("id") == 4) { OcrText(1); }
            if ($(this).data("id") == 5) { OcrText(2); }
            if ($(this).data("id") == 6) { OcrText(3); }
            if ($(this).data("id") == 7) { OcrText(4); }
        });
    }

    /*
    fixedTable 
    固定表格左列
*/
    var fixedTableLeftColumn = function (ftable, fwrap, frnum) {

        if (!ftable)
            ftable = $('.fixed_table table');
        var ftobj = $('.fixed_table table tbody tr').eq(0).find('td').length;
        if (!fwrap)
            fwrap = $('.col-md-12 .portlet-body');
        if (!frnum)
            frnum = '1';

        var tw = ftable.width();
        var pw = fwrap.width();

        if (ftable.length > 0 && ftobj > 1 && tw > pw) {
            //fixedtable
            var tableFix = $('.fixed_table table').DataTable({
                scrollX: true,
                paging: false,
                fixedHeader: false,
                bPaginate: false, //翻页功能
                bLengthChange: false, //改变每页显示数据数量
                bFilter: false, //过滤功能
                bSort: false, //排序功能
                bInfo: false,//页脚信息
                bAutoWidth: true,

                fixedColumns: {
                    rightColumns: 0,
                    leftColumns: frnum
                }
            });

            //当屏幕大小变化时，重新调整table的
            $(window).resize(function () {
                // 重新绘制表格
                tableFix.draw();
            });

        }

        //修复dropdownmenu
        dropdown = $('.fixed_table table .dropdown-menu');

        dropdown.parent().on('shown.bs.dropdown', function () {
            var $menu = $("ul", this);
            width = $menu.width();
            offset = $menu.offset();
            position = $menu.position();
            $('body').append($menu);
            $menu.show();
            $menu.css('position', 'absolute');
            $menu.css('top', (offset.top) + 'px');
            $menu.css('left', (offset.left) + 'px');
            $menu.css('width', (width) + 'px');
            $(this).data("myDropdownMenu", $menu);
        });
        dropdown.parent().on('hide.bs.dropdown', function () {
            $(this).append($(this).data("myDropdownMenu"));
            $(this).data("myDropdownMenu").removeAttr('style');
        });

    }
    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            //window.showChangeEnable = showChangeEnable;
            window.showExport = showExport;
            window.showShopAliasExport = showShopAliasExport;
            window.removeTemplate = removeTemplate;
            window.updateStatusTemplate = updateStatusTemplate;
            window.testOcrTemplate = testOcrTemplate;
            window.syncOcrTemplate = syncOcrTemplate;
            window.updateOcrTemplatelock = updateOcrTemplatelock;
            window.updateAutomationAmountMode = updateAutomationAmountMode;
        },
        fixedTableLeftColumn: fixedTableLeftColumn
    };
}();

$.extend({
    Upload: {
        InitUploadifyH5: function () {
            $("#file_OcrTemplate").uploadifive({
                'auto': false,//是否自动上传
                'multi': false,//是否允许多文件上传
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
                'uploadScript': "/OCRTemplate/UploadOCRTemplate?mallId=" + Tools.GetParam('mid').trim(),//定义服务器访问路径
                //'uploadLimit': 1,    //上传文件数
                'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
                'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
                'fileSizeLimit': 29300,//上传文件大小设置 最大设置30M
                'onSelect': function (file) {
                    $('#divError').hide();
                    $("#btn_FileSave").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("确定");
                    if ($('#file_OcrTemplate').data('uploadifive').queue.errors > 0) {
                        $('#file_OcrTemplate').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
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
                    if ($('#file_OcrTemplate').data('uploadifive').queue.count === 0) {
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
                    javascript: $('#file_OcrTemplate').uploadifive('upload');
                }
                return true;
            });
        }
    }
});