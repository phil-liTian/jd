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
            ticketId: Number($("#hidID").val()),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/PQRTCodeV2/deliveryPoints/page",
            success: function (res) {
                if (res && res.m === 1 && res.d && Array.isArray(res.d.data)) {
                    // V2 返回 Pager<DeliveryPointDTOV2>
                    var template = $('#DownLoadListTemplate').html();
                    var strHtml = nunjucks.renderString(template, {
                        data: res.d.data,
                        ticketEntity: window.__ticketEntity
                    });
                    $('#divList').html(strHtml);

                    var responsePageSize = Number(res.d.pageSize) || App.PageSize;
                    $("#pageContainer").mcPager({
                        pageIndex: Number(res.d.pageIndex) || 1,
                        pageSize: responsePageSize,
                        className: "pagination",
                        // mcPager 的 totalPageCount 参数名有误导性，实际需要传总记录数
                        totalPageCount: Number(res.d.totalCount) || 0,
                        ajaxProviderFormat: "DownLoadList.getlist({0})"
                    });

                    // 列表是动态渲染的，渲染后重新应用权限控制
                    $('#divList [data-permission-cell]').each(function () {
                        var permission = $(this).data('permission');
                        if (permission) {
                            checkPermission([permission], this);
                        }
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#divList').html("获取列表失败");
            }
        });
    }

    //确定下载
    var downLoad = function () {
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
            mallId: Number($("#hidMallID").val()),
            ticketId: Number($("#hidID").val()),
            dpointId: Number($("#hidDoLPointID").val()),
            dltype: Number($("#seldlType").val()),
            pageStartIndex: Number(_pageStartIndex),
            pageEndIndex: Number(_pageEndIndex)
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/PQRTCodeV2/generatePDF",
            success: function (res) {
                App.unblockUI(pageContent);
                if (!res || res.m !== 1 || !res.d || res.d.success !== true) {
                    alert(res && res.d && res.d.message ? res.d.message : "当前没有可下载的二维码");
                    return;
                }
                $("#divDownLoadQRCode").modal('hide');
                $("#divTipsForm").modal('show');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                alert("提交下载任务失败");
            }
        });
    }

    //下载全部
    var downLoadAll = function () {
        if (confirm("确定全部下载吗？")) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                mallId: Number($("#hidMallID").val()),
                ticketId: Number($("#hidID").val()),
                dpointId: 0,
                dltype: 1,
                pageStartIndex: 0,
                pageEndIndex: 0
            }

            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json",
                url: "/api/mp/PQRTCodeV2/generatePDF",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (!res || res.m !== 1 || !res.d || res.d.success !== true) {
                        alert(res && res.d && res.d.message ? res.d.message : "当前没有可下载的二维码");
                        return;
                    }
                    $("#divDownLoadQRCode").modal('hide');
                    $("#divTipsForm").modal('show');
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    alert("提交下载任务失败");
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
    var continueGenerateVCode = function (tid, id) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            ticketId: tid,
            pointId: id
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/PQRTCodeV2/continueGenerate",
            success: function (res) {
                App.unblockUI(pageContent);
                alert(res.d.message);
                if (res.d.success) {
                    getlist();
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    //生成二维码
    var generateVCode = function (tid, id, putid) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            ticketId: tid,
            pointId: id,
            endTime: $("#hidEndTime").val(),
            putId: putid
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/mp/PQRTCodeV2/generatePQRCode",
            success: function (res) {
                App.unblockUI(pageContent);
                //$("#divTipsForm").modal('show');
                alert(res.d.message);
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
            window.PositiveInteger = PositiveInteger;
            handleForm();
        },
        getlist: getlist,
        dlTips: dlTips,
        generateVCode: generateVCode,
        continueGenerateVCode: continueGenerateVCode
    }
}();
