var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "Phone=" + $('#Phone').val().trim();
        rqData += "&EmployeeNo=" + $('#EmployeeNo').val().trim();
        rqData += "&nickName=" + $('#nickName').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/HL/ParkingOperatorList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });
    }

    var DelRow = function (id) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {  "id": id },
            url: "/HL/DeleteParkingOperator",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("删除成功", 500, function () {
                        searchData()
                    });
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });

    }     
    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData:searchData,
        DelRow: DelRow
    };
}();