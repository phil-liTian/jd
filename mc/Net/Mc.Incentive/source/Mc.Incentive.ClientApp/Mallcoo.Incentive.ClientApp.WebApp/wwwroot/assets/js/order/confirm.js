//满赠基础规则用户额外参与机会相关配置信息Model
var extraChanceInfo = {}

//满赠领取页面
var confirm = {
    pageSize: 30,            //每页展示条数
    pageIndex: 1,            //当前页面
    loading: false,          //当前是否正在加载数据
    over: false,             //当前是否已经加载完数据
    getSMTListOne: false,    //当前是否加载过小票列表的数据
    divChoose: "countInfo",   //当前展示的div（countInfo：领取数量，smtList：小票列表）
    ruleInfo: null,          //规则信息
    smtTotal: {              //当前选择的小票相关信息
        idArray: [],         //当前选择的小票ID数组
        curnum: 0,           //当前选择的小票总条数
        sumAmount: 0,        //当前选择的小票总金额
        sumBonus: 0,         //当前选择的小票总积分
        maxcount: 0,         //当前最多可领取次数（默认是0）
        v: 1,                //当前选择的领取数量（默认是1）
        dayString: ""        //当前选择的小票的日期（yyyyMMdd），如果是每日累计，则此列有值，否则为""
    },
    getRuleInfo: function () {  //获取满赠规则详细信息
        var postData = {
            IBRID: ibrID,
            IARID: iarID,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "order/GetIARInfoByID", postData, {
            successCallback: function (res) {
                confirm.ruleInfo = res.d;
                extraChanceInfo.IsExtraChance = res.d.IsExtraChance;
                extraChanceInfo.ExtraChanceExplain = res.d.ExtraChanceExplain;

                //满赠详细规则基本信息
                var tempBaseInfo = doT.template($('#ruleInfo').html());
                var html = tempBaseInfo(res.d);
                $("#div_RuleInfo").append(html);
                //满赠领取数量展示
                var tempSMTGetCount = doT.template($('#smtGetCount').html());
                var htmlSMTGetCount = tempSMTGetCount(confirm.smtTotal);
                $("#div_GetCount").html(htmlSMTGetCount);

                //加减控件初始化
                confirm.mcCountInit();
            }
        });
    },
    //消费记录小票列表（分页）
    getSMTList: function (pIndex) {
        if (confirm.over) {
            return;
        }
        confirm.loading = true;
        var postData = {
            IBRID: ibrID,
            IARID: iarID,
            MallID: $mid,
            PageSize: confirm.pageSize,
            PageIndex: pIndex,
            IncentiveType: 0 //所有数据
        };
        invokeAPI($SiteDomain_API + "order/GetCBHByPage", postData, {
            successCallback: function (res) {
                if (res.d == null || res.d.length < confirm.pageSize) {
                    confirm.over = true;
                    if ((res.d == null || res.d.length == 0) && confirm.pageIndex == 1) {
                        $('#loadmsg').html('暂无数据');
                    }
                    else {
                        $('#loadmsg').html('以上为全部');
                    }
                }
                var tempSmtList = doT.template($('#smtList').html());
                var html = tempSmtList(res.d);
                $("#div_smtList").append(html);

                confirm.pageIndex += 1;
                confirm.loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //消费记录-请选择按钮
    btn_selectSMT_Click: function () {
        //展示小票列表相关
        confirm.switch_SMTandSum("smtList");

        location.hash = "smtList"; //给url加上锚点
        //当点击“请选择”时，才会去开始加载小票列表数据
        if (confirm.getSMTListOne) {
            return;
        }
        confirm.getSMTListOne = true;
        confirm.getSMTList(1);

        //“选好了”固底展示
        var tempSMTSumInfo = doT.template($('#smtSumInfo').html());
        var html = tempSMTSumInfo();
        $("#div_selectOK").html(html);
    },
    //“选好了” 按钮
    btn_SelectOK: function () {
        //展示领取数量相关
        confirm.switch_SMTandSum("countInfo");

        location.hash = "countInfo"; //给url加上锚点

        //计算当前最多可以领取多少份满赠
        confirm.getMaxCount();

        //满赠领取数量展示
        var tempSMTGetCount = doT.template($('#smtGetCount').html());
        var htmlSMTGetCount = tempSMTGetCount(confirm.smtTotal);
        $("#div_GetCount").html(htmlSMTGetCount);

        //加减控件初始化
        confirm.mcCountInit();
    },
    //选择小票页面和选好之后的页面互相切换
    switch_SMTandSum: function (switchType) {
        //展示领取数量页面
        if (switchType == "countInfo") {
            //赠品内容
            $("#p_giftContent").show();
            //“赠品内容”文字
            $("#div_giftInfo").show();
            //友情提示
            $("#p_prompt").show();
            //“确认参与”按钮
            $("#btn_submit").show();
            //满赠领取数量
            $("#div_GetCount").show();
            //“请选择消费记录” 文字
            $("#h_pSelect").hide();
            //小票列表
            $("#div_smtList").hide();
            //“选好了”固底相关展示
            $("#div_selectOK").hide();

            $('#loadmsg').hide();
        }
        else if (switchType == "smtList") { //展示小票列表页面
            //赠品内容
            $("#p_giftContent").hide();
            //“赠品内容”文字
            $("#div_giftInfo").hide();
            //友情提示
            $("#p_prompt").hide();
            //“确认参与”按钮
            $("#btn_submit").hide();
            //满赠领取数量
            $("#div_GetCount").hide();
            //“请选择消费记录” 文字
            $("#h_pSelect").show();
            //小票列表
            $("#div_smtList").show();
            //“选好了”固底相关展示
            $("#div_selectOK").show();

            $('#loadmsg').show();
        }
    },
    //小票列表选择事件
    smtListClick: function () {
        //求选中 单选框/复选框 总和
        $(document).tapDelegate(".expendlist .item", function () {
            var e = $(this);
            if (e.hasClass("disabled")) {
                return;
            }
            e.toggleClass("cur");
            confirm.smtTotal.curnum = $(".expendlist .item.cur").length;

            $("#barnum").html(confirm.smtTotal.curnum);
            confirm.smtTotal.idArray = [];

            //单笔消费
            if (confirm.ruleInfo.IsSingleConsume && confirm.smtTotal.curnum == 1) {
                confirm.smtTotal.dayString = "one";
            }
            else { //每日或累计消费
                confirm.smtTotal.dayString = "";
            }

            setTotal();//求总和

            //选中某张小票后，置灰其它互斥的小票
            confirm.disabledOrNo();
        });
        function setTotal() {
            var sumAmount = 0;
            var sumBonus = 0;
            $(".expendlist .item.cur").each(function () {
                var e = $(this);
                var curprice = e.data("amount");
                var curbonus = e.data("bonus");
                sumAmount = Calc.Add(sumAmount, parseFloat(curprice))
                sumBonus += parseInt(curbonus);

                var id = e.data("id");
                confirm.smtTotal.idArray.push(id);
                //单笔消费
                if (confirm.smtTotal.dayString != "one") {
                    confirm.smtTotal.dayString = e.data("daystring");   //每日或累计消费
                }
            });
            confirm.smtTotal.sumAmount = sumAmount;
            confirm.smtTotal.sumBonus = sumBonus;
            $("#totalprice").html(confirm.smtTotal.sumAmount);
            $("#totalbonus").html(confirm.smtTotal.sumBonus);
        }

    },

    //置灰或恢复置灰的小票记录行
    disabledOrNo: function () {
        $(".expendlist .item").each(function () {
            var e = $(this);

            //直接将此小票解除置灰
            if (e.hasClass("disabled") && e.data("cbhstate") == 1) {
                e.removeClass("disabled");
            }

            //要至少选择了一张小票后才可能有置灰操作
            if (confirm.smtTotal.idArray.length == 0) { return; }
            //已经置灰或已经被选中的小票不能再置灰
            if (e.hasClass("disabled") || e.hasClass("cur")) { return; }

            //每日累计消费，置灰其它不同日期的小票
            confirm.disabled_day(e);

            //设置了最大的消费限制，选择到最大后，置灰其它所有小票
            confirm.disabled_ConsumeMax(e);
        });
    },
    //每日累计消费，置灰其它不同日期的小票
    disabled_day: function (e) {
        //如果是设置的每日累计消费 或 单笔消费，则需要对小票做互斥
        if (confirm.ruleInfo.IsEverydayHeapConsume || confirm.ruleInfo.IsSingleConsume) {
            //当前小票与已选择的小票的日期不一致，需要置灰
            if (e.data("daystring") != confirm.smtTotal.dayString) {
                e.addClass("disabled");
            }
        }
    },
    //设置了最大的消费限制，选择到最大后，置灰其它所有小票
    disabled_ConsumeMax: function (e) {
        //按消费笔数
        if (confirm.ruleInfo.IsConsumeNumber) {
            //设置了最大笔数，且当前选择到了最大笔数限制
            if (confirm.ruleInfo.ConsumeNumberMax > 0 && confirm.smtTotal.idArray.length >= confirm.ruleInfo.ConsumeNumberMax) {
                var smtID = e.data("id");
                if ($.inArray(smtID, confirm.smtTotal.idArray) == -1) {
                    e.addClass("disabled");
                }
            }
        }

        //按消费额度
        if (confirm.ruleInfo.IsConsumeQuota) {
            //按消费金额 且 设置了最大消费金额限制
            if (confirm.ruleInfo.IsConsumeMoney && confirm.ruleInfo.ConsumeMoneyMax > 0) {
                //当前选择的小票金额 + 选择的小票总金额 不能超过设置的最大金额
                var smtAmount = parseFloat(e.data("amount"));
                if (smtAmount + confirm.smtTotal.sumAmount > confirm.ruleInfo.ConsumeMoneyMax) {
                    e.addClass("disabled");
                }
            }
            //按消费积分 且 设置了最大消费积分限制
            if (confirm.ruleInfo.IsConsumeScore && confirm.ruleInfo.ConsumeScoreMax > 0) {
                //当前选择的小票积分 + 选择的小票总积分 不能超过设置的最大积分
                var smtAmount = parseFloat(e.data("bonus"));
                if (smtAmount + confirm.smtTotal.sumBonus > confirm.ruleInfo.ConsumeScoreMax) {
                    e.addClass("disabled");
                }
            }
        }

    },
    //计算当前最多可以领取多少份满赠
    getMaxCount: function () {
        //当用户选择小票后，计算其最多可以领取多少次赠品
        if (confirm.smtTotal.idArray && confirm.smtTotal.idArray.length > 0) {
            //注：
            //1. 假设用户选中的都是正常且可用的小票（单笔消费、每日累计消费、活动期间累计消费）
            //2. 选择时有js控制，若单笔时则不会选择到多笔，若每日累计消费时，则不会选择到不同天的小票
            var amount1 = parseFloat(confirm.ruleInfo.ConsumeMoney);
            var amount2 = parseFloat(confirm.smtTotal.sumAmount);
            var bonus1 = parseFloat(confirm.ruleInfo.ConsumeScore);
            var bonus2 = parseFloat(confirm.smtTotal.sumBonus);
            var count1 = parseFloat(confirm.ruleInfo.ConsumeNumber);
            var count2 = parseFloat(confirm.smtTotal.curnum);
            //注：最多领取数量的计算规则描述如下：
            //1. 如果既按消费额度又按消费笔数，则最多可领取数量为两者与用户选择的相关数量比值的最小值（金额除以用户金额，笔数除以用户笔数，取最小倍数）
            //2. 如果只有消费额度或只有消费笔数，则分别按照其自己的数值计算最多可领取数量
            //按消费额度
            if (confirm.ruleInfo.IsConsumeQuota) {
                //按消费金额
                if (confirm.ruleInfo.IsConsumeMoney) {
                    //舍去小数的整数
                    confirm.smtTotal.maxcount = Math.round((amount2 / amount1) - 0.5);
                }
                //按消费积分
                if (confirm.ruleInfo.IsConsumeScore) {
                    //舍去小数的整数
                    confirm.smtTotal.maxcount = Math.round((bonus2 / bonus1) - 0.5);
                }
            }
            //按消费笔数
            if (confirm.ruleInfo.IsConsumeNumber) {
                //舍去小数的整数
                var count = Math.round((count2 / count1) - 0.5);
                if (!confirm.ruleInfo.IsConsumeQuota) {
                    confirm.smtTotal.maxcount = count;
                }
                else {
                    if (count < confirm.smtTotal.maxcount) {
                        confirm.smtTotal.maxcount = count;
                    }
                }
            }
        }
        else {
            confirm.smtTotal.maxcount = 0;
        }

        if (confirm.smtTotal.maxcount < 0) {
            confirm.smtTotal.maxcount = 0;
        }

        //最多可领取数量不能超过剩余参与名额
        if (confirm.smtTotal.maxcount > confirm.ruleInfo.StoreOverJoinCount) {
            confirm.smtTotal.maxcount = confirm.ruleInfo.StoreOverJoinCount;
        }
        //最多可领取数量不能超过领取限制（每人每次只可领一个）
        if (confirm.ruleInfo.ReceiveLimit == 2 && confirm.smtTotal.maxcount > 1) {
            confirm.smtTotal.maxcount = 1;
        }
            //最多可领取数量不能超过领取限制（每人每次领取份数限制）
        else if (confirm.ruleInfo.ReceiveLimit == 3 && confirm.smtTotal.maxcount > confirm.ruleInfo.ReceiveLimitCount) {
            confirm.smtTotal.maxcount = confirm.ruleInfo.ReceiveLimitCount;
        }
        //将当前领取数量初始化为：1
        confirm.smtTotal.v = 1;
    },
    //提交订单
    submitOrder: function () {
        //基本数据验证 Start
        //未选择小票
        if (!confirm.smtTotal.idArray || confirm.smtTotal.idArray.length == 0) {
            ui_ctrl.mcAlert("请先选择小票", "提示", null, "确定");
            return;
        }
        //选择的参与数量为0
        if (confirm.smtTotal.v <= 0) {
            ui_ctrl.mcAlert("请至少领取一份（参与数量不能为0）", "提示", null, "确定");
            return;
        }
        //最多可领取数量不能超过剩余参与名额
        if (confirm.ruleInfo.StoreOverJoinCount <= 0) {
            confirm.btnSubmitDisabled("已抢光");
            ui_ctrl.mcAlert("活动太火爆，已经被领光光啦，下次再来吧！", "参与失败", null, "确定");
            return;
        }
        //当前选择的小票连领取一份都不够
        if (confirm.smtTotal.maxcount == 0) {
            ui_ctrl.mcAlert("抱歉，您当前选择的小票还差一点才能领取一份满赠", "提示", null, "确定");
            return;
        }
        //验证积分是否足够
        if (confirm.ruleInfo.IsSubtractScore) {
            if (userBonus < (confirm.ruleInfo.SubtractScore * confirm.smtTotal.v)) {
                ui_ctrl.mcAlert("抱歉，您当前积分不足，无法参与此活动", "提示", null, "确定");
                return;
            }
        }
        //基本数据验证 End

        //参与提示 Start
        var joinMsg = "一旦参与后不可取消，是否确认参与？";
        if (confirm.ruleInfo.IsSubtractScore) {
            joinMsg = "参与此活动将会消耗" + (confirm.ruleInfo.SubtractScore * confirm.smtTotal.v) + "积分，且一旦参与后不可取消，是否确认参与？";
        }
        ui_ctrl.mcDialog(joinMsg, "确定", function () {
            //提交订单数据
            confirm.orderDataPost();
        }, "取消", function () { return; });
        //参与提示 End
    },
    //提交订单数据
    orderDataPost: function () {
        confirm.btnSubmitDisabled("提交数据中……");
        var postData = {
            IBRID: ibrID,
            IARID: iarID,
            MallID: $mid,
            SendIARCount: confirm.smtTotal.v,
            SmallTicketIDList: confirm.smtTotal.idArray,
            DataSource: $type
        };
        invokeAPI($SiteDomain_API + "order/SubmitOrder", postData, {
            successCallback: function (res) {
                var isSuccess_Int = 0;
                //订单创建成功
                if (res.d.IsSuccess) {
                    isSuccess_Int = 1;
                }
                var url = $SiteDomain + $mid + "/order/info?id=" + res.d.OrderID + "&isSuccess=" + isSuccess_Int;
                app.gotoPage(url);
            },
            errorCallback: function (res) {
                switch (res.m) {
                    case 6018:
                        confirm.btnSubmitDisabled("已抢光");
                        ui_ctrl.mcAlert("活动太火爆，已经被领光光啦，下次再来吧！", "参与失败", null, "确定");
                        break;
                    case 6009:
                        confirm.btnSubmitDisabled("会员等级不满足");
                        ui_ctrl.mcAlert("本次活动" + confirm.ruleInfo.JoinCardTypeDesc + "参与哦", "参与失败", null, "确定");
                        break;
                    case 6020:
                        confirm.btnSubmitDisabled("未开始");
                        ui_ctrl.mcAlert("抱歉，本次活动还未开始", "参与失败", null, "确定");
                        break;
                    case 6021:
                        confirm.btnSubmitDisabled("已结束");
                        ui_ctrl.mcAlert("抱歉，本次活动已结束", "参与失败", null, "确定");
                        break;
                    case 6030:
                        confirm.btnSubmitDisabled("没有参与机会了");
                        ui_ctrl.mcAlert("你没有参与机会了", "参与失败", null, "确定");
                        break;
                    case 6019:
                        ui_ctrl.mcDialog("当前只有" + res.d.StoreOverJoinCount + "个名额咯，最多只能领取" + res.d.StoreOverJoinCount + "个了，依然确认参与吗？" + confirm.getSubtractScoreDesc(res.d.StoreOverJoinCount), "确定", function () {
                            confirm.smtTotal.v = res.d.StoreOverJoinCount;
                            //提交订单数据
                            confirm.orderDataPost();
                        }, "取消", function () { confirm.btnSubmitDisabled("参与失败"); });
                        break;
                    default:
                        confirm.btnSubmitDisabled("参与失败");
                        ui_ctrl.mcAlert(res.e, "参与失败", null, "确定");
                        break;
                }
            }
        });
    },
    //依然确认参与的积分扣减提示
    getSubtractScoreDesc: function (overCount) {
        var subtractScoreDesc = "";
        if (confirm.ruleInfo.IsSubtractScore) {
            subtractScoreDesc = "确认参与只扣减" + overCount + "个名额所需积分值";
        }
        return subtractScoreDesc;
    },
    //确认参与按钮置灰
    btnSubmitDisabled: function (content) {
        var e = $("#btn_submit");
        e.addClass("disabled");
        e.text(content);
    },
    //重写页面的返回触发事件
    backChange: function () {
        $(".icon-back_previous").removeAttr("data-back");
        $(document).tapDelegate(".icon-back_previous", function () {
            if ($IsFromApp) {
                appNative.backPage();
            }
            else {
                if (document.referrer == '' && history.length == 1) {
                    window.location.href = $HomeUrl;
                    return;
                }
                history.go(-1);
            }
        });
    },
    //加减控件初始化
    mcCountInit: function () {
        //控件默认的最大值、最小值和当前值都是1，即使用户选择的小票的领取数量小于1
        var min = 1;
        var max = 1;
        var v = 1;
        if (confirm.smtTotal.maxcount > max) {
            max = confirm.smtTotal.maxcount;
        }
        if (confirm.smtTotal.maxcount > 0) {
            v = confirm.smtTotal.maxcount;
        }
        confirm.smtTotal.v = v;
        $(".mc_count").mcCount({
            min: min,
            v: v,
            max: max,
            callback: function (v) {
                confirm.smtTotal.v = v;
            }
        });
    },
    initData: function () { //初始化数据
        //初始化页面元素展示/隐藏
        confirm.switch_SMTandSum("countInfo");

        confirm.getRuleInfo();
    },
    initEvent: function () {    //初始化事件绑定
        //重写页面的返回触发事件
        confirm.backChange();
        //“请选择”
        $(document).tapDelegate("#btn_selectSMT", function () {
            confirm.btn_selectSMT_Click();
        });
        //小票列表选择事件
        confirm.smtListClick();
        //“选好了”
        $(document).tapDelegate("#btn_SelectOK", function () {
            confirm.btn_SelectOK();
        });

        //确认参与
        $(document).tapDelegate("#btn_submit", function () {
            if ($(this).hasClass("disabled")) {
                return;
            }
            confirm.submitOrder();
        });
    }
}

var loadNew = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.documentElement.scrollTop || document.body.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !confirm.loading) {
        confirm.getSMTList(confirm.pageIndex);
    }
}
// 继续加载
window.addEventListener('scroll', loadNew, false);

//返回时触发事件
window.onpopstate = function (event) {
    if (location.hash.indexOf("#smtList") > -1) {
        //展示小票列表相关
        confirm.switch_SMTandSum("smtList");
    }
    else {
        //展示领取数量相关
        confirm.switch_SMTandSum("countInfo");
    }
};