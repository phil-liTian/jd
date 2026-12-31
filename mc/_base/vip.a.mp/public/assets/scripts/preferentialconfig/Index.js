var Index = function () {

    // 获取状态CSS类名
    function getStatusCss(status) {
        if (status == 1) {
            return "label-success";
        } else if (status == 0) {
            return "label-warning";
        } else {
            return "label-danger";
        }
    }

    // 将getStatusCss挂载到全局
    window.getStatusCss = getStatusCss;

    // 渲染列表表格函数
    function renderPreferentialConfigTable(response) {
        // 处理不同格式的响应数据
        if (typeof response === 'string') {
            $('#divList').html(response);
            return;
        }

        // 如果返回的是JSON数据，使用Nunjucks模板渲染
        if (response && response.Code === 1 && response.Data && response.Data.List) {
            var template = $('#preferentialConfigListTemplate').html();
            
            var strHtml = nunjucks.renderString(template, {
                data: response.Data.List,
                isHasEdit: response.Data.IsHasEdit,
                getStatusCss: getStatusCss
            });
            $('#divList').html(strHtml);

            // 处理权限控制
            // 初始化分页控件
            $("#pageContainer").mcPager({
                pageIndex: response.Data.page || 1,
                pageSize: response.Data.pageSize || 10,
                className: "pagination",
                totalPageCount: response.Data.totalCount,
                ajaxProviderFormat: "Index.getList({0})"
            });
            return;
        }

        $('#divList').html('<div class="tableinner" style="margin-top:8px;margin-left:25px;margin-right:5px;width:90%;"><table class="table table-bordered"><tbody><tr><td style="text-align:center;">暂无数据</td></tr></tbody></table></div>');
    }

    /**
     * 查询规则列表
     * */
    var getList = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        
        var postData = {
            MallID: Tools.GetParam("mallID"),
            groupID: App.getQueryStringByName('groupID'),
            pageIndex: pageIndex,
            pageSize: 10,
            jsFunc: "Index.getList"
        };
        
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/vip/PpreferentialConfig/IndexView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 使用渲染函数处理响应数据
                    if (typeof renderPreferentialConfigTable === 'function') {
                        renderPreferentialConfigTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html('<div class="tableinner" style="margin-top:8px;margin-left:25px;margin-right:5px;width:90%;"><table class="table table-bordered"><tbody><tr><td style="text-align:center;">暂无数据</td></tr></tbody></table></div>');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    }

    /**
     * 修改规则状态
     * */
    var updateStatus = function (mallid, orderRecord, status, name) {
        if (status == 1) {
            changeDisabledStatus(mallid, orderRecord, status, name)
        } else {
            changeEnabledStatus(mallid, orderRecord, status, name)
        }
    }

    //执行启用操作
    var changeEnabledStatus = function (mallid, orderRecord, status, name) {
        $('#divEnabled').modal('show');
        $('#enabletip').html(name);
        $("#btnEnabled").one("click", function () {
            var postData = {
                MallID: mallid,
                OrderRecord: orderRecord,
                Status: status
            }
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json; charset=UTF-8',
                url: "/api/vip/PpreferentialConfig/SetDiscountSet",
                success: function (res) {
                    App.showTips(res.Code == 1 ? "启用成功！" : res.err);
                    getList();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    }

    //执行禁用操作
    var changeDisabledStatus = function (mallid, orderRecord, status, name) {
        $('#divDisabled').modal('show');
        $('#disabletip').html(name);
        $("#btnDisabled").one("click", function () {
            var postData = {
                MallID: mallid,
                OrderRecord: orderRecord,
                Status: status
            }
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json; charset=UTF-8',
                url: "/api/vip/PpreferentialConfig/SetDiscountSet",
                success: function (res) {
                    App.showTips(res.Code == 1 ? "禁用成功！" : res.err);
                    getList();
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html("禁用异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
    }

    var handForm = function () {
        getList();
    }

    return {
        init: function () {
            handForm();
        },
        updateStatus: updateStatus
    }
}();