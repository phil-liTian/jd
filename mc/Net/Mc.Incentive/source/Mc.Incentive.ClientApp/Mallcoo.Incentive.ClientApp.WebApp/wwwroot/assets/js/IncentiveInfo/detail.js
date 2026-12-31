//满赠基础规则用户额外参与机会相关配置信息Model
var extraChanceInfo = {}

var detail = {
    pageSize: 20,       //每页展示条数
    pageIndex: 1,       //当前页码
    over: false,        //数据是否已加载完（true：已加载完）
    loading: false,     //当前是否正在加载数据（true：正在加载数据）
    meetModel: null,    //消费聚合信息存储
    getBaseInfo: function () {  //满赠活动基本信息
        var postData = {
            IBRID: ibrID,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "IncentiveInfo/GetIncentiveBaseInfoByID", postData, {
            successCallback: function (res) {
                extraChanceInfo.IsExtraChance = res.d.IsExtraChance;
                extraChanceInfo.ExtraChanceExplain = res.d.ExtraChanceExplain;

                var tempBaseInfo1 = doT.template($('#baseInfo_Name').html());
                var html1 = tempBaseInfo1(res.d);
                $("#div_baseInfo_Name").html(html1);

                var tempBaseInfo2 = doT.template($('#baseInfo_desc').html());
                var html2 = tempBaseInfo2(res.d);
                $("#div_baseInfo_desc").html(html2);

                var isGroup = res.d.LevelType == 2;
                if (isGroup){
                    res.d.MallID = $mid;
                    var tempBaseInfoMall = doT.template($('#baseInfo_groupMall').html());
                    var htmlMall = tempBaseInfoMall(res.d);
                    $("#div_baseInfo_mall").html(htmlMall);

                    var tempBaseInfoShop = doT.template($('#baseInfo_groupShop').html());
                    var htmlShop = tempBaseInfoShop(res.d);
                    $("#div_baseInfo_shop").html(htmlShop);
                }else{
                    var tempBaseInfo3 = doT.template($('#baseInfo_shop').html());
                    var html3 = tempBaseInfo3(res.d);
                    $("#div_baseInfo_shop").html(html3);
                }

                //商户过多时，展示/隐藏 动画事件
                detail.shopShowEvent();

                //如果已登陆，则去获取并聚合用户当前的消费额度
                if (!util.isNullOrEmpty($token)) {
                    detail.getMeetCount();
                }
            }
        });
    },
    getMeetCount: function () { //获取当前满赠活动条件的消费聚合
        var postData = {
            IBRID: ibrID,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "IncentiveInfo/GetMeetConditionByIBRID", postData, {
            successCallback: function (res) {
                detail.meetModel = res.d;
                if (!res.d.HasCurrentDayLimitAdvenceRule) {
                    var tempMeetCount = doT.template($('#meetCount').html());
                    var html = tempMeetCount(res.d);
                    $("#div_meetCount").append(html);
                }

                detail.getRuleList(1);
            },
            errorCallback: function (res) {
                if (res.m == 6) {
                    detail.getRuleList(1);
                }
                else {
                    ui_ctrl.mcAlert(res.e, "提示", null, "确定");
                }
            },
            showLoadingFun: function () { } //不需要展示“加载中”的样式
        });
    },
    getRuleList: function (pIndex) {  //获取其对应的所有规则列表（分页）
        if (detail.over) {
            return;
        }
        detail.loading = true;
        if (!detail.meetModel) {
            detail.meetModel = {
                ConsumeMoney: 0,
                ConsumeScore: 0,
                ConsumeNumber: 0
            };
        }
        var postData = {
            IBRID: ibrID,
            MallID: $mid,
            ConsumeMoney: detail.meetModel.ConsumeMoney,
            ConsumeScore: detail.meetModel.ConsumeScore,
            ConsumeNumber: detail.meetModel.ConsumeNumber,
            PageSize: detail.pageSize,
            PageIndex: pIndex
        };
        invokeAPI($SiteDomain_API + "IncentiveInfo/GetIARListByIBRID", postData, {
            successCallback: function (res) {
                if (res.d == null || res.d.length < detail.pageSize) {
                    detail.over = true;
                    if ((res.d == null || res.d.length == 0) && detail.pageIndex == 1) {
                        $('#loadmsg').html('暂无数据');
                    }
                    else {
                        $('#loadmsg').html('以上为全部');
                    }
                }

                var tempMeetCount = doT.template($('#ruleList').html());
                var html = tempMeetCount(res.d);
                $("#div_ruleList").append(html);
                // 当满赠活动只有一个生效的子规则时，子规则详情内容默认展开
                if (res.d && res.d.length == 1) {
                    $(".presentin .div_rule").next("div").toggle();
                    $(".presentin .div_rule").toggleClass("rotate");
                }

                detail.pageIndex += 1;
                detail.loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    btn_NowJoinClick: function () { //立即参与按钮点击事件
        $(document).tapDelegate("#btn_NowJoin", function () {
            var e = $(this);
            if (e.hasClass("disabled")) {
                return;
            }
            //未登陆时，跳转到登陆注册页面
            if (util.isNullOrEmpty($token)) {
                ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
                    app.gotoPage($LoginUrl);
                });
                return;
            }
            var ruleName = e.data("rulename");
            var iarID = e.data("ruleiarid");
            var jctDesc = e.data("rulejctdesc");
            var JoinCountLimit = e.data("rulejoincountlimit");
            var confirmUrl = $SiteDomain + $mid + "/order/confirm?ibrID=" + ibrID + "&iarID=" + iarID + "&ruleName=" + encodeURIComponent(ruleName);
            //立即参与验证
            var postData = {
                IBRID: ibrID,
                IARID: iarID,
                MallID: $mid
            };
            invokeAPI($SiteDomain_API + "order/ConfirmCheck", postData, {
                successCallback: function (res) {
                    confirmUrl += "&userBonus=" + res.d.UserBonus;
                    app.gotoPage(confirmUrl);
                },
                errorCallback: function (res) {
                    e.addClass("disabled");
                    switch (res.m) {
                        case 6009:  //不满足会员等级要求
                            ui_ctrl.mcAlert("本次活动" + jctDesc + "参与哦", "参与失败", null, "确定");
                            break;
                        case 6006:  //积分不足
                            ui_ctrl.mcAlert("当前会员卡可用积分不足", "参与失败", null, "确定");
                            break;
                        case 6018:  //剩余名额为0
                            ui_ctrl.mcAlert("活动太火爆，已经被领光光啦，下次再来吧！", "参与失败", null, "确定");
                            e.text("已抢光");
                            break;
                        case 6030:  //没有参与机会
                            e.text("没有参与机会了");
                            ui_ctrl.mcAlert("你没有参与机会了", "参与失败", null, "确定");
                            break;
                        case 6020:
                            ui_ctrl.mcAlert("抱歉，当前满赠还未正式开始，请等正式开始后再来参与吧！", "参与失败", null, "确定");
                            e.text("未开始");
                            break;
                        case 6021:
                            ui_ctrl.mcAlert("抱歉，当前满赠已结束，下次请赶早！", "参与失败", null, "确定");
                            e.text("已抢光");
                            break;
                        default:
                            if (res && !util.isNullOrEmpty(res.e)) {
                                ui_ctrl.mcAlert(res.e, "参与失败", null, "确定");
                            }
                            else {
                                e.removeClass("disabled");
                            }
                            break;
                    }
                }
            });
        });
    },
    shopShowEvent: function () { //页面的各种展开/收起动画绑定
        //参与商户的 展开/收起 动画 Start
        if ($(".presentin-shop .item1 .inner").height() > 80) {
            $(".presentin-shop .item1 .inner").css({ height: '80px', overflow: 'hidden' });
            $(".presentin-shop .showall").show();
            $(".presentin-shop .showall").click(function() {
                if ($(this).html() == "展开") {
                    $(".presentin-shop .item1 .inner").css({ height: 'auto', overflow: 'auto' });
                    $(".presentin-shop .showall").html("收起");
                } else if ($(this).html() == "收起") {
                    $(".presentin-shop .item1 .inner").css({ height: '80px', overflow: 'hidden' });
                    $(".presentin-shop .showall").html("展开");
                }
            });
        } else {
            $(".presentin-shop .showall").hide();
        }
        //参与商户的 展开/收起 动画 end

        //参与商场的 展开/收起 动画 Start
        if ($(".presentin-mall .item1 .inner").height() > 43) {
            $(".presentin-mall .item1 .inner").css({ height: '43px', overflow: 'hidden' });
            $(".presentin-mall .showall").show();
            $(".presentin-mall .showall").click(function () {
                if ($(this).html() == "展开") {
                    $(".presentin-mall .item1 .inner").css({ height: 'auto', overflow: 'auto' });
                    $(".presentin-mall .showall").html("收起");
                } else if ($(this).html() == "收起") {
                    $(".presentin-mall .item1 .inner").css({ height: '43px', overflow: 'hidden' });
                    $(".presentin-mall .showall").html("展开");
                }
            });
        } else {
            $(".presentin-mall .showall").hide();
        }
        //参与商场的 展开/收起 动画 end
    },
    ruleShowEvent: function () {
        //活动规则的 展开/收起 动画
        $(document).tapDelegate(".presentin .div_rule", function () {
            $(this).next("div").toggle();
            $(this).toggleClass("rotate");
        });
    },
    initData: function () { //初始化数据
        detail.getBaseInfo();
        //未登陆时，可同步获取规则列表（已登陆时，需要等满足当前满赠的消费聚合后才能获取）
        if (util.isNullOrEmpty($token)) {
            detail.getRuleList(1);
        }
    },
    initEvent: function () { //初始化事件绑定
        detail.ruleShowEvent();
        detail.btn_NowJoinClick();
    }
}

var loadNew = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.documentElement.scrollTop || document.body.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !detail.loading) {
        if (detail.pageIndex > 1) {
            detail.getRuleList(detail.pageIndex);
        }
    }
}
// 继续加载（下拉继续加载事件）
window.addEventListener('scroll', loadNew, false);