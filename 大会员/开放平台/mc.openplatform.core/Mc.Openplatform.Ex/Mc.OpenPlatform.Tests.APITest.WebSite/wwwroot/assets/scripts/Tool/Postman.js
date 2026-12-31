
var _stopTimer = false;

$(function () {
    innit();

    $('#collapse-btn').on('click', function () {
        $('#json').JSONView('collapse');
    });
    $('#expand-btn').on('click', function () {
        $('#json').JSONView('expand');
    });

    $('#toggle-btn').on('click', function () {
        $('#json').JSONView('toggle');
    });

    $('#toggle-level1-btn').on('click', function () {
        $('#json').JSONView('toggle', 1);
    });

    $('#toggle-level2-btn').on('click', function () {
        $('#json').JSONView('toggle', 2);
    });

});
//post请求
var postData = function () {
    form = $('#formPostman');
    var host = $("#host").val();
    var AppID = $("#AppID_text").val();
    var PublicKey = $("#PublicKey_text").val();
    var PrivateKey = $("#PrivateKey_text").val();
    var TimeStamp = $("#TimeStamp_text").val();
    var Request = $("#RequestBody_text").val();
    if (form.validate().form()) {
        var postData = {
            PostUrl: host,
            AppID: AppID,
            PublicKey: PublicKey,
            PrivateKey: PrivateKey,
            TimeStamp: TimeStamp,
            JsonData: Request,
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/Tool/PostAsync",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        $("#RequestHeader_text").val(res.data.RequestHeader);
                        var json = JSON.parse(res.data.ResponseBody);
                        $("#json").JSONView(json);
                        $("#json").css("height", "auto");
                    }
                    else {

                    }
                }
            },
            error: function (res) {
                var json = JSON.parse(res.messages);
                $("#json").JSONView(json);
            }
        });
    }
}

//清除请求结果
var clearResult = function () {
    $("#RequestHeader_text").val("");
    $("#json").html("");
    $("#json").css("height", "120px");
}

//获取指定的时间戳并赋值
function NowTime() {
    if (this._stopTimer == true) {
        clearInterval(interval);
        return;
    }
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

//定时器1s调用一次
var interval = setInterval("NowTime()", 1000);
$("#RequestBody_text").val("{}");

//清楚定时器
var clearInterval = function () {
    _stopTimer = true;
}


//初始化
var innit = function () {
    form = $('#formPostman');
    var error = $('.alert-danger', form);
    var success = $('.alert-success', form);

    //表单验证
    form.validate({
        errorElement: 'span', //default input error message container
        errorClass: 'help-block', // default input error message class
        focusInvalid: true, // do not focus the last invalid input
        ignore: "",
        rules: {
            host: {
                required: true,
            },
            AppID_text: {
                required: true,
            },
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
            host: {
                required: "请输入接口完整地址",
            },
            AppID_text: {
                required: "请输入AppID",
            },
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