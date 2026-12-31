//底部菜单
function BottomMenu(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    var editPageItem = function () {
        var pageItem = this.Data;
        //列表项
        Edit.reflashFuncItems();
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
    BottomMenu.prototype = new Super();
})();

var BottomMenuInstance = new BottomMenu();
