var List = function () {
    //搜索
    var searchData = function () {
        
        if (isNullOrEmpty($("#StartTime").val()) || isNullOrEmpty($("#EndTime").val())) {
            App.showTips("请选择时间范围");
            return false;
        }
        
        var startTime = moment($("#StartTime").val());
        var endTime = moment($("#EndTime").val());
        if (endTime.diff(startTime, 'day') > 400) {
            App.showTips("时间最大跨度不能超过400天！");
            return false;
        }
        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&startTime=" + $("#StartTime").val();
        rqData += "&endTime=" + $("#EndTime").val();
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/AiReceiptSaaS/ReceiptDosageStatisticListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var handleForm = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            //clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        }
    };
}();