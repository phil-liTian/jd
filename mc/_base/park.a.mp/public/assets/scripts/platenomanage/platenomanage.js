var PlateNoManage = function () {
    //执行解绑操作
    var changeStatus = function (mallID, plateNo) {
        var rqData = {
            mallID: mallID,
            plateNo: plateNo
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManage/UnBindPlateNo"),
            success: function (res) {
                if (res.success) {
                    getPlateNoList();
                } else {
                    String.format(App.showTips('解绑失败:{0}'), res.err);
                }

            },
            error: function (res) {
                App.showTips('解绑失败，请重试!');
            }
        });
    }



    //获取分页列表
    var getPlateNoList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            plateNo: $.trim($("#plateNo").val()),
            mobile: $.trim($("#mobile").val()),
            cardNo: $.trim($("#cardNo").val()),
            jsFunc: "PlateNoManage.getPlateNoList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManage/PlateNoListView"),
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

    var handle = function () {
        $("#btnSearch").click(function () {
            getPlateNoList();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getPlateNoList();
            fixedTableColumn();
            window.changeStatus = changeStatus;
        },

        getPlateNoList: getPlateNoList,
        //,showModal: showModal
    };

}();