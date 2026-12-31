var Edit = function () {
    var form = $('#formLJ');
    var errMsg = "";
    var dptEditTemp = null;

    // 区分中英文，中文占2，英文占1
    var getLength = function (str) {
        if (str == null) return 0
        if (typeof str != "string") {
            str += ""
        }
        return str.replace(/[^\x00-\xff]/g, "01").length;
    }

    //保存前验证
    var verify = function () {
        var formData = form.serializeObject();
        errMsg = "";
        var flag = true;
        // 有效期类型
        var DateValidityType = $('[name="DateValidityType"]:checked').val()
        if (DateValidityType == 2 && $("#TimeRange").val() == "") {
            errMsg = "有效期类型为定期优惠时必须填写活动时间段";
            return false;
        } else if (DateValidityType == 3) {
            var ConvertTimeType = $('#ConvertTimeType').val()
            if (ConvertTimeType == "0") {
                errMsg = "有效期类型为周期优惠时必须选择周期规则";
                return false;
            } else if (ConvertTimeType == "3") {
                var Days = formData.Days == null ? [] : formData.Days.split(",");
                if (Days.length == 0) {
                    errMsg = "有效期类型为周期优惠的周期规则必须选择星期配置";
                    return false;
                }
            }
        }
        
        formData.IsSendByOther = formData.IsSendByOther == "on";
        formData.IsLimitByCard = formData.IsLimitByCard == "on";
        // 是否按会员等级
        if (formData.IsLimitByCard) {
            var $items = $('[data-group="card_member"]'), Ilength = $items.length;
            for (var i = 0; i < Ilength; i = i + 2) {
                //debugger
                var $this = $items.eq(i), $next = $this.next(), id = $this.attr('data-id'),
                    name = $this.attr('data-tit'), pre = '_' + id;
                var IsOpen = formData["IsOpen-" + id] == 'on'
                if (IsOpen) {
                    errMsg = name;
                    var LimitTypeNum = 0;
                    var type = $('[data-name="card"] [name="LimitType' + pre + '"]:checked').val()
                    if (type == 0) {
                        var LimitTypeAmount = $('[data-name="card"] [name="LimitTypeAmount' + pre + '"]').val()
                        if (LimitTypeAmount == null || LimitTypeAmount == '' || LimitTypeAmount == 0) {
                            errMsg += "等级权益配置金额有误";
                            return false;
                        }
                        LimitTypeNum = LimitTypeAmount
                    } else if (type == 1) {
                        var LimitTypeTime = $('[data-name="card"] [name="LimitTypeTime' + pre + '"]').val()
                        if (LimitTypeTime == null || LimitTypeTime == '' || LimitTypeTime == 0) {
                            errMsg += "等级权益配置时长有误";
                            return false;
                        }
                        LimitTypeNum = LimitTypeTime
                    }
                    var CycleType = $('[data-name="card"] [name="CycleType' + pre + '"]').val()
                    var CycleNumber = $('[data-name="card"] [name="CycleNumber' + pre + '"]').val()
                    if (CycleType == 0 || CycleNumber == 0) {
                        errMsg += "等级权益配置权益获得周期有误";
                        return false;
                    }
                    var MaxNumber = $('[data-name="card"] [name="MaxNumber' + pre + '"]').val()
                    if (MaxNumber == 0) {
                        errMsg += "等级权益配置权益权益使用限制有误";
                        return false;
                    }
                    var Desc = $('[data-name="card"] [name="Desc' + pre + '"]').val()
                    if (Desc == null || Desc == '') {
                        errMsg += "等级权益配置优惠项展示文案必填";
                        return false;
                    }
                }
            }
        } else {
            //debugger
            var type = $('[data-name="global"] [name="LimitType"]:checked').val()
            if (type == 0) {
                var LimitTypeAmount = $('[data-name="global"] [name="LimitTypeAmount"]').val()
                if (LimitTypeAmount == null || LimitTypeAmount == '' || LimitTypeAmount == 0) {
                    errMsg = "全会员等级权益配置金额有误";
                    return false;
                }
            } else if (type == 1) {
                var LimitTypeTime = $('[data-name="global"] [name="LimitTypeTime"]').val()
                if (LimitTypeTime == null || LimitTypeTime == '' || LimitTypeTime == 0) {
                    errMsg = "全会员等级权益配置时长有误";
                    return false;
                }
            }
            var CycleType = $('[data-name="global"] [name="CycleType"]').val()
            var CycleNumber = $('[data-name="global"] [name="CycleNumber"]').val()
            if (CycleType == 0 || CycleNumber == 0) {
                errMsg = "全会员等级权益配置权益获得周期有误";
                return false;
            }
            var MaxNumber = $('[data-name="global"] [name="MaxNumber"]').val()
            if (MaxNumber == 0) {
                errMsg = "全会员等级权益配置权益权益使用限制有误";
                return false;
            }
            var Desc = $('[data-name="global"] [name="Desc"]').val()
            if (Desc == null || Desc == '') {
                errMsg = "全会员等级权益配置优惠项展示文案必填";
                return false;
            }
        }
        
        return true;
    }

    var handleEvents = function () {
        $(document).on('blur', '[data-name="global"] [name="LimitTypeAmount"],[data-name="global"] [name="LimitTypeTime"]', function () {
            var $this = $(this), value = $this.val()
            if (value == '' || value == null || value == 0) {
                return
            }
            changeDesc()
        })

        $(document).on('change', '[data-name="global"] [name="CycleType"],[data-name="global"] [name="CycleNumber"],[data-name="global"] [name="MaxNumber"]', function () {
            var $this = $(this), value = $this.val()
            if (value == '' || value == null || value == 0) {
                return
            }
            changeDesc()
        })

        $(document).on('blur', '[data-name="card"] [data-name="LimitTypeAmount"],[data-name="card"] [data-name="LimitTypeTime"]', function () {
            var $thisT = $(this), thisID_value = $thisT.attr('id'),
                $parent = $thisT.closest('[data-name="card"]'), id = $parent.attr("data-id"), value = $('[data-gname="card_' + id + '"] [name="' + thisID_value + '"]').val()
            console.log(thisID_value, id, value)
            if (value == '' || value == null || value == 0) {
                return
            }
            changeDescCard($thisT)
        })

        $(document).on('change', '[data-name="card"] [data-name="CycleType"],[data-name="card"] [data-name="CycleNumber"],[data-name="card"] [data-name="MaxNumber"]', function () {
            var $this = $(this), value = $this.val()
            if (value == '' || value == null || value == 0) {
                return
            }
            changeDescCard($this)
        })
    }

    var changeDesc = function () {
        var type = $('[data-name="global"] [name="LimitType"]:checked').val()
        var LimitTypeNum = 0
        if (type == 0) {
            var LimitTypeAmount = $('[data-name="global"] [name="LimitTypeAmount"]').val()
            if (LimitTypeAmount == null || LimitTypeAmount == '' || LimitTypeAmount == 0) {
                return false;
            }
            LimitTypeNum = LimitTypeAmount
        } else if (type == 1) {
            var LimitTypeTime = $('[data-name="global"] [name="LimitTypeTime"]').val()
            if (LimitTypeTime == null || LimitTypeTime == '' || LimitTypeTime == 0) {
                return false;
            }
            LimitTypeNum = LimitTypeTime
        }
        var CycleType = $('[data-name="global"] [name="CycleType"]').val()
        var CycleNumber = $('[data-name="global"] [name="CycleNumber"]').val()
        if (CycleType == 0 || CycleNumber == 0) {
            return false;
        }
        var MaxNumber = $('[data-name="global"] [name="MaxNumber"]').val()
        if (MaxNumber == 0) {
            return false;
        }
        var Desc = '会员享受' + LimitTypeNum + (type == 0 ? '元' : '分钟') + '停车优惠';
        var DescLimit = ''
        if (CycleType == 1 && CycleNumber == MaxNumber) {
            DescLimit = '（每日可享' + CycleNumber + '次）';
        } else {
            DescLimit = '（' + getCycleName(CycleType) + '可享' + CycleNumber + '次，每日限使用' + MaxNumber + '次）';
        }
        $('[data-name="global"] [name="Desc"]').val(Desc + DescLimit)
    }

    var changeDescCard = function ($obj) {
        var $this = $obj
        var name = $this.attr("name").split('_');
        var prefix = '_' + (name.length > 1 ? name[1] : name[0]);
        var type = $('[data-name="card"] [name="LimitType' + prefix + '"]:checked').val()
        var LimitTypeNum = 0
        if (type == 0) {
            var LimitTypeAmount = $('[data-name="card"] [name="LimitTypeAmount' + prefix + '"]').val()
            if (LimitTypeAmount == null || LimitTypeAmount == '' || LimitTypeAmount == 0) {
                return false;
            }
            LimitTypeNum = LimitTypeAmount
        } else if (type == 1) {
            var LimitTypeTime = $('[data-name="card"] [name="LimitTypeTime' + prefix + '"]').val()
            if (LimitTypeTime == null || LimitTypeTime == '' || LimitTypeTime == 0) {
                return false;
            }
            LimitTypeNum = LimitTypeTime
        }
        var CycleType = $('[data-name="card"] [name="CycleType' + prefix + '"]').val()
        var CycleNumber = $('[data-name="card"] [name="CycleNumber' + prefix + '"]').val()
        if (CycleType == 0 || CycleNumber == 0) {
            return false;
        }
        var MaxNumber = $('[data-name="card"] [name="MaxNumber' + prefix + '"]').val()
        if (MaxNumber == 0) {
            return false;
        }
        var preName = $this.closest('[data-group="card_member"]').attr("data-tit");
        var Desc = preName + '会员享受' + LimitTypeNum + (type == 0 ? '元' : '分钟') + '停车优惠';
        var DescLimit = ''
        if (CycleType == 1 && CycleNumber == MaxNumber) {
            DescLimit = '（每日可享' + CycleNumber + '次）';
        } else {
            DescLimit = '（' + getCycleName(CycleType) + '可享' + CycleNumber + '次，每日限使用' + MaxNumber + '次）';
        }
        $('[data-name="card"] [name="Desc' + prefix + '"]').val(Desc + DescLimit)
    }

    var getCycleName = function (type) {
        var cycleName = ''
        switch (type) {
            case '1':
                cycleName = '每日'
                break;
            case '2':
                cycleName = '每周'
                break;
            case '3':
                cycleName = '每月'
                break;
        }
        return cycleName
    }

    //初始化数据
    var handleEdit = function () {
        $(document).ready(function () {

            $('input[type=radio][name=DateValidityType]').change(function () {
                if (this.value == '1') {
                    $('[data-group="Fixed"]').hide();
                    $('[data-group="Regular"]').hide();
                    $('[data-group="week"]').hide();
                } else if (this.value == '2') {
                    $('[data-group="Fixed"]').show();
                    $('[data-group="Regular"]').hide();
                    $('[data-group="week"]').hide();
                } else if (this.value == '3') {
                    $('[data-group="Fixed"]').hide();
                    $('[data-group="Regular"]').show();
                    if ($("#ConvertTimeType").val() != 3) {
                        $('[data-group="week"]').hide();
                    } else {
                        $('[data-group="week"]').show();
                    }
                }
            });
            $("#ConvertTimeType").change(function () {
                if ($(this).val() != "3") {
                    $('[data-group="week"]').hide();
                } else {
                    $('[data-group="week"]').show();
                }
            });
            $("#IsLimitByCard-switch").on("switch-change", function (e, data) {
                if (data.value) {
                    $('[data-name="card"]').show();
                    $('[data-name="global"]').hide();
                } else {
                    $('[data-name="card"]').hide();
                    $('[data-name="global"]').show();
                }
            });

            handleEvents();

            $(document).on('change', '#cb_DailyPartTime', function () {
                // 判断勾选状态
                if ($(this).is(':checked')) {
                    $("#btn_AddDPTTime").removeClass("display_none");
                    $("#div_DPTList").removeClass("display_none");
                } else {
                    $("#btn_AddDPTTime").addClass("display_none");
                    $("#div_DPTList").addClass("display_none");
                }
            });

            //新增每日可用时段 按钮点击事件
            $(document).on("click", "#btn_AddDPTTime", function () {
                addDPT(null);
            });

            //每日可用时段模板
            dptEditTemp = doT.template($("#dptEditTemp").html());


            //删除每日可用时段 按钮点击事件
            $(document).on("click", "button[name='btn_DeleteDPT']",function () {
                deleteDPT(this);
            });


        });
        //保存数据
        $('#btnSave').click(function () {
            if (!verify()) {
                if (errMsg != "") {
                    App.showTips(errMsg);
                }
                return;
            }
            saveData();
        });
        //  金额
        $(document).on("blur", ".form-control-input2", function () {
            limitInput(this)
        });
        // 时长
        $(document).on("blur", ".form-control-input1", function () {
            limitInputInt(this)
        });

    }


    //删除时段
    var deleteDPT = function (ele) {
        $(ele).parent().parent().parent().parent().parent().remove();

        var dptDivList = getDPTDivList();

        //当可用时段全部删除时，去掉“设置每日可用时段”的勾选
        if (dptDivList.length == 0) {
            $("#cb_DailyPartTime").trigger('click');
        }
    }


    var ShowErrMess = function (msg) {
        App.showTips(msg);
    }

    //获取所有 每日可用时段的 DIV集合
    var getDPTDivList = function () {
        return $("#div_DPTList").children("div");
    }


    //验证每日可用时段的输入
    var verificationDailyPartTime = function () {
        var checked = $("#cb_DailyPartTime").is(":checked");
        if (!checked) {
            return false;
        }

        var dptDivList = getDPTDivList();

        if (dptDivList.length == 0) {
            ShowErrMess('【可用时段】请至少选择一天', true);
            return true;
        }

        //开始时间集合
        var timeBeginDateList = [];
        //结束时间集合
        var timeEndDateList = [];
        for (var i = 0; i < dptDivList.length; i++) {
            var timeBeginString = $(dptDivList[i]).find("input[name='txt_TimeBegin']").val();
            var timeEndString = $(dptDivList[i]).find("input[name='txt_TimeEnd']").val();

            var indexDesc = "第" + (i + 1) + "行"

            if (timeBeginString == null || timeBeginString == "") {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】的[开始时间]不能为空', true);
                return true;
            }
            if (timeEndString == null || timeEndString == "") {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】的[结束时间]不能为空', true);
                return true;
            }

            if (!verifyInputMaskHMS(timeBeginString)) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]格式有误', true);
                return true;
            }

            if (!verifyInputMaskHMS(timeEndString)) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，[结束时间]格式有误', true);
                return true;
            }

            var timeBeginDate = new Date("2019-10-28 " + timeBeginString);
            timeBeginDateList.push(timeBeginDate);
            var timeEndDate = new Date("2019-10-28 " + timeEndString);
            timeEndDateList.push(timeEndDate);

            var date = timeEndDate - timeBeginDate;
            if (date < 0) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]不能大于[结束时间]', true);
                return true;
            }

            if (date == 0) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，[起始时间]不能等于[结束时间]', true);
                return true;
            }

            if (date < 1800000) {
                ShowErrMess('【每日可用时段（' + indexDesc + '）】输入错误，开始和结束时间的间隔不能小于30分钟', true);
                return true;
            }
        }

        //多个时段输入重复的判断
        timeBeginDateList = timeBeginDateList.sort();
        timeEndDateList = timeEndDateList.sort();
        for (var i = 1; i < timeBeginDateList.length; i++) {
            if (timeBeginDateList[i] <= timeEndDateList[i - 1]) {
                ShowErrMess('【每日可用时段（第' + i + '行）】输入错误，两个时段不能重叠', true);
                return true;
            }
        }
    }


    //新增时段
    function addDPT(dptObj) {
        //新增一行时段供用户填写
        var dptEditTempHtml = dptEditTemp(dptObj);
        $("#div_DPTList").append(dptEditTempHtml);
        $("#div_DPTList").children("div:last").find("input").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
    }

    //获取 时分秒 的输入
    var inputmaskHMS = function (inputID) {
        return $(inputID).val().replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0').trim();
    }
    //时分秒 文本框输入校验
    var verifyInputMaskHMS = function (str) {
        if (str.indexOf("h") >= 0 || str.indexOf("m") >= 0 || str.indexOf("s") >= 0) {
            return false;
        }
        return true;
    }
    //获取指定周的每日可用时段对象集合
    var getDPTListByWeek = function(week) {
        //如果不设置每日时段，则没必须要做每日时段的提取
        if (!($("#cb_DailyPartTime").is(":checked"))) {
            return;
        }

        var timeBeginString = [];
        var timeEndString = [];
        $("#div_DPTList input[name='txt_TimeBegin']").each(function (index, item) {
            timeBeginString.push($(item).val());
        });
        $("#div_DPTList input[name='txt_TimeEnd']").each(function (index, item) {
            timeEndString.push($(item).val());
        });

        var weekDPTList = [];
        for (var i = 0; i < timeBeginString.length; i++) {
            var dailyPartTime = {
                Week: week,
                TimeBegin: timeBeginString[i],
                TimeEnd: timeEndString[i]
            };
            weekDPTList.push(dailyPartTime);
        }

        return weekDPTList;
    }

    var initConfig = function () {

        $('input[type=radio][name=DateValidityType]').change(function () {
            if (this.value == '1') {
                $('[data-group="Fixed"]').hide();
                $('[data-group="Regular"]').hide();
                $('[data-group="week"]').hide();
            } else if (this.value == '2') {
                $('[data-group="Fixed"]').show();
                $('[data-group="Regular"]').hide();
                $('[data-group="week"]').hide();
            } else if (this.value == '3') {
                $('[data-group="Fixed"]').hide();
                $('[data-group="Regular"]').show();
                if ($("#ConvertTimeType").val() != 3) {
                    $('[data-group="week"]').hide();
                } else {
                    $('[data-group="week"]').show();
                }
            }
        });
        $("#ConvertTimeType").change(function () {
            if ($(this).val() != "3") {
                $('[data-group="week"]').hide();
            } else {
                $('[data-group="week"]').show();
            }
        });
        $('#BonusLimitType-switch')['bootstrapSwitch']();
        $("#BonusLimitType-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#BonusLimitTypeList").show();
            } else {
                $("#BonusLimitTypeList").hide();
            }
        });
        $('#IsLimitByCard-switch')['bootstrapSwitch']();
        $("#IsLimitByCard-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#memberCardBonusConfigDiv").show();
                $("#BonusConfigDiv").hide();
            } else {
                $("#memberCardBonusConfigDiv").hide();
                $("#BonusConfigDiv").show();
            }
        });
        $(".cardTitle a").click(function (e) {
            var bonusDeduceUnit = $('[name="BonusDeduceUnit"]:checked').val();
            if (bonusDeduceUnit == 0) {
                $(".priceBuild").show();
                $(".minuteBuild").hide();
            }
            else {
                $(".priceBuild").hide();
                $(".minuteBuild").show();
            }
            $("#ScoreInput").val("");
            $("#PriceInput").val("");
            $("#MinuteInput").val("");
            $("#LimitPriceInput").val("");
            $("#LimitMinuteInput").val("");
            $("#myModalLabel span").text($(this).parent().attr("data-cardTitle"));
            $("#myModalLabel span").attr("data-index", $(this).parent().index() + 1);
            var cardConfig = $(this).parent().attr("data-cardConfig");
            $("#BonusConfigList").html('');
            if (cardConfig != null && cardConfig != "") {
                var list = JSON.parse(cardConfig);
                if (list.length > 0) {
                    list.forEach(function(n) {
                        if (n.type == bonusDeduceUnit) {
                            buildBonusConfig(n);
                        }
                    });
                }
                else {
                    buildBonusConfig({ price: "", score: "",minute:"",type: bonusDeduceUnit});
                }
            }
            $('#bonusRulesModal').modal();
        });
        dateTime();
    }
    //保存数据
    var saveData = function (optType) {
        var formData = form.serializeObject();
        var pageContent = $('.form');
        App.blockUI(pageContent, false);

        var postData = {
            ID: formData.ID,
            MallID: formData.MallID,
            ParkID: formData.ParkID,
            Status: 1,
            IsIntellegent: formData.IsIntellegent == "on"
        }

        // 有效期类型
        var DateValidityType = $('[name="DateValidityType"]:checked').val()
        postData["DateValidityType"] = DateValidityType
        if (DateValidityType == 1) {
            postData["StartTime"] = ""
            postData["EndTime"] = ""
            postData["ConvertTimeType"] = "0"
            postData["Days"] = []
        } else if (DateValidityType == 2) {
            postData["StartTime"] = $("#TimeRange").val().split('~')[0]
            postData["EndTime"] = $("#TimeRange").val().split('~')[1]
            postData["ConvertTimeType"] = "0"
            postData["Days"] = []
        } else if (DateValidityType == 3) {
            var ConvertTimeType = $('#ConvertTimeType').val()
            postData["StartTime"] = ""
            postData["EndTime"] = ""
            postData["ConvertTimeType"] = ConvertTimeType
            var Days = formData.Days == null ? [] : formData.Days.split(",");
            postData["Days"] = ConvertTimeType == 3 ? Days : []

            //
            var DPTList = []
            var isWeekPart = false;
            if (ConvertTimeType == 3) {

                if (verificationDailyPartTime()) {
                    App.unblockUI(pageContent);
                    return true;
                }
                isWeekPart = $("input[name='DailyPartTime']:checked").length > 0
                $($("input[name='Days']:checked")).each(function (index, item) {
                    var week = $(this).val();

                    var weekDPTList = getDPTListByWeek(week);
                    if (weekDPTList != null && weekDPTList.length > 0) {
                        for (var i = 0; i < weekDPTList.length; i++) {
                            DPTList.push(weekDPTList[i]);
                        }
                    }
                });
            }
            console.log("DPTList", DPTList, isWeekPart)
            postData["IsWeekPart"] = isWeekPart;
            postData["DPTList"] = DPTList;
        }

        postData["IsSendByOther"] = formData.IsSendByOther == "on";
        postData["IsLimitByCard"] = formData.IsLimitByCard == "on";

        // 卡配置信息
        // 是否按会员等级
        if (postData.IsLimitByCard) {
            var $items = $('[data-group="card_member"]'), Ilength = $items.length;
            var cardList = []
            for (var i = 0; i < Ilength; i = i + 2) {
                //debugger
                var $this = $items.eq(i), $next = $this.next(), id = $this.attr('data-id'),
                    name = $this.attr('data-tit'), pre = '_' + id;
                var IsOpen = formData["IsOpen-" + id] == 'on'
                if (IsOpen) {
                    var LimitTypeNum = 0;
                    var type = $('[data-name="card"] [name="LimitType' + pre + '"]:checked').val()
                    if (type == 0) {
                        var LimitTypeAmount = $('[data-name="card"] [name="LimitTypeAmount' + pre + '"]').val()
                        if (LimitTypeAmount == null || LimitTypeAmount == '' || LimitTypeAmount == 0) {
                            errMsg += "等级权益配置金额有误";
                            return false;
                        }
                        LimitTypeNum = accMul(LimitTypeAmount, 100)
                    } else if (type == 1) {
                        var LimitTypeTime = $('[data-name="card"] [name="LimitTypeTime' + pre + '"]').val()
                        if (LimitTypeTime == null || LimitTypeTime == '' || LimitTypeTime == 0) {
                            errMsg += "等级权益配置时长有误";
                            return false;
                        }
                        LimitTypeNum = LimitTypeTime
                    }
                    var CycleType = $('[data-name="card"] [name="CycleType' + pre + '"]').val()
                    var CycleNumber = $('[data-name="card"] [name="CycleNumber' + pre + '"]').val()
                    if (CycleType == 0 || CycleNumber == 0) {
                        errMsg += "等级权益配置权益获得周期有误";
                        return false;
                    }
                    var MaxNumber = $('[data-name="card"] [name="MaxNumber' + pre + '"]').val()
                    if (MaxNumber == 0) {
                        errMsg += "等级权益配置权益权益使用限制有误";
                        return false;
                    }
                    var Desc = $('[data-name="card"] [name="Desc' + pre + '"]').val()
                    if (Desc == null || Desc == '') {
                        errMsg += "等级权益配置优惠项展示文案必填";
                        return false;
                    }
                    cardList.push({
                        CardGradeID: id,
                        CardGradeTitle: name,
                        IsOpen: IsOpen,
                        LimitType: type,
                        LimitNumber: LimitTypeNum,
                        CycleType: CycleType,
                        CycleNumber: CycleNumber,
                        MaxNumber: MaxNumber,
                        Desc: Desc
                    })
                } else {
                    cardList.push({
                        CardGradeID: id,
                        CardGradeTitle: name,
                        IsOpen: IsOpen
                    })
                }
            }
            postData["MemberProConfigs"] = cardList
        } else {
            //debugger
            var cardList = []
            var type = $('[data-name="global"] [name="LimitType"]:checked').val()
            var LimitTypeNum = 0;
            if (type == 0) {
                var LimitTypeAmount = $('[data-name="global"] [name="LimitTypeAmount"]').val()
                if (LimitTypeAmount == null || LimitTypeAmount == '' || LimitTypeAmount == 0) {
                    errMsg = "全会员等级权益配置金额有误";
                    return false;
                }
                LimitTypeNum = accMul(LimitTypeAmount, 100)
            } else if (type == 1) {
                var LimitTypeTime = $('[data-name="global"] [name="LimitTypeTime"]').val()
                if (LimitTypeTime == null || LimitTypeTime == '' || LimitTypeTime == 0) {
                    errMsg = "全会员等级权益配置时长有误";
                    return false;
                }
                LimitTypeNum = LimitTypeTime
            }
            var CycleType = $('[data-name="global"] [name="CycleType"]').val()
            var CycleNumber = $('[data-name="global"] [name="CycleNumber"]').val()
            if (CycleType == 0 || CycleNumber == 0) {
                errMsg = "全会员等级权益配置权益获得周期有误";
                return false;
            }
            var MaxNumber = $('[data-name="global"] [name="MaxNumber"]').val()
            if (MaxNumber == 0) {
                errMsg = "全会员等级权益配置权益权益使用限制有误";
                return false;
            }
            var Desc = $('[data-name="global"] [name="Desc"]').val()
            if (Desc == null || Desc == '') {
                errMsg = "全会员等级权益配置优惠项展示文案必填";
                return false;
            }
            cardList.push({
                CardGradeID: -1, // -1 作为id固定
                CardGradeTitle: "全会员",
                IsOpen: true,
                LimitType: type,
                LimitNumber: LimitTypeNum,
                CycleType: CycleType,
                CycleNumber: CycleNumber,
                MaxNumber: MaxNumber,
                Desc: Desc
            })
            postData["MemberProConfigs"] = cardList
        }
        
        var postDataT = {
            formData: JSON.stringify(postData)
        };

        //App.unblockUI(pageContent);
        //return true;

        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/SaveTimeMemberProRights"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "" && res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        location.reload();
                    });
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
    }
    var getEditSaveData = function (bonusProConfigs, formData) {
        //积分抵扣单位0金额，1时长
        var type = $('[name="BonusDeduceUnit"]:checked').val();
        var bonusProConfig = {
            DiscountName: formData.DiscountName,
            OrderIndex: formData.OrderIndex,
            ConfigID: formData.ConfigID,
            BonusDeduceUnit: type
        };
        //有效期类型
        var DateValidityType = $('[name="DateValidityType"]:checked').val()
        bonusProConfig["DateValidityType"] = DateValidityType
        if (DateValidityType == 1) {
            bonusProConfig["StartTime"] = ""
            bonusProConfig["EndTime"] = ""
            bonusProConfig["ConvertTimeType"] = "0"
            bonusProConfig["Days"] = []
        } else if (DateValidityType == 2) {
            bonusProConfig["StartTime"] = $("#TimeRange").val().split('~')[0]
            bonusProConfig["EndTime"] = $("#TimeRange").val().split('~')[1]
            bonusProConfig["ConvertTimeType"] = "0"
            bonusProConfig["Days"] = []
        } else if (DateValidityType == 3) {
            var ConvertTimeType = $('#ConvertTimeType').val()
            bonusProConfig["StartTime"] = ""
            bonusProConfig["EndTime"] = ""
            bonusProConfig["ConvertTimeType"] = ConvertTimeType
            var Days = formData.Days == null ? [] : formData.Days.split(",");
            bonusProConfig["Days"] = ConvertTimeType == 3 ? Days : []
        }
        var LimitType = $('[name="LimitType"]:checked').val()
        if (LimitType == 0) {
            bonusProConfig["DailyPersonLimit"] = 0
            bonusProConfig["PeriodLimit"] = 0
        } else if (LimitType == 1) {
            bonusProConfig["DailyPersonLimit"] = formData.DailyPersonLimit
            bonusProConfig["PeriodLimit"] = 0
        } else if (LimitType == 2) {
            bonusProConfig["DailyPersonLimit"] = 0
            bonusProConfig["PeriodLimit"] = formData.PeriodLimit
        }
        bonusProConfig["LimitType"] = LimitType
        if (DateValidityType != 2 && LimitType == 2) {
            bonusProConfig["LimitType"] = 0
            bonusProConfig["PeriodLimit"] = 0
        }
        //积分使用限制
        if (formData.BonusLimitType == "on") {
            bonusProConfig.BonusLimitType = 1;
            if ($('[name="MaxNumberCheckBox"]').prop("checked")) {
                bonusProConfig.MaxNumber = $('[name="MaxNumber"]').val();
            }
            if ($('[name="MaxBonbusCheckBox"]').prop("checked")) {
                bonusProConfig.MaxBonbus = $('[name="MaxBonbus"]').val();
            }
        }
        bonusProConfig.CardScoreSetList = [];
        //按会员卡等级配置
        if (formData.IsLimitByCard == "on") {
            bonusProConfig.IsLimitByCard = true;
            $("#memberCardBonusConfigDiv .cardTitle").each(function () {
                var id = $(this).attr("data-cardID");
                var title = $(this).attr("data-cardTitle");
                var configs = JSON.parse($(this).attr("data-cardConfig"));
                configs.forEach(function(m) {
                    if (m.type == type) {
                        bonusProConfig.CardScoreSetList.push({
                            CardGradeID: id,
                            CardGradeTitle: title,
                            IndexValue: m.index,
                            Minute:type==1? m.minute:0,
                            Score: m.score,
                            Price:type==0?accMul(m.price, 100):0
                        });
                    }
                });
            });
        }
        else {
            bonusProConfig.IsLimitByCard = false;
            var configs1 = JSON.parse($("#BonusConfigDiv .cardTitle").attr("data-cardConfig"));
            configs1.forEach(function(m) {
                if (m.type == type) {
                    bonusProConfig.CardScoreSetList.push({
                        IndexValue: m.index,
                        Score: m.score,
                        Minute: type == 1 ? m.minute : 0,
                        Price: type == 0 ? accMul(m.price, 100) : 0
                    });
                }
            });
        }
        if (bonusProConfigs.length > 0) {
            var index = bonusProConfigs.findIndex(function(n) { return n.OrderIndex == bonusProConfig.OrderIndex });
            if (index > -1) {
                //修改
                bonusProConfigs.splice(index, 1);
            }
            else {
                bonusProConfig.OrderIndex = bonusProConfigs.length + 1;
            }
            bonusProConfigs.push(bonusProConfig);
        }
        else {
            //新增第一条配置
            bonusProConfig.OrderIndex = 1;
            bonusProConfigs.push(bonusProConfig);
        }
        return bonusProConfigs;
    };

    var dateTime = function () {
        var dateA = moment()
        var dateB = moment()
        if ($("#id").val() > 0 && $('[name="DateValidityType"]:checked').val() == 2) {
            dateA = $("#StartTimeI").val()
            dateB = $("#EndTimeI").val()
        }
        $('#TimeRange').daterangepicker({
            "startDate": dateA,
            "endDate": dateB,
            "opens": 'bottom',
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "dateLimit": {
                days: 732
            },
        }, function (start, end, label) {
        });

        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }


    var limitInput = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
        $(obj).val(replaceV)
    }


    var limitInputInt = function (obj) {
        var value = $(obj).val()
        var replaceV =
            ("" + value) // 第一步：转成字符串
                .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
                .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
                .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
                .match(/^\d*/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头
        $(obj).val(replaceV)
    }

    var accMul= function(arg1, arg2) {
        var m = 0, s1 = arg1.toString(), s2 = arg2.toString();
        try { m += s1.split(".")[1].length } catch (e) { }
        try { m += s2.split(".")[1].length } catch (e) { }
        return Number(s1.replace(".", "")) * Number(s2.replace(".", "")) / Math.pow(10, m)
    }

    var dateTime = function () {
        var dateA = moment()
        var dateB = moment()
        if ($("#id").val() > 0 && $('[name="DateValidityType"]:checked').val() == 2) {
            dateA = $("#StartTimeI").val()
            dateB = $("#EndTimeI").val()
        }
        $('#TimeRange').daterangepicker({
            "startDate": dateA,
            "endDate": dateB,
            "opens": 'bottom',
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
            "dateLimit": {
                days: 732
            },
        }, function (start, end, label) {
        });

        $('#TimeRange').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeRange').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }


    return {
        init: function () {
            dateTime();
            handleEdit();

        }
    };
}();