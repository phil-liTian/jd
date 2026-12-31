var Clone = function () {

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }

    var cloneConfig = function (obj) {
        $obj = $(obj);
        var postData = $('#formClone').serializeObject();
        console.info(postData);
        if (isNullOrEmpty(postData.MallID)) {
            App.showTips("请选项目", 1500);
            return;
        }
        if (isNullOrEmpty(postData.Keyword)) {
            App.showTips("请输入关键key", 1500);
            return;
        }
        if (isNullOrEmpty(postData.ToMid)) {
            App.showTips("请输入待克隆的项目", 1500);
            return;
        }
        $obj.attr('disabled','');
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallExtentionConfig/CloneConfig",
            success: function (res) {
                if (res.m == 1) {
                    App.showTips("保存成功", 800, function () {
                        setTimeout(function () { window.location.href = "/MallExtentionConfig/list" }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                    $obj.removeAttr('disabled');
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
                $obj.removeAttr('disabled');
            }
        });
    }

    return {
        init: function () {

        },
        cloneConfig: cloneConfig
    };
}();
