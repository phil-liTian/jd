//富文本组件
function Article(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    function getCurPageItem() {
        return Edit.getCurPageItem();
    }

    var editPageItem = function () {
        var pageItem = this.Data;
        $("#txtArticle").xheditor().setSource(pageItem.Content);
    }

    var valid = function () {
        var tips = "";
        var pageItem = this.Data;
        if (!pageItem.Content) {
            tips = "请填写富文本内容";
        }

        if (tips) {
            App.showTips(tips);
            Edit.editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }

    var handle = function () {

    }
    var init = function () {
        handle();
    }

    /**** public ****/
    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    Article.prototype = new Super();
})();

var ArticleInstance = new Article();