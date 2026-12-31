var Edit = function () {
    var form = $('#formGroupBusinessPool');

    //保存
    var saveGroupProject = function () {
        if (form.validate().form()) {
            $.ajax({
                type: "POST",
                data: {
                    GroupID: $("#groupID").val(),
                    ProjectID: $("#projectID").val(),
                    Name: $("#Name").val(),
                    PrivateCRMMallID: $("#PrivateCRMMallID").val(),
                    MainID: $("#MainID").val(),
                    MemberBonusPoolID: $("#memberBonusPoolID").val(),
                    MemberPoolID: $("#memberPoolID").val(),
                    BonusPoolID: $("#bonusPoolID").val(),
                },
                url: "/ProjectConfig/InsertUpdateGroupProject",
                success: function (res) {
                    if (res !== null && res !== "") {
                        if (res.success) {
                            App.showTips(res.err,
                                2000,
                                function () {
                                    window.location = "/ProjectConfig/GroupProjectList?gId=" + $("#groupID").val();
                                });
                        } else {
                            App.showTips(res.err,
                                2000,
                                function () {

                                });
                        }
                    }
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    };
    //处理表单
    var handleForm = function () {
        /*var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 30
                }
            },

            messages: {
                Name: {
                    required: "请填写集团项目名称",
                    maxlength: "长度不超过30个字符"
                }
            },

            invalidHandler: function(event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function(element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function(element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function(label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function(form) {
                success.show();
                error.hide();
            }
        });
        */
        //$(".make-switch").bootstrapSwitch();

        $('#btnSave').click(function () {
            saveGroupProject();
        });
        $('#back').click(function () {
            window.location = "/ProjectConfig/GroupProjectList?gId=" + $("#groupID").val();
        });
    };
    return {
        init: function () {
            handleForm();
        }
    };
}();

