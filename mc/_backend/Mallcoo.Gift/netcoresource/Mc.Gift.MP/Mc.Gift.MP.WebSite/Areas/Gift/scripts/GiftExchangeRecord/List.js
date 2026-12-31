var RecordList = function () {

    var pageContent = $('#divList');

    // 订单1  兑换记录2
    var selectTab = 1;

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "RecordList.getList",
            keyword: $("#Keyword").val() || "",
            mallID: $("#MallID").val(),
            GID: $("#GID").val(),
            status: $("#Status").val() || null,
            orderStatus: $("#OrderStatus").val() || null,
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
            GiftType: $("#GiftType").val() || "",
            sortBy: sortBy,
            sortDirection: sortDirection,
            selectTab: selectTab
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/GiftExchangeRecord/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    if (selectTab == 1)
                    {
                        $("#divOrderList").html(res);
                    }
                    else
                    {
                        $("#divList").html(res);
                    }
                    
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };






    var sortBy = "";
    var sortDirection = "";
    //var SortBy = function (target, type) {
    //    sortDirection = target.className;
    //    // 清除其余排序
    //    $("#headTitle th[class^='sorting']").removeClass().addClass("sorting");
    //    // type 1:积分 2：库存 3：权重
    //    sortBy = type;
    //    if (sortDirection == "sorting" || sortDirection == "sorting_asc") {
    //        target.className = "sorting_desc";
    //        sortDirection = "desc";
    //    }
    //    else if (sortDirection == "sorting_desc") {
    //        target.className = "sorting_asc";
    //        sortDirection = "asc";
    //    }
    //    getList();
    //}

    var handleForm = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $('.nav-tabs a').click(function (e) {
            e.preventDefault();
            $(this).tab('show');
            pageIndex = 1;
            $("#searchDiv").find("input,select").val("");
            if ($(this).attr("href") == "#exchangeRecord") {
                selectTab = 2;
                getList();
                $("#OrderStatusDiv").hide();
                $("#StatusDiv").show();
            }
            else {
                $("#StatusDiv").hide();
                $("#OrderStatusDiv").show();
                selectTab = 1;
                getList();
            }
        });
    }

    var recordExport = function ()
    {
        var postData = {
            keyword: $("#Keyword").val() || "",
            mallID: $("#MallID").val(),
            GID: $("#GID").val(),
            status: $("#Status").val() || null,
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Gift/GiftExchangeRecord/RecordExport",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('已成功加入下载列表', 1500, function () {
                        setTimeout(function () { window.location.href = "/Gift/GiftExchangeRecord/DownLoadList?mallID=" + $("#MallID").val() + "&groupID=" + Menu.groupID(); }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

     //查看订单日志
    var showRecordListLog = function (elem) {
        var param = {
            rid: elem,
        };
        $.ajax({
            type: "POST",
            data: param,
            url: "/Gift/GiftExchangeRecord/RecordLogView",
            success: function (res) {
                if (res != null && res != "") {
                    $("#RecordLog").html(res);
                    $('#divRecordLog').modal('show');
                }
            },
            error: function (res) {
            }
        });

        
    }

    var refundStock = function (id) {
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {"rid":id},
            url: "/Gift/GiftExchangeRecord/refundStock",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功');
                    getList();
                }
                else
                {
                    App.showTips(res.message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        recordExport: recordExport,
        showRecordListLog: showRecordListLog,
        refundStock: refundStock
    };
}();