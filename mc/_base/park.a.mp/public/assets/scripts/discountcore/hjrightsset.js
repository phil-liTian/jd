var Edit = function () {
    var form = $('#formEdit');

    var handleForm = function () {


        var rules = {
        };
        var messages = {
        };

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: rules,
            messages: messages,
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });


        $('#btnSave').click(function () {

            if ($("input[name='IsLimitMemberRight']:checked").val() == 0) {
                var value = $("#LimitMemberRightCount").val();
                var regResult = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(value);
                if (!regResult) {
                    var tipString = "【会员权益使用次数】请输入大于0的数字"
                    App.showTips(tipString, 3000);
                    return
                }
            }
            if ($("input[name='IsLimitBonus']:checked").val() == 0) {
                var value = $("#LimitMemberRightCount").val();
                var regResult = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(value);
                if (!regResult) {
                    var tipString = "【积分pro使用次数】请输入大于0的数字"
                    App.showTips(tipString, 3000);
                    return
                }
            }
            if ($("input[name='IsLimitMemberCount']:checked").val() == 0) {
                var value = $("#DayLimitCount").val();
                var value1 = $("#DayLimitCount").val();
                var regResult = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(value);
                var regResult1 = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(value1);
                if (!regResult || !regResult1) {
                    var tipString = "【车辆使用次数】请输入大于0的数字"
                    App.showTips(tipString, 3000);
                    return
                }
            }
            postData();
        });

        $("#btnPlateNoSave").click(function () {
            var plateNo = $("#plateNo").val();
            if (!!plateNo) {
                limitFix(plateNo);
            } else {
                var tipString = "【车辆号】不能为空"
                App.showTips(tipString, 3000);
                return
            }

        });
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            var limit = false;
            // 会员权益使用次数
            limit = $("input[name='IsLimitMemberRight']:checked").val() == 0;
            formData.IsLimitMemberRight = limit;
            if (limit) {
                formData.LimitMemberRightCount = $("input[name='LimitMemberRightCount']").val();
            } else {
                formData.LimitMemberRightCount = 0;
            }
            // 积分pro使用次数
            limit = $("input[name='IsLimitBonus']:checked").val() == 0;
            formData.IsLimitBonus = limit;
            if (limit) {
                formData.LimitBonusCount = $("input[name='LimitBonusCount']").val();
            } else {
                formData.LimitBonusCount = 0;
            }
            //车辆使用次数
            limit = $("input[name='IsLimitMemberCount']:checked").val() == 0;
            formData.IsLimitMemberCount = limit;
            if (limit) {
                formData.DayLimitCount = $("input[name='DayLimitCount']").val();
                formData.MemberLimitCount = $("input[name='MemberLimitCount']").val();
            } else {
                formData.DayLimitCount = 0;
                formData.MemberLimitCount = 0;
            }

            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DoEditHJLimitRightSet"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.e == 'success') {
                        App.showTips(res.e == 'success' ? "保存成功！" : res.err, 1500, function () {
                            //window.location.reload();
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var limitFix = function (plateNo) {
        if (confirm("确认要清除车牌号【" + plateNo + "】的限制吗？")) {
            var mallID = $("#mallID").val();
            var parkID = $("#parkID").val();
            var postdata = {
                mallID: mallID,
                parkID: parkID,
                plateNo: plateNo
            };
            App.blockUI($(".form-body"), false);
            $.ajax({
                type: "POST",
                data: postdata,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/HJPlateNoLimitReset"),
                success: function (res) {
                    console.log(res);
                    if (res.success) {
                        App.showTips('操作成功!');
                    } else {
                        App.showTips('操作失败，请稍后重试!');
                    }
                    App.unblockUI($(".form-body"), false);
                },
                error: function (res) {
                }
            });
        }
    }

    return {
        init: function () {
            handleForm();
        }
    }
}();