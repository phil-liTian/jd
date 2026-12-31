var Edit = function () {

    var form = $('#formEdit');
    var tip = "请输入大于0的整数";
    function triggerTip(id) {
        $("#" + id).next(".help-block").html(tip).show();
    }
    //判断字符串是否为数字 /^[0-9]+.?[0-9]*$/ //判断正整数 /^[1-9]+[0-9]*$/
    function checkRate(input) {
        var re = /^[1-9]+[0-9]*$/;
        return re.test(input);
    }

    var postData = function () {
        if (form.validate().form()) {
            var pageContent = $('.form');
            var errMsg = "";

            // 表单数据
            var formData = form.serializeObject();

            var isFalse = false;

            //数据
            formData.IsIntellegent = formData.IsIntellegent == "on";
            formData.IsHighLight = formData.IsHighLight == "on";

            var time = $("#TimeRange").val();
            if (time == "") {
                errMsg = "有效期不能为空";
                App.showTips(errMsg);
                return false;
            }

            var startTime = $("#TimeRange").val().split('~')[0];
            var endTime = $("#TimeRange").val().split('~')[1];
            formData.StartTime = startTime;
            formData.EndTime = endTime;

            var dayLimitValue = 0;
            var limitValue = 0;
            var limitType = formData.LimitType;
            if (limitType == 0) {
                dayLimitValue = 0;
                limitValue = 0;
            } else if (limitType == 1) {
                dayLimitValue = formData.DayLimitValue;
                limitValue = 0;
            } else if (limitType == 2) {
                dayLimitValue = 0;
                limitValue = formData.LimitValue;
            }

            if (limitType == "1" && dayLimitValue == 0) {
                errMsg = "每人/天必须大于0";
                App.showTips(errMsg);
                return false;
            }
           
            if (limitType == "2" && limitValue == 0) {
                errMsg = "活动期间必须大于0";
                App.showTips(errMsg);
                return false;
            }
            formData.DayLimitValue = dayLimitValue;
            formData.LimitValue = limitValue;

            if (formData.Desc == "") {
                errMsg = "C端展示详情不能为空";
                App.showTips(errMsg);
                return false;
            }

            //if (formData.Price == "0") {
            //    errMsg = "售卖金额必须大于0";
            //    App.showTips(errMsg);
            //    return false;
            //} else {
            //    formData.Price = formData.Price * 100;
            //}
            formData.Price = formData.Price * 100;

            if (coupons.length == 0) {
                errMsg = "请选择券";
                App.showTips(errMsg);
                return false;
            }

            formData.VoucherCoupons = coupons;

            var postData = { formData: JSON.stringify(formData) };
            //console.log(postData);
            //return
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/JDCarCouponLimitRightsSetSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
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

    //初始化数据
    var handleEdit = function () {
        //保存数据
        $('#btnSave').click(function () {
            console.log('save');
            postData();
        });

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $(document).on('click', ".radio-inline [type='radio']", function () {
            var $this = $(this);
            console.log($this.val())
            var $inputText = $this.closest(".radio-list").find(".mgstyle");
            console.log($inputText.val())
            if ($this.val() == 0) {
                $inputText.prop('disabled', true);
            } else {
                $inputText.prop('disabled', false);
            }
        });

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Price: {
                    validAmount: true,
                },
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
                Price: {
                    validAmount: "请输入大于0的数字",
                },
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

        $(document).delegate("#CouponTd", "click", function () {
            if (confirm("是否确定删除该券?")) {
                var deleteRowIndex = $(this).data("index")
                var coupon = coupons.splice(deleteRowIndex, 1)
                couponRuleNos.splice(deleteRowIndex, 1)
                $(this).parents('tr').remove();
                VoucherCouponObj = null;
                $("#CouponTd").each(function (i, v) {
                    $(v).attr("data-index", i)
                })
                console.log(coupons)
                console.log(couponRuleNos)

                $("#selectBtn").removeAttr("disabled");
            }

        });

        $(document).delegate(".js-btn-resetbuy", "click", function () {
            if (confirm("是否确定【重置购买次数】?")) {
                var id = $("#id").val();
                if (id == "") {
                    var errMsg = "id不存在";
                    App.showTips(errMsg);
                    return false;
                }
                var mallID = $("#mallID").val();
                var parkID = $("#parkID").val();
                var postdata = {
                    mallID: mallID,
                    parkID: parkID,
                    id: id
                };
                App.blockUI($(".form-body"), false);
                $.ajax({
                    type: "POST",
                    data: postdata,
                    url: mpGlobalUtils.createRequestPath("/DiscountCore/JDCarCouponLimitRightsSetReset"),
                    success: function (res) {
                        console.log(res);
                        if (res.success) {
                            App.showTips('操作成功!');
                        } else {
                            App.showTips(res.err);
                        }
                        App.unblockUI($(".form-body"), false);
                    },
                    error: function (res) {
                    }
                });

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

    var dateTime = function () {
        var dateA = moment()
        var dateB = moment()
        if ($("#id").val() != "") {
            dateA = $("#StartTimeI").val()
            dateB = $("#EndTimeI").val()
        }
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


    var GetCouponView = function (mallid) {
        var listCount = coupons.length;
        if (listCount >= 10) {
            return false;
        }
        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            // TODO
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
            success: function (res) {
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

    // 投放的券
    var coupons = [];
    // 投放的券编号
    var couponRuleNos = [];
    var VoucherCouponObj = null;
    var doAddContent = function (coupon) {
        debugger
        if (coupons.length >= 10) {
            App.showTips('兑换券最多设置1种!');
            return false;
        }
        var selectedCoupon = coupon || confirmOn();
        if (selectedCoupon == "") {
            //App.showTips('请先选择投放的券!');
            $('#divShowReward').modal('hide');
            return false;
        }
        if (couponRuleNos.indexOf(selectedCoupon.RuleNo) != -1) {
            App.showTips('已添加相同的券!');
            return false;
        }

        console.log(selectedCoupon);

        VoucherCouponObj = new Object();

        VoucherCouponObj.FixedDateEnd = selectedCoupon.FixedDateEnd;
        VoucherCouponObj.IsFixedDate = (selectedCoupon.IndateType == 2);
        // 拼接html
        var trHtml = "<tr>";
        // 券种类
        VoucherCouponObj.Type = selectedCoupon.Type;
        VoucherCouponObj.TypeName = selectedCoupon.TypeName;
        trHtml += "<td>" + selectedCoupon.TypeName + "</td>";
        // 券编号
        VoucherCouponObj.RuleNo = selectedCoupon.RuleNo;
        couponRuleNos.push(VoucherCouponObj.RuleNo);
        trHtml += "<td>" + selectedCoupon.RuleNo + "</td>";
        // 券名称     
        VoucherCouponObj.Name = selectedCoupon.Name;
        trHtml += "<td>" + selectedCoupon.Name + "</td>";
        // 库存
        VoucherCouponObj.StoreCount = selectedCoupon.StoreCount;
        trHtml += "<td style='width:100px;'>" + VoucherCouponObj.StoreCount + "</td>";
        //可用库存
        VoucherCouponObj.StoreOverCount = selectedCoupon.StoreOverCount;
        CouponStoreCount = selectedCoupon.StoreOverCount;
        trHtml += "<td name='storeOverCount'>" + selectedCoupon.StoreOverCount + "</td>";
        

        //券状态
        VoucherCouponObj.StatuName = selectedCoupon.StatuName;
        VoucherCouponObj.ID = selectedCoupon.ID;
        VoucherCouponObj.PlatformType = selectedCoupon.PlatformType;
        coupons.push(VoucherCouponObj)

        if ($("#IsLhCustom").val() == 1) {
            trHtml += "<td>--</td>";
        }
        else {
            trHtml += "<td><a id = 'CouponTd' data-index='" + (coupons.length - 1) + "' class='btn btn-default green'>删除</a></td>";
        }

        trHtml += "</tr>";
        $("#couponBody").append(trHtml);

        if (coupons.length >= 10) {
            $("#selectBtn").attr("disabled", "disabled");
        }
       
        $('#divShowReward').modal('hide');

    }

    var handleCoupon = function () {
        var VoucherCouponsStr = $("#VoucherCoupons").val();
        if (VoucherCouponsStr == "") {
            return;
        }
        // 支持多张
        var voucherCoupons = JSON.parse(VoucherCouponsStr);
        for (var couponIndex = 0; couponIndex < voucherCoupons.length; couponIndex++) {
            var selectedCoupon = voucherCoupons[couponIndex];


            VoucherCouponObj = new Object();

            VoucherCouponObj.FixedDateEnd = selectedCoupon.FixedDateEnd;
            VoucherCouponObj.IsFixedDate = (selectedCoupon.IndateType == 2);
            // 券种类
            VoucherCouponObj.Type = selectedCoupon.Type;
            VoucherCouponObj.TypeName = selectedCoupon.TypeName;
            // 券编号
            VoucherCouponObj.RuleNo = selectedCoupon.RuleNo;
            couponRuleNos.push(VoucherCouponObj.RuleNo);
            // 券名称     
            VoucherCouponObj.Name = selectedCoupon.Name;
            // 库存
            VoucherCouponObj.StoreCount = selectedCoupon.StoreCount;
            //可用库存
            VoucherCouponObj.StoreOverCount = selectedCoupon.StoreOverCount;
            CouponStoreCount = selectedCoupon.StoreOverCount;
            //券状态
            VoucherCouponObj.StatuName = selectedCoupon.StatuName;
            VoucherCouponObj.ID = selectedCoupon.ID;
            VoucherCouponObj.PlatformType = selectedCoupon.PlatformType;
            // 投放ID
            VoucherCouponObj.CardVoucherRealID = selectedCoupon.CardVoucherRealID;

            coupons.push(VoucherCouponObj)
        }
    }

    return {
        init: function () {
            handleEdit();
            handleCoupon();
            dateTime();

        },
        GetCouponView: GetCouponView,
        doAddContent: doAddContent
    };
}();
