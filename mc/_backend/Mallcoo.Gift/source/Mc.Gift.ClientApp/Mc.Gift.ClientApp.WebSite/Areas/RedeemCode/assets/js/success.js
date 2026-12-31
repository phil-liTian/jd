//事件绑定
function inital() {
    $("button").on("click", function () {
        var url = homeUrl + "/" + $mid + "/coupon/index";
        app.gotoPage(url);
    })
}