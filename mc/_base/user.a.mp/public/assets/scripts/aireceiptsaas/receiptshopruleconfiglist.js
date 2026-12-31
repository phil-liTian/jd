var List = function () {
    // 格式化时间
    var formatTime = function (dateStr) {
        if (!dateStr) return '';
        var d = new Date(dateStr);
        var pad = function (n) { return n < 10 ? '0' + n : n; };
        return d.getFullYear() + '-' + pad(d.getMonth() + 1) + '-' + pad(d.getDate()) + ' ' + pad(d.getHours()) + ':' + pad(d.getMinutes()) + ':' + pad(d.getSeconds());
    };

    // 渲染列表视图（使用 Nunjucks 模板）
    var renderListView = function (data) {
        console.log('[renderListView] 开始渲染，data:', data);
        var sitePath = $('#SitePath').val() || '';
        console.log('[renderListView] sitePath:', sitePath);
        
        // 兼容两种数据结构：Items 或 Data
        var items = data.Items || data.Data || [];
        console.log('[renderListView] items 数量:', items.length, 'items:', items);
        if (!data || items.length === 0) {
            console.log('[renderListView] 无数据，返回{{ NoDataTemplate.td(5) }}提示');
            return '<div class="tableinner fixed_table"><table class="table table-striped table-bordered table-hover"><tbody><tr><td style="text-align: center" colspan="8">{{ NoDataTemplate.td(5) }}....</td></tr></tbody></table></div>';
        }
        
        // 使用 nunjucks 渲染模板
        var template = document.getElementById('b-template');
        var templateHtml = template.innerHTML;
        
        // 处理列表数据（兼容大小写字段名）
        var list = items.map(function(item) {
            return {
                ID: item.ID || item.Id,
                MallID: item.MallID || item.MallId || '',
                MallName: item.MallName || '',
                ShopID: item.ShopID || item.ShopId || '',
                ShopName: item.ShopName || '',
                IsEnable: item.IsEnable,
                UpdateTime: item.UpdateTime,
                UpdateTimeFormatted: formatTime(item.UpdateTime),
                Updator: item.Updator || ''
            };
        });
        
        // 渲染表格
        var html = nunjucks.renderString(templateHtml, {
            list: list,
            SitePath: sitePath
        });
        
        // 分页容器
        html += '<div class="dataTables_paginate paging_bootstrap"><div id="pager"></div></div>';
        
        return html;
    };

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var params = {
            mallID: Menu.mallID,
            shopID: $('#ShopID').val(),
            shopName: $('#ShopName').val(),
            pageIndex: pageIndex,
            pageSize: 20
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            url: '/api/user/AiReceiptSaaS/ReceiptShopRuleConfigListView',
            type: 'POST',
            async: false,
            data: params,
            success: function(res) {
                App.unblockUI(pageContent);
                if (res && res.Data) {
                    console.log('[searchData] 有 Data，准备渲染列表');
                    var html = renderListView(res.Data);
                    console.log('[searchData] 渲染后的 HTML 长度:', html ? html.length : 0);
                    $('#list').html(html);
                    console.log('[searchData] #list 元素内容已设置，子元素数量:', $('#list').children().length);
                    
                    // 初始化分页组件（兼容 Total 和 TotalCount）
                    var total = res.Data.Total || res.Data.TotalCount || 0;
                
                    if (total > res.Data.PageSize) {
                        $('#pager').mcPager({
                            pageIndex: res.Data.PageIndex,
                            pageSize: res.Data.PageSize,
                            totalPageCount: total,
                            className: "pagination",
                            ajaxProviderFormat: "List.searchData({0})"
                        });
                    }
                } else {
                    console.log('[searchData] 无 Data，显示{{ NoDataTemplate.td(5) }}');
                    $('#list').html(renderListView(null));
                }
            },
            error: function(err) {
                console.log('%c ===>', 'font-size:20px;color:#5c5c;', err)
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        // MpService.AiReceiptSaaS.getShopRuleList(params).then(function (res) {
         
        // }).catch(function (err) {
        //     console.log('%c ===>', 'font-size:20px;color:#5c5c;', err)
        //     App.unblockUI(pageContent);
        //     App.showTips('操作失败，请重试!');
        // });

        return false;
    };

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
    };

    var changeEnable = function () {
        var params = {
            id: $("#selShopRuleID").val(),
            type: $("#isEnable").val()
        };

        // MpService 中缺少此接口，暂时保留 $.ajax 调用
        $.ajax({
            type: "POST",
            data: params,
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
    };

    //导出
    var showExport = function () {
        var rqData = {
            mallID: +$('#MallID').val(),
        };
         var shopID = $("#ShopID").val();
        if (shopID !== "" && shopID != null) {
            rqData.shopID = shopID;
        }
        var shopName = $("#ShopName").val();
        if (shopName !== "" && shopName != null) {
            rqData.shopName = shopName;
        }

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        // MpService 中缺少此接口，暂时保留 $.ajax 调用
        $.ajax({
            type: "POST",
            url: "/api/user/OutSource/ExportRVShopRuleByCondition",
            data: rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess || res.Message);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) {
                if (status == 'timeout') {
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });
    };

    var download = function () {
        var mallId = $("#MallID").val();
        if (!mallId || mallId == null || mallId == "")
            mallId = 0;
        var url = Menu.$SiteDomain_Home + "export/mlist?mallID=" + mallId;
        window.open(url);
    };

    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });

        // 新增按钮：动态设置 mallID
        $('#btnAddNew').click(function() {
            var mallID = Menu.mallID;
            var hrefTemplate = $(this).data('href-template');
            window.open(hrefTemplate + mallID, '_blank');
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
    };

    return {
        init: function () {
          
            // 从 Menu.mallID 获取项目ID
            var mallID = Menu.mallID || '';
            
            handleForm();
            searchData();
            window.showChangeEnable = showChangeEnable;
            window.showExport = showExport;
        },
        searchData: searchData,
        download: download
    };
}();

$.extend({
    Upload: {
        InitUploadifyH5: function () {
            $("#file_ShopRule").uploadifive({
                'auto': false,
                'multi': false,
                'buttonText': "选择文件",
                'fileType': [
                    "application/zip",
                    "application/x-zip-compressed"
                ],
                'width': 90,
                'height': 29,
                'queueID': "file_picture_queueID",
                'removeCompleted': true,
                // 中端 Java 服务要求 multipart 字段名为 file（默认 Filedata 会报 Required part 'file' is not present）
                'fileObjName': 'file',
                // MpService 中缺少此接口，uploadifive 直接上传到原始路径
                'uploadScript': "/api/user/OutSource/UploadRVShopRule?MallID=" + $('#MallID').val(),
                'queueSizeLimit': 1,
                'overrideEvents': ['onDialogClose', 'onError'],
                'fileSizeLimit': 29300,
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
                    } else {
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
                        } else {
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
                    javascript: $('#file_ShopRule').uploadifive('upload');
                }
                return true;
            });
        }
    }
});