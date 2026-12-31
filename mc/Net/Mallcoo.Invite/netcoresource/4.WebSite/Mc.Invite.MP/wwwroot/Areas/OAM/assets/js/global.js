var ui_global = {
    //显示猫管家的错误提示
    showTip: function (e) {
        $('#errortip').show().text(e);
    },
    //隐藏猫管家的错误提示
    hideTip: function (e) {
        $('#errortip').hide();
    }
}