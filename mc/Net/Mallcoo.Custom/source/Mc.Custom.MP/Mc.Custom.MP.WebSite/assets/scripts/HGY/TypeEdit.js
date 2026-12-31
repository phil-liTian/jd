;
var Edit = function () {
    var form = $('#formCategory');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formData = form.serializeObject();
            var postData = {
                formData: JSON.stringify(formData)
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/HGY/DoTypeEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/HGY/TypeList?mallID=" + $("#mallID").val() + "&groupID=6";
                            }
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

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 20,
                },
                Order: {
                    digits: true
                }
            },

            messages: {
                Order: {
                    digits: "排序权重格式错误，请输入正整数或0"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $('#btnSave').click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleEdit();
        },
    };
}();