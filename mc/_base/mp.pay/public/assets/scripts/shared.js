jQuery.validator.addMethod("specialCharFilter", function (value, element) {
    var pattern = new RegExp("[~'@#$%^&*()-+_=:]");
    var specialStr = "";
    for (var i = 0; i < value.length; i++) {
        specialStr += value.substr(i, 1).replace(pattern, '');
    }

    if (specialStr == value) {
        return true;
    }

    return false;
});
jQuery.validator.addMethod("specialCharFilter2", function (value, element) {
    var pattern = new RegExp("[~'@#$%^&*()-+=:]");
    var specialStr = "";
    for (var i = 0; i < value.length; i++) {
        specialStr += value.substr(i, 1).replace(pattern, '');
    }

    if (specialStr == value) {
        return true;
    }

    return false;
});
jQuery.validator.addMethod("interger", function (value, element) {
    var pattern = new RegExp("^[1-9]*[1-9][0-9]*$");
    var specialStr = value.replace(pattern,'');
    
    //for (var i = 0; i < value.length; i++) {
    //    specialStr += value.substr(i, 1).replace(pattern, '');
    //}
    if (specialStr == "") {
        return true;
    }

    return false;
});
jQuery.extend(jQuery.validator.messages, {
    required: "必填字段",
    remote: "请指定一个不重复的值",
    email: "请输入正确格式的电子邮件",
    url: "请输入合法的网址",
    date: "请输入合法的日期",
    dateISO: "请输入合法的日期 (ISO).",
    number: "请输入合法的数字",
    digits: "只能输入整数",
    creditcard: "请输入合法的信用卡号",
    equalTo: "请再次输入相同的值",
    accept: "请输入拥有合法后缀名的字符串",
    maxlength: jQuery.validator.format("允许的最大长度为 {0} 个字符"),
    minlength: jQuery.validator.format("允许的最小长度为 {0} 个字符"),
    rangelength: jQuery.validator.format("允许的长度为{0}和{1}之间"),
    range: jQuery.validator.format("请输入介于 {0} 和 {1} 之间的值"),
    max: jQuery.validator.format("请输入一个最大为 {0} 的值"),
    min: jQuery.validator.format("请输入一个最小为 {0} 的值"),
    specialCharFilter: jQuery.validator.format("请不要输入特殊字符"),
    specialCharFilter2: jQuery.validator.format("请不要输入特殊字符"),
    interger: jQuery.validator.format("请输入正整数")
});
jQuery.validator.setDefaults({
    highlight: function (element, errorClass, validClass) {
        if ($(element).closest('.input-group').length > 0) {
            $(element).closest('.form-group').removeClass('has-error').addClass('has-error');
        } else {
            if (element.type === "radio") {
                this.findByName(element.name).addClass(errorClass).removeClass(validClass);
            } else {
                //$(element).closest('.form-group').removeClass('has-success has-feedback').addClass('has-error has-feedback');
                $(element).closest('.form-group').removeClass('has-feedback').addClass('has-error has-feedback');
                if ($(element).closest('form').hasClass('form-horizontal')) {
                    $(element).closest('.form-group > div[class^="col"]').find('i.fa').remove();

                } else {
                    $(element).closest('.form-group').find('i.fa').remove();

                }
            }
        }
    },
    unhighlight: function (element, errorClass, validClass) {
        if ($(element).closest('.input-group').length > 0) {
            //$(element).closest('.form-group').removeClass('has-error').addClass('has-success');
            $(element).closest('.form-group').removeClass('has-error');
        } else {
            if (element.type === "radio") {
                this.findByName(element.name).removeClass(errorClass).addClass(validClass);
            } else {
                if ($(element).closest('form').hasClass('form-horizontal')) {
                    $(element).closest('.form-group > div[class^="col"]').find('i.fa').remove();
                    //$(element).closest('.form-group').removeClass('has-error has-feedback').addClass('has-success has-feedback');
                    $(element).closest('.form-group').removeClass('has-error has-feedback').addClass('has-feedback');
                } else {
                    //$(element).closest('.form-group').removeClass('has-error has-feedback').addClass('has-success has-feedback');
                    $(element).closest('.form-group').removeClass('has-error has-feedback').addClass('has-feedback');
                    $(element).closest('.form-group').find('i.fa').remove();

                }
            }
        }
    },
    errorPlacement: function (error, element) {
        if (element.parent('.input-group').length) {
            error.insertAfter(element.parent());
        } else if (element.parent('.radio-inline').length) {
            error.insertAfter(element.parent().parent());
        } else {
            error.insertAfter(element);
        }
    },
    errorElement: 'span',
    errorClass: 'help-block',
    ignore: ''
});