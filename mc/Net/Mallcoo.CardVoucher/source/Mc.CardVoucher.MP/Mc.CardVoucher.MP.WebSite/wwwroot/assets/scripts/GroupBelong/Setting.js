/// <reference path="../app.js" />
/// <reference path="../../plugins/Jquery.json.js" />
/// <reference path="../../plugins/jquery-1.12.4.min.js" />

//最终返回的商家ID（核销商户控件）
var seller_shopIdList = [];
//最终返回的核销商户对象（核销商户控件）
var seller_mallShopList = [];
//最终返回的商场ID（适用商场控件）
var seller_mallIdList = [];

var Setting = {
    //正在保存数据（true：保存中）
    IsSaveing: false,
    //集团券模板ID
    GroupRuleID: 0,
    //每页展示条数
    PageSize: 10,
    //从投放控件中选择的集团券模板信息记录
    CouponRuleInfo: null,
    //弹出适用商场类别（1：集团券模板弹出查看，2：选择商场批量加库存）
    JoinMallType: 1,
    //集团券模板显示适用商场的商场ID数组
    ShowJoinMallIDList: [],
    //批量新增库存选择的商场ID数组
    ChoseMallIDList: [],
    //每个商场新增库存分配记录
    MallStoreAddList: [],
    //初始化
    init: function () {
        //选择券按钮点击事件绑定
        $("#btn_SelectPutCoupon").click(function () {
            Setting.showSelectCouponModal();
        });
        //选券页面保存按钮点击事件绑定
        $("#btn_Modal_SelectCoupon").click(function () {
            Setting.saveSelectCouponToPage();
        });

        //点击选择要批量新增的商场集合
        Setting.choseMallClick();
        //选择商户弹窗确认按钮 点击事件
        Setting.btnConfirmSellerClick();
        //批量新增库存按钮点击事件
        Setting.storeCountBatchAddClick();
        //批量新增库存弹窗 确认按钮点击事件
        Setting.btn_USCClick();
        //弹窗-每个商城新增分配库存数 文本框值变更事件
        Setting.txt_UpdateStoreCountChange();
        //分配商场分页中的 券库存新增分配 文本框值变更事件
        Setting.txt_addStoreCountChange();

        //返回按钮点击事件
        $(document).delegate("#btn_Quit", "click", function () {
            window.location.href = '/GroupBelong/List?mgroupID=' + Menu.mgroupID + '&groupID=' + Tools.GetParam('groupID');
        });

        //提交按钮点击事件
        $(document).delegate("#btn_Save", "click", Setting.submit);

        $(document).delegate("input[data-integer='positiveInteger']", "keyup blur", Setting.positiveInteger);
    },

    //输入正整数
    positiveInteger: function () {
        var value = $(this).val();
        var reg = /^[1-9]\d*$/;
        if (!reg.test(value)) {
            $(this).val("");
            return false;
        }
        return true;
    },
    //打开选择券的弹层
    showSelectCouponModal: function () {
        //加载数据加载中图标
        var pageContent = $('#div_CouponList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl + "CVRuleTemp/SelCVRule/List?mallID=0&type=1,2,3,4,5,7&mgroupID=" + Tools.GetParam("mgroupID"),
            success: function (res) {
                $("#div_Modal_CouponList").html(res);
                App.unblockUI(pageContent);
                $("#divConfirm").css("zIndex", 999999);
                $('#div_Modal_SelectCoupon').modal('show');
            },
            error: function (res) {
                ShowError("加载数据失败!");
                App.unblockUI(pageContent);
            }
        });
    },

    //保存已经选择的券到页面
    saveSelectCouponToPage: function () {
        var trIdName = "tr_CouponRule_ls_";
        //获取已经选择的券模板数据
        var CouponRuleInfo = confirmOn();
        if (CouponRuleInfo == "") {
            return;
        }
        //判断当前的券是否已经选择过
        for (var index in Setting.PutInInfoList) {
            if (Setting.PutInInfoList[index].CVRID == CouponRuleInfo.ID) {
                ShowError("已经选择过相同的券");
                return;
            }
        }

        Setting.CouponRuleInfo = CouponRuleInfo;
        Setting.GroupRuleID = CouponRuleInfo.ID;

        var html = $($("#template_CouponRuleInfo").text()).clone();
        html.attr("id", trIdName + CouponRuleInfo.ID);
        html.find('td:eq(0)').html(CouponRuleInfo.TypeName);
        html.find('td:eq(1)').html(CouponRuleInfo.RuleNo);
        html.find('td:eq(2)').html(CouponRuleInfo.Name);
        html.find('td:eq(3)').html(CouponRuleInfo.StoreCount);
        html.find('td:eq(4)').html(CouponRuleInfo.StoreOverCount);
        //适用商场
        html.find('td:eq(5) a').click(function () {
            Setting.showJoinMall(CouponRuleInfo.JoinMallList);
        });
        //核销方
        html.find('td:eq(6)').html(CouponRuleInfo.MallOrShopName);

        if (CouponRuleInfo.Verification == 3) { //商户核销
            html.find('td:eq(7) a').show();
            //适用商户
            html.find('td:eq(7) a').click(function () {
                Setting.showJoinShop(CouponRuleInfo.JoinMallList, CouponRuleInfo.JoinShopList);
            });
        }

        $("#tbody_CouponList").html(html);

        $('#div_Modal_SelectCoupon').modal('hide');

        //重新加载下面的商场分配信息
        Setting.LoadBelongToMall();
    },
    //显示适用商场
    showJoinMall: function (joinMallList) {
        Setting.ShowJoinMallIDList = [];
        for (var i = 0; i < joinMallList.length; i++) {
            Setting.ShowJoinMallIDList.push(joinMallList[i].ID);
        }
        seller_mallIdList = Setting.ShowJoinMallIDList;

        Setting.JoinMallType = 1;
        Setting.InitSelMallList();
    },
    //显示适用商户
    showJoinShop: function (joinMallList, joinShopList) {
        seller_mallShopList = shopShow.getChoseResult(joinMallList, joinShopList);
        Setting.initSelShopList();
    },
    //初始化商场选择控件
    InitSelMallList: function () {
        $("#seller_Mall_Modal_c").html("");
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/MallShow?mgroupID=" + $("#GroupID").val(),
            success: function (res) {
                $("#seller_Mall_Content").html(res);
                App.unblockUI(pageContent);

                if (Setting.JoinMallType == 1) {
                    $("#btnConfirmSeller").hide();
                }
                $('#seller_Mall_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //初始化商户控件数据
    initSelShopList: function () {
        $("#seller_Shop_Modal_c").html("");
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/Module/ShopShow",
            success: function (res) {
                $("#seller_Shop_Content").html(res);
                App.unblockUI(pageContent);

                $("#btnShopConfirmSeller").hide();
                $('#seller_Shop_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //记录指定商场的新增分配库存数
    setStoreCountAdd: function (mallID, storeCount) {
        storeCount = Number(storeCount);
        for (var i = 0; i < Setting.MallStoreAddList.length; i++) {
            if (Setting.MallStoreAddList[i].MallID == mallID) {
                if (storeCount > 0) {
                    Setting.MallStoreAddList[i].StoreCount = storeCount;
                }
                else {
                    Setting.MallStoreAddList.splice(i, 1);
                }
                return;
            }
        }

        //如果数组中没有，则新增
        Setting.MallStoreAddList.push({ MallID: mallID, StoreCount: storeCount });
    },
    //获取指定商场记录的新增分配库存数
    getStoreCountAdd: function (mallID) {
        for (var i = 0; i < Setting.MallStoreAddList.length; i++) {
            if (Setting.MallStoreAddList[i].MallID == mallID) {
                return Setting.MallStoreAddList[i].StoreCount;
            }
        }
        return null;
    },
    //给当前页的各商场赋值新增分配库存数
    setBelongMallPageStore: function () {
        if (Setting.MallStoreAddList.length == 0) { return; }

        var trList = $("#table_belongMall tr[name='tr_content']");
        if (!trList || trList.length == 0) { return; }

        for (var i = 0; i < trList.length; i++) {
            var tr = trList[i];
            var mallID = $(tr).data("mallid");
            var storeCount = Setting.getStoreCountAdd(mallID);
            if (storeCount) {
                $(tr).find("td input[name='txt_addStoreCount']").val(storeCount);
            }
        }
    },
    //分配商场分页中的 券库存新增分配 文本框值变更事件
    txt_addStoreCountChange: function () {
        $(document).delegate("input[name='txt_addStoreCount']", "change", function () {
            var updateStoreCount = $(this).val();
            var mallID = $(this).parent().parent().data("mallid");
            Setting.setStoreCountAdd(mallID, updateStoreCount);
        });
    },
    //弹窗-每个商城新增分配库存数 文本框值变更事件
    txt_UpdateStoreCountChange: function () {
        $(document).delegate("#txt_UpdateStoreCount", "change", function () {
            var updateStoreCount = $("#txt_UpdateStoreCount").val();
            if (updateStoreCount <= 0) {
                App.showTips('每个商场新增分配库存数 必须为大于0的整数!');
                return;
            }
            //合计新增分配数
            var sumUpdateStoreCount = updateStoreCount * Setting.ChoseMallIDList.length;
            if (sumUpdateStoreCount > Setting.CouponRuleInfo.StoreOverCount) {
                App.showTips('集团券库存合计新增分配数超过集团券可用库存，请重新输入!');
                return;
            }
            $("#span_belongStoreCount").html(sumUpdateStoreCount);
        });
    },
    //批量分配库存按钮点击事件
    storeCountBatchAddClick: function () {
        $(document).delegate("#btn_storeCount_batchAdd", "click", function () {
            $("#txt_UpdateStoreCount").val("");
            $("#txt_LessenStoreCount").val("");

            $("#td_RuleNo").html(Setting.CouponRuleInfo.RuleNo);
            $("#td_Name").html(Setting.CouponRuleInfo.Name);
            $("#td_StoreCount").html(Setting.CouponRuleInfo.StoreCount);
            $("#td_StoreOverGount").html(Setting.CouponRuleInfo.StoreOverCount);

            $("#div_UpdateStoreCount").modal('show');
        });
    },
    //批量分配库存弹窗 确认按钮点击事件
    btn_USCClick: function () {
        $(document).delegate("#btn_USC", "click", function () {
            //清空之前记录的商场及新增库存记录，重新进行分配
            Setting.MallStoreAddList = [];
            var updateStoreCount = $("#txt_UpdateStoreCount").val();
            //记录给选择的商场新增分配的库存数
            for (var i = 0; i < Setting.ChoseMallIDList.length; i++) {
                Setting.setStoreCountAdd(Setting.ChoseMallIDList[i], updateStoreCount);
            }

            //给当前页的各商场赋值新增分配库存数
            Setting.setBelongMallPageStore();
        });
    },
    //选择商场弹窗确认按钮 点击事件
    btnConfirmSellerClick: function () {
        $(document).delegate("#btnConfirmSeller", "click", function () {
            //目前只处理选择要批量新增库存的商场 弹窗
            if (Setting.JoinMallType != 2) { return; }

            //清空之前记录的商场及新增库存记录，重新进行分配
            Setting.MallStoreAddList = [];
            Setting.ChoseMallIDList = seller_mallIdList;

            $("span[name='span_choseMallCount']").html(seller_mallIdList.length);
            if (seller_mallIdList.length > 0) {
                $("#btn_storeCount_batchAdd").show();
            }
            else {
                $("#btn_storeCount_batchAdd").hide();
            }

            //加载下面的商场分配信息
            Setting.LoadBelongToMall();
        });
    },
    //点击选择要批量新增的商场集合
    choseMallClick: function () {
        $(document).delegate("#a_choseMall", "click", function () {
            if (!Setting.CouponRuleInfo) {
                App.showTips('请先选择待分配的集团券!');
                return;
            }

            seller_mallIdList = Setting.ChoseMallIDList;
            Setting.JoinMallType = 2;
            Setting.InitSelMallList();
        });
    },
    //保存投放信息
    submit: function () {
        if (Setting.IsSaveing) {
            App.showTips('正在提交数据中，请勿重复操作!');
            return;
        }

        var postData = Setting.getPostData();
        if (!postData) { return; }

        Setting.IsSaveing = true;
        //加载等待
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: postData,
            url: "/GroupBelong/RuleDistribSave",
            success: function (res) {
                Setting.IsSaveing = false;
                App.unblockUI(pageContent);
                if (res.Code != 1) {
                    ShowError(res.Message);
                    return;
                }
                ShowError("保存成功");
                setTimeout(function () {
                    window.location.href = '/GroupBelong/List?mgroupID=' + Menu.mgroupID + '&groupID=' + Tools.GetParam('groupID');
                }, 3000);
            },
            error: function (a, b, c) {
                Setting.IsSaveing = false;
                App.unblockUI(pageContent);
            }
        });
    },

    //获取提交数据
    getPostData: function () {
        if (Setting.CouponRuleInfo == null) {
            App.showTips('请先选择一张券!');
            return;
        }
        if (Setting.MallStoreAddList.length == 0) {
            App.showTips('未找到接受分配的商场数据!');
            return;
        }
        var postData = {
            GroupID: $("#GroupID").val(),
            GroupRuleID: Setting.CouponRuleInfo.ID,
            MallStoreAddList: Setting.MallStoreAddList
        };

        return postData;
    },

    //加载分配至商场的券模板数据
    LoadBelongToMall: function (pageIndex) {
        var pageContent = $('#distribList');
        App.blockUI(pageContent, false);
        var postData = {
            GroupID: Tools.GetParam("mgroupID"),
            GroupRuleID: Setting.GroupRuleID,
            ChosenMallIDList: Setting.ChoseMallIDList
        };
        postData.pageIndex = pageIndex;
        postData.pageSize = Setting.PageSize;
        $.ajax({
            type: "Post",
            data: postData,
            url: "/GroupBelong/RuleDistribView",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#distribList").html(res);

                //给当前页的各商场赋值新增分配库存数
                Setting.setBelongMallPageStore();
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }
};