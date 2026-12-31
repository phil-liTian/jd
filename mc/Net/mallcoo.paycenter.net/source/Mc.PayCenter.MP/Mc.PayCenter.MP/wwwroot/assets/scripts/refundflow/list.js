var List = function () {
    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
    };

    ///判断时间是否在正确区间
    var declareDTime = function () {
        var startDate = $("#startRefundTime").val();
        //var startTime = inputmaskHMS($("#startRefundTime_HH").val());
        var endDate = $("#endRefundTime").val();
        //var endTime = inputmaskHMS($("#endRefundTime_HH").val());

        //if (startDate == "" && startTime != "00:00:00") {
        //    $("#divMsg").html("选择退款开始时间前请先选择退款开始日期");
        //    $("#divTipsForm").modal('show');
        //    return false;
        //}

        //if (endDate == "" && endTime != "00:00:00") {
        //    $("#divMsg").html("选择退款结束时间前请先选择退款结束日期");
        //    $("#divTipsForm").modal('show');
        //    return false;
        //}

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("退款结束时间必须大于退款开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }

    //查询列表
    var getlist = function (pageIndex) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                refundModel: {
                    MallID: $("#hidmallID").val(),
                    ID:  $("#txt_RefundOrderId").val(),//$("#txt_Id").val(),
                    RefundTradeNo:$("#txt_RefundTradeNo").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    StartRefundTime: $("#startRefundTime").val(),// == "" ? "" : $("#startRefundTime").val() + " " + $("#startRefundTime_HH").val(),
                    EndRefundTime: $("#endRefundTime").val(),// == "" ? "" : $("#endRefundTime").val() + " " + $("#endRefundTime_HH").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/RefundFlow/ListView",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        }

    }
    
    //导出
    var dataExport=function()
    {
        if (declareDTime())
        {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                refundModel: {
                    MallID: $("#hidmallID").val(),
                    ID: $("#txt_RefundOrderId").val(),//$("#txt_Id").val(),
                    RefundTradeNo: $("#txt_RefundTradeNo").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    StartRefundTime: $("#startRefundTime").val(),// == "" ? "" : $("#startRefundTime").val() + " " + $("#startRefundTime_HH").val(),
                    EndRefundTime: $("#endRefundTime").val(),// == "" ? "" : $("#endRefundTime").val() + " " + $("#endRefundTime_HH").val()
                }
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/RefundFlow/RefundFlowExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divMsg").html(res.mess);
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });

        }
    }

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $(".startForm_Date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn'
        });

        $(".endForm_Date").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn'
        });

        ///点击查询
        $("#btnSearch").click(function () {
            getlist();
        });

        //导出数据
        $("#btnExport").click(function () {
            dataExport();
        });
    }

    return {
        init:function() {
            handForm();
            getlist();
        },
        getlist: getlist
    }
}();