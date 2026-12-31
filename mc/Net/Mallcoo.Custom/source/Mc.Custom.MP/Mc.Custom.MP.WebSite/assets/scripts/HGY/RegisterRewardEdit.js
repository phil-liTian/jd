;
var Edit = function () {
    var form = $('#formMedal');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formData = form.serializeObject();
            // 日期
            var EffectTimes = ($("#EffectTime").val()).split("~")
            formData.StartTime = $.trim(EffectTimes[0])
            formData.EndTime = $.trim(EffectTimes[1])
            // 会员等级
            formData.IsInitCardType = $("#IsInitCardType").is(':checked');
            if (formData.IsInitCardType) {
                formData.MallcardType = { ID: $("#MallcardTypeID").val(), Name: $.trim($("#MallcardTypeID").find("option:selected").text()) }
            }
            else {
                formData.MallcardType = {};
            }
            // 会员标签
            formData.IsHasTags = $("#IsHasTags").is(':checked');
            formData.Tags = [];
            if (formData.IsHasTags) {
                var rows = $("#tagsBody tr");
                if (rows.length == 0) {
                    App.unblockUI(pageContent);
                    App.showTips('请设置正确的标签');
                    return false;
                }
                var isValTag = true;
                rows.each(function (idx,it) {
                    var tagID = $(it).find("input[name='TagID']").val()
                    var tagName = $(it).find("input[name='TagName']").val()
                    if (!tagID || !tagName)
                    {
                        isValTag = false;
                        return false;
                    }
                    if (tagID) {
                        if (!/^-?\d+$/.test(tagID)) {
                            isValTag = false;
                            return false;
                        }
                    }
                    formData.Tags.push({ ID: tagID, Name: tagName })
                })
                if (!isValTag) {
                    App.unblockUI(pageContent);
                    App.showTips('请设置正确的标签');
                    return false;
                }
            }

            //积分
            if ($("#IsSendBonus").is(':checked')) {
                var bonus = formData.SendBonus.trim();
                if (bonus == "" || isNaN(bonus) || bonus < 0) {
                    App.unblockUI(pageContent);
                    App.showTips('请设置正确的赠送积分数');
                    return false;
                }
                formData.IsSendBonus = true;
            }
            else {
                formData.IsSendBonus = false;
                formData.SendBonus = 0;
            }

            //券
            if ($("#IsSendCoupon").is(':checked') && VoucherCouponObj == null) {
                // 编辑
                if ($("#couponBody tr").length == 0) {
                    App.unblockUI(pageContent);
                    App.showTips('请选择投放的券!');
                    return false;
                }
            }
            formData.IsSendCoupon = $("#IsSendCoupon").is(':checked');
            if (VoucherCouponObj != null) {
                formData.Voucher = VoucherCouponObj;
                if (formData.IsSendCoupon) {
                    if (VoucherCouponObj == null) {
                        App.unblockUI(pageContent);
                        App.showTips('请选择投放的券!');
                        return false;
                    }
                    if (formData.Voucher.Count <= 0) {
                        App.unblockUI(pageContent);
                        App.showTips('请设置正确的投放量!');
                        return false;
                    }
                    formData.SendCoupon = VoucherCouponObj;
                }
                else {
                    formData.SendCoupon = null;
                }
            }

            //游戏
            var name = formData.GameName.trim();
            var url = formData.GameUrl.trim();
            var gameid = formData.GameID.trim();
            var chance = formData.GameTimes.trim();
            if ($("#IsSendGames").is(':checked')) {
                if (name == "") {
                    App.unblockUI(pageContent);
                    App.showTips('请正确抽奖名称!');
                    return false;
                }

                var Expression = /http(s)?:\/\/([\w-]+\.)+[\w-]+(\/[\w- .\/?%&=]*)?/;
                var objExp = new RegExp(Expression);
                if (!objExp.test(url)) {
                    App.unblockUI(pageContent);
                    App.showTips('请正确填写抽奖链接!');
                    return false;
                }

                if (!/^-?\d+$/.test(chance)) {
                    App.unblockUI(pageContent);
                    App.showTips('请设置正确的抽奖机会!');
                    return false;
                }
                formData.IsSendGames = true;
                formData.SendGames = { GameID: gameid, Url: url, Times: chance, Name: name };
            }
            else {
                formData.IsSendGames = false;
                formData.SendGames = {};
            }

            var postData = {
                formData: JSON.stringify(formData)
            };
            console.log(postData);
            $.ajax({
                type: "POST",
                data: postData,
                url: "/HGY/DoRegisterRewardEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/HGY/RewardConfigList?mallID=" + $("#mallID").val() + "&groupID=6";
                            }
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


    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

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
                EffectTime: {
                    required: true,
                },
                Order: {
                    digits: true
                }
            },

            messages: {
                Order: {
                    digits: "排序权重格式错误，请输入正整数或0"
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

        $('#btnSave').click(function () {
            postData();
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
            $("#hxTitle").text("修改每人发放数量");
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



        $('#EffectTime').daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });

        $('#EffectTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#EffectTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    var SwitchTab = function (target) {
        if ($("#" + $(target).attr("id")).is(':checked')) {
            $("#" + $(target).attr("id") + "Div").show();
        }
        else {
            $("#" + $(target).attr("id") + "Div").hide();
        }
    }

    var AddCoupon = function () {
        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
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

    var VoucherCouponObj;
    var doAddCoupon = function () {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            $('#divShowReward').modal('hide');
            return false;
        }
        VoucherCouponObj = {};
        VoucherCouponObj.ID = selectedCoupon.ID;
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
        trHtml += "<td>" + selectedCoupon.YXQ + "</td>";
        VoucherCouponObj.EffectiveTips = selectedCoupon.YXQ;
        // 库存
        VoucherCouponObj.StoreCount = selectedCoupon.StoreCount;
        trHtml += "<td>" + selectedCoupon.StoreCount + "</td>";
        //可用
        VoucherCouponObj.AvailableCount = selectedCoupon.StoreOverCount;
        trHtml += "<td>" + selectedCoupon.StoreOverCount + "</td>";
        //投放量
        VoucherCouponObj.Count = 1;
        trHtml += "<td class='Count'><a class='btn btn-xs green'><i class='icon-edit icon-white'></i>1</a></td>";
        //每人领取数量
        VoucherCouponObj.CountPerPerson = 1;
        trHtml += "<td class='CountPerPerson'><a class='btn btn-xs green'><i class='icon-edit icon-white'></i>1</a></td>";
        // 发放方
        VoucherCouponObj.Provider = selectedCoupon.MallOrShopName;
        trHtml += "<td>" + selectedCoupon.MallOrShopName + "</td>";
        //是否核销验证
        VoucherCouponObj.IsVerification = selectedCoupon.IsPwdForVerify;
        trHtml += "<td>" + (selectedCoupon.IsPwdForVerify ? "是" : "否") + "</td>";
        //trHtml += "<td><a id = 'CouponTd' class='btn btn-default green'>删除</a></td>";
        trHtml += "</tr>";
        $("#couponBody").html(trHtml);
        $('#divShowReward').modal('hide');
    }
    
    function AddTag() {
        var at = '<tr><td><input type="text" class="form-control" name="TagID" value=""></td> <td><input type="text" class="form-control" name="TagName" value=""></td><td><a class="btn btn-xs default black" onclick="Edit.RemoveTag(this)"><i class="icon-trash"></i>删除</a></td></tr>';
        $("#tagsBody").append(at);
    }

    function RemoveTag(tag) {
        $(tag).parents('tr').remove();
    }

    return {
        init: function () {
            handleEdit();
        },
        SwitchTab: SwitchTab,
        AddCoupon: AddCoupon,
        doAddCoupon: doAddCoupon,
        AddTag: AddTag,
        RemoveTag: RemoveTag
    };
}();