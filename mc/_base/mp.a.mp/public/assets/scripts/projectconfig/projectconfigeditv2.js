var Edit = function () {
    var form = $('#formGroupConfig');

    //保存
    var saveMallGroup = function () {
        if (form.validate().form()) {
            $.ajax({
                type: "POST",
                data: {
                    GroupID: $("#GroupID").val(),
                    GroupName: $("#Name").val(),
                    //CRMType: $(":radio[name='CRMType']:checked").val(),
                    ProjectType: $(":radio[name='ProjectType']:checked").val(),
                    PrivateCRMGroupID: $("#PrivateCRMGroupID").val(),
                    //GroupBonusType: getGroupBonusType(),
                    Desc: $("#Desc").val()
                },
                url: "/ProjectConfig/UpdateProjectConfigMallGroup",
                success: function (res) {
                    if (res !== null && res !== "") {
                        if (res.success) {
                            App.showTips(res.err,
                                2000,
                                function () {
                                    window.location.reload();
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
        var error = $('.alert-danger', form);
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
                    required: "请填写集团名称",
                    maxlength: "长度不超过30个字符"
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

        //$(".make-switch").bootstrapSwitch();

        $('#btnSave').click(function () {
            saveMallGroup();
        });
        $('#back').click(function () {
            window.location = "/ProjectConfig/ProjectConfigList";
        });
    };
    var changeGroupCRMType = function (obj) {
        var val = $(obj).val();
        if (val == 4 || val == 5) {
            $("#crmTypeBox").css("display", "block");
        }
        else {
            $("#PrivateCRMGroupID").val(0);
            $("#crmTypeBox").css("display", "none");
        }
        if (val == 5) {
            $("#bonusTypeBox").css("display", "block");
        }
        else {
            $("#bonusTypeBox").css("display", "none");
        }
    }
    var getGroupBonusType = function () {
        var crmType = $(":radio[name='CRMType']:checked").val();
        if (crmType == 5)
            return $(":radio[name='GroupBonusType']:checked").val();
        else
            return 0;
    }
    return {
        init: function () {
            handleForm();
        },
        changeGroupCRMType: changeGroupCRMType,
    };
}();

