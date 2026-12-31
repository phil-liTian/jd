//付费会员卡组件
function UserCardPlus (pageItem) {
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
    UserCardPlus.prototype = new Super();
})();

var UserCardPlusInstance = new UserCardPlus();