var List = function () {
    var form = $('#formEdit');

    var init = function () {

    }
    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: Menu.mallID,
            name: $("#ShopName").val(),
            jsFunc: "List.getList",
            cardLevel: $("#CardLevel").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
       
        $.ajax({
            type: "POST",
            data: postData,
            url: "/XHJ/MemberCardShopListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }


    // 选择商户
    var selectShop = function (target) {
        opShop = $(target);

        seller_shopIdList = opShop.data("sids") || [];//.find(".has-Business-Select-Num")
        var ids = $("#SelectShopIDs").val();
        unselected_shopIdList = [];

        if (ids != null && ids != "") {
            unselected_shopIdList = ids.split(',');
        }
        unselected_shopIdList = $.unique(unselected_shopIdList);
        debugger;

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl + "/XHJ/SelectShopView?mallID=" + Tools.GetParam("mallid"),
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
        return false;
    };

    var addShop = function (shops, sids) {//.find(".has-Business-Select-Num")

        opShop.data("sobjs", shops)
            .data("sids", sids);

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        debugger;
        var postData = {
            formData: JSON.stringify(shops),
            mallID: Menu.mallID,
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/XHJ/SaveShopList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {
                           location.href = "/XHJ/MemberCardShopList?mallID=" + $("#mallID").val() + "&groupID=6";
                        }
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });

    };

    var ChangeStatus = function (inviteID, target) {
        var msg = "您确定要删除该商户么？";
        if (!confirm(msg)) {
            return;
        }
        var pageContent = $('#divList');

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { mallID: Menu.mallID, id: inviteID},
            url: "/XHJ/ChangeMemberCardShopStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {
                            location.href = "/XHJ/MemberCardShopList?mallID=" + Menu.mallID + "&groupID=6";
                        }
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });

    }

    return {
        init: function () {
            init();
            getList();
        },
        getList: getList,
        selectShop: selectShop,
        addShop: addShop,
        ChangeStatus: ChangeStatus,
        //showCategoryRank: showCategoryRank,
    };

}();