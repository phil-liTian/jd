var GOrder = function () {
    //获取分页列表
    var isPCL = $("#IsPCL").val();
    var getGOrderList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;

        //公共商品库逻辑
        var url = "/GroupOrder/GroupOrders";
        if (isPCL == 1) {
            url = "/pcl/GroupOrder/GroupOrdersPCL";
        }

        if (isGroup) {
            url = "/pcl/GroupOrder/GroupOrdersGroup";
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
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
    $('#MallIDs').on('change', function () {
        var mallID = $("#MallIDs").val();
        $("#MallID").val(mallID);
        $("#ShopID").val(0);
        $('#ShopIDs').attr("disabled", "disabled");
        if (mallID > 0) {
            $('#ShopIDs').empty();
            $('#ShopIDs').html("<option value='0'>全部</option>");
            $.ajax({
                type: "POST",
                data: {
                    MallId: mallID
                },
                url: "/Order/GetShops",
                success: function (res) {
                    if (res.AlertMessage) {
                        App.showTips(res.AlertMessage, 2500);
                    } else {
                        if (res != null && res.model != "") {
                            for (var i = 0; i < res.model.length; i++) {
                                $('#ShopIDs').append("<option value=" +
                                    res.model[i].ID +
                                    ">" +
                                    res.model[i].Name +
                                    "</option>");
                            }
                            $("#ShopIDs").removeAttr("disabled");
                        }
                    }
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        } else {
            $('#ShopIDs').attr("disabled", "disabled");
        }
    });
    $('#ShopIDs').on('change',
        function () {
            var shopID = $("#ShopIDs").val();
            $("#ShopID").val(shopID);
        });

    //加载数据
    var handleOrder = function () {
        $("#btnSearch").click(function () {
            getGOrderList();
        });

        $('#CreateTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#CreateTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#CompleteTimeStart').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });

        $('#CompleteTimeEnd').datetimepicker({
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 2,
            forceParse: 0
        });
    }

    return {
        init: function (_isPCL) {
            isPCL = _isPCL
            handleOrder();
            getGOrderList();
        },
        getGOrderList: getGOrderList,
    };

}();