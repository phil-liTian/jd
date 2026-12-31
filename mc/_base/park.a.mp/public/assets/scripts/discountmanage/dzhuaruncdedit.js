var Edit = function () {
    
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
        return flag;
    }
    
    var form = $('#cardfieldform');

    // 新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //券规则配置
            formData.DayTopType = $("input[name='DayTopMinRadio']:checked").val();
            
            var postData = { formData: JSON.stringify(formData) };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/PostHuaRunCDEdit"),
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
    
    //初始化数据
    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                DayTopMin: {
                    //required: true,
                    //digits: true,
                    min: 0,
                    number: true,
                    UseNumberCheck: true,
                },
                //ConsumAmountNotMember: {
                //    required: true,
                //    //digits: true,
                //    min: 0,
                //    number: true,
                //    NumberIntCheck: true,
                //},
                //DisountMinNotMember: {
                //    required: true,
                //    //digits: true,
                //    min: 0,
                //    number: true,
                //    NumberIntCheck: true,
                //},
            },
            messages: {
                DayTopMin: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    UseNumberCheck: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    number: "请输入大于0的数字",
                },
                //ConsumAmountNotMember: {
                //    NumberIntCheck: "请输入大于0的整数",
                //    required: "请输入大于0的数字",
                //    //digits: "请输入大于0的整数",
                //    min: "请输入大于0的整数",
                //    number: "请输入大于0的数字",
                //},
                //DisountMinNotMember: {
                //    NumberIntCheck: "请输入大于0的整数",
                //    required: "请输入大于0的数字",
                //    //digits: "请输入大于0的整数",
                //    min: "请输入大于0的数字",
                //    number: "请输入大于0的数字",
                //},
            },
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

        jQuery.validator.addMethod("UseNumberCheck", function (value, element) {
            var reg = /^[1-9]{1,}[0-9]{0,}$/;//请输入大于0的数字
            if ($("input[name='DayTopType']:checked").val() == 0 && value > 0 && !reg.test(value))
                return false;
            return true;
        }, "请输入大于0的数字");

        jQuery.validator.addMethod("NumberCheck", function (value, element) {
            var reg = /^(([0-9]+\.[0-9]{1,2})|([1-9]+[0-9]*))$/;//请输入大于0的数字
            if (value > 0 && !reg.test(value))
                return false;
            return true;
        }, "最多保留2位小数");


        jQuery.validator.addMethod("NumberIntCheck", function (value, element) {
            var reg = /^[1-9]{1,}[0-9]{0,}$/;//请输入大于0的数字
            if (value > 0 && !reg.test(value))
                return false;
            if (value == 0)
                return false;
            return true;
        }, "请输入大于0的数字");

        $('#btnSave').click(function () {
            if (!verify()) {
                return;
            }
            postData();
        });

    }

    return {
        init: function () {
            handleEdit();

        }
    };
}();