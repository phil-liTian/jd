//电商推广组件
function ECommerce (pageItem) {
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
    ECommerce.prototype = new Super();
})();

var ECommerceInstance = new ECommerce();