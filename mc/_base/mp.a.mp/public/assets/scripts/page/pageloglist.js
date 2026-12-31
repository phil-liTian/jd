var List = function () {
    var _PlatForm = $("#platForm").val()
    var _PageType = $("#pageType").val()
    /*排序相关*/
    var sortField = "";
    var sortDirection = "";

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            MallId: $("#MallID").val(),
            platForm: _PlatForm,
            pageType: _PageType,
            sf: sortField,
            sd: sortDirection,
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            dataType: "json",
            url: "/api/mp/Page/PageLogListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                // 前后端分离：接口返回标准 JSON {m,e,d}，用页面内 #PageLogListTemplate 渲染成 HTML
                var html = (typeof window.renderPageLogJsonToHtml === 'function')
                    ? window.renderPageLogJsonToHtml(res)
                    : res;

                if (html != null && html != "") {
                    $('#divList').html(html);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();

                // 前后端分离：分页控件由前端 mcPager 渲染（替代旧版后端 @Html.Raw(ViewBag.pager)）
                if (res && res.d && res.d.data) {
                    $("#pageContainer").mcPager({
                        pageIndex: res.d.pageIndex,
                        pageSize: res.d.pageSize,
                        className: "pagination",
                        totalPageCount: res.d.totalCount,
                        ajaxProviderFormat: "List.getList({0})"
                    });
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    var showOne = function (updateTime, updator, remark) {
        var msg = decodeURI(remark);

        $("#UpdateTime").text("修改时间：" + updateTime);
        $("#Updator").text("最后修改人：" + updator);
        $("#Remark").html(msg);
        $("#divConfirm").modal("show");
    }

    var handle = function () {
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getList();
        },
        getList: getList,
        showOne: showOne,
    };

}();