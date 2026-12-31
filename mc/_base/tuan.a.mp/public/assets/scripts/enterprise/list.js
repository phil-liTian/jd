var List = function () {
    var getting = false;
    
    // 渲染企业列表表格
    function renderEnterpriseTable(response, mallID) {
        // 处理不同格式的响应数据
        if (typeof response === 'string') {
            // 如果是HTML字符串，直接返回
            $('#divList').html(response);
            return;
        }
        
        // 如果返回的是JSON数据，使用Nunjucks模板渲染
        if (response && response.success && response.d && response.d.data) {
            var template = $('#EnterpriseListTemplate').html();
            console.log('template', template);
            
            var strHtml = nunjucks.renderString(template, response.d);
            $('#tbEnterpriseList').html(strHtml);
            
            // 处理权限控制
            $('[data-permission-cell]').each(function() {
                var $cell = $(this);
                var permission = $cell.data('permission');
                if (permission) {
                    checkPermission([permission], $cell[0]);
                }
            });
            
            // 初始化分页控件
            $("#pageContainer").mcPager({
                pageIndex: response.d.page,
                pageSize: response.d.pageSize,
                className: "pagination",
                totalPageCount: response.d.totalCount,
                ajaxProviderFormat: "List.getList({0})"
            });
            return;
        }
        
        // 默认情况
        $('#tbEnterpriseList').html('<tr><td colspan="14" style="text-align: center;">当前尚未创建任何企微配置</td></tr>');
    }
    
    //获取分页列表
    var getList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            name: $("#name").val(),
            status: $("#status").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
        };

        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/tuan/Enterprise/List",
            success: function (res) {
                console.log('res', res);
                
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 使用renderEnterpriseTable处理响应数据
                    if (typeof renderEnterpriseTable === 'function') {
                        renderEnterpriseTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                } else {
                    $('#tbEnterpriseList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }


    //执行删除操作
    var changeConfigStatus = function (id,status,text) {

        var rqData = {
            id: id,
            mallId: $("#mallID").val(),
            status: status
        };
        if (confirm(text)) {
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Enterprise/ChangeStatus",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getList();
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试！');
                }
            });
        }

    }

    //配置导出
    var configExport = function () {
        var rqData = {
            MallID: $("#mallID").val(),
            Name: $("#name").val(),
            Status: $("#status").val(),
        };

        $.ajax({
            url: "/Enterprise/Export",
            data: rqData,
            type: "post",
            success: function (res) {
                var msg;
                if (res.code !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
    }

    var handle = function () {

        //查询
        $("#btnSearch").click(function () {
            getList();
        });

        //导出
        $("#btnExport").click(function () {
            configExport();
        });
    }


    return {
        init: function () {
            handle();
            getList();
        },
        getList: getList,
        changeConfigStatus: changeConfigStatus
    };

}();