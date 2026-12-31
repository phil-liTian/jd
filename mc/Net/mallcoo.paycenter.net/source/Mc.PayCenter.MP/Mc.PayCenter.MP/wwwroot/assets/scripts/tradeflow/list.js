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
        var startDate = $("#startTradeTime").val();
        //var startTime = inputmaskHMS($("#startTradeTime_HH").val());
        var endDate = $("#endTradeTime").val();
        //var endTime = inputmaskHMS($("#endTradeTime_HH").val());

        //if (startDate == "" && startTime != "00:00:00") {
        //    $("#divMsg").html("选择交易开始时间前请先选择交易开始日期");
        //    $("#divTipsForm").modal('show');
        //    return false;
        //}

        //if (endDate == "" && endTime != "00:00:00") {
        //    $("#divMsg").html("选择交易结束时间前请先选择交易结束日期");
        //    $("#divTipsForm").modal('show');
        //    return false;
        //}

        if (endDate != "" && startDate > endDate) {
            $("#divMsg").html("交易结束时间必须大于交易开始时间");
            $("#divTipsForm").modal('show');
            return false;
        }
        return true;
    }


    //导出
    var dataExport = function () {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                refundModel: {
                    MallID: $("#hidmallID").val(),
                    ID: "",//$("#txt_Id").val(),
                    payOrderId: $("#txt_PayOrderId").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId: $("#txt_TransactionId").val(),
                    StartTradeTime: $("#startTradeTime").val() ,//== "" ? "" : $("#startTradeTime").val() + " " + $("#startTradeTime_HH").val(),
                    EndTradeTime: $("#endTradeTime").val(),// == "" ? "" : $("#endTradeTime").val() + " " + $("#endTradeTime_HH").val()
                }
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/TradeFlow/TradeFlowExport",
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

    //查询列表
    var getlist = function (pageIndex) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            var postData = {
                searchModel: {
                    MallID: $("#hidmallID").val(),
                    ID: "",//$("#txt_Id").val(),
                    payOrderId: $("#txt_PayOrderId").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TransactionId:$("#txt_TransactionId").val(),
                    StartTradeTime: $("#startTradeTime").val() ,//== "" ? "" : $("#startTradeTime").val() + " " + $("#startTradeTime_HH").val(),
                    EndTradeTime: $("#endTradeTime").val(),// == "" ? "" : $("#endTradeTime").val() + " " + $("#endTradeTime_HH").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/TradeFlow/ListView",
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

        //设置创建时间默认值
        $(".startForm_Date").datetimepicker("setDate", new Date($("#createDate_Start").val()));
        $(".endForm_Date").datetimepicker("setDate", new Date($("#createDate_End").val()));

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
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist
    }
}();