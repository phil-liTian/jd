// defaults: (2, "$", ",", ".") 金额转换
Number.prototype.formatMoney = function (places, symbol, thousand, decimal) {
    places = !isNaN(places = Math.abs(places)) ? places : 2;
    symbol = symbol !== undefined ? symbol : "$";
    thousand = thousand || ",";
    decimal = decimal || ".";
    var number = this,
        negative = number < 0 ? "-" : "",
        i = parseInt(number = Math.abs(+number || 0).toFixed(places), 10) + "",
        j = (j = i.length) > 3 ? j % 3 : 0;
    return symbol + negative + (j ? i.substr(0, j) + thousand : "") + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + thousand) + (places ? decimal + Math.abs(number - i).toFixed(places).slice(2) : "");
};

var Index = function () {
    var formInfo = $("#configform");

    var handleBasicInfo = function () {
        var error = $(".alert-danger", formInfo);
        var success = $(".alert-success", formInfo);
        formInfo.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                BuyToolTip: {
                    required: true,
                    rangelength: [1, 400]
                }
            },

            messages: {
                BuyToolTip: {
                    required: "请设置默认购买提示语"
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

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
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

        $(".cyclebtn a").click(function () {
            $(this).siblings("a").removeClass("cur");
            $(this).addClass("cur");
            $("#Price").text(parseFloat($(this).data("price")).formatMoney(2, "¥"));
        });
    }

    var saveConfig = function() {
        if (formInfo.validate().form()) {
            if (confirm("确认保存？")) {
                    var data = formInfo.serializeObject();

                    var pageContent = $('.portlet-body');
                    App.blockUI(pageContent, false);
                    
                    $.ajax({
                        url: "/BasicConfig/DoSave",
                        type: "POST",
                        data: data,
                        success: function (res) {
                            App.unblockUI(pageContent);
                            if (res.success) {
                                App.showTips('保存成功', 1500, function () {
                                    setTimeout(function () { window.location.href = "/BasicConfig/Index"; }, 500);
                                });
                            }
                            else {
                                App.showTips(res.message || '操作失败');
                            }
                        },
                        error: function () {
                            App.unblockUI(pageContent);
                            App.showTips('操作失败，请重试！');
                        }
                    });
            }
        }
    }

    return {
        init: function () {
            handleBasicInfo();
        },
        saveConfig: saveConfig
    };

}();