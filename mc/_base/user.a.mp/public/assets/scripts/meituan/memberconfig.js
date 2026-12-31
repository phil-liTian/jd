var Edit = function () {
    var form = $('#formInfo');

    function doEdit() {
        var formData = form.serializeObject();
        var pageContent = $('form');
        formData.IsEnabled = $("#IsEnabled").is(":checked");
        formData.IsEnablePointAuth = $("#IsEnablePointAuth").is(":checked");
        
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(formData),
            dataType: "json",
            contentType:"application/json;charset=utf-8",
            url: "/api/user/Meituan/UpdateMemberCardConfig?mallID=" + $("#MallID").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        App.showTips(res.success ? "保存成功！" : res.Message, 1500, function () {
                            window.location.reload();
                        });
                    }
                    else {
                        App.showTips(res.Message, 5000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    function handleEdit() {

        var error1 = $('.alert-danger', form);
        var success1 = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success1.hide();
                error1.show();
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
                success1.show();
                error1.hide();
            }
        });

    }

    return {
        init: function () {
            handleEdit();
        },
        doEdit: doEdit
    };
}();