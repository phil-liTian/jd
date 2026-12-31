var List = function () {

    let InitSwitchInput = function (selecter, onSwitchChange) {
        $(selecter).bootstrapSwitch({
            onSwitchChange: function (event, state) {
                $(this).data("val", state)
                onSwitchChange(event, state)
            }
        });
    }

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "OnTrialProductId=" + $('#OnTrialProductId').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&mobile=" + $('#mobile').val();
        rqData += "&CardNo=" + $('#CardNo').val();
        rqData += "&OrderNo=" + $('#OrderNo').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/THGC/TrialReportListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    function Look(id) {
        $("#divUpdatePutIn").data("id", id);
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        rqData = {
            id: id,
            mallid: $('#MallID').val()
        }
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/THGC/TrialReportDetail",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    $(".OnTrialProductName").text(res.data.OnTrialProductName+"")
                    $(".txtExchangeTime").text(res.data.txtExchangeTime + "")
                    $(".Member .mobile").text(res.data.Mobile + "")
                    $(".Member .CardTitle").text(res.data.CardName + "")
                    $(".Member .userName").text(res.data.UserName + "")
                    $(".Member .CardNo").text(res.data.CardNo + "")
                    $(".Content").text(res.data.Content + "")
                    $('#Ishow').bootstrapSwitch('state', res.data.IsShow);
                    let imgHtml = "";
                    for (let i in res.data.Image) {
                        imgHtml += "<a target='_blank' href='" + res.data.Image[i].originImg + "'><img src='" + res.data.Image[i].Image +"'></a>";
                    }
                    $(".Imgs").html(imgHtml)
                    $("#Weight").val(res.data.Weight)
                    $("#divUpdatePutIn").modal("show");
                } else {
                    App.showTips(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }


    var handleForm = function () {
        $("#btnSearch").click(function () {
            searchData()
        });
        InitSwitchInput("#Ishow")
        $(".examine").click(function () {
            rqData = {
                id: $("#divUpdatePutIn").data("id"),
                mallid: $('#MallID').val(),
                Ishow: $("#Ishow").data("val"),
                Weight: $("#Weight").val(),
            }
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/THGC/ToExamine",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res.success) {
                        $("#divUpdatePutIn").modal("hide");
                        searchData()
                    } else {
                        App.showTips(res.msg);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        });
        $("#btndownload").click(function () {
            var rqData = "OnTrialProductId=" + $('#OnTrialProductId').val();
            rqData += "&mallId=" + $('#MallID').val();
            rqData += "&mobile=" + $('#mobile').val();
            rqData += "&CardNo=" + $('#CardNo').val();
            rqData += "&OrderNo=" + $('#OrderNo').val();
            window.open("/THGC/TrialReportListDownLoad?" + rqData)
        })
    }
     
    return {
        init: function () {
            handleForm();
            searchData();
        },
        searchData: searchData,
        Look: Look
    };
}();