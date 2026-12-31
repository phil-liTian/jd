var List = function () {

    //更改状态
    var showChangeStatus = function (regionid) {
        $("#selRegionID").val(regionid);
        $("#divUpdateStatus").modal("show");
    };
    //删除数据
    var showDeleteDiv = function (regionid) {
        $("#divDelStatus").val(regionid);
        $("#divDeleteRegion").modal("show");
    };

    //修改数据
    var changeStatus = function (status) {
        //var rqData = "regionid=" + $("#selRegionID").val() + "&status=" + status;
        var rqData = {
            regionid: $("#selRegionID").val(),
            status: status
        };
        //debugger;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Region/UpdateMallStatus",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "修改状态成功！" : res.err);
                    if (res.success) {
                        getRegionList();
                    }
                }
            },
            error: function (res) {
                App.showTips("修改状态失败，请重试!");
            }
        });
    }


    //获取分页列表
    var getRegionList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            province: $("#Province").val(),
            city: $("#City").val(),
            depth: $("#Depth").val(),
            status: $("#selStatus").val(),
            keyword: $("#KeyWord").val(),
            jsFunc: "getRegionList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Region/RegionListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }


    $("#Province").change(function () {
        var city = $("#City").val();
        $("#s2id_City").find('.select2-chosen').text("请选择");
        var optionStr = "";
        var postData = {
            parentId: $("#Province").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Service/GetRegionListByParentId",
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.List, function (i, item) {
                        optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    });
                    $("#City").html(optionStr);
                }
                else {
                }
            },
            error: function (res) {
            }
        });

        $("#City").val("");
    });

    var changeHasDeveloped = function (id, hasDeveloped) {

        var rqData = {
            id: id,
            hasDeveloped: hasDeveloped
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Region/ChangeHasDeveloped",
            success: function (res) {

                if (res.success) {
                    getRegionList();
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips('修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var changeCityLevel = function (id, cityLevel) {

        var rqData = {
            id: id,
            cityLevel: cityLevel
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Region/ChangeCityLevel",
            success: function (res) {

                if (res.success) {
                    getRegionList();
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips('城市等级修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    //展示数据源地址
    var showRegionUrl = function () {
        var postData = {};
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Region/GetTengXunUrl",
            success: function (res) {
                if (res != null && res != "") {
                    $("#txtRegionSyncUrl").val(res.data.RegionUrl);
                }
                $("#divShowRegionSync").modal("show");
            },
            error: function (res) {
            }
        });
    };

    var btnSaveRegionSync = function () {
        var postData = {
            RegionUrl: $("#txtRegionSyncUrl").val()
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Region/RegionSyncSave",
            success: function (res) {
                $("#divShowRegionSync").modal("hide");
            },
            error: function (res) {
            }
        });
    };

    // 同步数据
    var syncRegion = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Region/SynchronizationData",
            success: function (res) {
                App.unblockUI(pageContent);
                getRegionList();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    var handForm = function () {

        //改为正常状态btnFreezed
        $("#btnNormal").click(function () {
            changeStatus(1);
        });
        //改为冻结状态
        $("#btnFreezed").click(function () {
            changeStatus(0);
        });
        //改为删除状态
        $("#btnDelete").click(function () {
            changeStatus(-1);
        });
        // 查询数据
        $("#btnSearch").click(function () {
            getRegionList();
        });


        getRegionList();
    };

    return {
        //main function to initiate the module
        init: function () {
            handForm();

            window.showChangeStatus = showChangeStatus;
            window.showDeleteDiv = showDeleteDiv;
            window.getRegionList = getRegionList;
            window.changeStatus = changeStatus;
            window.showRegionUrl = showRegionUrl;
            window.btnSaveRegionSync = btnSaveRegionSync;
            window.syncRegion = syncRegion;
            window.changeHasDeveloped = changeHasDeveloped;
            window.changeCityLevel = changeCityLevel;
        }
    };

}();