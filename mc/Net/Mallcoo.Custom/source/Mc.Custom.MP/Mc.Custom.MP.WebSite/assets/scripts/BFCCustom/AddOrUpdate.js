var Edit = function () {

    function initContorll() {
        App.uploadifive("fileimg1", "上传", 56, 25, "divImg1", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750) {
                            window.alert("请上传宽度为750px的图片");
                            return false;
                        }
                        if (ph != 1066) {
                            window.alert("请上传高度为1066px的图片");
                            return false;
                        }
                        $("#img1").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#inputimg1").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("fileimg2", "上传", 56, 25, "divImg2", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750) {
                            window.alert("请上传宽度为750px的图片");
                            return false;
                        }
                        if (ph != 146) {
                            window.alert("请上传高度为146px的图片");
                            return false;
                        }
                        $("#img2").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#inputimg2").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("fileimg3", "上传", 56, 25, "divImg3", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传4MB 以内的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750) {
                            window.alert("请上传宽度为750px的图片");
                            return false;
                        }
                        if (ph != 1198) {
                            window.alert("请上传高度为1198px的图片");
                            return false;
                        }
                        $("#img3").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#inputimg3").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        let form = $("#formData");
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: {
                    required: true,
                    maxlength: 20,
                },
                inputimg1: {
                    required: true
                },
                inputimg2: {
                    required: true
                },
                inputimg3: {
                    required: true
                }
            },
            messages: {
                Title: {
                    required: "请输入活动名称"
                },
                inputimg1: {
                    required: "请选择图片"
                },
                inputimg2: {
                    required: "请选择图片"
                },
                inputimg3: {
                    required: "请选择图片"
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

        $("#btnSave").click(function () {
            postData()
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

        $("input[name='CanCount']").TouchSpin({
            min: 1,
            max: 999999999,
        });

    }

    var postData = function () {

        let form = $("#formData");
        let validata = form.validate().form();
        let msg = '';
        if (validata) {
            var pageContent = $('form');
            var formData = form.serializeObject();
            // 活动时间
            var timeArea = formData.TimeArea.split('~');
            formData.BeginTime = timeArea[0];
            formData.EndTime = timeArea[1];
            formData.MallID = Menu.mallID;

            var coupons = $("#tblCoupon tbody tr");
            if (coupons.length == 0) {
                msg = '请选择需要投放的券';
                validata = false;
            }
            formData.CouponRuleList = [];
            $.each(coupons, function (index, coupon) {
                var cobj = {};
                if ($("#ID").val() == 0) {
                    cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                    cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                    cobj.StoreCount = $.trim($(coupon).find("td:eq(3)").text());
                    cobj.StoreOverCount = $.trim($(coupon).find("td:eq(4)").text());

                    // 投放量
                    var putInCount = $(coupon).find("td:eq(5)").find("input").val() || "0";
                    if (parseInt(putInCount) <= 0) {
                        checkFlag = false;
                        msg = '券的投放量需大于0!';
                        validata = false;
                    }
                    cobj.PutInCount = parseInt(putInCount);
                    cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());
                    cobj.MallOrShopName = $.trim($(coupon).find("td:eq(7)").text());
                    cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(8)").text()) == "是" ? true : false;

                    // 投放量
                    var sendCount = $(coupon).find("td:eq(9)").find("input").val() || "0";
                    if (parseInt(sendCount) <= 0) {
                        checkFlag = false;
                        msg = '单次发放数量需大于0!';
                        validata = false;
                    }
                    cobj.RewardCount = parseInt(sendCount);
                    cobj.AlMenberLevel = $(coupon).find("td:eq(10) select").val()
                }
                else {
                    cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                    cobj.PutID = $.trim($(coupon).find("td:eq(1)").text());
                    cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                    cobj.StoreCount = $.trim($(coupon).find("td:eq(3)").text());
                    cobj.StoreOverCount = $.trim($(coupon).find("td:eq(4)").text());
                    cobj.UpdatePutInCount = $(coupon).find("td:eq(5)").data("ucount");

                    // 投放量
                    var putInCount=0
                    if ($(coupon).find("td:eq(5) input").length > 0) {
                        putInCount = $(coupon).find("td:eq(5) input").val()
                    } else {
                        putInCount = $(coupon).find("td:eq(5)")[0].innerText || "0";
                    }
                    if (parseInt(putInCount) <= 0) {
                        checkFlag = false;
                        msg = '券的投放量需大于0!';
                        validata = false;
                    }
                    cobj.PutInCount = parseInt(putInCount);
                    cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());
                    cobj.MallOrShopName = $.trim($(coupon).find("td:eq(7)").text());
                    cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(8)").text()) == "是" ? true : false;

                    // 投放量
                    var sendCount = $(coupon).find("td:eq(9)").find("input").val() || "0";
                    if (parseInt(sendCount) <= 0) {
                        checkFlag = false;
                        msg = '单次发放数量需大于0!';
                        validata = false;
                    }
                    cobj.RewardCount = parseInt(sendCount);
                    cobj.AlMenberLevel = $(coupon).find("td:eq(10) select").val()
                }

                formData.CouponRuleList.push(cobj);
            });
            if (!validata) {
                App.showTips(msg);
                return false;
            }
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: formData,
                url: "/BCCustomMenberRights/Save",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            if (res.success) {
                                location.href = "/BCCustomMenberRights/index?mallID=" + Menu.mallID + "&groupID=6";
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

    var CouponCountCheck = function (target) {
        var cval = $(target).val();
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("投放量需为正整数!");
            $(target).parent("td").next().text("")
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(3)").text());
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            $(target).parent("td").next().text(thisUse)
            return;
        }
        $(target).parent("td").next().text(thisUse)
    }

    var CouponSingleCheck = function (target) {
        var cval = $(target).val();
        if (cval == "") {
            return;
        }
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            App.showTips("单次发放数量需为正整数!");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(5)").find("input").val());
        if (!(canUse > 0)) {
            $(target).val("");
            App.showTips("请先输入投放量!");
            return;
        }
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("单次发放数量不可大于投放量!");
            $(target).val(canUse);
            return;
        }
    }


    var deleteCouponRow = function (target) {
        $(target).closest("tr").remove();
    }

    var SelectCoupon = function (type) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/List?mallid=" + Menu.mallID,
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
        + " <tr>"
        + "        <td>{{=it.ID}}</td>"
        + "       <td></td>"
        + "                <td>{{=it.Name}}</td>"
        + "                  <td>{{=it.StoreCount}}</td>"
        + "                    <td>{{=it.StoreOverCount}}</td>"
        + "                    <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponCountCheck(this)'> </td>"
        + "                     <td>-</td>"
        + "                     <td>{{=it.MallOrShopName}}</td>"
        + "                     <td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
        + "             <td><input type='text' class='form-control input-inline input-small' onkeyup='Edit.CouponSingleCheck(this)'> </td>"
        + "             <td><select class='form-control' style='width: 120px'><option selected> 大众会员</option ><option>黄金会员</option><option>铂金会员</option><option>钻石会员</option></select > </td>"
        + "              <td><a class='btn btn-default green' onclick='Edit.deleteCouponRow(this)'>删除</a></td>"
        + "              </tr>"
        + "               {{}}}";

    var doAddContent = function () {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        $('#divShowReward').modal('hide');
        var list = doT.template(couponTemplate);
        $("#tblCoupon tbody").append(list(selectedCoupon));
    }

    var UpdatePutInCount = function (target) {
        updateCountRow = target;
        $("#UpdatePutInCount").val("");
        $("#UpdatePutInCount").closest('.form-group').removeClass('has-error');
        $("#divUpdatePutIn").modal("show");
    }
    var DoUpdatePutInCount = function () {
        var count = $("#UpdatePutInCount").val();
        var newpuCount = parseInt($(updateCountRow).closest("td").data("ucount") || "0");
        if (count != "" && !/^-?\d+$/.test(count)) {
            //App.showTips("调整投放量需为整数!");
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        if (parseInt(count) < 0) {
            $("#UpdatePutInCount").closest('.form-group').addClass('has-error');
            $("#UpdatePutInCount").closest('div').append('<span for="UpdatePutInCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        }
        var zf = $("input[name='updatestock']:checked").val();
        if (zf == 'False') {
            count = "-" + count;
        }

        if (parseInt(count) != 0) {
            // 剩余量
            var allCount = parseInt($(updateCountRow).find("span").text());
            if (allCount + parseInt(count) < 0) {
                App.showTips("投放量不能小于0!");
                return;
            }
            var remainCount = parseInt($(updateCountRow).closest("tr").find("td:eq(6)").text());
            newpuCount = newpuCount + parseInt(count);
            $(updateCountRow).closest("td").data("ucount", newpuCount);
            $(updateCountRow).closest("tr").find("td:eq(5)").data("val", parseInt(remainCount + newpuCount));
            $(updateCountRow).find("span").text(parseInt(remainCount + newpuCount));
        }
        updateCountRow = null;
        $("#divUpdatePutIn").modal("hide");
    }

    var ConfirmClose = function () {
        window.close()
    }
    return {
        init: function () {
            initContorll();
        },
        SelectCoupon: SelectCoupon,
        doAddContent: doAddContent,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,
        deleteCouponRow: deleteCouponRow,
        UpdatePutInCount: UpdatePutInCount,
        DoUpdatePutInCount: DoUpdatePutInCount,
        ConfirmClose: ConfirmClose
    }
}();