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
            MallAllowanceAmount: {
                required: true,
                number: true
            },
            MallAllowanceTime: {
                required: true,
                digits: true
            },
        };
        var messages = {
            MallAllowanceAmount: {
                required: "现金补贴不能为空",
                number: "请输入正确的格式"
            },
            MallAllowanceTime: {
                required: "免费停车时长不能为空",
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

        jQuery.validator.addMethod("validAmount", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            if (type == "Cash")
                return reg.test(value);
            return true;
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("validTime", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^[1-9]+[0-9]*$/;
            if (type == "Time")
                return reg.test(value);
            return true;
        }, "请输入大于0的整数");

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
            formData.MallAllowanceSetO = {}
            var MallAllowances = [];
            $("input[name='MallAllowanceTarget']:checked").each(function () {
                var MallAllowance = {};
                $this = $(this);
                $parent = $this.parents('.allowances');
                MallAllowance.MallAllowanceTarget = $this.val();
                MallAllowance.MallAllowanceType = $parent.find("input[name=\"" + $this.val() + "MallAllowanceType\"]:checked").val();
                MallAllowance.MallAllowanceAmount = parseInt(parseFloat($parent.find("input[name='MallAllowanceAmount']").val()) * 100);
                MallAllowance.MallAllowanceTime = $parent.find("input[name='MallAllowanceTime']").val();
                MallAllowances.push(MallAllowance);
            });
            formData.MallAllowanceSetO.MallAllowances = MallAllowances;

            //智选
            formData.MallAllowanceSetO.MallAllowanceIsIntellegent = formData.IsIntellegent == 'on'

            formData.MallAllowanceSetO.MallAllowanceFrequency = formData.MallAllowanceFrequency
            formData.MallAllowanceSetO.MallAllowanceStart = formData.MallAllowanceStart
            formData.MallAllowanceSetO.MallAllowanceEnd = formData.MallAllowanceEnd

            formData.MallAllowanceSetO.IsLimitPlate = $("input[name='IsLimitPlate']:checked").val() == 0;
            if (formData.MallAllowanceSetO.IsLimitPlate) {
                formData.MallAllowanceSetO.LimitPlateCount = $("#LimitPlateCount").val();
            } else {
                formData.MallAllowanceSetO.LimitPlateCount = 0;
            }

            var formDataObj = {
                ID: formData.ID,
                MallID: formData.MallID,
                ParkID: formData.ParkID,
                MallAllowanceSetO: formData.MallAllowanceSetO
            }

            var postData = {
                formData: JSON.stringify(formDataObj)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DZMallallowancesConfigSave"),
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
            $(".mallallowances .allowances").on("blur", "input", function () {
                if ($(this).val() == '') $(this).val(0);
            });
        }
    }
}();