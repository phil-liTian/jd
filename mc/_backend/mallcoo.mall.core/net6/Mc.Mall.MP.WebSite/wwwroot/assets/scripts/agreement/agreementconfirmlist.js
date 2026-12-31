var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallId=" + $('#MallID').val();
        rqData += "&userID=" + $("#UserID").val();
        rqData += "&userAgreementID=" + $("#UserAgreementID").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Agreement/AgreementConfirmListView?groupID=" + App.getQueryStringByName('groupID'),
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

    //处理表单
    var handleForm = function () {
        $('#btnSearch').click(function () {
            searchData();
        });
    }

    //授权协议明细
    var selCustomAgreementDetail = function (id) {

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            userAgreementCID: id
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Agreement/CustomAgreementConfirmDetail",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divShowCustomAgreementDetail").modal('show');
                if (res != null && res != "") {
                    $('#CustomAgreementList').html(res);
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
            handleForm();
            searchData();
            window.searchData = searchData;
            window.selCustomAgreementDetail = selCustomAgreementDetail;
        },

        selCustomAgreementDetail: selCustomAgreementDetail
    };
}();