var ReceiveList = function () {
    var form = $('#formSearch');

    var Initial = function () {

        //$(".date-picker").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    clearBtn: true,
        //    language: 'cn'
        //});

        $(".date-picker").datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            todayHighlight: true,
            //initialDate: datenow,
            autoclose: true,
            forceParse: true,
            /* minView: "month",  *///选择日期后，不会再跳转去选择时分秒
            language: 'cn',
            dateFormat: 'yyyy-mm-dd',//日期显示格式
            timeFormat: 'hh:ii',//时间显示格式
            todayBtn: 1,
            minView: 0,  //0表示可以选择小时、分钟   1只可以选择小时
            minuteStep: 1//分钟间隔1分钟
        });

        $(".download").click(function () {
            let rqData = "MallID=" + $('#MallID').val().trim();
            rqData += "&UID=" + $('#UID').val();
            rqData += "&CouponChannel=" + $('#CouponChannel').val();
            rqData += "&CouponGroupID=" + $('#CouponGroupID').val();
            rqData += "&ReceiveTimeStart=" + $('#ReceiveTimeStart').val();
            rqData += "&ReceiveTimeEnd=" + $('#ReceiveTimeEnd').val();
            $.ajax({
                type: "get",
                data: rqData,
                url: "/BirthdayGift/ReceiveListDownLoad",
                success: function (res) {
                    if (res.success) {
                        if (confirm("已经添加到下载队列，是否跳转下载中心下载？")) {
                            window.open( exportUrl )
                        }
                    } else {
                        App.showTips(res.message,);
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试!');
                }
            });
        })
    }

    var GetReceiveList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();
        App.blockUI(pageContent, false);

        postData.jsFunc = "ReceiveList.GetReceiveList";
        postData.pageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/BirthdayGift/ReceiveListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    return {
        init: function () {
            Initial();
            GetReceiveList();

        },
        GetReceiveList: GetReceiveList

    };
}();