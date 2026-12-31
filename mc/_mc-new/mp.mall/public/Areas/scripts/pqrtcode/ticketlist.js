var List = function () {

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            ticketName: $("#txt_TicketName").val(),
            pointName: $("#txt_PointName").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        }

        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(postData),
            url: "/api/mp/PQRTCodeV2/listView",
            success: function (res) {
                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#TicketListTemplate').html();

                        formatListData(res.d.data)

                        var strHtml = nunjucks.renderString(template, { data: res.d.data, ...res.d.data });
                        $('#tbTicketList').html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.getlist1({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#tbTicketList').html(res);
                    }
                } else {
                    $('#tbTicketList').html("暂无数据");
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var formatListData = function (list) {
        list.map(item => {
            var pointList = item.pointList || [];
            item.pointAlertName = pointList.map(v => {
                return v.thirdPartyName
            }).join('，')
            item.pointNameDesc = item.pointAlertName.length > 20 ? item.pointAlertName.slice(0, 20) + '...' : item.pointAlertName
            item.statusName = item.isDownLoad ? '已下载' : '待下载'
        })
    }

    var getlist1 = function (pageIndex) {
        var pageContent = $('#divAllContent');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            ticketName: $("#txt_TicketName").val(),
            pointName: $("#txt_PointName").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        }

        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(postData),
            url: "/api/mp/PQRTCodeV2/listView",
            success: function (res) {
                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        formatListData(res.d.data)
                        var template = $('#TicketListTemplate').html();
                        var strHtml = nunjucks.renderString(template, { data: res.d.data, ...res.d.data });
                        $('#tbTicketList').html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex,
                            pageSize: res.d.pageSize,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.getlist1({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#tbTicketList').html(res);
                    }
                } else {
                    $('#tbTicketList').html("暂无数据");
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var alertTips = function (tips, id) {
        $("#divMsg").html(tips);
        $("#hidID").val(id);
        $("#btnExport").show();
        $("#btnDownLoad").hide();
        $("#divTipsForm").modal('show');

    }

    //导出数据
    var dataExport = function () {
        if (confirm("确定导出全部数据吗")) {
            var pageContent = $('#divTipsForm1');
            App.blockUI(pageContent, false);
            var postData = {
                mallId: $("#mallID").val(),
                ticketId: $("#hidID").val()
            }
            $.ajax({
                type: "POST",
                contentType: "application/json",
                data: JSON.stringify(postData),
                url: "/api/mp/PQRTCodeV2/deliveryPointExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "" && res.d && res.d.success == true) {
                        //$('#divTipsForm').modal('hide');
                        $("#btnExport").hide();
                        $("#btnDownLoad").show();
                        $("#divMsg").html(res.d.message);

                    } else {
                        $("#divMsg").html(res.d ? res.d.message : res.e);
                        $("#btnExport").hide();
                        $("#btnDownLoad").show();
                    }
                },
                error: function (a, b, c) {
                    App.unblockUI(pageContent);
                }
            });
        }
    }

    ////删除 已删除
    //var delTicket = function (id) {
    //    if (confirm("确定删除吗？")) {
    //        var pageContent = $('#divList');
    //        App.blockUI(pageContent, false);
    //        var postData = {
    //            id: id
    //        }
    //        $.ajax({
    //            type: "POST",
    //            data: postData,
    //            url: "/api/mp/PQRTCode/DelTicket",
    //            success: function (res) {
    //                App.unblockUI(pageContent);
    //                if (res.success) {
    //                    alert("删除成功！");
    //                    getlist();
    //                } else {
    //                    alert(res.mess);
    //                }
    //            },
    //            error: function (res) {
    //            }
    //        });
    //    }
    //}

    var handleForm = function () {

        $("#btnSearch").click(function () {
            getlist();
        });

        //导出
        $("#btnExport").click(function () {
            dataExport();
        });
        getlist();

    }

    return {
        init: function () {
            handleForm();
        },
        getlist1,
        //delTicket: delTicket,
        getlist: getlist,
        alertTips: alertTips
    }
}();