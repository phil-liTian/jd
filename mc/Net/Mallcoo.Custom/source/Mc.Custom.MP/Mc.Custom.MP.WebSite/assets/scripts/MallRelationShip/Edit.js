var Edit = function () {
    //初始化
    var init = function () {
        releateInfoDivShow();
    }
    //保存配置
    var saveConfig = function ()
    {
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);
        var mallid = $("#MallID").val();
        var mallName = $("#MallID").find("option:selected").data("mn");
        if (!mallid) {
            App.unblockUI(pageContent);
            App.showTips('请选择线上商场');
            return false;
        }
        var saveObj = [];
        var crmBlockIDArr = [];
        var mallBlockIDArr = [];
        var isTips = false;
        var rows = $("#configRows tr");
        $.each(rows, function (i, item) {
            var crmBlockID = $.trim($(item).find("[name='CrmBlockID']").val());
            var crmBlockName = $.trim($(item).find("[name='CrmBlockName']").val());
            var mallBlockID = $.trim($(item).find("[name='MallBlockID']").val());
            var mallBlockName = $.trim($(item).find("[name='MallBlockName']").val());
           
            if (crmBlockID == "") {
                saveObj = [];
                App.unblockUI(pageContent);
                App.showTips('第' + (i + 1) + '行未添加有效CRM街区ID');
                isTips = true
                return false;
            }
            if (mallBlockID == "") {
                saveObj = [];
                App.unblockUI(pageContent);
                App.showTips('第' + (i + 1) + '行未添加有效猫酷街区ID');
                isTips = true
                return false;
            }
            if ($.inArray(crmBlockID, crmBlockIDArr) != -1) {
                saveObj = [];
                App.unblockUI(pageContent);
                App.showTips('存在相同的CRM街区ID, 请检查..');
                isTips = true
                return false;
            }
            if ($.inArray(mallBlockID, mallBlockIDArr) != -1) {
                saveObj = [];
                App.unblockUI(pageContent);
                App.showTips('存在相同的猫酷街区ID, 请检查..');
                isTips = true
                return false;
            }
            mallBlockIDArr.push(mallBlockID);
            crmBlockIDArr.push(crmBlockID);
            saveObj.push({ CrmBlockID: crmBlockID, CrmBlockName: crmBlockName, MallBlockID: mallBlockID, MallBlockName: mallBlockName});
        });
        if (isTips) {
            return false;
        }
        var postData = {
            MallID: mallid,
            MallName: mallName,
            OfflineMallID: $.trim($("[name='OfflineMallID']").val()),
            CrmMallID: $.trim($("[name='CrmMallID']").val()),
            Month: $.trim($("[name='Month']").val()),
            BlockRelationShips: saveObj,
            MallScope: $("#MallScope").val(),
            ID: $.trim($("[name='ID']").val()),
            HasDeafultComm: $("#HasDeafultComm").is(':checked'),
            IsOpenCommercialTypeAutoSync: $("#IsOpenCommercialTypeAutoSync").is(':checked'),
            CommercialTypeID: $("#CommercialTypeID").val(),
            SubCommercialTypeID: $("#SubCommercialTypeID").val(),
            ThirdMallCategoryID: $("#ThirdMallCategoryID").val(),
            UseDevShopID: $("#UseDevShopID").is(':checked'),
            DevelopID: $("#UseDevShopID").is(':checked')?$("#DevelopID").val():0,
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallRelationShip/Save",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功", 2000, function () {
                        window.location.href = "/MallRelationShip/Edit?mallID=" + mallid;
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    //添加街区
    var addBlock = function () {
        var rowHtml = `   <tr>
                                                <td>
                                                    <input name="CrmBlockID" type="text" placeholder="" class="form-control" >
                                                </td>
                                                <td>
                                                    <input name="CrmBlockName" type="text" placeholder="" class="form-control">
                                                </td>
                                                <td>
                                                    <input name="MallBlockID" type="text" placeholder="" class="form-control" >
                                                </td>
                                                <td>
                                                    <input name="MallBlockName" type="text" placeholder="" class="form-control">
                                                </td>
                                                <td>
                                                <button onclick="Edit.removeConfig(this);return false;" class="btn btn-danger">删除</button>
                                                </td>
                                            </tr>`;

        $("#configRows").append(rowHtml)
    }
    var removeConfig = function (target) {
        $(target).parents("tr").remove();
    }
    var SwitchTab = function (target) {
        var showId = "commShow"
        if ($(target).attr("name") == "UseDevShopID")
            showId = "useDevShopIDShow";
        if ($(target).is(':checked'))
            $("#" + showId).show()
        else
            $("#" + showId).hide()

    }
    var releateInfoDivShow = function () {
        
        if ($("#MallID").val()) {
            $("#releateInfoDiv").show();
            loadCommericals()
        }
        else {
            $("#releateInfoDiv").hide();
        }
    }

    var ChangeComm = function () {
        loadCommericals();
    }

    // 加载业态
    var loadCommericals = function () {
        var commercialTypeID = $("#CommercialTypeID").data("val")||""
        var subCommercialTypeID = $("#SubCommercialTypeID").data("val") || ""
        var currentFirstId = $("#CommercialTypeID").val()
        $.ajax({
            type: "POST",
            data: { mallID: $("#MallID").val(), CommercialTypeID: currentFirstId},
            url: "/MallRelationShip/LoadCommericals",
            success: function (res) {
                var html = ""
                $.each(res.d, function (i, item) {
                    var sel = item.ID == commercialTypeID ? "selected" : "";
                    if (currentFirstId) {
                        sel = item.ID == subCommercialTypeID ? "selected" : "";
                    }
                    html += '<option value="' + item.ID + '" ' + sel+'>' + item.Name+'</option>';
                }); 
                if (currentFirstId) {
                    $("#SubCommercialTypeID").html(html)
                }
                else {
                    $("#CommercialTypeID").html(html)
                    loadCommericals()
                }
                console.log(res)
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    return {
        init: init,
        saveConfig: saveConfig,
        addBlock: addBlock,
        removeConfig: removeConfig,
        switchTab: SwitchTab,
        releateInfoDivShow: releateInfoDivShow,
        ChangeComm: ChangeComm
    }
}();