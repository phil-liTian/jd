/// <reference path="../../plugins/jquery-2.2.4.min.js" />
/// <reference path="../app.js" />
/// <reference path="../_Layout.js" />
/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../DataDict.js" />

var Edit = {
    //卡券系统后台站点地址
    Site_Coupon: "",
    //已选择的券规则集合[最后提交用]
    PutInInfoList: [],
    //商场集合
    MallList: [],
    //集团集合
    MallGroupList: [],
    //初始修改数据
    initUpdateData: {},
    //是否为修改页面
    IsUpdate: false,
    //券tr名称
    trIdName: "tr_CouponRule_",
    //【本次投放量】控件名称
    txt_StoreCount: "txt_StoreCount_",
    //【开启每人无限领取】控件名称
    ddl_IsEPMaxGetInfinite: "ddl_IsEPMaxGetInfinite_",
    //【每人最多领取量】控件名称
    txt_EPMaxGet: "txt_EPMaxGet_",
    //【每日最多领取数量】控件名称
    ddl_IsEDMaxGetInfinite: "ddl_IsEDMaxGetInfinite_",
    //【开启每日无限领取】控件名称
    txt_EDMaxGet: "EDMaxGet_",
    //初始化
    init: function () {
        //初始化【日期控件】
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });
        //【选择券】按钮点击事件绑定
        $("#btn_CouponList").click(function () {
            Edit.ShowSelectCouponModal();
        });
        //【选券页面保存按钮】点击事件绑定
        $("#btn_Modal_SelectCoupon").click(function () {
            Edit.SaveSelectCouponToPage();
        });
        //【是否永久有效按钮】事件绑定
        $("#div_IsPerpetual").on('switch-change', function (e, data) {
            var $el = $(data.el), value = data.value;
            if (value) {
                $("#txt_BeginTime").val("");
                $("#txt_EndTime").val("");
                $("#div_yxq").hide();
            } else {
                $("#div_yxq").show();
            }
        });
        //【保存按钮】事件绑定
        $("#btn_Save").click(function () {
            if (Edit.IsUpdate) {
                Edit.Update();
            } else {
                Edit.Add();
            }
        });
        if (!Edit.IsUpdate) {
            //【所属商场】值修改事件绑定
            $("#ddl_Mall").on("change", function (e) {
                //alert(JSON.stringify({ val: e.val, added: e.added, removed: e.removed }));
                $("#tbody_CouponList").html("<tr><td colspan=\"14\" style=\"text-align:center;\">请选择券</td></tr>");
                Edit.PutInInfoList = [];
            });
        } else {
            //初始化修改数据
            Edit.initUpdate();
        }

        tips = MpTools.getUploadPhotoTips(1, 100, 100, 1);
        $("#spanTips_Logo").html(tips);
        Edit.HandleUploadify();
        $('#btnRemoveLogo').click(function () {
            $("#imgLogo").attr("src", $("#imgLogo").attr("defaultSrc"));
            $("#Logo").val('');
        });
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
            url: Edit.Site_Coupon + "CVRuleTemp/SelCVRule/ListMultiple?mallid=" + $("#ddl_Mall").val() + "&platformsToShow=1,5,9",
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
    //新增券投放ID最大值存储字段
    AddCouponPICMID: 0,
    //保存已经选择的券到页面
    SaveSelectCouponToPage: function () {
        Edit.trIdName = "tr_CouponRule_" + "ls_";
        //【本次投放量】控件名称
        Edit.txt_StoreCount = "txt_StoreCount_" + "ls_";
        //【开启每人无限领取】控件名称
        Edit.ddl_IsEPMaxGetInfinite = "ddl_IsEPMaxGetInfinite_" + "ls_"
        //【每人最多领取量】控件名称
        Edit.txt_EPMaxGet = "txt_EPMaxGet_" + "ls_"
        //【每日最多领取数量】控件名称
        Edit.ddl_IsEDMaxGetInfinite = "ddl_IsEDMaxGetInfinite_" + "ls_"
        //【开启每日无限领取】控件名称
        Edit.txt_EDMaxGet = "EDMaxGet_" + "ls_"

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

        $('#div_Modal_SelectCoupon').modal('hide');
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
            ShowError("删除成功");
        }
    },

    //渲染券规则到本地页面
    SetCouponRule: function (coupon) {
        var html = $($("#template_CouponRuleInfo").text()).clone();
        html.attr("id", Edit.trIdName + coupon.ID);
        html.find('td:eq(0)').html(coupon.TypeName);
        html.find('td:eq(1)').html(coupon.RuleNo);
        html.find('td:eq(2)').html(coupon.Name);
        html.find('td:eq(3)').html(coupon.StoreCount);
        html.find('td:eq(4)').html(coupon.StoreOverCount);
        //设置【本次投放量】控件名称与其绑定事件
        html.find('td:eq(5) input:eq(0)').attr("id", Edit.txt_StoreCount + Edit.AddCouponPICMID);
        html.find('td:eq(5) input:eq(0)').bind("input propertychange", function (e) {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(1, value, coupon.ID);
        });
        //设置【开启每人无限领取】控件名称与其绑定事件
        html.find('td:eq(7) select:eq(0)').attr("id", Edit.ddl_IsEPMaxGetInfinite + Edit.AddCouponPICMID);
        html.find('td:eq(7) select:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(3, value, coupon.ID);
        });

        //设置【每人最多领取量】控件名称与其绑定事件
        html.find('td:eq(8) input:eq(0)').attr("id", Edit.txt_EPMaxGet + Edit.AddCouponPICMID);
        html.find('td:eq(8) input:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(2, value, coupon.ID);
        });
        //设置【开启每日无限领取】控件名称与其绑定事件
        html.find('td:eq(9) select:eq(0)').attr("id", Edit.ddl_IsEDMaxGetInfinite + Edit.AddCouponPICMID);
        html.find('td:eq(9) select:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(5, value, coupon.ID);
        });
        //设置【每日最多领取数量】控件名称与其绑定事件
        html.find('td:eq(10) input:eq(0)').attr("id", Edit.txt_EDMaxGet + Edit.AddCouponPICMID);
        html.find('td:eq(10) input:eq(0)').bind("input propertychange", function () {
            var value = $(this).val().trim();
            Edit.LocalUpdateCouponPntInInfo(4, value, coupon.ID);
        });
        html.find('td:eq(11)').html(coupon.EDMaxGetOverplus);
        html.find('td:eq(12)').html(coupon.MallOrShopName);
        html.find('td:eq(13)').html((coupon.IsPwdForVerify ? "是" : "否"));
        //删除
        html.find('td:eq(14) a:eq(0)').click(function () {
            var param = {};
            param.trID = Edit.trIdName + coupon.ID;
            param.cvrID = coupon.ID;
            param.picmID = 0;
            ShowDeleteConfirm("你确定要删除此条投放吗", Edit.DeleteCouponRule, param);
        });

        //判断是否需要清空已经选择的券列表
        if (Edit.PutInInfoList.length == 0) {
            $("#tbody_CouponList").html("");
            Edit.PutInInfoList = [];
        }

        $("#tbody_CouponList").append(html);
    },

    //服务器删除已选择的券规则
    ServerDeleteCouponRule: function (trID, cvrID, picmID) {
        var postData = {};
        postData.MallID = $("#ddl_Mall").val();
        postData.PICMID = picmID;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/API/App/DeleteCouponRulePutIn/",
            success: function (res) {
                if (res.Code == 1) {
                    //本地删除券规则
                    Edit.LocalDeleteCouponRule(trID, cvrID);
                    App.unblockUI($('#div_UserInfo'));
                    ShowError("删除成功");
                    window.location.reload();
                } else {
                    App.unblockUI($('#div_UserInfo'));
                    ShowError(res.Message);
                }
            },
            error: function (a, b, c) {
                App.unblockUI($('#div_UserInfo'));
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
    //检查提交数据的正确性
    CheckPostData: function () {
        var PostData = jQuery.toObj("#div_WebApp :input");
        if (PostData.Name.trim() == "") {
            ShowError("请输入【应用名称】");
            return true;
        }
        if (PostData.Desc.trim() == "") {
            ShowError("请输【入应用简介】");
            return true;
        }
        if (PostData.MallID != undefined && PostData.MallID == "") {
            ShowError("请选择【所属商场】");
            return true;
        }
        if (PostData.MallGroupID != undefined && PostData.MallGroupID == "") {
            ShowError("请选择【所属集团】");
            return true;
        }
        if (!$("#cb_IsPerpetual").is(":checked") && (PostData.BeginTime == "" || PostData.EndTime == "")) {
            ShowError("请输入【应用有效期】");
            return true;
        }

        //判断是否需要验证券的相关参数
        if (Edit.PutInInfoList.length == 0) {
            return false;
        }
        var isOver = false;
        //遍历集合，检查数据的正确性
        $(Edit.PutInInfoList).each(function (index, item) {
            if (item.PutInStoreCount == 0) {
                isOver = true;
                var msg = "请输入【{0}】券的【投放库存】！";
                ShowError(msg.format(item.CouponName));
                return false;
            }
            if (item.IsEPMaxGetInfinite == false && item.EPMaxGet < 1) {
                isOver = true;
                var msg = "请输入【{0}】券的【每人最多领取数量】！";
                ShowError(msg.format(item.CouponName));
                return false;
            }
            if (item.IsEPMaxGetInfinite == true) {
                item.EPMaxGet = 0;
            }

            if (item.IsEDMaxGetInfinite == false && item.EDMaxGet < 1) {
                isOver = true;
                var msg = "请输入【{0}】券的【每日最多领取数量】！";
                ShowError(msg.format(item.CouponName));
                return false;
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
    //提取提交数据
    ExtractPostData: function () {
        var PostData = jQuery.toObj("#div_WebApp :input");
        //取得商场名称
        $(Edit.MallList).each(function (index, item) {
            if (item.ID == PostData.MallID) {
                PostData.MallName = item.Name;
                return;
            }
        });
        $(Edit.MallGroupList).each(function (index, item) {
            if (item.ID == PostData.MallGroupID) {
                PostData.MallGroupName = item.Name;
                return;
            }
        });
        PostData.APPID = Tools.GetParam("APPID");
        PostData.IsPerpetual = $("#cb_IsPerpetual").is(":checked");
        PostData.DevID = parseInt(Tools.GetParam("DevID"));
        PostData.PutInfoList = Edit.PutInInfoList;
        PostData.IsBaseType = $("#sel_AppType").find("option:selected").attr("data-value");
        var mallIdList = $("#mallIDList").val();
        PostData.MallIDList = mallIdList ? mallIdList : [];
        return PostData;
    },
    //新增应用
    Add: function () {
        //检查提交数据的正确性
        if (Edit.CheckPostData()) {
            return;
        }
        var pageContent = $('#form_WebApp');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: Edit.ExtractPostData(),
            url: "/API/App/AddApp/",
            success: function (res) {
                ShowError(res.Message);
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    setTimeout(function () {
                        window.location.href = Menu.siteUrl + "App/Index?DevID=" + parseInt(Tools.GetParam("DevID"));
                    }, 2000);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //修改
    Update: function () {
        //检查提交数据的正确性
        if (Edit.CheckPostData()) {
            return;
        }

        var pageContent = $('#form_WebApp');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: Edit.ExtractPostData(),
            url: "/API/App/UpdateApp/",
            //contentType: 'application/json',
            success: function (res) {
                ShowError(res.Message);
                App.unblockUI(pageContent);
                if (res.Code == 1) {
                    setTimeout(function () {
                        window.location.href = Menu.siteUrl + "App/Index?DevID=" + parseInt(Tools.GetParam("DevID"));
                    }, 2000);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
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
            html.find('td:eq(0)').html(item.CouponTypeName);//设置券类型名称
            html.find('td:eq(1)').html(item.CouponRuleNo);//设置券规则编号
            html.find('td:eq(2)').html(item.CouponName);
            html.find('td:eq(3)').html(item.StoreCount);
            html.find('td:eq(4)').html(item.StoreOverCount);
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
            html.find('td:eq(5)').html(html_StoreCount);
            //设置【投放可用库存】
            html.find('td:eq(6)').html(item.PutInStoreOverCount);
            //设置【开启每人无限领取】控件名称与其绑定事件
            html.find('td:eq(7) select:eq(0)').attr("id", Edit.ddl_IsEPMaxGetInfinite + item.PICMID);
            html.find('td:eq(7) select:eq(0)').val(item.IsEPMaxGetInfinite ? 1 : 0);
            html.find('td:eq(7) select:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(3, value, item.CVRID);
            });
            //设置【每人最多领取量】控件名称与其绑定事件
            html.find('td:eq(8) input:eq(0)').attr("id", Edit.txt_EPMaxGet + item.PICMID);
            html.find('td:eq(8) input:eq(0)').val(item.EPMaxGet);
            html.find('td:eq(8) input:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(2, value, item.CVRID);
            });
            //设置【开启每日无限领取】控件名称与其绑定事件
            html.find('td:eq(9) select:eq(0)').attr("id", Edit.ddl_IsEDMaxGetInfinite + item.PICMID);
            html.find('td:eq(9) select:eq(0)').val(item.IsEDMaxGetInfinite ? 1 : 0);
            html.find('td:eq(9) select:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(5, value, item.CVRID);
            });
            //设置【每日最多领取数量】控件名称与其绑定事件
            html.find('td:eq(10) input:eq(0)').attr("id", Edit.txt_EDMaxGet + item.PICMID);
            html.find('td:eq(10) input:eq(0)').val(item.EDMaxGet);
            html.find('td:eq(10) input:eq(0)').bind("input propertychange", function () {
                var value = $(this).val().trim();
                Edit.LocalUpdateCouponPntInInfo(4, value, item.CVRID);
            });
            html.find('td:eq(11)').html(item.EDMaxGetOverplus);
            if (item.IsEDMaxGetInfinite) {
                html.find('td:eq(11)').html("--");
            }
            html.find('td:eq(12)').html(item.Verification);
            html.find('td:eq(13)').html(item.IsPwdForVerify);
            //删除
            html.find('td:eq(14) a:eq(0)').click(function () {
                var param = {};
                param.trID = Edit.trIdName + item.PICMID;
                param.cvrID = item.CVRID;
                param.picmID = item.PICMID;
                ShowDeleteConfirm("你确定要删除此条投放吗", Edit.DeleteCouponRule, param);
            });
            $("#tbody_CouponList").append(html);
        });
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
    /**
     * 图片上传
     */
    HandleUploadify: function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 100 || ph > 100) {
                            window.alert("请上传 100PX*100PX，大小在 1MB 以内的图片。");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Logo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    },

    HandleMallGroupSelect: function () {
        var mallGroupId = $("#ddl_MallGroup").val();
        var data = [];
        if (mallGroupId > 0)
            this.MallList.filter(x => x.GroupID == mallGroupId).forEach(function (item, index) {
                data.push({ id: item.ID, text: '[' + item.ID + ']' + item.Name });
            });
        $("#mallIDList").select2({
            placeholder: "请选择商场",
            data: data,
            multiple: true,
        });
    }
};