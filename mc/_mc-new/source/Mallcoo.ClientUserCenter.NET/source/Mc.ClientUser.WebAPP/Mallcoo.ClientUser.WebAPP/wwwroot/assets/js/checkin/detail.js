;
// 初次加载
var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
var uid = util.getCookie($Cookie_UID);

// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        detail.couponList();
    }
}

//签到>>获取签到天数、日期>>获取奖品列表>>弹框
var detail = {
    getCheckinRuleBasicInfo: function () {
        var postData = {
            MallID: $mid
        };
        var url = $SiteDomain_API + "Checkin/GetCheckinRuleBasicInfo";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1 && res.d != null) {
                    var text = "连续签到";
                    if (res.d.CheckinRewardRuleType == 2){
                        text = "累计签到";
                    }
                    $('.signIn-tip .signIn-tip-title').text(text);
                }
            }
        }, 1);
    },
    checkinBefore: function () {
        //翻页事件
        pageIndex = 1;
        window.addEventListener('scroll', loadonnew, false);

        var postData = {
            MallID: $mid,
            IsCheckMemberCard: true
        };
        var url = $SiteDomain_API + "User/CheckinBefore";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res !== null && res.m === 1 && res.d !== null) {
                    if (res.d.IsOpenCheckin && res.d.IsOpenCheckinForGroup) {
                        var notTipsForGroupCookieKey = 'group_dialog_first_tips' + '_' + res.d.GroupID + '_' + uid;
                        if (res.d.IsCheckInForGroup) {
                            // 2. 参与集团签到的非本商场已签到的警告
                            detail.showGroupTip(notTipsForGroupCookieKey, 2, res.d.MallName, res.d.GroupTips);
                        } else {
                            // 3. 参与集团签到的商场未签到则提醒
                            if (localStorage.getItem(notTipsForGroupCookieKey) === '1') {
                                // 不提醒则直接走源签到流程
                                detail.checkin();
                            } else {
                                detail.showGroupTip(notTipsForGroupCookieKey, 1, res.d.MallName, res.d.GroupTips);
                            }
                        }
                    } else {
                        // 1 非集团或者未参与集团签到限制则直接走原签到流程
                        detail.checkin();
                    }
                } else if (res != null && res.m == 2058 && !util.isNullOrEmpty(res.d.MemberCardListStr)) {
                    //可签到会员卡提示
                    detail.showCheckMemberCardTip(res.d.MemberCardListStr);
                }else {
                    // 1 走原签到流程
                    detail.checkin();
                }
            },
            errorCallback: function (res) {
                if (res !== null && res.m !== 1 && res.d !== null) {
                    if (res.d.IsOpenCheckin && res.d.IsOpenCheckinForGroup) {
                        if (res.d.IsCheckInForGroup && !res.d.IsCheckIn) {
                            var notTipsForGroupCookieKey = 'group_dialog_first_tips' + '_' + res.d.GroupID + '_' + uid;
                            // 2. 参与集团签到的非本商场已签到的警告
                            detail.showGroupTip(notTipsForGroupCookieKey, 2, res.d.MallName, res.d.GroupTips);
                            return;
                        }
                    }
                    if (res.d.IsOpenCheckin && res.m == 2058 && !util.isNullOrEmpty(res.d.MemberCardListStr)) {
                        // 可签到会员卡提示
                        detail.showCheckMemberCardTip(res.d.MemberCardListStr);
                    }
                }
                detail.getCheckinDetail();
                detail.couponList();
            }
        }, 1);
    },
    checkin: function () {
        //翻页事件
        $('#thelistCoupon').html('<h2>奖品列表</h2>');
        over = false;
        pageIndex = 1;
        window.addEventListener('scroll', loadonnew, false);

        var postData = {
            MallID: $mid,
            IsFromWX: $IsFromMp
        };
        var url = $SiteDomain_API + "User/CheckinV2";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1 && res.d != null) {
                    if (res.d.RewardType === 2) {
                        var resCoupon = res.GetCouponResponse;
                        if (resCoupon == null) {
                            lib.showError('领券失败');
                        }
                        else if (resCoupon.m != 1) {
                            if (util.isNullOrEmpty(resCoupon.e)) {
                                lib.showError('领券失败(' + resCoupon.m + ')');
                            }
                            else {
                                lib.showError('领券失败，' + resCoupon.e + '(' + resCoupon.m + ')');
                            }
                        }
                        else if ($IsFromMp && resCoupon.d != null && resCoupon.d.IsRunWXAddCard == true && resCoupon.d.WxCardID != undefined && resCoupon.d.WxCardID != "" && resCoupon.d.WxCardID != null) {
                            var wxCardID = resCoupon.d.WxCardID
                            var vcode = resCoupon.d.VCode;
                            var openid = util.getCookie($OpenIDCookieName);
                            if (util.isNullOrEmpty(openid)) {
                                lib.showError('领券失败，获取不到openid');
                            }
                            if (util.isNullOrEmpty(vcode)) {
                                lib.showError('领券失败，获取不到vcode');
                            }
                            else {
                                //调用微信卡券JSSDK
                                mp.addWxCard($WxCardSignatureAPI, $mid, wxCardID, vcode, openid);

                                //重新加载列表
                                $('#thelistCoupon').html('<h2>奖品列表</h2>');
                                pageIndex = 1;
                                over = false;
                                detail.couponList();
                            }
                        }
                        else {
                            detail.showCurCheckin(res.d.RewardType, res.d.TranID, res.d.PutInID, res.d.Content, res.d.LotteryCount, res.d.LotteryID, res.d.Desc, res.d.IsGiveSucess);//签到ID
                        }
                    } else {
                        detail.showCurCheckin(res.d.RewardType, res.d.TranID, res.d.PutInID, res.d.Content, res.d.LotteryCount, res.d.LotteryID, res.d.Desc, res.d.IsGiveSucess);//签到ID
                    }
                    //动作埋点
                    var postData_actEvent = {
                        mid: $mid,
                        currPn: 'act_user::checkin',
                        prevPn: ''
                    };
                    statistics.doActEvent(postData_actEvent);
                } else if (res != null && res.m == 2000 && res.d != null) {
                    var notCheckInUrl = $SiteDomain + $mid + "/Checkin/NotOpenCheckTip";
                    app.gotoPage(notCheckInUrl);
                }
                detail.getCheckinDetail();
                detail.couponList();
            },
            errorCallback: function (res) {

                detail.getCheckinDetail();
                detail.couponList();
            }
        }, 1);
    },
    couponList: function () {//券列表页面
        if (over) {
            return false;
        }
        // 加载中
        loading = true;

        var postData = {
            MallID: $mid,
            pageIndex: pageIndex,
            pageSize: pageSize
        };
        var url = $SiteDomain_API + "User/GetRewardList";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res != null) {
                    if (res.d == null || res.d.length == 0) {//没数据
                        if (pageIndex == 1) {
                            $('#thelistCoupon').html('');
                            //$('#thelistCoupon').remove();
                            //$('#thelistCoupon').append("<div class=\"nodata\">暂无数据</div>");
                        }
                        else {//最后一页
                            $('#loadmsg').html('以上为全部');
                        }
                        over = true;
                    }
                    else if (res.d.length > 0) {//有数据时
                        //上一页最后一天，如2016.05.18 
                        var lastDate = $('#thelistCoupon h3:last').text();

                        var listHtml = getRewardListHtml(res.d, lastDate);
                        $('#thelistCoupon').append(listHtml);
                        initClick();

                        // 最后一页
                        if (res.d.length < pageSize) {
                            over = true;
                            $('#loadmsg').html('以上为全部');
                        }
                        else {
                            $('#loadmsg').html('<span>正在加载中...</span>');
                            pageIndex += 1;
                        }
                    }
                }

                // 加载结束
                loading = false;
            },
            //errorCallback: function (res) {
            //    console.error('couponList err');
            //    console.error(res);
            //},
            showLoadingFun: function () {
                $('#loadmsg').html('<span>正在加载中...</span>');
            },
            hideLoadingFun: function () {
                $('#loadmsg').html('');
            }
        }, 1);

        //获取奖品列表html
        var getRewardListHtml = function (list, lastDate) {
            var listHtml = "";
            //var head = '<h2>奖品列表</h2>';
            var pop = "";

            //所有行
            var dayRows = "";
            //一天中的第一行
            var dayBegin = '<div class="signIn-content {disabled}"><h3>{date}</h3>';
            var dayEnd = '</div>';

            var lastRowCheckinDate = "";//上一行签到日期
            if (lastDate != null) {
                lastRowCheckinDate = lastDate;
            }
            $(list).each(function () {

                //积分
                if (this.RewardType == 1) {
                    dayRows += dayBegin.replace('{date}', this.CheckinDateString).replace("{disabled}", "");
                    var row = getOneRowBonus(this.Points);
                    dayRows += row;
                }
                //券
                else if (this.RewardType == 2) {
                    if (this.CheckinDateString != lastRowCheckinDate) {//一天的开始
                        if (!util.isNullOrEmpty(dayRows)) {
                            dayRows += dayEnd;//上一天的结束
                        }
                        if (this.Status == 1 || this.Status == 2) {//1:已领取；2:未领取
                            dayRows += dayBegin.replace('{date}', this.CheckinDateString).replace("{disabled}", "");//一天的开始
                        } else {
                            dayRows += dayBegin.replace('{date}', this.CheckinDateString).replace("{disabled}", "disabled");//一天的开始
                        }
                    }
                    //一天中每一行
                    var icobg = getIconbg(this.IconTypeName);
                    var row = getOneRow(icobg, this.IconTypeName, util.isNullOrEmpty(this.Name) ? "" : this.Name, util.isNullOrEmpty(this.SubTitle) ? "" : this.SubTitle, this.TimeBeginAEnd, this.StatusDesc, this.Status, this.PutOnID, this.TranID, this.CouponID, this.RewardType);
                    dayRows += row;
                }
                //抽奖
                else if (this.RewardType == 3) {
                    dayRows += dayBegin.replace('{date}', this.CheckinDateString).replace("{disabled}", "");
                    var row = getOneRowLottery(this.LotteryName, this.LotteryID, this.LotteryCount, this.LotteryExpiration, this.RewardType);
                    dayRows += row;
                }
                lastRowCheckinDate = this.CheckinDateString;
            });

            //listHtml = head + dayRows;
            listHtml = dayRows;
            return listHtml;
        }

        //获取一行券
        var getOneRow = function (icobg, type, Name, SubTitle, time, click, Status, PutOnID, TranID, CouponID, rewardType) {
            var oneRow = '<div class="event_bar" data-rewardType={rewardType} data-Status={Status}><div class="event_icon {icobg}"><div class="cv"><div class="event_box"><em class="type">{type}</em><i class="Sicon-arch"></i></div></div></div>'
                + '<div class="event_line"><div class="border-dashed"></div></div>'
                + '<div class="inner"><span class="event_title font16">{Name}</span><span class="event_time font14">{SubTitle}</span><span class="event_time">有效期：{time}</span></div>'
                + '<div class="getcon"><button class="getarchbtn {colorgreen} font14" data-rewardType={rewardType} data-Status={Status} data-PutOnID={PutOnID} data-TranID={TranID} data-CouponID={CouponID} >{click}</button></div>'
                + '</div>';

            oneRow = oneRow.replace("{icobg}", icobg);
            oneRow = oneRow.replace("{type}", type);
            oneRow = oneRow.replace("{Name}", Name);
            oneRow = oneRow.replace("{SubTitle}", SubTitle);
            oneRow = oneRow.replace("{time}", time);
            oneRow = oneRow.replace("{click}", click);
            oneRow = oneRow.replace("{Status}", Status);
            oneRow = oneRow.replace("{Status}", Status);
            oneRow = oneRow.replace("{CouponID}", CouponID);
            oneRow = oneRow.replace("{rewardType}", rewardType);
            oneRow = oneRow.replace("{rewardType}", rewardType);
            if (Status == '1') {//查看
                oneRow = oneRow.replace("{colorgreen}", 'colorgreen');
            }
            else {
                oneRow = oneRow.replace("{colorgreen}", '');
            }
            oneRow = oneRow.replace("{PutOnID}", PutOnID);
            oneRow = oneRow.replace("{TranID}", TranID);

            return oneRow;
        }
        //获取图标样式
        var getIconbg = function (iconTypeName) {
            var icon = "";
            if (iconTypeName == "代") {
                icon = "icobg1";
            }
            else if (iconTypeName == "折") {
                icon = "icobg2";
            }
            else if (iconTypeName == "兑") {
                icon = "icobg3";
            }
            else if (iconTypeName == "惠") {
                icon = "icobg4";
            }
            else if (iconTypeName == "停") {
                icon = "icobg5";
            }
            else if (iconTypeName == "团") {
                icon = "icobg6";
            }

            return icon;
        }

        //获取一行积分
        var getOneRowBonus = function (name) {
            var oneRow = '<div class="event_bar"><div class="event_icon"><div class="cv"><img src="../../assets/images/jifen_icon.png" alt="" width="40" height="40"></div></div><div class="event_line1"><div class="border-dashed"></div></div><div class="inner2"><span class="event_title font16">{name}</span></div></div>';

            oneRow = oneRow.replace("{name}", name);
            return oneRow;
        }

        //获取一行抽奖
        var getOneRowLottery = function (name, lotteryID, lotterycount, expiration, rewardType) {

            var oneRow = '<div class="event_bar pgame"><div class="event_icon"><div class="cv"> <img src="../../assets/images/game_icon.png" alt="" width="40" height="40"></div></div><div class="event_line"><div class="border-dashed"></div></div><div class="inner1"><span class="event_title font16">{name}</span><span class="event_chance font14">{lotterycount}</span><span class="event_time">{expiration}</span></div><div class="getcon"><button class="getarchbtn font14" data-rewardType={rewardType}  data-lotteryID={lotteryID}>去抽奖</button></div></div>';

            oneRow = oneRow.replace("{name}", name);
            oneRow = oneRow.replace("{lotterycount}", lotterycount);
            oneRow = oneRow.replace("{expiration}", expiration);
            oneRow = oneRow.replace("{rewardType}", rewardType);
            oneRow = oneRow.replace("{lotteryID}", lotteryID);
            return oneRow;
        }


        var initClick = function () {
            $('.event_bar').not('.event_bar.disabled').unbind('click').click(function () {
                var rewardType = $(this).attr("data-rewardType");
                if (rewardType == 2) {
                    var status = $(this).attr("data-Status");
                    if (status == 1) {//查看券包
                        var gourl = $SiteDomain_Coupon_WebSite + $mid;
                        app.gotoPage(gourl);
                    }
                }
            });
            $('.getarchbtn').not('.event_bar.disabled .getarchbtn').unbind('click').click(function () {
                var rewardType = $(this).attr("data-rewardType");
                if (rewardType == 2) {

                    var status = $(this).attr("data-Status");
                    if (status == 1) {//查看券包
                        var couponID = $(this).attr("data-CouponID");
                        var gourl = $SiteDomain_Coupon_WebSite + $mid;//+ '/MyCoupon/Details?couponID=' + couponID;
                        app.gotoPage(gourl);
                    }
                    if (status == 2) {//立即领取
                        var tranID = $(this).attr("data-TranID");
                        var putOnID = $(this).attr("data-PutOnID");
                        var content = $($(this).closest('.event_bar').find('.event_title')[0]).text();
                        if (util.isNullOrEmpty(tranID) || util.isNullOrEmpty(putOnID)) {
                            lib.showError('签到id或投放id为空');
                            return;
                        }
                        //detail.showCurCheckin(2, tranID, putOnID, content);
                        detail.getCoupon(tranID, putOnID);
                    }

                }
                else if (rewardType == 3) {
                    var lotteryID = $(this).attr("data-lotteryID");
                    var gourl = $SiteDomain_Lottery + $mid + '?biid=' + lotteryID;
                    app.gotoPage(gourl);
                }
            });
        }


    },
    //领券
    getCoupon: function (tranID, putOnID) {
        var postData = {
            MallID: $mid,
            TranID: tranID,
            PutOnID: putOnID,
            IsFromWX: $IsFromMp
        };
        var url = $SiteDomain_API + "User/GetCoupon";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res == null) {
                    lib.showError('领券失败');
                }
                else if (res.m != 1) {
                    if (util.isNullOrEmpty(res.e)) {
                        lib.showError('领券失败(' + res.m + ')');
                    }
                    else {
                        lib.showError('领券失败，' + res.e + '(' + res.m + ')');
                    }
                }
                else if ($IsFromMp && res.d != null && res.d.IsRunWXAddCard == true && res.d.WxCardID != undefined && res.d.WxCardID != "" && res.d.WxCardID != null) {
                    var wxCardID = res.d.WxCardID
                    var vcode = res.d.VCode;
                    var openid = util.getCookie($OpenIDCookieName);
                    if (util.isNullOrEmpty(openid)) {
                        lib.showError('领券失败，获取不到openid');
                    }
                    if (util.isNullOrEmpty(vcode)) {
                        lib.showError('领券失败，获取不到vcode');
                    }
                    else {
                        //调用微信卡券JSSDK
                        mp.addWxCard($WxCardSignatureAPI, $mid, wxCardID, vcode, openid);

                        //重新加载列表
                        $('#thelistCoupon').html('<h2>奖品列表</h2>');
                        pageIndex = 1;
                        over = false;
                        detail.couponList();
                    }
                }
                else {
                    pageIndex = 1;
                    window.location.reload();
                    //detail.couponList();
                }
            }
        }, 1);
    },
    //显示当前签到领券/确定积分

    //连续签到天数、日期、签到总积分
    getCheckinDetail: function () {
        var postData = {
            MallID: $mid
        };
        var url = $SiteDomain_API + "User/GetCheckinDetail";

        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1 && res.d != null) {
                    var d = res.d;
                    $('.signIn-tip strong').text(d.ContinueDay);
                    $($('.timeline p')[0]).text(d.StartTime.substring(0, 10).replace('/', '.').replace('/', '.'));
                    $($('.timeline p')[1]).text(d.EndTime.substring(0, 10).replace('/', '.').replace('/', '.'));
                    $('.signIn-total-point span').text(Math.floor(d.CheckinBonusSum));
                }
            }
        }, 1);
    },
    //签到弹框
    showCurCheckin: function (rewardType, tranID, putOnID, content, lotterycount, lotteryID, Desc, isgivesucess) {
        var buttonName = '';
        if ((rewardType != 1 && rewardType != 2 && rewardType != 3) || isgivesucess == false) {
            //本次签到无奖励
            lib.showTip('恭喜您，签到成功');
            return;
        }

        var desc = Desc;

        if (rewardType == 1) {//积分
            buttonName = '确定';
            //$('.pop_tip_1').hide();
            $('.pop_tip_img i').eq(2).hide();
            $('.pop_tip_img i').eq(1).show();
            $('.pop_tip_img i').eq(0).hide();
            content = '恭喜您获得' + content + '积分';
            //desc = "积分10分钟以内发放";
        }
        else if (rewardType == 2) {//券
            buttonName = '查看券包';
            $('.pop_tip_1').show();
            $('.pop_tip_img i').eq(1).hide();
            $('.pop_tip_img i').eq(2).hide();
            $('.pop_tip_img i').eq(0).show();
            //desc = "恭喜您获得优惠券";
        }
        else if (rewardType == 3) { //抽奖
            buttonName = '去抽奖';
            $('.pop_tip_1').show();
            $('.pop_tip_img i').eq(1).hide();
            $('.pop_tip_img i').eq(2).show();
            $('.pop_tip_img i').eq(0).hide();
            //desc = "恭喜您获得" + lotterycount + "次抽奖机会";
        }

        $('.pop_tip_2').text(content);
        $('.pop_tip_1').text(desc);
        if (rewardType == 1) {
            new $.Zebra_Dialog('', {
                'source': { 'inline': $('.customer_pop2').html() },
                'buttons': [buttonName],
                'show_close_button': false,
                'custom_class': 'custom_dialog customer_pop',
            });
        } else {
            new $.Zebra_Dialog('', {
                'source': { 'inline': $('.customer_pop2').html() },
                'buttons': [buttonName, {
                    caption: '取消',
                    callback: function () {
                        window.location.reload();
                    }
                }],
                'show_close_button': false,
                'custom_class': 'custom_dialog customer_prompt',
                'onClose': function (caption) {
                    // TODO: !!!! 集团签到弹框关闭，此处也会触发
                    if (caption !== buttonName && caption !== '再想想' && caption !== '确定签到') {
                        //重新加载列表
                        $('#thelistCoupon').html('<h2>奖品列表</h2>');
                        pageIndex = 1;
                        over = false;
                        detail.couponList();
                    }
                }
            });
        }
        $('.custom_dialog .ZebraDialog_Buttons .ZebraDialog_Button_1').click(function () {
            if (rewardType == 2 && !util.isNullOrEmpty(tranID) && !util.isNullOrEmpty(putOnID)) {//券才领取
                // 券则直接跳转到券包列表
                window.location = $SiteDomain_Coupon_WebSite + $mid;
                //detail.getCoupon(tranID, putOnID);
            }
            else if (rewardType == 3 && !util.isNullOrEmpty(lotteryID)) {
                window.location = $SiteDomain_Lottery + $mid + '?biid=' + lotteryID;
            }
        });
    },
    gotoCheckTip: function () {
        app.gotoPage(checkTipUrl);
    },
    //集团签到提示弹框
    // tipType: 1（当天第一次集团签到提示），2（当天非第一次集团签到提示）
    showGroupTip: function (notTipsForGroupCookieKey, tipType, mallName, groupTips) {
        if (tipType !== 1 && tipType !== 2) {
            return;
        }
        var buttonText = '', title = '', content = '';
        if (tipType === 1) {
            //当天第一次集团签到提示
            buttonText = '确定签到';
            title = '友情提示';
            content = groupTips && groupTips.length > 0 ? groupTips : '在任一集团商场签到后，无法再到该集团下其他商场进行签到';
            $('.group_pop_tip_1').text(title);
            $('.group_pop_tip_2').text(content);
            $('.group_pop_tip_action').show();
            new $.Zebra_Dialog('', {
                'source': {'inline': $('.group_customer_pop2').html()},
                'buttons': [{
                    caption: buttonText,
                    callback: function () {
                    }
                }, {
                    caption: '再想想',
                    callback: function () {
                        $('.btnGroupCheckin').show();
                        $('.btnGroupCheckin a').unbind('click').click(function () {
                            $('.btnGroupCheckin').hide();
                            detail.checkinBefore();
                        });
                    }
                }],
                'show_close_button': false,
                'custom_class': 'group_dialog customer_prompt',
                'onClose': function (caption) {
                    if (caption === null || caption === '' || caption.length < 1) {
                        $('.btnGroupCheckin').show();
                        $('.btnGroupCheckin a').unbind('click').click(function () {
                            $('.btnGroupCheckin').hide();
                            detail.checkinBefore();
                        });
                    } else if (caption === '再想想') {
                        //重新加载列表
                        $('#thelistCoupon').html('<h2>奖品列表</h2>');
                        pageIndex = 1;
                        over = false;
                        detail.couponList();
                    } else if (caption === '确定签到') {
                        //重新加载列表
                        if ($('.group_dialog.customer_prompt #checkboxNotShow').is(":checked")) {
                            localStorage.setItem(notTipsForGroupCookieKey, '1');
                        }
                        detail.checkin();
                    }
                }
            });
        }
        else if (tipType === 2) {
            //当天非第一次集团签到提示
            buttonText = '确定';
            title = '很抱歉';
            content = '该集团商场不支持多次签到';
            // TODO: 增加签到商场提示
            $('.group_pop_tip_1').text(title);
            $('.group_pop_tip_2').text(content);
            $('.group_pop_tip_3').text('已签到商场：' + mallName);
            $('.group_pop_tip_3').show();
            new $.Zebra_Dialog('', {
                'source': { 'inline': $('.group_customer_pop2').html() },
                'buttons': [buttonText],
                'show_close_button': false,
                'custom_class': 'group_dialog customer_pop',
                'onClose': function () {
                    //重新加载列表
                    $('#thelistCoupon').html('<h2>奖品列表</h2>');
                    pageIndex = 1;
                    over = false;
                    detail.couponList();
                }
            });
        }
    },
    //可签到会员卡提示
    showCheckMemberCardTip: function (memberCardListStr) {
        var buttonText = '确定';
        var title = '以下卡等级可参与签到';
        var content = memberCardListStr;
        $('.membercard_pop_tip_1').text(title);
        $('.membercard_pop_tip_2').text(content);
        $('.membercard_pop_tip_action').show(); $.Zebra_Dialog('', {
            'source': { 'inline': $('.membercard_customer_pop2').html() },
            'buttons': [{
                caption: buttonText, callback: function () {

                }
            }],
            'custom_class': 'customer_pop giftpop',
            'show_close_button': false,
        });
    }
    //testAddCard: function (bindopenid) {
    //    var openid = util.getCookie($OpenIDCookieName);
    //    var vcode = $('#wxcode').val();
    //    var wxCardID = $('#wxcardid').val();
    //    if (bindopenid == true) {
    //        lib.showError(1);
    //        mp.addWxCard($mid, wxCardID, vcode, openid);
    //    }
    //    else {
    //        lib.showError(2);
    //        mp.addWxCard($mid, wxCardID, vcode);
    //    }
    //},
}