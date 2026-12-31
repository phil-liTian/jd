var Edit = function () {
    var form = $('#form');

    //保存
    var saveSettings = function () {
        if (form.validate().form()) {
            var formJson = form.serializeObject();
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/ProjectConfig/DoSaveAppVsersion",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.err, 1500, function () {

                            });
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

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
                AppDataSource: {
                    required: true
                },
                AppInfoID: {
                    required: true
                },
                ProjectAPPID: {
                    required: true
                },
                Version: {
                    required: true,
                    digits: true
                },
                VersionName: {
                    required: true
                },
                Content: {
                    required: true
                },
                MinVersion: {
                    required: true,
                    digits: true
                },
                MinVersionName: {
                    required: true
                },
                MinContent: {
                    required: true
                },
                ApkName: {
                    required: true
                },
                URL: {
                    required: true,
                    url: true
                }
            },

            messages: {
                AppDataSource: {
                    required: "请选择数据来源"
                },
                AppInfoID: {
                    required: "请选择App"
                },
                ProjectAPPID: {
                    required: "请选择App信息配置名称"
                },
                Version: {
                    required: "请输入版本号",
                    digits: "请输入正确的版本号"
                },
                VersionName: {
                    required: "请输入版本名称"
                },
                Content: {
                    required: "请输入升级内容",
                },
                MinVersion: {
                    required: "请输入最小版本号",
                    digits: "请输入正确的最小版本号"
                },
                MinVersionName: {
                    required: "请输入最小版本名称"
                },
                MinContent: {
                    required: "请输入最小版本升级内容",
                },
                ApkName: {
                    required: "请输入应用名称",
                },
                URL: {
                    required: "请输入下载地址",
                    url: "请输入正确的下载地址"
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

        $('#btnSave').click(function () {
            saveSettings();
        });


    }

    return {
        init: function () {
            handleForm();
        },
    };
}();