var Awards = function () {

    var form = $('#formInfo');
    var pageContent = $('.portlet-body');
    var chooseAwards = function (target, relatedID) {
        if ($(target).is(':checked')) {
            $("#" + relatedID).show();
        }
        else {
            $("#" + relatedID).hide();
        }
    }

    var getCouponView = function (mallid) {
        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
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

    var dataCouponDataFormat = function (date, format) {
        if (!(date instanceof Date)) {
            date = new Date(date);
        }

        var o = {
            "y+": date.getYear() + 1, //year
            "M+": date.getMonth() + 1, //month
            "d+": date.getDate(),    //day
            "H+": date.getHours(),   //hour
            "m+": date.getMinutes(), //minute
            "s+": date.getSeconds(), //second
            "q+": Math.floor((date.getMonth() + 3) / 3),  //quarter
            "S": date.getMilliseconds() //millisecond
        }
        if (/(y+)/.test(format)) format = format.replace(RegExp.$1, (date.getFullYear() + "").substr(4 - RegExp.$1.length));
        for (var k in o) if (new RegExp("(" + k + ")").test(format))
            format = format.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] :
                    ("00" + o[k]).substr(("" + o[k]).length));
        return format;
    }

    var doAddCoupon = function () {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            $('#divShowReward').modal('hide');
            return false;
        }

        if (parseInt($("#Count").val()) > selectedCoupon.StoreOverCount) {
            App.showTips('您选择的券，可用库存不足，请选择可用库存大于等于【' + parseInt($("#Count").val()) + '】的券!');
            return false;
        }
        VoucherCouponObj = {};
        VoucherCouponObj.VoucherTypeName = selectedCoupon.TypeName;
        VoucherCouponObj.VoucherType = selectedCoupon.Type;
        // 拼接html
        var trHtml = "<tr>";
        // 券编号
        VoucherCouponObj.VoucherNo = selectedCoupon.RuleNo;
        trHtml += "<td>" + selectedCoupon.RuleNo + "</td>";
        // 名称     
        VoucherCouponObj.VorcherName = selectedCoupon.Name;
        trHtml += "<td>" + selectedCoupon.Name + "</td>";
        // 有效期
        //var expiry = null;
        //if (selectedCoupon.EffectiveDays > 0)
        //    expiry = "领券后" + selectedCoupon.EffectiveDays + "天";
        //else
        //    //expiry = new Date(selectedCoupon.FixedDateBegin).Format() + "-" + new Date(selectedCoupon.FixedDateEnd).Format();
        //    expiry = dataCouponDataFormat(selectedCoupon.FixedDateBegin, "yyyy.MM.dd") + "-" + dataCouponDataFormat(selectedCoupon.FixedDateEnd, "yyyy.MM.dd");
        trHtml += "<td>" + selectedCoupon.YXQ + "</td>";
        VoucherCouponObj.EffectiveTips = selectedCoupon.YXQ;
        VoucherCouponObj.EffectiveDays = selectedCoupon.EffectiveDays;
        // 库存
        VoucherCouponObj.StoreCount = selectedCoupon.StoreCount;
        trHtml += "<td>" + selectedCoupon.StoreCount + "</td>";
        //可用
        VoucherCouponObj.AvailableCount = selectedCoupon.StoreOverCount;
        trHtml += "<td>" + selectedCoupon.StoreOverCount + "</td>";
        //投放量
        VoucherCouponObj.Count = 0;
        trHtml += "<td class='Count'><a class='btn btn-xs green'><i class='icon-edit icon-white'></i>0</a></td>";
        //每人领取数量
        VoucherCouponObj.CountPerPerson = 1;
        trHtml += "<td class='CountPerPerson'>1</td>";
        //trHtml += "<td class='CountPerPerson'><a class='btn btn-xs green'><i class='icon-edit icon-white'></i>1</a></td>";
        // 发放方
        VoucherCouponObj.Provider = selectedCoupon.MallOrShopName;
        trHtml += "<td>" + selectedCoupon.MallOrShopName + "</td>";
        //是否核销验证
        VoucherCouponObj.IsVerification = selectedCoupon.IsPwdForVerify;
        trHtml += "<td>" + (selectedCoupon.IsPwdForVerify ? "是" : "否") + "</td>";
        //trHtml += "<td><a id = 'CouponTd' class='btn btn-default green'>删除</a></td>";
        trHtml += "</tr>";
        $("#couponBody").html(trHtml);

        $(document).delegate("#CouponTd", "click", function () {
            $(this).parents('tr').remove();
            VoucherCouponObj = null;
        });

        $('#divShowReward').modal('hide');

        VoucherCouponObj.VoucherRuleID = selectedCoupon.ID;
        $('#VoucherRuleID').val(selectedCoupon.ID);
    }

    var postData = null;
    var checkData = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();
            App.blockUI(pageContent, false);

            //积分
            if (data.HasBonus == "true") {
                var bonus = data.Bonus.trim();
                if (bonus == "" || isNaN(bonus) || bonus < 0) {
                    App.showTips('请设置正确的赠送积分数');
                    return false;
                }
            }

            //券
            if (VoucherCouponObj != null)
                data.Voucher = VoucherCouponObj;

            if (data.HasVoucher == "true" && VoucherCouponObj != null) {
                if (data.Voucher.Count <= 0) {
                    App.showTips('请设置正确的投放量!');
                    return false;
                }

                //if (data.Voucher != null && data.Voucher.Count > VoucherCouponObj.AvailableCount) {
                //    App.showTips('投放量可大于券的可用数量!');
                //    return false;
                //}
            }


            //游戏
            var name = data.Name.trim();
            var url = data.Url.trim();
            var chance = data.Chance.trim();
            if (data.HasLottery == "true") {
                var name = data.Name.trim()
                if (name == "") {
                    App.showTips('请正确抽奖名称!');
                    return false;
                }


                var Expression = /http(s)?:\/\/([\w-]+\.)+[\w-]+(\/[\w- .\/?%&=]*)?/;
                var objExp = new RegExp(Expression);
                if (!objExp.test(url)) {
                    App.showTips('请正确填写抽奖链接!');
                    return false;
                }

                if (!/^-?\d+$/.test(chance)) {
                    App.showTips('请设置正确的抽奖机会!');
                    return false;
                }

                data.Lottery = { Url: url, Chance: chance, Name: name };
            }
            else {
                if (url !== "")
                    data.Lottery = { Url: url, Chance: chance, Name: name };
            }
        }
        postData = data;
        $('#divShowConfirm').modal('show');
    }


    function save(postData) {
        $.ajax({
            url: "/survey/survey/AddawardsV2",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                        setTimeout(function () { location.reload(true) }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var voucherDelete = function (obj) {
        $(obj).closest('tr').remove();
        VoucherCouponObj = null;
        survey.Voucher = null;
    }

    $('#btnSave').click(function () {
        checkData();
    });

    $('#btnUpdateConfirm').click(function () {
        $('#divShowConfirm').modal('hide');
        save(postData);
    });


    $(document).on("click", ".Count  a", function () {
        $("#formCoupon div[id$='Div']").hide();
        $("#hxTitle").text("修改投放量");
        $("#PutInCountDiv").show();
        $("#OperateValue").val("PutInCountCount");
        $('#divShowCoupon').modal('show');
    });

    $(document).on("click", ".CountPerPerson  a", function () {
        $("#formCoupon div[id$='Div']").hide();
        $("#hxTitle").text("修改每人领取数量");
        $("#CountPerPersonDiv").show();
        $("#OperateValue").val("CountPerPersonCount");
        $("#CountPerPersonCount").val($(this).text());
        $('#divShowCoupon').modal('show');
    });

    $("#btnUpdate").click(function () {
        var operateVal = $("#OperateValue").val();
        var count = $("#" + operateVal).val();
        // 判断数值为正整数
        if (!/^-?\d+$/.test(count)) {
            App.showTips('操作失败，请输入整数');
            return false;
        }

        if (operateVal == "PutInCountCount") {
            if (count > VoucherCouponObj.AvailableCount) {
                App.showTips(' 增加的投放量不可大于券的可用数量!');
                return false;
            }

            if (parseInt(count) + parseInt(VoucherCouponObj.Count) <= 0) {
                App.showTips('投放量必须为正整数!');
                return false;
            }

            if (parseInt(count) + parseInt(VoucherCouponObj.RemainCount) < 0) {
                App.showTips('已投放的可用库存不足');
                return false;
            }

            $("#" + operateVal).val("");
            $(".Count a").html('<i class="icon-edit icon-white"></i>' + (parseInt(count) + parseInt(VoucherCouponObj.Count)));
            if (VoucherCouponObj != null) {
                VoucherCouponObj.Count = parseInt(count) + parseInt(VoucherCouponObj.Count);
            }
        }

        if (operateVal == "CountPerPersonCount") {
            $(".CountPerPerson a").html('<i class="icon-edit icon-white"></i>' + count);
            if (VoucherCouponObj != null) {
                VoucherCouponObj.CountPerPerson = count;
            }
        }

        $('#divShowCoupon').modal('hide');
    });


    Date.prototype.Format = function () {
        return this.getFullYear() + "." + this.getMonth() + 1 + "." + this.getDay();
    }

    return {
        init: function () {
            //$('.make-switch').bootstrapSwitch()
        },
        chooseAwards: chooseAwards,
        getCouponView: getCouponView,
        doAddCoupon: doAddCoupon,
        voucherDelete: voucherDelete
    }
}();
