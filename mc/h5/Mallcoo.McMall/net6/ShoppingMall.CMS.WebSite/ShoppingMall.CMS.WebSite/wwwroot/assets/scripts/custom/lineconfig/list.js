var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").serializeObject();
        postData.MallID = Tools.GetParam("mallid");
        postData.PageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.PageSize = 10;

        var url = "/LineConfig/ListView";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    //变更状态
    var changeStatus = function (id, name, status) {
        var title = "确定将[" + name + "]更改为" + (status == 1 ? "禁用" : "正常") + "状态吗？";
        $("#divLineTitle").html(title);
        $("#hidLineID").val(id);
        $("#hidLineState").val(status);
        $("#hidLineChangeState").val(status == 1 ? 0 : 1);
        $("#divModifyLineStatus").modal('show');
    }

    var sureToChange = function () {
        var pageContent = $('#btnModifyState');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: Tools.GetParam("mallid"),
            LineID: $("#hidLineID").val(),
            LineStatus: $("#hidLineState").val(),
            ChangeStatus: $("#hidLineChangeState").val()
        };
        var url = "/LineConfig/ChangeStatus";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);
                if (!res.success) {
                    App.showTips(res.err);
                } else {
                    App.showTips("保存成功");
                    $("#divModifyLineStatus").modal("hide");
                    getList();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var handForm = function () {

        $("#btnModifyState").click(function () {
            sureToChange();
        });

        getList();
    }

    var addNewLine = function () {
        $("#txt_CenterNo").val("");
        $("#txt_LineName").val("");
        $("#txt_AreaNo").val("");
        $("#txt_ID").val("");
        $("#divLingConfig").modal('show');
    }
    var editLine = function (obj) {
        $("#txt_LineName").val(obj.Name);
        $("#txt_WorkShopType").val(obj.WorkShopType);
        $("#txt_ID").val(obj.ID);
        $("#txt_CenterNo").val(obj.No);
        $("#txt_AreaNo").val(obj.AreaNo);
        $("#divLingConfig").modal('show');
    }

    var workShopConfig = function () {
        getWorkShopConfig();
        $("#divWorkShopConfig").modal('show');
    }

    var saveLineConfig = function () {
        var postData = {
            mallId: mallId,
            id: $("#txt_ID").val(),
            no: $("#txt_CenterNo").val(),
            name: $("#txt_LineName").val(),
            areaNo: $("#txt_AreaNo").val(),
            workShopType: $("#txt_WorkShopType").val(),
        }
        var pageContent = $('#btnLingConfig');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/LineConfig/SavePrintProgram",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    App.showTips(res.Message);
                } else {
                    App.showTips("保存成功");
                    $("#divLingConfig").modal("hide");
                    getList();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var saveWorkShopConfig = function () {
        var postData = {
            mallId: mallId,
            logisticyType: $("#t_LogisticyType").val(),
            printAct: $("#t_PrintAct").is(':checked'),
            actLink: $("#t_ActLink").val(),
            workShopType: $("#t_WorkShopType").val(),
            sender: $("#t_Sender").val(),
            senderMobile: $("#t_SenderMobile").val(),
            sendAddress: $("#t_SendAddress").val(),
        }
        var pageContent = $('#btnWorkShopConfig');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/LineConfig/SaveWorkShopConfig",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    App.showTips(res.Message);
                } else {
                    App.showTips("保存成功");
                    $("#divWorkShopConfig").modal("hide");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var getWorkShopConfig = function () {
        var postData = {
            MallID: mallId,
            WorkShopType: $("#t_WorkShopType").val()
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/LineConfig/GetWorkShopConfig",
            success: function (res) {
                $("#t_LogisticyType").val(res.Data.LogisticyType || 1001);
                $("#t_PrintAct").bootstrapSwitch('state', res.Data.PrintAct||false);
                $("#t_ActLink").val(res.Data.ActLink || "");
                $("#t_Sender").val(res.Data.Sender || "");
                $("#t_SenderMobile").val(res.Data.SenderMobile || "");
                $("#t_SendAddress").val(res.Data.SendAddress || "");
            },
            error: function (res) {

            }
        });
    }

    return {
        init: function () {
            handForm();
        },
        getList: getList,
        changeStatus: changeStatus,
        addNewLine: addNewLine,
        editLine: editLine,
        workShopConfig: workShopConfig,
        saveLineConfig: saveLineConfig,
        saveWorkShopConfig: saveWorkShopConfig,
        getWorkShopConfig: getWorkShopConfig,
    }

}();