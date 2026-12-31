//设置小程序
var openLiteAppSet = function (mallid) {
    $('#divSetLiteApp').modal('show');
}

$('#divSetLiteApp').on('shown.bs.modal', function () {
    var $content = $('#divSetLiteAppContent');
    $content.empty();
    $.get('/a/coupon/CardVoucher/LiteApp.html', function (html) {
        $content.html(html);
        $content.find('.select2me').select2({ placeholder: "请选择", allowClear: true });
        liteAppCommonCode.getBusinessMiniAppData();
    });
});

var saveCodeSet = function (callback) {
    liteAppCommonCode.saveCommonCodeSet(callback);
}