var settle = function () {
    var getPageList = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "no=" + $("#txtNo").val();
        rqData += "&approveNo=" + $("#txtApproveNo").val();
        rqData += "&mallID=" + $("#txtMallID").val();
        rqData += "&operationType=" + $("#txtOperationType").val();
        rqData += "&agreementNo=" + $("#txtAgreementNo").val();
        rqData += "&cashPlatformID=" + $("#txtCashPlatformID").val();
        rqData += "&mallCashNo=" + $("#txtMallCashNo").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsFunc=getPageList";
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Settlement/ListView",
            success: function (res) {
                App.unblockUI(20);
                if (res != null && res != "") {
                    $("#divList").html(res);
                }

            },
            error: function (res) {
                //App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
    }
    return {
        init: function () {
            window.getPageList = getPageList;
            getPageList(1);
        }
    };
}();