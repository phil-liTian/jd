var BounsWithMobile = function () {


    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                return flag;
            }
        });
        console.log("verify flag=" + flag);
        return flag;
    }

    var form = $('#formParkFee');

    // 新增、编辑
    var postData = function () {
        //if (form.validate().form()) {
        var pageContent = $('.form');
        // 表单数据
        var formData = form.serializeObject();

        var mallID = $("#mallID").val();
        var ParkID = $("#ParkID").val();

        var flag = true;

        var IsLimit = formData.IsLimit == "on"
        var LimitValue = 0;
        var LimitType = 0;
        var errMsg = "";
        if (IsLimit) {
            var LimitType = $("#LimitType").val();
            if (LimitType == 0) {
                App.showTips("请选择限制周期", 4000);
                return false;
            }
            var LimitValue = $("#LimitValue").val();
            var reg1 = /^[1-9]+[0-9]*$/;//请输入大于0的整数
            if (LimitValue == "") {
                errMsg += "限制数必填|";
                App.showTips(errMsg, 4000);
                return
            }
            else if (!reg1.test(LimitValue)) {
                errMsg += "限制数请输入大于0的整数|";
                App.showTips(errMsg, 4000);
                return
            }
        }

        App.blockUI(pageContent, false);
        var formDataT = {
            ID: $("#id").val(),
            mallID: mallID,
            ParkID: ParkID,
            IsLimit: IsLimit,
            LimitType: LimitType,
            LimitValue: LimitValue
        };
        var postData = {
            formData: JSON.stringify(formDataT),
        };
        console.log(postData);
        //App.unblockUI(pageContent);
        //return true;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/DiscountManage/DoBounsWithMobile",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        //window.location.reload();
                        location.href = "/ParkExtend/List" + location.search;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    }

    //初始化数据
    var handleEdit = function () {

        $('#btnSave').click(function () {
            //if (!verify()) {
            //    return;
            //}
            postData();
        });

        $("#IsLimit-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#IsLimitUnit").show();
            } else {
                $("#IsLimitUnit").hide();
            }
        });
    }

    return {
        init: function () {
            handleEdit();
        },
    };
}();
