var Edit = function () {
    var folder = "mc";

    //保存前验证
    var verify = function () {
        var flag = true;
        $(".help-block").each(function () {
            var html = $(this).html();
            if (html != "") {
                flag = false;
                console.log("flag=false");
                return flag;
            }
        });
        return flag;
    }

    var form = $('#form');

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');

            // 表单数据
            var formData = form.serializeObject();
            //规则配置
            var postData = {}
            postData.MallID = formData.MallID;
            postData.ParkID = formData.ParkID;
            postData.ID = formData.ID;
            postData.MemberConfigSet = {};

            //智选
            postData.MemberConfigSet.IsIntellegent = formData.MemberIsIntellegent == 'on'


            //会员权益
            var MemberRights = [];
            var cardType = 0;
            $(".js_card0 .memberRight").each(function (index, item) {
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var cardTypeID = $this.find(".memberLevel").data("cardtypeid");
                var rightType = $this.find("input[type='radio']:checked").val();
                var memberAmount = $this.find("input[name='MemberRightAmount_" + cardTypeID + "_" + cardType + "']").val();
                var memberTime = $this.find("input[name='MemberRightTime_" + cardTypeID + "_" + cardType + "']").val();

                memberRight.CardType = cardType;
                memberRight.CardTitle = level;
                memberRight.CardID = cardTypeID;
                memberRight.RightType = rightType;
                memberRight.FreeTime = memberTime;
                memberRight.FreeAmount = parseFloat(memberAmount) * 100;
                MemberRights.push(memberRight);
            });
            cardType = 1;
            $(".js_card1 .memberRight").each(function (index, item) {
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var cardTypeID = $this.find(".memberLevel").data("cardtypeid");
                var rightType = $this.find("input[type='radio']:checked").val();
                var memberAmount = $this.find("input[name='MemberRightAmount_" + cardTypeID + "_" + cardType + "']").val();
                var memberTime = $this.find("input[name='MemberRightTime_" + cardTypeID + "_" + cardType + "']").val();

                memberRight.CardType = cardType;
                memberRight.CardTitle = level;
                memberRight.CardID = cardTypeID;
                memberRight.RightType = rightType;
                memberRight.FreeTime = memberTime;
                memberRight.FreeAmount = parseFloat(memberAmount) * 100;
                MemberRights.push(memberRight);
            });
            postData.MemberConfigSet.CardSetList = MemberRights;

            var postDataT = { formData: JSON.stringify(postData) };
            // console.log(postDataT);
            //return true;

            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: postDataT,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/DZMemberConfigSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.e == 'success') {
                        App.showTips(res.e == 'success' ? "保存成功！" : res.err, 1500, function () {
                            window.location.reload();
                            //location.href = "/ParkExtend/List" + location.search;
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

        //保存数据
        $('#btnSave').click(function () {
            //if (!verify()) {
            //    return;
            //}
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
    }
    return {
        init: function () {
            handleEdit();

        }
    };
}();
