
var _stopTimer = false;

$(function () {
    innit();

});
//post请求
var post = function () {
    form = $('#formSignature');
    var PublicKey = $("#PublicKey_text").val();
    var PrivateKey = $("#PrivateKey_text").val();
    var TimeStamp = $("#TimeStamp_text").val();
    var Request = $("#RequestBody_text").val();
    if (form.validate().form()) {
        var postData = {
            PublicKey: PublicKey,
            PrivateKey: PrivateKey,
            TimeStamp: TimeStamp,
            JsonData: Request,
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/Tool/PostSignature",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        $("#Sign_text").val(res.sign);
                    }
                    else {
                        $("#Sign_text").val(res.mess);
                    }
                }
            },
            error: function (res) {
                $("#Sign_text").val(res.statusText);
            }
        });
    }
}

//清除请求结果
var clearResult = function () {
    $("#Sign_text").val("");
}

//获取指定的时间戳并赋值
function NowTime() {
    //获取年月日
    var time = new Date();
    var year = time.getFullYear().toString();
    var month = check(time.getMonth() + 1).toString();
    var day = check(time.getDate()).toString();

    //获取时分秒
    var h = time.getHours();
    var m = time.getMinutes();
    var s = time.getSeconds();

    //检查是否小于10
    h = check(h);
    m = check(m);
    s = check(s);
    $("#TimeStamp_text").val(year + month + day + h + m + s);
}
//时间数字小于10，则在之前加个“0”补位。
function check(i) {
    var num;
    i < 10 ? num = "0" + i : num = i;
    return num;
}
NowTime();
$("#RequestBody_text").val("{}");
//初始化
var innit = function () {
    form = $('#formSignature');
    var error = $('.alert-danger', form);
    var success = $('.alert-success', form);

    //表单验证
    form.validate({
        errorElement: 'span', //default input error message container
        errorClass: 'help-block', // default input error message class
        focusInvalid: true, // do not focus the last invalid input
        ignore: "",
        rules: {
            PublicKey_text: {
                required: true
            },
            PrivateKey_text: {
                required: true
            },
            TimeStamp_text: {
                required: true,
            },
            RequestBody_text: {
                required: true,
            }
        },
        messages: {
            PublicKey_text: {
                required: "请输入公钥",
            },
            PrivateKey_text: {
                required: "请输入私钥",
            },
            TimeStamp_text: {
                required: "请输入时间戳",
            },
            RequestBody_text: {
                required: "请输入json格式入参",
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

}