var PlateNoManage = function () {
    //执行解绑操作
    var changeStatus = function (id, reason) {
        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
            reason: reason
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PlateNoManageExtend/UnBindPlateNo",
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
            IsDel: $.trim($("#IsDel").val()),
            jsFunc: "PlateNoManage.getPlateNoList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PlateNoManageExtend/PlateNoListView",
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

    var handle = function (placeholder) {
        
        PlateNoManage.placeholder = placeholder;

        $("#btnSearch").click(function () {
            getPlateNoList();
        });
        
        $("#btn_delate").click(function () {
            $("#bindid").val(0);
            $("#reason").val("");
            $("#plateNoModel").html('');
            $('#unbindModal').modal('hide');
        });

        $("#btn_submit").click(function () {

            changeStatus($("#bindid").val(), $("#reason").val())

            $('#unbindModal').modal('hide');
        });

    }

    var setModal = function (id, reason,plateno) {
        $("#bindid").val(id);
        $("#reason").val(reason);
        $("#plateNoModel").html(plateno);
        $('#unbindModal').modal();
    }

    var getReason = function (reason, updator) {
        $("#reasonModel").html(reason);
        $("#updator").html(updator);
        $('#reasonModal').modal();
    }

    var gotoUserCenter = function (mallID, uid) {
        var href = '//user.mp' + PlateNoManage.placeholder + '.mallcoo.cn/Member/UserList?mallID=' + mallID + '&groupID=5&uid=' + uid;
        window.open(href);
    }
    
    return {
        //main function to initiate the module
        placeholder: '-t',
        init: function (placeholder) {
            handle(placeholder);
            getPlateNoList();
            fixedTableColumn();
            window.changeStatus = changeStatus;
            window.setModal = setModal;
            window.getReason = getReason;
            window.gotoUserCenter = gotoUserCenter;
        },

        getPlateNoList: getPlateNoList,
        //,showModal: showModal
    };

}();