
var MpTools = {
    //在列表中上移
    moveUpItem: function (list, itemIndex) {
        return MpTools.moveItem(list, itemIndex, -1);
    },
    //在列表中下移
    moveDownItem: function (list, itemIndex) {
        return MpTools.moveItem(list, itemIndex, 1);
    },

    //在列表中上下移动选项，pos|1:下移，-1:上移
    moveItem: function (list, itemIndex, pos) {
        var itemIndex2 = itemIndex + pos;
        if (itemIndex2 < 0 || itemIndex2 >= list.length) {
            return false;
        }

        var item1 = list[itemIndex];
        var item2 = list[itemIndex + pos];

        //交换
        list[itemIndex] = item2;
        list[itemIndex + pos] = item1;

        return true;
    },

    //选中uniform radio，结构上要求radio在一个特定div中
    selectRadio: function (name, val, isTrig) {
        var divID = "div" + name;
        var radioSel = "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
        $.uniform.update($($(radioSel + "[value=" + val + "]")).attr("checked", true));

        if (isTrig) {
            $(radioSel + "[value=" + val + "]").trigger("change");
        }
    },
    // 设置选中
    selectRadioV2: function (name, val, divname, isTrig) {
        var divID = "div" + name;
        var radioSel = "#" + divname + "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
        $.uniform.update($($(radioSel + "[value=" + val + "]")).attr("checked", true));

        if (isTrig) {
            $(radioSel + "[value=" + val + "]").trigger("change");
        }
    },

    //取消选中uniform radio，结构上要求radio在一个特定div中
    unSelectRadio: function (name) {
        var divID = "div" + name;
        var radioSel = "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
    },

    isQQUrl: function (url) {
        url = url.toLowerCase();
        var flag = url.indexOf("\\qq.com") > 0 || url.indexOf("/qq.com") > 0 || url.indexOf(".qq.com") > 0;
        return flag;
    },

    setValidate(form, rules, messages) {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: rules,
            messages: messages,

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
    },

    //获取图片完整路径，不指定宽高
    getImgFullSrc: function (val) {
        return val ? (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(val).replace("_50x50_1", "")) : App.FullDefaultSrc;
    },

    setPhotoVal: function (imgName, val, version) {
        var $img = $("#img_" + imgName);
        var $hiImg = $("#hi_" + imgName);
        var _Phone = this.getImgFullSrc(val);
        $img.attr("src", _Phone);
        $hiImg.val(val);

        if (version != 2) {
            return;
        }
        if (val) {
            $img.parent(".photo-display").show();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();
        }
        else {
            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();
        }
    },

    //自动匹配输入字符串
    autoMatchInput: function (limitLen, value) {
        if (MpTools.validChinLength(limitLen, value)) {
            return value;
        }
        value = value.substring(0, value.length - 1);

        return MpTools.autoMatchInput(limitLen, value);
    },

    //判断中英文输入时的长度限制，中文占两个字符，英文占一个字符
    validChinLength: function (limitLen, value) {
        var reg = /[\u4e00-\u9fa5]{1}/g,             //中文
            notReg = /[^\u4e00-\u9fa5]{1}/g;                   //非中文
        var resultCn = value.match(reg);
        var resultEn = value.match(notReg);
        if (resultCn) {
            limitLen = limitLen - (resultCn.length * 2);
        }
        if (resultEn) {

            limitLen = limitLen - resultEn.length;
        }
        if (limitLen < 0) {
            return false;
        }
        return true;
    },

    //金额输入框检查
    checkPrice: function checkNum(obj) {
        //检查是否是非数字值
        if (isNaN(Number(obj.value))) {
            $(obj).val("");
        }
        if (obj != null) {
            //检查小数点后是否对于两位
            if (obj.value.toString().split(".").length > 1 && obj.value.toString().split(".")[1].length > 2) {
                $(obj).val("");
            }
        }
    },
}