var List = function () {

    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mid: $("#hidMallID").val(),
            mpputRuleID: $("#hidMPPIcrID").val(),
            userId: $("#txt_userID").val(),
            userCard: $("#txt_userCard").val().replace(/\s/g, ""),
            userPhone: $("#txt_userPhone").val().replace(/\s/g, ""),
            isExcptionUser: $("#ddl_IsExcption").val() == "1" ? false : ($("#ddl_IsExcption").val() == "0"?true:null),
            sendStatus: $("#ddl_SendStatus").val() == "1" ? true : ($("#ddl_SendStatus").val() == "0" ? false : null),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MPPutInCoupon/InfoListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });
    }

    // 导出发券详情
    var MPPutInCouponInfoExport=function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.mallID = Tools.GetParam("mallID");
        postData.MPPICRID = $("#hidMPPIcrID").val();

        postData.UserID = $("#txt_userID").val();
        postData.UserCard = $("#txt_userCard").val().replace(/\s/g, "");
        postData.UserPhone = $("#txt_userPhone").val().replace(/\s/g, "");
        postData.IsException = $("#ddl_IsExcption").val() == "1" ? false : ($("#ddl_IsExcption").val() == "0" ? true : null);
        postData.SendStatus = $("#ddl_SendStatus").val() == "1" ? true : ($("#ddl_SendStatus").val() == "0" ? false : null);

        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/Export",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg").html(res.Message);
                    $('#divConfirm').modal('show');
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divConfirm').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    //导出
    var ExportInfo = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {};
        postData.mallID = $("#hidMallID").val();
        postData.MPPICRID = $("#hidMPPIcrID").val();
        postData.UserID = $("#txt_userID").val();
        postData.UserCard = $("#txt_userCard").val();
        postData.UserPhone = $("#txt_userPhone").val();
        postData.IsException = $("#ddl_IsExcption").val() == "1" ? false : ($("#ddl_IsExcption").val() == "0" ? true : null);
        postData.SendStatus = $("#ddl_SendStatus").val() == "1" ? true : ($("#ddl_SendStatus").val() == "0" ? false : null);
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/MPPutInCoupon/Export",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divMsg").html(res.Message);
                    $('#divConfirm').modal('show');
                } else {
                    $("#divMsg").html(res.Message);
                    $('#divConfirm').modal('show');
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }

    var handForm = function () {
        //查询列表
        $("#btnSearch").click(function () {
            getList(1);
        });

        $("#btnExport").click(function () {
            ExportInfo();
        });

        getList(1);
    }

    return {
        init: function () {
            handForm();
            window.PositiveInteger = PositiveInteger;
        },
        getList: getList
    }
}();