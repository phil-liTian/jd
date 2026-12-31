(function () {
    var flag = true;    

    //提交数据（新增/编辑）
    function addOrUpdate() {
        if (!flag) { return false; }

        var data = $("#form1").ToMVCData();

        App.showConfirm({
            msg: "更改分佣比例后，所有订单将配置的比例分佣，请谨慎操作！", yesBtnShow: true, yesBtnText: "确定修改", yesBtnCallback: function () {
                postData(data);
            }, cancelBtnShow: true
        });

        return false;
    };

    function postData(data) {
        
        var RebateRateList = [];
        $("#table_ShopAccount tbody tr").each(function (i, tr) {
            var rate = parseInt($(tr).find('td:eq(2)').text());
            if (isNaN(rate) == false) {
                var RebateRate = {
                    AccountID: $(tr).find('td:eq(0)').text(),
                    AccountName: $(tr).find('td:eq(1)').text(),
                    Rate: $(tr).find('td:eq(2)').text(),
                    IsMainAccount: true,
                };
                //收集所有的分佣账户配置
                RebateRateList.push(RebateRate);
            }
        });

        $("#table_UserInfo tbody tr").each(function (i, tr) {
            var rate = parseInt($(tr).find('td:eq(2) input:eq(0)').val());
            if (isNaN(rate) == false) {
                var RebateRate = {
                    AccountID: $(tr).find('td:eq(0)').text(),
                    AccountName: $(tr).find('td:eq(1)').text(),
                    Rate: $(tr).find('td:eq(2) input:eq(0)').val(),
                    IsMainAccount:false,
                };
                //收集所有的分佣账户配置
                RebateRateList.push(RebateRate);
            }
        });

        data.RebateRateListJson = JSON.stringify(RebateRateList);
        flag = false;
        $.ajax({
            type: "post",
            url: "/ShopConfig/AddOrUpdateRebate",
            data: data,
            traditional: true,
            success: function (result) {
                if (result.AlertMessage) {
                    App.showTips(result.AlertMessage, 2500);
                } else {
                    var msg = "添加成功";
                    if (data.ID && data.ID > 0) { msg = "编辑成功" };
                    App.showTips(msg, 2500);
                }
                flag = true;
            },
            error: function () {
                flag = true;
            }
        });
    }

    var getRebateConfigData = function (mallID,shopID) {
        $.ajax({
            type: "POST",
            data: {mallID:mallID, shopID:shopID},
            url: urlChange("/ShopConfig/GetRebateConfig"),
            success: function (res) {
                if (res.msg) {
                    App.showTips(res.msg, 2500);
                }
                else {
                    if (res != null && res.model != null) {
                        loadRebateConfig(res.model);
                    }
                }
            },
            error: function (res) {
                App.showTips("获取数据，请重试!");
            }
        });
    };

    var loadRebateConfig = function (rebateConfig) {
        $("#tbody_UserInfoList").html("");
        $("#ID").val(rebateConfig.ID);
        
        var trIdName = "tr_RebateConfig_";
        //循环加载列表
        $(rebateConfig.RebateRateList).each(function (index, item) {
            if (item.IsMainAccount) {
                var html_Sec = $($("#template_ShopAccount").text()).clone();
                html_Sec.attr("id", trIdName + item.AccountID);
                html_Sec.find('td:eq(0)').html(item.AccountID);
                html_Sec.find('td:eq(1)').html(item.AccountName);
                html_Sec.find('td:eq(2)').html(item.Rate);

                if ($("#IsVirsualShop")) {
                    html_Sec.find('td:eq(3) a:eq(0)').remove();
                }

                $("#tbody_ShopAccountList").append(html_Sec);
            }
            else {
                var html = $($("#template_UserInfo").text()).clone();
                html.attr("id", trIdName + item.AccountID);
                html.find('td:eq(0)').html(item.AccountID);
                html.find('td:eq(1)').html(item.AccountName);
                html.find('td:eq(2) input:eq(0)').val(item.Rate);
                $("#tbody_UserInfoList").append(html);
            }
        });

        if (rebateConfig.RebateRateList != null || rebateConfig.RebateRateList != "") {
            $("#div_UserInfo").show();
        }
    };

    var updateRebateConfig = function () {
        return {
            init: function (mallId,shopId) {
                getRebateConfigData(mallId,shopId);
            },
            addOrUpdate: addOrUpdate,
            DelField: DelField,
            ManualAdd: ManualAdd,
            ManualAddMain: ManualAddMain,
            doAddAccount: doAddAccount,
        };
    }

    //删除数据
    var DelField = function (obj) {
        App.showConfirm({
            msg: "确定要删除该条记录吗？", yesBtnShow: true, yesBtnText: "确定删除", yesBtnCallback: function () {
                $(obj).parent().parent().remove();
                $("#modal_tip").modal("hide");
            }, cancelBtnShow: true
        });
    }

    var isSettingMainAccount = false;

    //选择分账账户
    var doAddAccount = function () {

        var shopSelect = confirmShopOn();

        var selectedShopAccountName = "";

        if (isSettingMainAccount) {
            //计算比例
            var totalRate = 100;
            $("#table_UserInfo tbody tr").each(function (i, tr) {
                totalRate -= isNaN(parseInt($(tr).find('td:eq(2) input:eq(0)').val())) ? 0 : parseInt($(tr).find('td:eq(2) input:eq(0)').val());
            });

            var str = '<tr><td  data-name="txt_AccountID">' + shopSelect.ID + '</td><td data-name="txt_AccountName">' + shopSelect.ShopName + '</td><td >' + totalRate + '<td><a href="javascript:void(0);"  onclick="updateRebateConfig.DelField(this)"  class="btn default btn-xs black"><i class="icon-trash"></i>删除</a></td></tr>';
            $("#tbody_ShopAccountList").html("");
            $("#tbody_ShopAccountList").prepend(str);
        }
        else {
            var str = '<tr><td  data-name="txt_AccountID">' + shopSelect.ID + '</td><td data-name="txt_AccountName">' + shopSelect.ShopName+'</td><td ><input data-name="txt_Rate" type="text" maxlength="2" onkeyup="this.value=this.value.replace(/\\D/g,\'\')" /></td><td><a href="javascript:void(0);"  onclick="updateRebateConfig.DelField(this)"  class="btn default btn-xs black"><i class="icon-trash"></i>删除</a></td></tr>';
            $("#tbody_UserInfoList").prepend(str);
            $("#div_UserInfo").show();
        }
    }

    //分账账号添加
    var ManualAdd = function (obj) {
        isSettingMainAccount = false;
        getAccountView(Menu.mallID);
        $('#divShowAccount').modal('show');
    }

    //主账号添加
    var ManualAddMain = function (obj) {
        isSettingMainAccount = true;
        getAccountView(Menu.mallID);
        $('#divShowAccount').modal('show');
    }

    //支付中心分账账户列表弹窗
    var getAccountView = function (mallid) {
        var pageContent = $('#divShowAccountList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_PayCenterMP + "/Accounts/PopList?mallId=" + mallid,
            success: function (res) {
                $("#divShowAccountList").html(res);
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }


    window.updateRebateConfig = new updateRebateConfig();
})();