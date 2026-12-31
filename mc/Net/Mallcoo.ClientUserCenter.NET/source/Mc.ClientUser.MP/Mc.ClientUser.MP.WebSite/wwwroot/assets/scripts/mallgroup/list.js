var List = function () {
    var form = $('#formInfo');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "keyWords=" + $('#KeyWords').val().trim();
        rqData += "&groupID=" + $('#GroupID').val();
        rqData += "&isNullGroup=" + $('#IsNullGroup').val();
        rqData += "&crmType=" + $('#CRMType').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallGroup/ListView?groupID=" + App.getQueryStringByName('groupID'),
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

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
        }
    };
}();