var List = function () {
    //var form = $('#formSetStock');
    var getting = false;
    //获取分页列表
    var getList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);


        var groupOrderId = "";

        var id = $("#id").val();
        if (id != "" && id.length >2) {
            //去除前两位PT
            groupOrderId = id.substring(2);
            //去除字符串前的0
            groupOrderId = groupOrderId.replace(/\b(0+)/gi, "");
        }

        var postData = {
            MallID: $("#mallID").val(),
            OpenBeginTime: $("#openBeginTime").val(),
            OpenEndTime: $("#openEndTime").val(),
            BeginTime: $("#successBeginTime").val(),
            EndTime: $("#successEndTime").val(),
            Id: groupOrderId,
            GoodsName: $('#goodsName').val(),
            Mobile: $('#mobile').val(),
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize,
            GroupStatus: $("#groupStatus").val(),
            MasterPriceType: $("#masterPriceTypeSel").val(),
            FoundGroupWay: $("#foundGroupWay").val(),

        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/tuan/GroupApi/GetGroupOrderList",
            success: function (res) {
                App.unblockUI(pageContent);
                console.log('res.d', res.d);
                
                var strHtml = doT.template($("#GroupOrderListTemplate").html())(res.d.data);
                $('#tbGroupOrderList').html(strHtml);
                $("#pager").mcPager({
                    pageIndex: pageIndex,
                    pageSize: 10,
                    className: "pagination",
                    totalPageCount: res.d.totalCount,
                    ajaxProviderFormat: "List.getList({0})"
                });
                //fixedTableColumn();
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }


    //查看拼团订单
    var orderView = function (id) {
        window.open("/Order/OrderList?groupId=" + id, "_href");
    }



    //订单导出
    var orderExport = function () {
        var rqData = {
            MallID: $("#mallID").val(),
            OpenBeginTime: $("#openBeginTime").val(),
            OpenEndTime: $("#openEndTime").val(),
            BeginTime: $("#successBeginTime").val(),
            EndTime: $("#successEndTime").val(),
            Id: $("#id").val(),
            GoodsName: $('#goodsName').val(),
            Mobile: $('#mobile').val(),
            GroupStatus: $("#groupStatus").val(),
            MasterPriceType: $("#masterPriceTypeSel").val(),
            FoundGroupWay: $("#foundGroupWay").val(),
        };

        $.ajax({
            url: "/api/tuan/Order/GroupOrderExport",
            data: JSON.stringify(rqData),
            type: "post",
            contentType: "application/json;charset=UTF-8",
            success: function (res) {
                var msg;
                if (res.m !== 1) {
                    msg = res.Message;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                App.showTips(msg);
            }
        });
        // window.open("/Order/OrderExport?" + rqData);
    }

    var handle = function () {
        $("#btnSearch").click(function () {
            getList();
        });

        $(".startForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".endForm_Date").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });


        //设置创建时间默认值
        $(".startForm_Date").datepicker("setDate", new Date($("#openGroupDate_Start").val()));
        $(".endForm_Date").datepicker("setDate", new Date($("#openGroupDate_End").val()));

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        $("#btnExport").click(function () {
            orderExport();
        });
    }

    return {
        init: function () {
            handle();
            getList();

        },
        getList: getList,
        getOrderView: orderView,
    };

}();