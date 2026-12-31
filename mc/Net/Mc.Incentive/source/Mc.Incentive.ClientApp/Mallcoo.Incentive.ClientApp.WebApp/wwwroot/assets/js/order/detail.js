//满赠参与详情

var detail = {
    orderID: 0,  //满赠参与订单ID
    btnProcess: false,  //当前点击的按钮是否在与后台交互处理数据中（false：否）
    //获取参与详情的基本记录
    getBaseInfo: function () {
        var postData = {
            ID: id,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "Order/GetOrderBaseInfo", postData, {
            successCallback: function (res) {
                detail.orderID = res.d.ID;
                //订单状态
                var tempOrderStateInfo = doT.template($('#orderStateInfo').html());
                var htmlOrderStateInfo = tempOrderStateInfo(res.d);
                $("#div_orderStateInfo").html(htmlOrderStateInfo);

                //订单基本信息
                var tempOrderBaseInfo = doT.template($('#orderBaseInfo').html());
                var htmlOrderBaseInfo = tempOrderBaseInfo(res.d);
                $("#div_orderBaseInfo").html(htmlOrderBaseInfo);

                //领取数量和使用积分
                var tempCountInfo = doT.template($('#countInfo').html());
                var htmlCountInfo = tempCountInfo(res.d);
                $("#div_countInfo").html(htmlCountInfo);

                //只有当订单状态处于参与成功时，才会展示“赠品明细”和“参与此活动的消费记录”
                if (res.d.OrderState === 1) {
                    detail.sendList(res.d);

                    detail.sendDivShow();
                }
            }
        });
    },
    //展示 赠品明细 和 参与此活动的消费记录
    sendDivShow: function () {
        $("#p_sendtit").show();
        $("#div_sendInfo").show();
    },
    //赠品列表
    sendList: function (data) {
        var sendAll = {
            IsSameSubGroup: data.IsSameSubGroup, // 是否相同子集团
            IsCurrentMall: data.IsCurrentMall, // 是否本商场
            sendScoreList_OK: [],   //积分成功列表
            sendScoreList_Wait: [], //积分等待列表
            sendScoreList_Fail: [], //积分失败列表
            sendCouponList_OK: [],  //发券成功列表
            sendCouponList_Wait: [],//发券等待列表
            sendCouponList_Fail: [],//发券失败列表
            sendLotterList_OK: [],  //发抽奖成功列表
            sendLotterList_Wait: [],//发抽奖等待列表
            sendLotterList_Fail: [] //发抽奖失败列表
        }
        //积分
        if (data.SendScoreList && data.SendScoreList.length > 0) {
            for (var i = 0; i < data.SendScoreList.length; i++) {
                var sendScore = data.SendScoreList[i];
                if (sendScore.SendState == 2) { //发送成功
                    sendAll.sendScoreList_OK.push(sendScore);
                }
                else if (sendScore.SendState == 1) { //等待发送
                    sendAll.sendScoreList_Wait.push(sendScore);
                }
                else if (sendScore.SendState == 3) { //发送失败
                    sendAll.sendScoreList_Fail.push(sendScore);
                }
            }
        }
        //卡券
        if (data.SendCouponList && data.SendCouponList.length > 0) {
            for (var i = 0; i < data.SendCouponList.length; i++) {
                var sendCoupon = data.SendCouponList[i];
                if (sendCoupon.SendState == 2) { //发送成功
                    sendAll.sendCouponList_OK.push(sendCoupon);
                }
                else if (sendCoupon.SendState == 1) { //等待发送
                    sendAll.sendCouponList_Wait.push(sendCoupon);
                }
                else if (sendCoupon.SendState == 3) { //发送失败
                    sendAll.sendCouponList_Fail.push(sendCoupon);
                }
            }
        }
        //抽奖
        if (data.SendLotteryList && data.SendLotteryList.length > 0) {
            for (var i = 0; i < data.SendLotteryList.length; i++) {
                var sendLotter = data.SendLotteryList[i];
                if (sendLotter.SendState == 2) { //发送成功
                    sendAll.sendLotterList_OK.push(sendLotter);
                }
                else if (sendLotter.SendState == 1) { //等待发送
                    sendAll.sendLotterList_Wait.push(sendLotter);
                }
                else if (sendLotter.SendState == 3) { //发送失败
                    sendAll.sendLotterList_Fail.push(sendLotter);
                }
            }
        }
        //隐藏“一键补领”按钮
        $("#btn_AllSend").hide();
        //赠品明细-领取成功
        if ((sendAll.sendScoreList_OK && sendAll.sendScoreList_OK.length > 0)
            || sendAll.sendCouponList_OK && sendAll.sendCouponList_OK.length > 0
            || sendAll.sendLotterList_OK && sendAll.sendLotterList_OK.length > 0) {
            var tempGiftInfo_Success = doT.template($('#giftInfo_Success').html());
            var htmlGiftInfo_Success = tempGiftInfo_Success(sendAll);
            $("#div_giftInfo_Success").html(htmlGiftInfo_Success);
            $("#div_giftInfo_Success").show();
        }
        else {
            $("#div_giftInfo_Success").html("");
            $("#div_giftInfo_Success").hide();
        }

        //赠品明细-领取中
        if ((sendAll.sendScoreList_Wait && sendAll.sendScoreList_Wait.length > 0)
            || sendAll.sendCouponList_Wait && sendAll.sendCouponList_Wait.length > 0
            || sendAll.sendLotterList_Wait && sendAll.sendLotterList_Wait.length > 0) {
            var tempGiftInfo_Wait = doT.template($('#giftInfo_Wait').html());
            var htmlGiftInfo_Wait = tempGiftInfo_Wait(sendAll);
            $("#div_giftInfo_Wait").html(htmlGiftInfo_Wait);
            $("#div_giftInfo_Wait").show();
        }
        else {
            $("#div_giftInfo_Wait").html("");
            $("#div_giftInfo_Wait").hide();
        }
        //赠品明细-领取失败
        if ((sendAll.sendScoreList_Fail && sendAll.sendScoreList_Fail.length > 0)
            || sendAll.sendCouponList_Fail && sendAll.sendCouponList_Fail.length > 0
            || sendAll.sendLotterList_Fail && sendAll.sendLotterList_Fail.length > 0) {
            var tempGiftInfo_Fail = doT.template($('#giftInfo_Fail').html());
            var htmlGiftInfo_Fail = tempGiftInfo_Fail(sendAll);
            $("#div_giftInfo_Fail").html(htmlGiftInfo_Fail);
            $("#div_giftInfo_Fail").show();

            //展示“一键补领”按钮
            $("#btn_AllSend").show();
        }
        else {
            $("#div_giftInfo_Fail").html("");
            $("#div_giftInfo_Fail").hide();
        }

        detail.sendFold();
    },
    //获取参与的小票信息
    getSMTList: function () {
        var postData = {
            ID: id,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "Order/GetOrderSMTList", postData, {
            successCallback: function (res) {
                var tempSmtList = doT.template($('#smtList').html());
                var htmlSmtList = tempSmtList(res.d);
                $("#div_smtList").append(htmlSmtList);
                
                //参与此活动的消费记录的“展开/收起”
                var count = 0;
                if (res.d && res.d.OrderSMTList) {
                    count = res.d.OrderSMTList.length;
                }
                detail.smtFold(count);
            }
        });
    },
    //参与此活动的消费记录的“展开/收起”
    smtFold: function (count) {
        if ($(".presentin .item1 .inner").height() > 80 || count >= 3) {
            $(".presentin .item1 .inner").css({ height: '80px', overflow: 'hidden' });
            $(".showall").show();
            $(".showall").click(function () {
                if ($(this).html() == "展开") {
                    $(".presentin .item1 .inner").css({ height: 'auto', overflow: 'auto' });
                    $(".showall").html("收起");
                } else if ($(this).html() == "收起") {
                    $(".presentin .item1 .inner").css({ height: '80px', overflow: 'hidden' });
                    $(".showall").html("展开");
                }
            });
        } else {
            $(".showall").hide();
        }
    },
    //赠品明细的“展开/收起”
    sendFold: function () {
        $(document).tapDelegate(".presentin .item2 .div_get", function () {
            var div_getEvent = $(this);
            div_getEvent.next("div").toggle();
            div_getEvent.toggleClass("rotate");
        });
    },
    //重新领取单份赠品，type：（1：积分，2：卡券，3：抽奖）
    sendOneFail: function (type, sendid, biid, picmid, sendOneFailEvent) {
        if (detail.btnProcess) {
            ui_ctrl.mcAlert("正在提交数据，请稍后再试！", "提示", null, "确定");
            return;
        }
        detail.btnProcess = true;
        var postData = {
            OrderID: detail.orderID,
            SendID: sendid,
            SendType: type,
            BIID: biid,
            PICMID: picmid,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "Order/GetSendOneFail", postData, {
            successCallback: function (res) {
                //发放失败
                if (res.d.SendState == 3) {
                    ui_ctrl.mcAlert(res.d.SendMsg, "补领失败", null, "确定");
                    sendOneFailEvent.find("p span").html(res.d.SendMsg);
                }
                else {  //发放成功
                    //重新加载赠品列表数据
                    detail.getBaseInfo();
                    ui_ctrl.mcAlert("恭喜，该赠品已补领成功", "补领成功", null, "确定");
                }
            }
        });
        detail.btnProcessTime();
        return;
    },
    btnProcessTime: function () {
        setTimeout(function () {
            detail.btnProcess = false;
        }, 1000);
    },
    //一键补领
    sendAllFail: function () {
        if (detail.btnProcess) {
            ui_ctrl.mcAlert("正在提交数据，请稍后再试！", "提示", null, "确定");
            return;
        }
        detail.btnProcess = true;
        var postData = {
            OrderID: detail.orderID,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "Order/GetSendAllFail", postData, {
            successCallback: function (res) {
                if (res.d.IsAllSuccess) {
                    ui_ctrl.mcAlert("恭喜，所有发放失败的赠品已全部补领成功", "补领成功", null, "确定");
                }
                else if (res.d.IsAllFail) {
                    ui_ctrl.mcAlert("抱歉，所有发放失败的赠品全部补领失败,可在此页面查看具体失败原因", "补领失败", null, "确定");
                }
                else {
                    ui_ctrl.mcAlert(res.d.Msg, "补领完成", null, "确定");
                }
                //重新加载赠品列表数据
                detail.getBaseInfo();
            }
        });
        detail.btnProcessTime();
        return;
    },
    initData: function () { //初始化加载数据
        //获取参与基本信息
        detail.getBaseInfo();

        //获取参与此活动的消费记录
        detail.getSMTList();
    },
    initEvent: function () {    //初始化事件绑定
        //重新领取
        $(document).tapDelegate(".sendOneFail", function () {
            var sendOneFailEvent = $(this);
            var type = sendOneFailEvent.data("type");
            var sendid = sendOneFailEvent.data("sendid");
            var biid = sendOneFailEvent.data("biid");
            var picmid = sendOneFailEvent.data("picmid");
            if (!biid) {
                biid = 0;
            }
            if (!picmid) {
                picmid = 0;
            }
            detail.sendOneFail(type, sendid, biid, picmid, sendOneFailEvent);
        });

        //一键补领
        $(document).tapDelegate("#btn_AllSend", function () {
            detail.sendAllFail();
        });
    }
}