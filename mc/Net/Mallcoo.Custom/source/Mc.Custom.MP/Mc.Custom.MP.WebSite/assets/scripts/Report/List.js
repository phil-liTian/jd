var List = function () {
    //获取分页列表
    var getModuleList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            day: $("#day").val(),
            jsFunc: "List.getModuleList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var type = $("#Area").val();
        if (type == 0) {
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Report/SouthWuYuePlanningView",
                success: function (res) {
                    //App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    scrollTable();
                },
                error: function (res) {
                }
            });
        } else if (type == 1) {
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Report/SouthWuYueMultipleView",
                success: function (res) {
                    //App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    scrollTable();
                },
                error: function (res) {
                }
            });
        } else if (type == 2) {
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Report/NorthWuYueView",
                success: function (res) {
                    //App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    scrollTable();
                },
                error: function (res) {
                }
            });
        }

    };
    var scrollTable = function () {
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
        });

        //当屏幕大小变化时，重新调整table的
        $(window).resize(function () {
            // 重新绘制表格
            tableFix.draw();
        });
    };
    return {
        init: function () {
            getModuleList();
        },
        getModuleList: getModuleList,
    };

}();