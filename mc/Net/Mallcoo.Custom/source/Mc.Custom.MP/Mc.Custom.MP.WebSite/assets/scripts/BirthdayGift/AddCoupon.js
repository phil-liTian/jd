var AddCoupon = function () {
    var form = $('#formConfig');

    var Initial = function () {

        $('[data-toggle="tooltip"]').tooltip();

        $("#IsQuota").change(function () {
            if ($(this).is(':checked')) {
                $(".isQuota").show();
                $(this).val("1");
            }
            else {
                $(this).val("0");
                $(".isQuota").hide();
            }
        });

    };

    var SelectCoupon = function () {
        var channel = $("#CouponChannel").val();
        if (channel == null || channel == "") {
            App.showTips('请选择发券渠道!');
            return;
        }
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $("#hxTitle").data("type", "1").text("新增券");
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
    };

    var couponTemplate = "{{if(it!=null){}}"
    + " <tr>"
    + "        <td data-no='{{=it.RuleNo}}'>{{=it.ID}}</td>"
    + "<td>{{=it.TypeName}}</td>"
    + "                <td data-subtitle='{{=it.Subtitle}}'>{{=it.Name}}</td>"
    + "                  <td>{{=it.StoreCount}}</td>"
    + "                    <td>{{=it.StoreOverCount}}</td>"
    + "                    <td><input type='text' class='form-control input-inline input-small' onkeyup='AddCoupon.CouponCountCheck(this)'> </td>"
    + "                     <td>-</td>"
    + "                     <td>{{=it.MallOrShopName}}</td>"
    + "                     <td>{{=(it.IsPwdForVerify?'否':'是')}}</td>"
    + "             <td><input type='text' class='form-control input-inline input-small' placeholder='不填代表不限制' onkeyup='AddCoupon.CouponSingleCheck(this)'> </td>"
    + "             <td><div class='fileupload fileupload-new' style='margin-bottom: 5px;' data-provides='fileupload'> <div class=‘fileupload-new thumbnail’ style='width: 50px; margin-bottom: 5px;overflow:hidden;'> <img id='photoUrl{{=it.ID}}' style='width: 50px;' defaultsrc='//i1.mallcoo.cn/sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7_500x1_3_0_0.jpg' src='//i1.mallcoo.cn/sp_mall/82de37a0-db14-4c23-aca9-58900758c2e7_500x1_3_0_0.jpg' alt=''/> </div> <div style='height:25px;'> <input type='file' style='display: none;' id='photoUploadify{{=it.ID}}'/><input type='hidden' class='m-wrap' id='icon{{=it.ID}}' name='Icon{{=it.ID}}'> </div> <div id='divQueueForUploadify{{=it.ID}}' style='margin-top:5px;'></div>  </div></td>"
    + "              <td><a class='btn btn-default green' onclick='AddCoupon.deleteCouponRow(this)'>删除</a></td>"
    + "              </tr>"
    + "               {{}}}";
 
    var doAddContent = function () {

        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }
        var pageContent = $('form');

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {
                mallId: Menu.mallID,
                ruleID: selectedCoupon.ID,
                couponChannel: $("#CouponChannel").val(),
            },
            url: "/BirthdayGift/CheckGiftCoupon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {

                    if (res.success) {

                        $('#divShowReward').modal('hide');
                        var list = doT.template(couponTemplate);
                        $("#tblCoupon tbody").append(list(selectedCoupon));
                        handleUploadify(selectedCoupon.ID);

                    } else {
                        App.showTips("券 " + selectedCoupon.Name + " 已添加,请勿重复添加!");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('添加券失败，请重试!');
            }
        });

    }

    var deleteCouponRow = function (target) {
        $(target).closest("tr").remove();
    }
    var Reload = function () {
        window.location.reload();
    }

    var CouponCountCheck = function (target) {
        var cval = $(target).val();
        if (!Tools.isPositiveNum(cval)) {
            $(target).val("");
            $(target).closest("td").data("srcval", "").data("val", "");
            App.showTips("投放量需为正整数!");
            $(target).closest("tr").find("td:eq(6)").text("");
            return;
        }
        var canUse = parseInt($(target).closest("tr").find("td:eq(4)").text());
        var thisUse = parseInt(cval);
        if (thisUse > canUse) {
            App.showTips("投放量不可大于可用数量!");
            $(target).val(canUse);
            $(target).closest("td").data("srcval", canUse).data("val", canUse);
            $(target).closest("tr").find("td:eq(6)").text(canUse);
            return;
        }
        $(target).closest("td").data("srcval", thisUse).data("val", thisUse);
        $(target).closest("tr").find("td:eq(6)").text(thisUse);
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
        var canUse = parseInt($(target).closest("tr").find("td:eq(5)").data("val") || "0");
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




    var ShowTab = function (type) {

        if (type == 1) {
            $('.caption').text('生日礼发券配置');
            $('.caption').data('val', '1');
        } else {
            $('.caption').text('升级礼发券配置');
            $('.caption').data('val', '2');
        }
        return false;
    };

    var SaveCoupon = function () {
        var pageContent = $('form');

        var channel = $("#CouponChannel").val();
        if (channel == null || channel == "") {
            App.showTips('请选择发券渠道!');
            return;
        }

        // 奖励券
        var checkFlag = true;
        var CouponRuleList = [];

        var coupons = $("#tblCoupon tbody tr");
        if (coupons.length == 0) {
            App.showTips('请选择需要投放的券!');
            return;
        } else {
            $.each(coupons, function (index, coupon) {
                var cobj = {};
                cobj.RuleID = $.trim($(coupon).find("td:eq(0)").text());
                cobj.TypeName = $.trim($(coupon).find("td:eq(1)").text());
                cobj.RuleNo = $(coupon).find("td:eq(0)").data("no");
                cobj.PutID = "0";// $.trim($(coupon).find("td:eq(1)").text()) || "0";
                cobj.Name = $.trim($(coupon).find("td:eq(2)").text());
                cobj.SubName = $.trim($(coupon).find("td:eq(2)").data("subtitle"));
                cobj.StoreCount = $.trim($(coupon).find("td:eq(3)").text());
                cobj.StoreOverCount = $.trim($(coupon).find("td:eq(4)").text());
                cobj.CouponChannel = channel;
                cobj.MallID = Menu.mallID;

                // 投放量
                var putInCount = $(coupon).find("td:eq(5)").data("srcval") || "0";
                if (parseInt(putInCount) <= 0) {
                    checkFlag = false;
                    App.showTips('券的投放量需大于0!');
                    return false;
                }

                cobj.UpdatePutInCount = $(coupon).find("td:eq(5)").data("ucount");//
                cobj.PutInCount = parseInt(putInCount);

                cobj.RemainCount = $.trim($(coupon).find("td:eq(6)").text());
                cobj.MallOrShopName = $.trim($(coupon).find("td:eq(7)").text());
                cobj.IsPwdForVerify = $.trim($(coupon).find("td:eq(8)").text()) == "是" ? true : false;

                // 限定月领取数量
                var sendCount = $(coupon).find("td:eq(9)").find("input").val() || "0";
                if (parseInt(sendCount) < 0) {
                    checkFlag = false;
                    App.showTips('限定月领取数量需大于0!');
                    return false;
                }
                cobj.RewardCount = parseInt(sendCount);
                var couponIcon = $(coupon).find("td:eq(10)").find("img").data("url");//券图片
                if(couponIcon != null && couponIcon != ""){
                    cobj.Icon = couponIcon;
                }
                CouponRuleList.push(cobj);
            });
        }
        if (!checkFlag) {
            return;
        }

        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {
                fromdata: JSON.stringify(CouponRuleList),
                mallId: Menu.mallID,
            },
            url: "/BirthdayGift/SaveGiftCoupon",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        if (res.success) {
                            location.href = "/BirthdayGift/Index?mallID=" + Menu.mallID + "&groupID=" + $("#groupID").val();;
                        }
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });


        return false;
    };

    var handleUploadify = function (ruleID) {
        var photoid = "photoUploadify" + ruleID;
        var divid = "divQueueForUploadify" + ruleID;
        var urlid = "photoUrl" + ruleID;
        var iconid = "icon" + ruleID;

        App.uploadifive(photoid, "上传", 50, 25, divid, App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.fileType != "png" && resJSON.fileType != "jpg" && resJSON.fileType != "jpeg") {
                    window.alert("图片格式不正确！");
                    return false;
                }
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#" + urlid).attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 1));
                        $("#" + iconid).val(App.img_folder + "/" + resJSON.filePath);
                        $("#" + urlid).data("url", App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    };

    return {
        init: function () {
            Initial();
        },
        SelectCoupon: SelectCoupon,
        CouponCountCheck: CouponCountCheck,
        CouponSingleCheck: CouponSingleCheck,
        doAddContent: doAddContent,
        ShowTab: ShowTab,
        SaveCoupon: SaveCoupon,
        Reload: Reload,
        deleteCouponRow: deleteCouponRow,
        handleUploadify: handleUploadify,
    };
}();