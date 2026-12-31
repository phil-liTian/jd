var UpdatePassword = function () {
    var form = $('#formUpdatePwd');

    /* 判断当前操作系统 */
    var IsPC = function () {
        var userAgentInfo = navigator.userAgent;
        var Agents = ["Android", "iPhone",
            "SymbianOS", "Windows Phone",
            "iPad", "iPod"];
        var flag = true;
        for (var v = 0; v < Agents.length; v++) {
            if (userAgentInfo.indexOf(Agents[v]) > 0) {
                flag = false;
                break;
            }
        }
        return flag;
    };

    //保存密码
    var postData = function () {
        //if (form.validate().form()) {
        var oldPwd = $("#OldPassword").val();
        var pwd = $("#Password").val();
        var confirmPwd = $("#ConfirmPassword").val();

        if (oldPwd.replace(/\s/g, "") == "") {
            $('#modal_tip_body').html("旧密码不能为空！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        if (pwd.replace(/\s/g, "") == "") {
            $('#modal_tip_body').html("密码不能为空！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        if (confirmPwd.replace(/\s/g, "") == "") {
            $('#modal_tip_body').html("确认密码不能为空！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        if (pwd.length < 8) {
            $('#modal_tip_body').html("密码长度不能少于8位！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        if (pwd.length > 16) {
            $('#modal_tip_body').html("密码不能大于十六位！");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000);
            return false;
        }
        var regu2 = /^(?![^a-z]+$)(?![^A-Z]+$)(?!\D+$).{6,}$/;
        if (!regu2.test(pwd)) {
            $('#modal_tip_body').html("密码必须包含数字和大小写字母(字符A-Z, a-z, 0-9)");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        if (oldPwd == pwd) {
            $('#modal_tip_body').html("密码与旧密码不能相同");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        if (confirmPwd != pwd) {
            $('#modal_tip_body').html("密码与确认密码必须一致");
            $('#modal_tip').modal('show');
            setTimeout(function () {
                $('#modal_tip').modal('hide');
            }, 2000)
            return false;
        }

        var rqData = {
            oldPwd: oldPwd,
            pwd: pwd,
            isPersistent: $("#hidIsPersistent").val() == "1" ? true : false,
            isFirst: $("#hidIsFirst").val() == "1" ? true : false
        }

        var pageContent = $('form');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Home/PostUpdatePassword",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    var message = res.success ? "密码修改成功！" : res.err;

                    //setTimeout(function () {
                    //    //$('#modal_tip').modal('hide');
                    //    if (message = res.success) {
                    //        //判断是电脑端还是手机端 如果是手机端跳转到手机端页面否则跳转到电脑端页面
                    //        if (IsPC()) {
                    //            window.location.href = "/Home/ConfirmMPInfo?callbackUrl=" + encodeURIComponent($("#callbackUrl").val());
                    //        } else {
                    //            window.location.href = "/Home/ConfirmInfo?callbackUrl=" + encodeURIComponent($("#callbackUrl").val());
                    //        }
                    //    }
                    //}, 3000)

                    if (res.success) {
                        //20200325增加强制修改密码策略 进入此处 分两种情况 首次登录修改密码或者强制修改密码
                        if ($("#hidIsForceModifyPW").val() == "1") {
                            //强制修改密码后直接跳转到进入页面，不需要跳转到确认页面
                            window.location.href = safeUrl($("#callbackUrl").val().replace("cn/user", "cn/#user"));
                        }
                        else {
                            //判断是电脑端还是手机端 如果是手机端跳转到手机端页面否则跳转到电脑端页面
                            if (IsPC()) {
                                window.location.href = "/Home/ConfirmMPInfo?callbackUrl=" + encodeURIComponent($("#callbackUrl").val().replace("cn/user", "cn/#user"));
                            } else if ($("#hidIsFirst").val() == "1") {
                                window.location.href = "/Home/ConfirmInfo?callbackUrl=" + encodeURIComponent($("#callbackUrl").val().replace("cn/user", "cn/#user"));
                            } else {
                                window.location.href = safeUrl($("#callbackUrl").val().replace("cn/user", "cn/#user"));
                            }
                        }
                    } else {
                        $('#modal_tip_body').html(message);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                        }, 3000);
                    }
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
        //}
        //return false;
    }

    var handleForm = function () {
        //var error = $('.alert-danger', form);
        //var success = $('.alert-success', form);

        //form.validate({
        //    errorElement: 'span', //default input error message container
        //    errorClass: 'help-inline', // default input error message class
        //    focusInvalid: false, // do not focus the last invalid input
        //    ignore: "",
        //    rules: {
        //        OldPassword: {
        //            minlength: 6,
        //            required: true
        //        },
        //        Password: {
        //            comparePasswordDiff: true,
        //            required: true,
        //            minlength: 6,
        //            comparePassword: true
        //        },
        //        ConfirmPassword: {
        //            equalTo: "#Password",
        //            required: true,
        //            minlength: 6,
        //            comparePassword: true
        //        }
        //    },

        //    messages: {
        //        OldPassword: {
        //            required: "请填写旧密码",
        //            minlength: "密码不得小于6位"
        //        },
        //        Password: {
        //            comparePasswordDiff: "新密码不能和旧密码相同",
        //            required: "请填写新密码",
        //            minlength: "密码长度不得小于6位",
        //            comparePassword: "密码必须包含数字和字母"
        //        },
        //        ConfirmPassword: {
        //            required: "请填写确认密码",
        //            equalTo: "两次输入的新密码不同",
        //            minlength: "密码长度不得小于6位",
        //            comparePassword: "密码必须包含数字和字母"
        //        }
        //    },

        //    invalidHandler: function (event, validator) { //display error alert on form submit              
        //        success.hide();
        //        error.show();
        //        App.scrollTo(error, -200);
        //    },

        //    highlight: function (element) { // hightlight error inputs
        //        $(element)
        //            .closest('.form-group').addClass('has-error'); // set error class to the control group
        //    },

        //    unhighlight: function (element) { // revert the change done by hightlight
        //        $(element)
        //            .closest('.form-group').removeClass('has-error'); // set error class to the control group
        //    },

        //    success: function (label) {
        //        label
        //            .closest('.form-group').removeClass('has-error'); // set success class to the control group
        //    },

        //    submitHandler: function (form) {
        //        success.show();
        //        error.hide();
        //    }
        //});


        $('#btnSave').click(function () {
            postData();
        });

        $('.indexbd input').keypress(function (e) {
            if (e.which == 13) {
                e.preventDefault();
                postData();
            }
        });

        $('#resetbtn').click(function () {
            $("#OldPassword").val("");
            $("#Password").val("");
            $("#ConfirmPassword").val("");
        });

        var safeUrl = function (url) {
            var domain = document.domain;
            var env = "";
            if (domain.indexOf("mp-t.mallcoo.cn") >= 0) {
                env = "-t";
            } else if (domain.indexOf("mp-p.mallcoo.cn") >= 0) {
                env = "-p";
            }
            if (url.indexOf("mallcoo.cn") >= 0) {
                return url;
            } else {

                return "https://mp" + env + ".mallcoo.cn/a/commpage/nosafe?callbackurl=" + encodeURIComponent(url);
            }
        }

        ////新密码修改规则
        //jQuery.validator.addMethod("comparePassword", function (value, element) {
        //    //必须包含有数字和字母
        //    var regu2 = /^(?![^a-zA-Z]+$)(?!\D+$).{6,}$/;
        //    // var regu2 = /^(?=.*[a-zA-Z]+)(?=.*[0-9]+)[a-zA-Z0-9]+$/;
        //    if (regu2.test(value)) {
        //        return true;
        //    } else { return false; }
        //}, "密码必须包含数字和字母(字符A-Z, a-z, 0-9)");

        ////新密码和旧密码不能相同
        //jQuery.validator.addMethod("comparePasswordDiff", function (value, element) {
        //    if ($("#Password").val() != $("#OldPassword").val()) {
        //        return true;
        //    }
        //    else { return false; }
        //}, "新密码不能和旧密码相同");
    }


    return {
        //main function to initiate the module
        init: function () {
            handleForm();
        }
    };

}();