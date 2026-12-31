//商品相关帮助类
var productUtil = {
    //获取展示在C端页面的型号描述
    getProNames: function (propertyValueNames) {
        var proNames = "";
        if (util.isNullOrEmpty(propertyValueNames) || propertyValueNames == "-1") {
            return proNames;
        }
        var proNameArray = propertyValueNames.split(',');
        for (var k = 0; k < proNameArray.length; k++) {
            proNames += '"' + proNameArray[k] + '" ';
        }
        return proNames
    }
}