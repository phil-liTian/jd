//会员卡组件
function UserCard(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    function getCurPageItem() {
        return Edit.getCurPageItem();
    }
    var reflashLeft = function () {
        Edit.reflashLeft();
    };

    var editPageItem = function () {
        var pageItem = this.Data;
        if (pageItem.UserCardStyle) {
            MpTools.selectRadio("UserCardStyle", pageItem.UserCardStyle, true);
        }
    }

    var valid = function () {

        return true;
    }

    var handle = function () {
        //会员卡
        $("#divUserCardStyle").change(function () {
            var userCardStyle = $("#divUserCardStyle [name=UserCardStyle]:checked").val();

            if (!getIsChangeCurData()) {
                return;
            }
            var userCard = getCurPageItem();
            userCard.UserCardStyle = userCardStyle;

            reflashLeft();
        });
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
    UserCard.prototype = new Super();
})();

var UserCardInstance = new UserCard();