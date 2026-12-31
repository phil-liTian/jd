var ParkFeeEdit = function () {
    var getTodayDate = function () {
        var today = new Date();
        var year = today.getFullYear();
        var month = today.getMonth() + 1;
        var day = today.getDate();
        
        month = month < 10 ? '0' + month : month;
        day = day < 10 ? '0' + day : day;
        
        return year + '-' + month + '-' + day;
    }

    //新版积分编辑页
    var getParkBonusRulesEdit = function (callback) {
        $.ajax({
            type: "POST",
            data: "",
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ParkBonusRulesEdit"),
            success: function (res) {
                if (res && res.m === 1) {
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'bonusRulesEdit',
                        templateId: 'c-template',
                        data: {
                            today: getTodayDate(),
                        },
                    });
                    callback()
                }
            },
            error: function (res) {
            }
        });
    };

    //初始化新版积分编辑页
    var intilParkBonusRulesEdit = function () {
        $("#BonusConvertTimeType").click(function () {
            //读取库里的数据（禁止选项）
            $.ajax({
                type: "POST",
                data: { ids: $("#ids").val() },
                url: mpGlobalUtils.createRequestPath("/ParkExtend/GetTimeTypeList"),
                success: function (res) {
                    if (res && res.m === 1) {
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
            jsFunc: "ParkFeeEdit.getParkBonusRulesList",
            ids: $("#ids").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ParkBonusRulesView"),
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
                    // 为每条记录补充 StatusCss、StatusName、BonusConvertTimeTypeName
                    for (var i = 0; i < parkBonusRulesList.length; i++) {
                        var item = parkBonusRulesList[i];
                        item.StatusCss = statusCssMap[item.BonusRulesStatus] || 'label-default';
                        item.StatusName = statusNameMap[item.BonusRulesStatus] || '未知';
                        item.BonusConvertTimeTypeName = bonusConvertTimeTypeNameMap[item.BonusConvertTimeType] || '';
                    }

                     mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            parkBonusRulesList: parkBonusRulesList,
                            parkid: res.d.Parkid || '',
                            hasMallParkEdit: window.checkPermission(['MallParkEdit'])
                        },
                    });
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: 5,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "ParkFeeEdit.getParkBonusRulesList({0})"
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
    var changeStatus = function (id, bonusRulesId, status) {
        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
            bonusRulesId: bonusRulesId,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ChangeBonusRulesStatus"),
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
        debugger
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

    //保存新版积分配置
    var saveBonusRules = function (callback) {
        var newBonusConvertTime = $("#NewBonusConvertTime").val().match(/\d+/);
        var newBonusConvertTimeUnit = $("#NewBonusConvertTime").val().replace($("#NewBonusConvertTime").val().match(/\d+/), "").trim();
        if (newBonusConvertTimeUnit == "分钟") {
            newBonusConvertTimeUnit = 0;
        } else {
            newBonusConvertTimeUnit = 1;
        }

        var postData = {
            "bonusConvertTimeType": $("#BonusConvertTimeType").val(),//生效时间段
            "startTime": $("#StartTime").val(),//固定时间
            "endTime": $("#EndTime").val(),//固定时间
            "deductionType": $("#DeductionType").val(),//积分抵扣类型
            "newBonusConvertRules": $("#NewBonusConvertRules").val(),
            "newBonusConvertUnit": $("#NewBonusConvertUnit").val(),
            "newBonusConvertTime": newBonusConvertTime,
            "newIsOpenBonusUnit": $("input[name='NewIsOpenBonusUnit']:checked").length > 0 ? true : false,
            "bonusLimitType": $("input[name='BonusLimitType']:checked").val(),
            "ids": $("#ids").val(),
            "leastBonus": $("#LeastBonus").val(),
            "number": $("#Number").val(),
            "maxBonbus": $("#MaxBonbus").val(),
            "newBonusConvertTimeUnit": newBonusConvertTimeUnit,
            "mallID": $("#mallID").val()
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/SaveParkBonusRules"),
            success: function (res) {
                if (res && res.m === 1) {
                    if (callback) callback();
                }
            },
            error: function (res) {
                console.log(Error)
            }
        });
    }
     //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    var form = $('#formParkFee');

    var tip = "请输入大于0的整数";

    function triggerTip(id){
        $("#" + id).next(".help-block").html(tip).show();
    }

    // 新增、编辑
    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            
            var PaymentSupportTypes = [];
            if (formData.IsHaveScore == 'on') {
                PaymentSupportTypes.push(2);
            }
            if (formData.IsHaveCoupon == 'on') {
                PaymentSupportTypes.push(1);
            }
            //$("input[name='PaymentSupportTypes']:checked").each(function () {
            //    PaymentSupportTypes.push($(this).val());
            //});
            formData.PaymentSupportTypes = PaymentSupportTypes;

            //是否开启整数扣减
            formData.IsOpenBonusUnit = $("input[name='IsOpenBonusUnit']:checked").length > 0 ? true : false;

            //项目补贴
            var MallAllowances = [];
            $("input[name='MallAllowanceTarget']:checked").each(function () {
                var MallAllowance = {};
                $this = $(this);
                $parent = $this.parents('.allowances');
                MallAllowance.MallAllowanceTarget = $this.val();
                MallAllowance.MallAllowanceType = $parent.find("input[name=\"" + $this.val() + "MallAllowanceType\"]:checked").val();
                MallAllowance.MallAllowanceAmount = parseInt(parseFloat($parent.find("input[name='MallAllowanceAmount']").val()) * 100);
                MallAllowance.MallAllowanceTime = $parent.find("input[name='MallAllowanceTime']").val();
                MallAllowances.push(MallAllowance);
            });
            formData.MallAllowances = MallAllowances;

            if (formData.IsHaveMallAllowance == 'on')
                formData.IsHaveMallAllowance = true;
            else
                formData.IsHaveMallAllowance = false;
            formData.MallAllowanceIsIntellegent = formData.MallAllowanceIsIntellegent == 'on'

            if (formData.IsAccessPC == 'on')
                formData.IsAccessPC = true;
            else
                formData.IsAccessPC = false;

            //第三方优惠
            if (formData.IsHaveThirdPrivilege == 'on')
                formData.IsHaveThirdPrivilege = true;
            else
                formData.IsHaveThirdPrivilege = false;

            //用户端描述文字
            formData.ThirdPrivilegeDescribe = $("#ThirdPrivilegeDescribe").val();

            //会员权益
            var MemberRights = [];
            $("div .memberRight").each(function () {
                var memberRight = {};
                $this = $(this);
                var level = $this.find(".memberLevel").text().trim();
                var rightType = $this.find("input[name='" + level + "_MemberRight" + "']:checked").val();
                var memberAmount = $this.find("input[name='" + level + "_MemberRightAmount" + "']").val();
                var memberTime = $this.find("input[name='" + level + "_MemberRightTime" + "']").val();
                var CardTypeID = $this.find(".memberLevel").attr("data-id").trim();;

                memberRight.CardTypeID = CardTypeID;
                memberRight.MemberLevel = level;
                memberRight.RightType = rightType;
                memberRight.MemberTime = memberTime;
                memberRight.MemberAmount = parseFloat(memberAmount) * 100;
                MemberRights.push(memberRight);
            });
            formData.MemberRights = MemberRights;
            formData.MemberRightsIsIntellegent = formData.MemberRightsIsIntellegent == 'on'

            //付费会员权益
            var PaidMemberRight = null;
            $(".js_PaidMemberRight").each(function () {
                var PaidmemberRight = {};
                $this = $(this);
                var rightType = $this.find("input[name='PaidMemberRight']:checked").val();
                var memberAmount = $this.find("input[name='PaidMemberRight_Amount']").val();
                var memberTime = $this.find("input[name='PaidMemberRight_Time']").val();

                PaidmemberRight.MemberLevel = 0;
                PaidmemberRight.RightType = rightType;
                PaidmemberRight.MemberTime = memberTime;
                PaidmemberRight.MemberAmount = parseFloat(memberAmount) * 100;
                PaidMemberRight = PaidmemberRight;
            });
            formData.PaidMemberRight = PaidMemberRight;
            formData.PaidMemberIsIntellegent = formData.PaidMemberIsIntellegent == 'on'

            formData.OfflineDeductionTypes = formData.OfflineDeductionTypes != undefined ? formData.OfflineDeductionTypes.split(',') : null;
            formData.DeduContent = $("#DeduContent").val();

            //券规则配置
            formData.CouponLimitType = $("input[name='CouponLimitType']:checked").val();
            if (formData.CouponLimitType == 1) {//每日最多使用
                if (!checkRate(formData.CouponUseNumber)) {
                    triggerTip("CouponUseNumber");
                    App.unblockUI(pageContent);
                    return;
                }
            } else if (formData.CouponLimitType == 2) {//每次最多
                if (!checkRate(formData.CouponUseNumberEveryTime)) {
                    triggerTip("CouponUseNumberEveryTime");
                    App.unblockUI(pageContent);
                    return;
                }
            }
            formData.CouponIsIntellegent = formData.CouponIsIntellegent == 'on'
            formData.CouponCanExceed = formData.CouponIsIntellegent ? formData.CouponCanExceed == 'on' : false

            //积分智选，0元限制
            formData.BonusIsIntellegent = formData.BonusIsIntellegent == 'on'
            formData.BonusZeroLimit = formData.BonusZeroLimit == 'on'

            var purchaseData = {
                ID: $("#parkPurchaseBenefitID").val(),
                isHavePurchase: true,
                DeductionUnit: $("input[name=DeductionUnit]:checked").val(),
                PurchaseBenefitItems: []
            };

            //消费优惠
            if (formData.IsHaveparkPurchaseBenefit == 'on')
                purchaseData.isHavePurchase = true;
            else
                purchaseData.isHavePurchase = false;

            $("div[name^=purchaseModal]").each(function (index, obj) {
                var carindex = $(obj).attr("data-index");
                var upper = $(obj).find("input[name=UpperLimitByDay" + carindex + "]:checked").val();
                var UpperLimitByDay = 0;
                if (upper == 1) {
                    UpperLimitByDay = $(obj).find("input[name=UpperLimitByDay]").val();
                }
                var PurchaseBenefitItem = {
                    MemberID: $(obj).attr("data-id"),
                    MemberLevel: $(obj).attr("data-level"),
                    UpperLimitByDay: UpperLimitByDay,
                    purchaseBenefitRatio:[]
                };
                $(obj).find(".js-p-item").each(function(index_item, obj_item){
                    var PurchaseLevel = $(obj_item).find("[name=PurchaseLevel]").val();
                    var Discount = $(obj_item).find("[name=Discount]").val();
                    if (PurchaseLevel != "" && PurchaseLevel != "0" && Discount != "" && Discount != "0") {
                        var purchaseBenefitRatio = {
                            PurchaseLevel: PurchaseLevel,
                            Discount: Discount
                        }
                        PurchaseBenefitItem.purchaseBenefitRatio.push(purchaseBenefitRatio);
                    }
                });
                purchaseData.PurchaseBenefitItems.push(PurchaseBenefitItem);
            });


            var postData = {
                formData: JSON.stringify(formData),
                ids: $("#ids").val(),
                purchaseData:JSON.stringify(purchaseData)
            };
            console.log(postData);
            //console.log(formData);
            //console.log(purchaseData);
            //App.unblockUI(pageContent);
            //return true;
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/ParkExtend/DoEditParkFee"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res) {
                        App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                            //window.location.reload();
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
        //新版积分规则model 按钮操作
        $("#btn_insertRules").click(function () {
            getParkBonusRulesEdit(function () {
                ParkFeeEdit.intilParkBonusRulesEdit();
                $('#NewIsOpenBonusUnit-switch')['bootstrapSwitch']();
                $('#bonusRulesModal').modal();
            });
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

        //项目CRM优惠显示
        $("#IsHaveThirdPrivilege-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#divPrivilegeDescribe").show();
            } else {
                $("#divPrivilegeDescribe").hide();
            }
        });

        //项目补贴显示
        $("#IsHaveMallAllowance-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#displayMallAllowance").show();
            } else {
                $("#displayMallAllowance").hide();
            }
        });

        //积分抵扣显示
        $("#IsHaveScore-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#displayScore").show();
            } else {
                $("#displayScore").hide();
            }
        });

        //停车券显示
        $("#IsHaveCoupon-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#displayCoupon").show();
            } else {
                $("#displayCoupon").hide();
            }
        });

        //消费优惠显示
        $("#IsHaveparkPurchaseBenefit-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#displayParkPurchaseBenefit").show();
            } else {
                $("#displayParkPurchaseBenefit").hide();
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

        //停车券智选按钮事件
        $("#CouponIsIntellegent-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#CouponCanExceed-wrap").show();
            } else {
                $("#CouponCanExceed-wrap").hide();
            }
        });

        $(document).on("click",".radio-inline[name=DeductionUnit]", function () {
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
                //RegisterGuide: {
                //    required: true,
                //},
                //BonusConvertRules: {
                //    required: true,
                //    min: 0,
                //    number: true,
                //    digits:true,
                //},
                //CouponUseNumber: {
                //    required: true,
                //    min: 1,
                //    digits: true,
                //},
                //CouponUseNumberEveryTime: {
                //    required: true,
                //    min: 1,
                //    digits: true
                //},
                BonusConvertUnit: {
                    required: true,
                    min: 1,
                    digits: true
                },
                MallAllowanceAmount: {
                    required: true,
                    number: true
                },
                MallAllowanceTime: {
                    required: true,
                    digits: true
                },
                //BaseBonusConvertUnit: {
                //    required: true,
                //    number: true,
                //    digits: true,
                //    min: 1
                //},
                DelayTime: {
                    required: true,
                    digits: true
                },
            },

            messages: {
                //RegisterGuide: {
                //    required: "注册引导语不能为空",
                //},
                //BonusConvertRules: {
                //    required: "积分换算规则不能为空",
                //    min: "请输入大于0的整数",
                //    number: "请输入正确的格式",
                //    digits: "请输入大于0的整数"
                //},
                CouponUseNumber: {
                    required: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    digits: "请输入大于0的整数"
                },
                CouponUseNumberEveryTime: {
                    required: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    digits: "请输入大于0的整数"
                },
                BonusConvertUnit: {
                    required: "请输入大于0的整数",
                    min: "请输入大于0的整数",
                    digits: "请输入大于0的整数"
                },
                MallAllowanceAmount: {
                    required: "现金补贴不能为空",
                    number: "请输入正确的格式"
                },
                MallAllowanceTime: {
                    required: "免费停车时长不能为空",
                    digits: "请输入正确的格式"
                },
                //BaseBonusConvertUnit: {
                //    required: "积分兑换单位不能为空",
                //    number: "请输入大于0的整数",
                //    digits: "请输入大于0的整数",
                //    min: "请输入大于0的整数"
                //},
                DelayTime: {
                    required: "缴费后免计费离场时间不能为空",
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
            //勾选积分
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

        $("a[name^=purchase]").click(function () {
            var index = $(this).attr("data-index");
            $("#purchaseModal" + index).modal();
        });
        $(".js-purchase").click(function () {
            var index = $(this).attr("data-index");
            $("#purchaseModal" + index).modal('hide');
        });
        $(".js-purchase-save").click(function () {
            var index = $(this).attr("data-index");
            $("#purchaseModal" + index).modal('hide');
            var str = '';
            var levels = 0;
            $("#purchaseModal" + index).find(".js-p-item").each(function (index, obj) {
                if ($(obj).find("[name=PurchaseLevel]").val() != "" && $(obj).find("[name=Discount]").val() != "") {
                    levels++;
                }
            });
            var unit = $("input[name=DeductionUnit]:checked").val() == 0 ? "元" : "分钟";
            var mins = $("[name=UpperLimitByDay" + index + "]:checked").val() == 0 ? "无上限" : $("#purchaseModal" + index).find("[name=UpperLimitByDay]").val() + unit + "上限";
            str = levels + '档优惠配置，' + mins + '，点击编辑>';
            $("a[data-index=" + index + "][name=purchase1]").html(str);
        });
    }

    return {
        init: function () {
            handleEdit();
            getParkBonusRulesList();
            window.changeStatus = changeStatus;
            $(".mallallowances, .memberRights").on("blur", "input", function () {
                if ($(this).val() == '') $(this).val(0);
            });
        },
        getParkBonusRulesList: getParkBonusRulesList,
        intilParkBonusRulesEdit: intilParkBonusRulesEdit,
    };
}();