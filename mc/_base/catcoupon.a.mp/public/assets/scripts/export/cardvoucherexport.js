var CardVoucherExport = function () {
    //页数
    var PageIndex = 1;
    //数量
    var PageSize = 10;

    var getList = function (pageIndex)
    {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.uet = {};

        postData.uet.ExportTaskType = $("#sel_ExportType").val().trim();//导出类型
        postData.uet.Status = $("#sel_Type").val().trim();//导出状态

        postData.createTimeBegin = $("#txt_TimeBegin").val();
        postData.createTimeEnd = $("#txt_TimeEnd").val();

        postData.pageIndex = pageIndex;
        postData.pageSize = PageSize;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/catcoupon/Export/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#list").html(res);
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });

    }

    //导出类型变更
    var exportTypeChange = function () {
       var typevalue= $("#sel_ExportType").val();
       if(typevalue=="8")
       {
           $("#exportDiv").hide();
           $("#otherDiv").show();
       }else
       {
           $("#exportDiv").show();
           $("#otherDiv").hide();
       }
    }

    var getpdflist = function (pageIndex) {
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        var typ = $("#selStatus").val();

        var postData = {
            mid:Tools.GetParam("mallID"),
            startTime: $("#txt_TimeBegin").val(),
            endTime: $("#txt_TimeEnd").val(),
            jsFunc: "List.getpdflist",
            isSuccess: typ == "0" ? null : (typ == "1" ? true : false),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Export/PDFListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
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
            //var typevalue = $("#sel_ExportType").val();
            //if (typevalue == "8") {
            //    getpdflist();
            //} else {
                getList(PageIndex);
            //}
        });

        //导出类型变化
        $("#sel_ExportType").change(function () {
            //exportTypeChange();
        });

    }

    //初始化    
    return {
        init: function () {
            handleForm();
            //if (Tools.GetParam("isdlpdf"))
            getList(PageIndex);
            windows.getList = getList;
        },
        getList: getList
    };

}();