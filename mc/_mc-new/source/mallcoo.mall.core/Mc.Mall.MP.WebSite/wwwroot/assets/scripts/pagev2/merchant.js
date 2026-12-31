//电商商户管理组件
function Merchant(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    var editPageItem = function (pageItem) {

    }

    var valid = function () {

        return true;
    }

    var handle = function () {

    }
    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    Merchant.prototype = new Super();
})();

var MerchantInstance = new Merchant();