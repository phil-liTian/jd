
var Edit = function () {
    var form = $('#formInfo');
    var pageContent = $('.portlet-body');

    //保存数据
    var postData = function () {
        if (ShopIDList == "") {
            App.showTips("请选择商户");
            return false;
        }
        
        if (form.validate().form()) {
            var formData = form.serializeObject();
            if (formData.ConsBonusOriginList != "" && formData.ConsBonusOriginList != undefined) {
                formData.ConsBonusOriginList = formData.ConsBonusOriginList.split(",");
            }
            var bonusStartTime = moment(formData.BonusStartTime);
            var bonusEndTime = moment(formData.BonusEndTime);
            if (bonusEndTime.diff(bonusStartTime,'day') > 400) {
                App.showTips("积分时间最大跨度不能超过400天！");
                return false;
            }
            if (!isNullOrEmpty(formData.ConsumeStartTime) && !isNullOrEmpty(formData.ConsumeEndTime)) {
                var consumeStartTime = moment(formData.ConsumeStartTime);
                var consumeEndTime = moment(formData.ConsumeEndTime);
                if (consumeEndTime.diff(consumeStartTime,'day') > 400) {
                    App.showTips("消费时间最大跨度不能超过400天！");
                    return false;
                }
            }
            delete formData.dll_Shop;
            attachShopList(formData);
            App.blockUI(pageContent, false);

            var postDataStr = JSON.stringify(formData);
            console.log('[消费积分审计任务编辑] 保存参数:', formData);
            MpService.ConsumeAudit.doTaskEdit({postData: postDataStr}).then(function(res) {
                App.unblockUI(pageContent);
                console.log('[消费积分审计任务编辑] 保存结果:', res);
                if (res.Code === 1) {
                    App.showTips("操作成功！", 1500, function () {
                        var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditTaskList?mallID=' + $('#MallID').val();
                        window.location.href = url;
                    });
                } else {
                    console.warn('[消费积分审计任务编辑] 保存失败:', res);
                    App.showTips(res.Message || '操作失败');
                }
            }).catch(function(err) {
                App.unblockUI(pageContent);
                console.error('[消费积分审计任务编辑] 保存异常:', err);
                App.showTips('操作失败，请重试！');
            });
        }else{
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', 'error')
        }
        return false;
    }
    // 判断最大金额是否大于等于最小金额
    jQuery.validator.addMethod("isGteMinAmount", function (value, element) {
        value = parseFloat(value);
        var minValue = $("#MinAmount").val();
        if (isNullOrEmpty(minValue)) {
            return true;
        }
        minValue = parseFloat(minValue);
        return this.optional(element) || value >= minValue;
    }, "请输入大于等于最小金额的值");
    // 判断最大积分是否大于等于最小积分
    jQuery.validator.addMethod("isGteMinBonus", function (value, element) {
        value = parseFloat(value);
        var minValue = $("#MinBonus").val();
        if (isNullOrEmpty(minValue)) {
            return true;
        }
        minValue = parseFloat(minValue);
        return this.optional(element) || value >= minValue;
    }, "请输入大于等于最小积分的值");
    //是否晚于当前日的前一天
    jQuery.validator.addMethod("IsltYesterDay", function (value, element) {
        if (isNullOrEmpty(value)) {
            return true;
        }
        var curDay = moment(moment().format("YYYY-MM-DD"));
        var days = moment(value).diff(curDay,'day');

        return this.optional(element) || days <=-1;
    }, "时间必须小于今天");
    //拓展验证方法
    jQuery.validator.addMethod("compareBonusTimeS", function (value, element, params) {
        var startTime = value;
        var endTime = $("#BonusEndTime").val();
        endTime = $.trim(endTime);
        if (endTime != "" && endTime != null) {
            return moment(endTime).valueOf() >= moment(startTime).valueOf();
        } else {
            return true;
        }
    }, "开始日期不能大于结束日期");

    jQuery.validator.addMethod("compareBonusTimeE", function (value, element, params) {
        var startTime = $("#BonusStartTime").val();
        startTime = $.trim(startTime);
        var endTime = value;
        if (startTime != "" && startTime != null) {
            return moment(endTime).valueOf() >= moment(startTime).valueOf();
        } else {
            return true;
        }
    }, "结束日期不能小于开始日期");
    //拓展验证方法
    jQuery.validator.addMethod("compareConsumeTimeS", function (value, element, params) {
        var startTime = value;
        var endTime = $("#ConsumeEndTime").val();
        endTime = $.trim(endTime);
        if (!isNullOrEmpty(startTime) && !isNullOrEmpty(endTime)) {
            return moment(endTime).valueOf() >= moment(startTime).valueOf();
        } else {
            return true;
        }
    }, "开始日期不能大于结束日期");

    jQuery.validator.addMethod("compareConsumeTimeE", function (value, element, params) {
        var startTime = $("#ConsumeStartTime").val();
        startTime = $.trim(startTime);
        var endTime = value;
        if (!isNullOrEmpty(startTime) && !isNullOrEmpty(endTime)) {
            return moment(endTime).valueOf() >= moment(startTime).valueOf();
        } else {
            return true;
        }
    }, "结束日期不能小于开始日期");
    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                TaskName: {
                    required: true,
                },
                AuditTargetPercentage: {
                    required: true,
                },
                BonusStartTime: {
                    required: true,
                    //compareBonusTimeS:true
                },
                BonusEndTime: {
                    required: true,
                    //compareBonusTimeE:true,
                    IsltYesterDay:true
                },
                ConsBonusOriginList: {
                    required: true,
                },
                MaxAmount: {
                    isGteMinAmount: true,
                },
                MaxBonus: {
                    isGteMinBonus: true,
                },
                ConsumeStartTime: {
                    //compareConsumeTimeS: true
                },
                ConsumeEndTime: {
                    IsltYesterDay: true,
                    //compareConsumeTimeE:true
                },
            },

            messages: {
                TaskName: {
                    required: "请输入任务名称",
                },
                AuditTargetPercentage: {
                    required: "请输入审计目标",
                },
                BonusStartTime: {
                    required: "请输入积分开始时间",
                    //compareBonusTimeS:"开始日期不能大于结束日期"
                },
                BonusEndTime: {
                    required: "请输入积分结束时间",
                    //compareBonusTimeE:"结束日期不能小于开始日期",
                    IsltYesterDay:"积分结束时间必须小于今天"
                },
                ConsBonusOriginList: {
                    required: "请选择积分渠道",
                },
                MaxAmount: {
                    isGteMinAmount: "请输入大于等于最小金额的值",
                },
                MaxBonus: {
                    isGteMinBonus: "请输入大于等于最小积分的值",
                },
                ConsumeStartTime: {
                    //compareConsumeTimeS:"开始日期不能大于结束日期"
                },
                ConsumeEndTime: {
                    //compareConsumeTimeE:"结束日期不能小于开始日期",
                    IsltYesterDay: "消费结束时间必须小于今天"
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

        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    //startDate: new Date(),
        //    //forceParse: false,
        //    language: 'cn'
        //});

        $("#bonusStartTime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        }).on("click", function (ev) {
            if ($("#BonusEndTime").val() != "") {
                //var endDate = new Date($("#BonusEndTime").val());
                //var cEndDate = endDate.setDate(endDate.getDate() - 1);
                //var lastEndDate = new Date(cEndDate).Format("yyyy-MM-dd");
                //$("#bonusStartTime").datepicker("setEndDate", lastEndDate);
                var endDate = new Date($("#BonusEndTime").val()).Format("yyyy-MM-dd");
                $("#bonusStartTime").datepicker("setEndDate", endDate);
            } else {
                $("#bonusStartTime").datepicker("setEndDate", "");
            }
        });

        $("#bonusEndTime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        }).on("click", function (ev) {
            if ($("#BonusStartTime").val() != "") {
                //var startDate = new Date($("#BonusStartTime").val());
                //var cStartDate = startDate.setDate(startDate.getDate() + 1);
                //var lastStartDate = new Date(cStartDate).Format("yyyy-MM-dd");
                //$("#bonusEndTime").datepicker("setStartDate", lastStartDate);
                var startDate = new Date($("#BonusStartTime").val()).Format("yyyy-MM-dd");
                $("#bonusEndTime").datepicker("setStartDate", startDate);
            } else {
                $("#bonusEndTime").datepicker("setStartDate", "");
            }
        });

        $("#consumeStartTime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        }).on("click", function (ev) {
            if ($("#ConsumeEndTime").val() != "") {
                //var endDate = new Date($("#ConsumeEndTime").val());
                //var cEndDate = endDate.setDate(endDate.getDate() - 1);
                //var lastEndDate = new Date(cEndDate).Format("yyyy-MM-dd");
                //$("#consumeStartTime").datepicker("setEndDate", lastEndDate);
                var endDate = new Date($("#ConsumeEndTime").val()).Format("yyyy-MM-dd");
                $("#consumeStartTime").datepicker("setEndDate", endDate);
            } else {
                $("#consumeStartTime").datepicker("setEndDate", "");
            }
        });

        $("#consumeEndTime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        }).on("click", function (ev) {
            if ($("#ConsumeStartTime").val() != "") {
                //var startDate = new Date($("#ConsumeStartTime").val());
                //var cStartDate = startDate.setDate(startDate.getDate() + 1);
                //var lastStartDate = new Date(cStartDate).Format("yyyy-MM-dd");
                //$("#consumeEndTime").datepicker("setStartDate", lastStartDate);
                var startDate = new Date($("#ConsumeStartTime").val()).Format("yyyy-MM-dd");
                $("#consumeEndTime").datepicker("setStartDate", startDate);
            } else {
                $("#consumeEndTime").datepicker("setStartDate", "");
            }
        });

        $("#AuditTargetPercentage").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#AuditTargetPercentage').rules("add", { max: 100, min: 0.01, messages: { max: "最大100%", min: "输入值必须大于0" } });
        $("#MaxAmount").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#MaxAmount').rules("add", { min: 0, max: 999999999, messages: { min: "输入值必须大于等于0", max: "输入值必须小于等于999999999" } });
        $("#MinAmount").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#MinAmount').rules("add", { min: 0, max: 999999999, messages: { min: "输入值必须大于等于0", max: "输入值必须小于等于999999999" } });
        $("#MaxBonus").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#MaxBonus').rules("add", { min: 0, max: 9999999999, messages: { min: "输入值必须大于等于0", max: "输入值必须小于等于9999999999" } });
        $("#MinBonus").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#MinBonus').rules("add", { min: 0, max: 9999999999, messages: { min: "输入值必须大于等于0", max: "输入值必须小于等于9999999999" } });
        $('#btnSave').click(function () {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', 11)
            postData();
        });

        //取消按钮
        $('#btnCancel').click(function () {
            var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditTaskList?mallID=' + $('#MallID').val();
            window.location.href = url;
        });

        $("#BonusStartTime").change(function () {
            if ($(this).valid()) {
                $("#BonusEndTime").valid();
            }
        })

        $("#BonusEndTime").change(function () {
            if ($(this).valid()) {
                $("#BonusStartTime").valid();
            }
        });
        $("#ConsumeStartTime").change(function () {
            if ($(this).valid()) {
                $("#ConsumeEndTime").valid();
            }
        })

        $("#ConsumeEndTime").change(function () {
            if ($(this).valid()) {
                $("#ConsumeStartTime").valid();
            }
        });
    }

    //已选择商户ID集合
    var ShopIDList = "";
    //商户集合
    var ShopList = {};
    //加载商户数据
    // MpService 中缺少此接口（ConsumeBonusAuditShopList），暂时保留 $.ajax 调用
    var LoadShop = function (isAsync, JoinShopList, isFirst) {

        //判断是否已经加载过商户数据
        //if (jQuery.isEmptyObject(ShopList)) {
        var PostData = {};
        PostData.id = $("#ID").val();
        PostData.mallID = $("#MallID").val();
        console.log('[消费积分审计任务编辑] 加载商户参数:', PostData);
        $.ajax({
            type: "Post",
            data: PostData,
            async: isAsync,//同步
            url: "/ConsumeAudit/consumeBonusAuditShopList",
            success: function (res) {
                console.log('[消费积分审计任务编辑] 商户数据返回:', res);
                //判断是否获取成功
                if (res.Success) {
                    var html = "";
                    //是否选中
                    var isCheck = false;
                    console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
                    ShopList = res.Data;
                    if (isFirst == true) {
                        ShopIDList = res.Data3;
                    }
                    JoinShopList = eval('[' + ShopIDList + ']');
                    ShopIDList = "";
                
                    //循环组装数据 - 从商户数据中提取分类（去重）
                    var categoryMap = {};
                    $(ShopList).each(function (idx, shopItem) {
                        if (shopItem.Mct && shopItem.Mct.Id) {
                            categoryMap[shopItem.Mct.Id] = shopItem.Mct.Name;
                        }
                    });
                    
                    $.each(categoryMap, function (categoryId, categoryName) {
                        html += "<optgroup label='" + categoryId + "' text='" + categoryName + "'>";
                        $(ShopList).each(function (index2, item2) {
                            if (item2.Mct && item2.Mct.Id == categoryId) {
                                //判断是否为修改时的初始化
                                if (jQuery.isEmptyObject(JoinShopList)) {
                                    html += "<option value='" + item2.Id + "'>" + item2.Name + "</option>";
                                } else {
                                    //判断当前商户是否为已经选择过的

                                    $(JoinShopList).each(function (index3, item3Id) {
                                        if (item3Id == item2.Id) {
                                            isCheck = true;
                                            ShopIDList += item3Id + ",";
                                        }
                                    });
                                    //判断当前商户是否需要设置为选中状态
                                    if (isCheck) {
                                        html += "<option value='" + item2.Id + "' selected>" + item2.Name + "</option>";
                                        isCheck = false;
                                    } else {
                                        html += "<option value='" + item2.Id + "'>" + item2.Name + "</option>";
                                    }
                                }
                            }
                        });
                        html += "</optgroup>";
                    });
                    $("#dll_Shop").html(html);
                    //初始化商户选择控件
                    //$('#dll_Shop').empty();
                    $('#dll_Shop').multiSelect({
                        selectableOptgroup: true,
                        selectableHeader: "<lable class='control-label'>未选择商户</lable><input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        selectionHeader: "<lable class='control-label'>已选择商户</lable><input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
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
                            ShopIDList += t + ",";
                            //ShopVerification();
                        },
                        afterDeselect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            //取得商户ID，移出集合
                            //ShopIDList = ShopIDList.replace(t + ",", "");原方法在批量移除时，如果次序不一致就会无法替换
                            $.each(t, function (i, value) {
                                ShopIDList = ShopIDList.replace(value + ",", "");
                            })
                            //ShopVerification();
                        }
                    });
                    //$('#dll_Shop').val(eval('['+ShopIDList+']'));
                    $('#dll_Shop').multiSelect("refresh");
                    //$('#dll_Shop').multiSelect("select");
                    if (PostData.id > 0) {
                        $("#ms-dll_Shop input").attr("disabled", "disabled");
                        $("#ms-dll_Shop ul li").addClass("disabled").removeClass("ms-selected");
                    }
                } else {
                    console.warn('[消费积分审计任务编辑] 商户数据加载失败:', res);
                    alert("获取商户数据失败");
                }
            },
            error: function (res) {
                console.error('[消费积分审计任务编辑] 商户数据请求异常:', res);
                alert("网络异常，获取商户数据失败");
            }
        });
        //}
    };
    //转换商户集合
    var attachShopList = function (formJson) {
        var str = "";
        if (ShopIDList.lastIndexOf(',') > -1) {
            str = ShopIDList.substring(0, ShopIDList.length - 1);
        }
        if (str.length > 0) {
            $(formJson).attr('ShopIDList', str.split(','));
        }
        else {
            $(formJson).attr('ShopIDList', []);
        }
    }
    return {
        init: function () {
            handleForm();
            LoadShop(true, ShopList, true);
            App.scrollTop();
        }
    };
}();