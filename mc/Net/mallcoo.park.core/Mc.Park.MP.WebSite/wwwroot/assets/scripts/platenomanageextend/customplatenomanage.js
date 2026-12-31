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
            url: "/PlateNoManageExtend/CustomUnBindPlateNo",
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
            url: "/PlateNoManageExtend/CustomPlateNoListView",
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

    var getSetting = function () {
        var rqData = {
            mallID: $("#mallID").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PlateNoManageExtend/CustomGetSetting",
            success: function (res) {
                if (res.success) {
                    $("#bindNum").val(res.bindCarNumber);
                    $('#bindsettingModal').modal();
                } else {
                    String.format(App.showTips('失败:{0}'), res.err);
                }

            },
            error: function (res) {
                App.showTips('网络失败，请重试!');
            }
        });
    }

    var handle = function (placeholder) {
        
        PlateNoManage.placeholder = placeholder;

        $("#btnSearch").click(function () {
            getPlateNoList();
        });

        $(document).on("click", "#PlateNoConfig_Btn", function () {
            // 获取配置信息
            getSetting();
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

        $("#btn_delateSetting").click(function () {
            
            $('#bindsettingModal').modal('hide');
        });

        $("#btn_submitSetting").click(function () {
            saveConfig();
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
        //var href = '//user.mp' + PlateNoManage.placeholder + '.mallcoo.cn/Member/UserList?mallID=' + mallID + '&groupID=5&uid=' + uid;
        //window.open(href);
        alert("待提供")
    }

    var saveConfig = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            bindCarNumber: $("#bindNum").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PlateNoManageExtend/CustomPlateNoConfigEdit",
            success: function (res) {
                if (res.success) {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        $('#bindsettingModal').modal('hide');
                    });
                } else {
                    App.showTips(String.format('保存失败:{0}'), res.err);
                }

            },
            error: function (res) {
                App.showTips('保存失败，请重试!');
            }
        });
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