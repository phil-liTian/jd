var url ="http://ttkj.damankj.com/wap/tmpl/points_detail.html?pgoods_id=78";
var page = {
    Access: null,
    getCode: function (callBack) {
        var _this = this;
        var postData = { MallID: $mid };
        invokeAPI($SiteDomain_API + 'svc/QueryDoorQrCode', postData, {
            successCallback: function (res) {
                _this.Access = JSON.parse(res.d);
                if (typeof callBack == "function") {
                    callBack.call();
                }
            }, errorCallback: function (res) {
                //lib.showError(res.e);
                if (typeof callBack == "function") {
                    callBack.call();
                }
            }
        });
    },
    eventBind: function () {
        var _this = this;
        $("#buy").on("click", function () {
            app.gotoPage(url);
        })

        $("#use").on("click", function () {
            _this.getCode(_show);

            function _show() {
                if (_this.Access == null) {
                    ui_ctrl.mcDialog("没有权限或权限到期<br/>请进行购买", "确定", function () { app.gotoPage(url); }, "取消", function () { });
                }
                else {
                    $("#locker").attr("src", $SiteDomain + "common/qrcode?qr=" + _this.Access.DoorQrCode + "&h=220&w=220");
                    $("#tips").text("有效期：" + moment(new Date(_this.Access.EffectiveDate)).format("YYYY/MM/DD") + " 至 " + moment(new Date(_this.Access.InvalidDate)).format("YYYY/MM/DD"));
                    $(".mask").show();
                    $(".paypop").show();
                }
            }
        })

        $(".wrap").on("click", ".paypop del", function () {
            $(".mask").hide();
            $(".paypop").hide();
        })
    }
}
