var ShopReductionFactory = function () {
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
        // 优惠前端显示名称
        var DiscountName = $("#DiscountName").val();
        if (DiscountName != "" && getLength(DiscountName) > 20) {
            errMsg = "优惠前端显示名称最长不超过10个中文字";
            return false;
        }
        // 随机立减规则
        var $items = $(".rule-item")
        var len = $items.length
        for (var i = 0; i < len; i++) {
            var $this = $items.eq(i)
            var val = $this.find(".form-control-input2").eq(0).val()
            var valMin = $this.find(".form-control-input2").eq(1).val()
            var valMax = $this.find(".form-control-input2").eq(2).val()
            if (val == "" || valMin == "" || valMax == "") {
                errMsg = "请正确输入随机立减规则的数值";
                flag = false
                break
            } else if (valMin * 100 > valMax * 100) {
                errMsg = "随机立减规则" + (i + 1) + "立减区间最小值与最大值不符";
                flag = false
            } else if (val * 100 < valMin * 100) {
                errMsg = "随机立减规则" + i + "预算不能小于最小值";
                flag = false
            }
        }
        if (!flag) {
            return flag
        }

        // 优惠可享频率
        var LimitType = formData.LimitType == null ? 0 : formData.LimitType
        var DailyPersonLimit = formData.DailyPersonLimit == null ? 0 : formData.DailyPersonLimit
        var PeriodLimit = formData.PeriodLimit == null ? 0 : formData.PeriodLimit
        if (LimitType == 1 && DailyPersonLimit == 0) {
            errMsg = "请正确输入优惠可享频率每人/天次数";
            return false;
        } else if (DateValidityType == 2 && LimitType == 2 && PeriodLimit == 0) {
            errMsg = "请正确输入优惠可享频率活动期间次数";
            return false;
        }
        return flag;
    }

    //初始化数据
    var handleEdit = function () {

        $(document).on("click", ".js-add", function () {
            var $this = $(this),
                $item = $(".rule-group"),
                indexValue = $item.find(".rule-item").length + 1
                ;
            if (indexValue > 10) {
                return
            }
            var temp = doT.template($("#ruleitem").html());
            var dataInter = {
                "index": indexValue,
                "name": "随机立减规则" + indexValue,
                "hasUsed": 0
            };
            $item.append(temp(dataInter));
        });

        $(document).on("click", ".js-del", function () {
            var $this = $(this), $item = $this.closest(".rule-item");
            $item.remove();
            var length = $(".js-del").length;
            for (var i = 0; i < length; i++) {
                var $itemN = $(".js-del").eq(i);
                $itemN.prev().html("随机立减规则" + (i + 1))
            }
        });

        $(document).ready(function () {
            
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }
    // 重置信息保存
    var saveRestInfo = function () {
        var type = $("#resettype").val()
        if (type == '') {
            return
        }
        let postData = {
            mallID: $('#mallID').val(),
            EditTimeType: type
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/ReductionFactoryResetSave?mallID=" + $('#mallID').val()),
            success: function (res) {
                if (res) {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        location.reload()
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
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
            DiscountName: formData.DiscountName
        }
        //var IsSendByOther = $('input[type=checkbox][name="IsSendByOther"]:checked').val() == "IsSendByOther"
        var IsSendByOther = formData.IsSendByOther == "on";
        postData["IsSendByOther"] = IsSendByOther
        postData["Desc"] = formData.Desc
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
        //if (IsSendByOther) {
        //    postData["LimitType"] = 0
        //    postData["DailyPersonLimit"] = 0
        //    postData["PeriodLimit"] = 0
        //    postData["UseType"] = 0
        //} else {
        //    var LimitType = $('[name="LimitType"]:checked').val()
        //    if (LimitType == 0) {
        //        postData["DailyPersonLimit"] = 0
        //        postData["PeriodLimit"] = 0
        //    } else if (LimitType == 1) {
        //        postData["DailyPersonLimit"] = formData.DailyPersonLimit
        //        postData["PeriodLimit"] = 0
        //    } else if (LimitType == 1) {
        //        postData["DailyPersonLimit"] = 0
        //        postData["PeriodLimit"] = formData.PeriodLimit
        //    }
        //    postData["LimitType"] = LimitType
        //    postData["UseType"] = $('[name="UseType"]:checked').val()
        //}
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
        postData["UseType"] = $('[name="UseType"]:checked').val()
        // 立减区间
        var $items = $(".rule-item")
        var len = $items.length
        var RandomItemList = []
        for (var i = 0; i < len; i++) {
            var $this = $items.eq(i)
            var id = $this.attr("data-id")
            var val = $this.find(".form-control-input2").eq(0).val()
            var valMin = $this.find(".form-control-input2").eq(1).val()
            var valMax = $this.find(".form-control-input2").eq(2).val()
            var itemT = {
                ID: id,
                MallID: formData.MallID,
                Budget: signFigures(val * 100),
                BugdegMin: signFigures(valMin * 100),
                BugdegMax: signFigures(valMax * 100),
            }
            RandomItemList.push(itemT)
        }
        postData["RandomItemList"] = RandomItemList
        console.log(postData)
        var postDataT = {
            formData: JSON.stringify(postData)
        };
        $.ajax({
            type: "POST",
            data: postDataT,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/ReductionFactorySave?mallID=" + $('#mallID').val()),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res) {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/list" + location.search);
                    });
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
        $('#TimeRange').daterangepicker({
            //"autoUpdateInput": false,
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
            }, //起止时间的最大间隔
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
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
        //if (parseInt(Math.abs(startTime - endTime) / 1000 / 60 / 60 / 24) > 92) {
        //    alert("订单时长查询条件最长仅支持92天跨度的时间段，请更改后重新查询!");
        //    return 1;//大于15天不允许查询
        //}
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

    var getBoxCheck = function (id) {
        var $inputs = $(".checkbox-list .checkbox-inline input");
        var textValue = "";
        $inputs.each(function (index, item) {
            var $this = $(this);
            if ($this.prop("checked")) {
                textValue += $this.val() + (",");
            }
        });
        $('#' + id).val((textValue == "") ? "" : textValue.substring(0, textValue.length - 1));
    }

    var goto = function () {

    }

    var orderExport = function () {
        var rqData = "mallID=" + $("#mallID").val();
        rqData += "&operateTimeStart=" + ($("#TimeRange").val().split('~')[0] || '');
        rqData += "&operateTimeEnd=" + ($("#TimeRange").val().split('~')[1] || '');
        rqData += "&fundInOutNo=" + $.trim($("#FundInOutNo").val());
        rqData += "&operationIdentityT=" + $.trim($("#OperationIdentity").val());
        rqData += "&shopID=" + ($.trim($("#ShopID").val()) == "" ? 0 : $.trim($("#ShopID").val()));
        rqData += "&plateNo=" + $.trim($("#PlateNo").val());
        rqData += "&orderTradeNo=" + $("#OrderTradeNo").val();
        rqData += "&name=" + $("#Operator").val();
        rqData += "&operateTypesT=" + $("#OperateTypes").val();

        // location.href = mpGlobalUtils.createRequestPath("/DiscountManage/ShopReductionOrderExport?" + rqData);
        
        // TODO: 导出数据
        function getParamsId(url) {
            var urlStr = url;
            var match2 = urlStr.match(/[?&]id=([^&]+)/);
            var id = match2 ? decodeURIComponent(match2[1]) : null;
            return id;
        }
        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/ShopReductionOrderExport"),
            success: function (res) {
                if (res && res.m === 1) {
                     App.showTips("已经开始下载，请去下载中心查看详情", 2500, function () {
                        var id = getParamsId(res.d.Redirect);
                        location.href = mpGlobalUtils.createPageRoutePath("/OrderExport/ExportTaskList?") + "mallID=" + $("#mallID").val() + "&groupId=" + Menu.groupID() + (id? '&id=' + id : '');
                     });
                }
            },
            error: function (res) {}
        });
    }

    //下载列表页
    var exportList = function () {
        location.href = mpGlobalUtils.createPageRoutePath("/OrderExport/ExportTaskList?" + "mallID=" + $("#mallID").val());
    }

    //查询列表
    var getList = function (pageIndex) {
        if (DateDiff($("#TimeRange").val().split('~')[0], $("#TimeRange").val().split('~')[1]) != 2)
            return;

        $('#btnSearch').attr("disabled", "disabled");
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val() - 0,
            fundInOutNo: $.trim($("#FundInOutNo").val()),
            operateTimeStart: $("#TimeRange").val().split('~')[0],
            operateTimeEnd: $("#TimeRange").val().split('~')[1],
            operationIdentityT: $.trim($("#OperationIdentity").val()) - 0,
            shopID: $.trim($("#ShopID").val()) == "" ? 0 : $.trim($("#ShopID").val()),
            plateNo: $.trim($("#PlateNo").val()),
            orderTradeNo: $.trim($("#OrderTradeNo").val()),           
            name: $.trim($("#Operator").val()),
            operateTypesT: $.trim($("#OperateTypes").val()),
            jsFunc: "ShopReductionFactory.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize, // ($("#pageSize_wrap").val() || 20)//App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/ShopReductionFactoryList"),
            success: function (res) {
                $('#btnSearch').removeAttr("disabled");
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    // 计算总金额
                    var totalMoney = 0;
                    // 枚举
                    var enumData = {
                        OperateType: {
                            Increase: 1,
                            Decrease: 2,
                            Grant: 3,
                            Overdue: 4,
                            FailBack: 5,
                        },
                        OperateTypeDesc: {
                            1: '增加额度',
                            2: '减少额度',
                            3: '发放减免',
                            4: '过期退回',
                            5: '缴费失败退回',
                        },
                        OperationIdentityDesc: {
                            1: '商户',
                            2: '项目',
                        }
                    }
                    if (res.d.List && res.d.List.length > 0) {
                        res.d.List.forEach(function(item) {
                            if (item.OperateType == enumData.OperateType.Increase || item.OperateType == enumData.OperateType.Overdue || item.OperateType == enumData.OperateType.FailBack) {
                                totalMoney += item.Amount;
                            } else if (item.OperateType == enumData.OperateType.Decrease || item.OperateType == enumData.OperateType.Grant) {
                                totalMoney -= item.Amount;
                            }
                            item.OperationIdentityDesc = enumData.OperationIdentityDesc[item.OperationIdentity];
                            item.OperateTypeDesc = enumData.OperateTypeDesc[item.OperateType];
                        });
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            list: res.d.List || [],
                            totalMoney: totalMoney,
                        },
                    });
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount,
                        className: "pagination",
                        ajaxProviderFormat: "ShopReductionFactory.getList({0})"
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
                $('#btnSearch').removeAttr("disabled");
            }
        });
    }

    return {
        init: function () {
            handleEdit();
            dateTime();   
            getList();
        },
        exportList: exportList,
        getBoxCheck: getBoxCheck,
        orderExport: orderExport,
        goto: goto,
        getList: getList
    };
}();