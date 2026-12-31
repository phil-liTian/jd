var Config = function () {

    var handleForm = function () {

        $("#IsShowParkPay").change(function () {
            if ($(this).is(':checked')) {
                $(".yesOuterLink").show();
                //$(this).val("1");
            }
            else {
                //$(this).val("0");
                $(".yesOuterLink").hide();
            }
        });

        $('#Describe').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Media,Hr,Table',
            width: 560,
            height: 380,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html",
            upImgExt: "jpg,jpeg,gif,png",
        });

        $("#btnSave").click(function () {
            // 保存
            var data = $("#formInfo").serializeObject();

            data.IsShowPark = data.IsShowPark == "on";
            data.IsShowShop = data.IsShowShop == "on";
            data.IsShowNav = data.IsShowNav == "on";
            data.IsShowParkPay = data.IsShowParkPay == "on";

            data.Describe = escape(data.Describe);
            data.Describe = window.filterXSSVal(data.Describe);

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            var postData = {
                postData: JSON.stringify(data)
            };

            $.ajax({
                url: "/QRNavigator/SaveConfig",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            setTimeout(function () { window.location.href = "/QRNavigator/List?mallID=" + $("#MallID").val() + "&groupID=6"; }, 500);
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        });
    }

    var SwitchTab = function (target) {
        $("#" + $(target).attr("id") + "Div").toggle();
    }

    return {
        init: function () {
            handleForm();

        },
        SwitchTab: SwitchTab
    };
}();
