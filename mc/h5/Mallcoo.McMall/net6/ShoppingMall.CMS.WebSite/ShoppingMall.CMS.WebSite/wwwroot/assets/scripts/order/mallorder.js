//定义SKU的验证配置
$.validator.addMethod("cNumber", $.validator.methods.number, "此项应为数字");
$.validator.addClassRules("cNumber", { cNumber: true });
var Order = function () {
    //获取分页列表
    var getOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallOrder/Orders",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //加载数据
    var handleOrder = function () {
        $("#btnSearch").click(function () {
            getOrderList();
        });

        var flag = false;


        //导出订单信息
        $("#btnExport").click(function () {
            exportOrderList();
        });

        $('#StartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#EndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#PayStartTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#PayEndTime').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });


        $('#SBDTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $('#SBDTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        $('#ReceiptTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#ReceiptTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    }

    var getFloors = function () {
        $.ajax({
            type: "POST",
            url: "/MallConfig/GetMallFloors?mallID=" + Menu.mallID,
            data: {},
            success: function (res) {
                for (var i = 0; i < res.Data.length; i++) {
                    var floor = res.Data[i];
                    $("#floor").append('<option value="' + floor + '">' + floor + '</option>');
                }
            },
            error: function (res) {
            }
        });
    }

    

    return {
        init: function () {
            handleOrder();
            getOrderList();
            getFloors();
        },
        getOrderList: getOrderList,
    };

}();