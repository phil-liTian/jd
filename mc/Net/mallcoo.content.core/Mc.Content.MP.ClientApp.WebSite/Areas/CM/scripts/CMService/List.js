
var CMServiceList = function () {
    var pageContent = $('#divList');
    var searchData = function (pageIndex) {

        var postData = {
            mallID: Tools.GetParam("mallID"),
            jsFunc: "searchData",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            CmsUserID: $("#CmsUserID").val(),
            Mobile: $("#Mobile").val(),
            UserID: $("#UserID_s").val(),
            MallCardNo: $("#MallCardNo_s").val(),
            Status: $("#Status").val(),
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/CM/CMService/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    /* json返回时间戳转换时间类型 */
    function ConvertDate(jsondate) {
        var date = new Date(parseInt(jsondate.replace("/Date(", "").replace(")/", ""), 10));
        var year = date.getFullYear();
        var month = date.getMonth() + 1;
        var day = date.getDate();
        var h = date.getHours();
        var m = date.getMinutes();
        var s = date.getSeconds();
        return year + "-" + add0(month) + "-" + add0(day)+" " + add0(h) + ":" + add0(m) + ":" +add0(s);
    }
    function add0(m) { return m < 10 ? '0' + m : m }

    var init = function () {
        $('#demo3').daterangepicker({
            "autoApply": true,
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
        }, function (start, end, label) {
            $("#StartTime").val(start.format('YYYY-MM-DD'));
            $("#EndTime").val(end.format('YYYY-MM-DD'));

        });

        $('#demo3').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#demo3').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $('#btnSearch').click(function () {
            searchData();
        });
        $(".multiSelect").select2();
    }



    return {
        init: function () {
            init();
            searchData();//加载List
            window.searchData = searchData;
        }
    };
}();