var CWGDetail = function () {
    let init = function () {
        $(".save").click(function () {
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            postData = {
                CardIds: [],
                Weeks: [],
                DayNum: $(".DayNum").val(),
                TimeLong: $(".TimeLong").val(),
                MallID: $("#mallID").val(),
                ID: $("#id").val()
            }
            $.each($(".CardIds").parents("span"), function (index, ele) {
                if ($(ele).hasClass("checked")) {
                    postData.CardIds.push($(ele).find("input").val())
                }
            });
            $.each($(".Weeks").parents("span"), function (index, ele) {
                if ($(ele).hasClass("checked")) {
                    postData.Weeks.push($(ele).find("input").val())
                }
            });           

            $.ajax({
                type: "POST",
                data: postData,
                url: "/HGY/SaveCWG",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                window.location.reload()
                            }
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });

        });
        $(".chongzhi").click(function () {
            $("input[type='checkbox']").parents("span").removeClass("checked");
            $("input[type='number']").val(0)
        })
    }
    return {
        init: init
    }
}();