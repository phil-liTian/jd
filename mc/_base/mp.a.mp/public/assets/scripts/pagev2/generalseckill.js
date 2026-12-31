//电商团购秒杀组件
function GeneralSeckill(pageItem) {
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
    GeneralSeckill.prototype = new Super();
})();

var GeneralSeckillInstance = new GeneralSeckill();