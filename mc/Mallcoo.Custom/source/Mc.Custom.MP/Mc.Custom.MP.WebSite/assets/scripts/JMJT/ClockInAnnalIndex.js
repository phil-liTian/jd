var List = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "&Name=" + $('#name').val();
        rqData += "&ClockInActivityId=" + $("#ClockInActivityId").val();
        rqData += "&phone=" + $("#phone").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/JMJT/ClockInAnnalListView" ,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                    fixedTableColumn();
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

    var Detail = function (data) {
        html = "";
        data.forEach((item, index) => {
            html += " <tr><td>" + item.ClockInPalceName + "</td ><td>" + item.TClockInTime +"</td></tr >"
        });
        $("#ClockInDetail").html(html)
        $("#myModal").modal("show");
    }
    return {
        init: function () {
            handleForm();
            searchData();
        },
        Detail: Detail
    };
}();