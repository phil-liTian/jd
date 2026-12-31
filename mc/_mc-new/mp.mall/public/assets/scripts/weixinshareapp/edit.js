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
            App.showTips('请选择项目！');
            _isPosting = false;
            return;
        }
        if (postData.AppMallID <= 0) {
            App.showTips('请选择公众号所在项目！');
            _isPosting = false;
            return;
        }

        $.ajax({
            type: "POST",
            url: "/WeixinShareApp/DoEdit",
            dataType: 'json',
            data: postData,
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                    if (res.success) {
                        window.location.href = "/WeixinShareApp/WeixinShareAppList/";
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

    var getOpts = function(){
        var mids = $("#ProjectConfigID").find("option:selected").attr("mids");
        var jsonmids = JSON.parse(mids);//所有mallid对象
        var allopts = $($("#hidRaw").val());
        var prjMallOps = [];
        allopts.each(function (index, item) {
            if (!$(this).val()) {
                return true;
            }
            var aIndex = $.inArray(parseInt($(this).val()), jsonmids);
            if (aIndex >= 0) {
                prjMallOps.push(item);
            }
        });

        return prjMallOps;
    }
    var resetOpts = function (type, prjMallOps) {
        var strID = type == 1 ? "#MallID" : "#AppMallID";
        $("" + strID + " option:not(:eq(0))").remove();
        $(strID).append(prjMallOps);
        $(strID).data('select2').val([""]);
    }

    var handleEdit = function () {
        $("#btnSave").click(function () {
            doEdit();
        });

        $("#ProjectConfigID").change(function () {
            var prjMallOps = $(this).val() ? getOpts() : [];
            var prjMallOps2 = $(this).val() ? getOpts() : [];

            resetOpts(2, prjMallOps2);
            resetOpts(1, prjMallOps);
        });
    };

    return {
        init: function () {
            handleEdit();
        },

    }
}();