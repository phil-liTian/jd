var Edit = {

    //判断是新增还是删除
    IsEdit: !!Tools.GetParam("AppId"),
    //【本次投放量】控件名称
    txt_StoreCount: "txt_StoreCount_",

    PutInfoList: [],
    batchDeleting: false,
    //券tr名称
    trIdName: "tr_CouponRule_",
    //【本次投放量】控件名称
    txt_StoreCount: "txt_StoreCount_",
    //【开启每人无限领取】控件名称
    ddl_IsEPMaxGetInfinite: "ddl_IsEPMaxGetInfinite_",
    //【每人最多领取量】控件名称
    txt_EPMaxGet: "txt_EPMaxGet_",
    //【开启每日无限领取】控件名称
    txt_EDMaxGet: "EDMaxGet_",
    //【每日最多领取数量】控件名称
    ddl_IsEDMaxGetInfinite: "ddl_IsEDMaxGetInfinite_",

    //初始化
    init: function () {
        Edit.initUpdate();
        Edit.PutInInfoList.forEach(function (coupon, index) {
            ruleIdCheckedArray.push(coupon.CVRID);
        });
        //【选择券】按钮点击事件绑定
        $("#btn_CouponList").click(function () {
            Edit.ShowSelectCouponModal();
        });

        //【保存按钮】事件绑定
        $("#btn_Save").click(function () {
            Edit.Update();
        });

        //【选券页面保存按钮】点击事件绑定
        $("#btn_Modal_SelectCoupon").click(function () {
            Edit.SaveSelectCouponToPage();
        });

        $("#chk_CouponAll").click(function () {
            var checked = $(this).prop("checked");
            $("#tbody_CouponList .chk-coupon-row:not(:disabled)").prop("checked", checked);
            Edit.refreshBatchDeleteState();
        });
        $("#tbody_CouponList").on("change", ".chk-coupon-row", function () {
            Edit.refreshBatchDeleteState();
        });
        $("#btn_ClearSelected").click(function () {
            $("#tbody_CouponList .chk-coupon-row").prop("checked", false);
            Edit.refreshBatchDeleteState();
        });
        $("#btn_BatchDelete").click(function () {
            Edit.OpenBatchDeleteConfirm();
        });
        $("#btn_BatchDeleteOk").click(function () {
            Edit.ConfirmBatchDelete();
        });
        $("#div_BatchDeleteConfirm").on("hide.bs.modal", function (e) {
            if (Edit.batchDeleting) {
                e.preventDefault();
            }
        });
        $("#div_BatchDeleteConfirm").on("shown.bs.modal", function () {
            $("#btn_BatchDeleteCancel").focus();
        });
        Edit.refreshBatchDeleteState();
    },
    //初始化修改数据
    initUpdate: function () {
        //加载券数据
        $(Edit.PutInInfoList).each(function (index, item) {
            if (index == 0) {
                $("#tbody_CouponList").html("");
            }
            var html = $($("#template_CouponRuleInfo").text()).clone();
            html.attr("id", Edit.trIdName + item.PICMID);
            Edit.bindCouponCheckbox(html, item.PICMID, item.CVRID, item.CouponName, item.CouponRuleNo, Edit.trIdName + item.PICMID);
            html.find('td:eq(1)').html(item.CouponTypeName);//设置券类型名称
            html.find('td:eq(2)').html(item.CouponRuleNo);//设置券规则编号
            html.find('td:eq(3)').html(item.CouponName);
            html.find('td:eq(4)').html(item.StoreCount);
            html.find('td:eq(5)').html(item.StoreOverCount);
            var html_StoreCount = $($("#template_CouponStoreCount").text()).clone();
            html_StoreCount.find("span:eq(0)").attr("id", Edit.txt_StoreCount + item.PICMID);
            html_StoreCount.find("span:eq(0)").html(item.PutInStoreCount);
            html_StoreCount.click(function (e) {
                Edit.ShowUpdateStoreCount(item.PICMID, item.CVRID, item.CouponName, item.CouponRuleNo, item.StoreCount, item.StoreOverCount, item.PutInStoreOverCount);
                //设置提交时库存
                //item.StoreCount = 0;
            });
            Edit.LocalUpdateCouponPntInInfo(6, 0, item.CVRID);
            //设置【投放库存】控件名称与其绑定事件
            html.find('td:eq(6)').html(html_StoreCount);
            //设置【投放可用库存】
            html.find('td:eq(7)').html(item.PutInStoreOverCount);
            //设置【开启每人无限领取】控件名称与其绑定事件
            html.find('td:eq(8) select:eq(0)').attr("id", Edit.ddl_IsEPMaxGetInfinite + item.PICMID);
            html.find('td:eq(8) select:eq(0)').val(item.IsEPMaxGetInfinite ? 1 : 0);
            html.find('td:eq(8) select:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(3, value, item.CVRID);
            });
            //设置【每人最多领取量】控件名称与其绑定事件
            html.find('td:eq(9) input:eq(0)').attr("id", Edit.txt_EPMaxGet + item.PICMID);
            html.find('td:eq(9) input:eq(0)').val(item.EPMaxGet);
            html.find('td:eq(9) input:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(2, value, item.CVRID);
            });
            //设置【开启每日无限领取】控件名称与其绑定事件
            html.find('td:eq(10) select:eq(0)').attr("id", Edit.ddl_IsEDMaxGetInfinite + item.PICMID);
            html.find('td:eq(10) select:eq(0)').val(item.IsEDMaxGetInfinite ? 1 : 0);
            html.find('td:eq(10) select:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(5, value, item.CVRID);
            });
            //设置【每日最多领取数量】控件名称与其绑定事件
            html.find('td:eq(11) input:eq(0)').attr("id", Edit.txt_EDMaxGet + item.PICMID);
            html.find('td:eq(11) input:eq(0)').val(item.EDMaxGet);
            html.find('td:eq(11) input:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(4, value, item.CVRID);
            });
            html.find('td:eq(12)').html(item.EDMaxGetOverplus);
            if (item.IsEDMaxGetInfinite) {
                html.find('td:eq(12)').html("--");
            }
            //删除
            html.find('td:eq(13) a:eq(0)').click(function () {
                var param = {};
                param.trID = Edit.trIdName + item.PICMID;
                param.cvrID = item.CVRID;
                param.picmID = item.PICMID;
                ShowDeleteConfirm("你确定要删除此条投放吗？删除后立即生效，无需点击【保存】。", Edit.DeleteCouponRule, param);
            });
            $("#tbody_CouponList").append(html);
        });
    },
    /**
    * 修改本地券规则投放信息
    * @param type 修改类型 1:投放库存(新增页面专用) 2:每人最多领取数量 3:是否开启每人无限领取 4:每日最多领取数量 5:是否开启每日无限领取 6: 投放库存(修改页面专用)
    * @param value 修改内容
    * @param CVRID 券规则ID
    */
    LocalUpdateCouponPntInInfo: function (type, value, cvrID) {
        var PutInInfoList = Edit.PutInInfoList;
        //$(Edit.PutInInfoList).each(function (index, item) {
        $(PutInInfoList).each(function (index, item) {
            if (item.CVRID == cvrID) {
                Edit.PutInInfoList.splice($.inArray(item, Edit.PutInInfoList), 1);
                switch (type) {
                    case 1:
                        item.PutInStoreCount = parseInt(value);
                        break;
                    case 2:
                        item.EPMaxGet = parseInt(value);
                        break;
                    case 3:
                        item.IsEPMaxGetInfinite = Boolean(parseInt(value));
                        break;
                    case 4:
                        item.EDMaxGet = parseInt(value);
                        break;
                    case 5:
                        item.IsEDMaxGetInfinite = Boolean(parseInt(value));
                        break;
                    case 6:
                        item.PutInStoreCount = item.PutInStoreCount + parseInt(value);
                        //item.StoreCount = parseInt(value);
                        item.OperationCount = parseInt(value);
                        break;
                }
                //PutInInfoList.push(item);
                Edit.PutInInfoList.push(item);
            }
        });
        //if (PutInInfoList.length > 0) {
        //    Edit.PutInInfoList.push(PutInInfoList);
        //}
        //Edit.PutInInfoList= PutInInfoList;
    },
    /**
     * 打开更新库存的弹出框
     * @param PICMID 投放ID
     * @param CVRID 券规则ID
     * @param CouponName 券名称
     * @param CouponRuleNo 券规则编号
     * @param StoreCount 库存总数
     * @param StoreOverCount 剩余库存
     */
    ShowUpdateStoreCount: function (PICMID, CVRID, CouponName, CouponRuleNo, StoreCount, StoreOverCount, PutInStoreOverCount) {
        $("#txt_UpdateStoreCount").val("");
        $("#td_RuleNo").html(CouponRuleNo);
        $("#td_Name").html(CouponName);
        $("#td_StoreCount").html(StoreCount);
        $("#td_StoreOverGount").html(StoreOverCount);
        $("#td_PutInStoreOverGount").html(PutInStoreOverCount);
        $("#btn_UpdateStoreCount").unbind().click(function () {
            Edit.UpdateStoreCount(PICMID, CVRID);
        });
        $("#div_UpdateStoreCount").modal('show');
    },
    //打开选择券的弹层
    ShowSelectCouponModal: function () {
        if ($("#ddl_Mall").val() == "") {
            ShowError("请先选择商场！");
            return;
        }
        //加载数据加载中图标
        var pageContent = $('#div_CouponList');
        App.blockUI(pageContent, false);

        ruleIdCheckedArray = [];
        Edit.PutInInfoList.forEach(function (coupon, index) {
            ruleIdCheckedArray.push(coupon.CVRID);
        });

        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.Site_Coupon + "CVRuleTemp/SelCVRule/ListMultiple?mallid=" + Tools.GetParam("mallID") + "&platformsToShow=1,5,9",
            success: function (res) {
                $("#div_Modal_CouponList").html(res);
                App.unblockUI(pageContent);

                $('#div_Modal_SelectCoupon').modal('show');
            },
            error: function (res) {
                ShowError("加载数据失败!");
                App.unblockUI(pageContent);
            }
        });
    },
    //保存已经选择的券到页面
    SaveSelectCouponToPage: function () {
        //获取已经选择的券规则数据
        var CouponRuleInfo = [];
        var confirmCoupon = confirmOn();
        if (confirmCoupon == "") {
            return;
        }
        var PutInInfoListID = [];
        Edit.PutInInfoList.forEach(function (coupon, index) {
            PutInInfoListID[index] = coupon.CVRID;
        });

        //选择券的检查
        var ischeckok = true;
        for (var index = 0; index < confirmCoupon.length; index++) {
            var coupon = confirmCoupon[index];
            if (PutInInfoListID && PutInInfoListID.length == 0 || PutInInfoListID.indexOf(coupon.ID) == -1) {
                if (coupon.StoreOverCount < 1) {
                    var msg = "您选择的券【{0}】，可用库存不足，请选择可用库存大于或等于【1】的券";
                    ShowError(msg.format(coupon.Name));
                    ischeckok = false;
                    break;
                } else {
                    CouponRuleInfo.push(coupon);
                }
            }
        }
        if (!ischeckok) {
            return;
        }

        CouponRuleInfo.forEach(function (coupon) {
            Edit.AddCouponPICMID++;
            Edit.SetCouponRule(coupon);
            //把已经选择的券加入已选择集合
            var CouponRule = {};
            CouponRule.PICMID = 0;
            CouponRule.CVRID = coupon.ID;//券规则ID
            CouponRule.CouponName = coupon.Name;//券名称
            CouponRule.CouponRuleNo = coupon.RuleNo;//券规则编号
            CouponRule.CouponType = coupon.Type;//卡券类型
            CouponRule.PutInStoreCount = 0;//投放库存
            CouponRule.EPMaxGet = 0;//每人最多领取数量
            CouponRule.IsEPMaxGetInfinite = true;//是否开启每人无限领取
            CouponRule.EDMaxGet = 0;//每日最多领取数量
            CouponRule.IsEDMaxGetInfinite = true;//是否开启每日无限领取
            Edit.PutInInfoList.push(CouponRule);
        });
        Edit.AddCouponPICMID++;

        $('#div_Modal_SelectCoupon').modal('hide');
        Edit.refreshBatchDeleteState();
    },

    //渲染券规则到本地页面
    SetCouponRule: function (CouponRuleInfo) {
        var html = $($("#template_CouponRuleInfo").text()).clone();
        html.attr("id", Edit.trIdName + CouponRuleInfo.ID);
        Edit.bindCouponCheckbox(html, 0, CouponRuleInfo.ID, CouponRuleInfo.Name, CouponRuleInfo.RuleNo, Edit.trIdName + CouponRuleInfo.ID);
        html.find('td:eq(1)').html(CouponRuleInfo.TypeName);
        html.find('td:eq(2)').html(CouponRuleInfo.RuleNo);
        html.find('td:eq(3)').html(CouponRuleInfo.Name);
        html.find('td:eq(4)').html(CouponRuleInfo.StoreCount);
        html.find('td:eq(5)').html(CouponRuleInfo.StoreOverCount);
        //设置【本次投放量】控件名称与其绑定事件
        html.find('td:eq(6) input:eq(0)').attr("id", Edit.txt_StoreCount + Edit.AddCouponPICMID);
        html.find('td:eq(6) input:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(1, value, CouponRuleInfo.ID);
        });
        //设置【开启每人无限领取】控件名称与其绑定事件
        html.find('td:eq(8) select:eq(0)').attr("id", Edit.ddl_IsEPMaxGetInfinite + Edit.AddCouponPICMID);
        html.find('td:eq(8) select:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(3, value, CouponRuleInfo.ID);
        });
        //设置【每人最多领取量】控件名称与其绑定事件
        html.find('td:eq(9) input:eq(0)').attr("id", Edit.txt_EPMaxGet + Edit.AddCouponPICMID);
        html.find('td:eq(9) input:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(2, value, CouponRuleInfo.ID);
        });
        //设置【开启每日无限领取】控件名称与其绑定事件
        html.find('td:eq(10) select:eq(0)').attr("id", Edit.ddl_IsEDMaxGetInfinite + Edit.AddCouponPICMID);
        html.find('td:eq(10) select:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(5, value, CouponRuleInfo.ID);
        });
        //设置【每日最多领取数量】控件名称与其绑定事件
        html.find('td:eq(11) input:eq(0)').attr("id", Edit.txt_EDMaxGet + Edit.AddCouponPICMID);
        html.find('td:eq(11) input:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(4, value, CouponRuleInfo.ID);
        });
        html.find('td:eq(12)').html(CouponRuleInfo.EDMaxGetOverplus);
        //删除
        html.find('td:eq(13) a:eq(0)').click(function () {
            var param = {};
            param.trID = Edit.trIdName + CouponRuleInfo.ID;
            param.cvrID = CouponRuleInfo.ID;
            param.picmID = 0;
            ShowDeleteConfirm("你确定要删除此条投放吗？删除后立即生效，无需点击【保存】。", Edit.DeleteCouponRule, param);
        });

        //判断是否需要清空已经选择的券列表
        if (Edit.PutInInfoList.length == 0) {
            $("#tbody_CouponList").html("");
            Edit.PutInInfoList = [];
        }

        $("#tbody_CouponList").append(html);
    },

    //修改
    Update: function () {
        //检查提交数据的正确性
        if (Edit.CheckPostData()) {
            return;
        }
        $("#btn_Save").css({ 'background-color': 'gray' }).attr("disabled", true);
        var pageContent = $('#form_WebApp');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: Edit.ExtractPostData(),
            url: "/API/ThirdPartyPutIn/UpdateAppPutIn/",
            success: function (res) {
                //ShowError(res.Message);
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    ShowError("保存成功");//这边的保存触发的时间要修改
                    setTimeout(function () {
                        //window.location.href = Menu.siteUrl + "/ThirdPartyPutIn/Index?mallID=" + Tools.GetParam("mallID") + "&__its=1&groupID=1";
                        location.reload();
                    }, 1000);
                } else if (res.Code == 2) {
                    ShowError("参数异常");
                    $("#btn_Save").css({ 'background-color': '#428bca' }).attr("disabled", false); 
                }
                else {
                    ShowError(res.Message);
                    $("#btn_Save").css({ 'background-color': '#428bca' }).attr("disabled", false); 
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                $("#btn_Save").css({ 'background-color': '#428bca' }).attr("disabled", false); 
            }
        });
    },
    //检查提交数据的正确性
    CheckPostData: function () {

        //判断是否需要验证券的相关参数
        if (Edit.PutInInfoList.length == 0) {
            ShowError("请选择投放券");
            return true;
        }
        var isOver = false;
        //遍历集合，检查数据的正确性
        $(Edit.PutInInfoList).each(function (index, item) {
            if (item.PutInStoreCount == 0) {
                isOver = true;
                var msg = "请输入{0}券的【投放库存】！";
                ShowError(msg.format(item.CouponName));
                return;
            }
            if (item.IsEPMaxGetInfinite == false && item.EPMaxGet < 1) {
                isOver = true;
                var msg = "请输入{0}券的【每人最多领取数量】！";
                ShowError(msg.format(item.CouponName));
                return;
            }
            if (item.IsEPMaxGetInfinite == true) {
                item.EPMaxGet = 0;
            }

            if (item.IsEDMaxGetInfinite == false && item.EDMaxGet < 1) {
                isOver = true;
                var msg = "请输入{0}券的【每日最多领取数量】！";
                ShowError(msg.format(item.CouponName));
                return;
            }
            if (item.IsEDMaxGetInfinite == true) {
                item.EDMaxGet = 0;
            }
        });

        if (isOver) {
            return true;
        }

        return false;
    },

    //整理提交数据
    ExtractPostData: function () {
        var PostData = {};
        PostData.APPID = Tools.GetParam("APPID");
        PostData.PutInfoList = Edit.PutInInfoList;
        PostData.DevID = Tools.GetParam("DevId");
        PostData.MallID = Tools.GetParam("MallID");
        return PostData;
    },
    /**
   * 更新库存
   * @param PICMID 投放ID
   * @param CVRID 券规则ID
   */
    UpdateStoreCount: function (PICMID, CVRID) {
        if ($("#txt_UpdateStoreCount").val().getBytesLength() == 0) {
            if ($("#inlineRadio3").is(":checked")) {
                ShowError('请输入需要增加的库存数量');
                return true;
            }
            else {
                ShowError('请输入需要减少的库存数量');
                return true;
            }
        }
        if (!Tools.isPositiveNum($("#txt_UpdateStoreCount").val())) {
            ShowError('库存的数量必须为正整数');
            return true;
        }

        //增加投放库存的时候，需要和当前券规则的可用库存比较
        if ($("#inlineRadio3").is(":checked")) {
            if (Number($("#txt_UpdateStoreCount").val()) > Number($("#td_StoreOverGount").html())) {
                ShowError('可用库存不足');
                return true;
            }
        }

        //减少投放库存的时候，需要和当前投放的可用库存进行比较
        if ($("#inlineRadio4").is(":checked")) {
            if (Number($("#txt_UpdateStoreCount").val()) > Number($("#td_PutInStoreOverGount").html())) {
                ShowError('已投放的可用库存不足');
                return true;
            }
        }

        var StoreCount = 0;
        if ($("#inlineRadio3").is(":checked")) {
            StoreCount = parseInt($("#txt_UpdateStoreCount").val().trim());
        }
        else {
            StoreCount = parseInt('-' + $("#txt_UpdateStoreCount").val().trim());
        }
        $("#" + Edit.txt_StoreCount + PICMID).html(Number($("#" + Edit.txt_StoreCount + PICMID).html()) + StoreCount);
        Edit.LocalUpdateCouponPntInInfo(6, StoreCount, CVRID);
        $("#div_UpdateStoreCount").modal('hide');
    },
    //删除券规则
    DeleteCouponRule: function (param) {
        //加载等待
        var pageContent = $('#div_UserInfo');
        App.blockUI(pageContent, false);
        HideDeleteConfirm();
        if (param.picmID > 0) {
            //服务器删除已选择的券规则
            Edit.ServerDeleteCouponRule(param.trID, param.cvrID, param.picmID);
        } else {
            //本地删除已选择的券规则
            Edit.LocalDeleteCouponRule(param.trID, param.cvrID);
            App.unblockUI(pageContent);
            ShowError("删除成功，已删除 1 张投放券");
        }
    },
    //服务器删除已选择的券规则
    ServerDeleteCouponRule: function (trID, cvrID, picmID) {
        var postData = {};
        postData.MallID = Tools.GetParam("MallID");
        postData.DevID = Tools.GetParam("DevId");
        postData.PICMID = picmID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/ThirdPartyPutIn/DeleteCouponRulePutIn/",
            success: function (res) {
                if (res.Code == 1) {
                    Edit.LocalDeleteCouponRule(trID, cvrID);
                    App.unblockUI($('#div_UserInfo'));
                    ShowError("删除成功，已删除 1 张投放券");
                } else {
                    App.unblockUI($('#div_UserInfo'));
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI($('#div_UserInfo'));
                ShowError("删除失败，请稍后重试");
            }
        });
    },
    //删除本地已选择的券规则
    LocalDeleteCouponRule: function (trID, cvrID) {
        $("#" + trID).remove();
        var PutInInfoList = [];
        $(Edit.PutInInfoList).each(function (index, item) {
            if (item.CVRID != cvrID) {
                PutInInfoList.push(item);
            }
        });
        Edit.PutInInfoList = PutInInfoList;
        Edit.afterCouponRowsChanged();
    },
    bindCouponCheckbox: function (html, picmID, cvrID, name, ruleNo, trID) {
        var checkbox = html.find(".chk-coupon-row");
        checkbox.attr("data-picmid", picmID);
        checkbox.attr("data-cvrid", cvrID);
        checkbox.attr("data-name", name || "");
        checkbox.attr("data-ruleno", ruleNo || "");
        checkbox.attr("data-trid", trID);
    },
    getSelectedCoupons: function () {
        var items = [];
        $("#tbody_CouponList .chk-coupon-row:checked").each(function () {
            var box = $(this);
            items.push({
                picmID: parseInt(box.attr("data-picmid"), 10) || 0,
                cvrID: box.attr("data-cvrid"),
                name: box.attr("data-name") || "",
                ruleNo: box.attr("data-ruleno") || "",
                trID: box.attr("data-trid")
            });
        });
        return items;
    },
    refreshBatchDeleteState: function () {
        var enabled = $("#tbody_CouponList .chk-coupon-row:not(:disabled)");
        var checked = enabled.filter(":checked");
        var selectedCount = checked.length;
        var enabledCount = enabled.length;
        var selectAll = $("#chk_CouponAll");
        if (enabledCount === 0) {
            selectAll.prop("checked", false).prop("indeterminate", false).prop("disabled", true);
        } else {
            selectAll.prop("disabled", false);
            selectAll.prop("checked", selectedCount > 0 && selectedCount === enabledCount);
            selectAll.prop("indeterminate", selectedCount > 0 && selectedCount < enabledCount);
        }
        if (selectedCount > 0) {
            $("#btn_BatchDelete").prop("disabled", false).text("批量删除（" + selectedCount + "）");
            $("#txt_SelectedCount").text(selectedCount);
            $("#span_SelectedCount,#btn_ClearSelected").show();
        } else {
            $("#btn_BatchDelete").prop("disabled", true).text("批量删除");
            $("#span_SelectedCount,#btn_ClearSelected").hide();
        }
    },
    afterCouponRowsChanged: function () {
        if ($("#tbody_CouponList .chk-coupon-row").length === 0) {
            $("#tbody_CouponList").html('<tr><td colspan="14" style="text-align:center;">请选择券</td></tr>');
        }
        Edit.refreshBatchDeleteState();
    },
    escapeHtml: function (value) {
        return $("<div>").text(value == null ? "" : value).html();
    },
    OpenBatchDeleteConfirm: function () {
        if (Edit.batchDeleting || $("#btn_BatchDelete").prop("disabled")) {
            return;
        }
        var items = Edit.getSelectedCoupons();
        if (items.length === 0) {
            return;
        }
        var preview = "";
        var showCount = Math.min(items.length, 5);
        for (var i = 0; i < showCount; i++) {
            preview += "<div>" + Edit.escapeHtml(items[i].name) + "（" + Edit.escapeHtml(items[i].ruleNo) + "）</div>";
        }
        if (items.length > 5) {
            preview += "<div>等 " + items.length + " 张投放券</div>";
        }
        $("#txt_BatchDeleteCount").text(items.length);
        $("#div_BatchDeletePreview").html(preview);
        $("#btn_BatchDeleteOk").text("确认删除").prop("disabled", false);
        $("#btn_BatchDeleteCancel,#btn_BatchDeleteClose").prop("disabled", false).show();
        $("#div_BatchDeleteConfirm").modal("show");
    },
    finishBatchDeleteUi: function () {
        Edit.batchDeleting = false;
        $("#btn_BatchDeleteOk").text("确认删除").prop("disabled", false);
        $("#btn_BatchDeleteCancel,#btn_BatchDeleteClose").prop("disabled", false).show();
        $("#btn_Save").prop("disabled", false);
        Edit.refreshBatchDeleteState();
    },
    ConfirmBatchDelete: function () {
        if (Edit.batchDeleting) {
            return;
        }
        var items = Edit.getSelectedCoupons();
        if (items.length === 0) {
            return;
        }
        var serverItems = [];
        var localItems = [];
        $(items).each(function (index, item) {
            if (item.picmID > 0) {
                serverItems.push(item);
            } else {
                localItems.push(item);
            }
        });
        var removeSelected = function (deletedCount) {
            $(items).each(function (index, item) {
                Edit.LocalDeleteCouponRule(item.trID, item.cvrID);
            });
            Edit.batchDeleting = false;
            $("#div_BatchDeleteConfirm").modal("hide");
            Edit.finishBatchDeleteUi();
            ShowError("删除成功，已删除 " + deletedCount + " 张投放券");
        };
        if (serverItems.length === 0) {
            removeSelected(localItems.length);
            return;
        }
        Edit.batchDeleting = true;
        $("#btn_BatchDeleteOk").text("删除中…").prop("disabled", true);
        $("#btn_BatchDeleteCancel,#btn_BatchDeleteClose").prop("disabled", true);
        $("#btn_BatchDelete,#btn_Save").prop("disabled", true);
        var unknownResult = false;
        var picmIds = [];
        $(serverItems).each(function (index, item) {
            picmIds.push(item.picmID);
        });
        $.ajax({
            type: "Post",
            traditional: true,
            timeout: 30000,
            data: {
                MallID: Tools.GetParam("MallID"),
                DevID: Tools.GetParam("DevId"),
                APPID: Tools.GetParam("APPID"),
                PICMIDList: picmIds
            },
            url: "/API/ThirdPartyPutIn/BatchDeleteCouponRulePutIn/",
            success: function (res) {
                if (res.Code == 1) {
                    var serverCount = res.Data && typeof res.Data.DeletedCount === "number" ? res.Data.DeletedCount : serverItems.length;
                    removeSelected(serverCount + localItems.length);
                } else {
                    ShowError(res.Message || "删除失败，本次批量删除未生效，请处理后重试");
                }
            },
            error: function (xhr, textStatus) {
                if (textStatus === "timeout") {
                    unknownResult = true;
                    ShowError("删除结果未知，正在刷新页面确认");
                    setTimeout(function () {
                        window.location.reload();
                    }, 800);
                } else {
                    ShowError("删除失败，本次批量删除未生效，请处理后重试");
                }
            },
            complete: function () {
                if (!unknownResult && Edit.batchDeleting) {
                    Edit.finishBatchDeleteUi();
                }
            }
        });
    },
};