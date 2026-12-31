//设置小程序
var openLiteAppSet = function (mallid) {
    $.ajax({
        type: "GET",
        url: Menu.siteMpLiteapp + "Component/CommonCode?mallId=" + mallid + "&business=2",//业务为申请的业务，一个系统可以申请多个业务
        success: function (res) {
            $("#divSetLiteAppContent").html(res);
            $('#divSetLiteApp').modal('show');
        }
    });
}

var saveCodeSet = function (callback) {
    liteAppCommonCode.saveCommonCodeSet(callback);
}