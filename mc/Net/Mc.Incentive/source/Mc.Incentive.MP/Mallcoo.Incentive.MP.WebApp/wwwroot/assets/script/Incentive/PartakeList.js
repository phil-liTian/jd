var RecordList = function () {

    /* 查询列表 */
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var selDateTime = $("#txt_Time").val();
        var dateArr = selDateTime.split('~');

        var postData = {};
        postData.param = {
            MGroupID: Tools.GetParam("mGroupID"),
            MallID: Tools.GetParam("mGroupID") > 0 ? $("#MallID").val() : $("#hidMallID").val(),
            IBIRID: $("#hidIbirID").val(),
            UserCard: $("#txt_UserCard").val(),
            UserPhone: $("#txt_UserPhone").val(),
            Name: $("#txt_RuleName").val(),
            SendState: $("#sel_status").val(),
            JsFunc: "RecordList.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        };
        if (dateArr.length == 2) {
            postData.param.StartTime = dateArr[0];
            postData.param.EndTime = dateArr[1];
        }
        var postUrl = "/Incentive/PartakeListView";
        if (Tools.GetParam("mGroupID") > 0) {
            postUrl = "/Group/Incentive/PartakeListView";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: postUrl,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    /* 下载数据 */
    var Export=function()
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var selDateTime = $("#txt_Time").val();
        var dateArr = selDateTime.split('~');
        var postData = {};
        postData.param = {
            MGroupID: Tools.GetParam("mGroupID"),
            MallID: $("#hidMallID").val(),
            IBIRID: $("#hidIbirID").val(),
            UserCard: $("#txt_UserCard").val(),
            SendState: $("#sel_status").val(),
            UserPhone: $("#txt_UserPhone").val(),
            Name: $("#txt_RuleName").val()
        };
        if (dateArr.length == 2) {
            postData.param.StartTime = dateArr[0];
            postData.param.EndTime = dateArr[1];
        }
        var postUrl = "/Incentive/ExportJoinRecord";
        if (Tools.GetParam("mGroupID") > 0) {
            postUrl = "/Group/Incentive/ExportJoinRecord";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: postUrl,
            success: function (res) {
                App.unblockUI(pageContent);
                if(res.success)
                {
                    $("#divMsg2").html(res.mess);
                    $("#downloadDiv").show();
                    $("#divShow").modal('show');
                } else {
                    $("#divMsg2").html(res.mess);
                    $("#downloadDiv").hide();
                    $("#divShow").modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    /* 跳转到下载 */
    var GoDownLoadUrl = function () {
        var url = Menu.siteUrl_MP + "Export/ExportExcelList?mallID=" + $("#hidMallID").val() + "&groupID=6";
        if (Tools.GetParam("mGroupID") > 0) {
            url = Menu.siteUrl_MP + "Export/ExportExcelGroup?mgroupID=" + Tools.GetParam("mGroupID");
        }
        window.location.href = url;
    }

    /* 初始化 */
    var handForm = function () {
        /* 参与时间 */
        $('#txt_Time').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 搜索 */
        $("#btnSearch").click(function () {
            getList(1);
        });
        /* 导出 */
        $("#btnExport").click(function () {
            Export();
        });
        /* 跳转到下载中心地址 */
        $("#btn_MP_Export").click(function () {
            GoDownLoadUrl();
        });

        getList(1);
    };
    /* 初始化 */
    return {
        init: function () {
            handForm();
        },
        getList: getList
    }
}();