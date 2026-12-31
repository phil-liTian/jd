var Password = function () {
    var form = $('#formSetPwd');
    var checkPasswordKey = ["mall"];
    var successiveStr = [
        "qwe", "wer", "ert", "rty", "tyu", "yui", "uio", "iop",
        "ewq", "rew", "tre", "ytr", "uyt", "iuy", "oui", "poi",
        "asd", "sdf", "dfg", "fgh", "ghj", "hjk", "jkl",
        "dsa", "fds", "gfd", "hgf", "jhg", "kjh", "lkj",
        "zxc", "xcv", "cvb", "vbn", 'bnm',
        "cxz", "vcx", "bvc", "nbv", 'mnb',
        "qaz", "wsx", "edc", "rfv", "tgb", "yhn", "ujm",
        "zaq", "xsw", "cde", "vfr", "bgt", "nhy", "mju",
        "zse", "xdr", "cft", "vgy", "bhu", "nji", "mko",
        "esz", "rdx", "tfc", "ygv", "uhb", "ijn", "okm"
    ]
    //保存密码
    var postData = function () {
        if (form.validate().form()) {
            oldPwd = CryptoJS.secret($("#oldPwd").val()).toString();
            pwd = CryptoJS.secret($("#txtPwd2").val()).toString();
            var rqData = "oldPwd=" + oldPwd;
            rqData += "&pwd=" + pwd;

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Account/PostPassword",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err);
                        setTimeout(function () {
                            window.location.reload();
                        }, 2000);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
    }
    function getpasswordKeyWord() {
        $.ajax({
            type: "POST",
            url: "/Account/GetPasswordKey",
            success: function (res) {
                if (res && res.m == 1) {
                    checkPasswordKey = res.d
                }
            },
            error: function (res) {

            }
        });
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
                oldPwd: {
                    required: true
                },
                Pwd1: {
                    required: true,
                    minlength: 8,
                    maxlength: 32,
                    spacePassword: true,
                    comparePasswordDiff: true,
                    regexPassword: true,
                    successivePassword: true,
                    namePassword: true,
                    keyPassword: true,
                    repeatPassword: true
                },
                Pwd2: {
                    equalTo: "#txtPwd1",
                    required: true,
                    minlength: 8,
                    maxlength: 32,
                    spacePassword: true,
                    comparePasswordDiff: true,
                    regexPassword: true,
                    successivePassword: true,
                    namePassword: true,
                    keyPassword: true,
                    //repeatPassword: true
                }
            },

            messages: {
                oldPwd: {
                    required: "请填写旧密码",
                },
                Pwd1: {
                    comparePasswordDiff: "新密码不能和旧密码相同",
                    required: "请填写新密码",
                    minlength: "密码长度不得小于8位",
                    maxlength: "密码长度不得大于32位",
                    spacePassword: "密码不能包含空格",
                    regexPassword: "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合",
                    successivePassword: "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串",
                    namePassword: "不能使用您的用户名作为密码的全部或一部分",
                    keyPassword: "密码中不能包含mallcoo、mall等有特殊意义的字符串",
                    repeatPassword: "修改密码不能与之前五次密码重复"
                },
                Pwd2: {
                    comparePasswordDiff: "新密码不能和旧密码相同",
                    required: "请填写确认密码",
                    equalTo: "两次输入的新密码不同",
                    minlength: "密码长度不得小于8位",
                    maxlength: "密码长度不得大于32位",
                    spacePassword: "密码不能包含空格",
                    regexPassword: "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合",
                    successivePassword: "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串",
                    namePassword: "不能使用您的用户名作为密码的全部或一部分",
                    keyPassword: "密码中不能包含mallcoo、mall等有特殊意义的字符串",
                    //repeatPassword: "修改密码不能与之前五次密码重复"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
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

        //保存密码修改
        $('#btnSave').click(function () {
            postData();
        });
        //验证输入的密码是否包含空格
        jQuery.validator.addMethod("spacePassword", function (password) {
            if (password.indexOf(' ') < 0) {
                return true;
            }
            return false;
        }, "密码不得包含空格");

        //新密码和旧密码不能相同
        jQuery.validator.addMethod("comparePasswordDiff", function (value, element) {
            if ($("#txtPwd1").val() != $("#oldPwd").val()) {
                return true;
            }
            else { return false; }
        }, "新密码不能和旧密码相同");

        //验证输入的密码规则
        jQuery.validator.addMethod("regexPassword", function (password) {
            //必须包含有数字、大小写字母、特殊符号
            var regu2 = /^(?=.*[0-9].*)(?=.*[A-Z].*)(?=.*[a-z].*)(?=.*[`~!@#$%^&*()_\-+=<>.?:"{}].*)/
            if (regu2.test(password)) {
                return true;
            } else { return false; }
        }, "密码必须是同时包含大写字母、小写字母、数字和特殊符号等四种字符的组合");

        //验证输入是否连续字符
        jQuery.validator.addMethod("successivePassword", function (password) {
            var arr = password.split('');
            var flag = true;
            var lowerPassword = password.toLowerCase();
            if (successiveStr.length > 0) {
                for (var i = 0; i < successiveStr.length; i++) {
                    if (lowerPassword.indexOf(successiveStr[i]) >= 0) {
                        return false;
                    }
                }
            }

            for (var i = 1; i < arr.length - 1; i++) {
                var firstIndex = arr[i - 1].charCodeAt();
                var secondIndex = arr[i].charCodeAt();
                var thirdIndex = arr[i + 1].charCodeAt();
                if (firstIndex == secondIndex && secondIndex == thirdIndex) {
                    return false;
                }
                if ((thirdIndex - secondIndex == 1) && (secondIndex - firstIndex == 1)) {
                    return false;
                }
            }

            return flag;
        }, "密码中不能包含111、aaa、123、qwe等带有明显规律的字符串");

        //验证输入的密码是否包含用户名
        jQuery.validator.addMethod("namePassword", function (password) {
            password = password.toLowerCase();
            var name = $("#Name").val();
            if (name) {
                name = name.toLowerCase();
            }
            if (name && password.indexOf(name) >= 0) {
                return false;
            }
            else {
                return true;
            }
        }, "不能使用您的用户名作为密码的全部或一部分");

        //验证输入的密码是否包含定义的关键字
        jQuery.validator.addMethod("keyPassword", function (password) {
            password = password.toLowerCase();
            var success = true;
            for (var i = 0; i < checkPasswordKey.length; i++) {
                if (password.indexOf(checkPasswordKey[i]) >= 0) {
                    return false;
                }
            }
            return success;

        }, "密码中不能包含mallcoo、mall等有特殊意义的字符串");

        //验证输入的密码是否重复
        jQuery.validator.addMethod("repeatPassword", function (password) {
            var repeat = false;
            var md5pwd = CryptoJS.secret(password).toString();
            $.ajax({
                type: "POST",
                async: false,
                url: "/Account/CheckPasswordRepeat?pwd=" + md5pwd,
                success: function (res) {
                    if (res && res.m == 1) {
                        repeat = !res.d;
                    }
                },
                error: function (res) {
                }
            });
            return repeat;
        }, "修改密码不能与之前五次密码重复");
    }

    return {
        init: function () {
            handleForm();
            getpasswordKeyWord();
        }
    };
}();