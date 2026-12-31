var BonusLimieEditor = function () {

    var form = $('#formEdit');

    //保存数据
    var postData = function () {
        if (form.validate().form()) {
            if (sumValidate()) {
                var formData = form.serializeObject();
                formData.MallID = $("#MallID").val();
                formData.MallName = $("#MallName").val();
                var pageContent = $('.portlet-body');
                App.blockUI(pageContent, false);

                //var data = {
                //    BonusSum:$("#BonusSum").val(),
                //    Manual:$("#Manual").val(),
                //    ManualPer:$("#ManualPer").val(),
                //    Groupon:$("#Groupon").val(),
                //    GrouponPer:$("#GrouponPer").val(),
                //    Activity:$("#Activity").val(),
                //    ActivityPer:$("#ActivityPer").val(),
                //    NewUser:$("#NewUser").val(),
                //    NewUserPer:$("#NewUserPer").val(),
                //    MobileVeryCode:$("#MobileVeryCode").val(),
                //    MobileVeryCodePer:$("#MobileVeryCodePer").val(),
                //    SignIn:$("#SignIn").val(),
                //    SignInPer:$("#SignInPer").val(),
                //    PersonInfo:$("#PersonInfo").val(),
                //    PersonInfoPer:$("#PersonInfoPer").val(),
                //    Lottery:$("#Lottery").val(),
                //    LotteryPer:$("#LotteryPer").val(),
                //};
                var reqData = "data=" + encodeURIComponent(JSON.stringify(formData));
                $.ajax({
                    type: "POST",
                    data: reqData,
                    url: "/api/user/MallCard/SaveBonusRule?mallID=" + $("#MallID").val(),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res.success == true) {
                            App.showTips("操作成功！", 1500, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips("操作失败！"+res.Message);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        }
        return false;
    }

    var sumValidate = function () {
        if ($.trim($("#BonusSum").val()) == "") {
            return true;
        }
        var cost = $.trim($("#Cost").val()) == "" ? 0 : parseInt($("#Cost").val());
        //var costScan = $.trim($("#CostScan").val())==""?0:parseInt($("#CostScan").val());
        //var costPhotograph =$.trim($("#CostPhotograph").val())==""?0:parseInt($("#CostPhotograph").val());
        var manual = $.trim($("#Manual").val()) == "" ? 0 : parseInt($("#Manual").val());
        var newUser = $.trim($("#NewUser").val()) == "" ? 0 : parseInt($("#NewUser").val());
        var signIn = $.trim($("#SignIn").val()) == "" ? 0 : parseInt($("#SignIn").val());
        var personInfo = $.trim($("#PersonInfo").val()) == "" ? 0 : parseInt($("#PersonInfo").val());
        var bonusSum = $.trim($("#BonusSum").val()) == "" ? 0 : parseInt($("#BonusSum").val());
        var Lottery = $.trim($("#Lottery").val()) == "" ? 0 : parseInt($("#Lottery").val());
        //var sum = cost + costScan + costPhotograph + manual + newUser + signIn + personInfo;
        var sum = cost + manual + newUser + signIn + personInfo + Lottery;
        if (bonusSum < sum) {
            $("#BonusSum").closest('.form-group').addClass('has-error');
            $("#BonusSum").closest('.form-group').find('.help-block').text("项目每项积分之和已超过总积分，请修改。");
            return false;
        }
        return true;
    };
    var sumValidateLimit = function () {
        if ($.trim($("#BonusSumLimit").val()) == "") {
            return true;
        }
        var cost = $.trim($("#CostLimit").val()) == "" ? 0 : parseInt($("#CostLimit").val());
        //var costScan = $.trim($("#CostScan").val())==""?0:parseInt($("#CostScan").val());
        //var costPhotograph =$.trim($("#CostPhotograph").val())==""?0:parseInt($("#CostPhotograph").val());
        var manual = $.trim($("#ManualLimit").val()) == "" ? 0 : parseInt($("#ManualLimit").val());
        var newUser = $.trim($("#NewUserLimit").val()) == "" ? 0 : parseInt($("#NewUserLimit").val());
        var signIn = $.trim($("#SignInLimit").val()) == "" ? 0 : parseInt($("#SignInLimit").val());
        var personInfo = $.trim($("#PersonInfoLimit").val()) == "" ? 0 : parseInt($("#PersonInfoLimit").val());
        var bonusSum = $.trim($("#BonusSumLimit").val()) == "" ? 0 : parseInt($("#BonusSumLimit").val());
        var Lottery = $.trim($("#LotteryLimit").val()) == "" ? 0 : parseInt($("#LotteryLimit").val());
        //var sum = cost + costScan + costPhotograph + manual + newUser + signIn + personInfo;
        var sum = cost + manual + newUser + signIn + personInfo + Lottery;

        if (bonusSum < sum) {
            $("#BonusSumLimit").closest('.form-group').addClass('has-error');
            $("#BonusSumLimit").closest('.form-group').find('.help-block').text("项目每项次数之和已超过总次数，请修改。");
            return false;
        }
        return true;
    };


    jQuery.validator.addMethod("IsGteValidate", function (value, element) {
        value = parseInt(value);
        var oneValue = $(element).parents("td").next().find("input[type='text']").val();
        return this.optional(element) || value >= oneValue || oneValue.trim() == "";
    }, "您填写的数值不合规，请修改。");

    jQuery.validator.addMethod("IslteValidate", function (value, element) {
        value = parseInt(value);
        var sumValue = $(element).parents("td").prev().find("input[type='text']").val();
        return this.optional(element) || value <= sumValue || sumValue.trim() == "";
    }, "您填写的数值不合规，请修改。");


    jQuery.validator.addMethod("IslteValidate2", function (value, element) {
        value = parseInt(value);
        var sumValue = $(element).parents("td").prev().find("input[type='text']").val();
        return this.optional(element) || value >= sumValue || sumValue.trim() == "";
    }, "您填写的数值不合规，请修改。");
    jQuery.validator.addMethod("IslteValidate3", function (value, element) {
        value = parseInt(value);
        var sumValue = $(element).parents("td").prev().prev().prev().prev().find("input[type='text']").val();
        return this.optional(element) || value >= sumValue || sumValue.trim() == "";
    }, "您填写的数值不合规，请修改。");
    //处理表单
    var handleForm = function () {
        // 注册 NotEqualsZero
        jQuery.validator.addMethod("NotEquals", function (value, element, params) {
            return value != params;
        });
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                MallID: {
                    NotEquals: 0
                },
                BonusSum: {
                    min: 0,
                    digits: true
                },
                BonusSumLimit: {
                    min: 0,
                    digits: true
                },
                Cost: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                CostPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                CostLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                CostPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                CostPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                CostPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                },
                //CostScan: {
                //    min: 0,
                //    IsGteValidate: true,
                //    digits: true
                //},
                //CostScanPer: {
                //    min: 0,
                //    IslteValidate: true,
                //    digits: true
                //},
                //CostPhotograph: {
                //    min: 0,
                //    IsGteValidate: true,
                //    digits: true
                //},
                //CostPhotographPer: {
                //    min: 0,
                //    IslteValidate: true,
                //    digits: true
                //},
                Manual: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                ManualPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                ManualLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                ManualPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                ManualPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                ManualPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                },
                //Groupon: {
                //    min: 0,
                //},
                //GrouponPer: {
                //    min: 0
                //},
                //Activity: {
                //    min: 0,
                //},
                //ActivityPer: {
                //    min: 0
                //},
                NewUser: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                NewUserPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                NewUserLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                NewUserPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                NewUserPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                NewUserPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                },
                //MobileVeryCode: {
                //    min: 0,
                //},
                //MobileVeryCodePer: {
                //    min: 0
                //},
                SignIn: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                SignInPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                SignInLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                SignInPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                SignInPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                SignInPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                },
                PersonInfo: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                PersonInfoPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                PersonInfoLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                PersonInfoPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                PersonInfoPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                PersonInfoPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                },
                Lottery: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                LotteryPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                LotteryLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                LotteryPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                LotteryPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                LotteryPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                },
                ShopCost: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                ShopCostPer: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                ShopCostLimit: {
                    min: 0,
                    IsGteValidate: true,
                    digits: true
                },
                ShopCostPerLimit: {
                    min: 0,
                    IslteValidate: true,
                    digits: true
                },
                ShopCostPerLimitMonth: {
                    min: 0,
                    IslteValidate2: true,
                    digits: true
                },
                ShopCostPerLimitMonthBonus: {
                    min: 0,
                    IslteValidate3: true,
                    digits: true
                }
            },

            messages: {
                MallID: {
                    NotEquals: "请选择项目名称"
                },
                BonusSum: {
                    min: "请输入不小于0的数字",
                    digits: "您填写的数值不合规，请修改。"
                },
                BonusSumLimit: {
                    min: "请输入不小于0的数字",
                    digits: "您填写的数值不合规，请修改。"
                },
                Cost: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                CostPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                CostLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                CostPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                CostPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                CostPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                //CostScan: {
                //    min: "请输入不小于0的数字",
                //    IsGteValidate: "您填写的数值不合规，请修改。",
                //    digits: "您填写的数值不合规，请修改。"
                //},
                //CostScanPer: {
                //    min: "请输入不小于0的数字",
                //    IslteValidate: "您填写的数值不合规，请修改。",
                //    digits: "您填写的数值不合规，请修改。"
                //},
                //CostPhotograph: {
                //    min: "请输入不小于0的数字",
                //    IsGteValidate: "您填写的数值不合规，请修改。",
                //    digits: "您填写的数值不合规，请修改。"
                //},
                //CostPhotographPer: {
                //    min: "请输入不小于0的数字",
                //    IslteValidate: "您填写的数值不合规，请修改。",
                //    digits: "您填写的数值不合规，请修改。"
                //},
                Manual: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ManualPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ManualLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ManualPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ManualPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ManualPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                //Groupon: {
                //    min: "请输入不小于0的数字"
                //},
                //GrouponPer: {
                //    min: "请输入不小于0的数字"
                //},
                //Activity: {
                //    min: "请输入不小于0的数字"
                //},
                //ActivityPer: {
                //    min: "请输入不小于0的数字"
                //},
                NewUser: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                NewUserPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                NewUserLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                NewUserPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                NewUserPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                NewUserPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                //MobileVeryCode: {
                //    min: "请输入不小于0的数字"
                //},
                //MobileVeryCodePer: {
                //    min: "请输入不小于0的数字"
                //},
                SignIn: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                SignInPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                SignInLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                SignInPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                SignInPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                SignInPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                PersonInfo: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                PersonInfoPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },

                PersonInfoLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                PersonInfoPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                PersonInfoPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                PersonInfoPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                Lottery: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                LotteryPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                LotteryLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                LotteryPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                LotteryPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                LotteryPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                }, ShopCost: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ShopCostPer: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ShopCostLimit: {
                    min: "请输入不小于0的数字",
                    IsGteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ShopCostPerLimit: {
                    min: "请输入不小于0的数字",
                    IslteValidate: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ShopCostPerLimitMonth: {
                    min: "请输入不小于0的数字",
                    IslteValidate2: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
                },
                ShopCostPerLimitMonthBonus: {
                    min: "请输入不小于0的数字",
                    IslteValidate3: "您填写的数值不合规，请修改。",
                    digits: "您填写的数值不合规，请修改。"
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

        $('#btnSave').click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleForm();
        }
    };
}();