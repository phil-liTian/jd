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
        return true;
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
            $("#OpenBEVConfig-switch").on("switch-change", function (e, data) {
                if (data.value) {
                    $("#OpenBEVConfig-display").show();
                } else {
                    $("#OpenBEVConfig-display").hide();
                }
            });
            $("#OpenHEVConfig-switch").on("switch-change", function (e, data) {
                if (data.value) {
                    $("#OpenHEVConfig-display").show();
                } else {
                    $("#OpenHEVConfig-display").hide();
                }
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

    //保存数据
    var saveData = function () {
        var formData = form.serializeObject();
        var pageContent = $('.form');
        App.blockUI(pageContent, false);
        console.log(formData)
        var postData = {
            ID: formData.ID,
            MallID: formData.MallID,
            ParkID: formData.ParkID,
            Status:1
        }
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
        }
        postData["IsIntellegent"] = formData.IsIntellegent == "on";
        var LimitType = $('[name="LimitType"]:checked').val()
        if (LimitType == 0) {
            postData["DailyPersonLimit"] = 0
            postData["PeriodLimit"] = 0
        } else if (LimitType == 1) {
            postData["DailyPersonLimit"] = formData.DailyPersonLimit
            postData["PeriodLimit"] = 0
        } else if (LimitType == 2) {
            postData["DailyPersonLimit"] = 0
            postData["PeriodLimit"] = formData.PeriodLimit
        }
        postData["LimitType"] = LimitType
        if (DateValidityType != 2 && LimitType == 2) {
            postData["LimitType"] = 0
            postData["PeriodLimit"] = 0
        }
        var evconfig = [];
        //开启纯电新能源
        if (formData["OpenBEVConfig"] == "on") {
            var BEVConfig = { CarType: 1 };
            BEVConfig.FreeTargetConfigs = [];
            //游客
            if ($('[name="BEVVisterConfig"]').prop("checked")) {
                var bevvisterobj = {};
                bevvisterobj.MallAllowanceType = formData.BEVVisterConfigAllowanceType;
                bevvisterobj.FreeTarget = 0;
                bevvisterobj.FreeTime = formData.BEVVisterFreeTime;
                bevvisterobj.FreeAmount = formData.BEVVisterFreeAmount * 100;
                bevvisterobj.FreeFrequency = formData.BEVVisterFreeFrequency;
                BEVConfig.FreeTargetConfigs.push(bevvisterobj);
               
            }
            //注册会员
            if ($('[name="BEVMemberConfig"]').prop("checked")) {
                var bevmemberobj = {};
                bevmemberobj.MallAllowanceType = formData.BEVMemberConfigAllowanceType;
                bevmemberobj.FreeTarget = 1;
                bevmemberobj.FreeTime = formData.BEVMemberFreeTime;
                bevmemberobj.FreeAmount = formData.BEVMemberFreeAmount * 100;
                bevmemberobj.FreeFrequency = formData.BEVMemberFreeFrequency;
                BEVConfig.FreeTargetConfigs.push(bevmemberobj);
            }
            evconfig.push(BEVConfig);
        }
        //开启混动电新能源
        if (formData["OpenHEVConfig"] == "on") {

            var HEVConfig = { CarType: 2 };
            HEVConfig.FreeTargetConfigs = [];
            //游客
            if ($('[name="HEVVisterConfig"]').prop("checked")) {
                var hevvisterobj = {};
                hevvisterobj.MallAllowanceType = formData.HEVVisterConfigAllowanceType;
                hevvisterobj.FreeTarget = 0;
                hevvisterobj.FreeTime = formData.HEVVisterFreeTime;
                hevvisterobj.FreeAmount = formData.HEVVisterFreeAmount * 100;
                hevvisterobj.FreeFrequency = formData.HEVVisterFreeFrequency;
                HEVConfig.FreeTargetConfigs.push(hevvisterobj);

            }
            //注册会员
            if ($('[name="HEVMemberConfig"]').prop("checked")) {
                var hevmemberobj = {};
                hevmemberobj.MallAllowanceType = formData.HEVMemberConfigAllowanceType;
                hevmemberobj.FreeTarget = 1;
                hevmemberobj.FreeTime = formData.HEVMemberFreeTime;
                hevmemberobj.FreeAmount = formData.HEVMemberFreeAmount * 100;
                hevmemberobj.FreeFrequency = formData.HEVMemberFreeFrequency;
                HEVConfig.FreeTargetConfigs.push(hevmemberobj);
            }
            evconfig.push(HEVConfig);
        }
        postData.EVConfig = evconfig;
        var postDataT = {
            formData: JSON.stringify(postData)
        };
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/SaveEVRights"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.e == 'success') {
                    App.showTips( "保存成功！" , 1500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List" + location.search);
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


    //日期判断
    function DateDiff(startDate, endDate) {
        if (startDate == "" || endDate == "") {
            alert("请选择订单时间!");
            return 0;//表示结束日
        }
        var startTime = (new Date(startDate)).getTime();//传过来的开始时间转换为毫秒
        var endTime = (new Date(endDate)).getTime()

        if (endTime < startTime) {
            alert("结束日期不能小于开始日期!");
            return 0;//表示结束日期不能小于开始日期
        }
        return 2;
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
            dateTime();
        }
    };
}();