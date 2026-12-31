var List = function () {

    var form = $('#formInfo');

    //积分历史列表
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "batchID=" + $('#BatchID').val();
        rqData += "&bonusStartTime=" + $('#BonusStartTime input').val();
        rqData += "&bonusEndTime=" + $('#BonusEndTime input').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Bonus/BonusClearHistoryListView?groupID=" + App.getQueryStringByName('groupID'),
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


    //Excel导出
    var listExport = function () {
        var params = "?mallId=" + $('#MallID').val() +"&batchID=" + $('#BatchID').val()+ "&bonusStartTime=" + $("#BonusStartTime").val() + "&bonusEndTime=" + $("#BonusEndTime").val();
        window.open("/Bonus/BonusClearHistoryExport" + params);
    }

    var handleEdit = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#btnExport').click(function () {
            listExport();
        });
        
        $('#btnSearch').click(function () {
            searchData();
        });

    }



    return {
        init: function () {
            handleEdit();
            searchData();
            window.searchData = searchData;
        },
    };

}();