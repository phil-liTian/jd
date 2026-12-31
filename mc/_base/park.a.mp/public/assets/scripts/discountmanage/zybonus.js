var Edit = function () {

    //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    function triggerTip(id) {
        $("#" + id).next(".help-block").html(tip).show();
    }

    function getRulesList() {
        var $thisTableTrs = $("#tableNeed tbody tr");
        var list = []
        for (var i = 0; i < $thisTableTrs.length; i++) {
            var $item = $thisTableTrs.eq(i)
            var newBonusConvertTime = $item.attr("data-newBonusConvertTime");
            var newBonusConvertTimeUnit = $item.attr("data-newbonusconverttimeunit");

            var postData = {
                "BonusConvertTimeType": $item.attr("data-BonusConvertTimeType"),//生效时间段
                "PlanStartTime": $item.attr("data-PlanStartTime"),//固定时间
                "PlanEndTime": $item.attr("data-PlanEndTime"),//固定时间
                "DeductionType": $item.attr("data-DeductionType"),//积分抵扣类型
                "NewBonusConvertRules": $item.attr("data-NewBonusConvertRules"),
                "NewBonusConvertUnit": $item.attr("data-NewBonusConvertUnit"),
                "NewBonusConvertTime": newBonusConvertTime,
                "NewIsOpenBonusUnit": $item.attr("data-NewIsOpenBonusUnit") == 'True',
                "BonusLimitType": $item.attr("data-BonusLimitType"),
                "LeastBonus": $item.attr("data-LeastBonus"),
                "Number": $item.attr("data-Number"),
                "MaxBonbus": $item.attr("data-MaxBonbus"),
                "newBonusConvertTimeUnit": newBonusConvertTimeUnit,
                "BonusRulesStatus": 1
            }
            list.push(postData)
        }

        return list;
    }

    var form = $('#form');

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');

            // 表单数据
            var formData = form.serializeObject();
            formData.ZYBonusSet = {};

            //积分规则
            formData.ZYBonusSet.BonusRulesList = getRulesList()
            //智选
            formData.BonusIsIntellegent = formData.BonusIsIntellegent == 'on'
            formData.BonusZeroLimit = formData.BonusZeroLimit == 'on'
            formData.ZYBonusSet.CanUseWithOffline = formData.CanUseWithOffline == 'on'

            var formDataRes = {
                MallID: $("#mallID").val(),
                ID: formData.ID,
                BonusIsIntellegent: formData.BonusIsIntellegent,
                BonusZeroLimit: formData.BonusZeroLimit,
                ZYBonusSet: formData.ZYBonusSet
            }

            var postData = { formData: JSON.stringify(formDataRes) };

            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/ZYBonusSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            window.location.reload();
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

    //新版积分编辑页
    var getParkBonusRulesEdit = function () {
        $.ajax({
            type: "POST",
            data: "",
            url: mpGlobalUtils.createRequestPath("/DiscountManage/BonusRulesEdit"),
            success: function (res) {
                if (res != null && res != "") {
                    // $('#bonusRulesEdit').html(res.d);
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'bonusRulesEdit',
                        templateId: 'b-template',
                        data: {},
                    });
                    // 初始化
                    intilParkBonusRulesEdit();
                    $('#NewIsOpenBonusUnit-switch').bootstrapSwitch();
                }
            },
            error: function (res) {
            }
        });
    };

    //初始化新版积分编辑页
    var intilParkBonusRulesEdit = function () {
        $("#BonusConvertTimeType").click(function () {
            //（禁止选项）
            var BonusConvertTimeTypeStr = $("#BonusConvertTimeTypeStr").val();
            if (BonusConvertTimeTypeStr == '') {
                return
            }
            var res = BonusConvertTimeTypeStr.split(",");
            if ($.inArray('0', res) > -1) {
                $("#BonusConvertTimeType").find("option:eq(2)").attr("disabled", "disabled");
            }
            if ($.inArray('1', res) > -1) {
                $("#BonusConvertTimeType").find("option:eq(5)").attr("disabled", "disabled");
            }
            if ($.inArray('2', res) > -1) {
                $("#BonusConvertTimeType").find("option:eq(4)").attr("disabled", "disabled");
            }
            if ($.inArray('3', res) > -1) {
                $("#BonusConvertTimeType").find("option:eq(3)").attr("disabled", "disabled");
            }
            if ($.inArray('4', res) > -1) {
                $("#BonusConvertTimeType").find("option:eq(1)").attr("disabled", "disabled");
            }
        });


        $("#BonusConvertTimeType").change(function () {
            if ($(this).val() != "0") {
                $("#div_plantime").hide();
            } else {
                $("#div_plantime").show();
            }
        });
        $("#BonusConvertTimeType").change(function () {
            if ($(this).val() != "0") {
                $("#div_plantime").hide();
            } else {
                $("#div_plantime").show();
            }
            if ($(this).val() != "-1") {
                $("#lab_BonusConvertTimeType").hide();
            }
        });
        $("#DeductionType").change(function () {
            //重置所有验证
            $("#lab_BonusConvertTimeType").hide();
            $(".lab_NewBonus").hide();
            $("#lab_LeastBonus").hide();
            $("#lab_Number").hide();
            $("#lab_MaxBonbus").hide();
            //重置文本
            $("#NewBonusConvertRules").val("");
            $("#NewBonusConvertUnit").val("1")
            $("#LeastBonus").val("");
            $("#Number").val("1");
            $("#MaxBonbus").val("");

            if ($(this).val() != "0") {
                $("#NewBonusConvertTime").show();
                $("#NewBonusConvertUnit").hide();
                $("#NewBonusConvertUnit").next().hide();
                $("#div_NewIsOpen").hide();
                $("#div_LeastBonus").hide();
                $("#NewIsOpenBonusUnit").removeAttr("checked");
                $("#NewIsOpenBonusUnit").parent().attr("class", "switch-off switch-animate");
            } else {
                $("#NewBonusConvertTime").hide();
                $("#NewBonusConvertUnit").show();
                $("#NewBonusConvertUnit").next().show();
                $("#div_NewIsOpen").show();
                $("#div_LeastBonus").show();
            }
        });
        //验证
        $("#NewBonusConvertUnit").blur(function () {
            if ($("#NewBonusConvertRules").val() % $(this).val() != 0) {
                $(".lab_NewBonus:eq(0)").show();
            } else {
                $(".lab_NewBonus:eq(0)").hide();
            }
        });
        $("#NewBonusConvertUnit").keyup(function () {
            var NewBonusConvertUnit = $(this).val();
            if (NewBonusConvertUnit.indexOf(".") > -1 || NewBonusConvertUnit <= 0) {
                $(".lab_NewBonus:eq(1)").html("兑换单位必须为大于0的整数");
                $(".lab_NewBonus:eq(1)").show();
            } else {
                $(".lab_NewBonus:eq(1)").hide();
            }
        });
        $("#NewBonusConvertRules").keyup(function () {
            var NewBonusConvertRules = $(this).val();
            if (NewBonusConvertRules.indexOf(".") > -1 || NewBonusConvertRules <= 0) {
                $(".lab_NewBonus:eq(2)").html("积分值必须为大于0的整数");
                $(".lab_NewBonus:eq(2)").show();
            } else {
                $(".lab_NewBonus:eq(2)").hide();
            }
        });

        //开启最小兑换的单位
        $("#NewIsOpenBonusUnit-switch").click(function () {
            $("#LeastBonus").val("");
            $("#lab_LeastBonus").hide();
        })
        $("#LeastBonus").keyup(function () {
            var LeastBonus = $("#LeastBonus").val();
            var NewBonusConvertRules = $("#NewBonusConvertRules").val();
            if ($("input[name='NewIsOpenBonusUnit']:checked").length > 0) {
                if (LeastBonus % NewBonusConvertRules != 0) {
                    $("#lab_LeastBonus").html("必须是积分换算规则积分的整数倍");
                    $("#lab_LeastBonus").show();
                } else {
                    $("#lab_LeastBonus").hide();
                }
            }
        });
        //用户最多可用积分
        $("#MaxBonbus").keyup(function () {
            var MaxBonbus = $(this).val();
            if (MaxBonbus.length == 0)
                $("#lab_MaxBonbus").hide();
            if ($("input[name='NewIsOpenBonusUnit']:checked").length > 0) {
                if (MaxBonbus % $("#LeastBonus").val() != 0) {
                    $("#lab_MaxBonbus").html("此参数填写的值必须为“最小兑换单位”内积分数的倍数");
                    $("#lab_MaxBonbus").show();
                } else {
                    $("#lab_MaxBonbus").hide();
                }
            } else {
                if (MaxBonbus % $("#NewBonusConvertRules").val() != 0) {
                    $("#lab_MaxBonbus").html("此参数填写的值必须为“积分使用规则”内积分数的倍数");
                    $("#lab_MaxBonbus").show();
                } else {
                    $("#lab_MaxBonbus").hide();
                }
            }
        });
        //每日次数
        $("#Number").keyup(function () {
            var Number = $(this).val();
            if ($("input[name='BonusLimitType']:eq(0):checked").length > 0) {
                if (Number.indexOf(".") > -1 || Number <= 0) {
                    $("#lab_Number").html("每日次数必须为大于0的整数");
                    $("#lab_Number").show();
                } else {
                    $("#lab_Number").hide();
                }
            }
        });

    }

    //保存前验证
    var verify = function () {
        var flag = true;
        var NewBonusConvertUnit = $("#NewBonusConvertUnit").val();
        var NewBonusConvertRules = $("#NewBonusConvertRules").val();
        var LeastBonus = $("#LeastBonus").val();
        var Number = $("#Number").val();
        var MaxBonbus = $("#MaxBonbus").val();

        if ($("#BonusConvertTimeType").val() == -1) {
            $("#lab_BonusConvertTimeType").show();
            flag = false;
        }
        if (NewBonusConvertUnit.indexOf(".") > -1 || NewBonusConvertUnit <= 0) {
            $(".lab_NewBonus:eq(1)").html("兑换单位必须为大于0的整数");
            $(".lab_NewBonus:eq(1)").show();
            $("#NewBonusConvertUnit").focus();
            flag = false;
        }
        if (NewBonusConvertRules.indexOf(".") > -1 || NewBonusConvertRules <= 0) {
            $(".lab_NewBonus:eq(2)").html("积分值必须为大于0的整数");
            $(".lab_NewBonus:eq(2)").show();
            $("#NewBonusConvertRules").focus();
            flag = false;
        }
        if ($("input[name='NewIsOpenBonusUnit']:checked").length > 0) {
            if (LeastBonus.indexOf(".") > -1 || LeastBonus <= 0) {
                $("#lab_LeastBonus").html("最小兑换单位必须为大于0的整数");
                $("#lab_LeastBonus").show();
                $("#LeastBonus").focus();
                flag = false;
            }
            if (LeastBonus % NewBonusConvertRules != 0) {
                $("#lab_LeastBonus").html("必须是积分换算规则积分的整数倍");
                $("#lab_LeastBonus").show();
                $("#LeastBonus").focus();
                flag = false;
            }
        } else {
            if (NewBonusConvertRules % NewBonusConvertUnit != 0) {
                $(".lab_NewBonus:eq(0)").show();
                flag = false;
            }
        }
        if ($("input[name='BonusLimitType']:eq(0):checked").length > 0) {
            if (Number.indexOf(".") > -1 || Number <= 0) {
                $("#lab_Number").html("每日次数必须为大于0的整数");
                $("#lab_Number").show();
                $("#Number").focus();
                flag = false;
            }
        }
        if (MaxBonbus.length > 0) {
            if (MaxBonbus == 0) {
                $("#lab_MaxBonbus").html("此参数填写的值必须为大于0的整数");
                $("#lab_MaxBonbus").show();
                $("#MaxBonbus").focus();
                flag = false;
            }

            if ($("input[name='NewIsOpenBonusUnit']:checked").length > 0) {
                if (MaxBonbus % $("#LeastBonus").val() != 0) {
                    $("#lab_MaxBonbus").html("此参数填写的值必须为“最小兑换单位”内积分数的倍数");
                    $("#lab_MaxBonbus").show();
                    $("#MaxBonbus").focus();
                    flag = false;
                }
            } else {
                if (MaxBonbus % $("#NewBonusConvertRules").val() != 0) {
                    $("#lab_MaxBonbus").html("此参数填写的值必须为“积分使用规则”内积分数的倍数");
                    $("#lab_MaxBonbus").show();
                    $("#MaxBonbus").focus();
                    flag = false;
                }
            }
        }
        return flag;
    }

    var saveBonusRulesList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        // 表单数据
        var formData = form.serializeObject();
        formData.ZYBonusSet = {};
        //积分规则
        formData.ZYBonusSet.BonusRulesList = getRulesList();

        var formDataRes = {
            ID: formData.ID,
            ZYBonusSet: formData.ZYBonusSet,
            MallID: $("#mallID").val()
        }

        var postData = { formData: JSON.stringify(formDataRes) };
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/ZYBonusSaveDel"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "删除成功！" : res.e, 1000, function () {

                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    }
    //获取分页列表
    var getParkBonusRulesList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = JSON.stringify({
            "BonusRulesStatus": -1,
            mallID: $("#mallID").val()
        });

        $.ajax({
            type: "POST",
            data: postData,
            contentType: 'application/json',
            url: mpGlobalUtils.createRequestPath("/DiscountManage/BonusRulesView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.m === 1) {
                    // 状态CSS映射
                    var statusCssMap = {
                        1: 'label-success',   // 正常
                        0: 'label-warning',   // 冻结
                        '-1': 'label-danger'  // 删除
                    };
                    // 状态名称映射
                    var statusNameMap = {
                        1: '正常',
                        0: '冻结',
                        '-1': '删除'
                    };

                    var BonusConvertTimeType = {
                        PlanTime: 0,
                        Holiday: 1,
                        Workday: 2,
                        Weekend: 3,
                        AllTime: 4,
                    }
                    // 积分转换时间类型名称映射
                    var bonusConvertTimeTypeNameMap = {
                        [BonusConvertTimeType.PlanTime]: '固定时段',
                        [BonusConvertTimeType.Holiday]: '节假日',
                        [BonusConvertTimeType.Workday]: '工作日',
                        [BonusConvertTimeType.Weekend]: '周末',
                        [BonusConvertTimeType.AllTime]: '全部时段',
                    };

                    var parkBonusRulesList = res.d.ParkBonusRulesList || [];
                     for (var i = 0; i < parkBonusRulesList.length; i++) {
                        var item = parkBonusRulesList[i];
                        item.StatusCss = statusCssMap[item.BonusRulesStatus] || 'label-default';
                        item.StatusName = statusNameMap[item.BonusRulesStatus] || '未知';
                        item.BonusConvertTimeTypeName = bonusConvertTimeTypeNameMap[item.BonusConvertTimeType] || '';
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'c-template',
                        data: {
                            parkBonusRulesList: parkBonusRulesList,
                        },
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "Edit.getParkBonusRulesList({0})"
                    });

                    //if ($("#displayScore").css("display") != "none") {
                    //    fixedTableColumn();
                    //}
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    var settBonusConvertTimeType = function (bonusconverttimetype, flag) {
        var BonusConvertTimeTypeStr = $("#BonusConvertTimeTypeStr").val()
        var res = BonusConvertTimeTypeStr.split(",");
        var resT = ''
        if (flag) {
            for (var i = 0; i < res.length; i++) {
                if (res[i] != bonusconverttimetype) {
                    resT += res[i] + ","
                }
            }
        } else {
            resT = (res == '' ? bonusconverttimetype : res + ',' + bonusconverttimetype) + ',';
        }
        if (resT != '') {
            resT = resT.substring(0, resT.length - 1)
        }
        $("#BonusConvertTimeTypeStr").val(resT)
    }

    //执行修改状态操作
    var changeStatus = function (obj, status) {
        debugger
        var $this = $(obj);
        var $item = $this.closest("tr");
        var bonusconverttimetype = $item.attr("data-bonusconverttimetype")
        $item.remove();
        settBonusConvertTimeType(bonusconverttimetype, true);
    }


    //保存新版积分配置
    var saveBonusRules = function (callback) {
        var newBonusConvertTime = $("#NewBonusConvertTime").val().match(/\d+/);
        var newBonusConvertTimeUnit = $("#NewBonusConvertTime").val().replace($("#NewBonusConvertTime").val().match(/\d+/), "").trim();
        if (newBonusConvertTimeUnit == "分钟") {
            newBonusConvertTimeUnit = 0;
        } else {
            newBonusConvertTimeUnit = 1;
        }
        // debugger
        var postData = JSON.stringify({
            "bonusConvertTimeType": $("#BonusConvertTimeType").val(),//生效时间段
            "PlanStartTime": $("#StartTime").val(),//固定时间
            "PlanEndTime": $("#EndTime").val(),//固定时间
            "deductionType": $("#DeductionType").val(),//积分抵扣类型
            "newBonusConvertRules": $("#NewBonusConvertRules").val(),
            "newBonusConvertUnit": $("#NewBonusConvertUnit").val(),
            "newBonusConvertTime": newBonusConvertTime[0],
            "newIsOpenBonusUnit": $("input[name='NewIsOpenBonusUnit']:checked").length > 0 ? true : false,
            "bonusLimitType": $("input[name='BonusLimitType']:checked").val(),
            "ids": $("#ids").val(),
            "leastBonus": $("#LeastBonus").val(),
            "number": $("#Number").val(),
            "maxBonbus": $("#MaxBonbus").val(),
            "newBonusConvertTimeUnit": newBonusConvertTimeUnit,
            "BonusRulesStatus": 1,
            mallID: $("#mallID").val()
        })
        var tBonusConvertTimeType = $("#BonusConvertTimeType").val();
        $.ajax({
            type: "POST",
            data: postData,
            contentType: 'application/json',
            url: mpGlobalUtils.createRequestPath("/DiscountManage/BonusRulesView"),
            success: function (res) {
                if (res && res.m === 1) {
                    // 状态CSS映射
                    var statusCssMap = {
                        1: 'label-success',   // 正常
                        0: 'label-warning',   // 冻结
                        '-1': 'label-danger'  // 删除
                    };
                    // 状态名称映射
                    var statusNameMap = {
                        1: '正常',
                        0: '冻结',
                        '-1': '删除'
                    };

                    var BonusConvertTimeType = {
                        PlanTime: 0,
                        Holiday: 1,
                        Workday: 2,
                        Weekend: 3,
                        AllTime: 4,
                    }
                    // 积分转换时间类型名称映射
                    var bonusConvertTimeTypeNameMap = {
                        [BonusConvertTimeType.PlanTime]: '固定时段',
                        [BonusConvertTimeType.Holiday]: '节假日',
                        [BonusConvertTimeType.Workday]: '工作日',
                        [BonusConvertTimeType.Weekend]: '周末',
                        [BonusConvertTimeType.AllTime]: '全部时段',
                    };

                    var parkBonusRulesList = res.d.ParkBonusRulesList || [];
                     for (var i = 0; i < parkBonusRulesList.length; i++) {
                        var item = parkBonusRulesList[i];
                        item.StatusCss = statusCssMap[item.BonusRulesStatus] || 'label-default';
                        item.StatusName = statusNameMap[item.BonusRulesStatus] || '未知';
                        item.BonusConvertTimeTypeName = bonusConvertTimeTypeNameMap[item.BonusConvertTimeType] || '';
                    }

                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'c-template',
                        data: {
                            parkBonusRulesList: parkBonusRulesList,
                        },
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "Edit.getParkBonusRulesList({0})"
                    });

                    settBonusConvertTimeType(tBonusConvertTimeType, false);
                    //if ($("#displayScore").css("display") != "none") {
                    //    fixedTableColumn();
                    //}
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                console.log(Error)
            }
        });
    }

    //初始化数据
    var handleEdit = function () {

        //新版积分规则model 按钮操作
        $("#btn_insertRules").click(function () {
            getParkBonusRulesEdit();
            $('#bonusRulesModal').modal();
        });
        $("#btn_delate").click(function () {
            $('#bonusRulesModal').modal('hide');
        });

        $("#btn_submit").click(function () {
            if (!verify()) {
                return;
            }
            saveBonusRules();

            $('#bonusRulesModal').modal('hide');
        });

        $("#BonusConvertRules").keyup(function () {
            var BonusConvertRules = $("#BonusConvertRules").val();
            var BonusConvertUnit = $("#BonusConvertUnit").val();
            if ($("input[name='PaymentSupportTypes']:eq(0):checked").length > 0) {

                if (BonusConvertRules.indexOf(".") > -1 || BonusConvertRules <= 0) {
                    $("#lab_BonusConvertRules").html("请输入大于0的整数");
                    $("#lab_BonusConvertRules").show();
                    $("#BonusConvertRules").focus();
                } else {
                    $("#lab_BonusConvertRules").hide();
                }
            }
        });

        $("#BonusConvertUnit").keyup(function () {
            var BonusConvertUnit = $("#BonusConvertUnit").val();
            var BaseBonusConvertUnit = $("#BaseBonusConvertUnit").val();
            if (BonusConvertUnit % BaseBonusConvertUnit != 0) {
                $("#lab_BonusConvertUnit").show();
                $("#BonusConvertUnit").focus();
            } else {
                $("#lab_BonusConvertUnit").hide();
            }
        });

        $("#BaseBonusConvertUnit").keyup(function () {
            var BonusConvertUnit = $("#BonusConvertUnit").val();
            var BaseBonusConvertUnit = $("#BaseBonusConvertUnit").val();
            if ($("input[name='PaymentSupportTypes']:eq(0):checked").length > 0) {
                if (BaseBonusConvertUnit.indexOf(".") > -1 || BaseBonusConvertUnit <= 0) {
                    $("#lab_BonusConvertRules").html("请输入大于0的整数");
                    $("#lab_BonusConvertRules").show();
                    $("#BaseBonusConvertUnit").focus();
                } else {
                    $("#lab_BonusConvertRules").hide();
                }
            }

            if (BonusConvertUnit % BaseBonusConvertUnit != 0) {
                $("#lab_BonusConvertUnit").show();
                $("#BaseBonusConvertUnit").focus();
            } else {
                $("#lab_BonusConvertUnit").hide();
            }
        });

        //保存数据
        $('#btnSave').click(function () {
            console.log('save');
            postData();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AmountOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    // UseNumberCheck: true,
                    validAmount: true,
                },
                TimeOffset: {
                    //required: true,
                    //digits: true,
                    //min: 0,
                    //number: true,
                    validTime: true,
                },
            },
            messages: {
                AmountOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    // UseNumberCheck: "请输入大于0的整数",
                    validAmount: "请输入大于0的数字",
                },
                TimeOffset: {
                    //required: "请输入大于0的数字",
                    //digits: "请输入大于0的整数",
                    //min: "请输入大于0的整数",
                    //number: "请输入大于0的数字",
                    validTime: "请输入大于0的整数",
                },
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        jQuery.validator.addMethod("validAmount", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;
            if (type == "Cash")
                return reg.test(value);
            return true;
        }, "请输入大于0的数字");
        jQuery.validator.addMethod("validTime", function (value, element) {
            var type = $(element).parent().prev().find("input[type='radio']:checked").val();
            var reg = /^[1-9]+[0-9]*$/;
            if (type == "Time")
                return reg.test(value);
            return true;
        }, "请输入大于0的整数");

        //  元
        $(document).on("blur", ".form-control-input2", function () {
            console.log($(this).val())
            limitInput(this)
        });

        // 分钟
        $(document).on("blur", ".form-control-input1", function () {
            console.log($(this).val())
            limitInputInt(this)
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

    return {
        init: function () {
            handleEdit();
            getParkBonusRulesList();
        },
        getParkBonusRulesList: getParkBonusRulesList,
        changeStatus: changeStatus

    };
}();
