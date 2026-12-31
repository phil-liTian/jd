var List1 = function () {
    //获取分页列表
    var getMonthModuleList = function (pageIndex) {

        var pageContent = $('#divMonthList');
        App.blockUI(pageContent, false);

        var postData = {
            day: $("#dayMonth").val(),
            jsFunc: "List1.getMonthModuleList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Report/MonthSealUpView",
            success: function (res) {
               // App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divMonthList').html(res);
                } else {
                    $('#divMonthList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }
    return {
        init: function () {
            getMonthModuleList();
        },
        getMonthModuleList: getMonthModuleList,
    };

}();