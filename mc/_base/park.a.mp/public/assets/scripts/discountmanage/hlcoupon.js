var Edit = function () {

    var form = $('#form');

    function triggerTip(id) {
        $("#" + id).next(".help-block").html(tip).show();
    }
    //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');

            // 表单数据
            var formData = form.serializeObject();
            formData.HLCouponSet = {};

            var parkCoupons = [];
            $("div .parkCoupon").each(function (index, item) {
                var parkCoupon = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var cardTypeID = $this.find(".memberLevel").data("cardtypeid");

                //券规则配置
                var couponLimitType = $this.find("input[name='CouponLimitType_" + cardTypeID + "']:checked").val() - 0;
                var couponUseNumber = 0;
                var couponUseNumberEveryTime = 0;
                if (couponLimitType == 1) {//每日最多使用
                    couponUseNumber = $this.find("input[name='CouponUseNumber_" + cardTypeID + "']").val() - 0;
                    if (!checkRate(couponUseNumber)) {
                        triggerTip("CouponUseNumber_" + cardTypeID);
                        App.unblockUI(pageContent);
                        return;
                    }
                } else if (couponLimitType == 2) {//每次最多
                    couponUseNumberEveryTime = $this.find("input[name='CouponUseNumberEveryTime_" + cardTypeID + "']").val() - 0;
                    if (!checkRate(couponUseNumberEveryTime)) {
                        triggerTip("CouponUseNumberEveryTime_" + cardTypeID);
                        App.unblockUI(pageContent);
                        return;
                    }
                }

                parkCoupon.CardTitle = level;
                parkCoupon.CardID = cardTypeID;
                parkCoupon.CouponLimitType = couponLimitType;
                parkCoupon.CouponUseNumber = couponUseNumber;
                parkCoupon.CouponUseNumberEveryTime = couponUseNumberEveryTime;
                parkCoupons.push(parkCoupon);
            });
            formData.HLCouponSet.CardSetList = parkCoupons;

            //智选
            formData.HLCouponSet.IsIntellegent = formData.IsIntellegent == 'on'
            formData.HLCouponSet.CouponCanExceed = formData.CouponCanExceed == 'on' && formData.HLCouponSet.IsIntellegent
            formData.CouponCanExceed = false
            formData.IsIntellegent = false

            var postData = { formData: JSON.stringify(formData) };
            //console.log(postData);
            //return
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/HLCouponSave"),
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
    }

    //初始化数据
    var handleEdit = function () {
        //停车券智选按钮事件
        $("#CouponIsIntellegent-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#CouponCanExceed-wrap").show();
            } else {
                $("#CouponCanExceed-wrap").hide();
            }
        });
        //保存数据
        $('#btnSave').click(function () {
            console.log('save');
            postData();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AmountOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    // UseNumberCheck: true,
                    validAmount: true,
                },
                TimeOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    validTime: true,
                },
            },
            messages: {
                AmountOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    // UseNumberCheck: "请输入大于0的整数",
                    validAmount: "请输入大于0的数字",
                },
                TimeOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    validTime: "请输入大于0的整数",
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

        jQuery.validator.addMethod("validAmount", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            if (type == "Cash")
                return reg.test(value);
            return true;
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("validTime", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^[1-9]+[0-9]*$/;
            if (type == "Time")
                return reg.test(value);
            return true;
        }, "请输入大于0的整数");

        //  元
        $(document).on("blur", ".form-control-input2", function () {
            console.log($(this).val())
            limitInput(this)
        });

        // 分钟
        $(document).on("blur", ".form-control-input1", function () {
            console.log($(this).val())
            limitInputInt(this)
        });
    }

    var limitInput = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
        $(obj).val(replaceV)
    }

    var limitInputInt = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头
        $(obj).val(replaceV)
    }

    return {
        init: function () {
            handleEdit();

        }
    };
}();
