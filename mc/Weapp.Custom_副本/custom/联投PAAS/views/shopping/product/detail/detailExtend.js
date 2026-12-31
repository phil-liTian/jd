
const common = require('../../../../utils/common.js');
const api = require('../../../../utils/config/api.js');

//分享按钮点击后调用接口埋点处理统计
var shareBtnClickEvent = function (postData) {
    common.invokeAPI(`${api.ApiRootUrl_Shopping}product/share?_mid=${getApp().globalData.mallId}`, postData, {
        successCallback: function (result) { }
    })
}
//浏览了分享连接地址后调用接口统计
var shareURLBrowseEvent = function (postData) {
    let newPostData = {
        MallId: getApp().globalData.mallId,
        ShopId: postData.ShopId,
        ProductId: postData.id,
        PropertyValueIds: postData.PropertyValueIds || option.PropertyValueIds,
        ShareSource: postData.ShareSource,
        ShareUserNo: postData.shareNO
    }
    common.invokeAPI(`${api.ApiRootUrl_Shopping}product/browse?_mid=${getApp().globalData.mallId}`, newPostData, {
        successCallback: function (result) { }
    })
}


module.exports = {
    shareBtnClickEvent,
    shareURLBrowseEvent
}