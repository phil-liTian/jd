var Edit = function () {
    var form = $('#formLJ');
    var errMsg = "";
    var isSave = true;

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

    //新版积分编辑页
    var getParkBonusRulesEdit = function () {
        $.ajax({
            type: "POST",
            data: "",
            url: mpGlobalUtils.createRequestPath("/DiscountCore/XHJParkBonusRulesEdit"),
            success: function (res) {
                if (res != null && res != "") {
                    $('#bonusRulesEdit').html(res);
                }
            },
            error: function (res) {
            }
        });
    };

    //获取分页列表
    var getParkBonusRulesList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            jsFunc: "Edit.getParkBonusRulesList",
            ids: $("#parkID").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/XHJParkBonusRulesView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // $('#divList').html(res);

                    var data = res.d
                    const mockData = {
                        parkBonusRulesList: data.List,
                        pageIndex: data.PageIndex,
                        pageSize: data.PageSize,
                        totalCount: data.Total,
                        hasMallParkEditPermission: window.checkPermission && window.checkPermission(['MallParkEdit']),
                        StatusCss: {
                            '0' : 'label-warning',
                            '1' : 'label-success',
                            '-1' : 'label-danger',
                        },
                        StatusDict: {
                            '0' : '冻结',
                            '1' : '正常',
                            '-1' : '删除',
                        },
                        BonusConvertTimeDict: {
                            4: '全部时段',   // AllTime
                            1: '节假日',     // Holiday
                            0: '固定时段',   // PlanTime
                            3: '周末',       // Weekend
                            2: '工作日'      // Workday
                        }
                    }
                    // 渲染页面
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: mockData,
                    })

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: mockData.pageIndex,
                        pageSize: mockData.pageSize,
                        totalPageCount: mockData.totalCount,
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

    //初始化新版积分编辑页
    var intilParkBonusRulesEdit = function () {
        $("#BonusConvertTimeType").click(function () {
            //读取库里的数据（禁止选项）
            $.ajax({
                type: "POST",
                data: { ids: $("#parkId").val() },
                url: mpGlobalUtils.createRequestPath("/ParkExtend/GetTimeTypeList"),
                success: function (res) {
                    if (res != "" && res != null) {
                        if ($.inArray(0, res) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(2)").attr("disabled", "disabled");
                        }
                        if ($.inArray(1, res) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(5)").attr("disabled", "disabled");
                        }
                        if ($.inArray(2, res) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(4)").attr("disabled", "disabled");
                        }
                        if ($.inArray(3, res) > -1) {
                            $("#BonusConvertTimeType").find("option:eq(3)").attr("disabled", "disabled");
                        }
                        if ($.inArray(4, res) > -1) {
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

    //初始化数据
    var handleEdit = function () {
        $(document).ready(function () {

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

            $("#btnSubmit").click(function () {
                if (isSave) {
                    if ($("#file_excel").data("uploadifive").queue.count === 0)
                        return App.showTips("请选择文件"),
                            !1;
                    $("#btnSubmit").removeClass("btn-primary").addClass("btn-lg").addClass("active").html("加载中...");
                    $("#divError").hide();
                    $("#divError span").eq(1).html("");
                    isSave = false;
                    $('#file_excel').data('uploadifive').settings.formData = {
                        "MallID": $("#mallID").val(),
                        "ParkID": $("#parkID").val(),
                        "dataType": 1
                    }; //动态更改formData的值
                    console.log("动态更改formData的值")
                    console.log($('#file_excel').data('uploadifive').settings.formData)
                    $("#file_excel").uploadifive("upload")
                } else {
                    return App.showTips("请选择文件!")
                }
                return !0
            })


            $("#btnBlankList").click(function () {
                var MallID = $("#mallID").val();
                var ParkID = $("#parkID").val();
                var dataType = 1;
                var linkAddress = "/DiscountCore/XHJBlankRecord?MallID=" + MallID + "&ParkID=" + ParkID + "&dataType=" + dataType + "&groupID=6";
                window.open(linkAddress, "_blank");
            });
        });
        //保存数据
        $('#btnSave').click(function () {
            saveData();
        });
        //保存数据
        $('#btnSaveLimit').click(function () {
            saveLimitData();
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
            "ids": $("#parkID").val(),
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
                if (res != null && res != "") {
                    if (res.success) {
                        if (callback) callback();
                    }
                }
            },
            error: function (res) {
                console.log(Error)
            }
        });
    }
     //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/

    var regNum = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/;

    var form = $('#form');

    //保存数据
    var saveData = function () {

        var formData = form.serializeObject();
        var pageContent = $('#form');
        App.blockUI(pageContent, false);

        //规则配置
        var postData = {}
        postData.MallID = formData.MallID;
        postData.ParkID = formData.ParkID;
        postData.ID = formData.ID;

        //积分智选，0元限制
        postData.BonusIsIntellegent = formData.BonusIsIntellegent == 'on'
        postData.BonusZeroLimit = formData.BonusZeroLimit == 'on'

        // 可用卡等级
        var CardLimitList = [];
        $("input[name='CardLimitList']:checked").each(function () {
            var CardLimitItem = {};
            $this = $(this);
            var cardId = $this.attr('data-cardId');
            var cardName = $this.attr('data-cardName');
            CardLimitItem.CardTypeID = cardId;
            CardLimitItem.MemberLevel = cardName;
            CardLimitList.push(CardLimitItem);
        });
        postData.CardLimitList = CardLimitList;

        // 绑定频率
        postData.LimitType = formData.LimitType;
        // 使用次数
        postData.LimitMemberType = formData.LimitMemberType;
        postData.LimitMemberCount = 0;
        if (postData.LimitMemberType == 1) {
            postData.LimitMemberCount = formData.LimitMemberCount;
        }

        var postDataT = {
            formData: JSON.stringify(postData)
        };
        //return;
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/XHJBonusRightSetSave"),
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

    var InitUploadifyH5 = function () {
        $("#file_excel").uploadifive({
            'auto': false,
            'multi': false,
            'buttonText': "导入手机号",
            'fileType': [
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "application/vnd.ms-excel"
            ], // "*.xlsx;*.xls;*.csv;",
            'width': 90,
            'height': 34,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            //'uploadScript': "/DiscountCore/UploadExcelMobile?MallID=" + mallId + "&ParkID" + parkId + "&dataType=0",
            'uploadScript': "/DiscountCore/UploadExcelMobile",
            //'uploadLimit': 1,    //上传文件数
            'queueSizeLimit': 1, //一次可以在队列中拥有的最大文件数
            'overrideEvents': ['onDialogClose', 'onError'],    //onDialogClose 取消自带的错误提示
            'onSelect': function (file) {
                $('#divError').hide();
                $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                if ($('#file_excel').data('uploadifive').queue.errors > 0) {
                    $('#file_excel').data('uploadifive').queue = { "count": 0, "selected": 0, "replaced": 0, "errors": 0, "queued": 0, "cancelled": 0 };
                    $("#file_picture_queueID").html('');
                }

            },
            'onUpload': function (file) {

                if (file === 0) {
                    App.showTips("请选择文件！");
                    isSave = true;
                    $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
                    return false;
                }
            },
            'onProgress': function () {
                //$("#msg").show().text("文件上传中...");
                //var pageContent = $("#formInfo");
                //App.blockUI(pageContent, false);
            },
            'onError': function () {
                if (arguments[0] === "FORBIDDEN_FILE_TYPE") {
                    App.showTips("上传的文件格式有误");
                } else if (arguments[0] === "QUEUE_LIMIT_EXCEEDED") {
                    App.showTips("只能上传一个文件");
                }
            },
            'onUploadComplete': function (file, data, response) {
                if (data !== null) {
                    data = JSON.parse(data);
                    if (data.IsSuccess) {
                        $('#divError').show();
                        $("#divError span").eq(1).html("成功【" + data.err + "】");
                    }
                    else {
                        $('#divError').show();
                        $("#divError span").eq(1).html("失败【" + data.err + "】");
                    }
                }
                isSave = true;
                $("#btnSubmit").removeClass("btn-lg").removeClass("active").addClass("btn-primary").html("提交");
            }
        });
        var uploadstyle = " border: 1px solid #000;background: #FFF !important;color: #333 !important;border-color: #ccc !important;font-weight: normal;text-shadow: 0 0;";
        $("#uploadifive-file_excel").attr("style", $("#uploadifive-file_excel").attr("style") + uploadstyle);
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
    return {
        init: function () {
            handleEdit();
            window.changeStatus = changeStatus;
            getParkBonusRulesList();
        },
        getParkBonusRulesList: getParkBonusRulesList,
        intilParkBonusRulesEdit: intilParkBonusRulesEdit,
        InitUploadifyH5: InitUploadifyH5
    };
}();