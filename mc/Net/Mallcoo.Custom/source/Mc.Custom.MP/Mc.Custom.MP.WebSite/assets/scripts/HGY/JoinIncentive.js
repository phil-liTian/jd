;
var Edit = function () {
    var clcItem = { count: 0, money: 0, bonus: 0, maxcount: 0, v: 1, dayString: "" }
    var selectIDS = []
    var selectRule = null;
    var baseRule = null;
    var initPage = function () {
        baseRule = JSON.parse(decodeURIComponent($("#BaseRule").val()))
        $('body').on('click', '#joinModalDialog input[type="checkbox"]', function (e) {
            var isAll = $(this).data("set");
            if ($(this).is(":checked")) {
                if (isAll == "allcardcheckboxes") {
                    $("#joinModalDialog .group-checkable").attr("checked", true);
                    $("#joinModalDialog .group-checkable").parent().addClass('checked');
                    $('#joinModalDialog tbody input[type="checkbox"]').each(function (idx, inner) {
                        console.log(inner)
                        $(inner).attr("checked", true);
                        $(inner).parent().addClass('checked');
                        $(inner).closest("tr").find("input[type='text'],select").removeAttr("disabled");
                    });
                }
                else {
                    $(this).attr("checked", true);
                    $(this).parent().addClass('checked');
                    $(this).closest("tr").find("input[type='text'],select").removeAttr("disabled");
                }
            }
            else {
                if (isAll == "allcardcheckboxes") {
                    $("#joinModalDialog .group-checkable").attr("checked", false);
                    $("#joinModalDialog .group-checkable").parent().removeClass('checked');
                    $('#joinModalDialog tbody input[type="checkbox"]').each(function (idx, inner) {
                        $(inner).attr("checked", false);
                        $(inner).parent().removeClass('checked');
                        $(inner).closest("tr").find("input[type='text'],select").attr("disabled", true);
                    });
                }
                else {
                    $(this).attr("checked", false);
                    $(this).closest("tr").find("input[type='text'],select").attr("disabled", true);
                    $(this).parent().removeClass('checked');
                }
            }

            // 全部选中
            var tablechecks = $("#joinModalDialog tbody").find('input[type="checkbox"]');
            var all_checked = allchecked(tablechecks);
            if (all_checked) {
                $("#joinModalDialog .group-checkable").attr("checked", true);
                var clear = setTimeout(function () {
                    $("#joinModalDialog .group-checkable").parent().addClass('checked');
                    clearTimeout(clear);
                }, 100);
            } else {
                $("#joinModalDialog .group-checkable").attr("checked", false);
                var clear = setTimeout(function () {
                    $("#joinModalDialog .group-checkable").parent().removeClass('checked');
                    clearTimeout(clear);
                }, 100);
            }
            // 计算选中项目的值
            selectIDS = []
            clcItem = { count: 0, money: 0, bonus: 0, maxcount: 0, v: 1, dayString: "" }
            $.each(tablechecks, function (i, item) {
                if ($(item).prop('checked')) {
                    clcItem.count += 1;
                    var rule_obj = JSON.parse(decodeURIComponent($(item).closest("td").data("con")))
                    selectIDS.push(rule_obj.ID)
                    clcItem.money += rule_obj.RealAmount
                    clcItem.bonus += rule_obj.RealBonus
                }
            })

            if (clcItem.count == 0) {
                $(".select_row").hide()
            }
            else {
                $(".select_row").show()
                $("#sel_count").text(clcItem.count);
                $("#sel_amount").text(clcItem.money);
                $("#sel_bonus").text(clcItem.bonus);
                getMaxCount();
                $("#ReceiveLimitCount").text(clcItem.maxcount);
                $("input[name='maxCount']").TouchSpin({
                    min: 1,
                    max: clcItem.maxcount,
                });
            }
        });

        $("#Mobile,#CardNo").keydown(function (event) {
            if (event.keyCode == 13) {
                searchConsumeList()
            }
        })
    }

    // 计算限购数量
    var getMaxCount = function () {
        if (clcItem.count > 0) {
            //注：
            //1. 假设用户选中的都是正常且可用的小票（单笔消费、每日累计消费、活动期间累计消费）
            //2. 选择时有js控制，若单笔时则不会选择到多笔，若每日累计消费时，则不会选择到不同天的小票
            var amount1 = parseFloat(selectRule.ConsumeMoney);
            var amount2 = parseFloat(clcItem.money);
            var bonus1 = parseFloat(selectRule.ConsumeScore);
            var bonus2 = parseFloat(clcItem.bonus);
            var count1 = parseFloat(selectRule.ConsumeNumber);
            var count2 = parseFloat(clcItem.count);
            //注：最多领取数量的计算规则描述如下：
            //1. 如果既按消费额度又按消费笔数，则最多可领取数量为两者与用户选择的相关数量比值的最小值（金额除以用户金额，笔数除以用户笔数，取最小倍数）
            //2. 如果只有消费额度或只有消费笔数，则分别按照其自己的数值计算最多可领取数量
            //按消费额度
            if (baseRule.IsConsumeQuota) {
                //按消费金额
                if (baseRule.IsConsumeMoney) {
                    //舍去小数的整数
                    clcItem.maxcount = Math.round((amount2 / amount1) - 0.5);
                }
                //按消费积分
                if (baseRule.IsConsumeScore) {
                    //舍去小数的整数
                    clcItem.maxcount = Math.round((bonus2 / bonus1) - 0.5);
                }
            }
            //按消费笔数
            if (baseRule.IsConsumeNumber) {
                //舍去小数的整数
                var count = Math.round((count2 / count1) - 0.5);
                if (!baseRule.IsConsumeQuota) {
                    clcItem.maxcount = count;
                }
                else {
                    if (count < clcItem.maxcount) {
                        clcItem.maxcount = count;
                    }
                }
            }
        }
        else {
            clcItem.maxcount = 0;
        }

        if (clcItem.maxcount < 0) {
            clcItem.maxcount = 0;
        }

        //最多可领取数量不能超过剩余参与名额
        if (clcItem.maxcount > selectRule.StoreOverJoinCount) {
            clcItem.maxcount = selectRule.StoreOverJoinCount;
        }
        //最多可领取数量不能超过领取限制（每人每次只可领一个）
        if (selectRule.ReceiveLimit == 2 && clcItem.maxcount > 1) {
            clcItem.maxcount = 1;
        }
        //最多可领取数量不能超过领取限制（每人每次领取份数限制）
        else if (selectRule.ReceiveLimit == 3 && clcItem.maxcount > selectRule.ReceiveLimitCount) {
            clcItem.maxcount = selectRule.ReceiveLimitCount;
        }
        //将当前领取数量初始化为：1
        clcItem.v = 1;
    }


    //判断是否全部选中
    var allchecked = function (o) {
        var all_checked = true;
        if (o.length == 0) {
            if (!$("#joinModalDialog thead").find('input[type="checkbox"]').prop('checked')) {
                all_checked = false;
                return false;
            }
        }
        o.each(function () {
            //判断是否全选
            if (this.checked == false) {
                all_checked = false;
                return false;
            }
        });
        return all_checked;
    }

    //获取分页列表
    var searchConsumeList = function () {

        var postData = {
            mallId: $("#MallID").val(),
            rid: $("#RBID").val(),
            mobile: $("#Mobile").val(),
            cardNo: $("#CardNo").val(),
            iarid: $("#IARID").val(),
        };
        if (postData.mobile) {
            //手机号校验
            if (postData.mobile.length != 11 || !/(^[0-9]{11}$)/.test(postData.mobile)) {
                App.showTips("请输入合法的手机号");
                return false;
            }
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/HGY/UserConsumeListView",
            success: function (res) {
                if (res != null && res != "") {
                    $('#consumeList').html(res);
                } else {
                    $('#consumeList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }


    var join = function (rid, rules) {
        var rule = JSON.parse(decodeURIComponent(rules))
        selectRule = rule;
        $("#rule_name").text(rule.Name);
        $("#rule_condition").text("消费满" + rule.ConsumeMoney + "元");
        var limit_desc = "无限制";
        if (rule.JoinCountLimit == 3) {
            limit_desc = "活动期间参与次数限制";
        }
        if (rule.JoinCountLimit == 2) {
            limit_desc = "每日参与次数限制";
        }
        $("#rule_limit").text(limit_desc);
        $("#IARID").val(rule.ID);
        $("#rule_score").text(rule.IsSubtractScore ? "扣减" : "不扣减");

        $(".select_row").hide()
        selectIDS = []
        clcItem = { count: 0, money: 0, bonus: 0, maxcount: 0, v: 1, dayString: "" }

        searchConsumeList();
        $("#joinModalDialog").modal("show")
    }

    var joinIncentive = function () {
        if (selectRule == null) {
            App.showTips("请选择满赠规则");
            return false;
        }
        var postData = {
            mallId: $("#MallID").val(),
            ibrid: $("#RBID").val(),
            iarid: selectRule.ID,
            count: $("input[name='maxCount']").val(),
            ticketIDS: selectIDS,
            uid: $("#SelectUID").val(),
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/HGY/DoJoinIncentive",
            success: function (res) {
                if (res.success) {
                    // 成功页
                    $("#Mobile").val("")
                    $("#CardNo").val("")
                    $("#joinModalDialog").modal("hide")
                    $("#joinSuccess").modal("show")
                } else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }
    return {
        init: function () {
            initPage();
        },
        searchConsume: searchConsumeList,
        join: join,
        joinIncentive: joinIncentive
    };

}();