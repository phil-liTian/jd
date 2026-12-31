var CardVoucherExport = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

    var getList = function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {};

        postData.uet = {};

        postData.uet.ExportTaskType = $("#sel_ExportType").val().trim();//导出类型
        postData.uet.Status = $("#sel_Type").val().trim();//导出状态

        postData.createTimeBegin = $("#txt_TimeBegin").val();
        postData.createTimeEnd = $("#txt_TimeEnd").val();

        postData.pageIndex = pageIndex;
        postData.pageSize = PageSize;
        postData.responseType = "json";

        var url = "/api/coupon/Export/ListView";
        if (CardVoucherExport.IsGroup) {
            postData.mgroupID = Tools.GetParam("mgroupID");
            url = "/api/coupon/GroupExport/ListView";
        }
        else {
            postData.mallID = Tools.GetParam("mallID");
        }

        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.code == 1 && res.data && typeof CardVoucherExportListView !== "undefined") {
                    var html = CardVoucherExportListView.getListView(res.data, res.config || {});
                    $("#list").html(html);
                } else if (res && res.Data && typeof CardVoucherExportListView !== "undefined") {
                    var html2 = CardVoucherExportListView.getListView(res.Data, res.Config || {});
                    $("#list").html(html2);
                } else if (typeof res === "string") {
                    $("#list").html(res);
                } else {
                    $("#list").html("暂无数据");
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });

    }

    //下载文件
    var download = function (id, url) {
        //if (url.indexOf("mallcoo.cn") < 0 && url.indexOf("mallcoo.net") < 0) {
        //    window.open(url);
        //    return;
        //}

        window.open("/api/coupon/Export/DownloadFile?id=" + id);

        //$.ajax({
        //    type: "Post",
        //    data: {},
        //    url: "DownloadFile?id=" + id,
        //    success: function (res) {

        //    },
        //    error: function (a, b, c) {
        //        ShowError("操作处理失败!");
        //    }
        //});
    }

    var handleForm = function () {
        //初始日期
        $('.date-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        });

        $("#btnSearch").click(function () {
            getList(PageIndex);
        });

    }

    //初始化    
    return {
        init: function () {
            handleForm();
            getList(PageIndex);
            windows.getList = getList;
        },
        getList: getList,
        download: download
    };

}();