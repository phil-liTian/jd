var Edit = function () {
    var form = $('#formEdit');

    var handleForm = function () {


        //$("#formEdit").rules("add", { rules: { IDs: { validAmount: true } }, messages: { IDs: { validAmount: "请输入大于0的数字" } } });


        var rules = {
        };
        var messages = {
        };

        //$("div .memberRight").each(function (index, item) {
        //    rules["MemberRightAmount_" + index] = { validAmount: true };
        //    messages["MemberRightAmount_" + index] = { validAmount: "请输入大于0的数字" };
        //    rules["MemberRightTime_" + index] = { validTime: true };
        //    messages["MemberRightTime_" + index] = { validTime: "请输入大于0的整数" };
        //});
        console.log(rules);

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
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

        //$("div .memberRight").each(function (index, item) {
        //    console.log($(item).find("input[name='MemberRightAmount_" + index + "']"))
        //    // 添加
        //    $(item).find("input[name='MemberRightAmount_" + index + "']").rules("add", { rules: { validAmount: true }, messages: { validAmount: "请输入大于0的数字" } });
        //    $(item).find("input[name='MemberRightTime_" + index + "']").rules("add", { rules: { validTime: true }, messages: { validTime: "请输入大于0的整数" } });
        //    // 移除
        //    //$("#addConnectUser").rules('remove', 'required');
        //})
        //$("div .memberRight").find("input[name='MemberRightTime_" + index + "']").rules("add", { rules: { validTime: true }, messages: { validTime: "请输入大于0的整数" } });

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

        $('#btnSave').click(function () {
            postData();
        });
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //会员权益
            var MemberRights = [];
            $("div .memberRight").each(function (index, item) {
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var rightType = $this.find("input[type='radio']:checked").val();
                var memberAmount = $this.find("input[name='MemberRightAmount_" + index + "']").val();
                var memberTime = $this.find("input[name='MemberRightTime_" + index + "']").val();
                var CardTypeID = $this.find(".memberLevel").attr("data-id").trim();

                memberRight.CardTypeID = CardTypeID;
                memberRight.MemberLevel = level;
                memberRight.RightType = rightType;
                memberRight.MemberTime = memberTime;
                memberRight.MemberAmount = parseFloat(memberAmount) * 100;
                MemberRights.push(memberRight);
            });
            formData.MemberRights = MemberRights;
            formData.IsIntellegent = formData.IsIntellegent == 'on'


           
            formData.IsLimitMember = $("input[name='IsLimitMember']:checked").val() == 0;
            if (formData.IsLimitMember) {
                formData.LimitMemberCount = $("#LimitMemberCount").val();
            } else {
                formData.LimitMemberCount = 0;
            }
            formData.IsLimitPlate = $("input[name='IsLimitPlate']:checked").val() == 0;
            if (formData.IsLimitPlate) {
                formData.LimitPlateCount = $("#LimitPlateCount").val();
            } else {
                formData.LimitPlateCount = 0;
            }

            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: "/DiscountManage/DoEditCustomizedMemberRightSet",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            //window.location.reload();
                            location.href = "/ParkExtend/List" + location.search;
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

    return {
        init: function () {
            handleForm();
        }
    }
}();