;
var Edit = function () {
    var form = $('#formMedal');

    //新增、编辑
    var postData = function () {
        if (form.validate().form()) {

            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formData = form.serializeObject();

            //积分
            if (typeof (formData.IsSendBonus) != 'undefined' && formData.IsSendBonus == "on") {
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
            if ($("#IsSendCoupon").is(':checked') && VoucherCouponObj == null)
            {
                // 编辑
                if ($("#couponBody tr").length == 0)
                {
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
                    formData.SendCoupon = {};
                }
            }

            //游戏
            var name = formData.GameName.trim();
            var url = formData.GameUrl.trim();
            var chance = formData.GameTimes.trim();
            if (typeof (formData.IsSendGames) != 'undefined' && formData.IsSendGames == "on") {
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
                formData.SendGames = { Url: url, Times: chance, Name: name };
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
                url: "/YDYun/DoMedalEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/YDYun/MedalList?mallID=" + $("#mallID").val() + "&groupID=6";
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

    //处理上传
    var handleUploadify = function () {
        //var folder = "mc";

        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                //if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                //    window.alert("图片格式不正确！");
                //    return false;
                //}
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 60 || ph != 60) {

                        //    return false;
                        //}
                        $("#photoUrl").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#icon").val(App.img_folder + "/" + resJSON.filePath);
                    });

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemovePhoto').click(function () {
            $("#photoUrl").attr("src", $("#photoUrl").attr("defaultSrc"));
            $("#icon").val("");
        });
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
                Order: {
                    digits: true
                },
                Icon: {
                    required: true
                },
            },

            messages: {
                Order: {
                    digits: "排序权重格式错误，请输入正整数或0"
                },
                Icon: {
                    required: "请上传图标"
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
    }

    var SwitchTab = function(target)
    {
        $("#" + $(target).attr("id") + "Div").toggle();
    }

    var AddCoupon  =function()
    {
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
    var doAddCoupon = function()
    {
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
        var expiry = null;
        if (selectedCoupon.EffectiveDays > 0)
            expiry = "领券后" + selectedCoupon.EffectiveDays + "天";
        else
            expiry = new Date(selectedCoupon.FixedDateBegin).Format() + "-" + new Date(selectedCoupon.FixedDateEnd).Format();
        trHtml += "<td>" + expiry + "</td>";
        VoucherCouponObj.EffectiveTips = expiry;
        VoucherCouponObj.EffectiveDays = selectedCoupon.EffectiveDays;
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

    return {
        init: function () {
            handleEdit();
            handleUploadify();
            //$('.make-switch').bootstrapSwitch();
        },
        SwitchTab: SwitchTab,
        AddCoupon: AddCoupon,
        doAddCoupon: doAddCoupon
    };
}();