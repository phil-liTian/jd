var page = {
    categoryList: [],
    categoryNextList: [],

    event: function () {
        var _this = this;
        $(function () {
            new FastClick(document.body);

            //点击会员卡二维码出弹框
            $('#use_card').click(function () {
                window.scrollTo(0, 0);
                $('.mask').addClass('fix-top');
                $('.mask').show();
                $('.card-QRCode').show();
                $('.user-close').click(function () {
                    $('.mask').removeClass('fix-top');
                    $('.mask').hide();
                    $('.card-QRCode').hide();
                });
            });

            //禁止阴影滚动
            document.querySelector('.mask') && document.querySelector('.mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        });

        //tab切换
        $(".navtabs a").click(function () {
            var idx = $(this).index();
            $(".navtabs a").removeClass("cur");
            //$(".navcon").hide();
            $(this).addClass("cur");
            //$(".navcon").eq(idx).show();

            _this.getArticleList(idx);
        });
        _this.eventBind();


    },
    eventBind: function () {
        var _this = this;

        //$('#chickin').click(function () {
        //    console.log("签到");
        //    var checkInUrl = $SiteDomain_User_WebSite + $mid + "/Checkin/Detail";
        //    app.gotoPage(checkInUrl);
        //});

        //$('#card_point').click(function () {
        //    console.log("会员卡积分");

        //    var selfIntegral = $SiteDomain_User_WebSite + $mid + "/selfIntegral";
        //    app.gotoPage(selfIntegral);

        //});

        $(document).delegate("#card_point", "click", function () {
            if (!$IsFromMp) {
                //lib.showError("请在微信中使用扫码!");
                parent.showerror();
            }
            else {
                //mp.scanQRCode(0, 0);
                parent.scancode();
            }
        })

        $('#reopen_card').click(function () {
            console.log("重新开卡");
            var ReOpenCard = $SiteDomain_User_WebSite + $mid + "/ReOpenCard?redirectUrl=" + encodeURIComponent(parent.location.href);
            parent.gotoPage(ReOpenCard);
        });

        $('#refres').click(function () {
            console.log("刷新");
            _this.refreshMember(true);
        });
        $('#unbind_card').click(function () {
            console.log("换卡");
            var ChangeCard = $SiteDomain_User_WebSite + $mid + "/ChangeCard?redirectUrl=" + encodeURIComponent(parent.location.href);
            parent.gotoPage(ChangeCard);
        });

        $('#op-card').click(function () {
            console.log("开卡");
            var obc = $SiteDomain_User_WebSite + $mid + "/obc?redirectUrl=" + encodeURIComponent(parent.location.href);
            parent.gotoPage(obc);
        });
        //关联现有卡
        $(document).delegate("#bind-card", 'click', function () {
            var obc = $SiteDomain_User_WebSite + $mid + "/obc?redirectUrl=" + encodeURIComponent(parent.location.href);
            parent.gotoPage(obc);
        });
    },
    //获取实时会员信息 
    refreshMember: function (refresh) {
        var _this = this;

        invokeAPI($SiteDomain_User_API + 'user/GetMallCard', { MallID: $mid, ISRealBonus: true }, {
            successCallback: function (res) {
                if (res.d.CardTitle != null) {
                   $('#cardTitle').text(res.d.CardTitle);
                }
                if(res.d.Bonus != null){
                    $('#bonus').text(res.d.Bonus);
                }
                if(refresh){
                    _this.getPersonalCenterInfo();
                }
            }, errorCallback: function () {

            }, showLoadingFun: function () {
                // ui_ctrl.showLoading('加载中...')
            }
        });
    },
    //刷新圆圈
    refreshcircle: function (total) {
        //圆弧进度条
        $(".circle_bar .pie").each(function (index) {

            var maxnum = total[index];  //最大值
            var p = maxnum - $(this).find(".num").text();  //已经完成的值
            var angle = p / maxnum * 360;     //（已完成值/最大值）*360=占圆环的比例

            if (angle <= 180) {
                $(this).find(".before").css({ "transform": "rotate(" + angle + "deg)", "background": "#eee" });
            } else {
                angle = angle - 180;
                $(this).find(".before").css({ "transform": "rotate(" + angle + "deg)", "background": "#bc9b69" });
            }
        });
    },
    //获取配置信息
    getMallExtentionConfig: function () {
        var _this = this;
        _this.getMallRights("LHRights");
        _this.getMallRights("LHMemberWelfare");
    },
    getMallRights: function (ckey) {
        var _this = this;
        var postData = {
            MallID: $mid,
            ConfigKey: ckey
        }
        invokeAPI($SiteDomain_Custom_API + "MallExtentionConfig/GetMallExtentionConfig", postData, {
            successCallback: function (res) {
                var ConfigValue = res.d.ConfigValue;
                _this.getCategoryList(ConfigValue, ckey);
            },
            errorCallback: function (err) {

            }
        });
    },
    //获取会员权益二级列表
    getCategoryList: function (pid, ckey) {
        var _this = this;
        pid = pid || '294';
        ckey = ckey || "LHRights";

        var postData = {
            MallID: $mid,
            PID: pid
        }
        invokeAPI($ContentServiceUrl + "category/getList", postData, {
            successCallback: function (res) {
                var count = res.d.l.length;
                if (count > 0) {
                    if (ckey == "LHRights") {
                        _this.categoryList = res.d.l;
                        $(".navtabs a").each(function (index) {
                            var str = _this.categoryList[index].t;
                            $(this).text(str);
                        });
                    } else {
                        _this.categoryNextList = res.d.l;
                    }

                    _this.getArticleList(0, ckey);
                }
            },
            errorCallback: function (err) {
            }
        });
    },
    //获取详细权益列表
    getArticleList: function (index, ckey) {
        var _this = this;
        index = index || 0;
        ckey = ckey || "LHRights";

        var scid = "";
        var pid = "";

        if (ckey == "LHRights") {
            scid = _this.categoryList[index].ID;
            pid = _this.categoryList[index].pid;

        } else {
            scid = _this.categoryNextList[index].ID;
            pid = _this.categoryNextList[index].pid;
        }

        //$("#tab_data").empty();
        var postData = {
            MallID: $mid,
            CID: pid,
            SCID: scid,
            PS: 50
        }
        invokeAPI($ContentServiceUrl + "Article/GetList", postData, {
            successCallback: function (res) {
                var count = res.d.l.length;
                if (ckey == "LHRights") {
                    //if (count > 0) {
                    var tabdiv = doT.template($("#tab_list").html());
                    var str = tabdiv(res.d.l);
                    $("#tab_data").html(str);
                    $(".navcon .count a").attr("target", "_top");  //iframe内部链接跳到页面外部去
                    //}
                } else {
                    if (count > 0) {
                        var tabdiv = doT.template($("#welfareList").html());
                        var str = tabdiv(res.d.l);
                        $("#memberwelfare").html(str);
                    }
                }
            },
            errorCallback: function (err) {

            }
        });
    },
    //获取用户信息及卡信息
    getPersonalCenterInfo: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }

        invokeAPI($SiteDomain_User_API + 'user/GetUserAndMallCard', postData, {
            successCallback: function (res) {

                var info = doT.template($('#headinfo').html());
                var str = info(res.d);
                $("#head-info").html(str);
                custom_common.getAvatar("userphoto", res.d.Avatar);

                //实时获取第三方卡数据；
                _this.refreshMember(false);

                center_mobile = res.d.Mobile;
                isNotFillFieldForReCreateMallCard = res.d.IsNotFillFieldForReCreateMallCard;

                var cardTitle = res.d.CardTitle;
                var bonus = res.d.Bonus;//会员总积分
                var imgUserCard = '';
                var nName = res.d.NickName;
                var cardNo = res.d.CardNo;

                if (res.d.CardUseDesc) {//如果后台没有文案，则不显示这个dom（会员卡使用说明）
                    $('#cardusedesc').text(res.d.CardUseDesc);
                } else {
                    $('#cardusedesc').hide();
                }

                //判断是否已开卡
                //if (!util.isNullOrEmpty(cardNo)) {
                var syncState = res.d.SyncState;
                var syncErrCode = res.d.SyncErrCode;
                if (syncState == 2) {//开卡成功


                    var infocode = doT.template($('#card_code').html());
                    var strcode = infocode(res.d);
                    $("#card_QRcode").html(strcode);


                    $('#div_notexist').hide();
                    $('#div_progressing').hide();
                    $('#div_success').show();

                    $('#cardPhotoD').hide();
                    if (!util.isNullOrEmpty(res.d.CardPhoto)) {
                        imgUserCard = util.formatImgUrl(res.d.CardPhoto, 710, 420);
                        $('#cardPhoto').show();
                        $('#cardPhoto').attr('src', imgUserCard);
                    }
                    else {
                        imgUserCard = siteRes + 'mobile/css/1.0.0/images/card.png';
                        $('#cardPhoto').attr('src', imgUserCard);
                    }

                    //是否支持解绑会员卡
                    if (res.d.IsChangeMallCard) {//
                        $('#unbind_card').show();
                    }
                    else {
                        $('#unbind_card').hide();
               
                    }

                    //会员卡卡号
                    var cardnoArr = cardNo.split("");
                    var cardnoformat = _this.splitCardNumber(cardnoArr);

                    $('#cardNo').text("No. " + cardnoformat);
                    $('#cardNoD').text("No. " + cardnoformat);

                }
                else if (syncState == 0) {//不存在
                    $('#div_notexist').show();
                    $('#div_progressing').hide();
                    $('#div_success').hide();
                    if (res.d.IsBindCard) {
                        if ($('#bind-card').length <= 0) {
                            $('#op-card').after('<button class="font16" id="bind-card" data-theme-hide="10119">关联现有卡</button>');
                        }
                    }
                    if (res.d.IsThirdCRM && !res.d.IsOpenCard) {
                        $('#op-card').hide();
                    }
                } else if (syncState == 1) {//处理中
                    $('#div_notexist').hide();
                    $('#div_progressing').show();
                    $('#div_success').hide();

                } else if (syncState == 3) {//3、失败；7、超时
                    $('#div_progressing').hide();
                    $('#div_fail').show();
                    var syncMsg = res.d.SyncMsg;
                    if (!util.isNullOrEmpty(syncMsg)) {
                        $('#div_fail_msg').html('会员卡开通失败，失败原因：' + syncMsg + '。请联系商场服务人员进行处理');
                    }
                }

            }, errorCallback: function (res) {

                if (res.m == 320) {
                    //var userurl = parent.location.href;// $SiteDomain_UserCenter_WebSite + $mid + '/center';
                    //var url = $SiteDomain_UserCenter_WebSite + $mid + '/login/?redirectUrl=' + encodeURIComponent(userurl);
                    //parent.location.href = url;
                }

            }
        });

    },
    //判断空字符串
    isEmpty: function (obj) {
        if (typeof obj == "undefined" || obj == null || obj == "") {
            return true;
        } else {
            return false;
        }
    },
    //获取手机号
    getMobile: function () {
        var userInfo = util.queryStringToObj(util.getCookie("_userInfo"));
        if (userInfo != null && userInfo.mobile != undefined) {
            return userInfo.mobile;
        }
        return "";
    },
    //获取会员升级信息
    getMemberAccomplishment: function () {
        var _this = this;
        var postData = {
            MallID: $mid,
            CheckMemberKey: _this.getMobile(),
        }

        invokeAPI($SiteDomain_Custom_API + "LH/GetLHMembAccomplishment", postData, {
            successCallback: function (res) {

                if (res.d.CardClassRuleH) {
                    var count = res.d.CardClassRuleH.length;
                    if (count <= 0) {
                        return;
                    }
                } else {
                    return;
                }
                var cardclass = res.d.CardClassRuleH[0];
                var cardname = cardclass.sCardClassNm.replace(/^\s+|\s+$/g, "");
                var tcardname = cardclass.tCardClassNm.replace(/^\s+|\s+$/g, "");

                $('#cardTitle').text(cardname);

                var level = 0;
                $("#cardlevel a").each(function (index) {
                    $(this).addClass("cur").siblings();
                    if ($(this).children().text().indexOf(cardname) == 0) {
                        level = index + 1;//得出当前等级
                        return false;
                    }
                });

                $("#cardlevel a").each(function (index) {
                    var privilege = $SiteDomain_User_WebSite + $mid + "/Right/Privilege";
                    $(this).attr('href', privilege);
                });

                if (res.d.CardClassRuleH == null) {
                    parent.showerror(res.d.messMessage);
                }

                var cnum = _this.ArabiSimplified(cardclass.Fulfils);
                var des = "温馨提示：您目前的会员卡等级为" + cardname + "，升级为" + tcardname + "需要完成以下" + cnum + "项任务";
                $("#carddes").text(des);
                var html = "";
                var html0 = "";
                var total = [];
                var text = "完成以上" + cnum + "项任务，即可升级为" + tcardname + "级别";

                if (cardclass.SourceCardClassID == 104) {
                    //最高级会员
                    text = "您已经是天街CLUB" + cardname + "会员，尽情享受会员最高特权吧";
                    $("#cardlevel").hide();
                    $("#cardinfo").hide();
                    $("#level_des span").text(text);
                } else {
                    $("#level_des span").text(text);
                    var count = cardclass.CardClassRuleD.length;

                    if (cardclass.SourceCardClassID == 103) {

                        var cardclass1 = res.d.CardClassRuleH[1];//必要三项
                        var cardclass0 = res.d.CardClassRuleH[0];//四项中的两项
                        var Fulfils0 = _this.ArabiSimplified(cardclass1.Fulfils);

                        var fulfils = 0;

                        cardname = cardclass1.sCardClassNm.replace(/^\s+|\s+$/g, "");
                        tcardname = cardclass1.tCardClassNm.replace(/^\s+|\s+$/g, "");

                        des = "温馨提示：您目前的会员卡等级为" + cardname + "，升级为" + tcardname + "需要完成以下" + Fulfils0 + "项任务";
                        $("#carddes").text(des);
                        text = "完成以上" + Fulfils0 + "项任务，即可升级为" + tcardname + "级别";
                        $("#level_des span").text(text);

                        for (var i in cardclass0.CardClassRuleD) {
                            var dataD = cardclass0.CardClassRuleD[i];

                            var num0 = dataD.RuleValue - dataD.Total;
                            if (num0 < 0) {//满足
                                num0 = 0;
                                fulfils++;
                            }
                        }

                        var d0 = cardclass0.CardClassRuleD[0];
                        cardclass1.CardClassRuleD.unshift(d0);//增加到四项

                        for (var i in cardclass1.CardClassRuleD) {
                            var data = cardclass1.CardClassRuleD[i];
                            var title = "还需" + data.MembActionTypeName;

                            var unitName = data.UnitName;
                            if (_this.isEmpty(unitName)) {
                                unitName = "";
                            }
                            var num = data.RuleValue - data.Total;
                            if (num < 0) {
                                num = 0;
                            }
                            var and = "或";
                            //if (cardclass1.Fulfils == count) {
                            //    and = "和";
                            //}

                            if (i == 0) {
                                title = "还需参与活动";
                                unitName = "项";
                                if (fulfils < 2) {
                                    num = 2 - fulfils;
                                } else {
                                    num = 0;
                                }
                            }

                            if (i <= 1) {

                                if (i == 1) {
                                    html0 += "<a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div> <p class=\'f_lh_color2 mart10\'>" + title + "</p></a></div>"
                                    html0 += "<div class=\'cirbars sec_cirbars dis_flex f_color_ccc taC mart20\'><span class=\'box_flex\'>" + and + "</span><span class=\'box_flex\'>" + and + "</span></div>";
                                } else {
                                    html0 += "<div class=\'cirbars sec_cirbars dis_flex mart20\' id=\'card_bar\'><a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div> <p class=\'f_lh_color2 mart10\'>" + title + "</p></a><cite class=\'f_color_ccc\'>" + and + "</cite>"
                                }
                            } else {
                                if (i == count - 1) {
                                    html0 += "<a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>次</div></div><p class=\'f_lh_color2 mart10\'>" + title + "</p></a></div>";
                                } else {
                                    html0 += "<div class=\'cirbars sec_cirbars dis_flex mart20\'><a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div><p class=\'f_lh_color2 mart10\'>" + title + "</p></a><cite class=\'f_color_ccc\'>" + and + "</cite>";
                                }
                            }
                            var index = Number(i) + 1;

                            if (i == 0) {
                                total.push(2);

                            } else {
                                total.push(data.RuleValue);
                            }

                        }
                        $("#card_bar0").html(html0);

                    } else {
                        if (count == 4) {
                            for (var i in cardclass.CardClassRuleD) {
                                var data = cardclass.CardClassRuleD[i];
                                var title = "还需" + data.MembActionTypeName;
                                var unitName = data.UnitName;
                                if (_this.isEmpty(unitName)) {
                                    unitName = "";
                                }
                                var num = data.RuleValue - data.Total;
                                if (num < 0) {
                                    num = 0;
                                }
                                var and = "或";
                                if (cardclass.Fulfils == count) {
                                    and = "和";
                                }

                                if (i <= 1) {

                                    if (i == 1) {
                                        html0 += "<a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div> <p class=\'f_lh_color2 mart10\'>" + title + "</p></a></div>"
                                        html0 += "<div class=\'cirbars sec_cirbars dis_flex f_color_ccc taC mart20\'><span class=\'box_flex\'>" + and + "</span><span class=\'box_flex\'>" + and + "</span></div>";
                                    } else {
                                        html0 += "<div class=\'cirbars sec_cirbars dis_flex mart20\' id=\'card_bar\'><a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div> <p class=\'f_lh_color2 mart10\'>" + title + "</p></a><cite class=\'f_color_ccc\'>" + and + "</cite>"
                                    }
                                } else {
                                    if (i == count - 1) {
                                        html0 += "<a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>次</div></div><p class=\'f_lh_color2 mart10\'>" + title + "</p></a></div>";
                                    } else {
                                        html0 += "<div class=\'cirbars sec_cirbars dis_flex mart20\'><a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div><p class=\'f_lh_color2 mart10\'>" + title + "</p></a><cite class=\'f_color_ccc\'>" + and + "</cite>";
                                    }
                                }
                                var index = Number(i) + 1;
                                total.push(data.RuleValue);
                            }
                            $("#card_bar0").html(html0);
                        } else {
                            html += "<div class=\'cirbars sec_cirbars dis_flex mart20\' id=\'card_bar\'>";
                            for (var i in cardclass.CardClassRuleD) {
                                var data = cardclass.CardClassRuleD[i];
                                var title = "还需" + data.MembActionTypeName;
                                var unitName = data.UnitName;
                                if (_this.isEmpty(unitName)) {
                                    unitName = "";
                                }
                                var num = data.RuleValue - data.Total;
                                if (num < 0) {
                                    num = 0;
                                }
                                var and = "或";
                                if (cardclass.Fulfils == count) {
                                    and = "和";
                                }
                                if (i == count - 1) {
                                    html += "<a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div> <p class=\'f_lh_color2 mart10\'>" + title + "</p></a></div>"
                                } else {
                                    html += "<a class=\'circle_bar\' target=\'_top\'><div class=\'pie\'><div class=\'before\'></div><div class=\'after\'><span class=\'num\'>" + num + "</span>" + unitName + "</div></div> <p class=\'f_lh_color2 mart10\'>" + title + "</p></a><cite class=\'f_color_ccc\'>" + and + "</cite>"
                                }
                                var index = Number(i) + 1;
                                total.push(data.RuleValue);
                            }
                            $("#card_bar0").html(html);

                        }
                    }

                    var urllist = [];
                    var pointlist = $SiteDomain_User_WebSite + $mid + "/Point/List";
                    var selfintegral = $SiteDomain_User_WebSite + $mid + "/selfintegral?scantype=2";
                    var checkin = $SiteDomain_User_WebSite + $mid + "/Checkin/Detail";
                    var cardinfo = $SiteDomain_User_WebSite + $mid + "/CardInfo";
                    var articledetail = $SiteDomain_Content + $mid + "/article/detail";

                    if (cardclass.SourceCardClassID == 103) {//银卡
                        $("#card_level_des1").show();

                        //var durl = articledetail + "?id=819&t=%e7%ba%bf%e4%b8%8a%e6%b4%bb%e5%8a%a8%e5%8f%82%e4%b8%8e";
                        //if ($mid == 10534) {
                        //    durl = articledetail + "?id=812&t=%e7%ba%bf%e4%b8%8a%e6%b4%bb%e5%8a%a8%e5%8f%82%e4%b8%8e";
                        //}
                        var durl = lhdata[$mid][0];
                        urllist.push(durl, pointlist, selfintegral, checkin);

                    } else if (cardclass.SourceCardClassID == 102) {//金卡
                        $("#card_level_des2").show();

                        //var durl = articledetail + "?id=823&t=%e7%a7%af%e5%88%86%e6%8a%b5%e6%89%a3";
                        //if ($mid == 10534) {
                        //    durl = articledetail + "?id=813&t=%e7%a7%af%e5%88%86%e6%8a%b5%e6%89%a3";
                        //}
                        var durl = lhdata[$mid][1];
                        urllist.push(durl, pointlist, selfintegral);

                    } else if (cardclass.SourceCardClassID == 101) {//普卡
                        $("#card_level_des0").show();

                        urllist.push(cardinfo, pointlist);
                    }

                    $(".circle_bar").each(function (index) {
                        if (index < urllist.length) {
                            var url = "http:" + urllist[index];
                            $(this).attr('href', url);
                            //$(this).attr('data-href', url);
                        }
                    });

                    $(".privi_items .item").wrap("<a target='_top'></a>");
                    $(".privi_items .item").each(function () {
                        var url = $(this).data("href");
                        $(this).closest("a").attr("href", url);
                    })

                    _this.refreshcircle(total);

                }
            },
            errorCallback: function (res) {
                lib.showError(res.e);
            }
        });

    },

    //获取未读消息数、关注品牌数、签到次数
    getNoticeFavoriteAndCheckinCount: function () {
        invokeAPI($SiteDomain_User_API + 'user/GetNoticeFavoriteAndCheckinCount', { MallID: _mid }, {
            successCallback: function (res) {
                $('#favoriteCount').text(res.d.BrandFavoriteCount);
                var unRNC = res.d.UnReadNoticeCount;
                $('#noticeCount').text(unRNC);
                $('#center_notice_count').removeClass('mes-new');
                if (unRNC > 0) {
                    $('#Notice').find('.pic').addClass('Pmes-new');
                    $('#center_notice_count').addClass('mes-new');
                }

                isOpenCheckIn = res.d.IsOpenCheckin;
                //是否开启签到开关
                if (res.d.IsOpenCheckin) {
                    if (!res.d.IsCheckInToday) {
                        $('#checkinCount').text("+1天");
                        $('#checkinSpan').html('签到');
                        $('#isCheckin').hide();
                        return false;
                    }
                    $('#checkinCount').text(res.d.checkinCount + "天");
                    $('#checkinSpan').html('已连续签到');
                } else {
                    $('#checkinSpan').html('签到');
                }
            }
        })
    },

    getMallCardQrCode: function () {
        invokeAPI($SiteDomain_User_API + 'MallCard/Get', { MallID: $mid }, {
            successCallback: function (res) {
                //二维码、条形码
                var barCode = res.d.BarCode;
                var qrCode = res.d.QrCode;
                if (!util.isNullOrEmpty(barCode)) {
                    //$('#barCodeSmall').show();
                    $('#barCode,#barCodeSmall').attr('src', barCodeUrl + "?code=" + barCode + "&w=710&h=140");
                } else {
                    $('#barCodeBox,#barCode,#barCodeSmall').hide();
                }
                if (!util.isNullOrEmpty(qrCode)) {
                    $('#qrCode,#qrCodeSmall').attr('src', qrCodeUrl + "?code=" + qrCode + "&w=440&h=440");
                } else {
                    $('#qrCode,#qrCodeSmall').hide();
                }
                if (!util.isNullOrEmpty(qrCode)) {
                    $('#qrCode,#qrCodeSmall').attr('src', qrCodeUrl + "?code=" + qrCode + "&w=440&h=440");
                    if (qrCode.length >= 40) {
                        $('#qrCode').css('width', '240px').css('height', '240px');
                    } else {
                        $('#qrCode').css('width', '124px').css('height', '124px');
                    }
                } else {
                    $('#qrCode,#qrCodeSmall').hide();
                }
                var vCode = res.d.VerificationCode;
                if (!util.isNullOrEmpty(vCode)) {
                    $('#card_YZM').html('验证码：' + vCode);
                    $('#myCardSmall_YZM').html('验证码：' + vCode);
                } else {
                    $('#card_YZM').hide();
                    $('#myCardSmall_YZM').hide();
                }

                var refreshTime = res.d.RefreshTime;
                if (refreshTime > 0) {
                    usercenter_t = setTimeout('userCenter.getMallCardQrCode()', refreshTime * 1000);
                }
            }, errorCallback: function () { }
        })
    },
    //解绑会员卡
    unBindMallCard: function () {
        invokeAPI($SiteDomain_User_API + 'user/UnBindMallCardAsync', { MallID: _mid }, {
            successCallback: function (res) {
                userCenter.getMallCard();
            }
        })
    },

    //阿拉伯数字转换为简写汉字
    ArabiSimplified: function (Num) {

        for (var i = Num.length - 1; i >= 0; i--) {
            Num = Num.replace(",", "")//替换Num中的“,”
            Num = Num.replace(" ", "")//替换Num中的空格
        }
        if (isNaN(Num)) { //验证输入的字符是否为数字
            //alert("请检查小写金额是否正确");
            return;
        }
        //字符处理完毕后开始转换，采用前后两部分分别转换
        var part = String(Num).split(".");
        var newchar = "";
        //小数点前进行转化
        for (var i = part[0].length - 1; i >= 0; i--) {
            if (part[0].length > 10) {
                //alert("位数过大，无法计算");
                return "";
            }//若数量超过拾亿单位，提示
            tmpnewchar = ""
            perchar = part[0].charAt(i);
            switch (perchar) {
                case "0": tmpnewchar = "零" + tmpnewchar; break;
                case "1": tmpnewchar = "一" + tmpnewchar; break;
                case "2": tmpnewchar = "两" + tmpnewchar; break;
                case "3": tmpnewchar = "三" + tmpnewchar; break;
                case "4": tmpnewchar = "四" + tmpnewchar; break;
                case "5": tmpnewchar = "五" + tmpnewchar; break;
                case "6": tmpnewchar = "六" + tmpnewchar; break;
                case "7": tmpnewchar = "七" + tmpnewchar; break;
                case "8": tmpnewchar = "八" + tmpnewchar; break;
                case "9": tmpnewchar = "九" + tmpnewchar; break;
            }
            switch (part[0].length - i - 1) {
                case 0: tmpnewchar = tmpnewchar; break;
                case 1: if (perchar != 0) tmpnewchar = tmpnewchar + "十"; break;
                case 2: if (perchar != 0) tmpnewchar = tmpnewchar + "百"; break;
                case 3: if (perchar != 0) tmpnewchar = tmpnewchar + "千"; break;
                case 4: tmpnewchar = tmpnewchar + "万"; break;
                case 5: if (perchar != 0) tmpnewchar = tmpnewchar + "十"; break;
                case 6: if (perchar != 0) tmpnewchar = tmpnewchar + "百"; break;
                case 7: if (perchar != 0) tmpnewchar = tmpnewchar + "千"; break;
                case 8: tmpnewchar = tmpnewchar + "亿"; break;
                case 9: tmpnewchar = tmpnewchar + "十"; break;
            }
            newchar = tmpnewchar + newchar;
        }
        //替换所有无用汉字，直到没有此类无用的数字为止
        while (newchar.search("零零") != -1 || newchar.search("零亿") != -1 || newchar.search("亿万") != -1 || newchar.search("零万") != -1) {
            newchar = newchar.replace("零亿", "亿");
            newchar = newchar.replace("亿万", "亿");
            newchar = newchar.replace("零万", "万");
            newchar = newchar.replace("零零", "零");
        }
        //替换以“一十”开头的，为“十”
        if (newchar.indexOf("一十") == 0) {
            newchar = newchar.substr(1);
        }
        //替换以“零”结尾的，为“”
        if (newchar.lastIndexOf("零") == newchar.length - 1) {
            newchar = newchar.substr(0, newchar.length - 1);
        }
        return newchar;
    },
    //分割卡号
    splitCardNumber: function (cardnoArr) {
        var cardnoformat = "";
        for (var i = 0; i < cardnoArr.length; i++) {
            if ((i + 1) % 4 != 0) {
                if (cardnoArr.length > i) {
                    cardnoformat += cardnoArr[i];
                }
            } else {
                if (cardnoArr.length > i) {
                    cardnoformat += (cardnoArr[i] + " ");
                }
            }
        }
        return cardnoformat;
    }
  
}
