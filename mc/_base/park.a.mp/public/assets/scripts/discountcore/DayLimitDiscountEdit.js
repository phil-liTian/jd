var Edit = function () {
    var form = $('#formEdit');

    var handleForm = function () {


        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        var rules = {
            CouponAmount: {
                required: true,
                number: true
            },
            ProBonusAmount: {
                required: true,
                digits: true
            },
        };
        var messages = {
            CouponAmount: {
                required: "项目停车券每日限制不能为空",
                number: "请输入正确的格式"
            },
            ProBonusAmount: {
                required: "积分Pro每日限制不能为空",
                digits: "请输入正确的格式"
            },
        };

        console.log(rules);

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

        jQuery.validator.addMethod("CouponAmount", function (value, element) {
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            return reg.test(value);
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("ProBonusAmount", function (value, element) {
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            return reg.test(value);
        }, "请输入大于0的数字");

        $('#btnSave').click(function () {
            postData();
        });
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //项目补贴权益
            formData.DayLimitSets = {}
            formData.DayLimitSets.CouponAmount = $("#CouponAmount").val() * 100;
            formData.DayLimitSets.ProBonusAmount = $("#ProBonusAmount").val() * 100;

            var formDataObj = {
                ID: formData.ID,
                MallID: formData.MallID,
                ParkID: formData.ParkID,
                DayLimitSets: formData.DayLimitSets
            }

            var postData = {
                formData: JSON.stringify(formDataObj)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DayLimitDiscountEditSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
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