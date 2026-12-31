var RecordList = function () {

    /* 查询列表 */
    var getList = function (pageIndex) {
        var container = document.getElementById('divList');
        var template = document.getElementById('b-template').innerHTML;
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
        var postUrl = "/api/incentive/Incentive/PartakeListView";
        if (Tools.GetParam("mGroupID") > 0) {
            postUrl = "/api/incentive/Group/Incentive/PartakeListView";
        }
        $.ajax({
            type: "POST",
            contentType: 'application/json',
            data: JSON.stringify(postData.param),
            url: postUrl,
            success: function (res) {
                // App.unblockUI(pageContent);
                // if (res != null && res != "") {
                //     $('#divList').html(res);
                // } else {
                //     $('#divList').html("暂无数据");
                // }
                // fixedTableColumn();

                let list = res.Data&&res.Data.List ||[]
                list.forEach(x => {
                     if (x.SmallTicketList && x.SmallTicketList.length){
                        x.OuterSerialNoList = x.SmallTicketList[0].OuterSerialID
                        x.InnerSerialNoList = x.SmallTicketList[0].InnerSerialID
                        x.ShopNameList = x.SmallTicketList[0].ShopName
                        x.MoneyList = x.SmallTicketList[0].Money
                        x.BonusList = x.SmallTicketList[0].Bonus
                     }
                     x.ViewUrl = window.ENV.SiteProxy +'/Incentive/PartakeEdit?mallID='+x.MallID+'&orderId='+x.Id+'&groupID=1'
                });
                
                var data = {
                    list: list,
                    isGroupMode: Tools.GetParam("mGroupID") > 0
                };
                container.innerHTML = nunjucks.renderString(template, data);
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
        var postUrl = "/api/incentive/Incentive/ExportJoinRecord";
        if (Tools.GetParam("mGroupID") > 0) {
            postUrl = "/api/incentive/Group/Incentive/ExportJoinRecord";
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData.param),
            contentType: 'application/json',
            url: postUrl,
            success: function (res) {
                App.unblockUI(pageContent);
                if(res.Code==1){
                    $("#divMsg2").html(res.Message);
                    $("#downloadDiv").show();
                    $("#divShow").modal('show');
                } else {
                    $("#divMsg2").html(res.Message);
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
            url = Menu.siteUrl_MP + "Export/ExportExcelGroup?mGroupID=" + Tools.GetParam("mGroupID");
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