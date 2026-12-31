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
        if (formData.IsMemberRightsBindNeed == "on") {
            if (formData.MemberRightsBindNeedDesc.length > 10) {
                App.showTips("会员权益未绑定描述不能超过十个字！！！");
                return;
            }
        }
        if (formData.IsCouponBindNeed == "on") {
            if (formData.CouponBindNeedDesc.length > 10) {
                App.showTips("券未绑定描述不能超过十个字！！！");
                return;
            }
        }
        if (formData.IsBonusBindNeed == "on") {
            if (formData.BonusBindNeedDesc.length > 10) {
                App.showTips("积分未绑定描述不能超过十个字！！！");
                return;
            }
        }
        if (formData.IsBonusProBindNeed == "on") {
            if (formData.BonusProBindNeedDesc.length > 10) {
                App.showTips("积分Pro未绑定描述不能超过十个字！！！");
                return;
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

        $("#IsMemberRightsBindNeed-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-gname="IsMemberRightsBindNeed"]').show();
            } else {
                $('[data-gname="IsMemberRightsBindNeed"]').hide();
            }
        });

        $("#IsCouponBindNeed-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-gname="IsCouponBindNeed"]').show();
            } else {
                $('[data-gname="IsCouponBindNeed"]').hide();
            }
        });

        $("#IsBonusBindNeed-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-gname="IsBonusBindNeed"]').show();
            } else {
                $('[data-gname="IsBonusBindNeed"]').hide();
            }
        });

        $("#IsBonusProBindNeed-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $('[data-gname="IsBonusProBindNeed"]').show();
            } else {
                $('[data-gname="IsBonusProBindNeed"]').hide();
            }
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
            IsMemberRightsBindNeed: formData.IsMemberRightsBindNeed == "on",
            MemberRightsBindNeedDesc: formData.IsMemberRightsBindNeed == "on" ? formData.MemberRightsBindNeedDesc : "",
            IsCouponBindNeed: formData.IsCouponBindNeed == "on",
            CouponBindNeedDesc: formData.IsCouponBindNeed == "on" ? formData.CouponBindNeedDesc : "",
            IsBonusBindNeed: formData.IsBonusBindNeed == "on",
            BonusBindNeedDesc: formData.IsBonusBindNeed == "on" ? formData.BonusBindNeedDesc : "",
            IsBonusProBindNeed: formData.IsBonusProBindNeed == "on",
            BonusProBindNeedDesc: formData.IsBonusProBindNeed == "on" ? formData.BonusProBindNeedDesc : "",
        }
        
        var postDataT = {
            formData: JSON.stringify(postData)
        };
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountCore/BindRightsConfigSave"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.e == 'success') {
                    App.showTips( res.e == 'success'?"保存成功！":res.d.Err , 1500, function () {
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