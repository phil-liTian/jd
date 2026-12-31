var accountList = function () {

    var handForm = function () {

        $(document).delegate("a[name=apply]", "click", function () {

            var accountId = $(this).attr("data-Id");
            var postData = {
                MallId: $(this).attr("data-mallId"),
                ShopAccountId: accountId
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/PayAccount/CheckSetPlatFormAccount"),
                success: function (res) {
                    if (res != null) {
                        if (res.m === 1) {
                            $("#txtChannel").html("请选择需要发起进件的支付渠道，如果该商户此前通过进件<br/>已经成功在该支付渠道有当前有效的账号，在该账号失效前,<br/>在该渠道不能重新进件");
                            if (res.d && res.d.IsCanApply == false) {
                                $("#wxApplyChannel").css({ 'background-color': 'gray' });
                                $("#wxApplyChannel").attr("disabled", true);
                            }
                            else {
                                $("#wxApplyChannel").css({ 'background-color': 'limegreen' });
                                $("#wxApplyChannel").attr("disabled", false);
                                var linkUrl = "/ShopPayAccount/Add?accountId=" + accountId;
                                $("#wxApplyChannel").attr("data-href", linkUrl);
                            }
                            $("#txtWarn").text("");
                        }
                        else {
                            $("#wxApplyChannel").css({ 'background-color': 'gray' });
                            $("#wxApplyChannel").attr("disabled", true);
                            $("#txtWarn").text(res.e || '');
                        }
                    }

                    $("#divChannelDialog").modal("show");
                },
                error: function (res) {

                }
            });

        });
    }

    return {
        init: function () {
            handForm();
        },
    }
}()