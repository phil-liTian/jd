var Edit = function () {
    var form = $('#formLJ');
    var errMsg = "";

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
        var discountName = $('[name="DiscountName"]').val();
        if (discountName == null || discountName.length <= 0) {
            errMsg = "配置名称不可为空";
            return false;
        }
        if (formData.BonusLimitType == "on") {
            if ($('[name="MaxNumberCheckBox"]').prop("checked")) {
                var maxNumber = $('[name="MaxNumber"]').val();
                if (maxNumber == null || maxNumber == "" || maxNumber == 0) {
                    errMsg = "勾选每天积分可抵扣次数时，数据不可为空，且大于0";
                    return false;
                }
            }
            if ($('[name="MaxBonbusCheckBox"]').prop("checked")) {
                var maxBonbus = $('[name="MaxBonbus"]').val();
                if (maxBonbus == null || maxBonbus == "" || maxBonbus == 0) {
                    errMsg = "勾选每天积分可抵扣积分数时，数据不可为空，且大于0";
                    return false;
                }
            }
            if (!$('[name="MaxBonbusCheckBox"]').prop("checked") && !$('[name="MaxNumberCheckBox"]').prop("checked")) {
                errMsg = "至少勾选一种积分限制策略";
                return false;
            }
        }
        if (formData.IsLimitByCard == "on") {
            var length = 0;
            $("#memberCardBonusConfigDiv .cardTitle").each(function () {
                length += JSON.parse($(this).attr("data-cardConfig")).length;
            });
            if (length == 0) {
                errMsg = "会员卡等级的积分兑换比例配置不可为空";
                return false;
            }
        }
        else {
            var l = JSON.parse($("#BonusConfigDiv .cardTitle").attr("data-cardConfig")).length;
            if (l == 0) {
                errMsg = "积分兑换比例配置不可为空";
                return false;
            }
        }

        return true;
    }

    //初始化数据
    var handleEdit = function () {
        $(document).ready(function () {
            $("#BonusZeroLimit-switch").on("switch-change", function (e, data) {
                saveData(1);
            });
            $("#IsIntellegent-switch").on("switch-change", function (e, data) {
                saveData(1);
            });
            $("#btnCancel").click(function () {
                $("#BonusConfig2").hide();
                $("#BonusConfig1").show();
                $("#BonusConfig3").show();
            });
            $("#addConfig").click(function () {
                var formData = form.serializeObject();
                getBonusProConfig({ mallID: formData.MallID });
            });

            $("#btn_delate").click(function () {
                $('#bonusRulesModal').modal('hide');
            });
            $("#btnAddBonusConfig").click(function () {
                buildBonusConfig({ score: "", price: "" });
            });

            $("#nowBuild").click(function () {
                var score = $("#ScoreInput").val();
                var price = $("#PriceInput").val();
                var limitprice = $("#LimitPriceInput").val();
                if (score == null || score == "" || score == 0) {
                    App.showTips("积分不可为空,且必须大于0");
                    return;
                }
                if (price == null || price == "" || price == 0) {
                    App.showTips("抵扣金额不可为空，且必须大于0");
                    return;
                }
                if (limitprice == null || limitprice == "" || limitprice == 0) {
                    App.showTips("抵扣上限不可为空，且必须大于0");
                    return;
                }
                var num = Math.floor(limitprice / price);
                $("#BonusConfigList").html('');
                for (var i = 0; i < num; i++) {
                    buildBonusConfig({
                        score: score * (i + 1),
                        price: accMul(price ,(i + 1))
                    });
                }
            });

            $(".btnRemoveBonusConfig").live("click", function () {
                $(this).parent().remove();
                $(".bonusConfigIndex").each(function (index) { $(this).text(index + 1) })
            });

            $("#btn_submit").click(function () {
                var cardConfig = [];
                var limit = {
                    BonusLimitType: 0,
                    MaxBonbus: 0,
                    MaxNumber: 0,
                    MaxUpperAmount: 0
                }
                //积分使用限制
                if ($("#BonusLimitType-switch .switch-on").length > 0) {
                    limit.BonusLimitType = 1;
                    if ($('[name="MaxNumberCheckBox"]').prop("checked")) {
                        var maxNumber = $('[name="MaxNumber"]').val();
                        if (maxNumber == null || maxNumber == "" || maxNumber == 0) {
                            errMsg = "勾选每天积分可抵扣次数时，数据不可为空，且大于0";
                            App.showTips(errMsg);
                            return false;
                        }
                        limit.MaxNumber = $('[name="MaxNumber"]').val();
                    }
                    if ($('[name="MaxBonbusCheckBox"]').prop("checked")) {
                        var maxBonbus = $('[name="MaxBonbus"]').val();
                        if (maxBonbus == null || maxBonbus == "" || maxBonbus == 0) {
                            errMsg = "勾选每天积分可抵扣积分数时，数据不可为空，且大于0";
                            App.showTips(errMsg);
                            return false;
                        }
                        limit.MaxBonbus = $('[name="MaxBonbus"]').val();
                    }
                    if (!$('[name="MaxBonbusCheckBox"]').prop("checked") && !$('[name="MaxNumberCheckBox"]').prop("checked")) {
                        errMsg = "至少勾选一种积分限制策略";
                        App.showTips(errMsg);
                        return false;
                    }
                }
                debugger
                for (var i = 0; i < $(".BonusConfig").length; i++) {
                    var score = $(".BonusConfig").eq(i).children("input").eq(0).val();
                    var price = $(".BonusConfig").eq(i).children("input").eq(1).val();
                    if (score == null || score == "" || score == 0) {
                        App.showTips("使用积分数不可为空，且必须大于0");
                        return;
                    }
                    if (price == null || price == "" || price == 0) {
                        App.showTips("抵扣金额不可为空，且必须大于0");
                        return;
                    }
                    cardConfig.push({
                        score: score,
                        price: price,
                        index: i
                    });
                }
                if (form.serializeObject().IsLimitByCard == "on") {
                    $("#memberCardBonusConfigDiv .cardTitle").eq($("#myModalLabel span").attr("data-index") - 1).attr("data-cardConfig", JSON.stringify(cardConfig));

                    $("#memberCardBonusConfigDiv .cardTitle").eq($("#myModalLabel span").attr("data-index") - 1).attr("data-limit", JSON.stringify(limit));
                }
                else {
                    if (cardConfig.length == 0) {
                        App.showTips("按会员卡等级配置情况下，积分兑换配置比例不能为空！");
                        return;
                    }
                    $("#BonusConfigDiv .cardTitle").eq($("#myModalLabel span").attr("data-index") - 1).attr("data-cardConfig", JSON.stringify(cardConfig));
                    $("#BonusConfigDiv .cardTitle").eq($("#myModalLabel span").attr("data-index") - 1).attr("data-limit", JSON.stringify(limit));
                }
                $('#bonusRulesModal').modal('hide');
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
            saveData(0);
        });
        //保存数据
        $('#btnSaveLimit').click(function () {
            saveLimitData();
        });
        //保存
        $("#btnSaveConfig").click(function () {
            saveData(1);
        });
        //  金额
        $(document).on("blur", ".form-control-input2", function () {
            limitInput(this)
        });
        // 时长
        $(document).on("blur", ".form-control-input1", function () {
            limitInputInt(this)
        });

        $("#IsLimitByCardRight-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-name="card"]').show();
                $('[data-name="global"]').hide();
            } else {
                $('[data-name="card"]').hide();
                $('[data-name="global"]').show();
            }
        });


        $("#IsLimitRight-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-gname="userglobal"]').show();
                if ($("#IsLimitByCardRight-switch .switch-on").length > 0) {
                    $('[data-name="card"]').show();
                    $('[data-name="global"]').hide();
                } else {
                    $('[data-name="card"]').hide();
                    $('[data-name="global"]').show();
                }
            } else {
                $('[data-gname="userglobal"]').hide();
                $('[data-name="card"]').hide();
                $('[data-name="global"]').hide();
            }
        });

        $("#IsLimitPlateNoRight-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-name="plateGroup"]').show();
            } else {
                $('[data-name="plateGroup"]').hide();
            }
        });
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
            // 清空初始化弹框内容
            $("#ScoreInput").val("");
            $("#PriceInput").val("");
            $("#LimitPriceInput").val("");
            $("#myModalLabel span").text($(this).parent().attr("data-cardTitle"));
            $("#myModalLabel span").attr("data-index", $(this).parent().index() + 1);
            var cardConfig = $(this).parent().attr("data-cardConfig");
            var limitInfo = $(this).parent().attr("data-Limit");
            $("#BonusLimit").html('');
            $("#BonusConfigList").html('');
            debugger
            if (limitInfo != null && limitInfo != '') {
                var limitModel = JSON.parse(limitInfo);
                buildBonusLimitConfig(limitModel);
            }
            if (cardConfig != null && cardConfig != "") {
                var list = JSON.parse(cardConfig);
                if (list.length > 0) {
                    list.forEach(function(n) {
                        buildBonusConfig(n);
                    });
                }
                else {
                    buildBonusConfig({price:"",score:""});
                }
            }
            $('#bonusRulesModal').modal();
        });
        dateTime();
    }

    var regNum = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;

    // 保存限制信息
    var saveLimitData = function () {
        var formData = form.serializeObject();
        var pageContent = $('.form');
        App.blockUI(pageContent, false);

        formData.IsLimitRight = formData.IsLimitRight == 'on'
        var cardList = []
        if (formData.IsLimitRight) {
            formData.IsLimitByCardRight = formData.IsLimitByCardRight == 'on'
            if (formData.IsLimitByCardRight) {

                var $items = $('[data-group="card_member"]'), Ilength = $items.length;
                for (var i = 0; i < Ilength; i++) {
                    //debugger
                    var $this = $items.eq(i), $next = $this.next(), id = $this.attr('data-id'),
                        name = $this.attr('data-tit'), pre = 'UsedDailyLimit_' + id;
                    var LimitTypeNum = 0;
                    console.log('[data-name="card"] [name="' + pre + '"]')
                    var LimitTypeNumNow = $('[data-name="card"] [name="' + pre + '"]').val()
                    if (LimitTypeNumNow == null || LimitTypeNumNow == '') {
                        App.unblockUI(pageContent);
                        App.showTips('会员每日可使用限制规则必须为数字!');
                        return false;
                    }
                    LimitTypeNum = LimitTypeNumNow;
                    cardList.push({
                        CardGradeID: id,
                        CardGradeName: name,
                        UsedDailyLimit: LimitTypeNum
                    });
                }
                formData.XTDParkBonusCardRuleSetList = cardList;
                formData.LimitUserRightsNum = 0;

            } else {
                var LimitUserRightsNum = $("#LimitUserRightsNum").val();
                if (!regNum.test(LimitUserRightsNum)) {
                    App.unblockUI(pageContent);
                    App.showTips('限制规则必须为数字!');
                    return
                }
                formData.XTDParkBonusCardRuleSetList = [];
                formData.LimitUserRightsNum = LimitUserRightsNum;
            }
        } else {
            formData.IsLimitByCardRight = false
        }

        formData.IsLimitPlateNoRight = formData.IsLimitPlateNoRight == 'on'
        if (formData.IsLimitPlateNoRight) {
            formData.IsUsedPlateNoDailyLimit = formData.IsUsedPlateNoDailyLimit == 'on'
            if (formData.IsUsedPlateNoDailyLimit) {
                var UsedPlateNoDailyLimit = $("#UsedPlateNoDailyLimit").val();
                if (!regNum.test(UsedPlateNoDailyLimit)) {
                    App.unblockUI(pageContent);
                    App.showTips('单车权益使用限制-每天-必须为数字!');
                    return
                }
            } else {
                UsedPlateNoDailyLimit = 0;
            }
            formData.UsedPlateNoDailyLimit = UsedPlateNoDailyLimit;
            formData.IsLimitPlateNoDailyLimit = formData.IsLimitPlateNoDailyLimit == 'on'
            if (formData.IsLimitPlateNoDailyLimit) {
                var LimitPlateNoDailyLimit = $("#LimitPlateNoDailyLimit").val();
                if (!regNum.test(LimitPlateNoDailyLimit)) {
                    App.unblockUI(pageContent);
                    App.showTips('单车权益使用限制-每天会员-必须为数字!');
                    return
                }
                var LimitPlateNoMonthLimit = $("#LimitPlateNoMonthLimit").val();
                if (!regNum.test(LimitPlateNoMonthLimit)) {
                    App.unblockUI(pageContent);
                    App.showTips('单车权益使用限制-每月会员-必须为数字!');
                    return
                }
            } else {
                LimitPlateNoDailyLimit = 0;
                LimitPlateNoMonthLimit = 0;
            }
            formData.LimitPlateNoDailyLimit = LimitPlateNoDailyLimit;
            formData.LimitPlateNoMonthLimit = LimitPlateNoMonthLimit;
        } else {
            formData.IsUsedPlateNoDailyLimit = false;
            formData.IsLimitPlateNoDailyLimit = false;
            UsedPlateNoDailyLimit = 0;
            LimitPlateNoDailyLimit = 0;
            LimitPlateNoMonthLimit = 0;
        }

        var postData = {
            ID: formData.ID,
            MallID: formData.MallID,
            ParkID: formData.ParkID,
            IsLimitRight: formData.IsLimitRight,
            IsLimitByCardRight: formData.IsLimitByCardRight,
            LimitUserRightsNum: formData.LimitUserRightsNum,
            XTDParkBonusCardRuleSetList: formData.XTDParkBonusCardRuleSetList,
            IsLimitPlateNoRight: formData.IsLimitPlateNoRight,
            IsUsedPlateNoDailyLimit: formData.IsUsedPlateNoDailyLimit,
            UsedPlateNoDailyLimit: formData.UsedPlateNoDailyLimit,
            IsLimitPlateNoDailyLimit: formData.IsLimitPlateNoDailyLimit,
            LimitPlateNoDailyLimit: formData.LimitPlateNoDailyLimit,
            LimitPlateNoMonthLimit: formData.LimitPlateNoMonthLimit,
        }

        var postDataT = {
            formData: JSON.stringify(postData)
        };
        //console.log(optType)
        //console.log(postDataT)
        //App.unblockUI(pageContent);
        //return;
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/DoEditXTDParkBonusLimit"),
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
            IsIntellegent: formData.IsIntellegent == "on",
            BonusZeroLimit: formData.BonusZeroLimit == "on",
            BonusProConfigs: JSON.parse(formData.BonusProConfigs)
        }
        //新增/修改配置
        if (optType == 0) {
            postData.BonusProConfigs = getEditSaveData(postData.BonusProConfigs, formData);
        }
        var postDataT = {
            formData: JSON.stringify(postData)
        };
        //console.log(optType)
        //console.log(postDataT)
        //App.unblockUI(pageContent);
        //return;
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/DoEditXTDParkBonus"),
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
        //备注配置名称
        var bonusProConfig = {
            DiscountName: formData.DiscountName,
            OrderIndex: formData.OrderIndex,
            ConfigID: formData.ConfigID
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
        bonusProConfig.LimitSets = []
        bonusProConfig.CardScoreSetList = [];
        //按会员卡等级配置
        if (formData.IsLimitByCard == "on") {
            bonusProConfig.IsLimitByCard = true;
            $("#memberCardBonusConfigDiv .cardTitle").each(function () {
                var id = $(this).attr("data-cardID");
                var title = $(this).attr("data-cardTitle");
                var configs = JSON.parse($(this).attr("data-cardConfig"));
                configs.forEach(function(m) {
                    bonusProConfig.CardScoreSetList.push({ CardGradeID: id, CardGradeTitle: title, IndexValue: m.index, Score: m.score, Price: accMul(m.price, 100) });
                });
                var limit = JSON.parse($(this).attr("data-limit"));
                bonusProConfig.LimitSets.push({
                    CardGradeID: id,
                    CardGradeTitle: title,
                    BonusLimitType: limit.BonusLimitType,
                    MaxBonbus: limit.MaxBonbus,
                    MaxNumber: limit.MaxNumber
                })
            });
        }
        else {
            bonusProConfig.IsLimitByCard = false;
            var configs1 = JSON.parse($("#BonusConfigDiv .cardTitle").attr("data-cardConfig"));
            configs1.forEach(function(m) {
                bonusProConfig.CardScoreSetList.push({ IndexValue: m.index, Score: m.score, Price: accMul(m.price, 100) });
            });
            var limitset1 = JSON.parse($("#BonusConfigDiv .cardTitle").attr("data-limit"));
            bonusProConfig.LimitSets.push({
                CardGradeID: 0,
                CardGradeTitle: '',
                BonusLimitType: limitset1.BonusLimitType,
                MaxBonbus: limitset1.MaxBonbus,
                MaxNumber: limitset1.MaxNumber
            })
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

    var getBonusProConfig = function (obj) {
        $.ajax({
            type: "POST",
            data: obj,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/XTDBonusProConfig"),
            success: function (res) {
                if (res.e == "success") {
                    // $('#BonusConfigContent').html(res);
                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'BonusConfigContent',
                        templateId: 'b-template',
                        data: res.d
                    });
                    initConfig();
                    $("#BonusConfig1").hide();
                    $("#BonusConfig2").show();
                    $("#BonusConfig3").hide();
                }
                else {
                    App.showTips('网络错误，请稍后重试！');
                }
            },
            error: function (res) {
                App.showTips('网络错误，请稍后重试！');
            }
        });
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

    var buildBonusConfig = function (obj) {
        var index = $(".BonusConfig").length;
        var html = '';
        html += '<div class="margin-top-20 BonusConfig"><span  class="bonusConfigIndex">';
        html += (index + 1);
        html += '</span>.使用积分数<input type = "text" value="' + obj.score + '" style = "width:70px;display:inline-block" class="form-control form-control-input1"/>';
        html += '积分，抵扣<input type = "text" value="' + obj.price + '" style = "width:70px;display:inline-block" class="form-control form-control-input2"/>元';
        html += '<button style = "margin-left:15px" class="btn red btnRemoveBonusConfig" > 删除</button ></div>';
        $("#BonusConfigList").append(html);
    }

    var buildBonusLimitConfig = function (obj) {
        debugger
        var html = new EJS({ text: $("#template").html() }).render({ data: obj });
        $("#BonusLimit").append(html);
        $('#BonusLimitType-switch')['bootstrapSwitch']();
        $("#BonusLimitType-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#BonusLimitTypeList").show();
            } else {
                $("#BonusLimitTypeList").hide();
            }
        });
    }

    var editBonusProConfig = function (obj) {
        var orderIndex = $(obj).parents("tr").children("td").first().text();
        var formData = form.serializeObject();
        var bonusProConfigs = JSON.parse(formData.BonusProConfigs);
        var bonusProConfig = bonusProConfigs.find(function(n) { return n.OrderIndex == orderIndex });
        if (bonusProConfig !== null) {
            getBonusProConfig({ mallID: formData.MallID, formData: JSON.stringify(bonusProConfig) });
        }
    }

    var deleteConfig = function (obj) {

        if (confirm("确认要删除该条数据，将无法恢复？")) {

            var orderIndex = $(obj).parents("tr").children("td").first().text();

            var formData = form.serializeObject();
            var bonusProConfigs = JSON.parse(formData.BonusProConfigs);

            var index = bonusProConfigs.findIndex(function(n) { return n.OrderIndex == orderIndex });
            if (index > -1) {
                bonusProConfigs.splice(index, 1);

                //重新排序
                bonusProConfigs.filter(function(n) { return n.OrderIndex > orderIndex }).forEach(function(m) {
                    m.OrderIndex = m.OrderIndex - 1;
                });
                $("#BonusProConfigs").val(JSON.stringify(bonusProConfigs));

                $(obj).parents("tr").nextAll().each(function () {
                    var index = parseInt($(this).children("td").first().text());
                    $(this).children("td").first().text(index - 1);
                });
                $(obj).parents("tr").remove();
                saveData(2);

            }
        }
    }

    function accMul(arg1, arg2) {
        var m = 0, s1 = arg1.toString(), s2 = arg2.toString();
        try { m += s1.split(".")[1].length } catch (e) { }
        try { m += s2.split(".")[1].length } catch (e) { }
        return Number(s1.replace(".", "")) * Number(s2.replace(".", "")) / Math.pow(10, m)
    }
    var toUp = function (obj) {
        var current = $(obj).parents("tr");
        var prev = current.prev();
        if (prev.length > 0) {
            chagePosition(current, prev);
            saveData(1);
        }

    }
    var toDown = function (obj) {
        var current = $(obj).parents("tr");
        var next = current.next();
        if (next.length > 0) {
            chagePosition(current, next);
            saveData(1);
        }

    }

    var toTop = function (obj) {
        var current = $(obj).parents("tr");
        var prevs = current.prevAll();
        if (prevs.length > 0) {
            for (var i = 0; i < prevs.length; i++) {
                chagePosition(current, prevs.eq(prevs.length - i - 1));
            }
            saveData(1);
        }
    }
    var toBottom = function (obj) {
        var current = $(obj).parents("tr");
        var nexts = current.nextAll();
        if (nexts.length > 0) {
            for (var i = 0; i < nexts.length; i++) {
                chagePosition(current, nexts.eq(nexts.length - i - 1));
            }
            saveData(1);
        }
    }


    var chagePosition = function (current, exchange) {
        var currentOrderIndex = current.children("td").first().text();
        var exchangeOrderIndex = exchange.children("td").first().text();
        exchange.children("td").first().text(currentOrderIndex);
        current.children("td").first().text(exchangeOrderIndex)

        var currentHtml = current.html();
        var exchangeHtml = exchange.html();

        current.html(exchangeHtml);
        exchange.html(currentHtml);

        var formData = form.serializeObject();
        var bonusProConfigs = JSON.parse(formData.BonusProConfigs);
        bonusProConfigs.forEach(function(n) {
            var index = n.OrderIndex;
            if (index == currentOrderIndex) {
                n.OrderIndex = exchangeOrderIndex;
            }
            else if (index == exchangeOrderIndex) {
                n.OrderIndex = currentOrderIndex;
            }
        });
        $("#BonusProConfigs").val(JSON.stringify(bonusProConfigs));
    }
    return {
        init: function () {
            handleEdit();
        },
        EditBonusProConfig: editBonusProConfig,
        DeleteConfig: deleteConfig,
        ToUp: toUp,
        ToDown: toDown,
        ToTop: toTop,
        ToBottom: toBottom
    };
}();