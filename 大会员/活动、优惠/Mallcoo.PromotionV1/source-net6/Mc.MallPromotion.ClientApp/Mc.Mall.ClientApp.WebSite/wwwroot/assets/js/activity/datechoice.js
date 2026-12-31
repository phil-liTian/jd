var _id = '', _choiceSessionDateList = [], _choiceSessionModelList = [], _minDate = '', _maxDate = '', _enabledarr = [], _sessionSelected = [],
    // 已经选择得场次
    _sessionSelectList = [],
    // 最多可报名次数
    _signLimitCount = 99,
    // 已经报名次数
    _signedSessionCount = 0;
var _isAudit, _isWriteRI, _sessionID, _isUserSignLimit, _isHideSignCount;
_id = util.getQueryString('id');
$ActivitySignUp = $SiteDomain + $mid + '/activity/signupV2?id=' + _id;
//初进入页面传值、初始化，默认某个日期

function htmlSelect(curSelect, selectArr) {
    var indexNum = selectArr.indexOf(curSelect);
    var showArr = selectArr.slice(indexNum, indexNum + 6);
    var showlth = showArr.length; //当前选择日期之后的可选日期数
    $(".actionlist .item").not(".moredate").hide();
    for (i = 0; i < showArr.length; i++) {
        $(".actionlist .item").eq(i).show().find(".date").html(util.dateFormat(showArr[i].SessionDate, 'yy年MM月dd日'));
        $(".actionlist .item").eq(i).show().find(".date").attr("data-date", showArr[i].SessionDate);
        $(".actionlist .item").eq(i).show().find(".week").html(showArr[i].Week);
        //页面初始判断可选天数是不是小于等于5天，
        if (selectArr.length <= 5) {
            $(".moredate").hide();
        } else {
            $(".moredate").show();
        }
    }
}

var getLastDay = function (date) {
    var y = date.split('-')[0];
    var m = date.split('-')[1];
    var lastDay = new Date(y, m, 0);
    return lastDay.getFullYear() + '/' + m + '/' + lastDay.getDate();
}

var choice = {

    init: function () {

        $('#proCateTitle').html("我要报名");//标题
        document.title = "我要报名";
        var postData = {
            MallID: $mid,
            PromotionID: _id,
            Version:2
        };
        invokeAPI($SiteDomain_Promotion_API + "Activity/GetChoiseSessionList", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    _isAudit = res.d.IsAudit;
                    _isWriteRI = res.d.IsWriteRI;
                    _choiceSessionDateList = res.d.ChoiceSessionDateList;
                    _choiceSessionModelList = res.d.ChoiceSessionModelList;
                    _isUserSignLimit = res.d.IsUserSignLimit;
                    _isHideSignCount = res.d.IsHideSignCount;
                    _signLimitCount = res.d.SignLimitCount;
                    _signedSessionCount = res.d.SignedSessionCount;
                    if (_choiceSessionDateList.length == 0 || _choiceSessionModelList.length == 0) {
                        lib.mcDialog("<span style='color:#2c2c2c;'>活动场次名额已被抢光了，请重新选择</span>", "确定", function () {
                            app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                        });
                        return;
                    }
                    $('#name').html(res.d.PromotionName);//名称
                    $("#hidjifen").val(0);
                    $("#hidjine").val(0);
                    $("#hidpayType").val(res.d.PayType);
                    $("#photo").attr("src", util.formatImgUrl(res.d.Photo, 70, 70, 0, 100, "jpg")); //头图
                    if (res.d.PayType == 0) {
                        $("#freeOrScore").html('免费参与');
                    } else if (res.d.PayType == 1) {
                        //积分支付
                        $("#freeOrScore").html(res.d.PayBonus);
                        $("#hidjifen").val(res.d.PayBonus);
                        $("#scoreUnit").show();
                        $("#scoreUnit").html(" 积分");
                    } else if (res.d.PayType == 2) {
                        //金额支付
                        $("#freeOrScore").hide();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#price").html(res.d.PayAmount);
                        $("#hidjine").val(res.d.PayAmount);
                    } else if (res.d.PayType == 3) {
                        //混合支付
                        $("#scoreUnit").show();
                        $("#price").show();
                        $("#priceUnit").show();
                        $("#freeOrScore").html(res.d.PayBonus);
                        $("#hidjifen").val(res.d.PayBonus);
                        $("#price").html(res.d.PayAmount);
                        $("#hidjine").val(res.d.PayAmount);
                    }

                    //日期排序
                    _choiceSessionDateList.sort(function (a, b) {
                        return a.SessionDate > b.SessionDate ? 1 : -1;
                    });
                    for (var i = 0; i < _choiceSessionDateList.length; i++) {
                        //格式化日期
                        _choiceSessionDateList[i].SessionDate = util.dateFormat(_choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd');
                        //初始化日期选择控件数据
                        _enabledarr.push(_choiceSessionDateList[i].SessionDate);
                    }
                    for (var i = 0; i < _choiceSessionModelList.length; i++) {
                        _choiceSessionModelList[i].SessionDate = util.dateFormat(_choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd');
                        //格式化场次选择时间
                        _choiceSessionModelList[i].SessionStartTime = util.dateFormat(_choiceSessionModelList[i].SessionStartTime, 'HH:mm');
                        _choiceSessionModelList[i].SessionEndTime = util.dateFormat(_choiceSessionModelList[i].SessionEndTime, 'HH:mm');
                        _choiceSessionModelList[i].IsAudit = _isAudit;
                    }
                    var minDate = _choiceSessionDateList[0].SessionDate;
                    var maxDate = _choiceSessionDateList[_choiceSessionDateList.length - 1].SessionDate;
                    _minDate = util.dateFormat(_choiceSessionDateList[0].SessionDate, 'yyyy/MM') + '/01';
                    _maxDate = getLastDay(maxDate);

                    htmlSelect(_choiceSessionDateList[0], _choiceSessionDateList);

                    choice.sessionData(_choiceSessionDateList[0].SessionDate);
                    //点击更多触发日历控件
                    $("#date-multiple").calendar({
                        multiple: false,
                        value: [_choiceSessionDateList[0].SessionDate],
                        minDate: _minDate,
                        maxDate: _maxDate,
                        enabledarr: _enabledarr, //需要传入的数组
                        list: _choiceSessionDateList,
                        onOpen: function () {
                            $(".mask").show();
                        },
                        onChange: function (p, values, displayValues) {
                            var curSelect;  //当前选择日期
                            var selectArr = p.params.list; //转换日期格式
                            for (var i = 0; i < selectArr.length; i++) {
                                if (values[0] == selectArr[i].SessionDate) {
                                    curSelect = selectArr[i];
                                }
                            }
                            htmlSelect(curSelect, selectArr);
                            choice.sessionData(curSelect.SessionDate);
                        },
                        onClose: function () {
                            $(".mask").hide();
                            $(".moredate").removeClass("cur");
                            if (!$(".actionlist .item").hasClass("cur")) {
                                $(".moredate").parent().find(".item").eq(0).addClass("cur");
                            }
                        }
                    });
                }
            }, errorCallback: function (res) {
                lib.mcDialog("<span style='color:#2c2c2c;'>" + res.e + "</span>", "确定", function () {
                    app.gotoPage($SiteDomain + $mid + '/promotion/index?t=1');
                });
            }
        });


    },

    sessionData: function (date) {
        _sessionSelected = [];
        for (var i = 0; i < _choiceSessionModelList.length; i++) {
            if (date == _choiceSessionModelList[i].SessionDate) {
                //初始化场次数据
                _sessionSelected.push(_choiceSessionModelList[i]);
            }
        }
        //时间排序
        _sessionSelected.sort(function (a, b) {
            return a.SessionStartTime > b.SessionStartTime ? 1 : -1;
        });
        choice.initSession();
    },

    initSession: function () {
        if (_sessionSelected != null && _sessionSelected.length > 0) {
            var s = {};
            //debugger
            s.SessionID = _sessionID;
            s.IsHideSignCount = _isHideSignCount;
            s.SessionArray = _sessionSelected;
            s.IsAudit = _isAudit;
            // 当前已选择的场次
            s.ChoiseSessionList = _sessionSelectList;
            var tempMsg = doT.template($("#sessionTemplate").html());
            var strHtml = tempMsg(s);
            $('#sessionlist').html(strHtml);
            var isenable = false;
            for (var i = 0; i < _sessionSelected.length; i++) {
                var useSignStatus = _sessionSelected[i].UserSignStatus;
                var auditStatus = _sessionSelected[i].AuditStatus;
                if (useSignStatus == null || useSignStatus == -1 ) {
                    isenable = true;
                    break;
                } else if (auditStatus == 3){
                    isenable = true;
                    break;
                }
            }
            if (!isenable) {
                $("#btnStart").attr("disabled", "true");
                $("#btnStart").attr("class", "font16 disabled");
            } else {
                $("#btnStart").removeAttr("disabled");
                $("#btnStart").removeClass("disabled");
            }

            //多选场次
            $(".sessionlist .item").click(function (e) {                
                var selectedSessionID = $(this).find("a").attr("data-id");
                _sessionID = selectedSessionID;
                var isHasSelectedSession = false;
                var selectedSession = {};
                if (_sessionSelectList != null && _sessionSelectList.length > 0) {
                    selectedSession = _sessionSelectList.find(x => x.SessionID == Number(selectedSessionID));
                    if (selectedSession != undefined) {
                        isHasSelectedSession = true;
                    }
                }
                if ($(this).hasClass("cur")) {
                    $(this).find(".sessionChoise").hide();
                    $(this).find("#s-inpu").val(1);
                    if (isHasSelectedSession) {
                        _sessionSelectList.splice($.inArray(selectedSession, _sessionSelectList), 1);
                    }

                    $("#spSessionPepleCount").html(choice.GetSessionPeopleCount());
                    $("#spSessionCount").html(_sessionSelectList.length);
                    choice.SetPayData();

                } else {
                    // 如果最多报名次数 - 已经报名次数 < 当前报名次数 则不让再次报名 提示
                    var totalCount = choice.GetSessionPeopleCount();
                    if (Number(_signLimitCount) - Number(_signedSessionCount) <= totalCount) {
                        //ui_ctrl.mcDialog('报名人次不能大于可报名人次');
                        ui_ctrl.mcDialog('本活动最多可报名' + _signLimitCount+'人次');
                        return;
                    }
                    $(this).find(".sessionChoise").show();
                    if (!isHasSelectedSession) {
                        _sessionSelectList.push({ "SessionID": Number(selectedSessionID), "Count": 1 });
                    }
                    $("#spSessionPepleCount").html(choice.GetSessionPeopleCount());
                    $("#spSessionCount").html(_sessionSelectList.length);
                    choice.SetPayData();
                }

                $(this).toggleClass("cur");

            });

             $('.mc_count').click(function (e) {
                e.stopPropagation();  //禁止冒泡                 
                var obj = $(this).parents(".item");
                var selectedSessionID = $(obj).find("a").attr("data-id");
                 var _sessionEn = _sessionSelectList.find(x => x.SessionID == Number(selectedSessionID));
                 if (_sessionEn != undefined) {
                     _sessionEn.Count = Number($(obj).find("#s-inpu").val());
                     _sessionEn.Count = _sessionEn.Count < 1 ? 1 : _sessionEn.Count;
                 }

                 if (_sessionEn != undefined) {
                     // 如果最多报名人次 - 已报名人次 - 当前报名人次 小于0  说明报名的场次多了 需把增加的场次再减少1
                     if (_signLimitCount - _signedSessionCount - choice.GetSessionPeopleCount() < 0) {
                         var option = {
                             v: Number(_sessionEn.Count - 1)
                         }
                         obj.find("#s-inpu").val(_sessionEn.Count-1);
                         $('.mc_count').SetV(option);
                         _sessionEn.Count = Number(_sessionEn.Count-1);
                         //ui_ctrl.mcDialog('报名人次不能大于可报名人次');
                         ui_ctrl.mcDialog('本活动最多可报名' + _signLimitCount+'人次');
                         return;
                     }
                 }

                 $("#spSessionPepleCount").html(choice.GetSessionPeopleCount());
                 // 最多可报名场次 - 已报名场次 - 当前报名场次 < 0

                 choice.SetPayData();
                 

            });
            $('.mc_count').mcCount();
        }
    },
    //WriteChoiseSession: function (obj) {
    //    var selectedSessionID = $(obj).find("a").attr("data-id");
    //    var _sessionEn = _sessionSelectList.find(x => x.SessionID == Number(selectedSessionID));
    //    if (_sessionEn != undefined) {
    //        _sessionEn.Count = Number($(obj).find("#s-inpu").val());
    //    }
    //    $("#spSessionPepleCount").html(choice.GetSessionPeopleCount());
    //},
    GetSessionPeopleCount:function () {
        if (_sessionSelectList.length > 0) {
            var index = 0;
            _sessionSelectList.forEach(function (item) {
                index += Number(item.Count);
            });
            return index;
        }
        return 0;
    },
    SetPayData: function () {
        var choiseCount = choice.GetSessionPeopleCount();
        if ($("#hidpayType").val() != "0") {
            if (choiseCount == 0) {
                $("#freeOrScore").html($("#hidjifen").val());
                $("#price").html($("#hidjine").val());
            } else {
                $("#freeOrScore").html(Number($("#hidjifen").val()) * choiseCount);
                $("#price").html((Number($("#hidjine").val()) * choiseCount).toFixed(2));

            }
        }
    },
    SessionChoiseChange: function () {
        var _html = "";
        _sessionSelectList.forEach(function (item) {
            var checkSession = _choiceSessionModelList.find(x => x.SessionID == item.SessionID);
            if (checkSession != undefined) {
                var checkData = _choiceSessionDateList.find(x => x.SessionDate == checkSession.SessionDate);
                if (checkData != undefined) {
                    _html += '<div class="bar"><span>' + checkData.SessionDate + ' ' + checkData.Week + checkSession.SessionStartTime + '-' + checkSession.SessionEndTime + '</span><span>报名' + item.Count + '人次</span></div>';
                }
            }
        });
        $(".showcon").html(_html);
    },
    ButtonBind: function () {
        //切换日期tab
        $(".actionlist .item").click(function () {
            $(this).addClass("cur").siblings().removeClass("cur");
            var date = $(this).find(".inner .date").attr("data-date");
            choice.sessionData(date);
        })

        $("#btnStart").click(function () {
            if (typeof _sessionID == 'undefined' || _sessionID == null || _sessionID == '' || _sessionSelectList.length<1) {
                ui_ctrl.mcDialog('请选择活动场次');
                return;
            }
            if (_isUserSignLimit) {
                ui_ctrl.showTip('已达报名次数上限');
                $("#btnStart").attr("disabled", "true");
                $("#btnStart").attr("class", "font16 disabled");
                return;
            }
            localStorage.removeItem("SelectSession");

            //var sessionSelectList = [{ "SessionID": Number(_sessionID), "Count": 1 }, { "SessionID": 3655, "Count": 1 }, { "SessionID": 3652, "Count": 1 }];
            localStorage["SelectSession"] = JSON.stringify(_sessionSelectList);


            localStorage.removeItem("SelectSessionCount");
            localStorage["SelectSessionCount"] = choice.GetSessionPeopleCount();

            if (_isWriteRI) {
                //跳转到报名信息填写页面（或展示填写报名信息的DIV）
                app.gotoPage($ActivitySignUp + "&sessionid=" + _sessionID);
            } else {
                
                var infoConfirm = $SiteDomain + $mid + '/activity/InfoConfirm?id=' + _id + '&sessionid=' + _sessionID;
                app.gotoPage(infoConfirm);
                
            }

        })

        ////多选场次
        ////$(".sessionlist .item").click(function (e) {
        //$('#sessionlist').delegate('.sessionlist .item', "click", function () {
        //    console.log("进入Item1");
        //    $(this).toggleClass("cur");
        //})

        ////加减
        //$('.mc_count').click(function (e) {
        //    e.stopPropagation();  //禁止冒泡
        //})
        //$('.mc_count').mcCount();

        //点击展开收起已选场次
        $(".chosedbox .tapbox").click(function () {           
            $(".chosedbox .tapbox").toggleClass("isshow")
            var _html = "";
            _sessionSelectList.forEach(function (item) {
                var checkSession = _choiceSessionModelList.find(x => x.SessionID == item.SessionID);
                if (checkSession != undefined) {
                    var checkData = _choiceSessionDateList.find(x => x.SessionDate == checkSession.SessionDate);
                    if (checkData != undefined) {
                        _html += '<div class="bar"><span>' + checkData.SessionDate + ' ' + checkData.Week + checkSession.SessionStartTime + '-' + checkSession.SessionEndTime + '</span><span>报名' + item.Count + '人次</span></div>';
                    }
                }
            });
            $(".showcon").html(_html);

            if ($(this).hasClass("isshow")) {
                $(".smaskDiv").addClass("smask");
                $(".showcon").show();
            } else {
                $(".smaskDiv").removeClass("smask");
                $(".showcon").hide();
            }
        });

    }
}