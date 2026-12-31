var Edit = function () {
    var form = $('#formInfo');

    var postData = function () {
        if (form.validate().form()) {
            $("#MenuXML").val(editor.getValue());
            var formJson = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/Menu/PostEdit",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#modal_tip_body').html(res.success ? "保存成功！" : res.err);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 2000);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('保存失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
        return false;
    }

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                AppID: {
                    required: true,
                    XML:true
                }
               
            },

            messages: {
                AppID: {
                    required: "请填写AppID",
                    XML:"不正确的XML格式！"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.formerror'));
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

        isAdd = false;
    }

    return {
        init: function () {
            handleForm();
        }
    };
}();