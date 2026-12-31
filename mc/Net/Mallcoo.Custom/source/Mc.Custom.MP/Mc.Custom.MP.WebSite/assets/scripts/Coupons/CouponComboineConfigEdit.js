var Edit = function () {
    var form = $('#formData');
    var isSubmit = false;
    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');

            var formData = form.serializeObject();

            // 活动时间
            var timeArea = formData.TimeArea.split('~');
            formData.StartTime = timeArea[0];
            formData.EndTime = timeArea[1];
            //获取请求参数
            formData.MallID = Menu.mallID;
            formData.ShopIds = selectShop.getJoinShopIdList();

            //if (!Tools.checkEndTime('StartTime', 'EndTime')) {
            //    App.showTips('活动时间设置不正确');
            //    return;
            //}

            if (formData.ShopIds.length < 1) {
                App.showTips('请选择参与商户!');
                return;
            }

            //if (formData.PromotionLimit < 0) {
            //    App.showTips('请选择参与商户!');
            //    return;
            //}

            //if (formData.UseCouponNumLimit < 0) {
            //    App.showTips('请选择参与商户!');
            //    return;
            //}

            // 奖励券
            var checkFlag = true;

            var coupons = $("#tblCoupon tbody tr");
            if (coupons.length == 0) {
                App.showTips('请选择需要投放的券!');
                return;
            }
            formData.CouponRuleList = [];
            $.each(coupons, function (index, coupon) {
                var cobj = {};
                cobj.CVRId = $.trim($(coupon).find("td:eq(0)").text());
                cobj.CVRNo = $.trim($(coupon).find("td:eq(1)").text());
                cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                cobj.ReduceMoney = $.trim($(coupon).find("td:eq(3)").data("value"));
                cobj.Deductible = $.trim($(coupon).find("td:eq(4)").data("value"));

                // 可使用数量
                var useCount = $(coupon).find("td:eq(5)").find("input").val() || "0";
                if (parseInt(useCount) <= 0) {
                    checkFlag = false;
                    App.showTips('单次可使用数量需大于0!');
                    return false;
                }
                cobj.NumLimit = parseInt(useCount);
                formData.CouponRuleList.push(cobj);
            });

            if (!checkFlag) {
                return;
            }
            //console.log(formData);
            //Edit.isSubmit = false;
            //return false;
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: formData,
                url: "/CouponComboine/CouponComboineConfigEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.Success) {
                            App.showTips(res.Success ? "保存成功！" : res.Message, 1500, function () {
                                location.href = "/CouponComboine/CouponComboineConfigList?mallID=" + Menu.mallID + "&groupID=6";
                            });
                        } else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                },
                complete: function () {
                    
                }
            });
        }
    }

    var computeTrTotal = function ($tr, td1, td2, numId) {
        var num = parseInt($('#' + numId).val());
        var td2Value = parseInt($tr.find('td:eq(' + td2 + ')>input').val());
        var td1Value = td2Value * num;
        $tr.find('td:eq(' + td1 + ')').html(td1Value);
        return td1Value;
    }
    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";
    }

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);


        jQuery.validator.addMethod("decimalLeng", function (value, element, option) {
            return this.optional(element) || value.indexOf('.') === -1 || value.toString().length - 1 - value.indexOf('.') <= option;
        });

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    maxlength: 20,
                },
                Info: {
                    required: true
                },
                TimeArea: {
                    required: true
                },
                ComboineType: {
                    required: true
                },
                PromotionLimit: {
                    required: true,
                    min: 0,
                    max: 999999999,
                    decimalLeng: 0,
                },
                UseCouponNumLimit: {
                    required: true,
                    min: 0,
                    max: 999999999,
                    decimalLeng: 0,
                }
            },

            messages: {
                Name: {
                    required: "请输入活动名称"
                },
                TimeArea: {
                    required: '请选择活动时间',
                },
                ComboineType: {
                    required: '请选择抵扣规则',
                },
                PromotionLimit: {
                    required: '请输入优惠上限',
                    decimalLeng: '优惠金额上限应为整数',
                },
                UseCouponNumLimit: {
                    required: '请输入抵扣券张数上限',
                    decimalLeng: '抵扣券张数上限应为整数',
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(1, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD HH:mm:ss'), moment().format('YYYY-MM-DD HH:mm:ss')],
                '后7天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(7, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '后30天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(30, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '这个月': [moment().format('YYYY-MM') + '-01 00:00:00', moment().format('YYYY-MM') + '-' + moment().daysInMonth() + " 00:00:00"],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01' + " 00:00:00", moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 00:00:00"],
            },
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));

        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $('#btnSave').click(function () {
            postData();
            return;
        });
    }

    var SwitchTab = function (target) {
        var refId = $(target).attr("id");
        var opid = "Div" + refId
        if ($(target).is(':checked')) {
            $("div[data-name='" + opid + "']").show();
        }
        else {
            $("div[data-name='" + opid + "']").hide();
        }
    }

    var Preview = function (oid) {
        $("#divShow_mobilebox").modal("show").find(".mp-inner").html($("#" + oid).val());
    }

    var SelectCoupon = function (type) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?platformsToShow=1&type=1&mallid=" + Menu.mallID,
            success: function (res) {
                if (type == 1) {
                    $("#hxTitle").data("type", "11").text("新增券");
                } else {
                    $("#hxTitle").data("type", "1").text("新增券");
                }
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
                $("#divShowReward").modal("show");
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    var couponTemplate = "{{if(it!=null){}}"
        + "<tr>"
        + " <td>{{=it.ID}}</td>"
        + " <td>{{=it.RuleNo}}</td>"
        + " <td>{{=it.Name}}</td>"
        + " <td data-value='{{=it.ReduceMoney}}'>抵扣 {{=it.ReduceMoney}} 元</td>"
        + " <td data-value='{{=it.Deductible==null?0:it.Deductible}}'>满 {{=it.Deductible==null?0:it.Deductible}} 元</td>"
        + " <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponSingleCheck(this)'> </td>"
        + " <td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>"
        + "</tr>"
        + "{{}}}";


    var doAddContent = function () {

        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        if ($("#hxTitle").data("type") == "1") {
            // 是否已添加
            var isadded = false;
            $.each($("#tblCoupon tbody tr").find("td:eq(0)"), function (index, item) {
                if ($.trim($(item).text()) == selectedCoupon.ID) {
                    isadded = true;
                    App.showTips("券" + selectedCoupon.Name + "已添加,请勿重复添加!");
                    return false;
                }
            });
            if (isadded) {
                return;
            }
            //获取券规则的详细信息
            getCVRDetail(selectedCoupon);
            $('#divShowReward').modal('hide');
            var list = doT.template(couponTemplate);
            $("#tblCoupon tbody").append(list(selectedCoupon));

        }

    }

    var deleteCouponRow = function (target) {
        $(target).closest("tr").remove();
    }

    var CouponCountCheck = function (target) {
    }

    var CouponSingleCheck = function (target) {
        var $tr = $(target).closest("tr");
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("抵扣张数需为正整数!");
            return;
        }

        var thisUse = parseInt(cval);

        if (thisUse > 100) {
            App.showTips("最多抵扣张数不可大于100!");
            $(target).val(canUse);
            return;
        }
    }

    var ConfirmClose = function () {
        $("#confirmModal").modal("show");
    }

    var doConfirmClose = function () {
        $("#confirmModal").modal("hide");
        location.href = "/CouponComboine/CouponComboineConfigList?mallID=" + Menu.mallID + "&groupID=6";
    }

    function getCVRDetail(selectedCoupon) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            async: false,
            type: "POST",
            data: { mallId: mallid, cvrId: selectedCoupon.ID },
            url: "/Coupons/GetCouponRuleDetail",
            success: function (res) {
                if (res != null && res != "" && res.Code === 1) {
                    selectedCoupon.ReduceMoney = res.Data.ReduceMoney;
                    selectedCoupon.Deductible = res.Data.Deductible;
                } else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('获取券模板信息失败，请重试!');
            },
            complete: function () {
                App.unblockUI(pageContent);
            }
        });
    }

    return {
        init: function () {
            handleEdit();
        },
        SwitchTab: SwitchTab,
        Preview: Preview,
        SelectCoupon: SelectCoupon,
        doAddContent: doAddContent,
        deleteCouponRow: deleteCouponRow,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,

        ConfirmClose: ConfirmClose,
        doConfirmClose: doConfirmClose,
    };
}();