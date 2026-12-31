var Edit = function () {

    //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    function triggerTip(id,tip) {
        $("#" + id).next(".help-block").html(tip).show();
    }

    var form = $('#form');

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');

            // 表单数据
            var formData = form.serializeObject();
            formData.ZYCouponSet = {};
            //券规则配置
            formData.ZYCouponSet.CouponLimitType = $("input[name='CouponLimitType']:checked").val();
            if (formData.ZYCouponSet.CouponLimitType == 1) {//每日最多使用
                if (!checkRate(formData.CouponUseNumber)) {
                    triggerTip("CouponUseNumber","输入格式不正确");
                    App.unblockUI(pageContent);
                    return;
                }
                formData.ZYCouponSet.CouponUseNumber = formData.CouponUseNumber
                formData.ZYCouponSet.CouponUseNumberEveryTime = 0
            } else if (formData.ZYCouponSet.CouponLimitType == 2) {//每次最多
                if (!checkRate(formData.CouponUseNumberEveryTime)) {
                    triggerTip("CouponUseNumberEveryTime","输入格式不正确");
                    App.unblockUI(pageContent);
                    return;
                }
                formData.ZYCouponSet.CouponUseNumber = 0
                formData.ZYCouponSet.CouponUseNumberEveryTime = formData.CouponUseNumberEveryTime
            }
            //按照车牌
            formData.ZYCouponSet.PlateNoCouponLimitType = $("input[name='PlateNoCouponLimitType']:checked").val();
            if (formData.ZYCouponSet.PlateNoCouponLimitType == 1) {//每日最多使用
                if (!checkRate(formData.PlateNoCouponUseNumber)) {
                    triggerTip("PlateNoCouponUseNumber","输入格式不正确");
                    App.unblockUI(pageContent);
                    return;
                }
                formData.ZYCouponSet.PlateNoCouponUseNumber = formData.PlateNoCouponUseNumber
                formData.ZYCouponSet.PlateNoCouponUseNumberEveryTime = 0
            } else if (formData.ZYCouponSet.PlateNoCouponLimitType == 2) {//每次最多
                if (!checkRate(formData.PlateNoCouponUseNumberEveryTime)) {
                    triggerTip("PlateNoCouponUseNumberEveryTime","输入格式不正确");
                    App.unblockUI(pageContent);
                    return;
                }
                formData.ZYCouponSet.PlateNoCouponUseNumber = 0
                formData.ZYCouponSet.PlateNoCouponUseNumberEveryTime = formData.PlateNoCouponUseNumberEveryTime
            }
            //券时长
            formData.ZYCouponSet.IsOpen = formData.IsOpen == 'on'
            if (formData.ZYCouponSet.IsOpen) {
                var flag = true;
                var list = []
                $(".item_wrap .form-group").each(function (item, index) {
                    var $this = $(this), Munite = $this.find("[data-name='Munite']").val(), Amount = $this.find("[data-name='Amount']").val()
                    if (Munite == 0) {
                        flag = false
                        App.showTips('券时长优惠转金额出“分钟”不能填“0”！');
                        return
                    }
                    list.push({
                        Munite: Munite,
                        Amount: Amount * 100
                    })
                })
                if (list.length == 0) {
                    flag = false
                    App.showTips('请配置对应的“券时长优惠转金额”！');
                    return
                }
                if (!flag) {
                    return
                }
                formData.ZYCouponSet.MAList = list
                // 暂时保留
                formData.ZYCouponSet.Amount = formData.Amount_O
                formData.ZYCouponSet.Munite = formData.Munite_O
            } else {
                formData.ZYCouponSet.MAList = [];
                // 暂时保留
                formData.ZYCouponSet.Amount = 0
                formData.ZYCouponSet.Munite = 1
            }

            //智选
            formData.CouponIsIntellegent = formData.CouponIsIntellegent == 'on'
            formData.CouponCanExceed = formData.CouponCanExceed == 'on' && formData.CouponIsIntellegent
            formData.ZYCouponSet.CanUseWithOffline = formData.CanUseWithOffline == 'on'

            formData.ZYCouponSet.IsUseCycleLimit = formData.IsUseCycleLimit == 'on'

            if (formData.ZYCouponSet.IsUseCycleLimit) {
                formData.ZYCouponSet.CycleLimitConfig = {}
                formData.ZYCouponSet.CycleLimitConfig.CycleLimitType = formData.CycleLimitType;
                    formData.ZYCouponSet.CycleLimitConfig.CycleLimitCount = formData.CycleLimitCount;
                //券码限制
                formData.ZYCouponSet.CycleLimitConfig.IsCouponRuleLimit = formData.IsCouponRuleLimit == 'on'
                if (formData.ZYCouponSet.CycleLimitConfig.IsCouponRuleLimit) {
                    formData.ZYCouponSet.CycleLimitConfig.CouponRuleList = []
                    var checked = true;
                    $.each($('#item' + ' tbody tr'), function (j, value) {
                        var v = $.trim($(value).find("td:eq(0) input").val());
                        if (v != "") {
                            if ($.inArray(v, formData.CouponRuleList) >= 0) {
                                App.showTips(v + " 有重复", 5000);
                                checked = false;
                                return false;
                            } IsCouponRuleLimit
                            formData.ZYCouponSet.CycleLimitConfig.CouponRuleList.push(v);
                        }
                    });
                    if (formData.ZYCouponSet.CycleLimitConfig.CouponRuleList.length <= 0) {
                        App.showTips("券码排除开关打开，请添加券模版编号", 5000);
                        checked = false;
                    }

                    if (!checked) { App.unblockUI(pageContent); return false; }
                } else {
                    formData.ZYCouponSet.CycleLimitConfig.CouponRuleList = []
                }
            } else {
                formData.ZYCouponSet.CycleLimitConfig = {}
            }
            

            var postData = { formData: JSON.stringify(formData) };
            console.log(postData)
            
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/ZYCouponSave"),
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

        // 周期开启开关事件
        $('#IsUseCycleLimit_switch').on('switch-change', function (event, data) {
            if (data.value) {
                $('.item_cycle_group').removeClass('display_none');
            } else {
                $('.item_cycle_group').addClass('display_none');
            }
        });


        // 券码排除开关事件
        $('#IsCouponRuleLimit-switch').on('switch-change', function (event, data) {
            if (data.value) {
                $('#item').removeClass('display_none');
            } else {
                $('#item').addClass('display_none');
            }
        });

        $(document).on('click', '.item_ope_del', function () {
            var $this = $(this);
            $this.closest(".form-group").remove()
        });

        $(document).on('click', '.item_ope_btn',function () {
            var $this = $(this), $item = $this.closest(".item_ope").find(".item_wrap"), indexValue = $item.find(".form-group").length + 1;
            var content = doT.template($("#template1").text());
            var dataInter = {
                "index": indexValue,
                "munite": "name_munite_" + indexValue,
                "amount": "name_amount_" + indexValue
            };
            $item.append(content(dataInter));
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
