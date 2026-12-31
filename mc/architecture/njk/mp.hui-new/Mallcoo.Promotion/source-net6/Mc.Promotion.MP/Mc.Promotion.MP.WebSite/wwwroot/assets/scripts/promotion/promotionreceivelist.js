var List = function () {
    /*验证正整数*/
    var myint = function (value) {
        var reg = /^[1-9]\d*$/;
        return reg.test(value);
    };

    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var promotionID = $("#hidPromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.showTips("优惠ID格式不正确");

            return false;
        }

        var postData = {
            MallID: $("#hidMallID").val(),
            PromotionID: $("#hidPromotionID").val(),
            UserMobile: $("#txtMobile").val(),
            UserName: $("#txtUserName").val(),
            ReceiveStatus: $("#selReceiveStatus").val(),

            StartTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[0],
            EndTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[1],

            JsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/hui/promotion/ReceiveListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }

                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };
    /* 导出领取记录 */
    var exportReceiveList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var promotionID = $("#hidPromotionID").val();
        if (promotionID != "" && !myint(promotionID)) {
            App.showTips("优惠ID格式不正确");

            return false;
        }
        var postData = {
            MallID: $("#hidMallID").val(),
            PromotionID: $("#hidPromotionID").val(),
            UserMobile: $("#txtMobile").val(),
            UserName: $("#txtUserName").val(),
            ReceiveStatus: $("#selReceiveStatus").val(),

            StartTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[0],
            EndTime: $("#txtReceiveTime").val() == "" ? "" : $("#txtReceiveTime").val().split('~')[1]
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/a/hui/promotion/ExportReceiveList?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    showTipsMess(res.mess);
                } else {
                    $("#downLoadUrlDiv").hide();
                    $("#divMPMsg").html(res.mess);
                    $('#divMpConfirm').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("导出异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    //显示提示信息
    var showTipsMess = function (mess) {
        $("#downLoadUrlDiv").show();
        $("#divMPMsg").html(mess);
        $("#divMpConfirm").modal('show');
    };

    var loadDateRange = function (obj) {

        $(obj).daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
            "endDate": new Date(),
        });


        $(obj).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $(obj).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    };

    var handForm = function () {
        // 加载时间选择框
        loadDateRange($("#txtReceiveTime"));

        $("#btnSearch").click(function () {
            getList();
        });
        /* 导出领取记录 */
        $("#btnExportReceiveList").click(function () {
            exportReceiveList();
        });

        $("#txtReceiveTime").val($("#hidReceiveTime").val());

        List.getList(1);
    };

    return {
        init: function () {
            handForm();
        },
        getList: getList
    }
}();