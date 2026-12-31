var Edit = function () {
    var folder = "mc";

    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                console.log("flag=false");
                return flag;
            }
        });
        return flag;
    }

    var form = $('#form');

    // -----享道出行-----
    var xdcx = {
        postData: function () {
            if (form.validate().form()) {
                var pageContent = $('.form');
                App.blockUI(pageContent, false);

                // 表单数据
                var formData = form.serializeObject();
                var postData = { formData: JSON.stringify(formData) };
                console.log(postData);
                //return true;
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: mpGlobalUtils.createRequestPath("/DiscountManage/XDCXRightCofingSetSave"),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res != "") {
                            App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                                window.location.reload();
                            });
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('保存失败，请重试!');
                    }
                });
            }
        },

        handle: function () {

            var error = $('.alert-danger', form);
            var success = $('.alert-success', form);

            form.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input
                ignore: "",
                rules: {
                    NewUserName: {
                        required: true,
                    },
                    NewUserDesc: {
                        required: true
                    },
                    NewUserRightsID: {
                        required: true
                    },
                    OldUserName: {
                        required: true,
                    },
                    OldUserDesc: {
                        required: true
                    },
                    OldUserRightsID: {
                        required: true
                    },
                    AppId: {
                        required: true,
                    },
                    Path: {
                        required: true
                    },
                },
                messages: {
                    NewUserName: {
                        required: "请输入",
                    },
                    NewUserDesc: {
                        required: "请输入",
                    },
                    NewUserRightsID: {
                        required: "请输入",
                    },
                    OldUserName: {
                        required: "请输入",
                    },
                    OldUserDesc: {
                        required: "请输入",
                    },
                    OldUserRightsID: {
                        required: "请输入",
                    },
                    AppId: {
                        required: "请输入",
                    },
                    Path: {
                        required: "请输入",
                    },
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

        }
    }
    // -----享道出行 end-----

    //初始化数据
    var handleEdit = function () {

        //保存数据
        $('#btnSave').click(function () {
            if (!verify()) {
                return;
            }
            //享道出行
            xdcx.postData();
        });

    }

    return {
        init: function () {
            handleEdit();
            xdcx.handle();
        }
    };
}();