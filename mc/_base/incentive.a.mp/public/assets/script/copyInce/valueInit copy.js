var valueInit = function () {

    /* 商家数据 */
    var ShopList = {};
    /* 已选择商户ID集合 */
    var ShopIDList = "";
    /* 已选择业态ID集合 */
    var CommercialTypeIDList = "";

    /* 已选择街区ID集合 */
    var StreetIDs = "";
    /* 修改时以选择商户 */
    var ModifyJoinShopList = {};
    /* 修改时以选择业态 */
    var ModifyJoinYeTaiList = {};
    /* 修改时以选择街区 */
    var ModifyJoinStreetList = {};

    /* 输入正整数 */
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    /*大于0的小数 */
    var Positive = function (value) {
        var parnt = /^\d+(?:\.\d{1,2})?$/;//  /^(\d|[1-9]\d+)(\.\d+)?$/;
        return !parnt.exec(value)
    };

    /* 基础规则信息必填 */
    var BasicRequired = function () {
        var form = {};
        form.ID = $("#hidIBRID").val();
        form.MallID = Tools.GetParam("mallID") ? Tools.GetParam("mallID") : 0;
        form.GroupID = Tools.GetParam("mGroupID") ? Tools.GetParam("mGroupID") : 0;
        form.LevelType = $("#hidLevelType").val();
        form.Sort = $("#txt_Sort").val();
        /* 活动名称 */
        form.Name = $("#txt_BaseName").val().trim();
        if (form.Name == "") {
            $("#divMsg2").html("请填写活动名称");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        /* 列表图片 */
        if ($("#PictureOne").val().replace(/\s/g, "") == "") {
            $("#divMsg2").html("请选择列表图片");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        form.PictureOne = $("#PictureOne").val();

        form.UseRank = $("#cb_UseRank").is(":checked");

        /* 活动时间 */
        if ($("#txtEnableTime").val().replace(/\s/g, "") == "") {
            $("#divMsg2").html("请选择活动时间");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        var enableTimeArr = $("#txtEnableTime").val().split("~");
        if (enableTimeArr.length == 2) {
            form.EnableBeginTime = enableTimeArr[0];
            form.EnableEndTime = enableTimeArr[1];
        }
        /* 展示时间 */
        if ($("#txtShowTime").val().replace(/\s/g, "") == "") {
            $("#divMsg2").html("请选择展示时间");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        var showTimeArr = $("#txtShowTime").val().split("~");
        if (showTimeArr.length == 2) {
            form.ShowBeginTime = showTimeArr[0];
            form.ShowEndTime = showTimeArr[1];
        }
        /* 活动说明 */
        if ($("#txt_Explain").val().replace(/\s/g, "") == "") {
            $("#divMsg2").html("请填写活动说明");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        form.Explain = $("#txt_Explain").val().replace(/"/g, "'");
        /*获取计算规则*/
        var radio_Rule = $('input[name="ckCalculationBaseRule"]:checked').val();
        switch (radio_Rule) {
            case "1":
                form.IsActivityHeapConsume = true;
                form.IsEverydayHeapConsume = false;
                form.IsSingleConsume = false;
                break;
            case "2":
                form.IsActivityHeapConsume = false;
                form.IsEverydayHeapConsume = true;
                form.IsSingleConsume = false;
                break;
            case "3":
                form.IsActivityHeapConsume = false;
                form.IsEverydayHeapConsume = false;
                form.IsSingleConsume = true;
                break;
        }

        /* 参与时段 */
        var getWeekList = [];
        $($("input[name='weekDay']:checked")).each(function (index, item) {
            getWeekList.push(Number($(this).val()));
        });
        if (getWeekList.length == 0) {
            $("#divMsg2").html("请选择参与时段");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        form.WeekList = getWeekList;

        /* 设置每日参与时段 */
        if ($("#ck_IsSetDPTList").is(":checked") && GetDPTList().length < 1) {
            $("#divMsg2").html("请选择每日参与时段");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        /*获取每日时段的值*/
        if ($("#ck_IsSetDPTList").is(":checked")) {
            form.IsSetDPTList = true;
            /*每日交叉值*/
            var repeatDPT = GetDPTListRepeat();
            if (!repeatDPT) {
                $("#btn_Save").attr("disabled", false);
                return false;
            }
            form.DPTList = GetDPTList();


        } else {
            form.IsSetDPTList = false;
            form.DPTList = [];
        }

        /* 计算方式 */
        if ($("#cb_ConsumeQuota").is(":checked") == false && $("#cb_IsConsumeNumber").is(":checked") == false) {
            $("#divMsg2").html("请选择计算方式");
            $('#divShow').modal('show');
            $("#btn_Save").attr("disabled", false);
            return false;
        }
        /* 按消费金额 */
        if ($("#cb_ConsumeQuota").is(":checked") == true) {
            form.IsConsumeQuota = true;
            var radio_cb_CalculationRule = $('input[name="cb_CalculationRule"]:checked').val();
            switch (radio_cb_CalculationRule) {
                case "1":
                    form.IsConsumeMoney = true;
                    break;
                case "2":
                    form.IsConsumeScore = true;
                    break;
            }
        }
        /* 按消费笔数*/
        if ($("#cb_IsConsumeNumber").is(":checked") == true) {
            form.IsConsumeNumber = true;
        }
        /* 额外参与机会 */
        if ($("#cb_IsExtraChance").is(":checked")) {
            form.IsExtraChance = true;
            form.ExtraChanceExplain = $("#txt_ExtraChanceExplain").val();
            if (form.ExtraChanceExplain.replace(/\s/g, "") == "") {
                $("#divMsg2").html("请输入额外机会获得说明");
                $('#divShow').modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
        }

        /* 选择项目 */
        if (isGroupMode) {
            form.JoinMallList = groupIncentiveGlobalMasl.joinMallList;
            if (!form.JoinMallList || form.JoinMallList.length <= 0) {
                $("#divMsg2").html("请选择参与项目");
                $('#divShow').modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
        }

        /* 规则层级 */
        var ruleLevel = $("#sel_RuleLevel").val();
        form.RuleLevel = ruleLevel;
        if (isGroupMode) {
            //2商家；3业态；
            var isNotAllowedSave = false;
            var warningText = "";
            if (ruleLevel == "2" || ruleLevel == "3") {
                var warningTypeText = ruleLevel == "2" ? "商户" : (ruleLevel == "3" ? "业态" : "");
                // 每个项目都必须选择业态或商户
                groupIncentiveShopGlobalMasl.busines_mallList.forEach(function (mall) {
                    if (!mall.selectIDs || mall.selectIDs.length <= 0) {
                        isNotAllowedSave = true;
                        warningText += "[" + mall.Name + "]";
                    }
                });
                warningText += warningTypeText;
            }
            if (isNotAllowedSave) {
                $("#divMsg2").html("请选择" + warningText + "数据");
                $('#divShow').modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
            switch (ruleLevel) {
                case "2":
                    form.JoinShopList = GetSelShopListForGroup();
                    break;
                case "3":
                    form.JoinYeTaiList = GetSelYeTaiListForGroup();
                    break;
               
            }
        } else {
            //2商家；3业态；
            if (ruleLevel == "2" && valueInit.ShopIDList == "") {
                $("#divMsg2").html("请选择规则层级商户数据");
                $('#divShow').modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
            if (ruleLevel == "3" && valueInit.CommercialTypeIDList == "") {
                $("#divMsg2").html("请选择规则层级业态数据");
                $('#divShow').modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
            if (ruleLevel == "4" && valueInit.StreetIDs == "") {
                $("#divMsg2").html("请选择规则层级业态数据");
                $('#divShow').modal('show');
                $("#btn_Save").attr("disabled", false);
                return false;
            }
            switch (ruleLevel) {
                case "2":
                    form.JoinShopList = GetSelShopList();
                    break;
                case "3":
                    form.JoinYeTaiList = GetSelYeTaiList();
                    break;
                case "4":
                    form.JoinStreetList = GetSelStreetList();
                    break;
            }
        }
        return form;
    };

    /* 替换时分秒里面的字母 */
    var CharReplace = function (strValue) {
        if (strValue != "") {
            return strValue.replace(/h/g, 0).replace(/m/g, 0).replace(/s/g, 0);
        } else {
            return strValue;
        }
    }


    /* 判断每日参与时段重复 */
    var GetDPTListRepeat = function () {
        if ($("#ck_IsSetDPTList").is(":checked")) {
            if ($("#txt_TimeBegin1").val().length > 0) {
                var dailyPartTime1 = {};
                dailyPartTime1.TimeBegin = CharReplace($("#txt_TimeBegin1").val() + ":00");
                dailyPartTime1.TimeEnd = CharReplace($("#txt_TimeEnd1").val() + ":59");
                if (dailyPartTime1.TimeBegin > dailyPartTime1.TimeEnd) {
                    $("#divMsg2").html("每日参与时段的开始时间不能大于结束时间");
                    $('#divShow').modal('show');
                    return false;
                }
                if ($("#txt_TimeBegin2").val().length > 0) {
                    var dailyPartTime = {};
                    dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin2").val() + ":00");
                    dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd2").val() + ":59");
                    if (dailyPartTime.TimeBegin > dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段的开始时间不能大于结束时间");
                        $('#divShow').modal('show');
                        return false;
                    }
                    if (dailyPartTime1.TimeBegin >= dailyPartTime.TimeBegin && dailyPartTime1.TimeBegin <= dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段存在重叠，请重新输入");
                        $('#divShow').modal('show');
                        return false;
                    }
                    if (dailyPartTime1.TimeEnd >= dailyPartTime.TimeBegin && dailyPartTime1.TimeEnd < dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段存在重叠，请重新输入");
                        $('#divShow').modal('show');
                        return false;
                    }
                    if (dailyPartTime1.TimeBegin <= dailyPartTime.TimeBegin && dailyPartTime1.TimeEnd >= dailyPartTime.TimeEnd) {
                        $("#divMsg2").html("每日参与时段存在重叠，请重新输入");
                        $('#divShow').modal('show');
                        return false;
                    }
                }

            }
            if ($("#txt_TimeBegin2").val().length > 0) {
                var dailyPartTime = {};
                dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin2").val());
                dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd2").val());
                if (dailyPartTime.TimeBegin > dailyPartTime.TimeEnd) {
                    $("#divMsg2").html("每日参与时段的开始时间不能大于结束时间");
                    $('#divShow').modal('show');
                    return false;
                }
            }
        }
        return true;
    };

    /* 设置每日参与时段 */
    var GetDPTList = function () {
        var dptlist = [];
        if ($("#ck_IsSetDPTList").is(":checked")) {
            if ($("#txt_TimeBegin1").val().length > 0) {
                var dailyPartTime = {};
                dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin1").val() + ":00");
                dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd1").val() + ":59");
                dptlist.push(dailyPartTime);
            }
            if ($("#txt_TimeBegin2").val().length > 0) {
                var dailyPartTime = {};
                dailyPartTime.TimeBegin = CharReplace($("#txt_TimeBegin2").val() + ":00");
                dailyPartTime.TimeEnd = CharReplace($("#txt_TimeEnd2").val() + ":59");
                dptlist.push(dailyPartTime);
            }
        }
        return dptlist;
    };

    /* 获取选择商家数据 */
    var GetSelShopList = function () {
        var JoinShopList = [];
        $(valueInit.ShopIDList.substring(0, valueInit.ShopIDList.length - 1).split(',')).each(function (index, item) {
            var JoinShop = {};
            JoinShop.ID = item;
            $(valueInit.ShopList.Data).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinShop.Name = item0.Name;
                    JoinShop.Logo = item0.Logo;
                }
            });
            JoinShopList.push(JoinShop);
        });
        return JoinShopList;
    };
    /* 获取选择的业态数据 */
    var GetSelYeTaiList = function () {
        var JoinYeTaiList = [];
        $(valueInit.CommercialTypeIDList.substring(0, valueInit.CommercialTypeIDList.length - 1).split(',')).each(function (index, item) {
            var JoinYeTai = {};
            JoinYeTai.ID = item;
            $(valueInit.ShopList.Data2).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinYeTai.Name = item0.Name;
                }
            });
            JoinYeTaiList.push(JoinYeTai);
        });
        return JoinYeTaiList;
    };
    /* 获取选择商家数据 - 集团版 */
    var GetSelShopListForGroup = function () {
        var JoinShopList = [];
        groupIncentiveShopGlobalMasl.busines_mallList.forEach(function (mall) {
            mall.selectIDs.forEach(function (item) {
                var JoinShop = {
                    ID: item,
                    MallID: mall.ID
                };
                var shopList = groupIncentiveShopGlobalMasl.busines_shopListGroup.find(x => x.ID === mall.ID);
                if (shopList && shopList.busines_shopList && shopList.busines_shopList.data) {
                    var shopItem = shopList.busines_shopList.data.find(x => x.ID === Number(item));
                    if (shopItem) {
                        JoinShop.Name = shopItem.Name;
                        JoinShop.Logo = shopItem.Logo;
                    }
                }
                JoinShopList.push(JoinShop);
            })
        });
        return JoinShopList;
    }
    /* 获取选择业态数据 - 集团版 */
    var GetSelYeTaiListForGroup = function () {
        var JoinYeTaiList = [];
        groupIncentiveShopGlobalMasl.busines_mallList.forEach(function (mall) {
            mall.selectIDs.forEach(function (item) {
                var JoinShop = {
                    ID: item,
                    MallID: mall.ID
                };
                var shopList = groupIncentiveShopGlobalMasl.busines_shopListGroup.find(x => x.ID === mall.ID);
                if (shopList && shopList.busines_shopList && shopList.busines_shopList.Data2) {
                    var yeTaiItem = shopList.busines_shopList.Data2.find(x => x.ID === Number(item));
                    if (yeTaiItem) {
                        JoinShop.Name = yeTaiItem.Name;
                    }
                }
                JoinYeTaiList.push(JoinShop);
            })
        });
        return JoinYeTaiList;
    }
    /* 获取选择的街区数据 */
    var GetSelStreetList = function () {
        var JoinStreetList = [];
        $(valueInit.StreetIDs.substring(0, valueInit.StreetIDs.length - 1).split(',')).each(function (index, item) {
            var JoinStreet = {};
            JoinStreet.ID = item;
            $(valueInit.ShopList.Data3).each(function (index1, item0) {
                if (item0.ID == item) {
                    JoinStreet.Name = item0.Name;
                }
            });
            JoinStreetList.push(JoinStreet);
        });
        return JoinStreetList;
    }
    /* 打开选择券的弹层 */
    var ShowSelectCouponModal = function () {
        //加载数据加载中图标
        var pageContent = $('#div_CouponList');
        $("#hxTitle").html("选择券");
        //$("#div_Modal_LotteryList").html("");
        App.blockUI(pageContent, false);
                App.unblockUI(pageContent);
                $("#div_Modal_SelectCoupon").css("zIndex", 999999);
                $('#div_Modal_SelectCoupon').modal('show');
        // var postUrl = Menu.siteUrl_Coupon + "CVRuleTemp/SelCVRule/List?";
        // if (isGroupMode) {
        //     postUrl += "mallID=0&mGroupID=" + $("#hidMGroupID").val();
        // } else {
        //     postUrl += "mallid=" + Menu.mallID;
        // }
        // $.ajax({
        //     type: "Get",
        //     xhrFields: { withCredentials: true },
        //     url: postUrl,
        //     success: function (res) {
        //         $("#div_Modal_CouponList").html(res);
        //         App.unblockUI(pageContent);

        //         // 关键修复：禁用第一个模态框的 enforceFocus，避免影响 iframe 中的输入框
        //         var $prizeDivModal = $('#seniorModelDiv').data('bs.modal');
        //         if ($prizeDivModal) {
        //             $(document).off('focusin.bs.modal');
        //         }

        //         $("#div_Modal_SelectCoupon").css("zIndex", 999999);
        //         $('#div_Modal_SelectCoupon').modal('show');
        //     },
        //     error: function (res) {
        //         ShowError("加载数据失败!");
        //         App.unblockUI(pageContent);
        //     }
        // });
    };
    // 初始化抽奖机会组件
    var initLottery = function () {
        var $iframe = $("#iframeLotteryPage");
        $iframe.attr("src", Menu.Site_MP_Lottery_V2 + "a/commpage/game?mallID=" + Menu.mallID + "&channelNo=26&key=" + Math.random());
        $iframe.on('load', function (e) {
            var LuckDrawType = 1;
            e.target.contentWindow.postMessage(
                {
                    type: "mp-pagemessage",
                    fromSource: { LuckDrawType }
                },
                "*"
            );
        });
        window.addEventListener("message", e => {
            let { type, fromSource, searchData } = e.data;
            if (type === "mp-gamemessage") {
                lotterySelected = {
                    LotteryType: searchData.LotteryType,
                    LotteryTypeName: fromSource.LotteryTypeName,
                    LotteryID: fromSource.LotteryID,
                    LotteryName: fromSource.LotteryName,
                    StartTime: fromSource.StarTime,
                    EndTime: fromSource.EndTime,
                    LotteryTime: fromSource.LotteryTime,
                    LotteryUrl: fromSource.Url
                }
            }
        });
    };

    /* 打开选择V2抽奖的弹层 */
    var ShowSelectLotteryV2Modal = function () {
        $("#div_Modal_SelectLottery").modal("show");
    };


    /* 每日参与时段操作 */
    var OpDPTList = function () {
        //新增时段
        $("#btn_AddTime1").click(function (e) {
            $("#div_PartTime2").show();
            $("#btn_AddTime1").hide();
            $("#btn_AddTime2").hide();

        });
        //新增时段
        $("#btn_AddTime2").click(function (e) {
            $("#div_PartTime1").show();
            $("#btn_AddTime1").hide();
            $("#btn_AddTime2").hide();
        });
        $("#btn_DeleteTime1").click(function (e) {
            $("#btn_AddTime2").show();
            $("#div_PartTime1").hide();
            $("#txt_TimeBegin1").val("");
            $("#txt_TimeEnd1").val("");
            if ($("#div_PartTime2").is(":hidden")) {
                doChecked('ck_IsSetDPTList', false);
            }
        });
        $("#btn_DeleteTime2").click(function (e) {
            $("#btn_AddTime1").show();
            $("#div_PartTime2").hide();
            $("#txt_TimeBegin2").val("");
            $("#txt_TimeEnd2").val("");
            if ($("#div_PartTime1").is(":hidden")) {
                doChecked('ck_IsSetDPTList', false);
            }
        });
    };
    /* 操作多选按钮 */
    var doChecked = function (id, falg) {
        if ($("#" + id).is(":checked") != falg) {
            $("#" + id).trigger('click');
        }
    };
    /* 日期加减天数 */
    var getNewDay = function (dateTemp, days, isPlus) {
        var strData = dateTemp.substring(0, 10);
        var time = dateTemp.substring(10);
        var dateTempArr = strData.split("-");
        var nDate = new Date(dateTempArr[1] + '-' + dateTempArr[2] + '-' + dateTempArr[0]); //转换为MM-DD-YYYY格式    
        var millSeconds = 0;
        if (isPlus) {
            millSeconds = Math.abs(nDate) + (days * 24 * 60 * 60 * 1000);
        } else {
            millSeconds = Math.abs(nDate) - (days * 24 * 60 * 60 * 1000);
        }
        var rDate = new Date(millSeconds);
        var year = rDate.getFullYear();
        var month = rDate.getMonth() + 1;
        if (month < 10) month = "0" + month;
        var date = rDate.getDate();
        if (date < 10) date = "0" + date;
        return (year + "-" + month + "-" + date + time);
    }


    /*初始化商家选择控件*/
    var InitShopList = function (JoinShopList) {
        valueInit.ShopIDList = "";
        if (!jQuery.isEmptyObject(valueInit.ShopList)) {
            var html = "";
            var isCheck = false;
            //循环组装数据
            $(valueInit.ShopList.Data2).each(function (index, item) {
                html += "<optgroup label='" + item.ID + "' text='" + item.Name + "'>";
                $(valueInit.ShopList.Data).each(function (index2, item2) {
                    if (item2.MCT.ID == item.ID) {
                        //判断是否为修改时的初始化
                        if (jQuery.isEmptyObject(JoinShopList)) {
                            html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                        } else {
                            //判断当前商户是否为已经选择过的
                            $(JoinShopList).each(function (index3, item3) {
                                if (item3.ID == item2.ID) {
                                    isCheck = true;
                                }
                            });
                            //判断当前商户是否需要设置为选中状态
                            if (isCheck) {
                                html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
                                isCheck = false;
                            } else {
                                html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                            }
                        }
                    }
                });
                html += "</optgroup>";
            });
            $("#dll_Shop").html(html);
            //初始化商户选择控件
            $('#dll_Shop').multiSelect({
                selectableOptgroup: true,
                selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                afterInit: function (ms) {
                    var that = this,
                        $selectableSearch = that.$selectableUl.prev(),
                        $selectionSearch = that.$selectionUl.prev(),
                        selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                        selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                    that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                        .on('keydown', function (e) {
                            if (e.which === 40) {
                                that.$selectableUl.focus();
                                return false;
                            }
                        });

                    that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                        .on('keydown', function (e) {
                            if (e.which == 40) {
                                that.$selectionUl.focus();
                                return false;
                            }
                        });
                },
                afterSelect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，存入集合
                    valueInit.ShopIDList += t + ",";

                    // CVE.ShopVerification();
                },
                afterDeselect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，移出集合

                    if (jQuery.isArray(t)) {
                        $(t).each(function (index, item) {
                            valueInit.ShopIDList = valueInit.ShopIDList.replace(item + ",", "");
                        });
                    }
                    else {
                        valueInit.ShopIDList = valueInit.ShopIDList.replace(t + ",", "");
                    }
                    //CVE.ShopVerification();
                }
            });
        }
    }
    /*初始化业态选择控件*/
    var InitCommercialType = function (JoinCommercialType) {
        valueInit.CommercialTypeIDList = "";
        if (!jQuery.isEmptyObject(valueInit.ShopList)) {
            var html = "";
            var isCheck = false;
            //循环组装数据
            $(valueInit.ShopList.Data2).each(function (index, item) {
                if (jQuery.isEmptyObject(JoinCommercialType)) {
                    html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                } else {
                    $(JoinCommercialType).each(function (index3, item3) {
                        if (item3.ID == item.ID) {
                            isCheck = true;
                        }
                    });
                    //判断当前业态是否需要设置为选中状态
                    if (isCheck) {
                        html += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                        isCheck = false;
                    } else {
                        html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    }
                }
            });
            $("#dll_CommercialType").html(html);
            //初始化商户选择控件
            $('#dll_CommercialType').multiSelect({
                selectableOptgroup: true,
                selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                afterInit: function (ms) {
                    var that = this,
                        $selectableSearch = that.$selectableUl.prev(),
                        $selectionSearch = that.$selectionUl.prev(),
                        selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                        selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                    that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                        .on('keydown', function (e) {
                            if (e.which === 40) {
                                that.$selectableUl.focus();
                                return false;
                            }
                        });

                    that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                        .on('keydown', function (e) {
                            if (e.which == 40) {
                                that.$selectionUl.focus();
                                return false;
                            }
                        });
                },
                afterSelect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得业态ID，存入集合
                    valueInit.CommercialTypeIDList += t + ",";
                },
                afterDeselect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，移出集合
                    if (jQuery.isArray(t)) {
                        $(t).each(function (index, item) {
                            valueInit.CommercialTypeIDList = valueInit.CommercialTypeIDList.replace(item + ",", "");
                        });
                    }
                    else {
                        valueInit.CommercialTypeIDList = valueInit.CommercialTypeIDList.replace(t + ",", "");
                    }
                }
            });
        }
    }

    /*初始化街区选择控件*/
    var InitStreet = function (StreetList) {
        valueInit.StreetIDs = "";
        if (!jQuery.isEmptyObject(valueInit.ShopList)) {
            var html = "";
            var isCheck = false;
            //循环组装数据
            $(valueInit.ShopList.Data3).each(function (index, item) {
                if (jQuery.isEmptyObject(StreetList)) {
                    html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                } else {
                    $(StreetList).each(function (index3, item3) {
                        if (item3.ID == item.ID) {
                            isCheck = true;
                        }
                    });
                    //判断当前业态是否需要设置为选中状态
                    if (isCheck) {
                        html += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                        isCheck = false;
                    } else {
                        html += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    }
                }
            });
            $("#dll_Street").html(html);
            //初始化商户选择控件
            $('#dll_Street').multiSelect({
                selectableOptgroup: true,
                selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                afterInit: function (ms) {
                    var that = this,
                        $selectableSearch = that.$selectableUl.prev(),
                        $selectionSearch = that.$selectionUl.prev(),
                        selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                        selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                    that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                        .on('keydown', function (e) {
                            if (e.which === 40) {
                                that.$selectableUl.focus();
                                return false;
                            }
                        });

                    that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                        .on('keydown', function (e) {
                            if (e.which == 40) {
                                that.$selectionUl.focus();
                                return false;
                            }
                        });
                },
                afterSelect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得业态ID，存入集合
                    valueInit.StreetIDs += t + ",";

                    //CVE.ShopVerification();
                },
                afterDeselect: function (t) {
                    this.qs1.cache();
                    this.qs2.cache();
                    //取得商户ID，移出集合

                    if (jQuery.isArray(t)) {
                        $(t).each(function (index, item) {
                            valueInit.StreetIDs = valueInit.StreetIDs.replace(item + ",", "");
                        });
                    }
                    else {
                        valueInit.StreetIDs = valueInit.StreetIDs.replace(t + ",", "");
                    }
                }
            });
        }
    }

    /*初始化商家选择控件 - 集团版*/
    var InitShopListForGroup = function (JoinShopList) {
        groupIncentiveShopGlobalMasl.busines_mallList = [];
        groupIncentiveGlobalMasl.joinMallList.forEach(function (item, index) {
            item.selectIDs = [];
            if (JoinShopList && JoinShopList.length > 0) {
                JoinShopList.filter(x => x.MallID === item.ID).forEach(function (itemShop, index) {
                    item.selectIDs.push(itemShop.ID);
                });
            }
            groupIncentiveShopGlobalMasl.busines_mallList.push(item);
        });
        groupIncentiveShopGlobalMasl.ruleType = groupIncentiveShopGlobalMasl.ruleTypeShop;
        groupIncentiveShopGlobalMasl.init();
        setSelectShopNum(groupIncentiveShopGlobalMasl.busines_mallList);
    }
    /*初始化业态选择控件 - 集团版*/
    var InitCommercialTypeForGroup = function (JoinCommercialType) {
        groupIncentiveShopGlobalMasl.busines_mallList = [];
        groupIncentiveGlobalMasl.joinMallList.forEach(function (item, index) {
            item.selectIDs = [];
            if (JoinCommercialType && JoinCommercialType.length > 0) {
                JoinCommercialType.filter(x => x.MallID === item.ID).forEach(function (itemYeTai, index) {
                    item.selectIDs.push(itemYeTai.ID);
                });
            }
            groupIncentiveShopGlobalMasl.busines_mallList.push(item);
        });
        groupIncentiveShopGlobalMasl.ruleType = groupIncentiveShopGlobalMasl.ruleTypeYeTai;
        groupIncentiveShopGlobalMasl.init();
        setSelectShopNum(groupIncentiveShopGlobalMasl.busines_mallList);
    }
    /* 设置已选参与商户数量 */
    var setSelectShopNum = function (busines_mallList) {
        var shopNum = 0;
        busines_mallList.forEach(function (item) {
            shopNum += item.selectIDs.length;
        });
        $("#selectedShopCount").text(shopNum);
    };

    /* 修改时规则层级变化 */
    var ruleLevelUpChange = function () {
        var dict = $("#sel_RuleLevel").val();
        switch (dict) {
            case "1":
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "2":
                if (isGroupMode) {
                    InitShopListForGroup(valueInit.ModifyJoinShopList.Data);
                } else {
                    InitShopList(valueInit.ModifyJoinShopList.Data);
                    IsSelShopIDList(valueInit.ModifyJoinShopList.Data);
                }
                $("#divShop_2").show();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "3":
                if (isGroupMode) {
                    InitCommercialTypeForGroup(valueInit.ModifyJoinYeTaiList.data);
                } else {
                    InitCommercialType(valueInit.ModifyJoinYeTaiList.data);
                    IsSelCommercialType(valueInit.ModifyJoinYeTaiList.data);
                }
                $("#divShop_2").hide();
                $("#divCommercialType_3").show();
                $("#divStreet_3").hide();
                break;
            case "4":
                if (isGroupMode) {
                    // 集团层无街区
                } else {
                    InitStreet(valueInit.ModifyJoinStreetList.data)
                    IsSelStreet(valueInit.ModifyJoinStreetList.data)
                }
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").show();
                break;
        }
    };

    /* 已选择商户数据 */
    var IsSelShopIDList = function (modifyJoinShopList) {
        if (!jQuery.isEmptyObject(modifyJoinShopList)) {
            var _shopIdList = "";
            $(modifyJoinShopList).each(function (index3, item3) {
                _shopIdList += item3.ID + ",";
            });
            valueInit.ShopIDList = _shopIdList;
        }
    };
    /* 已选择业态数据 */
    var IsSelCommercialType = function (yeTaiTaiLis) {
        if (!jQuery.isEmptyObject(yeTaiTaiLis)) {
            var _yeTaiIdList = "";
            $(yeTaiTaiLis).each(function (index3, item3) {
                _yeTaiIdList += item3.ID + ",";
            });
            valueInit.CommercialTypeIDList = _yeTaiIdList;
        }
    };

    /* 已选择街区数据 */
    var IsSelStreet = function (streetList) {
        if (!jQuery.isEmptyObject(streetList)) {
            var _streetIdList = "";
            $(streetList).each(function (index3, item3) {
                _streetIdList += item3.ID + ",";
            });
            valueInit.StreetIDs = _streetIdList;
        }
    };

    /* 规则层级变更 */
    var ruleLevelChange = function () {
        var dict = $("#sel_RuleLevel").val();
        switch (dict) {
            case "1":
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "2":
                InitShopList(null);
                $("#divShop_2").show();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").hide();
                break;
            case "3":
                InitCommercialType(null);
                $("#divShop_2").hide();
                $("#divCommercialType_3").show();
                $("#divStreet_3").hide();
                break;
            case "4":
                InitStreet(null)
                $("#divShop_2").hide();
                $("#divCommercialType_3").hide();
                $("#divStreet_3").show();
                break;
        }
    };
    /* 规则层级变更 - 集团版 */
    var ruleLevelChangeForGroup = function () {
        var dict = $("#sel_RuleLevel").val();
        $("#selectedShopCount").text("0");
        switch (dict) {
            case "1":
                $("#selectShopModal").hide();
                $("#selectedRuleType").text("项目");
                break;
            case "2":
                if (!groupIncentiveGlobalMasl.joinMallList || groupIncentiveGlobalMasl.joinMallList.length <= 0) {
                    $("#sel_RuleLevel").val("1");
                    $("#divMsg2").html("请选择参与项目");
                    $('#divShow').modal('show');
                    $("#btn_Save").attr("disabled", false);
                    return false;
                }
                InitShopListForGroup(null);
                $("#selectShopModal").show();
                $("#selectedRuleType").text("商户");
                break;
            case "3":
                if (!groupIncentiveGlobalMasl.joinMallList || groupIncentiveGlobalMasl.joinMallList.length <= 0) {
                    $("#sel_RuleLevel").val("1");
                    $("#divMsg2").html("请选择参与项目");
                    $('#divShow').modal('show');
                    $("#btn_Save").attr("disabled", false);
                    return false;
                }
                InitCommercialTypeForGroup(null);
                $("#selectShopModal").show();
                $("#selectedRuleType").text("业态");
                break;
        }
    }

    /* 图片上传 */
    var handleImage = function () {
        App.uploadifive("BGPictureOneUploadify", "上传", 56, 25, "divBGPhotoUploadDiv", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileType.toLowerCase() != "jpg" && resJSON.fileType.toLowerCase() != "png") {
                        ShowError("图片格式不正确,仅支持jpg与png,请重新上传");
                        return false;
                    } else {
                        var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            if (pw != 750 || ph != 340) {
                                ShowError("请上传750像素*340像素的图片");
                                return false;
                            }
                            var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 640, 1);
                            $("#imgPictureOne").attr("src", src);
                            $("#PictureOne").val(App.img_folder + "/" + resJSON.filePath);
                        });
                    }
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    /* 初始加载数据 */
    var handForm = function () {

        Inputmask("hh:mm").mask($(".inputmask"));
        handleImage();
        OpDPTList();

        /* 参与项目选择变更 */
        $('#mallModal').on('hide.bs.modal', function () {
            var ruleLevel = $("#sel_RuleLevel").val();
            if (ruleLevel === "2" || ruleLevel === "3") {
                var busines_mallList = [];
                groupIncentiveGlobalMasl.joinMallList.forEach(function (item, index) {
                    var selectedBusinesMall = groupIncentiveShopGlobalMasl.busines_mallList.find(x => x.ID == item.ID)
                    if (selectedBusinesMall) {
                        busines_mallList.push(selectedBusinesMall);
                    } else {
                        item.selectIDs = [];
                        busines_mallList.push(item);
                    }
                });

                setSelectShopNum(busines_mallList);
                groupIncentiveShopGlobalMasl.busines_mallList = busines_mallList;

                groupIncentiveShopGlobalMasl.init();
            }
        })
        /* 规则层级变更 */
        $("#sel_RuleLevel").bind("change", function () {
            if (isGroupMode) {
                ruleLevelChangeForGroup();
            } else {
                ruleLevelChange();
            }
        });

        ruleLevelUpChange();

        /* 选择单笔消费变更时 */
        $(".cb_CalculationBaseRule_class").bind("change", function () {
            if ($("#cb_IsSingleConsume").is(":checked") == true) {
                if ($("#cb_IsConsumeNumber").is(":checked")) {
                    $("#cb_IsConsumeNumber").click();
                }
                $("#cb_IsConsumeNumber").attr("disabled", true);
            } else {
                $("#cb_IsConsumeNumber").attr("disabled", false);
            }
        });
        /* 消费笔数 */
        $("#cb_IsConsumeNumber").bind("change", function () {
            if ($("#cb_IsConsumeNumber").is(":checked") == true) {
                $("#ConsumeNumberDiv").show();
                if ($("#cb_ConsumeQuota").is(":checked") == true) {
                    $("#sp_qie").show();
                } else {
                    $("#sp_qie").hide();
                }
            } else {
                $("#ConsumeNumberDiv").hide();
                $("#sp_qie").hide();
            }
        });
        /* 按消费额度sp_qie */
        $("#cb_ConsumeQuota").bind("change", function () {
            if ($("#cb_ConsumeQuota").is(":checked") == true) {
                $("#divIsConsumeMoney").show();
                $("#ConsumeQuotaDiv").show();
                if ($("#cb_IsConsumeNumber").is(":checked") == true) {
                    $("#sp_qie").show();
                }
            } else {
                $("#ConsumeQuotaDiv").hide();
                $("#divIsConsumeMoney").hide();
            }
        });
        /* 计算方式按消费额度 变更时 */
        $(".cb_CalculationRuleClass").bind("change", function () {
            var radio_Rule = $('input[name="cb_CalculationRule"]:checked').val();
            switch (radio_Rule) {
                case "1":
                    $("#sp_ConsumeQuota").html("消费金额大于等于");
                    $("#sp_Amount").show();
                    break;
                case "2":
                    $("#sp_ConsumeQuota").html("消费积分大于等于");
                    $("#sp_Amount").hide();
                    break;
            }
        });

        /* 设置每日参与时段选择变更 */
        $("#ck_IsSetDPTList").bind("change", function () {
            if ($("#ck_IsSetDPTList").is(":checked")) {
                $("#div_PartTime1").show();
                $("#btn_AddTime1").show();
                $("#div_PartTime2").hide();
            } else {
                $("#div_PartTime1").hide();
                $("#div_PartTime2").hide();
                $("#txt_TimeBegin1").val("");
                $("#txt_TimeEnd1").val("");
                $("#txt_TimeBegin2").val("");
                $("#txt_TimeEnd2").val("");
            }
        });
        /* 活动时间 */
        $('#txtEnableTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            $('#txtShowTime').val(getNewDay(picker.startDate.format('YYYY-MM-DD HH:mm:ss'), 1, false) + '~' + getNewDay(picker.endDate.format('YYYY-MM-DD HH:mm:ss'), 1, true));
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 活动展示时间 */
        $('#txtShowTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
        }).on('apply.daterangepicker', function (ev, picker) {
            var enableTime = $('#txtEnableTime').val();
            if (enableTime != "") {
                var enableTimeArr = enableTime.split('~');
                if (enableTimeArr.length == 2) {
                    if (enableTimeArr[0] < picker.startDate.format('YYYY-MM-DD HH:mm:ss') || enableTimeArr[1] > picker.endDate.format('YYYY-MM-DD HH:mm:ss')) {
                        $("#divMsg2").html("活动展示开始时间不能大于活动开始时间并且展示结束时间不能小于活动结束时间");
                        $('#divShow').modal('show');
                    } else {
                        $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                    }
                } else {
                    $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
                }
            } else {
                $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            }
        });

        /* 活动说明初始化 */
        $('#txt_Explain').xheditor({
            tools: 'skin1',
            width: 800,
            loadCSS: Menu.$SiteDomain_Res +"libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!" + Menu.$SiteDomain_Res +"libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });

        /* 扣减积分值选择变更 */
        $("#sel_IsSubtractScore").bind("change", function () {
            $("#txt_SubtractScore").val("");
            if ($("#cb_IsPwdForVerify").is(":checked") == true) {
                $("#isSubtractScoreDiv").show();
            } else {
                $("#isSubtractScoreDiv").hide();
            }
        });
        /* 支持额外参与机会值选择变更 */
        $("#sel_IsExtraChance").bind("change", function () {
            if ($("#cb_IsExtraChance").is(":checked") == true) {
                $("#div_ExtraChanceExplain").show();
            } else {
                $("#div_ExtraChanceExplain").hide();
            }
        });
        /* 参与限制 */
        $("#sel_JoinCountLimit").bind("change", function () {
            var sel_Value = $("#sel_JoinCountLimit").val();
            //2每日 3活动期间
            switch (sel_Value) {
                case "2":
                    $("#txt_JoinLimitCount").val(1);
                    $("#sp_JoinLimitCount").html("活动期间，每人每天至多参与");
                    $("#sel_JoinCountLimit_Div").show();
                    break;
                case "3":
                    $("#txt_JoinLimitCount").val(1);
                    $("#sp_JoinLimitCount").html("活动期间，每人总共至多参与");
                    $("#sel_JoinCountLimit_Div").show();
                    break;
                default:
                    $("#txt_JoinLimitCount").val(0);
                    $("#sel_JoinCountLimit_Div").hide();
                    break;
            }
        });
        /* 每次领取数量 */
        $(document).delegate("#sel_ReceiveLimitType", "change", function () {
            var sel_Value = $("#sel_ReceiveLimitType").val();
            if (sel_Value != "2") {
                //当设置了满赠要求的最小值时，每次领取数量只能设置“每人每次只可领一份”
                if ($("#txt_ConsumeMoneyMax").val() > 0 || $("txt_ConsumeNumberMax").val() > 0) {
                    $("#sel_ReceiveLimitType").val(2);
                    $("#divMsg2").html("您在“满赠要求”设置了小于等于规则，“每次领取数量”只支持选择“每人每次只可领一份”");
                    $('#divShow').modal('show');
                    $("#btn_Save").attr("disabled", false);
                    return false;
                }
            }
            switch (sel_Value) {
                case "1":
                case "2":
                    $("#sel_ReceiveLimit_Div").hide();
                    break;
                case "3":
                    $("#sel_ReceiveLimit_Div").show();
                    break;
            }
        });
        /* 是否赠送积分 */
        $("#ck_IsSendScore").bind("change", function () {
            if ($("#ck_IsSendScore").is(":checked")) {
                $("#txt_SendScore").val("");
                $("#IsSendScore_Div").show();
            } else {
                $("#txt_SendScore").val("");
                $("#IsSendScore_Div").hide();
            }
        });
        /* 是否赠送抽奖机会 */
        $("#ck_IsSendLottery").bind("change", function () {
            if ($("#ck_IsSendLottery").is(":checked")) {
                $("#tbody_LotteryList").html("");
                $("#div_IsSendLottery").show();
                $("#divIsSendLottery").show();
            } else {
                $("#div_IsSendLottery").hide();
                $("#divIsSendLottery").hide();
                $("#tbody_LotteryList").html("");
            }
        });
        /* 打开抽奖选择页面 */
        $("#btn_Lottery").click(function () {
            ShowSelectLotteryV2Modal();
        });
        /* 是否赠送券 */
        $("#ck_IsSendCoupon").bind("change", function () {
            if ($("#ck_IsSendCoupon").is(":checked")) {
                $("#tbody_CouponList").html("");
                $("#div_ck_IsSendCoupon").show();
                $("#divck_IsSendCoupon").show();
            } else {
                $("#div_ck_IsSendCoupon").hide();
                $("#divck_IsSendCoupon").hide();
                $("#tbody_CouponList").html("");
            }
        });
        /* 打开券选择页面 */
        $("#btn_Coupon").click(function () {
            var joinCount = $("#txt_JoinCount").val();
            if (joinCount == "" || joinCount == "0") {
                $("#divMsg2").html("请先输入参与名额！");
                $('#divShow').modal('show');
            } else {
                ShowSelectCouponModal();
            }
        });
        /* 新增规则内容 */
        $("#btnAddRuleContent").click(function () {
            if (BasicRequired()) {
                if (Number($("#hidRuleCount").val() > 19)) {
                    $("#divMsg2").html("最多增加20个高级规则");
                    $('#divShow').modal('show');
                } else {
                    Edit.clearSeniorRule();
                    $("#seniorModelDiv").modal('show');
                }
            }
        });

        //参与次数输入限制
        PositiveJoinLimitCount();
    };

    /* 参与次数输入限制 */
    var PositiveJoinLimitCount = function () {
        $(document).delegate("#txt_JoinLimitCount", "keyup blur", function () {
            var value = $(this).val();

            var reg = /^[1-9]\d*$/;
            //开启额外参与，则支持设置0，否则至少为1
            if ($("#cb_IsExtraChance").is(":checked")) {
                reg = /^[0-9]\d*$/;
            }
            if (!reg.test(value)) {
                $(this).val("");
            }
        });
    };

    return {
        init: function () {
            handForm();
            initLottery();
            valueInit.PositiveInteger = PositiveInteger;
            valueInit.Positive = Positive;
            // valueInit.ShopList = ShopList;
            // valueInit.ModifyJoinShopList = ModifyJoinShopList;
            // valueInit.ModifyJoinYeTaiList = ModifyJoinYeTaiList;
        },
        ShopList: ShopList,
        ruleLevelUpChange: ruleLevelUpChange,
        ModifyJoinShopList: ModifyJoinShopList,
        ModifyJoinYeTaiList: ModifyJoinYeTaiList,
        ModifyJoinStreetList: ModifyJoinStreetList,
        BasicRequired: BasicRequired
    }
}();