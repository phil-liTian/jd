var List = function () {

    var getlist = function (pageIndex)
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            ticketName: $("#txt_TicketName").val(),
            pointName: $("#txt_PointName").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/ListView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var getlist1 = function (pageIndex) {
        var pageContent = $('#divAllContent');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#mallID").val(),
            ticketName: $("#txt_TicketName").val(),
            pointName: $("#txt_PointName").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/TicketQrCode/ListView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                App.unblockUI(pageContent);
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    var alertTips = function (tips,id) {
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
                mid: $("#mallID").val(),
                ticketID: $("#hidID").val()
            }
            $.ajax({
                type: "Post",
                data: postData,
                url: "/TicketQrCode/DeliveryPointExport",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "" && res.success == true) {
                        //$('#divTipsForm').modal('hide');
                        $("#btnExport").hide();
                        $("#btnDownLoad").show();
                        $("#divMsg").html(res.mess);
                        
                    } else {
                        $("#divMsg").html(res.mess);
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

    //删除
    var delTicket=function(id)
    {
        if(confirm("确定删除吗？"))
        {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            var postData = {
                id:id
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/TicketQrCode/DelTicket",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if(res.success)
                    {
                        alert("删除成功！");
                        getlist();
                    }else
                    {
                        alert(res.mess);
                    }
                },
                error: function (res) {
                }
            });
        }
    }

    var handleForm = function () {

        $("#btnSearch").click(function () {
            getlist();
        });

        //导出
        $("#btnExport").click(function () {
            dataExport();
        });
        getlist1();

    }

    return {
        init: function () {
            handleForm();
        },
        delTicket:delTicket,
        getlist: getlist,
        alertTips: alertTips
    }
}();