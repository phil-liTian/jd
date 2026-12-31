;
var Edit = function () {

    var isMallGroupMode = false;
    var needAlipayPIDAppTypes = $('#NeedAlipayPIDAppTypes').val().split(",");

    var doEdit = function () {
        var postData = $("#form").serializeObject();
        postData.AppTypes = getAppTypes();
        postData.MallInfos = getMallInfos(postData);
        postData.MallID = 0;

        $.ajax({
            type: "POST",
            url: "/AliAppAuth/DoEdit",
            dataType: 'json',
            data: postData,
            success: function (res) {
                var msg = res.success ? "保存成功！" : res.err;
                if (!msg && res.Code == -1 && res.Message) {
                    msg = res.Message;
                }
                App.showTips(msg, 1500, function () {
                    if (res.success) {
                        window.location.href = "/AliAppAuth/AliAppAuthList/";
                    }
                });
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        })
    }

    var getAppTypes = function () {
        var appTypes = [];
        $("#cbAppTypes input:checkbox:checked").each(function () {
            appTypes.push(parseInt($(this).val()));
        });
        $("#cbAppTypes2 input:checkbox:checked").each(function () {
            appTypes.push(parseInt($(this).val()));
        });
        return appTypes;
    };

    var getMallInfos = function (postData) {
        var mallInfos = [];
        var isMallGroupMode = getIsMallGroupMode();
        if (isMallGroupMode) {
            $("#tableMallinfos tbody tr").each(function () {
                var mallID = $(this).find('select[name="MallID2"]').val();
                var alipayMallID = $(this).find('input[name="AlipayMallID2"]').val();
                var alipayMallName = $(this).find('input[name="AlipayMallName2"]').val();
                var AlipayPID = $(this).find('input[name="AlipayPID2"]').val();

                if (!mallID) {
                    return true; // continue
                }

                mallInfos.push({ MallID: mallID, AlipayMallID: alipayMallID, AlipayMallName: alipayMallName, AlipayPID: AlipayPID });
            });
        }
        else {
            if (postData.MallID != "") {
                mallInfos.push({ MallID: postData.MallID, AlipayMallID: postData.AlipayMallID, AlipayMallName: postData.AlipayMallName, AlipayPID: $("#AuthPID").val() });
            }
        }
        return mallInfos;
    };

    var handleEdit = function () {
        // 初始化是否为集团业务
        isMallGroupMode = $("#IsCurMoreMallMode").val() == "true";

        $("#btnSave").click(function () {
            doEdit();
        });

        $('input[name="AppTypes"]:enabled').live("click", function () {
            // 是否存在支持多商场的业务类型，如果存在，则显示多商场编辑模式，否则单商场模式
            var newIsMoreMallMode = getIsMallGroupMode();
            // 模式是否有变更
            var isMallModeChanged = newIsMoreMallMode != isMallGroupMode;
            // 记录新模式
            isMallGroupMode = newIsMoreMallMode;

            // 设置mall列表可见性
            showMallsTable(isMallGroupMode);

            // 设置AppType可用性：
            showAppTypes(isMallGroupMode);

            if (isMallModeChanged) {
                // 清空one-mall信息
                $("#MallID").val("").trigger("change");
                $("#AlipayMallID").val("");
                $("#AlipayMallName").val("");

                // 清空more-mall列表，并添加两行空行
                $("#tableMallinfos tbody tr").empty();
                addMallInfo();
                addMallInfo();
            }
        });

    };

    var getIsMallGroupMode = function () {
        return $(".apptype-moremall:checked").length > 0;
    };

    var showMallsTable = function (isMallGroupMode) {
        // 设置mall列表表头可见性
        if (needAlipayPID()) {
            $(".th-alipay-pid").show();
        } else {
            $(".th-alipay-pid").hide();
        }

        // 设置mall列表可见性
        if (isMallGroupMode) {
            $(".mode-more-mall").show();
            $(".mode-sigle-mall").hide();
        }
        else {
            $(".mode-sigle-mall").show();
            $(".mode-more-mall").hide();
        }
    }

    /**
     * 显示或隐藏appType控件列表
     * 1. 当前应用未选中任何业务时，则所有业务都是可用的；
     * 2. 当前为集团业务（目前为集团会员卡和集团商圈聚合券）时，当前业务为可用状态，其他业务（单一应用和多应用）为不可用状态；
     * 3. 当前为单商场业务时，集团业务为不可用状态。
     */
    var showAppTypes = function (isMallGroupMode) {
        var allAppTypeEnabled = $('input[name="AppTypes"]:checked').length == 0;
        if (allAppTypeEnabled) {
            $(".apptype-moremall").attr("disabled", false);
            $(".apptype-moremall").closest(".checker").removeClass("disabled");
            $(".apptype-onemall").attr("disabled", false);
            $(".apptype-onemall").closest(".checker").removeClass("disabled");
        }
        else if (isMallGroupMode) {
            $(".apptype-moremall").not('input[name="AppTypes"]:checked').attr("disabled", true);
            $(".apptype-moremall").not('input[name="AppTypes"]:checked').closest(".checker").addClass("disabled");
            $(".apptype-onemall").attr("disabled", true);
            $(".apptype-onemall").closest(".checker").addClass("disabled");
        }
        else {
            $(".apptype-moremall").attr("disabled", true);
            $(".apptype-moremall").closest(".checker").addClass("disabled");
            $(".apptype-onemall").attr("disabled", false);
            $(".apptype-onemall").closest(".checker").removeClass("disabled");
        }
    }

    var addMallInfo = function () {
        var rowHtml = getMallInfoNewRowHtmlTemplate(needAlipayPID());
        $("#tableMallinfos tbody").append(rowHtml);
        $("#tableMallinfos tbody tr:last .select2me").select2();
    };

    var delMallInfo = function (target) {
        $(target).closest('tr').remove();
    };

    var needAlipayPID = function () {
        var strAppType = $("#cbAppTypes input:checkbox:checked").val();
        return needAlipayPIDAppTypes.includes(strAppType);
    }

    var getMallInfoNewRowHtmlTemplate = function (needAlipayPID) {
        var mallIDHtml = '<td><select name="MallID2" class="form-control select2me">' + $("#MallID").html().replace('selected', '') + '</select></td>';
        var alipayMallIDHtml = '<td><input name="AlipayMallID2" type="text" placeholder="" class="form-control"></td>';
        var alipayMallNameHtml = '<td><input name="AlipayMallName2" type="text" placeholder="" class="form-control"></td>';
        if (needAlipayPID) {
            var alipayPIDHtml = '<td><input name="AlipayPID2" type="text" placeholder="" class="form-control"></td>';
        }
        var delTDHtml = '<td><a href="javascript:void(0);" class="btn btn-sm btn-del" onclick="Edit.delMallInfo(this);"><i class="icon-trash"></i>删除</a></td>';
        return '<tr>' + mallIDHtml + alipayMallIDHtml + alipayMallNameHtml + alipayPIDHtml + delTDHtml + '</tr>';
    }

    return {
        init: function () {
            handleEdit();
        },
        addMallInfo: addMallInfo,
        delMallInfo: delMallInfo,
    }
}();