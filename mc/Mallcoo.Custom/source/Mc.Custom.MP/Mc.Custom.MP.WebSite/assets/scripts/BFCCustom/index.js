var List = function () {

    let SearchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "&begin=" + $('#begin').val().trim();
        rqData += "&end=" + $('#end').val();
        rqData += "&Title=" + $('#Title').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=List.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/BCCustomMenberRights/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);

                    $(".changeStatus").click(function () {
                        changeStatus({ id: $(this).data("id"), status: $(this).data("status")})
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    let initControll = function () {
        $(".searchButton").click(function () {
            SearchData()
        })
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
    }

    let changeStatus = function (data) {

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: data,
            url: "/BCCustomMenberRights/changeStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    SearchData()
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });
    }

    return {
        init: function () {
            initControll();
            SearchData();
        }
    }
}();