//勋章任务组件
function MedalTask(pageItem) {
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
    MedalTask.prototype = new Super();
})();

var MedalTaskInstance = new MedalTask();