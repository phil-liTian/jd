var TemplateEdit = function () {

    var postTemplate = function () {
        if ($('#formTemplateEdit').validate().form()) {
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            var postData = {};
            postData.ID = $("#hidID").val();

            if ($('#TemplateID').val() == "") {
                App.unblockUI(pageContent);
                alert("模板ID不能为空");
                return;
            }
            postData.TemplateID = $("#TemplateID").val();
            postData.OldTemplateID = $("#OldTemplateID").val();

            if ($('#Title').val() == "") {
                App.unblockUI(pageContent);
                alert("标题不能为空");
                return;
            }
            postData.Title = $("#Title").val();

            if ($('#TempContent').val() == "") {
                App.unblockUI(pageContent);
                alert("原始模板不能为空");
                return;
            }
            postData.TempContent = $("#TempContent").val();

            if ($('#Content').val() == "") {
                App.unblockUI(pageContent);
                alert("模板内容不能为空");
                return;
            }
            postData.Content = $("#Content").val();

            var similarTemplateID = false;
            if (postData.TemplateID == postData.OldTemplateID) {
                similarTemplateID = true;
            }
            var postDatas = {
                model: postData,
                similarTemplateID: similarTemplateID,
            };

            $.ajax({
                type: "POST",
                data: JSON.stringify(postDatas),
                contentType: "application/json; charset=utf-8",
                url: "/api/mp/Template/TemplateDoEdit",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res.m === 1) {
                        App.showTips("保存成功！", 1500, function () {
                            window.location.reload();
                        });
                    } else {
                        App.unblockUI(pageContent);
                        App.showTips(res.e || "保存失败", 2500);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips(res.e || "操作失败，请重试!", 2500);
                }
            });
        }
        return false;
    }


    var handleTemplateEdit = function () {
        var error = $('.alert-error', $('#formTemplateEdit'));
        var success = $('.alert-success', $('#formTemplateEdit'));

        $('#formTemplateEdit').validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: {
                    required: true
                },
                TemplateID: {
                    required: true
                },
                TempContent: {
                    required: true
                },
                Content: {
                    required: true
                }
            },

            messages: {
                Title: {
                    required: "请填写标题"
                },
                TemplateID: {
                    required: "请填写模板ID"
                },
                TempContent: {
                    required: "请填写原始模板内容"
                },
                Content: {
                    required: "请填写模板内容"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.help-inline').removeClass('ok'); // display OK icon
                $(element)
                    .closest('.control-group').removeClass('success').addClass('error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.control-group').removeClass('error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.controls'));
            },

            success: function (label) {
                label
                    .addClass('valid').addClass('help-inline ok') // mark the current input as valid and display OK icon
                    .closest('.control-group').removeClass('error').addClass('success'); // set success class to the control group
            },

            submitHandler: function (formTem) {
                success.show();
                error.hide();
            }
        });

    }

    return {
        init: function () {
            handleTemplateEdit();
        },
        postTemplate: postTemplate
    };

}();