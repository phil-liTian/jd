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

            if ($("input[name='IsLimitPlate']:checked").val() == 0) {
                var value = $("#LimitPlateCount").val();
                var regResult = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/.test(value);
                if (!regResult) {
                    var tipString = "【每日最多使用】请输入大于0的数字"
                    App.showTips(tipString, 3000);
                    return
                }
            }
            postData();
        });
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            var PlateNoLimit = []
            var limit = false;
            var limitPre = ''
            // 停车券
            limitPre = '_CouponType'
            limit = $("input[name='IsLimitPlate" + limitPre + "']:checked").val() == 0;
            PlateNoLimit.push({
                IsLimitPlate: limit,
                LimitPlateCount: limit ? $("#LimitPlateCount" + limitPre).val() : 0,
                LimitType: 1
            });
            // 积分
            limitPre = '_BonusType'
            limit = $("input[name='IsLimitPlate" + limitPre + "']:checked").val() == 0;
            PlateNoLimit.push({
                IsLimitPlate: limit,
                LimitPlateCount: limit ? $("#LimitPlateCount" + limitPre).val() : 0,
                LimitType: 2
            });
            //积分pro
            limitPre = '_BonusProType'
            limit = $("input[name='IsLimitPlate" + limitPre + "']:checked").val() == 0;
            PlateNoLimit.push({
                IsLimitPlate: limit,
                LimitPlateCount: limit ? $("#LimitPlateCount" + limitPre).val() : 0,
                LimitType: 3
            });

            //停车优惠pro
            limitPre = '_MemberProType'
            limit = $("input[name='IsLimitPlate" + limitPre + "']:checked").val() == 0;
            PlateNoLimit.push({
                IsLimitPlate: limit,
                LimitPlateCount: limit ? $("#LimitPlateCount" + limitPre).val() : 0,
                LimitType: 4
            });
            formData.PlateNoLimit = PlateNoLimit;

            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DoEditLimitRightSet"),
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

    return {
        init: function () {
            handleForm();
        }
    }
}();