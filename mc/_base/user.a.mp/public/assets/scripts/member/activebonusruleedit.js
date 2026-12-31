var ActiveBonusRuleEdit = function () {

    var form = $('#formInfo');
    var formcard = $("#formCard");
    //保存
    var saveInfo = function () {
        //ValMulit();
        //if (form.validate().form() && formcard.validate().form()) {
        if (form.validate().form()) {
            //if ($("#table_2").find(".checked").find(".checkboxes").length == 0) {
            //    alert("请选择会员卡");
            //    return false;
            //}

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formJson = form.serializeObject();
            formJson.ActionName = $("#BonusAction").find("option:selected").text();
            formJson.RewardClaimFields = $("input[type='radio'][name='RewardClaimFields']:checked").val();
            if (formJson.Weight == "" || formJson.Weight == undefined) {
                formJson.Weight = "0";
            }
            //attachCardList(formJson);

            $.ajax({
                type: "POST",
                data: "postData=" + encodeURIComponent(JSON.stringify(formJson)),
                url: mpGlobalUtils.createRequestPath("/Member/SaveActiveBonusRule?mallID=" + $("#mallID").val()),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    window.location.reload();
                                });
                            })
                        }
                        else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    //会员卡
    var attachCardList = function (formJson) {
        var data = [];
        $.each($("#table_2").find(".checked").find(".checkboxes"), function (i, value) {
            var id = $(value).val();
            var m = $(value).parents("tr").children("td:eq(2)").find("input").val();
            data.push({ MemberCardConfigID: id, Multiple: m });
        });

        $(formJson).attr('MemberCardMBonusRuleList', data);
    }
    function ValMulit() {
        $.each($("#table_2").find(".checkboxes"), function (i, value) {
            var obj = $(value).parents("tr").children("td:eq(2)").find("input");
            obj.rules("remove");
        });
        $.each($("#table_2").find(".checked").find(".checkboxes"), function (i, value) {
            var obj = $(value).parents("tr").children("td:eq(2)").find("input");
            
            obj.rules("add", { required: true, min: 1, max: 1000, mydecimal: true, messages: { required: "请填写积分倍率", min: "倍率不能小于1", max: "倍率不能大于1000", mydecimal:"最多输入两位小数" } });
        });
    }
    /*验证两位正小数*/
    jQuery.validator.addMethod("mydecimal", function (value, element, param) {
        var reg = /^[1-9]\d*(|.\d{1,2})$|^0\.[1-9]\d$|^0\.0[1-9]$/;
        return this.optional(element) || reg.test(value);
    }, $.validator.format("请输入正整数或两位正小数"));

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                ExpTimeStart: {
                    required: true,
                    compareTimeB: true
                },
                ExpTimeEnd:{
                    required: true,
                    compareTimeE: true//$("#ExpTimeStart").val()
                },
                BonusAction: {
                    required: true
                },
                Bonus: {
                    required: true,
                    number: true,
                    digits: true
                },
                Weight: {
                    digits: true,
                    
                }
            },

            messages: {
                ExpTimeStart: {
                    required: "请选择有效日期",
                    compareTimeB: "开始日期不能大于结束日期"
                },
                ExpTimeEnd: {
                    required: "请选择有效日期",
                    compareTimeE: "结束日期不能小于开始日期"
                },
                BonusAction: {
                    required: "请选择积分动作"
                },
                Bonus: {
                    required: "请填写获得积分",
                    number: "请输入合法数字",
                    digits: "请输入正整数"
                },
                Weight: {
                    digits: "请输入不小于0的整数",
                    
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

        //拓展验证方法
        jQuery.validator.addMethod("compareTimeB", function (value, element, params) {
            var endTime = $("#ExpTimeEnd").val();
            return App.compareDateTime(endTime, value);
        }, "开始日期不能大于结束日期");
        jQuery.validator.addMethod("compareTimeE", function (value, element, params) {
            var startTime = $("#ExpTimeStart").val();
            return !App.compareDateTime(startTime, value);
        }, "结束日期不能小于开始日期");

        $("#ExpTimeStart").change(function () {
            $("#ExpTimeStart").valid();
            $("#ExpTimeEnd").valid();
        })
        $("#ExpTimeEnd").change(function () {
            $("#ExpTimeStart").valid();
            $("#ExpTimeEnd").valid();
        })

        $("#btnreset").click(function () {
            $("#formInfo")[0].reset();
        })

        $("#BonusAction").change(function () {
            if ($(this).find("option:selected").val() == "PersonInfo") {
                $("#divRewardClaimFields").attr("style", "display:block");
            } else {
                $("#divRewardClaimFields").attr("style", "display:none");
            }
        });
    }

    var handleCardInfo = function () {
        var error = $('.alert-danger', formcard);
        var success = $('.alert-success', formcard);

        formcard.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
            },

            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });

    }

    

    $(".form_datetime").datetimepicker({
        autoclose: true,
        format: 'yyyy-mm-dd hh:ii',
        pickerPosition: 'bottom-left',
        todayBtn: true,                                    
        //minuteStep: 1,
        language: 'cn'
    });

    $(".date-reset").click(function () {
        setTimeout(function () {
            $(".datepicker-dropdown").css("display", "none");
        }, 1);
        $(this).parent().parent().find("input").val("");
    });

    //会员table
    var memberTable = function () {
        var table = $('#table_2');
        table.find('.group-checkable').change(function () {
            var set = jQuery(this).attr("data-set");
            var checked = jQuery(this).is(":checked");
            jQuery(set).each(function () {
                if (checked) {
                    $(this).attr("checked", true);
                    $(this).parent().addClass('checked');
                } else {
                    $(this).attr("checked", false);
                    $(this).parent().removeClass('checked');
                }
            });
            jQuery.uniform.update(set);
        });
        table.find('.checker').click(function () {
            var span = $(this).find('span');
            if (span.hasClass('checked')) {
                span.removeClass('checked');
                $(this).find('.checkboxes').attr("checked", false);
            }
            else {
                $(this).find('.checkboxes').attr("checked", true);
                span.addClass('checked');
            }
        });
        handleUniform($('#table_2'));

    }

    var handleUniform = function (test) {
        if (!jQuery().uniform) {
            return;
        }
        test = $(test.find("input[type=checkbox]:not(.toggle), input[type=radio]:not(.toggle, .star)"));
        if (test.size() > 0) {
            test.each(function () {
                if ($(this).is(":checked") && $(this).parent().hasClass("checked") == false) {
                    $(this).parent().addClass('checked');
                    //$(this).show();
                    //$(this).uniform();
                }
            });
        }
    }
    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
            //memberTable();
            //handleCardInfo();
            //ValMulit();
            $('#btnSave').click(function () {
                saveInfo();
            });
        }
    };

}();
