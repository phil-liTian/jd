var Edit = function () {
    var form = $('#formData');
    //选择奖励配置
    var SwitchTab = function (target) {
        var refId = $(target).attr("id");
        var opid = "Div" + refId
        if ($(target).is(':checked')) {
            $("div[data-name='" + opid + "']").show();
        }
        else {
            $("div[data-name='" + opid + "']").hide();
        }
    }
    // 选择券
    var SelectCoupon = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#hxTitle").data("type", "1").text("新增券");
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    //选择游戏
    var SelectGame = function () {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: { mid: Menu.mallID, type: 1, jsFunc: "Edit.InterfaceEject", pageIndex: 1, pageSize:10},
            url: Menu.siteUrl_LotteryMp + "LotteryTemp/selLottery/List?mallid=" + Menu.mallID,
            success: function (res) {
                $("#hxTitle").data("type", "2").text("新增抽奖");
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    // 添加券
    var doAddContent = function () {
        if ($("#hxTitle").data("type") == "2") {
            // 游戏
            var lottery = lotteryConfirmOn();
            addGame(lottery);

            return;
        }

        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        if ($("#hxTitle").data("type") == "1") {
            //是否已添加
            var isadded = false;
            $.each($("#tblCoupon tbody tr").find("td:eq(0)"), function (index, item) {
                if ($.trim($(item).text()) == selectedCoupon.ID) {
                    isadded = true;
                    App.showTips("券" + selectedCoupon.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });
            if (isadded) {
                return;
            }

            $('#divShowReward').modal('hide');
            var list = doT.template(couponTemplate);
            $("#tblCoupon tbody").append(list(selectedCoupon));
        }
    }
    //添加游戏
    var addGame = function (lottery) {
        if ($("#hxTitle").data("type") == "2") {
            // 是否已添加
            var isadded = false;
            $.each($("#tblGame tbody tr").find("td:eq(1)"), function (index, item) {
                if ($.trim($(item).text()) == lottery.ID) {
                    isadded = true;
                    App.showTips("游戏" + lottery.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });
            if (isadded) {
                return;
            }
            var approw = "<tr>";
            approw += "<td>" + lottery.TypeName + "</td>";
            approw += "<td>" + lottery.ID + "</td>";
            approw += "<td>" + lottery.Name + "</td>";
            approw += "<td>" + lottery.DisplayTimeBegin.replace("T", " ").split("+")[0] + "~" + lottery.DisplayTimeEnd.replace("T", " ").split("+")[0] + "</td>";
            approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.GameCountCheck(this)'></td>";
            approw += "<td>" + (lottery.Status == 1 ? "正常" : "冻结") + "</td>";
            approw += "<td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>";
            approw += "</tr>";
            $('#divShowReward').modal('hide');
            $("#tblGame tbody").append(approw);

        }
    }
    var couponTemplate = "{{if(it!=null){}}"
        + " <tr data-type='{=it.Type}'>"
        + "        <td>{{=it.ID}}</td>"
        + "                <td>--</td>"
        + "                <td>{{=it.Name}}</td>"
        + "                  <td>{{=it.StoreCount}}</td>"
        + "                    <td>{{=it.StoreOverCount}}</td>"
        + "                    <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponCountCheck(this)'> </td>"
        + "                     <td>--</td>"
        + "                     <td>{{=it.MallOrShopName}}</td>"
        + "                     <td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
        + "             <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponSingleCheck(this)'> </td>"
        + "              <td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>"
        + "              </tr>"
        + "               {{}}}";

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');

            var formData = form.serializeObject();
            // 活动时间
            var timeArea = formData.TimeArea.split('~');
            formData.StartTime = timeArea[0];
            formData.EndTime = timeArea[1];


            //奖励不可为空
            if (!formData.IsRewardCoupon && !formData.IsRewardGame && !formData.IsRewardBonus && !formData.IsRewardGameV2) {
                App.showTips('请选择奖励内容!');
                return false;
            }
            // 奖励积分
            formData.IsRewardBonus = formData.IsRewardBonus == "on";
            if (formData.IsRewardBonus) {
                if (!Tools.isPositiveNum(formData.RewardBonus)) {
                    App.showTips('奖励积分为大于0的正整数!');
                    return;
                }
            }

            // 奖励券
            var checkFlag = true;
            formData.MallID = Menu.mallID;

            formData.IsRewardCoupon = formData.IsRewardCoupon == "on";
            if (formData.IsRewardCoupon) {
                var coupons = $("#tblCoupon tbody tr");
                if (coupons.length == 0) {
                    App.showTips('请选择需要投放的券!');
                    return;
                }
                formData.CouponRuleList = [];
                $.each(coupons, function (index, coupon) {
                    var cobj = {};
                    cobj.Type = $.trim($(coupon).data("type")) ||"Coupon";
                    cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                    cobj.PutID = $.trim($(coupon).find("td:eq(1)").text()) || "0";
                    cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                    cobj.StoreCount = $.trim($(coupon).find("td:eq(3)").text());
                    cobj.StoreOverCount = $.trim($(coupon).find("td:eq(4)").text());

                    // 投放量
                    var putInCount = $(coupon).find("td:eq(5)").data("srcval") || "0";
                    if (parseInt(putInCount) < 0) {
                        checkFlag = false;
                        App.showTips('券的投放量需大于0!');
                        return false;
                    }
                    cobj.UpdatePutInCount = $(coupon).find("td:eq(5)").data("ucount");
                    cobj.PutInCount = parseInt(putInCount);
                    cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());
                    cobj.MallOrShopName = $.trim($(coupon).find("td:eq(7)").text());
                    cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(8)").text()) == "是" ? true : false;

                    // 投放量
                    var sendCount = $(coupon).find("td:eq(9)").find("input").val() || "0";
                    if (parseInt(sendCount) <= 0) {
                        checkFlag = false;
                        App.showTips('单次发放数量需大于0!');
                        return false;
                    }
                    cobj.RewardCount = parseInt(sendCount);
                    formData.CouponRuleList.push(cobj);
                });
            }
            if (!checkFlag) {
                return;
            }
            // 游戏
            formData.IsRewardGame = formData.IsRewardGame == "on";
            if (formData.IsRewardGame) {
                var games = $("#tblGame tbody tr");
                if (games.length == 0) {
                    App.showTips('请选择需要添加的抽奖活动!');
                    return;
                }
                formData.RewardGameList = [];
                $.each(games, function (index, game) {
                    var gobj = {};
                    gobj.TypeName = $.trim($(game).find("td:eq(0)").text());
                    gobj.ID = $.trim($(game).find("td:eq(1)").text());
                    gobj.Name = $.trim($(game).find("td:eq(2)").text());
                    var date_s = $.trim($(game).find("td:eq(3)").text()).split("~");
                    gobj.EStartTime = date_s[0];
                    gobj.EEndTime = date_s[1];
                    gobj.Status = $.trim($(game).find("td:eq(5)").text()) == "正常" ? 1 : 0;;
                    // 投放量
                    var rewardCount = $(game).find("td:eq(4)").find("input").val() || "0";
                    if (parseInt(rewardCount) <= 0) {
                        checkFlag = false;
                        App.showTips('抽奖机会需大于0!');
                        return false;
                    }
                    gobj.RewardCount = parseInt(rewardCount);
                    formData.RewardGameList.push(gobj);
                });
            }
            debugger
            //新版游戏
            formData.IsRewardGameV2 = formData.IsRewardGameV2 == "on";
            if (formData.IsRewardGameV2) {
                var games = $("#tblGameFriends tbody tr");
                if (games.length == 0) {
                    App.showTips('请选择需要添加的抽奖活动!');
                    return;
                }
                formData.RewardGameV2List = [];
                $.each(games, function (index, game) {
                    var gobj = {};
                    if ($(game).data("t").TypeId) {
                        gobj.TypeId = $(game).data("t").TypeId
                    } else {
                        gobj.TypeId = $(game).data("t").gameTypeCode
                    }
                    if ($(game).data("t").Url) {
                        gobj.Url = $(game).data("t").Url
                    } else {
                        gobj.Url = $(game).data("t").gameUrl
                    }
                    gobj.TypeName = $.trim($(game).find("td:eq(0)").text());
                    gobj.ID = $.trim($(game).find("td:eq(1)").text());
                    gobj.Name = $.trim($(game).find("td:eq(2)").text());
                    var date_s = $.trim($(game).find("td:eq(3)").text()).split("至");
                    gobj.EStartTime = date_s[0];
                    gobj.EEndTime = date_s[1];
                    gobj.Status = $.trim($(game).find("td:eq(5)").text()) == "正常" ? 1 : 0;;
                    // 投放量
                    var rewardCount = $(game).find("td:eq(4)").find("input").val() || "0";
                    if (parseInt(rewardCount) <= 0) {
                        checkFlag = false;
                        App.showTips('抽奖机会需大于0!');
                        return false;
                    }
                    gobj.RewardCount = parseInt(rewardCount);
                    formData.RewardGameV2List.push(gobj);
                });
            }
            if (!checkFlag) {
                return;
            }
            //奖励上限判断
            if (!isPositiveNum(formData.RewardUpperLimit)) {
                App.showTips('奖励上限为正整数或者0!');
                return;
            }
            App.blockUI(pageContent, false);
            console.log(formData)
            $.ajax({
                type: "POST",
                data: formData,
                url: "/Survey/DoSurveyEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/Survey/SurveyList?mallID=" + Menu.mallID + "&groupID=6";
                            }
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

    var isPositiveNum = function (s)
    {
        var re = /^(0|\+?[1-9][0-9]*)$/;
        return re.test(s)
    }
    //修改投放量
    var updateCountRow;
    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    }
    //保存修改
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        var newpuCount = parseInt($(updateCountRow).closest("td").data("ucount") || "0");
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整投放量需为整数!");
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0) {
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False') {
            count = "-" + count;
        }

        if (parseInt(count) != 0) {
            //投放量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) < 0) {
                App.showTips("投放量不能小于0!");
                return;
            }
            //剩余量
            var remainCount = parseInt($(updateCountRow).closest("tr").find("td:eq(6)").text());
            if (remainCount + parseInt(count) < 0) {
                App.showTips("剩余量不能小于0!");
                return;
            }
            newpuCount = newpuCount + parseInt(count);
            $(updateCountRow).closest("td").data("ucount", newpuCount);
            $(updateCountRow).closest("tr").find("td:eq(5)").data("val", parseInt(allCount + parseInt(count)));
            $(updateCountRow).closest("tr").find("td:eq(6)").text(parseInt(remainCount + parseInt(count)))
            $(updateCountRow).find("span").text(parseInt(allCount + parseInt(count)));
        }
        updateCountRow = null;
        $("#divUpdatePutIn").modal("hide");
    }
    //更改投放量
    var CouponCountCheck = function (target) {
        var cval = $(target).val();
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            $(target).closest("td").data("srcval", "").data("val", "");
            App.showTips("投放量需为正整数!");
            $(target).closest("tr").find("td:eq(6)").text("");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(4)").text());
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            $(target).closest("td").data("srcval", canUse).data("val", canUse);
            $(target).closest("tr").find("td:eq(6)").text(canUse);
            return;
        }
        $(target).closest("td").data("srcval", thisUse).data("val", thisUse);
        $(target).closest("tr").find("td:eq(6)").text(thisUse);
    }
    var CouponSingleCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("单次发放数量需为正整数!");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(5)").data("val") || "0");
        if (!(canUse > 0)) {
            $(target).val("");
            App.showTips("请先输入投放量!");
            return;
        }
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("单次发放数量不可大于投放量!");
            $(target).val(canUse);
            return;
        }
    }

    var GameCountCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("奖励抽奖机会次数需为正整数!");
            return;
        }
    }
    var deleteCouponRow = function (target) {
        $(target).closest("tr").remove();
    }
    var ConfirmClose = function () {
        $("#confirmModal").modal("show");
    }

    var doConfirmClose = function () {
        $("#confirmModal").modal("hide");
        location.href = "/Survey/SurveyList?mallID=" + Menu.mallID + "&groupID=6";
    }

    var inviteRewardGame;
    var selectGameV2 = function (type, target) {
        $("#addGarm").data("type", type)
        inviteRewardGame = target
        $("#divShowRewardv2").modal("show");
    }
    var confirmGameHandle = function () {
        debugger
        let isadd = false
        let gameSelected = this.gameSelected;
        let txttblGame = "#tblGame"
        if ($("#addGarm").data("type") == 1) {
            txttblGame = "#tblGameFriends"
        }
        $.each($(inviteRewardGame).parents(".row:eq(0)").next().find(txttblGame + " tbody tr"), function (index, ele) {
            if ($(ele).data("t").ID == gameSelected.gameId) {
                isadd = true
            }
        })
        if (isadd) {
            App.showTips("抽奖" + gameSelected.gameName + "已添加,请勿重复添加!");
            $("#divShowRewardv2").modal("hide");
            return
        }
        gameSelected.ID = gameSelected.gameId
        var approw = "<tr data-t='" + JSON.stringify(gameSelected) + "'>";
        approw += "<td>" + gameSelected.gameTypeName + "</td>";
        approw += "<td>" + gameSelected.gameId + "</td>";
        approw += "<td><p class='actionName'>" + gameSelected.gameName + "</p></td>";
        approw += "<td>" + gameSelected.LotteryTime + "</td>";
        approw += "<td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.GameCountCheck(this)'></td>";
        approw += "<td>" + (gameSelected.Status == 1 ? "正常" : "冻结") + "</td>";
        approw += "<td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>";
        approw += "</tr>";
        $(inviteRewardGame).parents(".row:eq(0)").next().find(txttblGame + " tbody").append(approw)
        $("#divShowRewardv2").modal("hide");
    }
    return {
        init: function () {
            //validate初始化
            var error = $('.alert-danger', form);
            var success = $('.alert-success', form);

            form.validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input
                ignore: "",
                rules: {
                    SurveyName: {
                        required: true,
                        maxlength: 20,
                    },
                    SurveyId: {
                        required: true
                    },
                    TimeArea: {
                        required: true
                    }
                },

                //messages: {
                //},

                invalidHandler: function (event, validator) { //display error alert on form submit
                    success.hide();
                    error.show();
                },
                highlight: function (element) { // hightlight error inputs
                    $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
                },
                unhighlight: function (element) { // revert the change done by hightlight
                    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
                },
                success: function (label) {
                    label.closest('.form-group').removeClass('has-error'); // set success class to the control group
                },
                submitHandler: function (form) {
                    success.show();
                    error.hide();
                }
            });
            //时间控件初始化
            $('#TimeArea').daterangepicker({
                "ranges": {
                    '今天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(1, 'days').format('YYYY-MM-DD HH:mm:ss')],
                    '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD HH:mm:ss'), moment().format('YYYY-MM-DD HH:mm:ss')],
                    '后7天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(7, 'days').format('YYYY-MM-DD HH:mm:ss')],
                    '后30天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(30, 'days').format('YYYY-MM-DD HH:mm:ss')],
                    '这个月': [moment().format('YYYY-MM') + '-01 00:00:00', moment().format('YYYY-MM') + '-' + moment().daysInMonth() + " 00:00:00"],
                    '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01' + " 00:00:00", moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 00:00:00"],
                },
                "autoUpdateInput": false,
                "timePicker": true,
                "timePicker24Hour": true,
                "timePickerSeconds": true,
                "locale": {
                    "direction": "ltr timeBtnRight",
                    "customRangeLabel": "自定义",
                    "separator": "~",
                    "applyLabel": "确认",
                    "cancelLabel": "删除",
                    "format": "YYYY-MM-DD HH:mm:ss"
                },
            });

            $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            });

            $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });

            $("#pageIframe").attr("src", Menu.$SiteDomain_MP + "a/commpage/game?mallID=" + Menu.mallID + "&channelNo=14&key=" + Math.random())
            $("#pageIframe").on('load', function (e) {
                var LuckDrawType = 1;
                e.target.contentWindow.postMessage(
                    {
                        type: "mp-pagemessage",
                        fromSource: { LuckDrawType }
                    },
                    "*"
                );
            })
            window.addEventListener("message", e => {
                let { type, fromSource, searchData } = e.data;
                if (type == "mp-gamemessage") {
                    this.gameSelected = {
                        gameTypeCode: searchData.LotteryType,
                        gameTypeName: fromSource.LotteryTypeName,
                        gameId: fromSource.LotteryID,
                        gameName: fromSource.LotteryName,
                        startTime: fromSource.StarTime,
                        endTime: fromSource.EndTime,
                        times: 1,
                        imageUrl: "",
                        Status: 1,
                        gameUrl: fromSource.Url,
                        LotteryTime: fromSource.LotteryTime,
                    }
                }
            });
        },
        SwitchTab: SwitchTab,
        SelectCoupon: SelectCoupon,
        doAddContent: doAddContent,
        SelectGame: SelectGame,
        addGame: addGame,
        postData: postData,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        CouponCountCheck: CouponCountCheck,
        deleteCouponRow: deleteCouponRow,
        CouponSingleCheck: CouponSingleCheck,
        GameCountCheck: GameCountCheck,
        ConfirmClose: ConfirmClose,
        doConfirmClose: doConfirmClose,
        selectGameV2: selectGameV2,
        confirmGameHandle: confirmGameHandle
    };
}();