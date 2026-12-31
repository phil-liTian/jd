var WeixinDefaultReply = function () {

    //获取分页列表
    var getDefaultReplyList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            status: $("#Status").val(),
            keyword: $("#Keyword").val(),
            jsFunc: "WeixinDefaultReply.getDefaultReplyList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Weixin/DefaultReplyListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }


    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Weixin/DefaultReplyChangeStatus",
            success: function (res) {
                getKeywordsList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handleECard = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });


        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getDefaultReplyList();
            }
        });

        $("#btnSearch").click(function () {
            getDefaultReplyList();
        });

    }

    return {
        //main function to initiate the module
        init: function () {
            handleECard();
            getDefaultReplyList();
            window.changeStatus = changeStatus;
        },

        getDefaultReplyList: getDefaultReplyList
    };

}();