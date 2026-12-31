var List = function () {
    var _currentPageIndex = 0;
    var getting = false;
    //查询列表
    var getlist = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        _currentPageIndex = pageIndex;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            searchModel: {
                MallId: $("#hidmallID").val(),
                Id:$("#txt_Id").val(),
                State: $("#proState").val(), //$("#txt_Id").val(),
                OrderNo: $("#txt_PayorderId").val(),
                Channel: $("#payChannel").val(),
                TransactionId: $("#txt_TransactionId").val(),
            },
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ManualRefund/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                    fixedTableColumn('', '', 1);
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                //alert("获取列表失败");
                getting = false;
            }
        });

    }
    
    //获取已选中的待处理订单ID
    var getSelectIds = function () {
        var ids = "";
        var items = $(".select");
        for (var i = 0; i < items.length; i++) {
            if ($(items[i]).attr('checked') === 'checked')
                ids += $(items[i]).val() + ',';
        }
        return ids.substring(0, ids.length - 1);
    }
    //批量处理弹出框
    var batchProcess = function (id) {
        $("#hidIds").val(id);
        //var ids = getSelectIds();
        //if (ids.length === 0) {
        //    alert("请选择需要处理的数据");
        //    return;
        //}
        //$("#hidIds").val(ids);
        var time = new Date();
        var timeStr = time.Format('yyyy-MM-dd hh:mm');
        $("#processTime").val(timeStr);
        $("#processTime").attr('readonly', '');
        $('#myModal').modal({ backdrop: 'static' });
    }
    //请求后台批量处理退款单
    var postData = function (data) {
        $.ajax({
            type: "POST",
            data: data,
            url: "/ManualRefund/ProcessManualRefund",
            success: function (res) {
                if (res.Code === 1) {
                    $('#myModal').modal('toggle');
                    getlist(_currentPageIndex);
                } else {
                    alert(res.Message);
                }
            },
            error: function (res) {
                alert("批量处理失败");
            }
        });
    }
    var reRefund = function (ids) {
        $.ajax({
            type: "POST",
            data: { ids: ids },
            url: "/ManualRefund/ReRefund",
            success: function (res) {
                if (res.Code === 1) {
                    //$('#myModal').modal('toggle');
                    getlist(_currentPageIndex);
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips("重新退款失败");
            }
        });
    }
    var process = function (isSuccess) {
        var remark = $("#remark").val();
        var ids = $("#hidIds").val();
        if (!isSuccess) {
            if ($("#remark").val() === "") {
                alert("取消退款，请输入备注");
                return;
            }
        }
        if (ids.length === 0) {
            alert("请选择需要处理的数据");
            return;
        }
        var data = {
            Ids: ids,
            Remark: remark,
            IsProcessed: isSuccess,
            ProcessTime: $("#processTime").val(),
            TransactionId: $("#refundNo").val(),
            RefundChannel: $("#refundChannel").val(),
            RefundSellerId: $("#refundSeller").val(),
            ReciveAccount: $("#reciveAccount").val(),
        };
        postData(data);
    }


    var handForm = function () {
        ///点击查询
        $("#btnSearch").click(function () {
            getlist();
        });
        $(document).delegate("#selectAll", "click", function () {
            var allSelects = $('input[name=refund]');
            var selecteds = $('input[name=refund]:checked');
            var notallSelected = allSelects.length > selecteds.length;
            for (var i = 0; i < allSelects.length; i++) {
                if (notallSelected) {
                    $(allSelects[i]).attr('checked', 'checked');
                    $(this).attr('checked', 'checked');
                } else {
                    $(allSelects[i]).removeAttr('checked');
                    $(this).removeAttr('checked');
                }
            }
        });
        $(document).delegate(".select", "click", function () {
            if ($(this).attr('checked') !== 'checked')
                $("#selectAll").removeAttr('checked');
        });
        $(document).delegate("a[name=process]", "click", function () {
            var id = $(this).data("id");
            batchProcess(id);
        });
        $(document).delegate("a[name=retry]", "click", function () {
            var id = $(this).data("id");
            var ids = [id];
            if (confirm("确定重新退款?")) {
                reRefund(ids);
            }
        });
        $("#batchProcess").click(function () {
            if (confirm("您确定重新退款吗？")) {
                var selected = $("input[name=refund]:checked");
                if (selected.length == 0) {
                    App.showTips("请选择需要重新退款的订单");
                    return false;
                }
                var ids = [];
                for (var i = 0; i < selected.length; i++) {
                    ids.push($(selected[i]).data("id"));
                }
                reRefund(ids);
            }
        });
        $(document).delegate("#proCanceled", "click", function () {
            process(false);
        });
        $(document).delegate("#proSuccess", "click", function () {
            process(true);
        });
        $(".Process_Date").datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            clearBtn: true,
            language: 'cn',
            autoclose: true,
        });
        var date = new Date();
        $('.Process_Date').datetimepicker('setEndDate', date.Format('yyyy-MM-dd hh:mm'));
        //设置传入的处理状态
        var proStateSelect = App.getURLParameter("proState");
        if (proStateSelect) {
            $("#proState").val(proStateSelect)
        }

        $("#unProcessDownload").click(function () {
            //导出
            btnExport();
        });
    }

    //导出
    var btnExport = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            searchModel: {
                MallId: $("#hidmallID").val()
            }
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ManualRefund/ManualRefundOrderExport",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            error: function (res) {
                //alert("获取列表失败");
                App.unblockUI(pageContent);
            }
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