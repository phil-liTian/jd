//核销商户控件js文件

var shopShow = {
    //处理核销商户控件需要的选择值
    getChoseResult: function (joinMallList, joinShopList) {
        if (!joinMallList || joinMallList.length == 0) { return []; }

        var result = [];
        for (var i = 0; i < joinMallList.length; i++) {
            var mallItem = {
                MallID: joinMallList[i].ID || joinMallList[i].Id,
                MallName: joinMallList[i].Name,
                ShopIDs: []
            };
            result.push(mallItem);

            var joinShopForMallList = shopShow.getShopListForMall(mallItem.MallID, joinShopList);
            if (!joinShopForMallList || joinShopForMallList.length == 0) { continue; }

            for (var j = 0; j < joinShopForMallList.length; j++) {
                mallItem.ShopIDs.push(joinShopForMallList[j].ID);
            }
        }

        return result;
    },
    //获取指定项目下的核销商户对象集合
    getShopListForMall: function (mallID, joinShopList) {
        var joinShopForMallList = [];
        if (!joinShopList || joinShopList.length == 0) { return joinShopForMallList }

        for (var i = 0; i < joinShopList.length; i++) {
            var joinShop = joinShopList[i];
            if (joinShop.MallID == mallID) {
                joinShopForMallList.push(joinShop);
            }
        }

        return joinShopForMallList;
    }
}