var LoadData = function () {

    var Initial = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
    };

    var CardList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();

        App.blockUI(pageContent, false);

        postData.jsFunc = "LoadData.CardList";
        postData.pageIndex = (pageIndex === null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/SHHQG/CardListDataView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);

                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    };

    var RefreshBalance = function (cardcode, uid, event) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        console.log(event);
        $.ajax({
            type: "POST",
            data: {
                MallID: $("#MallID").val(),
                CardCode: cardcode,
                UserId: uid
            },
            async: false,
            url: "RefreshBalance",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    $(event).prev().text(res.Data.Balance);
                    App.showTips('操作成功');
                } else {
                    App.showTips('操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var Refunding = function (refundid) {
        console.log("refunding = " + refundid);
        //$("#payModal").modal('show');
        //https://pay.mp-t.mallcoo.cn/ManualRefund/List?mallID=10008&groupID=3

    };
    //导出
    var CardListExport = function () {

        var rqData = "";
        var formJson = $('#formSearch').serializeObject();
        $.each(formJson, function (i, v) {
            rqData += i + "=" + v + "&";
        });
        rqData += Math.random();
        location.href = "/SHHQG/ExportCardsDataTable?" + rqData;

    };

    return {
        init: function () {
            Initial();
            CardList();
        },
        CardList: CardList,
        Refunding: Refunding,
        CardListExport: CardListExport,
        RefreshBalance: RefreshBalance
    };
}();