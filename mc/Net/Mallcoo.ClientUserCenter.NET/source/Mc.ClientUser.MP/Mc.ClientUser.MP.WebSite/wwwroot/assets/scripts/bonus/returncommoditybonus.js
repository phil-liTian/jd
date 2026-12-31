var List = function () {
    var form = $('#form');
    var selRewardList = [];

    var postData = function (differencetype, subType) {
        var returnAmount = $("#ReturnAmount").val() == undefined || $("#ReturnAmount").val() == "" ? 0 : $("#ReturnAmount").val();
        //if (returnAmount==0 && selRewardList.length == 0) {
        //    alert("请输入退货金额");
        //    return;
        //}
        var returnAmountDifference = $("#ReturnAmountDifference").val() == undefined || $("#ReturnAmountDifference").val() == "" ? 0 : $("#ReturnAmountDifference").val();
        var isAmountDifference = differencetype == 0 ? false : true;
        var couponDifference = $("#CouponDifferenceAmount").val() == undefined || $("#CouponDifferenceAmount").val() == "" ? 0 : $("#CouponDifferenceAmount").val();
        if (form.validate().form()) {
            var pageContent = $('#divPrintwrapper');
            App.blockUI(pageContent, false);

            var rqData = "mallID=" + $("#MallID").val();
            rqData += "&cid=" + $("#ID").val();
            rqData += "&uid=" + $("#UserID").val();
            rqData += "&returnAmount=" + returnAmount;
            rqData += "&returnAmountDifference=" + returnAmountDifference;
            rqData += "&currentReturnID=" + $("#CurrentReturnID").val();
            rqData += "&isAmountDifference=" + isAmountDifference;
            //rqData += "&couponStr=" + JSON.parse($("#couponIDList").val());
            //rqData += "&bussinessStr=" + JSON.parse($("#bussinessIDList").val());
            //rqData += "&couponDifference=" + couponDifference;
            rqData += "&tradeID=" + $("#tradeID").val();
            rqData += "&selRewardList=" + encodeURIComponent(JSON.stringify(selRewardList));
            rqData += "&remarks=" + $("#Remarks").val();
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Bonus/ReturnConsume?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        if (res.success) {

                            $("#divStatus").text("处理成功");
                            $("#divStatus").parent().find("P").attr("style", "display:none");
                            $("#divStatus").parent().find("div").eq(1).attr("style", "display:none");
                            $(".lefttime1").removeClass("lefttime1").addClass("lefttime");
                            if (subType == 0) {
                                $('.print-tab').removeClass('active').eq(1).addClass('active');
                                $('.tab-pane').removeClass('active').eq(1).addClass('active');
                            }

                            setTimeout(function () {
                                window.location.href = Menu.siteUrl + "Bonus/ReturnCommodityBonus/" + $("#ID").val() + "?mallID=" + $("#MallID").val() + "&currentReturnID=" + res.data.CurrentReturnID + "&groupID=" + App.getQueryStringByName('groupID');
                            }, 2000);

                            //window.location.reload();
                        } else {

                            if (res.code == 3101) {
                                res.message = "其他人员正在处理这笔消费退货，您暂时无法进行处理，请稍后重试！";
                            }

                            $('#modal_tip_body').html(res.message);
                            $('#modal_tip').modal('show');
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                                window.location.reload();
                            }, 3000);
                        }

                    } else {
                        window.location.reload();
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('操作失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        window.location.reload();
                    }, 3000);
                }
            });
        }
    }

    jQuery.validator.addMethod("customRequired", function (value, element) {
        value = parseFloat(value);
        return value >= 0 || selRewardList.length > 0;
    }, "请输入合法数字");

    jQuery.validator.addMethod("IsIntGtZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value >= 0;
    }, "请输入合法数字");

    jQuery.validator.addMethod("IsIntGtConsumeAmount", function (value, element) {
        value = parseFloat(value);
        var consumeAmount = parseFloat($("#ConsumeAmount").val());
        return this.optional(element) || value <= consumeAmount;
    }, "请输入合法数字");
    ///Tab切换
    var ulTabsClick = function (obj) {
        var index = $(obj).attr("data-index");
        $("li[name='liTab']").removeClass("active");
        $(obj).addClass("active");
        $("div[name='divContent']").hide();
        $("#divContent" + index).show();
    }

    var showSelCouponBonus = function () {
        selRewardList = [];
        var couponCount = 0;
        var bonusSum = 0;
        $.each($("table#IMSTable tbody tr td input[type='checkbox'][name='item']:checked"), function (i, value) {
            var rewardObj = eval('(' + $(value).attr("data-Data") + ')');
            if (rewardObj.RewardType == 1) {
                couponCount++;
            } else {
                bonusSum += rewardObj.Bonus;
            }

            var selRewardObj = {
                ConsBonusHistoryID: $("#ID").val(),
                ReturnBonusHistoryID: 0,
                CurrentReturnID: 0,
                MallID: $("#MallID").val(),
                UserID: $("#UserID").val(),
                TradeID: $("#tradeID").val(),
                RewardID: rewardObj.PlanID,
                RewardName: rewardObj.PlanName,
                RewardCentent: rewardObj.Name,
                ReturnChannel: 1,
                RewardType: rewardObj.RewardType,
                DistributionChannel: 1,
                CouponID: rewardObj.CouponID,
                CouponName: rewardObj.Name,
                CouponBussinessID: rewardObj.BussinessID,
                CouponVCode: rewardObj.VCode,
                Bonus: rewardObj.Bonus,
                BonusBussinessID: rewardObj.BussinessID,
                BonusRefID: rewardObj.BussinessID,
                BonusAction: rewardObj.BonusAction,
                EventSerialNo: rewardObj.EventSerialNo
            };

            if (rewardObj.RewardType == 2) {
                selRewardObj.RewardCentent = selRewardObj.Bonus + "积分";
            }
            selRewardList.push(selRewardObj);
        });

        $("#spCouponCount").text(couponCount);
        $("#spBonusSum").text(bonusSum);
    }
    //checkbox全选
    var checkAll = function (obj) {
        var checkItem = $("table#IMSTable tbody tr td input[type='checkbox'][name='item']");
        $.uniform.update($(checkItem).prop('checked', $(obj).prop('checked')));
        showSelCouponBonus();

        $(checkItem).click(function () {
            initCheckBoxAction(this);
        });
    }
    //初始化CheckBox动作
    var initCheckBoxAction = function (checkbox) {
        var tbody = $(checkbox).parents("tbody");
        var size = $(tbody).find("tr td input[type='checkbox'][name='item']").size();
        var checkedSize = $(tbody).find("tr td input[type='checkbox'][name='item']:checked").size();
        var checkboxAll = $("input[type='checkbox'][name='all']");
        if (size == checkedSize) {
            $.uniform.update($(checkboxAll).prop("checked", true));
        }
        else {
            $.uniform.update($(checkboxAll).prop("checked", false));
        }
        showSelCouponBonus();
    }

    ///退奖励重试
    var reReturnReward = function (id) {
        var pageContent = $('#form');
        App.blockUI(pageContent, false);
        var rqData = "id=" + id;
        rqData += "&mallID=" + $("#MallID").val();
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Bonus/ReReturnConsumeReward?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success == true) {
                        App.showTips("提交成功！", 1500, function () {
                            setTimeout(function () {
                                window.location.reload();
                            });
                        })
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html('操作失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                    window.location.reload();
                }, 3000);
            }
        });

    };

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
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

        $("#btnSave").click(function () {
            postData(0, 0);
        });

        $("#btnDifferenceSave").click(function () {
            $("#divStatus").text("处理中...");
            postData(1, 1);
        });

        $("#btnSetFailSave").click(function () {
            $("#divStatus").text("处理中...");
            var pageContent = $('#form');
            App.blockUI(pageContent, false);

            var rqData = "mallID=" + $("#MallID").val();
            rqData += "&uid=" + $("#UserID").val();
            rqData += "&curReturnID=" + $("#CurrentReturnID").val();
            rqData += "&cid=" + $("#ID").val();
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Bonus/SetFailReturnBonusHistory?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("提交成功！", 1500, function () {
                                setTimeout(function () {
                                    window.location.reload();
                                });
                            })
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#modal_tip_body').html('操作失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                        //window.location.reload();
                    }, 3000);
                }
            });
        });

        $("#btnAgainSave").click(function () {
            postData(0, 0);
        });
        $("#btnSaveRewardDifference").click(function () {
            if (form.validate().form()) {
                var pageContent = $('#form');
                App.blockUI(pageContent, false);
                var rdDifference = $("#RewardDifferenceAmount").val() == undefined || $("#RewardDifferenceAmount").val() == "" ? 0 : $("#RewardDifferenceAmount").val();
                var rqData = "mallID=" + $("#MallID").val();
                rqData += "&uid=" + $("#UserID").val();
                rqData += "&curReturnID=" + App.getQueryStringByName("currentReturnID");
                rqData += "&rewardDifference=" + rdDifference;
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/Bonus/SetRewardDifference?groupID=" + App.getQueryStringByName('groupID'),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res != null && res != "") {
                            if (res.success == true) {
                                App.showTips("提交成功！", 1500, function () {
                                    setTimeout(function () {
                                        window.location.reload();
                                    });
                                })
                            }
                            else {
                                App.showTips(res.err);
                            }
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        $('#modal_tip_body').html('操作失败，请重试!');
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            //window.location.reload();
                        }, 3000);
                    }
                });
            }
        });

        var isComplete = $("#IsComplete").val();
        if (isComplete == 1) {
            $(".print-wrapper").hide();
            $("#IsSuccessDiv").show();
        }

        var tab = $("#tabs").val();
        //$("#tab" + tab).tab('show');
        if (tab == 3) {
            $('.print-tab').hide();
        }

        $('.print-tab').removeClass('active').eq((tab == 3 ? 0 : tab)).addClass('active');
        $('.tab-pane').removeClass('active').eq(tab).addClass('active');

        $("#ReturnAmount").inputmask("decimal", { digits: 2, allowMinus: false });
        $("#ReturnAmountDifference").inputmask("decimal", { digits: 2, allowMinus: false });

        if (tab == 0) {
            var bonusCode = $("#BonusErrCode").val();
            if (bonusCode == undefined || bonusCode == 1) {
                $("#ReturnAmount").rules("remove");
                $("#ReturnAmount").rules("add", { customRequired: true, IsIntGtZero: true, IsIntGtConsumeAmount: true, messages: { customRequired: "请输入大于等于0的金额", IsIntGtZero: "金额必须大于或等于0", IsIntGtConsumeAmount: "退货金额必须小于等于可退消费金额" } });
            }

            var couponDifference = $("#isCouponDifference").val();
            if (couponDifference == 1) {
                $("#CouponDifferenceAmount").inputmask("decimal", { digits: 2, allowMinus: false });
                $("#CouponDifferenceAmount").rules("remove");
                $("#CouponDifferenceAmount").rules("add", { required: true, messages: { required: "请输入金额" } });
            }

        } else if (tab == 1 && document.getElementById("#ReturnAmountDifference") != null) {
            $("#ReturnAmount").rules("remove");
            $("#ReturnAmountDifference").rules("remove");
            $("#ReturnAmountDifference").rules("add", { required: true, IsIntGtZero: true, messages: { required: "请输入金额", IsIntGtZero: "金额必须大于等于0" } });
        }
        $("#RewardDifferenceAmount").inputmask("decimal", { digits: 2, allowMinus: false });
    }

    return {
        init: function () {
            handleForm();
            window.ulTabsClick = ulTabsClick;
            window.initCheckBoxAction = initCheckBoxAction;
            window.checkAll = checkAll;
            window.reReturnReward = reReturnReward;
        }
    }
}();