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
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/CustomUnBindPlateNo"),
            success: function (res) {
                if (res && res.m === 1) {
                    getPlateNoList();
                } else {
                    App.showTips('解绑失败:', res? res.e : '');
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
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/CustomPlateNoListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    // 渲染页面
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            hasPlateNoManagePermission: window.checkPermission(['PlateNoManage']),
                            plateNoList: res.d.PlateNoList || [],
                        },
                    });
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "PlateNoManage.getPlateNoList({0})"
                    });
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
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/CustomGetSetting"),
            success: function (res) {
                if (res && res.m === 1) {
                    $("#bindNum").val(res.d.bindCarNumber);
                    $('#bindsettingModal').modal();
                } else {
                    App.showTips('失败:', res? res.e : '');
                }

            },
            error: function (res) {
                App.showTips('网络失败，请重试!');
            }
        });
    }

    var handle = function () {
        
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
        var href = Menu.$SiteDomain_MP_USER  + 'Member/UserList?mallID=' + mallID + '&groupID=5&uid=' + uid;
        window.open(href);
    }

    var saveConfig = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            bindCarNumber: $("#bindNum").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/PlateNoManageExtend/CustomPlateNoConfigEdit"),
            success: function (res) {
                if (res) {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        $('#bindsettingModal').modal('hide');
                    });
                }
            },
            error: function (res) {
                App.showTips('保存失败，请重试!');
            }
        });
    }
    
    return {
        //main function to initiate the module
        init: function () {
            handle();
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