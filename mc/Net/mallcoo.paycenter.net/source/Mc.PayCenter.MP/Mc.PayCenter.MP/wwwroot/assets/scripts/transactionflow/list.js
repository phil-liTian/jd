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

        //if (startDate == "" &&endDate == "") {
        //    $("#divMsg").html("必须选择开始日期或结束日期");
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

            var searchModel = {
                MallID: $("#hidmallID").val(),
                Channel: $("#sel_Channel").val(),
                PayTarget: $("#sel_PayTarget").val(),
                TradeType: $("#sel_TradeType").val(),
                StartTime: $("#startTradeTime").val(), //== "" ? "" : $("#startTradeTime").val() + " " + $("#startTradeTime_HH").val(),
                EndTime: $("#endTradeTime").val(), // == "" ? "" : $("#endTradeTime").val() + " " + $("#endTradeTime_HH").val()
            };

            $.ajax({
                type: "POST",
                data: searchModel,
                url: "/TransactionFlow/Export",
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
    var getlist = function (pageIndex,queryAmount) {
        if (declareDTime()) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);

            queryAmount = queryAmount || false;
            var postData = {
                searchModel: {
                    MallID: $("#hidmallID").val(),
                    Channel: $("#sel_Channel").val(),
                    PayTarget: $("#sel_PayTarget").val(),
                    TradeType: $("#sel_TradeType").val(),
                    StartTime: $("#startTradeTime").val(), //== "" ? "" : $("#startTradeTime").val() + " " + $("#startTradeTime_HH").val(),
                    EndTime: $("#endTradeTime").val(), // == "" ? "" : $("#endTradeTime").val() + " " + $("#endTradeTime_HH").val()
                },
                jsFunc: "List.getlist",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize,
                queryAmount: queryAmount 
        }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/TransactionFlow/ListView",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $('#divList').html(res);
                        var total = $("#subtotal").val()||0;
                        var payed = $("#subpayed").val() || 0;
                        var subincome = $("#subincome").val() || 0;
                        if (queryAmount) {
                            $("#totalAmount").text(total);
                            $("#outAmount").text(payed);
                            $("#inAmount").text(subincome);
                        }
                    } else {
                        $('#divList').html("暂无数据");
                    }
                    $("#btnSearch").attr("disabled", false); 
                },
                error: function (res) {
                    //alert("获取列表失败");
                    $("#btnSearch").attr("disabled", false);
                }
            });
        }

    }

    var handForm = function () {
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        $(".startForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            clearBtn: true,
            language: 'cn'
        });

        $(".endForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            clearBtn: true,
            language: 'cn'
        });
        ///点击查询
        $("#btnSearch").click(function () {
            $("#btnSearch").attr("disabled", true); 
            getlist(1,true);
        });

        //导出数据
        $(document).delegate("#btnExport","click",function () {
            dataExport();
        });

    }

    return {
        init: function () {
            handForm();
            $("#btnSearch").click();
            //getlist(1,true);
        },
        getlist: getlist
    }
}();