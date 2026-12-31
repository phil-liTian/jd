var Edit = function () {
    var form = $('#formInfo');
    //新增，编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('formInfo');
            App.blockUI(pageContent, false);
            var formJson = $('#formInfo').serializeObject();

            var initData = formJson;
            var data = {};

            //排号
            data.IsQueueUp = $("#IsQueueUp").is(':checked');

            data.QueueUpQualification = {};

            data.QueueUpQualification.HasQualification = formJson.QueueUpHasQualification == "true";

            data.QueueUpQualification.HasMobile = formJson.QueueUpHasMobile == "true";

            var cards = [];
            if (formJson.QueueUpAllCards) {
                cards = formJson.QueueUpAllCards.split(",");
                data.QueueUpQualification.IsAllCardGrade = true;
            }
            else {
                if (formJson.QueueUpCard) {
                    cards = formJson.QueueUpCard.split(",");
                }
            }

            data.QueueUpQualification.CardQualification = [];
            for (var i = 0; i < cards.length; i++) {
                data.QueueUpQualification.CardQualification.push({ ID: cards[i], Name: findCardName(cards[i]) });
            }

            data.QueueUpBonusSetting = {};

            data.QueueUpBonusSetting.IsNeedBonus = formJson.IsQueueUpNeedBonus == "true";

            data.QueueUpBonusSetting.Bonus = formJson.QueueUpBonus || "";

            data.QueueUpBonusSetting.IsRevertBonusIfCancel = formJson.QueueUpRevertBonusIfCancel == "true";

            if (formJson.QueueUnit == "Other")
                data.QueueUnit = formJson.QueueUnitFilled;
            if (formJson.VIPQueueUnit == "Other")
                data.VIPQueueUnit = formJson.VIPQueueUnitFilled;

            //排号人数限制
            if (formJson.LineUpPeopleCount) {
                data.LineUpPeopleCount = formJson.LineUpPeopleCount.split(",");
            }
            else {
                data.LineUpPeopleCount = [];
            }

            //VIP排号
            //排号人数限制
            if (formJson.VipLineUpPeopleCount) {
                data.VipLineUpPeopleCount = formJson.VipLineUpPeopleCount.split(",");
            }
            else {
                data.VipLineUpPeopleCount = [];
            }

            data.IsVIPQueueUp = formJson.IsVIPQueueUp == "true";

            data.VIPQueueUpQualification = {};

            data.VIPQueueUpQualification.HasQualification = formJson.VIPQueueUpHasQualification == "true";

            data.VIPQueueUpQualification.HasMobile = formJson.VIPQueueUpHasMobile == "true";

            var cards = [];
            if (formJson.VipQueueUpAllCards) {
                cards = formJson.VipQueueUpAllCards.split(",");
                data.VIPQueueUpQualification.IsAllCardGrade = true;
            }
            else {
                if (formJson.VipQueueUpCard) {
                    cards = formJson.VipQueueUpCard.split(",");
                }
            }

            data.VIPQueueUpQualification.CardQualification = [];
            for (var i = 0; i < cards.length; i++) {
                data.VIPQueueUpQualification.CardQualification.push({ ID: cards[i], Name: findCardName(cards[i]) });
            }

            data.VIPQueueUpBonusSetting = {};

            data.VIPQueueUpBonusSetting.IsNeedBonus = formJson.IsVIPQueueUpNeedBonus == "true";

            data.VIPQueueUpBonusSetting.Bonus = formJson.VIPQueueUpBonus || "";

            data.VIPQueueUpBonusSetting.IsRevertBonusIfCancel = formJson.VIPQueueUpRevertBonusIfCancel == "true";

            //订座
            data.IsBook = formJson.IsBook == "true";

            data.BookQualification = {};

            data.BookQualification.HasQualification = formJson.BookHasQualification == "true";

            data.BookQualification.HasMobile = formJson.BookHasMobile == "true";

            var cards = [];
            if (formJson.BookAllCards) {
                cards = formJson.BookAllCards.split(",");
                data.BookQualification.IsAllCardGrade = true;
            }
            else {
                if (formJson.BookCard) {
                    cards = formJson.BookCard.split(",");
                }
            }

            data.BookQualification.CardQualification = [];
            for (var i = 0; i < cards.length; i++) {
                data.BookQualification.CardQualification.push({ ID: cards[i], Name: findCardName(cards[i]) });
            }

            data.BookBonusSetting = {};

            data.BookBonusSetting.IsNeedBonus = formJson.IsBookNeedBonus == "true";

            data.BookBonusSetting.Bonus = formJson.BookBonus || "";

            data.BookBonusSetting.IsRevertBonusIfCancel = formJson.BookRevertBonusIfCancel == "true";
            
            //订座人数限制
            if (formJson.BookPeopleCount) {
                data.BookPeopleCount = formJson.BookPeopleCount.split(",");
            }
            else {
                data.BookPeopleCount = [];
            }

            data.MallID = formJson.MallID;

            data.ID = formJson.ID;

            initData = $.extend(initData, data);

            var editMethod = "DoShopQueueUpConfigEdit";
            var jumpUrl = "ShopQueueUpConfigList";
            if (businessType == 2) {
                editMethod = "DoShopBookConfigEdit";
                jumpUrl = "ShopBookConfigList";
            }


            $.ajax({
                type: "POST",
                data: initData,
                url: "/Restaurant/" + editMethod,
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                JumpUrl("/Restaurant/" + jumpUrl + "?mallID=" + $("#MallID").val());
                            });
                        }
                        else {
                            App.showTips("保存失败！" + res.err, 2500);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
    }

    var findCardName = function (id) {
        for (var i = 0; i < allcard.length; i++) {
            if (allcard[i].ID == id) {
                return allcard[i].Title;
            }
        }
    }

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                QueueUpBonus: {
                    digits: true,
                },
                VIPQueueUpBonus: {
                    digits: true,
                },
                BookBonus: {
                    digits: true,
                },
                QueueUnitFilled: "QueueUnitFilled"
            },
            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.col-md-1').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.col-md-1').removeClass('has-error'); // set error class to the control group
            },

            success: function (label) {
                label.closest('.col-md-1').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        jQuery.validator.addMethod("QueueUnitFilled", function (value) {
            if ($("[name='QueueUnit']:checked").val() == "Other") {
                if (value.length == 1 || value.length == 2) {
                    return true;
                }
                return false;
            }
            return true;
        }, '队列单位必须为1-2个字');

        $('.timepicker-24').timepicker({
            autoclose: true,
            minuteStep: 1,
            showSeconds: false,
            showMeridian: false,
            defaultTime: "value"
        });

        $('#btnSave').click(function () {
            postData();
        });

        $("[id$='Tip']").on("mouseover", function () {
            $(this).closest(".row").find("#" + $(this).attr("id") + "Image").css("display", "block");
        }).on("mouseout", function () {
            $(this).closest(".row").find("#" + $(this).attr("id") + "Image").css("display", "none");
        });

        //$(".make-switch").bootstrapSwitch();

        $("[name='QueueUnit']").on("change", function () {
            var val = $(this).val();
            $("#QueueUnitFilled").attr("readonly", val != "Other");

            if (val == "桌") {
                $("[for='QueueUnitFilled']").remove();
            }
        })

        $("[name='VIPQueueUnit']").on("change", function () {
            var val = $(this).val();
            $("#VIPQueueUnitFilled").attr("readonly", val != "Other");

            if (val == "桌") {
                $("[for='VIPQueueUnitFilled']").remove();
            }
        })

        $("input[type='checkbox'][name$='AllCards']").on("change", function (e) {
            var all = $(e.target).closest(".checkbox-inline").siblings(".checkbox-inline").find("input[type='checkbox']");
            var allSpan = $(e.target).closest(".checkbox-inline").siblings(".checkbox-inline").find("input[type='checkbox']").closest("span");
            if ($(e.target).is(':checked')) {
                allSpan.addClass("checked");
                all.attr("checked", true);
            }
            else {
                allSpan.removeClass("checked");
                all.attr("checked", false);
            }
        })

        $("input[type='checkbox'][name$='Card']").on("change", function (e) {
            var allSpan = $(e.target).closest(".checkbox-inline").siblings(".checkbox-inline").eq(0).find("input[type='checkbox']").closest("span");
            var all = $(e.target).closest(".checkbox-inline").siblings(".checkbox-inline").eq(0).find("input[type='checkbox']");
            var name = $(e.target).attr("name");

            var allChecked = true;
            var $allCard = $("[name='" + name + "']");
            for (var i = 0; i < $allCard.length; i++) {
                if (!$allCard.eq(i).is(':checked')) {
                    allChecked = false;
                    break;
                }
            }

            if (!allChecked) {
                allSpan.removeClass("checked");
                all.attr("checked", false);
            }
            else {
                allSpan.addClass("checked");
                all.attr("checked", true);
            }
        })
    }

    var SwitchTab = function (target, action) {
        var divID = "";

        switch (action) {
            case "IsHidePeopleNum": divID = "#LineUpPeopleCountDiv";
                if ($(target).is(':checked')) {
                    $(divID).hide();
                }
                else {
                    $(divID).show();
                }
                break;
            case "IsVipHidePeopleNum": divID = "#VipLineUpPeopleCountDiv";
                if ($(target).is(':checked')) {
                    $(divID).hide();
                }
                else {
                    $(divID).show();
                }
                break;
            default:
                divID = "#" + $(target).attr("id") + "Div";
                if ($(target).is(':checked')) {
                    $(divID).show();
                }
                else {
                    $(divID).hide();
                }
        }
        if (action == "IsQueueUp")
        {
            if ($(target).is(':checked'))
            {
                $("div[name='VipQueueUpDiv']").show();
            }
            else {
                $("div[name='VipQueueUpDiv']").hide();
            }
        }
    }

    return {
        init: function () {
            handleForm();
        },
        SwitchTab: SwitchTab
    };
}();