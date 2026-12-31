;
var Edit = function () {
    var _isPosting = false;//是否正在提交

    var doEdit = function () {
        if (_isPosting) {
            return;
        }
        _isPosting = true;

        var postData = $("#form").serializeObject();
        postData.MallID = $("#MallID").val();
        if (postData.MallID <= 0) {
            App.showTips('请选择商场！');
            _isPosting = false;
            return;
        }
       
        postData.MallName = "ceshi";

        $.ajax({
            type: "POST",
            url: "/Ics/SaveIcsAccount",
            dataType: 'json',
            data: postData,
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                    if (res.success) {
                        window.location.href = "/Ics/AccountList/";
                    }
                    _isPosting = false;
                });
            },
            error: function () {
                App.showTips('操作失败，请重试！');
                _isPosting = false;
            }
        })
    }


    var handleEdit = function () {
        $("#btnSave").click(function () {
            doEdit();
        });

    };

    return {
        init: function () {
            handleEdit();
        },

    }
}();