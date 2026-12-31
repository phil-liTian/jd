var Edit = function () {
    var form = $('#formConfig');
    var indexNum = 100;
    //新增、编辑
    var postData = function () {
        form = $('#formConfig');
        var pageContent = $('#formConfig');

        if (form.validate().form()) {
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();
            if (formData.MallGroupingList != "" && formData.MallGroupingList != undefined) {
                formData.MallGroupingList = formData.MallGroupingList.split(",");
            }
            $.ajax({
                type: "POST",
                data: "&postData=" + encodeURIComponent(JSON.stringify(formData)),
                url: "/api/user/OutSource/DoMcReceiptPersonnel",
                success: function (res) {
                    if (res.success == true) {
                        App.showTips("提交成功！", 3000, function () {
                            App.unblockUI(pageContent);
                            window.location.reload();
                        });
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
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
                Account: {
                    required: true
                },
                Name: {
                    required: true
                }
            },

            messages: {
                Account: {
                    required: "审核人员账号不能为空"
                },
                Name: {
                    required: "审核人员姓名不能为空"
                }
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

        //通过
        $('#btnSave').click(function () {
            postData();
        });

    };

    return {
        init: function () {
            handleEdit();
        }
    };
}();