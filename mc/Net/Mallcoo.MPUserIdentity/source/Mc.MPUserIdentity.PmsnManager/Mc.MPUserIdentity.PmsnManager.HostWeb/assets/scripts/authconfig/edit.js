var Edit = function () {
    var form = $('#formInfo');

    var postData = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            formJson.AuthOrgType = $("#selAuthOrgType").val();
            formJson.IsAutoLogOut = $("#checkIsAutoLogOut").is(":checked");
            formJson.AutoLogOutMinute = formJson.IsAutoLogOut ? $("#txtAutoLogOutMinute").val() : null;
            formJson.IsAuth = $("#checkIsAuth").is(":checked");
            formJson.MallID = $("#selMallID").val();
            formJson.MallName = $("#selMallID option:checked").attr("mallname");
            formJson.GroupID = $("#selGroupID").val();
            formJson.GroupName = $("#selGroupID option:checked").attr("groupname");
            formJson.AuthType = formJson.IsAuth ? formJson.AuthType : 0;
            formJson.IsForceModifyPassword = $("#checkIsForceModifyPassword").is(":checked");
            if (formJson.HasAppointUser == 1) {
                var userNames = $("#checkAppointUserName").val();
                if (!userNames || userNames == "") {
                    $('#modal_tip_body').html('请输入指定的用户!');
                    $('#modal_tip').modal('show');
                    return;
                }
                formJson.AppointUserName = userNames;
            } else {
                formJson.AppointUserName = "";
            }
            formJson.ModifyValidDays = formJson.IsForceModifyPassword ? $("#txtModifyValidDays").val() : null;
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: JSON.stringify(formJson),
                url: "/AuthConfig/PostEdit",
                contentType: "application/json",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        $('#modal_tip_body').html(res.code == 1 ? "保存成功！" : res.message);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            if (res.code == 1) {
                                window.location.href = "/AuthConfig/List";
                            }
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
    };

    var changeOrgType = function (isclear) {
        if ($("#selAuthOrgType").val() == "1") {
            $("#divMallID").hide();
            $("#selMallID").rules("remove");

            $("#divGroupID").show();
            $("#selGroupID").rules("add", { required: true, messages: { required: "请选择集团" } });
        } else {
            $("#divGroupID").hide();
            $("#selGroupID").rules("remove");

            $("#divMallID").show();
            $("#selMallID").rules("add", { required: true, messages: { required: "请选择商场" } });
        }
        if (isclear) {
            $("#selMallID").val(0);
            $("#selMallID").select2();
            $("#selGroupID").val(0);
            $("#selGroupID").select2();
        }
    };

    var isAuthChange = function () {
        var checked = $("#checkIsAuth").is(":checked");
        if (checked) {
            $("#divAutoType").show();
        } else {
            $("#divAutoType").hide();
        }
    };

    var isAutoLogOutChange = function () {
        var checked = $("#checkIsAutoLogOut").is(":checked");
        if (checked) {
            $("#divAutoLogOutMinute").show();
            $("#txtAutoLogOutMinute").rules("add", { required: true, messages: { required: "请输入闲置退出时长" } });
        } else {
            $("#divAutoLogOutMinute").hide();
            $("#txtAutoLogOutMinute").rules("remove");
        }
    };

    //强制修改密码值判断
    var isForceModifyPasswordChange = function () {
        var checked = $("#checkIsForceModifyPassword").is(":checked");
        if (checked) {
            $("#divModifyValidDays").show();
            $("#txtModifyValidDays").rules("add", { required: true, messages: { required: "请输入密码周期天数" } });
        } else {
            $("#divModifyValidDays").hide();
            $("#txtModifyValidDays").rules("remove");
        }
    };
    var isForceAppointUserNameChange = function () {
        var has = $('input[name=HasAppointUser]:checked').val();
        if (has == 1) {
            $("#checkAppointUserName").show();
            $("#checkAppointUserName").rules("add", { required: true, messages: { required: "请输入指定的用户" } });
        } else {
            $("#checkAppointUserName").hide();
            $("#checkAppointUserName").rules("remove");
        }
    };
    var handleForm = function () {
        //form验证事件绑定
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                GroupID: { required: true },
                AutoLogOutMinute: { required: true },
                ModifyValidDays: { required: true }

            },

            messages: {
                GroupID: { required: "请选择所属集团" },
                AutoLogOutMinute: { required: "请设置时长" },
                ModifyValidDays: { required: "请设置密码更新周期" }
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

        //保存事件绑定
        $('#btnSave').click(function () {
            postData();
        });

        //组织类型切换事件绑定
        $('#selAuthOrgType').change(function () {
            changeOrgType(true);
        });
        //二次验证切换事件绑定
        $("#checkIsAuth").change(function () {
            isAuthChange();
        });
        //闲置自动退出切换事件绑定
        $("#checkIsAutoLogOut").change(function () {
            isAutoLogOutChange();
        });
        //强制修改密码事件绑定
        $("#checkIsForceModifyPassword").change(function () {
            isForceModifyPasswordChange();
        });
        //强制修改密码事件绑定
        $("#checkHasAppointUser").change(function () {
            isForceAppointUserNameChange();
        });
        //初始化显示
        changeOrgType(false);
        isAuthChange();
        isAutoLogOutChange();
        isForceModifyPasswordChange();
        isForceAppointUserNameChange();
    }

    return {
        init: function () {
            handleForm();
        }
    };
}();