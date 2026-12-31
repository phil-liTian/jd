var LoadData = function () {


    var ShopMenberList = function (pageIndex) {
        var pageContent = $('#divList');
        var postData = $('#formSearch').serializeObject();

        App.blockUI(pageContent, false);

        postData.jsFunc = "LoadData.ShopMenberList";
        postData.pageIndex = (pageIndex === null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/WD/ShopMenberList",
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
    return {
        init: function () {
            ShopMenberList();
            $("#btnRedeemgifts").click(function () {
                location.href = "/WD/EditAgreement?mallid=" + $("#MallID").val()
            });
        },
        ShopMenberList: ShopMenberList,
    };
}();