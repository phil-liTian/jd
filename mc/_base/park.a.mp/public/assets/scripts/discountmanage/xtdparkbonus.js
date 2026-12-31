var Edit = function () {
    //新版积分编辑页
    var getParkBonusRulesEdit = function () {
        $.ajax({
            type: "POST",
            data: "",
            url: mpGlobalUtils.createRequestPath("/discountmanage/XTDParkBonusRulesEdit"),
            success: function (res) {
                if (res != null && res != "") {
                    // $('#bonusRulesEdit').html(res.d);
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'bonusRulesEdit',
                        templateId: 'c-template',
                        data: {},
                    });

                    // TODO：初始化
                    Edit.intilParkBonusRulesEdit();
                    $('#NewIsOpenBonusUnit-switch')['bootstrapSwitch']();
                }
            },
            error: function (res) {
            }
        });
    };

    var intilParkBonusRulesEdit = function () {
        $("#BonusConvertTimeType").click(function () {
            //读取库里的数据（禁止选项）
            $.ajax({
                type: "POST",
                data: { id: $("#id").val() },
                url: mpGlobalUtils.createRequestPath("/discountmanage/GetTimeTypeList"),
                success: function (res) {
                    if (res != "" && res != null) {
                        if ($.inArray(0, res.d) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(2)").attr("disabled", "disabled");
                        }
                        if ($.inArray(1, res.d) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(5)").attr("disabled", "disabled");
                        }
                        if ($.inArray(2, res.d) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(4)").attr("disabled", "disabled");
                        }
                        if ($.inArray(3, res.d) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(3)").attr("disabled", "disabled");
                        }
                        if ($.inArray(4, res.d) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(1)").attr("disabled", "disabled");
                        }
                    }
                },
                error: function (res) {
                }
            });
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

    //获取分页列表
    var getParkBonusRulesList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            jsFunc: "Edit.getParkBonusRulesList",
            id: $("#id").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/discountmanage/XTDParkBonusRulesView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {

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

                    // 渲染页面数据
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            parkBonusRulesList: parkBonusRulesList,
                            hasMallParkEditPermission: window.checkPermission(['MallParkEdit']),
                        },
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: 5,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "Edit.getParkBonusRulesList({0})"
                    });

                    if ($("#displayScore").css("display") != "none") {
                        fixedTableColumn();
                    }
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    //执行修改状态操作
    var changeStatus = function (bonusRulesId, status) {
        var rqData = {
            id: $("#id").val(),
            bonusRulesId: bonusRulesId,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/discountmanage/ChangeXTDBonusRulesStatus"),
            success: function (res) {
                getParkBonusRulesList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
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

    var saveBonusRules = function (callback) {
        var newBonusConvertTime = $("#NewBonusConvertTime").val().match(/\d+/);
        var newBonusConvertTimeUnit = $("#NewBonusConvertTime").val().replace($("#NewBonusConvertTime").val().match(/\d+/), "").trim();
        if (newBonusConvertTimeUnit == "分钟") {
            newBonusConvertTimeUnit = 0;
        } else {
            newBonusConvertTimeUnit = 1;
        }
        var formData = {
            "BonusConvertTimeType": $("#BonusConvertTimeType").val(),//生效时间段
            "PlanStartTime": $("#StartTime").val(),//固定时间
            "PlanEndTime": $("#EndTime").val(),//固定时间
            "DeductionType": $("#DeductionType").val(),//积分抵扣类型
            "NewBonusConvertRules": $("#NewBonusConvertRules").val(),
            "NewBonusConvertUnit": $("#NewBonusConvertUnit").val() == "" ?0:$("#NewBonusConvertUnit").val(),
            "NewBonusConvertTime": newBonusConvertTime[0],
            "NewIsOpenBonusUnit": $("input[name='NewIsOpenBonusUnit']:checked").length > 0 ? true : false,
            "BonusLimitType": $("input[name='BonusLimitType']:checked").val(),
            "LeastBonus": $("#LeastBonus").val() == "" ? 0:$("#LeastBonus").val(),
            "Number": $("#Number").val() == "" ?0: $("#Number").val(),
            "MaxBonbus": $("#MaxBonbus").val() == "" ?0: $("#MaxBonbus").val(),
            "NewBonusConvertTimeUnit": newBonusConvertTimeUnit
        }
        var postdata = { id: $("#id").val(), mallID: $("#mallID").val(), parkID: $("#parkID").val(), formData: JSON.stringify(formData) }
        $.ajax({
            type: "POST",
            data: postdata,
            url: mpGlobalUtils.createRequestPath("/discountmanage/SaveXTDParkBonusRules"),
            success: function (res) {
                if (res != null && res != "") {
                    if (res.m === 1) {
                        if (callback) callback();
                    }
                }
            },
            error: function (res) {
                console.log(Error)
            }
        });
    }

    var form = $('#formLJ');

    var regNum = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;

    // 新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);
            // 表单数据
            var formData = form.serializeObject();
            //积分智选，0元限制
            formData.IsIntellegent = formData.BonusIsIntellegent == 'on'
            formData.BonusZeroLimit = formData.BonusZeroLimit == 'on'

            formData.IsLimitRight = formData.IsLimitRight == 'on'
            var cardList = []
            if (formData.IsLimitRight) {
                formData.IsLimitByCard = formData.IsLimitByCard == 'on'
                if (formData.IsLimitByCard) {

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
                formData.IsLimitByCard = false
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


            var postdata = {
                formData: JSON.stringify(formData),
            };
          //  console.log(postdata); App.unblockUI(pageContent, false); return;
            $.ajax({
                type: "POST",
                data: postdata,
                url: mpGlobalUtils.createRequestPath("/discountmanage/DoEditXTDParkBonus"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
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

    //重新生成消费优惠中的序号
    var renderPIndex = function (name) {
        $("#" + name).find(".js-p-index").each(function (index, obj) {
            $(obj).html(index + 1);
            if (index == 0) {
                $(obj).siblings(".js-p-del").remove();
            }
        });
    }

    //初始化数据
    var handleEdit = function () {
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
            saveBonusRules(getParkBonusRulesList);

            $('#bonusRulesModal').modal('hide');
        });

        $("#BonusConvertRules").keyup(function () {
            var BonusConvertRules = $("#BonusConvertRules").val();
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

        if ($("input[name='IsOpenBonusUnit']:checked").length > 0) {
            $("#bonusConvertUnit").show();
        }

        if ($("input[name='IsHaveThirdPrivilege']:checked").length > 0) {
            $("#divPrivilegeDescribe").show();
        }

        if ($("input[name='IsHaveMallAllowance']:checked").length > 0) {
            $("#displayMallAllowance").show();
        }

        if ($("input[name='IsHaveparkPurchaseBenefit']:checked").length > 0) {
            $("#displayParkPurchaseBenefit").show();
        }


        //积分抵扣显示
        $("#IsHaveScore-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#displayScore").show();
            } else {
                $("#displayScore").hide();
            }
        });

        //最小兑换单位显示
        $("#IsOpenBonusUnit-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#bonusConvertUnit").show();
                falg = true;
            } else {
                $("#bonusConvertUnit").hide();
                falg = false;
            }
        });

        $(document).on("click", ".radio-inline[name=DeductionUnit]", function () {
            var val = $("input[name=DeductionUnit]:checked").val();
            if (val == 0) {
                $(".js-p-unit").html("元");
            }
            else {
                $(".js-p-unit").html("分钟");
            }
        });

        $(document).on("click", ".js-p-add", function () {
            var val = $("input[name=DeductionUnit]:checked").val();
            var unit = "元";
            if (val == 0) {
                unit = "元";
            }
            else {
                unit = "分钟";
            }
            var html = '';
            html += '<div class="col-md-12 margin-top-10 js-p-item">';
            html += '<label class="js-p-index">1</label>';
            html += ' <label class="control-label margin-right-10">. 消费满</label>';
            html += '<input name="PurchaseLevel" placeholder="" class="form-control margin-right-10 number" autocomplete="off" type="text" style="width:60px;display:inline-block;">';
            html += ' <label class="margin-right-10">,减免</label>';
            html += '<input name="Discount" placeholder="" class="form-control margin-right-10 number" autocomplete="off" type="text" style="width:60px;display:inline-block;">';
            html += '<label class=" margin-right-10 js-p-unit">' + unit + '</label>';
            html += '<button class="btn red js-p-del" type="button">删除</button>';
            $(this).parent().siblings().eq(1).append(html);
            var name = $(this).parent().parent().parent().parent().parent().attr("id");
            renderPIndex(name);
        });
        $(document).on("click", ".js-p-del", function () {
            var name = $(this).parent().parent().parent().parent().parent().parent().attr("id");
            $(this).parent().remove();
            renderPIndex(name);
        });
        if ($("input[name='IsOpenBonusUnit']").parent().attr("class") == "checked") {
            $("#bonusConvertUnit").show();
        }

        $("input[name='IsOpenBonusUnit']").click(function () {
            if ($(this).parent().attr("class") == "") {
                $(this).parent().attr("class", "");
                $("#bonusConvertUnit").hide();
            }
            else {
                $(this).parent().attr("class", "checked");
                $("#bonusConvertUnit").show();
            }
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                BonusConvertUnit: {
                    required: true,
                    min: 1,
                    digits: true
                },
                LimitRightsNum: {
                    min:0,
                    digits: true
                },
            },

            messages: {
                BonusConvertUnit: {
                    required: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    digits: "请输入大于0的整数"
                },
                LimitRightsNum: {
                    digits: "请输入正确的格式"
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


        $('#btnSave').click(function () {
            var BonusConvertRules = $("#BonusConvertRules").val();
            var BaseBonusConvertUnit = $("#BaseBonusConvertUnit").val();
            if ($("input[name='PaymentSupportTypes']:eq(0):checked").length > 0) {
                if (BonusConvertRules.indexOf(".") > -1 || BonusConvertRules <= 0) {
                    $("#lab_BonusConvertRules").html("请输入大于0的整数");
                    $("#lab_BonusConvertRules").show();
                    $("#BonusConvertRules").focus();
                    return;
                }
                if (BaseBonusConvertUnit.indexOf(".") > -1 || BaseBonusConvertUnit <= 0) {
                    $("#lab_BonusConvertRules").html("请输入大于0的整数");
                    $("#lab_BonusConvertRules").show();
                    $("#BaseBonusConvertUnit").focus();
                    return;
                }
            }
            //开启整数扣减
            if ($("input[name='IsOpenBonusUnit']:checked").length > 0) {
                var BonusConvertUnit = $("#BonusConvertUnit").val();
                var BaseBonusConvertUnit = $("#BaseBonusConvertUnit").val();
                if (BonusConvertUnit % BaseBonusConvertUnit != 0) {
                    $("#lab_BonusConvertUnit").show();
                    $("#BonusConvertUnit").focus();
                    return;
                }
            }

            postData();


        });

        $('#btnCancel').click(function () {
            location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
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

        $("#IsLimitRight-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-gname="userglobal"]').show();
                if ($("#IsLimitByCard-switch .switch-on").length > 0) {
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

        //$("#IsUsedPlateNoDailyLimit-switch").on("switch-change", function (e, data) {
        //    if (data.value) {
        //        $('[data-name="plateGroup_1"]').show();
        //    } else {
        //        $('[data-name="plateGroup_1"]').hide();
        //    }
        //});

        //$("#IsLimitPlateNoDailyLimit-switch").on("switch-change", function (e, data) {
        //    if (data.value) {
        //        $('[data-name="plateGroup_2"]').show();
        //    } else {
        //        $('[data-name="plateGroup_2"]').hide();
        //    }
        //});
    }

    return {
        init: function () {
            handleEdit();
            getParkBonusRulesList();
            window.changeStatus = changeStatus;
        },
        getParkBonusRulesList: getParkBonusRulesList,
        intilParkBonusRulesEdit: intilParkBonusRulesEdit,
    };
}();