var Edit = function () {
    var form = $('#formTuan');
    var formRemark = $('#formRemark');
    var formStock = $('#formStock');
    var categoryForm = $("#formTuanCategory");
    var remarkIndex = -1;//
    var addStock = 1;
    var selShopIdList = [];
    // 新增、编辑
    var postData = function () {
        //$('#type').removeAttr("disabled");
        //$('#buyLimit').removeAttr("disabled");
        //$('.make-switch').bootstrapSwitch('setActive', true);//启用
        //$('#price').removeAttr("disabled");

        var tuanid = $("#id").val();
        if (tuanid > 0) {
            //获取券信息
            var coupinfoList = $("#tbCoupon").find('input[type="hidden"]');
            coupinfoList.each(//使用数组的循环函数 循环这个input数组    
                function () {
                    var couponExpiredata = {};
                    var isfixed = $(this).data("isfiexeddate");
                    if (isfixed == "True") {
                        couponExpiredata.IsFixedDate = isfixed;
                        couponExpiredata.FixedDateEnd = $(this).val();
                        couponInDateData.push(couponExpiredata);
                    }
                })
        }

        if (form.validate().form()) {
            //debugger;
            if (!validCouponData()) { ShowError("请添加券信息"); return false; }

            //支持退款开启时，至少选择一种退款方式（随时退 / 过期自动退）
            if ($('#CanRefundSwitch').is(':checked')) {
                if (!$('#CanRefund').is(':checked') && !$("#ExpireAutoRefund").is(":checked")) {
                    ShowError("请选择退款方式");
                    return false;
                }
            }

            var needMallCard = $('#needMallCard').is(':checked');
            //是否付费会员专享
            var paidMembersOnly = $('#paidMembersOnly').is(':checked');
            var mallCardTypes = [];

            var paidMemberCardLevels = [];
            if (needMallCard) {
                $("input[name='MallCardTypes']:checked").each(function (i, o) {
                    mallCardTypes.push({ Id: $(this).val(), Name: $(this).attr('data-name') });
                });
                //未开启会员专享
                if (!paidMembersOnly) {
                    $("#mallCardCheckboxDiv input[name='PaidMemberCardLevels']:checked").each(function (i, o) {
                        paidMemberCardLevels.push({ Id: $(this).val(), Name: $(this).attr('data-name') });
                    });
                }
                if (mallCardTypes.length == 0 && paidMemberCardLevels.length == 0) { ShowError("请选择会员卡类型"); return false; }
            }


            if (paidMembersOnly) {
                paidMemberCardLevels = [];
                $("#paidMemberGradesChecxBoxDiv input[name='PaidMemberCardLevels']:checked").each(function (i, o) {
                    paidMemberCardLevels.push({ Id: $(this).val(), Name: $(this).attr('data-name') });
                });
                if (paidMemberCardLevels.length == 0) { ShowError("请选择付费会员卡类型"); return false; }
            }

            //校验分账业务

            //开启分账,则打开校验
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            if (enableShareProfit) {

                var isCheckCouponAmount = true;
                arrCouponData.forEach(function (coupon, index) {
                    if (coupon.CouponAmount == null || parseInt(coupon.CouponAmount) <= 0) {
                        isCheckCouponAmount = false;
                        return;
                    }
                });

                if (!isCheckCouponAmount) {
                    ShowError("券单价不能为空并且不能小于0.01");
                    return false;
                }

                if ($("#singleOrderLimitCb").is(":checked") == false) {
                    ShowError("开启分账开关，单笔订单限购必填");
                    return false;
                }
                var singleBuyLimit = parseInt($("#singleBuyLimit").val());
                var goodsCount = parseInt($("#tuanGoodsCount").val());
                if (arrCouponData.length > 0 && arrCouponData.length * singleBuyLimit > 20 || goodsCount * singleBuyLimit>20) {
                    ShowError("单笔订单限购数量X券总数不能大于20"); return false;
                }
            }


            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            //过滤xss
            formData.Detail = window.filterXSSVal(formData.Detail);
            formData.Readme = window.filterXSSVal(formData.Readme);

            formData.CategoryId = $("#category").val();
            if ($("#autoRefund").css("display") == "none") {
                formData.ExpireAutoRefund = "false";
                formData.BuyerMessageRequest = "false";
                formData.CanRefund = "false";
            } else {
                formData.CanRefund = $('#CanRefund').is(':checked') ? "true" : "false";
                formData.ExpireAutoRefund = $("#ExpireAutoRefund").is(":checked");
                formData.BuyerMessageRequest = $('#buyerRequired').is(':checked') ? "true" : "false";
            }
            formData.BuyerMessageTitle = $('#buyerMsgTitle').val();
            formData.BuyerMessageTip = $('#buyerMsgTip').val();
            formData.NeedMallCard = needMallCard;

            if ($("#divPaidMembersOnly").css("display") == "none") {
                formData.PaidMembersOnly = false;
            } else {
                formData.PaidMembersOnly = $('#paidMembersOnly').is(':checked');
            }
            formData.Price = $('#price').val() > 0 ? $('#price').val() : 0;
            formData.MarketPrice = $('#marketPrice').val() > 0 ? $('#marketPrice').val() : 0;
            formData.MallCardTypes = mallCardTypes;
            formData.PaidMemberCardLevels = paidMemberCardLevels;
            formData.Remarks = getRemarkData();
            formData.AllowPaPayOnly = $('#allPaPayOnly').is(':checked');
            formData.IsNotShow = $("#isNotShow").is(":checked");
            formData.IsHidePresetBuy = $("#isHidePresetBuy").is(":checked");
            formData.BuyMinLimit = $("#buyMinLimit").val();
            formData.BuyLimit = $("#buyLimit").val() > 0 ? $("#buyLimit").val() : 0;

            formData.IsAllowScoreDeduct = enableShareProfit == false && $("#isAllowScoreDeduct").is(":checked");
            formData.GroupMasterPrice = enableShareProfit == false && $('#groupMasterPrice').val() > 0 ? $('#groupMasterPrice').val() : 0;

            formData.IsAllowDynamicDeduct = enableShareProfit == false && $("#isAllowDynamicDeduct").is(":checked");
            formData.TuanPayAmount = enableShareProfit == false &&  $('#tuanPayAmount').val() > 0 ? $('#tuanPayAmount').val() : 0;
            formData.GroupPayAmount = enableShareProfit == false &&  $('#groupPayAmount').val() > 0 ? $('#groupPayAmount').val() : 0;
            formData.GroupMasterPayAmount = enableShareProfit == false &&  $('#groupMasterPayAmount').val() > 0 ? $('#groupMasterPayAmount').val() : 0;
            formData.TuanPayScore = enableShareProfit == false &&  $('#tuanPayScore').val() > 0 ? $('#tuanPayScore').val() : 0;
            formData.GroupPayScore = enableShareProfit == false &&  $('#groupPayScore').val() > 0 ? $('#groupPayScore').val() : 0;
            formData.GroupMasterPayScore = enableShareProfit == false &&  $('#groupMasterPayScore').val() > 0 ? $('#groupMasterPayScore').val() : 0;

            //周期性限购参数
            formData.BuyLimitParams = {};
            var buyLimitdata = {};
            buyLimitdata.GeneralBuyLimit = $("#buyLimit").val() > 0 ? $("#buyLimit").val() : 0;
            buyLimitdata.DayBuyLimit = $('#cyclicalLimitCb').is(":checked") && $('#cyclicLimitType').val() == 1 && $('#cyclicLimit').val() > 0 ? $('#cyclicLimit').val() : 0;
            buyLimitdata.WeekBuyLimit = $('#cyclicalLimitCb').is(":checked") && $('#cyclicLimitType').val() == 2 && $('#cyclicLimit').val() > 0 ? $('#cyclicLimit').val() : 0;
            buyLimitdata.MonthBuyLimit = $('#cyclicalLimitCb').is(":checked") && $('#cyclicLimitType').val() == 3 && $('#cyclicLimit').val() > 0 ? $('#cyclicLimit').val() : 0;
            buyLimitdata.SingleBuyLimit = $('#singleOrderLimitCb').is(":checked") && $('#singleBuyLimit').val() > 0 ? $('#singleBuyLimit').val() : 0;
            formData.BuyLimitParams = buyLimitdata;
            //会员优惠价
            var isOpenMemberLevelDiscount = $('#isOpenMemberLevelDiscount').is(':checked');


            formData.PaidMemberCardDiscount = [];
            formData.MallCardDiscount = [];
            var paidMemberCardDiscount = [];

            var memberCardDiscount = [];

            //开通会员优惠
            if (parseInt(formData.Type) != 2 && enableShareProfit == false && isOpenMemberLevelDiscount) {
                var tuanPrice = $("#price").val();
                var tuanPayAmount = $('#tuanPayAmount').val() > 0 ? $('#tuanPayAmount').val() : 0;
                var tuanPayScore = $('#tuanPayScore').val() > 0 ? $('#tuanPayScore').val() : 0;
                var isCheckMemberPass = true;
                var memberWarnName = "";
                $(".paidMemberCardDiscountStyle").each(function () {
                    var paidMemberDiscountPrice = $(this).find("input.originalPriceInfo").val();
                    var paidMemberCardName = $(this).find("input.originalPriceInfo").attr("data-cardName");
                    if (parseFloat(paidMemberDiscountPrice) > parseFloat(tuanPrice)) {
                        memberWarnName = paidMemberCardName;
                        isCheckMemberPass = false;
                        return;
                    }
                });
                //校验付费会员金额
                if (!isCheckMemberPass) {
                    App.unblockUI(pageContent);
                    ShowError(memberWarnName + "价格不能高于团购价");
                    return false;
                }

                $(".memberCardDiscountStyle").each(function () {
                    var memberDiscountPrice = $(this).find("input.originalPriceInfo").val();
                    var memberCardName = $(this).find("input.originalPriceInfo").attr("data-cardName");
                    if (parseFloat(memberDiscountPrice) > parseFloat(tuanPrice)) {
                        memberWarnName = memberCardName;
                        isCheckMemberPass = false;
                        return;
                    }

                });
                //校验会员卡金额
                if (!isCheckMemberPass) {
                    App.unblockUI(pageContent);
                    ShowError(memberWarnName + "价格不能高于团购价");
                    return false;
                }

                $(".paidMemberCardDiscountStyle").each(function () {
                    var paidMemberCardDiscountInfo = {};
                    var paidMemberDiscountPrice = $(this).find("input.originalPriceInfo").val();
                    var paidMemberCardName = $(this).find("input.originalPriceInfo").attr("data-cardName");
                    var paidMemberCardId = $(this).find("input.originalPriceInfo").attr("data-cardId");
                    var paidMemberDiscountPayAmount = $(this).find('input.payAmountInfo').val();
                    var paidMemberDiscountPayScore = $(this).find('span[data-name="useScore"]').attr("data-Score");

                    paidMemberCardDiscountInfo.Id = paidMemberCardId;
                    paidMemberCardDiscountInfo.Name = paidMemberCardName;
                    paidMemberCardDiscountInfo.Price = paidMemberDiscountPrice;
                    paidMemberCardDiscountInfo.PayAmount = paidMemberDiscountPayAmount;
                    paidMemberCardDiscountInfo.PayScore = paidMemberDiscountPayScore;
                    if (paidMemberDiscountPrice == "" || paidMemberDiscountPrice == 0 || parseFloat(paidMemberDiscountPrice) <= 0) {
                        paidMemberCardDiscountInfo.Price = tuanPrice;
                        paidMemberCardDiscountInfo.PayAmount = tuanPayAmount;
                        paidMemberCardDiscountInfo.PayScore = tuanPayScore;
                    }
                    paidMemberCardDiscount.push(paidMemberCardDiscountInfo);
                });


                $(".memberCardDiscountStyle").each(function () {
                    var memberCardDiscountInfo = {};
                    var memberDiscountPrice = $(this).find("input.originalPriceInfo").val();
                    var memberCardName = $(this).find("input.originalPriceInfo").attr("data-cardName");
                    var memberCardId = $(this).find("input.originalPriceInfo").attr("data-cardId");
                    var memberDiscountPayAmount = $(this).find('input.payAmountInfo').val();
                    var memberDiscountPayScore = $(this).find('span[data-name="useScore"]').attr("data-Score");

                    memberCardDiscountInfo.Id = memberCardId;
                    memberCardDiscountInfo.Name = memberCardName;
                    memberCardDiscountInfo.Price = memberDiscountPrice;
                    memberCardDiscountInfo.PayAmount = memberDiscountPayAmount;
                    memberCardDiscountInfo.PayScore = memberDiscountPayScore;
                    if (memberDiscountPrice == "" || memberDiscountPrice == 0 || parseFloat(memberDiscountPrice) <= 0) {
                        memberCardDiscountInfo.Price = tuanPrice;
                        memberCardDiscountInfo.PayAmount = tuanPayAmount;
                        memberCardDiscountInfo.PayScore = tuanPayScore;
                    }
                    memberCardDiscount.push(memberCardDiscountInfo);
                });

            }

            formData.PaidMemberCardDiscount = paidMemberCardDiscount;
            formData.MallCardDiscount = memberCardDiscount;
            formData.IsOpenMemberLevelDiscount = parseInt(formData.Type) != 2 && enableShareProfit == false ? isOpenMemberLevelDiscount : false;

            formData.AllowShare = $("#isAllowShare").is(":checked");
            //适用范围
            /*formData.IsOpenScope = $("#IsOpenScope").is(":checked");
            if (formData.IsOpenScope) {
                formData.ScopeType = $("input[type='radio'][name='ScopeType']:checked").val();
                if (formData.ScopeType == 2) {
                    if (Edit.selShopIdList.length < 1) {
                        App.unblockUI(pageContent);
                        ShowError("请选择适用范围的适用商户");
                        return false;
                    }
                    formData.ShopIDList = Edit.selShopIdList;

                } else {
                    formData.ShopIDList = [];
                }
            } else {
                formData.ScopeType = 0;
                formData.ShopIDList = [];
            }*/

            //退款审核
            formData.NeedRefundAudit = $('#CanRefund').is(":checked") && $('#needRefundAudit').is(":checked") ? "true" : "false";

            var bt = $('#beginTime_time').val();
            if (bt != "") {
                formData.BeginTime += " " + bt;
            }
            var et = $('#endTime_time').val();
            if (et != "") {
                formData.EndTime += " " + et;
            }
            var sbt = $('#showBeginTime_time').val();
            if (sbt != "") {
                formData.ShowBeginTime += " " + sbt;
            }
            var set = $('#showEndTime_time').val();
            if (set != "") {
                formData.ShowEndTime += " " + set;
            }

            var expireMinutes = 0;
            if ($('#type').val() == 2) {
                if ($("#groupExpiresDay").val() > 0) {
                    expireMinutes = expireMinutes + ($("#groupExpiresDay").val()) * 24 * 60;
                }
                if ($("#groupExpiresHour").val() > 0) {
                    expireMinutes = expireMinutes + ($("#groupExpiresHour").val()) * 60;
                }
                if ($("#groupExpiresMinute").val() > 0) {
                    expireMinutes = expireMinutes + parseInt($("#groupExpiresMinute").val());
                }

                formData.IsFormedAtMaturity = $("#isFormedAtMaturity").is(':checked');
            }
            else {
                formData.IsFormedAtMaturity = false;
            }

            formData.GroupExpire = expireMinutes;

            var bigImg = $("#bigImage");
            var bigImgInfo = bigImg.attr("photowidth") + "*" + bigImg.attr("photoheight");
            //设置小图
            formData.SmallImage = $('#ckSmallImage').is(':checked') ? $('#smallImage').val() : "";

            var smallImg = $("#smallImage");
            var smallImgInfo = smallImg.attr("photowidth") + "*" + smallImg.attr("photoheight");

            var shareImg = $("#sharePicture");
            var shareImgInfo = shareImg.attr("photowidth") + "*" + shareImg.attr("photoheight");

            var hShareImg = $("#h5SharePicture");
            var hShareImgInfo = hShareImg.attr("photowidth") + "*" + hShareImg.attr("photoheight");

            var postData = {
                formData: encodeURIComponent(JSON.stringify(formData)),
                couponData: JSON.stringify(arrCouponData),
                bigImageWH: bigImgInfo,
                smallImageWH: $('#ckSmallImage').is(':checked') ? smallImgInfo : "*",
                shareImageWH: shareImgInfo,
                hShareImageWH: hShareImgInfo,
                initVersion: $('#initVersion').val(),//验证多人同时修改
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/Tuan/DoEditTuan",
                success: function (res) {
                    App.unblockUI(pageContent);
                    //$('#type').attr("disabled", "disabled");
                    //$('#buyLimit').attr("disabled", "disabled");
                    //$('.make-switch').bootstrapSwitch('setActive', false);//禁用
                    //$('#price').attr("disabled", "disabled");
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.err == undefined ? "保存成功" : res.err, 1500, function () {
                                if ($('#id').val() > 0)
                                    window.close();
                                else
                                    location.href = "/tuan/tuanList" + location.search;
                            });
                        }
                        else {
                            //if (formData.ID == 0) {
                            //    App.showTips(res.err, 3000, function () {
                            //        location.href = "/tuan/tuanList" + location.search;
                            //    });
                            //}
                            //else
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    //加载上传图片信息738*410
    var handleUploadifyBigImage = function () {


        var widthNumber = 0;
        var heightNumber = 0;

        var imageShowType = $("#hidImageShowType").val();

        if (imageShowType == 1) {
            widthNumber = 738;
            heightNumber = 410;
        }
        else {
            widthNumber = 750;
            heightNumber = 750;
        }

        $('.bigImageUploadifyRef').cropper({
            message: {
                'iframeUrl': Menu.$SiteDomain_MP + 'a/publicpage/cropper'
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
                'buttonText': "上传"
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [widthNumber, heightNumber],
                'autoCropWidth': widthNumber,
                'autoCropHeight': heightNumber,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "bigImageUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#imgBigImage").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#bigImage").val(App.img_folder + "/" + resJSON.filePath);
                    $('#bigImage').attr("photowidth", widthNumber).attr("photoheight", heightNumber);
                }
            }
        })
    }

    //验证头图尺寸
    function checkHeaderImg(pw, ph) {
        var result = false;
        if (pw == ph) {
            result = true;
        }
        if (pw == 738 && ph == 410) {
            result = true;
        }
        return result;
    }

    //加载上传图片信息360*360
    var handleUploadifySmallImage = function () {

        $('.smallImageUploadifyRef').cropper({
            message: {
                'iframeUrl': Menu.$SiteDomain_MP + 'a/publicpage/cropper'
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
                'buttonText': "上传"
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [1, 1],
                'autoCropWidth': 360,
                'autoCropHeight': 360,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "smallImageUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#imgSmallImage").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#smallImage").val(App.img_folder + "/" + resJSON.filePath);
                    $('#smallImage').attr("photowidth", 360).attr("photoheight", 360);
                }
            }
        })
    }

    //加载上传图片信息500*400
    var handleUploadifySharePicture = function () {
        $('.LogoUploadifyRefSharePictureRef').cropper({
            message: {
                'iframeUrl': Menu.$SiteDomain_MP + 'a/publicpage/cropper'
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [5, 4],
                'autoCropWidth': 500,
                'autoCropHeight': 400,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "LogoUploadifyRefSharePictureRef") {
                    var resJSON = data.resJSON;
                    $("#imgSharePicture").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#sharePicture").val(App.img_folder + "/" + resJSON.filePath);
                    $('#sharePicture').attr("photowidth", 500).attr("photoheight", 400);
                }
            }
        })
    }

    //加载上传图片信息200*200
    var handleUploadifyH5SharePicture = function () {
        $('.h5SharePictureUploadifyRef').cropper({
            message: {
                'iframeUrl': Menu.$SiteDomain_MP + 'a/publicpage/cropper'
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
                'buttonText': "上传"
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 2,
                'fixedNumber': [1, 1],
                'autoCropWidth': 200,
                'autoCropHeight': 200,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "h5SharePictureUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#imgH5SharePicture").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 200, 1));
                    $("#h5SharePicture").val(App.img_folder + "/" + resJSON.filePath);
                    $('#h5SharePicture').attr("photowidth", 200).attr("photoheight", 200);
                }
            }
        })
    }


    //查询团购分类
    var initCategory = function () {

        var optionStr = "";
        var categoryId = 0;
        var mallID = $('#mallID').val();
        var rqData = {
            mallID: mallID,
        };

        $.ajax({
            type: "GET",
            data: rqData,
            url: "/Tuan/GetCategorys",
            success: function (res) {
                if (res != null && res != "") {

                    categoryId = $("#categoryId").val();
                    optionStr += "<option value=''>请选择</option>";
                    $.each(res.Categorys, function (i, item) {

                        //<optgroup label="多人拼团">多人拼团</optgroup> 
                        if (item.ID == categoryId) {
                            if (item.Status != 1) {
                                optionStr += "<optgroup label='" + item.Name + "'></optgroup> ";
                            } else {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            }
                        }
                        else {
                            if (item.Status != 1) {
                                optionStr += "<optgroup label='" + item.Name + "'></optgroup> ";
                            } else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        }
                    });
                    $("#category").html(optionStr);
                }
            },
            error: function (res) {
                App.showTips("获取分类失败，请重试!");
            }
        });
    }

    //请求卡券页面
    var getCouponView = function (mallid) {
        ruleIdCheckedArray = [];
        arrCouponData.forEach(function (coupon, index) {
            if ($.inArray(coupon.CVRID, ruleIdCheckedArray) < 0) {
                ruleIdCheckedArray.push(coupon.CVRID);
            }
        });
        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: Menu.siteUrl_CardVoucherMP + "CVRuleTemp/SelCVRule/ListMultiple?mallid=" + mallid,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }

    //弹出新增卡券窗口
    var addCoupon = function () {
        //clearText();
        //$("#hxTitle").html("新增领取内容");
        getCouponView($("#mallID").val());

        $('#divShowCoupon').modal('show');
        //$('#divShowReward').css("z-index", "10");
        //formRewardPlan.validate().resetForm();
    }
    //保存新增的卡券
    var doAddContent = function () {
        if (arrCouponData.length > 0 && arrCouponData.length == 200) {
            ShowError("每个团购最多可添加200张券"); return false;
        }
     
        var selectedCardVoucherId = $("input[name='cardVoucherRadios']:checked")[0].id;
        if (selectedCardVoucherId == "cardVoucherRadio") {

            var selectedCouponList = confirmOn();

            for (var index = 0; index < selectedCouponList.length; index++) {

                var selectedCoupon = selectedCouponList[index];

                //是否可以添加
                var isCanAdd = true;
                var trdata = {};
                for (var i = 0; i < arrCouponData.length; i++) {
                    if (selectedCoupon.ID == arrCouponData[i].CVRID) {
                        isCanAdd = false;
                        break;
                    }
                }

                var isExistCompose = false;
                for (var i = 0; i < arrCouponData.length; i++) {
                    //微信券只能添加1种且不能与猫酷券组合投放
                    if (arrCouponData[i].PlatformType == 3 || selectedCoupon.PlatformType == 3) {
                        isExistCompose = true;
                        break;
                    }
                }

                if (isExistCompose) {
                    ShowError("微信券只能添加1种且不能与猫酷券组合投放");
                    return false;
                }

                if (isCanAdd) {
                    var couponExpiredata = {};
                    var indate = "";

                    //如果券有效期是固定日期的，则添加团购结束时间与券过期时间验证
                    if (selectedCoupon.IndateType != null && selectedCoupon.IndateType == 2) {
                        couponExpiredata.IsFixedDate = true;
                        couponExpiredata.YXQ = selectedCoupon.YXQ;
                        couponExpiredata.FixedDateEnd = selectedCoupon.FixedDateEnd;
                        couponExpiredata.FixedDateBegin = selectedCoupon.FixedDateBegin;
                        couponExpiredata.CVRID = selectedCoupon.ID;//券规则id
                    }
                    indate = selectedCoupon.YXQ;

                    trdata.CardVoucherTypeName = selectedCoupon.TypeName;//种类名称
                    trdata.CardVoucherTypeID = selectedCoupon.Type;//种类id
                    //trdata.CardVoucherID = selectedCoupon.CardVoucherID;//券id
                    trdata.CardVoucherNo = selectedCoupon.RuleNo;//券编号
                    trdata.Name = selectedCoupon.Name;//券名称
                    //trdata.CoverImage = selectedCoupon.CoverImage;//封面图片
                    //trdata.StoreCount = selectedCoupon.StoreCount;//库存总数
                    trdata.StoreCount = selectedCoupon.StoreOverCount;//可用库存
                    trdata.CVRID = selectedCoupon.ID;//券规则id
                    trdata.Type = 1;
                    trdata.Provide = selectedCoupon.MallOrShopName;//发放方
                    trdata.IsSupportPassword = selectedCoupon.IsPwdForVerify ? "是" : "否";//是否支持口令验证
                    trdata.IsThirdVCode = selectedCoupon.IsThirdVCode ? "是" : "否";//是否是第三方券，第三方券不支持退款
                    //trdata.CardVoucherStatus = selectedCoupon.StatuName;
                    var shopStr = "";
                    selectedCoupon.JoinShopList.forEach(function (shop) {
                        shopStr += shop.Name + "，";
                    });
                    trdata.ProvideShopList = shopStr;
                    //券类型
                    trdata.PlatformType = selectedCoupon.PlatformType;

                    addContentTr(trdata, indate);
                    couponInDateData.push(couponExpiredata);
                }
            }
        }

        $('#divShowCoupon').modal('hide');

        //}
    }
    //添加券（TR）
    var addContentTr = function (item, indateStr) {

        //var rewardPlan = {};
        //if (sortNum == 0) {
        //    rewardPlan.ID = 0;
        //    item.SortNum = rewardPlan.SortNum = planSortNum;
        //    //rewardPlan.StartDay = startDay;
        //    //rewardPlan.EndDay = endDay;
        //    rewardPlan.CardVoucherID = item.CardVoucherID;
        //    rewardPlan.UseNumber = 0;
        //    rewardPlan.BalanceUseNumber = 0;
        //    rewardPlan.PerDayLimite = 0;
        //    rewardPlan.PerLimit = 0;
        //    rewardPlan.CardVoucherTypeID = item.CardVoucherTypeID;
        //    rewardPlan.RewardType = item.RewardType;
        //    rewardPlan.BalancePerDayLimite = 0;
        //    rewardPlan.RewardTitle = item.RewardTitle;
        //    //有效
        //    Edit.arryRewardPlan.push(rewardPlan);
        //    planSortNum = planSortNum + 1;
        //}
        //else {
        //    Edit.arryRewardPlan.forEach(function (rp, i) {
        //        if (rp.SortNum == sortNum) {
        //            if (rp.CardVoucherID != item.CardVoucherID) {
        //                rp.ID = 0;
        //            }
        //            //rp.StartDay = startDay;
        //            //rp.EndDay = endDay;
        //            rp.CardVoucherID = item.CardVoucherID;
        //            rp.UseNumber = 0;
        //            rp.BalanceUseNumber = 0;
        //            rp.PerDayLimite = 0;
        //            rp.PerLimit = 0;
        //            rp.CardVoucherTypeID = item.CardVoucherTypeID;
        //            rp.RewardType = item.RewardType;
        //            rp.BalancePerDayLimite = 0;
        //            rp.RewardTitle = item.RewardTitle;
        //            rewardPlan = rp;
        //        }
        //    })
        //}
        //var trHtml = "";
        //var editetr;
        //if (sortNum == 0) {
        //    trHtml = "<tr>";
        //}
        //else {
        //    editetr = $("input[data-name='SortNum'][ value=" + sortNum + "]").parents("tr");
        //    editetr.html("");
        //}



        var trHtml = "";
        trHtml = "<tr>";
        trHtml += "<td data-name='CardVoucherTypeName'><input data-name='ID' type='hidden' value='" + item.CVRID + "' /><input data-name='CoverImage' type='hidden' value='" + item.CoverImage + "' />";
        trHtml += item.CardVoucherTypeName + "</td>";
        trHtml += "<td data-name='CardVoucherNo'>" + item.CardVoucherNo + "</td>";
        trHtml += "<td data-name='Name'>" + item.Name + "</td>";
        //trHtml += "<td data-name='CoverImage'><img src='" + Edit.setFirstImg(item.CoverImage) + "'/></td>";

        trHtml += "<td data-name='CouponAmountTd' class='CouponShare'><input data-name='CouponAmountInput' type='text'/></td>";

        if (item.Provide == "商家") {
            if ($("#hidSupportMallCommissionValue").val() == "0") {
                trHtml += "<td data-name='MallCommissionRateTd' class='CouponShare' style='display:flex;'><input data-name='MallCommissionRateinput' readonly disabled maxlength='6' value='0'  type='text'/><span style='padding-left: 10px;'>%</span></td>";
            } else {
                trHtml += "<td data-name='MallCommissionRateTd' class='CouponShare' style='display:flex;'><input data-name='MallCommissionRateinput' maxlength='6' type='text'/><span style='padding-left: 10px;'>%</span></td>";
            }
            trHtml += "<td data-name='MallCommissionTd' class='CouponShare'></td>";
        }
        else {

            trHtml += "<td data-name='MallCommissionRateTd' class='CouponShare'>-- --</td>";
            trHtml += "<td data-name='MallCommissionTd' class='CouponShare'>-- --</td>";
        }

        trHtml += "<td data-name='ShareTd' class='CouponShare'></td>";

        trHtml += "<td data-name='StoreCount'>" + item.StoreCount + "</span></td>";
        if (item.Provide == "商家") {
            var encodeStr = encodeURIComponent(item.ProvideShopList).replace(/'/g, "%27");
            var jsStr = 'Edit.showShopList("' + encodeStr + '")';
            trHtml += "<td data-name='Provide'><a class='btn btn-xs green' onclick='" + jsStr + "'><i class='icon-reorder icon-white'></i>" + item.Provide + "</a></td>";
        }
        else if (item.Provide == "商场") {
            trHtml += "<td data-name='Provide'>" + item.Provide + "</td>";
        }
        trHtml += "<td data-name='IsSupportPassword'>" + item.IsSupportPassword + "</td>";
        trHtml += "<td data-name='IsThirdVCode'>" + item.IsThirdVCode + "</td>";
        trHtml += "<td data-name='YXQ'>" + indateStr + "</td>";
        //trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editContent(this)' style='display:none'><i class='icon-edit icon-white'></i>编辑</a><a class='btn btn-xs default black' onclick='Edit.delContent(this)'><i class='icon-trash'></i>删除</a></td>";
        trHtml += "<td><a class='btn btn-xs default black' onclick='Edit.delContent(this)'><i class='icon-trash'></i>删除</a></td>";
        trHtml += "</tr>";
        $("#tbCoupon tbody").append(trHtml);
        var enableShareProfit = $("#enableShareProfit").is(":checked");
        if (!enableShareProfit) {
            $(".CouponShare").hide();
        }
        //放入集合
        arrCouponData.push(item);
        validRefund();
    }
    //删除券（TR）
    var delContent = function (elem) {
        if (confirm("确认要删除该记录？")) {
            //isEditContent = 1;
            $(elem).parents("tr").remove();

            //if ($("#tblContent tbody tr").length == 0) {
            //    $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='16' style='text-align: center;'>暂无数据</td></tr>");
            //}
            //editTr = $(elem).parents("tr");

            var cvrID = $(elem).parents("tr").find('input[data-name="ID"]').val();

            //数据数据集合中该条数据
            arrCouponData.forEach(function (value, i) {
                if (value.CVRID == cvrID) {
                    arrCouponData.splice(i, 1);//从数组中删除元素
                }
            });

            //券信息中删除该条数据
            couponInDateData.forEach(function (value, i) {
                if (value.CVRID == cvrID) {
                    couponInDateData.splice(i, 1);//从数组中删除元素
                }
            })

            validRefund();
        }
    }
    //显示商家信息
    var showShopList = function (shoplistStr) {        
        App.showTips(decodeURIComponent(shoplistStr));
    }
    //验证券信息
    var validCouponData = function () {
        var id = $('#id').val();
        if (id == 0 && arrCouponData.length == 0) {
            return false;
        }
        return true;
    }





    //是否支持退款，包含第三方券则不支持退款
    var validRefund = function () {
        var canRefund = 1;

        arrCouponData.forEach(function (value, i) {
            if (value.IsThirdVCode == "是") {
                canRefund -= 1;
            }
        });
        //update 只选择退款switch控件
        if (canRefund < 1) {
            //$("#refundswitch .make-switch").bootstrapSwitch('setState', false);//false|取消选中，true|选中
            //$("#refundswitch .make-switch").bootstrapSwitch('setActive', false);//禁用

            $('#CanRefund').attr("checked", false).attr("disabled", true);
            //if ($('#ExpireAutoRefund').is(':checked') == false) {
            //    $("#refundswitch .make-switch").bootstrapSwitch('setState', false);//false|取消选中，true|选中
            //}
        }
        else {
            //$("#refundswitch .make-switch").bootstrapSwitch('setActive', true);//启用
            $('#CanRefund').attr("disabled", false);
        }
    }
    ////设置图片路径
    //var setFirstImg = function (photo) {
    //    if (photo) {
    //        return App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(photo, 50, 1);
    //    }
    //    else {
    //        return "";
    //    }

    //}
    //弹出新增标签窗口
    var addRemark = function () {
        if ($("#tbRemark tbody tr").length >= 3) {
            ShowError("最多添加3个标签");
            return;
        }
        $('#text').val("");//文字
        $('#order').val("");//排序
        $('#divShowRemark').modal('show');
        remarkIndex = -1;
    }
    //保存标签
    var doAddOrEditRemark = function () {
        if (formRemark.validate().form()) {
            if (remarkIndex > -1) {
                $("#tbRemark tbody tr").eq(remarkIndex).find('td[data-name="Text"]').text($('#text').val());
                $("#tbRemark tbody tr").eq(remarkIndex).find('td[data-name="Order"]').text($('#order').val());
            }
            else {
                var trHtml = "";
                trHtml = "<tr>";
                trHtml += "<td data-name='Text'>" + $('#text').val() + "</td>";//文字
                trHtml += "<td data-name='Order'>" + $('#order').val() + "</td>";//排序
                trHtml += "<td><a class='btn btn-xs green' onclick='Edit.editRemark(this)'><i class='icon-edit'></i>编辑</a>";
                trHtml += " <a class='btn btn-xs btn-danger' onclick='Edit.delRemark(this)'><i class='icon-trash'></i>删除</a></td>";
                trHtml += "</tr>";
                $("#tbRemark tbody").append(trHtml);
            }
            $('#divShowRemark').modal('hide');
        }
    }
    //编辑标签
    var editRemark = function (elem) {
        var text = $(elem).parents("tr").find('td[data-name="Text"]').text();
        var order = $(elem).parents("tr").find('td[data-name="Order"]').text();
        $('#text').val(text);//文字
        $('#order').val(order);//排序

        $('#divShowRemark').modal('show');
        remarkIndex = $(elem).parents("tr").index();
    }
    //删除标签（TR）
    var delRemark = function (elem) {
        if (confirm("确认要删除该记录？")) {
            //isEditContent = 1;
            $(elem).parents("tr").remove();

            //if ($("#tblContent tbody tr").length == 0) {
            //    $("#tblContent tbody").append("<tr id='trEmptyData'><td colspan='16' style='text-align: center;'>暂无数据</td></tr>");
            //}
            //editTr = $(elem).parents("tr");

            //var cardVoucherID = $(elem).parents("tr").find('input[data-name="ID"]').val();

            ////数据数据集合中该条数据
            //arrCouponData.forEach(function (rp, i) {
            //    if (rp.CardVoucherID == cardVoucherID) {
            //        arrCouponData.splice(i, 1);//从数组中删除元素
            //    }
            //})
        }
    }
    //获取标签列表
    var getRemarkData = function () {
        var dataArray = [];

        if ($("#tbRemark tbody tr").length > 0) {
            $("#tbRemark tbody tr").each(function (i) {
                var info = {};
                info.Text = $(this).find("td[data-name='Text']").text();
                info.Order = $(this).find("td[data-name='Order']").text();
                dataArray.push(info);
            });
        }
        return dataArray;
    }
    //弹出修改库存窗口
    var setStock = function (op) {
        addStock = op;
        var title = addStock == 1 ? "增加库存" : "减少库存";
        $('#hxSetStock').text(title);
        $('#divSetStock').modal('show');
    }
    //设置库存
    var doSetStock = function () {
        if (formStock.validate().form()) {
            var stock = parseInt($('#stock').val());
            var setStock = parseInt($('#setStock').val());
            if (addStock == 0 && setStock >= stock) {
                ShowError("库存不足减少" + setStock);
                return;
            }
            var updatedStock = addStock == 1 ? (stock + setStock) : (stock - setStock);
            $('#stock').val(updatedStock);
            $('#divSetStock').modal('hide');
        }
    }
    //操作记录，显示图片
    var showImage = function (title, src, w, h) {
        debugger;
        $('#tolTitle').html(title);
        $('#divContent').html("");
        var url = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(src.replace(/\+/g, "/"), 500, 1);
        var img = "<img style='width: " + w + "px;height:" + h + "px' src='" + url + "' alt='' />";
        $('#divContent').append(img);
        $('#divShowLog').modal('show');
    }
    //操作记录，显示描述，购买须知
    var showDesc = function (title, text) {
        $('#tolTitle').html(title);
        $('#divContent').html("");
        $('#divContent').append(text);
        $('#divShowLog').modal('show');
    }
    ////根据类型显示内容
    //var typeChanged = function () {
    //    if ($('#type').val() == 1) {
    //        $("#div_preSaled").show();
    //        $("#div_remark").show();
    //        $('#div_tuanTime + div').hide();
    //        $('.lab-detail').html("<span class='required'>*</span>团购详情：")
    //    }
    //    else {//秒杀
    //        $("#div_preSaled").hide();
    //        $("#div_remark").show();
    //        $('#preSaled').val(0);
    //        $('#div_tuanTime + div').show();
    //        $('.lab-detail').html("<span class='required'>*</span>秒杀详情：");
    //        //$('#endTime').val($('#beginTime').val());
    //    }
    //}

    var commonTuan = { divTuanDetail: true, divPreSaled: true, commonEffectInfo: true, groupInfoToZero: true, memberCardDiscount: true, divOrderShare: true };
    var flashTuan = {
        divFlashExpires: true, divFlashDetail: true, preSaleNumToZero: true, FlashEffectInfo: true, groupInfoToZero: true, memberCardDiscount: true
        , divOrderShare: true    };
    var groupTuan = {
        divGroupPeople: true, divGroupExpires: true, divGroupPrice: true, divGroupDetail: true,
        GroupEffectInfo: true, groupWarnInfo: true, divMixedPay: true, groupMasterPriceShow: true, divPreSaled: true, divOrderShare: false
    };

    var tuanControl = commonTuan;
    var getTuanType = function (type) {
        switch (type) {
            case "2": return groupTuan;
            case "3": return flashTuan;
            default: return commonTuan;
        }
    };

    //根据类型显示内容
    var typeChanged = function () {

        tuanControl = getTuanType($('#type').val());
        //团购详情
        if (tuanControl.divTuanDetail) {
            $('.lab-detail').html("<span class='required'>*</span>团购详情：")
        }
        if (tuanControl.divGroupDetail) {
            $('.lab-detail').html("<span class='required'>*</span>拼团详情：")
        }
        //秒杀详情
        if (tuanControl.divFlashDetail) {
            $('.lab-detail').html("<span class='required'>*</span>秒杀详情：");
        }
        //拼团成团人数
        if (tuanControl.divGroupPeople) {
            $("#divGroupPeople").show();
        }
        else {
            $("#divGroupPeople").hide();
        }
        //拼团有效期
        if (tuanControl.divGroupExpires) {
            $("#divGroupExpires").show();
        }
        else {
            $("#divGroupExpires").hide();
        }

        //拼团价
        if (tuanControl.divGroupPrice) {
            $("#divGroupPrice").show();
        }
        else {
            $("#divGroupPrice").hide();
        }

        //预设购买人数
        if (tuanControl.divPreSaled) {
            $("#div_preSaled").show();
        }
        else {
            $("#div_preSaled").hide();
        }
        if (tuanControl.preSaleNumToZero) {
            $('#preSaled').val(0);
        }

        if (tuanControl.commonEffectInfo) {
            $('#div_tuanTime + div').text("");
            $('#div_tuanTime + div').hide();
        }

        //秒杀团购生效时间提示
        if (tuanControl.FlashEffectInfo) {
            $('#div_tuanTime + div').text("推荐有效时间在1个小时以内");
            $('#div_tuanTime + div').show();
        }
        //拼团团购生效时间提示
        if (tuanControl.GroupEffectInfo) {
            $('#div_tuanTime + div').text("");
            $('#div_tuanTime + div').hide();
        }
        //拼团提示
        if (tuanControl.groupWarnInfo) {
            $("#groupWarnInfo").show();
        }
        else {
            $("#groupWarnInfo").hide();
        }
        //拼团成团人数，拼团有效期以及拼团价
        if (tuanControl.groupInfoToZero) {
            $("#groupPeopleNumber").val(0);
            $("#groupExpire").val(0);
            $("#groupPrice").val(0);
        }
        //拼主价
        if (tuanControl.groupMasterPriceShow) {
            $("#divGroupMasterPrice").show();
        }
        else {
            $("#divGroupMasterPrice").hide();
        }
        //会员优惠
        if (tuanControl.memberCardDiscount) {
            //开启分账
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            if (enableShareProfit) {
                $("#divOpenMemberCardDiscount").hide();
            }
            else {
            $("#divOpenMemberCardDiscount").show();
            }
            var allowMemberCardDiscount = $("#isOpenMemberLevelDiscount").is(":checked");
            if (allowMemberCardDiscount) {
                $(".memberCardDiscountStyle").show();
                $(".paidMemberCardDiscountStyle").show();
            }
            else {
                $(".memberCardDiscountStyle").hide();
                $(".paidMemberCardDiscountStyle").hide();
            }
        }
        else {
            $("#divOpenMemberCardDiscount").hide();
            $(".memberCardDiscountStyle").hide();
            $(".paidMemberCardDiscountStyle").hide();
        }
    }
    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };

    //隐藏列表展示时 适用范围也隐藏
   /* var hideIsOpenScope = function (isHide) {
        if (isHide) {
            $("#IsOpenScopeDiv").hide();
            $(".IsOpenScopeClass").hide();
        } else {
            $("#IsOpenScopeDiv").show();
            $(".IsOpenScopeClass").show();
        }
        doToggle("IsOpenScope", true);
        $("#seller_ShopChoose").hide();
        checkClick("ScopeType", 0);
        $("#spShopCount").html(0);
        Edit.selShopIdList = [];
    }*/

    var showTimeHandle = function () {
        var checked = $("#isNotShow").is(":checked");
        if (checked)
            $("#showTime").hide();
        else
            $("#showTime").show();

       // hideIsOpenScope(checked);
    }
    //初始化数据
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
                    //validInput: true,
                },
                Category: {
                    required: true,
                },
                Stock: {
                    required: true,
                    digits: true,
                    min: 1,
                },
                BuyLimit: {
                    required: true,
                    digits: true,
                    max: 99999,
                    min: 1
                },
                BuyMinLimit: {
                    required: true,
                    digits: true,
                    min: 1,
                    max: 99,
                    compareMinLimitCount: true,
                },
                CanRefundSwitch: {
                    validateRefund: true,
                },
                BuyerMessageTitle: {
                    buyerMsgTitleCheck: true,
                },
                BuyerMessageTip: {
                    buyerMsgTipCheck: true,
                },
                MarketPrice: {
                    //required: true,
                    number: true,
                    //min: 0.01,
                    MarketPriceRules: true
                },
                Price: {
                    required: true,
                    number: true,
                    min: 0.01,
                    comparePrice: true,
                    decimalPriceChecked: true,
                    couponAmountComparePriceCheck: true,
                },
                EndTime: {
                    endTimeCompareTuanBeginTime: true,
                    endCompareTimeNow: true,
                    validateTicket: true
                },
                BigImage: {
                    required: true
                },
                //Detail: {
                //    required: true
                //},
                //Readme: {
                //    required: true
                //},
                ShowEndTime: {
                    showEndCompareShowBeginTime: true,
                    showEndCompareTimeNow: true,
                    //showEndCompareEndTime: true,
                },
                PreSaled: {
                    required: true,
                    digits: true,
                },
                Weight: {
                    required: true,
                    digits: true,
                },
                Detail: {
                    required: true
                },
                Readme: {
                    required: true
                },

                GroupPeopleNumber: {
                    digits: true,
                    checkGroupNumber: true,
                    checkGroupNumberNotNull: true
                }
                ,
                GroupExpiresHour: {

                    checkGroupExpireHour: true,
                    checkGroupExpireHourTime: true

                },
                GroupExpiresMinute: {
                    checkGroupExpireMinute: true,
                    checkGroupExpireMinuteTime: true
                },
                GroupExpiresDay: {
                    checkGroupExpire: true
                },
                GroupPrice: {
                    number: true,
                    groupPriceRules: true,
                    compareTuanPrice: true
                },
                MaxDeductAmount: {
                    number: true,
                    compareMinDeductAmount: true,
                    compareAllPrice: true
                },
                GroupMasterPrice: {
                    number: true,
                    groupMasterPriceRules: true,
                    compareGroupPrice: true
                },
                CyclicLimit: {
                    compareBuyLimitCheck: true,
                    digits: true,
                    compareBuyLimitCount: true
                },

                SingleBuyLimit: {
                    singleCompareBuyLimitCount: true,
                    digits: true,
                    singleBuyLimitCheck: true
            },
            },

            messages: {
                Name: {
                    required: "团购名称不能为空",
                    //validInput: "名称不能包含特殊字符",
                },
                Category: {
                    required: "请选择归属分类"
                },
                Stock: {
                    required: "团购库存不能为空",
                    digits: "团购库存为整数",
                    min: "团购库存不能小于1",
                },
                BuyLimit: {
                    required: "请输入限购数量",
                    digits: "请输入大于0的整数",
                    max: "当前限购数量上限为99999",
                    min: "请输入大于0的整数"
                },
                BuyMinLimit: {
                    required: "起购数量不能为空",
                    digits: "起购数量为大于0的整数",
                    compareMinLimitCount: "起购数量不能大于库存",
                },
                CanRefundSwitch: {
                    validateRefund: "支持退款功能开启时，至少选择一种退款方式",
                },
                MarketPrice: {
                    //required: "市场价不能为空",
                    number: "市场价为数字类型",
                    //min: "市场价不能小于0.01",
                    MarketPriceRules: "市场价不能小于0.01,并保留两位小数"
                },
                Price: {
                    required: "团购价不能为空",
                    number: "团购价为数字类型",
                    min: "团购价不能小于0.01",
                    comparePrice: "团购价不能大于市场价",
                    decimalPriceChecked: "请保留2位小数",
                    couponAmountComparePriceCheck: "券总价和团购价不相等",
                },
                EndTime: {
                    endTimeCompareTuanBeginTime: function () { $('#endTime').parent('div').find('button').attr('style', 'margin-bottom: 30px'); return "结束时间必须大于开始时间" },
                    endCompareTimeNow: function () { $('#endTime').parent('div').find('button').attr('style', 'margin-bottom: 30px'); return "结束时间必须大于当前时间" },
                    validateTicket: function () { $('#endTime').parent('div').find('button').attr('style', 'margin-bottom: 30px'); return "结束时间不得晚于券过期时间" },
                    validateGroupExpires: function () { $('#endTime').parent('div').find('button').attr('style', 'margin-bottom: 30px'); return "团购生失效时间需大于拼团有效期" },
                },
                BigImage: {
                    required: "团购头图不能为空"
                },
                //Detail: {
                //    required: "团购详情不能为空"
                //},
                //Readme: {
                //    required: "购买须知不能为空"
                //},
                ShowEndTime: {
                    showEndCompareShowBeginTime: function () { $('#showEndTime').parent('div').find('button').attr('style', 'margin-bottom: 30px'); return "结束时间必须大于开始时间" },
                    showEndCompareTimeNow: function () { $('#showEndTime').parent('div').find('button').attr('style', 'margin-bottom: 30px'); return "结束时间必须大于当前时间" },
                },
                PreSaled: {
                    required: "预设购买人数不能为空",
                    digits: "预设购买人数为正整数",
                },
                Weight: {
                    required: "团购排序不能为空",
                    digits: "团购排序为正整数",
                },
                Detail: {
                    required: "团购详情不能为空"
                },
                Readme: {
                    required: "购买须知不能为空"
                },

                Price: {
                    required: "团购价不能为空",
                    number: "团购价为数字类型",
                    min: "团购价不能小于0.01",
                    comparePrice: "团购价不能大于市场价",
                    decimalPriceChecked: "请保留2位小数"
                },

                GroupPeopleNumber: {
                    digits: "成团人数为正整数",
                    checkGroupNumber: "请正确输入成团人数",
                    checkGroupNumberNotNull: "成团人数不能为空"
                },
                GroupExpiresHour: {
                    checkGroupExpireHour: "请填写0-23的数字",
                    checkGroupExpireHourTime: "请设置有效时间"
                },
                GroupExpiresMinute: {
                    checkGroupExpireMinute: "请填写0-59的数字",
                    checkGroupExpireTime: "请设置有效时间"
                },
                GroupExpiresDay: {
                    checkGroupExpire: "请设置有效时间"
                },
                GroupPrice: {
                    number: "团购价为数字类型",
                    groupPriceRules: "拼团价不能小于0.01,并保留两位小数",
                    compareTuanPrice: "拼团价不能大于团购价"
                },
                MaxDeductAmount: {
                    number: "最高可抵扣金额为数字类型",
                    compareMinDeductAmount: "请输入最高可抵扣金额",
                    compareAllPrice: "最高可抵扣金额需小于团购价、拼团价和拼主价(需开通拼团功能)",
                },
                GroupMasterPrice: {
                    number: "拼主价为数字类型",
                    groupMasterPriceRules: "拼主价不能小于0.01,并保留两位小数",
                    compareGroupPrice: "拼主价不能大于拼团价"
                },
                CyclicLimit: {
                    compareBuyLimitCheck: "周期性限购数量不能为空",
                    digits: "周期性限购数量为大于0的整数",
                    compareBuyLimitCount: "周期性限购数不能大于总限购数量",
                },
                SingleBuyLimit: {
                    singleCompareBuyLimitCount: "单笔订单限购数不能大于总限购数量",
                    digits: "周期性限购数量为大于0的整数",
                    singleBuyLimitCheck: "单笔订单限购数量不能为空",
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

        var errorRemark = $('.alert-danger', formRemark);
        var successRemark = $('.alert-success', formRemark);
        formRemark.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Text: {
                    required: true,
                    //validInput: true,
                },
                Order: {
                    required: true,
                    digits: true,
                },
            },

            messages: {
                Text: {
                    required: "文字不能为空",
                    //validInput: "文字不能包含特殊字符",
                },
                Order: {
                    required: "排序不能为空",
                    digits: "排序为正整数",
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                successRemark.hide();
                errorRemark.show();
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
                successRemark.show();
                errorRemark.hide();
            }

        });

        var errorStock = $('.alert-danger', formStock);
        var successStock = $('.alert-success', formStock);
        formStock.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                SetStock: {
                    required: true,
                    digits: true,
                    min: 1,
                },
            },

            messages: {
                SetStock: {
                    required: "请填写库存数",
                    digits: "请填写整数",
                    min: "值不能小于1",
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                successStock.hide();
                errorStock.show();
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
                successStock.show();
                errorStock.hide();
            }

        });

        //初始化验证方法
        //arrCouponData = arrCoupon;

        $('#btnSave').click(function () {
            postData();
        });

        $('#btnRemoveBigImage').click(function () {
            $("#imgBigImage").attr("src", $("#imgBigImage").attr("defaultSrc"));
            $("#bigImage").val('');
        });
        $('#btnRemoveSmallImage').click(function () {
            $("#imgSmallImage").attr("src", $("#imgSmallImage").attr("defaultSrc"));
            $("#smallImage").val('');
        });
        $('#btnRemoveSharePicture').click(function () {
            $("#imgSharePicture").attr("src", $("#imgSharePicture").attr("defaultSrc"));
            $("#sharePicture").val('');
        });

        $('#btnRemoveH5SharePicture').click(function () {
            $("#imgH5SharePicture").attr("src", $("#imgH5SharePicture").attr("defaultSrc"));
            $("#h5SharePicture").val('');
        });

        $("#isNotShow").click(function () {
            showTimeHandle();
        });
        $("#refundswitch").change(function (e) {
            //仅响应“支持退款”总开关自身变化；忽略“随时退/过期自动退”子复选项 change 事件的冒泡，否则会被重新勾选导致无法取消
            if (e.target.id !== 'CanRefundSwitch') return;
            var refund = $("#CanRefundSwitch").is(":checked");
            if (refund) {
                //开启支持退款时，默认勾选“随时退”与“过期自动退”
                if (!$("#CanRefund").prop("disabled")) {
                    $("#CanRefund").prop('checked', true);
                }
                if (!$("#ExpireAutoRefund").prop("disabled")) {
                    $("#ExpireAutoRefund").prop('checked', true);
                }
                //随时退开启，则展示退款审核并默认开启
                if ($("#CanRefund").is(":checked")) {
                    $("#needRefundAudit").attr('checked', 'checked');
                    $('#needRefundAudit').bootstrapSwitch('setState', true);
                    $("#checkRefundAuditDiv").show();
                }
                $("#autoRefund").show();
            }
            else {
                if ($("#CanRefund").is(":checked")) {
                    $("#CanRefund").prop('checked', false);
                }
                if ($("#ExpireAutoRefund").is(":checked")) {
                    $("#ExpireAutoRefund").prop('checked', false);
                }

                $("#needRefundAudit").attr('checked', '');
                $('#needRefundAudit').bootstrapSwitch('setState', false);
                $("#checkRefundAuditDiv").hide();
                $("#autoRefund").hide();
            }
        });


        //随时退开启，则退款审核展示
        $('#CanRefund').click(function () {
            if ($(this).prop("checked")) {
                $("#needRefundAudit").attr('checked', 'checked');
                $('#needRefundAudit').bootstrapSwitch('setState', true);
                $("#checkRefundAuditDiv").show();
            }
            else {
                $("#needRefundAudit").attr('checked', '');
                $('#needRefundAudit').bootstrapSwitch('setState', false);
                $("#checkRefundAuditDiv").hide();
            }
        });


        showTimeHandle();
        //$(".form_datetime").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd hh:ii',
        //    pickerPosition: 'bottom-left',
        //    language: 'cn'
        //});

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        }).on('changeDate', function (ev) {
            $(this).find('input').focus().blur();
        });;

        $("#ckSmallImage").change(function () {
            var ckSmallImage = $("#ckSmallImage").is(":checked");
            if (ckSmallImage) {
                $("#divSmallImage").show();
            }
            else {
                $("#divSmallImage").hide();
            }
        });
        $('#type').change(function () {
            typeChanged();
        });

        //积分抵扣按钮
        $("#scoreDeductSwitch").change(function () {
            AllowScoreDeductChangeLoad();
        });


        //积分抵扣变更
        var AllowScoreDeductChangeLoad = function () {
            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            if (allowScore) {
                $("#autoMixedPay").show();
                $("#scoreDeductRule").show();

                //动态抵扣积分
                $("#divDynamicDeduct").show();
                $("input.originalPriceInfo").siblings().show();
            }
            else {
                $("#autoMixedPay").hide();
                $("#scoreDeductRule").hide();

                $("#divDynamicDeduct").hide();
                $("input.originalPriceInfo").siblings().hide();
            }
        };



        //动态抵扣积分按钮
        $("#dynamicDeductSwitch").change(function () {
            AllowDynamicDeductChangeLoad();
        });


        //动态抵扣积分变更
        var AllowDynamicDeductChangeLoad = function () {
            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            var allowDynamic = $("#isAllowDynamicDeduct").is(":checked");
            if (allowDynamic && allowScore) {

                $("div[data-name='scoreMes']").each(function () {

                    var txtScore = $(this).siblings('span[data-name="useScore"]').attr("data-Score");
                    if (txtScore > 0) {
                        $(this).text("（用户可在0-" + txtScore + "积分区间自由调节）");
                        $(this).show();
                    }
                });
            }
            else {
                $("div[data-name='scoreMes']").hide();
            }
        };

        //会员优惠
        $("#needMallCard").change(function () {
            var isChecked = $("#needMallCard").is(":checked");
            if (isChecked) {
                $("#mallCardCheckboxDiv").show();
            } else {
                $("#mallCardCheckboxDiv").hide();
            }
        });


        //会员优惠价按钮
        $("#memberCardDiscountSwitch").change(function () {
            OpenMemberLevelDiscountChangeLoad();
        });

        //会员优惠变更
        var OpenMemberLevelDiscountChangeLoad = function () {
            var allowMemberCardDiscount = $("#isOpenMemberLevelDiscount").is(":checked");
            if (allowMemberCardDiscount) {
                $(".memberCardDiscountStyle").show();
                $(".paidMemberCardDiscountStyle").show();
            }
            else {
                $(".memberCardDiscountStyle").hide();
                $(".paidMemberCardDiscountStyle").hide();
            }
        };


        //支持分账
        $("#enableShareProfitSwitch").change(function () {
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            var tuanId = $("#id").val();
            var tuanType = $('#type').val();
            if (enableShareProfit) {
                $("#price").val(0);
                //开启团购分账时，团购价格不允许编辑写入，只能通过券单价累加显示
                $("#price").prop('disabled', true);
                //会员优惠相关隐藏
                $(".memberCardDiscountStyle").hide();
                $(".paidMemberCardDiscountStyle").hide();
                $("#divOpenMemberCardDiscount").hide();

                //混合支付隐藏
                $("#divDeductScore").hide();
                $("#divDynamicDeduct").hide();
                $("input.originalPriceInfo").siblings().hide();
                $("#shareWarnInfoDiv").show();


                $(".CouponShare").show();
                //拼团样式调整
                if (parseInt(tuanId) <= 0 && $("#isHasGroupType").val() == "1") {
                    $('#type').empty();
                    $("#type").append("<option value='1' selected>团购</option>");
                    $("#type").append("<option value='3' >秒杀</option>");
                    if (tuanType != "1") {
                        typeChanged();
                    }
                }
            }
            else {

                //开启团购分账时，团购价格不允许编辑写入，只能通过券单价累加显示
                $("#price").prop('disabled', false);

                //混合支付隐藏
                $("#divDeductScore").show();
                //会员优惠展示
                $("#divOpenMemberCardDiscount").show();
                //加载混合支付
                AllowScoreDeductChangeLoad();
                //加载自动抵扣积分
                AllowDynamicDeductChangeLoad();
                //加载会员优惠
                OpenMemberLevelDiscountChangeLoad();


                $("#shareWarnInfoDiv").hide();

                $(".CouponShare").hide();
                if (parseInt(tuanId) <= 0) {
                    $('#type').empty();
                    var selectTxt = "";
                    if (tuanType == '1') {

                        selectTxt = "selected";
                    }

                    $("#type").append("<option value='1' " + selectTxt + ">团购</option>");

                    selectTxt = "";
                    if (tuanType == '3') {

                        selectTxt = "selected";
                    }
                    $("#type").append("<option value='3' " + selectTxt + ">秒杀</option>");

                    if ($("#isHasGroupType").val() == "1") {

                        selectTxt = "";
                        if (tuanType == '2') {

                            selectTxt = "selected";
                        }
                        $("#type").append("<option value='2' " + selectTxt + ">拼团</option>");

                    }
                }
            }
        });

        $(".payAmountInfo").keyup(function () {
            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            if (allowScore) {

                var minCent = parseInt($("#minDeductAmount").val());
                //位数
                var minCentLength = minCent.toString().length;
                var regstrPrece = /^(([1-9]\d*)|\d)(\.\d{0,2})?$/;
                var v = $(this).val();
                var reg = v.match(regstrPrece);
                var txt = "";
                if (reg != null) {

                    var price = $(this).parents('.deduction').find("input.originalPriceInfo").val();

                    if (price == "" || price == 0) {
                        txt = 0;
                    }
                    else if (price > 0 && v <= parseFloat(price)) {
                        txt = reg[0];
                    }
                    else {
                        txt = price;
                    }
                }
                else {
                    txt = v.substr(0, v.length - 1);
                }
                $(this).val(txt);
            }
        });
        $(".payAmountInfo").bind('blur', function () {
            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            var allowDynamic = $("#isAllowDynamicDeduct").is(":checked");
            if (allowScore) {
                var txtScore = 0;
                var txtAmount = 0;
                var inputAmount = $(this).val();
                var minCent = parseInt($("#minDeductAmount").val());
                var inputCent = Math.round(inputAmount * 100);
                //最终价格分 
                var finalCent = 0;
                //最高可抵扣金额
                var maxPayCent = 0;
                var regstr = /^(([1-9]\d*)|\d)(\.\d{1,2})?$/;
                if (regstr.test(inputAmount) && inputAmount >= 0 && minCent > 0) {
                    //最小抵扣积分           
                    var minDeductScore = parseInt($("#minDeductScore").val());
                    var price = 0;

                    price = $(this).parents('.deduction').find("input.originalPriceInfo").val();

                    var priceCent = Math.round(price * 100);
                    if (inputCent < priceCent) {
                        //最终价格(分)，向下取最接近输入值的正确值
                        finalCent = priceCent - Math.ceil((priceCent - inputCent) / minCent) * minCent;
                        if (priceCent % minCent == 0) {
                            maxPayCent = priceCent;
                            if (inputCent == 0) {
                                finalCent = 0;
                            }
                        }
                        else {
                            maxPayCent = Math.floor(priceCent / minCent) * minCent;
                            if (inputCent == 0) {
                                finalCent = priceCent - Math.floor((priceCent - inputCent) / minCent) * minCent;
                            }
                        }
                        //显示金额
                        txtAmount = finalCent / 100;
                        //需支付金额
                        $(this).val(txtAmount);
                        //需支付积分
                        txtScore = Math.round((priceCent - finalCent) / minCent * minDeductScore);
                    }
                    else {
                        //需支付金额
                        $(this).val(price);
                        txtScore = 0;
                    }
                }

                //设置需支付积分
                var tuanType = $(this).siblings('.plusButton').attr("data-tuanType");
                if (tuanType == "Tuan") {
                    $("#tuanPayScore").val(txtScore);
                }
                else if (tuanType == "Group") {
                    $("#groupPayScore").val(txtScore);
                }
                else if (tuanType == "GroupMaster") {
                    $("#groupMasterPayScore").val(txtScore);
                }

                //文案说明
                $(this).parent().siblings('span[data-name="useScore"]').text("元+" + txtScore + "积分");
                $(this).parent().siblings('span[data-name="useScore"]').attr("data-Score", txtScore);
                if (txtScore > 0 && allowDynamic) {
                    $(this).parent().siblings('div[data-name="scoreMes"]').text("（用户可在0-" + txtScore + "积分区间自由调节）");
                    $(this).parent().siblings('div[data-name="scoreMes"]').show();
                }
                else {
                    $(this).parent().siblings('div[data-name="scoreMes"]').hide();
                }
                //样式高亮
                $(this).siblings('.minusButton').addClass('setNumberShow');
                $(this).siblings('.plusButton').addClass('setNumberShow');

                if (inputCent < minCent || inputCent == 0) {
                    $(this).siblings('.minusButton').removeClass('setNumberShow');
                }
                if (inputCent >= maxPayCent) {
                    $(this).siblings('.plusButton').removeClass('setNumberShow');
                }
            }
        });

        $(".originalPriceInfo").bind("input propertychange", function (event) {

            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            //是否支持积分抵扣
            if (allowScore) {
                var price = $(this).val();
                $(this).siblings('.deductScore').find('input').val(price);
                $(this).siblings().find('span[data-name="useScore"]').text("元+0积分");
                $(this).siblings().find('span[data-name="useScore"]').attr("data-Score", 0);

                $(this).siblings().find('div[data-name="scoreMes"]').text("");
                $(this).siblings().find('div[data-name="scoreMes"]').hide();

                //移除高亮
                $(this).siblings('.deductScore').find('.plusButton').removeClass('setNumberShow');
                $(this).siblings('.deductScore').find('.minusButton').removeClass('setNumberShow');

                //设置需支付积分
                var tuanType = $(this).siblings('.deductScore').find('.plusButton').attr("data-tuanType");
                if (tuanType == "Tuan") {
                    $("#tuanPayScore").val(0);
                }
                else if (tuanType == "Group") {
                    $("#groupPayScore").val(0);
                }
                else if (tuanType == "GroupMaster") {
                    $("#groupMasterPayScore").val(0);
                }
            }
        });

        //减按钮
        $(".minusButton").click(function () {
            //判断是否可编辑
            var isDisabled = $(this).siblings('.payAmountInfo').prop("disabled");
            if (isDisabled) {
                return false;
            }
            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            var inputCent = 0;
            var price = 0;
            var finalCent = 0;
            //最高价分
            var maxCent = 0;
            //最低价分
            var minCent = $("#minDeductAmount").val() * 1;
            var inputAmount = 0;

            price = $(this).parents('.deduction').find("input.originalPriceInfo").val();
            inputAmount = $(this).siblings('.payAmountInfo').val();
            inputCent = Math.round(inputAmount * 100);
            if (allowScore && inputCent > 0) {
                var finalAmount = 0;
                var txtScore = 0;
                var priceCent = Math.round(price * 100);
                if (priceCent % minCent == 0) {
                    maxCent = priceCent;
                }
                else {
                    maxCent = Math.floor(priceCent / minCent) * minCent;
                }
                if (maxCent > 0) {
                    if (inputCent >= minCent) {
                        finalCent = Math.min(inputCent - minCent, maxCent);
                    }
                    else {
                        finalCent = inputCent;
                    }
                    finalAmount = finalCent / 100;
                    //需支付金额
                    $(this).siblings('input').val(finalAmount);
                    var minDeductScore = $("#minDeductScore").val();
                    txtScore = Math.round((priceCent - finalCent) / minCent * minDeductScore);
                    $(this).parent().siblings('span[data-name="useScore"]').text("元+" + txtScore + "积分");
                    $(this).parent().siblings('span[data-name="useScore"]').attr("data-Score", txtScore);
                    var allowDynamic = $("#isAllowDynamicDeduct").is(":checked");
                    if (txtScore > 0 && allowDynamic) {
                        $(this).parent().siblings('div[data-name="scoreMes"]').text("（用户可在0-" + txtScore + "积分区间自由调节）");
                        $(this).parent().siblings('div[data-name="scoreMes"]').show();
                    }
                    else {
                        $(this).parent().siblings('div[data-name="scoreMes"]').hide();
                    }
                    //设置需支付积分
                    var tuanType = $(this).attr("data-tuanType");
                    if (tuanType == "Tuan") {
                        $("#tuanPayScore").val(txtScore);
                    }
                    else if (tuanType == "Group") {
                        $("#groupPayScore").val(txtScore);
                    }
                    else if (tuanType == "GroupMaster") {
                        $("#groupMasterPayScore").val(txtScore);
                    }
                }
                //样式高亮
                $(this).addClass('setNumberShow');
                $(this).siblings('.plusButton').addClass('setNumberShow');

                if (finalCent < minCent) {
                    $(this).removeClass('setNumberShow');
                }
                if (finalCent == maxCent) {
                    $(this).siblings('.plusButton').removeClass('setNumberShow');
                }
            }
        });
        //加按钮
        $(".plusButton").click(function () {
            //判断是否可编辑
            var isDisabled = $(this).siblings('.payAmountInfo').prop("disabled");
            if (isDisabled) {
                return false;
            }
            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            if (allowScore) {
                var inputCent = 0;
                var tuanType = $(this).attr("data-tuanType");
                var tuanPayAmountId = "";
                var price = 0;

                price = $(this).parents('.deduction').find("input.originalPriceInfo").val();
                inputAmount = $(this).siblings('.payAmountInfo').val();
                inputCent = Math.round(inputAmount * 100);
                var finalAmount = 0;
                var minCent = $("#minDeductAmount").val() * 1;
                var priceCent = Math.round(price * 100);
                //最高价分
                var maxCent = 0;
                maxCent = priceCent;
                if (priceCent > 0 && maxCent > 0) {
                    var txtScore = 0;
                    //增加后的金额(分)
                    var increasedCent = inputCent + minCent;
                    var finalCent = 0;
                    finalCent = Math.min(increasedCent, maxCent);
                    finalAmount = finalCent / 100;
                    //需支付金额
                    $(this).siblings('input').val(finalAmount);

                    var minDeductScore = $("#minDeductScore").val();
                    if (minDeductScore == "" || minDeductScore == null) {
                        txtScore = 0;
                        minDeductScore = 0;
                    }
                    txtScore = Math.round((priceCent - finalCent) / minCent * minDeductScore);
                    //积分文案
                    $(this).parent().siblings('span[data-name="useScore"]').text("元+" + txtScore + "积分");
                    $(this).parent().siblings('span[data-name="useScore"]').attr("data-Score", txtScore);
                    var allowDynamic = $("#isAllowDynamicDeduct").is(":checked");
                    if (txtScore > 0 && allowDynamic) {
                        $(this).parent().siblings('div[data-name="scoreMes"]').text("（用户可在0-" + txtScore + "积分区间自由调节）");
                        $(this).parent().siblings('div[data-name="scoreMes"]').show();
                    }
                    else {
                        $(this).parent().siblings('div[data-name="scoreMes"]').hide();
                    }

                    //设置需支付积分
                    if (tuanType == "Tuan") {
                        $("#tuanPayScore").val(txtScore);
                    }
                    else if (tuanType == "Group") {
                        $("#groupPayScore").val(txtScore);
                    }
                    else if (tuanType == "GroupMaster") {
                        $("#groupMasterPayScore").val(txtScore);
                    }
                    //样式高亮
                    $(this).addClass('setNumberShow');
                    $(this).siblings('.minusButton').addClass('setNumberShow');
                    if (finalCent < minCent) {
                        $(this).siblings('.minusButton').removeClass('setNumberShow');
                    }
                    if (finalCent == maxCent) {
                        $(this).removeClass('setNumberShow');
                    }
                }
            }
        });


        //券分账相关
        $("#couponListDiv").on('keyup', "input[data-name='CouponAmountInput']", function () {
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            if (enableShareProfit) {
                //位数
                var regstrPrece = /^(([1-9]\d*)|\d)(\.\d{0,2})?$/;
                var v = $(this).val();
                var reg = v.match(regstrPrece);
                var txt = "";
                if (reg != null) {
                    txt = reg[0];
                }
                else {
                    txt = v.substr(0, v.length - 1);
                }
                $(this).val(txt);
            }
        });

        $("#couponListDiv").on('blur',"input[data-name='CouponAmountInput']", function () {
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            if (enableShareProfit) {
                var inputAmount = $(this).val();
                var inputCent = Math.round(inputAmount * 100);
                //商场抽佣
                var mallCommissionCent = 0;
                var mallCommission = 0;
                //商户分账
                var shareAmountCent = 0;
                var shareAmount = 0;

                var regstr = /^(([1-9]\d*)|\d)(\.\d{1,2})?$/;
                if (regstr.test(inputAmount) && inputAmount >= 0) {
                    //抽佣比例
                    var mallCommissionRate = parseFloat($(this).parent().siblings().find("input[data-name='MallCommissionRateinput']").val());
                    //抽佣
                    if (mallCommissionRate > 0) {

                        mallCommissionCent = Math.floor((inputCent * mallCommissionRate) / 100);
                        //显示金额
                        mallCommission = mallCommissionCent / 100;
                        $(this).parent().siblings("td[data-name='MallCommissionTd']").text(mallCommission);
                    }
                    //商户分账
                    shareAmountCent = inputCent - mallCommissionCent;
                    shareAmount = shareAmountCent / 100;
                    //赋值分账
                    $(this).parent().siblings("td[data-name='ShareTd']").text(shareAmount);

                    for (var i = 0; i < arrCouponData.length; i++) {
                        var cvrId = $(this).parent().siblings().find("input[data-name='ID']").val();

                        if (cvrId == arrCouponData[i].CVRID) {
                            arrCouponData[i].CouponAmount = inputCent;
                            arrCouponData[i].MallCommissionRate = mallCommissionRate;
                            break;
                        }
                    }

                    //设置团购价格
                    var tuanPrice = 0;
                    for (var i = 0; i < arrCouponData.length; i++) {
                        tuanPrice += arrCouponData[i].CouponAmount;
                    }
                    //设置价格
                    $('#price').val(tuanPrice/100);
                }
            }
        });



        $("#couponListDiv").on('keyup', "input[data-name='MallCommissionRateinput']", function () {
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            if (enableShareProfit) {
                //位数
                //var regstrPrece = /^(?:0|[1-9]\d{0,2})$/;
                //var v = $(this).val();
                //var reg = v.match(regstrPrece);
                //var txt = "";
                //if (reg != null) {
                //    txt = reg[0];
                //}
                //else {
                //    txt = v.substr(0, v.length - 1);
                //}
                //$(this).val(txt);
                var v = $(this).val();
                var regstrPrece = /^(\d\d?(\.\d)?)$|^(99(\.0?)?)$|^99\.9$/;
                var reg = v.match(regstrPrece);
                var txt = "";
                if (reg != null) {
                    txt = reg[0];
                }
                else {
                    if (v.indexOf(".") != 0 && v.indexOf(".") <= 2 && v.indexOf(".") == v.lastIndexOf(".")) {
                        if (v.indexOf(".") > 0) {
                            var varr = v.split('.')[1];
                            if (varr.length > 1) {
                                txt = v.substr(0, v.length - 1);
                            } else {
                                txt = v;
                            }
                        } else {
                            txt = v;
                        }
                    } else {
                        txt = v.substr(0, v.length - 1);
                    }
                }
                $(this).val(txt);
            }
        });



        $("#couponListDiv").on('blur', "input[data-name='MallCommissionRateinput']", function () {
            var enableShareProfit = $("#enableShareProfit").is(":checked");
            if (enableShareProfit) {
                var thisVal = $(this).val() == "" ? "0" : $(this).val();
                if (thisVal.length == thisVal.indexOf(".")) {
                    thisVal = thisVal.substr(0, thisVal.length - 1);
                }
                var inputMallCommissionRate = thisVal;
                //商场抽佣
                var mallCommissionCent = 0;
                var mallCommission = 0;
                //商户分账
                var shareAmountCent = 0;
                var shareAmount = 0;

                var couponAmountCent = 0;

                //抽佣
                if (inputMallCommissionRate >= 0) {
                    //券单价
                    var couponAmountInput = parseFloat($(this).parent().siblings().find("input[data-name='CouponAmountInput']").val());
                    couponAmountCent = Math.round(couponAmountInput * 100);

                    var regstr = /^(?:0|[1-9]\d{0,2})$/;
                    var regstrPrecestr = /^(\d\d?(\.\d)?)$|^(99(\.0?)?)$|^99\.9$/;
                    if (regstrPrecestr.test(inputMallCommissionRate) && couponAmountInput >= 0) {
                        mallCommissionCent = Math.floor((couponAmountCent * inputMallCommissionRate)/100);
                        //显示抽佣金额
                        mallCommission = mallCommissionCent / 100;
                        $(this).parent().siblings("td[data-name='MallCommissionTd']").text(mallCommission);

                        //商户分账
                        shareAmountCent = couponAmountCent - mallCommissionCent;
                        shareAmount = shareAmountCent / 100;
                        //赋值分账
                        $(this).parent().siblings("td[data-name='ShareTd']").text(shareAmount);


                        for (var i = 0; i < arrCouponData.length; i++) {
                            var cvrId = $(this).parent().siblings().find("input[data-name='ID']").val();

                            if (cvrId == arrCouponData[i].CVRID) {
                                arrCouponData[i].CouponAmount = couponAmountCent;
                                arrCouponData[i].MallCommissionRate = parseFloat(inputMallCommissionRate);
                                break;
                            }
                        }
                    }
                }
            }
        });


        var isDisabled = function (inputCent, minCent, maxCent) {
            $("#minusButton").addClass('setNumberShow');
            $("#plusButton").addClass('setNumberShow');

            if (inputCent == minCent || inputCent == 0) {
                $("#minusButton").removeClass('setNumberShow');
            }
            if (inputCent == maxCent) {
                $("#plusButton").removeClass('setNumberShow');
            }
        };
        var HideSetNumErr = function () {
            $("#maxDeductAmount").closest('.form-group').removeClass('has-error');
            $("#maxDeductAmount").closest('.setNumerr').find("span[class='help-block']").hide();
        };

        $('#buyMaxLimit').click(function () {
            if ($(this).prop("checked")) {
                $("#buyLimit").val("");
                $("#buyLimit").attr('placeholder', '')
                $("#buyLimit").attr("disabled", "disabled");
                if ($("#buyLimit").closest('.form-group').hasClass("has-error")) {
                    $("#buyLimit").closest('.form-group').removeClass("has-error");
                    $("#buyLimit").closest('.col-md-9').find("span[class='help-block']").hide();
                }
            }
            else {
                $("#buyLimit").removeAttr("disabled");
                $("#buyLimit").val("0");
            }
        });

        //周期性限购
        $('#cyclicalLimitCb').click(function () {
            if ($(this).prop("checked")) {
                $("#cyclicLimitDiv").show();
            }
            else {
                $("#cyclicLimitDiv").hide();
                $("#cyclicLimit").val("0");
            }
        });


        //单笔限购
        $('#singleOrderLimitCb').click(function () {
            if ($(this).prop("checked")) {
                $("#singleLimitDiv").show();
            }
            else {
                $("#singleLimitDiv").hide();
                $("#singleBuyLimit").val("0");
            }
        });


        //jQuery.validator.addMethod("validInput", function (value, element) {
        //    var req = /^[^<>]+$/;//var req = /^[^~!@#$%^&*()_+{}:"<>?！￥……（）——：“《》？\[\];',.\/，。、]+$/;
        //    if (!req.test(value)) {
        //        return false;
        //    }
        //    return true;
        //}, "名称不能包含特殊字符");

        jQuery.validator.addMethod("endTimeCompareTuanBeginTime", function (value, element) {
            var bt = $("#beginTime").val() + " " + $('#beginTime_time').val();
            var et = value + " " + $('#endTime_time').val();
            var isSuccess = bt < et;
            if (isSuccess) {
                $('#endTime').parent('div').find('button').css({ "margin-bottom": "5px" });
            }
            return isSuccess;
        }, "团购生效结束时间必须大于开始时间");
        jQuery.validator.addMethod("endCompareTimeNow", function (value, element) {
            var now = new Date();
            var isSuccess = now.Format("yyyy-MM-dd hh:mm:ss") < value + " " + $('#endTime_time').val();
            if (isSuccess) {
                $('#endTime').parent('div').find('button').css({ "margin-bottom": "5px" });
            }
            return isSuccess;
        }, "团购生效结束时间必须大于当前时间");
        //jQuery.validator.addMethod("endTimeCheck3", function (value, element) {
        //    if ($('#type').val() == 1)
        //        return true;
        //    var bt = $("#beginTime").val() + " " + $('#beginTime_time').val();
        //    var et = value + " " + $('#endTime_time').val();
        //    var btdate = new Date(bt);
        //    var etdate = new Date(et);
        //    var h = (etdate.getTime() - btdate.getTime()) / 1000 / 60 / 60;
        //    return h <= 24;
        //}, "秒杀有效时长不能超过24小时");

        jQuery.validator.addMethod("showEndCompareShowBeginTime", function (value, element) {
            var notShow = $("#isNotShow").is(":checked");
            if (notShow)
                return true;
            var bt = $("#showBeginTime").val() + " " + $('#showBeginTime_time').val();
            var et = value + " " + $('#showEndTime_time').val();
            return bt < et;
            //return !App.compareDateTime($("#showBeginTime").val(), value);
        }, "团购展示结束时间必须大于展示开始时间");
        jQuery.validator.addMethod("showEndCompareTimeNow", function (value, element) {
            var notShow = $("#isNotShow").is(":checked");
            if (notShow)
                return true;
            var now = new Date();
            //return !App.compareDateTime(now.Format("yyyy-MM-dd"), value);
            return now.Format("yyyy-MM-dd hh:mm:ss") < value + " " + $('#showEndTime_time').val();
        }, "团购展示结束时间必须大于当前时间");

        jQuery.validator.addMethod("compareLimitCount", function (value, element) {
            var stock = $('#stock').val();
            if (stock != "" && value > parseInt(stock)) {
                return false;
            }
            return true;
        }, "限购数量不能大于库存");
        jQuery.validator.addMethod("compareMinLimitCount", function (value, element) {
            var stock = $('#stock').val();
            if (stock != "" && value > parseInt(stock)) {
                return false;
            }
            return true;
        }, "起购数量不能大于库存");
        jQuery.validator.addMethod("buyerMsgTitleCheck", function (value, element) {
            if (value.length > 10) {
                return false;
            }
            return true;
        }, "字符长度不能超过10字符");
        jQuery.validator.addMethod("buyerMsgTipCheck", function (value, element) {
            if (value.length > 50) {
                return false;
            }
            return true;
        }, "字符长度不能超过50字符");
        jQuery.validator.addMethod("comparePrice", function (value, element) {
            var marketPrice = $('#marketPrice').val();
            if (marketPrice != "" && marketPrice > 0 && value > parseFloat(marketPrice)) {
                return false;
            }
            return true;
        }, "团购价不能大于市场价");

        jQuery.validator.addMethod("MarketPriceRules", function (value, element) {
            var marketPrice = $('#marketPrice').val();
            var regstrPrece = /^(([1-9]\d*)|\d)(\.\d{1,2})?$/;
            if (marketPrice == "" || marketPrice == null) {
                return true;
            }
            else if (marketPrice >= 0 && regstrPrece.test(marketPrice)) {
                return true;
            }
            else {
                return false;
            }
        }, "市场价不能小于0.01,并保留两位小数");

        jQuery.validator.addMethod("decimalPriceChecked", function (value, element) {
            var regex = /^\d+(?:\.\d{1,2})?$/
            if (!regex.test(value)) {
                return false;
            }
            return true;
        }, "请保留2位小数");

        jQuery.validator.addMethod("validateRefund", function (value, element) {
            if ($('#CanRefundSwitch').is(':checked')) {
                if ($('#CanRefund').is(':checked') || $("#ExpireAutoRefund").is(":checked")) {
                    return true;
                }
                return false;
            }
            return true;
        }, "支持退款功能开启时，至少选择一种退款方式");

        //文本框输入时分秒
        $(".inputmask_as_time").inputmask("hh:mm:ss", { "placeholder": "hh:mm:ss" });


        //验证券过期时间和团购过期时间
        jQuery.validator.addMethod("validateTicket", function (value, element) {
            //团购过期时间
            var expireTime = value + " " + $('#endTime_time').val();

            for (var i = 0; i < couponInDateData.length; i++) {
                if (couponInDateData[i].IsFixedDate != null && couponInDateData[i].IsFixedDate) {
                    //券过期时间
                    var ticketTime = new Date(couponInDateData[i].FixedDateEnd).Format("yyyy-MM-dd hh:mm:ss");
                    //团购时间不得晚于券过期时间
                    if (ticketTime < expireTime) {
                        return false;
                    }
                }
            }
            return true;
        }, "结束时间不得晚于券过期时间");

        //成团人数 2-100限制
        jQuery.validator.addMethod("checkGroupNumber", function (value, element) {
            if ($('#type').val() == 2) {
                var number = $.trim($("#groupPeopleNumber").val());
                if (number != "" && (number < 2 || number > 100)) {
                    return false;
                }
                return true;
            }
            return true;
        }, "请正确输入成团人数");

        jQuery.validator.addMethod("checkGroupNumberNotNull", function (value, element) {
            if ($('#type').val() == 2) {
                var number = $.trim($("#groupPeopleNumber").val());
                if (number == "") {
                    return false;
                }
                return true;
            }
            return true;
        }, "成团人数不能为空");

        jQuery.validator.addMethod("checkGroupExpireHour", function (value, element) {
            if ($('#type').val() == 2) {
                var regex = /^([0-1]{0,1}\d|2[0-3])$/;
                if (!regex.test(value)) {
                    if (!$("#groupIsShowError").hasClass("has-error")) {
                        $("#groupIsShowError").addClass("has-error");
                    }
                    return false;
                }
                if ($("#groupIsShowError").hasClass("has-error")) {
                    $("#groupIsShowError").removeClass("has-error");
                }
                return true;
            }
            return true;
        }, "请填写0-23的数字");

        jQuery.validator.addMethod("checkGroupExpireMinute", function (value, element) {
            if ($('#type').val() == 2) {
                var regex = /^[0-5]?[0-9]$/;
                if (!regex.test(value)) {
                    if (!$("#groupIsShowError").hasClass("has-error")) {
                        $("#groupIsShowError").addClass("has-error");
                    }
                    return false;
                }
                if ($("#groupIsShowError").hasClass("has-error")) {
                    $("#groupIsShowError").removeClass("has-error");
                }
                return true;
            }
            return true;
        }, "请填写0-59的数字");


        jQuery.validator.addMethod("checkGroupExpireHourTime", function (value, element) {
            if ($('#type').val() == 2) {
                var dayValue = $('#groupExpiresDay').val();
                var hourValue = value;
                var minuteValue = $('#groupExpiresMinute').val();
                if (dayValue == 0 && hourValue == 0 && minuteValue == 0) {
                    if (!$("#groupIsShowError").hasClass("has-error")) {
                        $("#groupIsShowError").addClass("has-error");
                    }
                    return false;
                }
                var regexHour = /^([0-1]{0,1}\d|2[0-3])$/;
                var regexMinute = /^[0-5]?[0-9]$/;
                if (hourValue != "" && regexHour.test(hourValue)) {
                    $('#groupExpiresDay').closest('.groupExpires').find("span[class='help-block']").hide();
                }
                if (minuteValue != "" && regexMinute.test(minuteValue)) {
                    $('#groupExpiresMinute').closest('.groupExpires').find("span[class='help-block']").hide();
                }
                if ($("#groupIsShowError").hasClass("has-error")) {
                    $("#groupIsShowError").removeClass("has-error");
                }
                return true;
            }
            return true;
        }, "请设置有效时间");
        jQuery.validator.addMethod("checkGroupExpireMinuteTime", function (value, element) {
            if ($('#type').val() == 2) {

                var dayValue = $('#groupExpiresDay').val();
                var hourValue = $('#groupExpiresHour').val();
                var minuteValue = value;
                if (dayValue == 0 && hourValue == 0 && minuteValue == 0) {
                    if (!$("#groupIsShowError").hasClass("has-error")) {
                        $("#groupIsShowError").addClass("has-error");
                    }
                    return false;
                }
                var regexHour = /^([0-1]{0,1}\d|2[0-3])$/;
                var regexMinute = /^[0-5]?[0-9]$/;
                if (hourValue != "" && regexHour.test(hourValue)) {
                    $('#groupExpiresHour').closest('.groupExpires').find("span[class='help-block']").hide();
                }
                if (minuteValue != "" && regexMinute.test(minuteValue)) {
                    $('#groupExpiresDay').closest('.groupExpires').find("span[class='help-block']").hide();
                }
                if ($("#groupIsShowError").hasClass("has-error")) {
                    $("#groupIsShowError").removeClass("has-error");
                }
                return true;
            }
            return true;
        }, "请设置有效时间");

        jQuery.validator.addMethod("checkGroupExpire", function (value, element) {
            if ($('#type').val() == 2) {

                var dayValue = $('#groupExpiresDay').val();
                var hourValue = $('#groupExpiresHour').val();
                var minuteValue = $('#groupExpiresMinute').val();
                if (dayValue == 0 && hourValue == 0 && minuteValue == 0) {
                    if (!$("#groupIsShowError").hasClass("has-error")) {
                        $("#groupIsShowError").addClass("has-error");
                    }
                    return false;
                }
                var regexHour = /^([0-1]{0,1}\d|2[0-3])$/;
                var regexMinute = /^[0-5]?[0-9]$/;
                if (hourValue != "" && regexHour.test(hourValue)) {
                    $('#groupExpiresHour').closest('.groupExpires').find("span[class='help-block']").hide();
                }
                if (minuteValue != "" && regexMinute.test(minuteValue)) {
                    $('#groupExpiresMinute').closest('.groupExpires').find("span[class='help-block']").hide();
                }
                if ($("#groupIsShowError").hasClass("has-error")) {
                    $("#groupIsShowError").removeClass("has-error");
                }
                return true;
            }
            return true;
        }, "请设置有效时间");

        jQuery.validator.addMethod("groupPriceRules", function (value, element) {

            if ($('#type').val() == 2) {
                var groupPrice = $('#groupPrice').val();
                var regstr = /^(([1-9]\d*)|\d)(\.\d{1,2})?$/;
                if (groupPrice == "" || groupPrice == null) {
                    return true;
                }
                else if (groupPrice > 0 && regstr.test(groupPrice)) {
                    return true;
                }
                return false;
            }
            return true;
        }, "拼团价不能小于0.01,并保留两位小数");
        jQuery.validator.addMethod("compareTuanPrice", function (value, element) {
            if ($('#type').val() == 2) {
                var price = $('#price').val();
                if (price != "" && price > 0 && value > parseFloat(price)) {
                    return false;
                }
                return true;
            }
            return true;
        }, "拼团价不能大于团购价");

        //最高可抵扣金额需小于拼团价
        jQuery.validator.addMethod("compareAllPrice", function (value, element) {

            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            if (allowScore) {
                if ($('#type').val() == 2) {
                    var price = $('#groupPrice').val();
                    if (price != "" && price >= 0 && value >= parseFloat(price)) {
                        return false;
                    }
                    var masterPrice = $('#groupMasterPrice').val();
                    if (masterPrice != "" && masterPrice >= 0 && value >= parseFloat(masterPrice)) {
                        return false;
                    }
                }
                else {
                    var price = $('#price').val();
                    if (price != "" && price >= 0 && value >= parseFloat(price)) {
                        return false;
                    }
                }
                return true;
            }
            return true;
        }, "最高可抵扣金额需小于团购价、拼团价和拼主价(需开通拼团功能)");

        //最高可抵扣金额需小于拼团价
        jQuery.validator.addMethod("compareMinDeductAmount", function (value, element) {

            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            if (allowScore) {
                var inputAmount = $("#maxDeductAmount").val();
                if (inputAmount == 0 || inputAmount == "" || inputAmount == null) {
                    return false;
                }
                return true;
            }
            return true;
        }, "请输入最高可抵扣金额");

        //需支付金额验证
        jQuery.validator.addMethod("payAmountRulesChecked", function (value, element) {

            var allowScore = $("#isAllowScoreDeduct").is(":checked");
            if (allowScore) {
                var regstr = /^(([1-9]\d*)|\d)(\.\d{1,2})?$/;
                if (regstr.test(value)) {
                    return true;
                }
                return false;
            }
            return true;
        }, "需支付金额不能小于0.01,并保留两位小数");


        //付费会员专享变更
        $("#paidMembersOnlySwitch").change(function () {
            var onlyPaidMenbers = $("#paidMembersOnly").is(":checked");
            if (onlyPaidMenbers) {
                $("#paidMemberGradesChecxBoxDiv").show();
                $(".pmcLevels").hide();
            }
            else {
                $("#paidMemberGradesChecxBoxDiv").hide();
                $(".pmcLevels").show();
            }
        });

    }

    //复制团购地址
    var doCopyLinkUrl = function () {

        //$("#linkAddress").val();
        $("#linkAddress").select();
        document.execCommand("Copy");
        alert("团购地址复制成功");
    };


    jQuery.validator.addMethod("groupMasterPriceRules", function (value, element) {

        if ($('#type').val() == 2) {
            var masterPrice = $('#groupMasterPrice').val();
            var regstr = /^(([1-9]\d*)|\d)(\.\d{1,2})?$/;
            if (masterPrice == "" || masterPrice == null) {
                return true;
            }
            else if (masterPrice > 0 && regstr.test(masterPrice)) {
                return true;
            }
            return false;
        }
        return true;
    }, "拼主价不能小于0.01,并保留两位小数");
    jQuery.validator.addMethod("compareGroupPrice", function (value, element) {
        if ($('#type').val() == 2) {
            var price = $('#groupPrice').val();
            if (price != "" && price > 0 && value > parseFloat(price)) {
                return false;
            }
            return true;
        }
        return true;
    }, "拼主价不能大于拼团价");

    //周期性限购数比较
    jQuery.validator.addMethod("compareBuyLimitCount", function (value, element) {
        var buyLimit = $('#buyLimit').val();
        if (buyLimit != "" && value > parseInt(buyLimit)) {
            return false;
        }
        return true;
    }, "周期性限购数不能大于总限购数量");

    //验证周期性限购数量
    jQuery.validator.addMethod("compareBuyLimitCheck", function (value, element) {
        if ($('#cyclicalLimitCb').is(":checked")) {
            var cyclicLimit = $('#cyclicLimit').val();
            if (cyclicLimit == "" || parseInt(cyclicLimit) <= 0) {
                return false;
            }
            return true;
        }
        return true;
    }, "周期性限购数量不能为空");

    // 获取适用范围的商户数据
    /*var getShopMessage = function () {
        window.addEventListener('message', (e) => {
            let { type, fromSource, operationType } = e.data;
            debugger
            if (type == 'mp-shopmessage') {
                if (operationType == 'confirm') {
                    Edit.executeCount++;
                    Edit.selShopIdList = fromSource;
                    $("#spShopCount").html(fromSource.length);
                } else if (operationType == 'cancel') {
                    // 取消关闭弹窗即可
                } else if (operationType == 'delete') {
                    // 清除之前选中数据
                    Edit.selShopIdList = [];
                    $("#spShopCount").html(0);
                }
                $("#divShowSelShop").modal('hide');
            }
        })
    };*/

    //周期性限购数比较
    jQuery.validator.addMethod("singleCompareBuyLimitCount", function (value, element) {
        var buyLimit = $('#buyLimit').val();
        if (buyLimit != "" && value > parseInt(buyLimit)) {
            return false;
        }
        return true;
    }, "单笔订单限购数不能大于总限购数量");

    //验证周期性限购数量
    jQuery.validator.addMethod("singleBuyLimitCheck", function (value, element) {
        if ($('#singleOrderLimitCb').is(":checked")) {
            var singleBuyLimit = $('#singleBuyLimit').val();
            if (singleBuyLimit == "" || parseInt(singleBuyLimit) <= 0) {
                return false;
            }
            return true;
        }
        return true;
    }, "单笔订单限购数量不能为空");


    //验证券总价和团购价
    jQuery.validator.addMethod("couponAmountComparePriceCheck", function (value, element) {
        //已勾选支持分账
        if ($('#enableShareProfit').is(":checked")) {
            var singleBuyLimit = $('#singleBuyLimit').val();
            var price = $('#price').val();
            if (price == "" || price <= 0 || parseFloat(price)<=0) {
                return false;
            }
            var priceCent = price * 100;
            var totalCouponCent = 0;
            for (var i = 0; i < arrCouponData.length; i++) {

                totalCouponCent = totalCouponCent+ arrCouponData[i].CouponAmount;
            }
            if (totalCouponCent != priceCent) {
                return false;
            }
            return true;
        }
        return true;
    }, "券总价和团购价不相等");


    /*var initSelectShop = function (data) {
        $("#iframeActivityShopSel").attr("src", Menu.$SiteDomain_MP + "a/commpage/shop?mallId=" + $("#mallID").val() + "&status=1");
        $($("#iframeActivityShopSel")).off("load").on("load", function () {
            document.getElementById("iframeActivityShopSel").contentWindow.postMessage(
                {
                    type: 'mp-pagemessage',
                    fromSource: {
                        searchData: data,
                    },
                },
                '*'
            )
        });


        $("#divShowSelShop").modal('show');

    }*/
    //单选 选中第几个
    var checkClick = function (name, selectIndex) {
        var length = $("input[name='" + name + "']").length;
        if (length > selectIndex) {
            for (var i = 0; i < length; i++) {
                if (i == selectIndex) {
                    $($("input[name='" + name + "']")[i]).attr("checked", true);
                    $($("input[name='" + name + "']")[i]).parent('span').addClass("checked");
                } else {
                    $($("input[name='" + name + "']")[i]).parent('span').removeClass("checked");
                }
            }
        }
    }
    //初始加载适用范围
    var handScope = function () {
        /*$("#IsOpenScope").change(function () {
            $("#seller_ShopChoose").hide();
            if ($("#IsOpenScope").is(":checked")) {
                checkClick("ScopeType", 0);
                $(".IsOpenScopeClass").show();
                $("#spShopCount").html(0);
                Edit.selShopIdList = [];
            } else {
                checkClick("ScopeType", 0);
                $(".IsOpenScopeClass").hide();
            }
        });
        //适用范围变更
        $("input[type='radio'][name='ScopeType']").change(function () {
            if (this.value == "2") {
                $("#seller_ShopChoose").show();
            } else {
                $("#spShopCount").html(0);
                Edit.selShopIdList = [];
                $("#seller_ShopChoose").hide();
            }
        });
        //选择商户
        getShopMessage();
        $("#seller_ShopChoose").click(function () {
            initSelectShop(Edit.selShopIdList);
        });*/
    };

    //分类
    var handleCategoryEdit = function () {
        var error = $('.alert-danger', categoryForm);
        var success = $('.alert-success', categoryForm);

        categoryForm.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                CategoryName: {
                    required: true,
                    validInput: true,
                },
                CategoryWeight: {
                    required: true,
                    digits: true
                },
            },

            messages: {
                CategoryName: {
                    required: "分类名称不能为空",
                    validInput: "名称不能包含特殊字符",
                },
                CategoryWeight: {
                    required: "权重不能为空",
                    digits: "只能输入大于等于0的整数"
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

        $('#btnSaveCategory').click(function () {
            postSaveCategoryData();
        });

        jQuery.validator.addMethod("validInput", function (value, element) {
            var req = /^[^~!@#$%^&*()_+{}:"<>?！￥……（）——：“《》？\[\];',.\/，。、]+$/;
            if (!req.test(value)) {
                return false;
            }
            return true;
        }, "不能包含特殊字符");

        $("#btnCreateCategory").click(function () {
            $("#txtCategoryName").val("")
            $("#txtCategoryWeight").val(0)
            $("#txtDes").val("")
            $("#divCreateCategory").modal('show');
        });
    }

    //保存分类
    var postSaveCategoryData = function () {
        var pageContent = $('#formTuanCategory');
        App.blockUI(pageContent, false);
        if (categoryForm.validate().form()) {
            var categoryData = {
                MallId: $("#mallID").val(),
                Name: $("#txtCategoryName").val(),
                Weight: $("#txtCategoryWeight").val(),
                Des: $("#txtDes").val()
            };
            var postData = {
                formData: JSON.stringify(categoryData),
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Tuan/SaveEditCategory",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (!res.success) {
                        ShowError(res.err);
                    } else {
                        $("#categoryId").val(res.data);
                        initCategory();
                        $("#divCreateCategory").modal('hide');
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    return {
        init: function () {
            handleEdit();
            initCategory();
            handleUploadifyBigImage();
            handleUploadifySmallImage();
            handleUploadifySharePicture();
            handleUploadifyH5SharePicture();
            typeChanged();
            handScope(); //初始加载适用范围
            handleCategoryEdit();

            // 展示
            $("#btn_demoPhoto").click(function () {
                $("#div_demoPhoto").modal('show');
            });
            // 关闭弹框
            $("#closeDemoPhoto").click(function () {
                $("#div_demoPhoto").modal('hide');
            });
            //确定选择
            $("#confirmDemoPhoto").click(function () {
                const radios = [...document.querySelectorAll('.demo_photo_checkbox') || []]
                const res = radios.filter((item) => item.checked)
                if (res.length > 0) {
                    console.dir(res[0])
                    const img = document.querySelector('#imgBigImage')
                    img.src = res[0].value
                    $("#bigImage").val(res[0].dataset.value1);
                }
                // 关闭弹窗
                $("#div_demoPhoto").modal('hide');
            });
        },
        addCoupon: addCoupon,
        doAddContent: doAddContent,
        showShopList: showShopList,
        //setFirstImg: setFirstImg,
        delContent: delContent,
        addRemark: addRemark,
        doAddOrEditRemark: doAddOrEditRemark,
        editRemark: editRemark,
        delRemark: delRemark,
        validCouponData: validCouponData,
        getRemarkData: getRemarkData,
        showImage: showImage,
        showDesc: showDesc,
        setStock: setStock,
        doSetStock: doSetStock,
        typeChanged: typeChanged,
        doCopyLinkUrl: doCopyLinkUrl,
        selShopIdList: selShopIdList,
    };
}();