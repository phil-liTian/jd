var unselected_shopIdList = [];
//最终返回的商家ID
var seller_shopIdList = [];
var AuditList = function () {

    var pageContent = $('#divList');
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "AuditList.getList",
            mallID: Tools.GetParam("mallid")           
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataDailyV2/AuditGroupListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    var editInitData = function (id) {
        $('#id').val(id);
        $('#hxTitles').text("审核分组编辑");
        if (id == 0) {
            seller_shopIdList = [];
            $('#hxTitles').text("审核分组设置");
            getSelectedShopList([]);
            $("#hidid").val(0);
            $("#txtGroupName").val("");
            $(".has-Business-Select-Num").html(0);
            $("#s2id_txtAuditUser .select2-choices .select2-search-choice").remove();
            $("#txtAuditUser").val("");
            return;
        }
        $.ajax({
            url: "/Sales/SalesDataDailyV2/GetData",
            type: "POST",
            data: { id: id, mallID: Tools.GetParam("mallID") },
            success: function (res) {
                if (res.data != null) {
                    $(".has-Business-Select-Num").html(res.data.ShopIdList.length);
                    seller_shopIdList = res.data.ShopIdList;
                    getSelectedShopList(res.data.ShopIdList);
                    $("#hidid").val(res.data.ID);
                    $("#txtGroupName").val(res.data.GroupName);
                    var auditUserHtml = ''
                    if (res.data.CmsUserItemList != null && res.data.CmsUserItemList.length > 0) {
                        var userIdArr = [];
                        res.data.CmsUserItemList.forEach(function (item, index) {
                            userIdArr.push(item.CMSUserID);
                            auditUserHtml += '<li class="select2-search-choice"><div>' + item.CMSUserName +'</div><a href="#" onclick="return false;" class="select2-search-choice-close" tabindex="-1"></a></li>'
                        });
                        $('li.select2-search-field').children('input').before(auditUserHtml);
                        $("#txtAuditUser").val(userIdArr);
                    }                    
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });
    }

    var groupEdit = function (id) {
        if (id == undefined || id == "0") {
            id = "0";
        }
        editInitData(id)
        $("#divEdit").modal("show");
    };


    var getSelectedShopList = function (list) {
        $.ajax({
            url: "/Sales/SalesShopGroup/GetSelectedShopList",
            type: "POST",
            data: {
                mallID: Tools.GetParam("mallID"),
                selectedShopID: list
            },
            success: function (res) {
                if (res.data != null) {
                    unselected_shopIdList = res.data;
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }


    //选择商户
    var showShopSeller = function () {
        var pageContent = $('#seller_DivModal');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: $("#hidSiteDomain_MP").val() + "SelBusiness/Index?mallId=" + Tools.GetParam("mallID"),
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
    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };
    /**
     * 是否开启审核分组变更
     */
    var isOpenAudit = function () {
        var isChecked = $("#IsOpenAuditGroup").is(':checked');
        if (isChecked) {
            if ($("#hidDataNeedApprove").val() == "0") {

                doToggle("IsOpenAuditGroup", false);

                App.showTips('销售数据未开启上报审核，请先在设置-基础设置中开启上报需要审核!');
                return;
            }
        }
        var rqData = {
            mallID: Tools.GetParam("mallid"),
            isOpenAuditGroup: isChecked,
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/SalesDataDailyV2/IsOpenAuditGroup",
            success: function (res) {
                if (isChecked) {
                    $("#settingGroupDiv").show();
                    getList();
                } else {
                    $("#settingGroupDiv").hide();
                }
            },
            error: function (res) {
            }
        });
    };

    var save = function () {
        if ($("#txtGroupName").val().replace(/\s/g, "") == "") {
            App.showTips("请填写分组名称");
            return;
        }
        if (!this.seller_shopIdList.length > 0) {
            App.showTips("请选择商户名单");
            return;
        }
        var auditUserArr = $("#txtAuditUser").val();
        if (auditUserArr == null || auditUserArr.length < 1) {
            App.showTips("请选择审核人员");
            return;
        }
        var rqData = {
            GroupID: $("#hidid").val(),
            MallID: Tools.GetParam("mallid"),
            GroupName: $("#txtGroupName").val().replace(/\s/g, ""),
            ShopIdList: this.seller_shopIdList,
            CmsUserIdList: auditUserArr
        };
        var pageContent = $('#divEdit');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/SalesDataDailyV2/SalesAuditGroupEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.mess);
                if (res.success) {
                    getList();

                    seller_shopIdList = [];
                    $('#hxTitles').text("新增");
                    getSelectedShopList([]);
                    $("#hidid").val(0);
                    $("#txtGroupName").val("");
                    $(".has-Business-Select-Num").html(0);
                    $("#s2id_txtAuditUser .select2-choices .select2-search-choice").remove();
                    $("#txtAuditUser").val("");
                }
                $("#divEdit").modal("hide");
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    };

    var groupDel = function (id) {
        var rqData = {
            GroupID: id,
            MallID: Tools.GetParam("mallid")
        }
        var pageContent = $('#divEdit');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/SalesDataDailyV2/SalesGroupDel",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.mess);
                if (res.success) {
                    getList();
                }
            },
            error: function (res) {
            }
        });
    }

    var handleForm = function () {

        $('#IsOpenAuditGroup').change(function () {
            isOpenAudit();
        });
        $("#seller_DivModal").click(function () {
            showShopSeller();
        });
        $("#btnPostSave").click(function () {
            save();
        });
        getSelectedShopList([]);

        getList();

    }

    return {
        init: function(){
            handleForm();
        },
        groupEdit: groupEdit,
        groupDel: groupDel,
        getList: getList
    }
}();