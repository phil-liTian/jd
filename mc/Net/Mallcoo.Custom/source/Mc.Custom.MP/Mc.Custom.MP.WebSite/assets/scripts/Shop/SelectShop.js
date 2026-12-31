//商户控件js文件

var selectShop = {
    MallList: [],
    ShopList: [],
    seller_shopIdList: [],
    seller_mallIdList: [],
    seller_mallShopList: [],

    //旧
    Init: function (mallList, shopList, selectMallIds, selectShopIds) {
        this.MallList = mallList;
        this.ShopList = shopList;
        this.seller_mallIdList = selectMallIds;
        if (selectShopIds) {
            this.seller_shopIdList = selectShopIds;
            $(".has-Business-Select-Num").html(this.seller_shopIdList.length);
        }
        $('#seller_Choose').click(this.InitSelShopList);
    },
    InitSingleMall: function (selectShopIds) {
        this.MallList = [{ MallID: Menu.mallID, MallName: Menu.mallName }];
        this.seller_mallIdList = [Menu.mallID];
        this.loadShopList();
        if (!selectShopIds) {
            selectShopIds = [];
        }
        this.seller_shopIdList = selectShopIds;
        $(".has-Business-Select-Num").html(this.seller_shopIdList.length);
        $('#seller_Choose').click(this.InitSelShopList);
    },
    loadShopList: function () {
        $.ajax({
            async: false,
            type: "POST",
            data: { mallId: mallid },
            url: "/Shop/List",
            success: function (res) {
                if (res != null && res != "" && res.Code === 1) {
                    selectShop.ShopList = res.Data;
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('获取商户列表失败，请重试!');
            },
            complete: function () {
            }
        });
    },
    //弹出选择商户控件
    InitSelShopList: function () {
        selectShop.seller_mallShopList = selectShop.getChoseResult(selectShop.getJoinMallList(), selectShop.getJoinShopList());
        var pageContent = $('#seller_Shop_DivModal');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl + "Shop/Select",
            success: function (res) {
                //$("#seller_Mall_Content").html("");
                $("#seller_Shop_Content").html(res);
                App.unblockUI(pageContent);

                $('#seller_Shop_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    },
    //处理商户控件需要的选择值
    getChoseResult: function (joinMallList, joinShopList) {
        if (!joinMallList || joinMallList.length == 0) { return []; }

        var result = [];
        for (var i = 0; i < joinMallList.length; i++) {
            var mallItem = {
                MallID: joinMallList[i].MallID,
                MallName: joinMallList[i].MallName,
                ShopIDs: []
            };
            result.push(mallItem);

            var joinShopForMallList = selectShop.getShopListForMall(mallItem.MallID, joinShopList);
            if (!joinShopForMallList || joinShopForMallList.length == 0) { continue; }

            for (var j = 0; j < joinShopForMallList.length; j++) {
                mallItem.ShopIDs.push(joinShopForMallList[j].ShopID);
            }
        }

        return result;
    },
    //获取指定商场下的商户对象集合
    getShopListForMall(mallID, joinShopList) {
        var joinShopForMallList = [];
        if (!joinShopList || joinShopList.length == 0) { return joinShopForMallList }

        for (var i = 0; i < joinShopList.length; i++) {
            var joinShop = joinShopList[i];
            if (joinShop.MallID == mallID) {
                joinShopForMallList.push(joinShop);
            }
        }

        return joinShopForMallList;
    },
    //获取选择的适用商场对象集合
    getJoinMallList: function () {
        var joinMallList = [];
        $(selectShop.seller_mallIdList).each(function (index, item) {
            var joinMall = {};
            joinMall.MallID = item;
            $(selectShop.MallList).each(function (index1, item0) {
                if (item0.MallID === item) {
                    joinMall.MallName = item0.MallName;
                    joinMall.Logo = item0.Logo;
                }
            });
            joinMallList.push(joinMall);
        });

        return joinMallList;
    },
    //获取选择的核销商户对象集合
    getJoinShopList: function () {
        var joinShopList = [];
        if (selectShop.seller_shopIdList.length > 0) {
            $(selectShop.seller_shopIdList).each(function (index, item) {
                var JoinShop = {};
                JoinShop.ShopID = item;
                $(selectShop.ShopList).each(function (index1, item0) {
                    if (item0.ShopID == item) {
                        JoinShop.MallID = item0.MallID + "";
                        JoinShop.ShopName = item0.ShopName;
                        JoinShop.Logo = item0.Logo;
                    }
                });
                joinShopList.push(JoinShop);
            });
        }

        return joinShopList;
    },
    getJoinShopIdList: function () {
        var joinShopIdList = [];
        $.each(selectShop.seller_shopIdList, function () {
            joinShopIdList.push(this);
        })
        return joinShopIdList;
    },
}