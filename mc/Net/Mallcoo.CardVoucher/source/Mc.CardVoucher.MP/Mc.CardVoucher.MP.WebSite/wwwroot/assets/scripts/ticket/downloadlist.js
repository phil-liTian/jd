var DownLoadList = function () {
    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            ticketID: $("#hidID").val(),
            jsFunc: "DownLoadList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/DownLoadListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    //确定下载
    var downLoad=function()
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        
        var _pageStartIndex = 0;
        var _pageEndIndex = 0;
        var type = $("#seldlType").val();
        switch (type) {
            case "2"://未下载
                _pageEndIndex = $("#txt_dlCount").val();
                break;
            case "3"://区间
                _pageStartIndex = $("#txt_StartCount").val();
                _pageEndIndex = $("#txt_EndCount").val();
                break;
        }

        var postData = {
            mid: $("#hidMallID").val(),
            ticketID: $("#hidID").val(),
            dpointID: $("#hidDoLPointID").val(),
            dltype: $("#seldlType").val(),
            pageStartIndex: _pageStartIndex,
            pageEndIndex: _pageEndIndex
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/GeneratePDF",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divDownLoadQRCode").modal('hide');
                $("#divTipsForm").modal('show');
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    //下载全部
    var downLoadAll=function()
    {
        if(confirm("确定全部下载吗？")){
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                mid: $("#hidMallID").val(),
                ticketID: $("#hidID").val(),
                dpointID: 0,
                dltype: 1,
                pageStartIndex: 0,
                pageEndIndex: 0
            }

            $.ajax({
                type: "POST",
                data: postData,
                url: "/TicketQrCode/GeneratePDF",
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divDownLoadQRCode").modal('hide');
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    //alert("获取列表失败");
                }
            });
        }
    }

    //弹出框
    var dlTips = function (id) {
        $("#txt_StartCount").val("");
        $("#txt_EndCount").val("");
        $("#txt_dlCount").val("");
        $("#selSectionDiv").hide();
        $("#hidDoLPointID").val(id);
        $("#seldlType").val(1);
        $("#seldlType").attr("disabled", false);
        selChange();
        $("#divDownLoadQRCode").modal('show');
    }

    //下拉框选择变更
    var selChange = function () {
        var type = $("#seldlType").val();
        switch (type) {
            case "1"://全部
                $("#dlCountDiv").hide();
                $("#selSectionDiv").hide();
                break;
            case "2"://未下载
                $("#dlCountDiv").show();
                $("#selSectionDiv").hide();
                break;
            case "3"://区间
                $("#dlCountDiv").hide();
                $("#selSectionDiv").show();
                break;
        }
    }

    //继续生成二维码
    var continueGenerateVCode=function(tid,id)
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            ticketID: tid,
            pointID: id
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/ContinueGenerate",
            success: function (res) {
                App.unblockUI(pageContent);
                alert(res.mess);
                if (res.success) {
                    getlist();
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    //生成二维码
    var generateVCode = function (tid,id,putid) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            ticketID: tid,
            pointID: id,
            endTime:$("#hidEndTime").val(),
            putID:putid
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/GeneratePQRCode",
            success: function (res) {
                App.unblockUI(pageContent);
                //$("#divTipsForm").modal('show');
                alert(res.mess);
                getlist();
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var handleForm = function () {
        getlist();
        //点击查看示例
        $("#btnPaperImg").click(function () {
            $("#BatchInportModal").modal('show');
        });
        //下载全部
        $("#btnDLAll").click(function () {
            downLoadAll();
        });

        //下载未下载的
        $("#btnNoDL").click(function () {
            $("#txt_StartCount").val("");
            $("#txt_EndCount").val("");
            $("#txt_dlCount").val("");
            $("#seldlType").val(2);
            $("#seldlType").attr("disabled", true);
            $("#selSectionDiv").hide();
            $("#hidDoLPointID").val(0);
            selChange();
            $("#divDownLoadQRCode").modal('show');
        });

        $("#seldlType").change(function () {
            selChange();
        });

        //确认下载
        $("#btnDLSure").click(function () {
            downLoad();
        });
        
    }

    return {
        init: function () {
            handleForm();
            window.PositiveInteger = PositiveInteger;
        },
        getlist: getlist,
        dlTips: dlTips,
        generateVCode: generateVCode,
        continueGenerateVCode: continueGenerateVCode
    }
}();