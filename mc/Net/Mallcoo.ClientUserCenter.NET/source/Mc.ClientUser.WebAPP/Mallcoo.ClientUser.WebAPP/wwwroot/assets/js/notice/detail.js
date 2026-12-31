//消息详情
; (function () {
    var detail = {
        msgID: util.getQueryString('id'),
        init: function () {
            invokeAPI($SiteDomain_API + "MsgInfo/GetByID", { MallID: $mid, MsgID: this.msgID }, {
                successCallback: function (res) {
                    var result = res.d;
                    $('#title').html(result.Title);
                    $('#time').html(result.SendDate);
                    $('#content').html(result.Content);
                }
            })
        }
    }
    app.onAction(function () {
        detail.init();
    })
})();
