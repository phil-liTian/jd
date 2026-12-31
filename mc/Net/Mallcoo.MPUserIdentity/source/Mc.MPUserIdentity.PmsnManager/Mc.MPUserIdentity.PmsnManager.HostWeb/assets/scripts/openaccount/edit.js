var AccountEdit = function () {
    //选择的商家
    var selSeller_Shop = [];
    //最终返回的商家ID
    var seller_shopIdList = [];
    //已选择的角色
    var selRoleList = [];
    //上一次编辑时的商户ID数据
    var busine_lastEditData = [];
    //选择配置角色
    var selectedRole = function (roleId, name, isSelSpMall) {
        if (AccountEdit.selRoleList.length > 0) {
            var roleIDList = [];
            var isDel = false;
            AccountEdit.selRoleList.forEach(function (item) {
                if (item.ID == roleId) {
                    isDel = true;
                } else {
                    roleIDList.push(item);
                }
            });
            if (isDel == false) {
                var roleEn = {};
                roleEn.ID = roleId;
                roleEn.Name = name;
                roleIDList.push(roleEn);
            }
            AccountEdit.selRoleList = roleIDList;
        } else {
            var roleEn = {};
            roleEn.ID = roleId;
            roleEn.Name = name;
            AccountEdit.selRoleList.push(roleEn);
        }
    };
    //批量开户
    var BuildUser = function () {
        $("#btnSave").attr("disabled", true);
        if ($("#selMallID").val() == "" || $("#selMallID").val() == "0") {
            $('#modal_tip_body').html("请选择所属商场");
            $('#modal_tip').modal('show');
            $("#btnSave").attr("disabled", false);
            return;
        }

        if (this.seller_shopIdList == null || this.seller_shopIdList.length < 1) {
            $('#modal_tip_body').html("请选择需要开户的商家");
            $('#modal_tip').modal('show');
            $("#btnSave").attr("disabled", false);
            return;
        }

        if (AccountEdit.selRoleList == null || AccountEdit.selRoleList.length < 1) {
            $('#modal_tip_body').html("请选择配置角色");
            $('#modal_tip').modal('show');
            $("#btnSave").attr("disabled", false);
            return;
        }
        $("#spTotal").html(this.seller_shopIdList.length);
        $("#spBlackTotal").html(this.seller_shopIdList.length);
        var str = '';
        AccountEdit.selRoleList.forEach(function (item) {
            str += '<button class="btn green" style="margin-left: 5px;" type="button">' + item.Name + '</button>';
        });
        $("#roleNameDiv").html(str);
        $("#modalCreateUser").modal("show");
    };

    //选择商户
    var showShopSeller = function () {
        var pageContent = $('#seller_DivModal');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: $("#SiteDomain_Mp").val() + "/SelBusiness/Index/?mallId=" + $("#selMallID").val(),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    };

    //商场选择变更
    var SelMallChange = function () {
        this.selSeller_Shop = [];
        this.seller_shopIdList = [];

        $("[name='RoleIDList']").each(function () {
            if ($(this).attr("checked")) {
                $(this).click()
            }
        });

        AccountEdit.selRoleList = [];

        $(".has-Business-Select-Num").html(0);
        $("#spTotal").html(0);
        LoadSelMallRole();
    };

    //查询选择商场下面的角色用户
    var LoadSelMallRole = function () {

        var buildEn = {
            mallId: $("#selMallID").val()
        };
        $.ajax({
            type: "POST",
            data: buildEn,
            url: "/OpenAccount/GetMallRoleList",
            success: function (res) {
                var str = "";
                if (res.data != null && res.data.length > 0) {
                    res.data.forEach(function (item) {
                        var name = "'" + item.Name + "'";
                        str += '<label><input type="checkbox" onclick="AccountEdit.selectedRole(' + item.ID + ',' + name + ',1 )" name="RoleIDList" />' + item.Name + '</label>';
                    });
                }
                $("#mallRoleDiv").html(str);
                App.init();
            },
            error: function (res) {

            }
        });
    };
    //
    var ManualDownLoadCount = 0;
    //确认开户
    var Save = function () {
        $("#btnSureBuild").attr("disabled", true);
        if ($("#selMallID").val() == "" || $("#selMallID").val() == "0") {
            $('#modal_tip_body').html("请选择所属商场");
            $('#modal_tip').modal('show');
            $("#btnSureBuild").attr("disabled", false);
            return;
        }

        if (this.seller_shopIdList == null && this.seller_shopIdList.length < 1) {
            $('#modal_tip_body').html("请选择需要开户的商家");
            $('#modal_tip').modal('show');
            $("#btnSureBuild").attr("disabled", false);
            return;
        }

        if (AccountEdit.selRoleList == null && AccountEdit.selRoleList.length < 1) {
            $('#modal_tip_body').html("请选择配置角色");
            $('#modal_tip').modal('show');
            $("#btnSureBuild").attr("disabled", false);
            return;
        }
        var pageContent = $("#modalCreateUser");
        App.blockUI(pageContent, false);
        var buildEn = {};
        buildEn.Type = $("#selType").val();
        buildEn.MallID = $("#selMallID").val();
        buildEn.ShopIDList = this.seller_shopIdList;
        buildEn.RoleList = AccountEdit.selRoleList;
        buildEn.IsRepeat = $("#cb_IsRepeat").is(":checked") == false;

        $.ajax({
            type: "POST",
            data: buildEn,
            url: "/OpenAccount/BatchBuildUser",
            success: function (res) {
                if (res != null && res != "") {
                    $('#modal_tip_body').html(res.isSuccess ? "操作成功！" : res.mess);
                    App.unblockUI(pageContent);
                    $("#hidDownLoadGUID").val("");
                    if (res.isSuccess) {
                        $("#hidDownLoadGUID").val(res.guid);
                        $("#spBlackTotal").html(res.addCount);
                        if (res.addCount > 0) {
                            $("#modalCreateUser").modal('hide');
                            $("#btnSave").attr("disabled", true);
                            var rqData = "mallId=" + $("#selMallID").val();
                            rqData += "&guid=" + res.guid;
                            location.href = "/OpenAccount/DownLoadImg?" + rqData;
                            /* 弹出最终码下载提示页面 */
                            $("#modalOpenQRCode").modal('show');
                        } else {
                            $("#btnSureBuild").attr("disabled", false);
                            $("#modalCreateUser").modal('hide');
                            $('#modal_tip_body').html(res.mess);
                            $("#btnSave").attr("disabled", false);
                            $("#modal_tip").modal('show');
                        }
                    } else {
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('操作失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

    };
    /* 手动下载 */
    var ManualDownLoad = function () {
        ManualDownLoadCount++;
        if (ManualDownLoadCount < 3) {
            var rqData = "mallId=" + $("#selMallID").val();
            rqData += "&guid=" + $("#hidDownLoadGUID").val();
            location.href = "/OpenAccount/DownLoadImg?" + rqData;
        }
    }
    //初始化
    var handForm = function () {
        $("#selMallID").change(function () {
            SelMallChange();
        });
        //返回用户列表
        $("#btnReset").click(function () {
            window.location.href = "/Account/List/";
        });
        /* 手动下载 */
        $("#manualDownLoad").click(function () {
            ManualDownLoad();
        });
        //批量开户
        $("#btnSave").click(function () {
            BuildUser();
        });
        //确认开户
        $("#btnSureBuild").click(function () {
            Save();
        });
        //确定选择商户
        $("#btnConfirm").click(function () {
            refreshLastEditData();
        });
        //选择商家数据
        $("#seller_DivModal").click(function () {
            showShopSeller();
        });
        /* 提示选择角色框关闭 */
        $('#modalCreateUser').on('hide.bs.modal', function () {
            $("#btnSave").attr("disabled", false);
        })
        /* 提示选择角色框关闭 */
        $('#modalOpenQRCode').on('hide.bs.modal', function () {
            window.location.href = "/Account/List";
        })
        /* 返回用户列表*/
        $("#btnGoAccountList").click(function () {
            window.location.href = "/Account/List";
        });
        /* 加载商场角色 */
        LoadSelMallRole();
    };

    return {
        init: function () {
            handForm();
            window.seller_shopIdList = seller_shopIdList;
            window.selSeller_Shop = selSeller_Shop;
            window.busine_lastEditData = busine_lastEditData;
        },
        selRoleList: selRoleList,
        selectedRole: selectedRole
    }
}();