//显示错误消息
function ShowError(msg) {
    $("#div_Message").html(msg);
    $("#div_Msg").modal('show');
}

var Edit = function () {

    var form = $('#formInfo');

    var handleBasicInfo = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true
                },
                StockCount: {
                    required: true,
                    min: 0,
                    digits: true,
                    compareThirdCount:true
                },
                MaxChangeCount: {
                    required: true,
                    min: 0,
                    digits: true
                },
                OrderRank: {
                    required: true,
                    min: 0,
                    digits: true,
                },
                Photo: {
                    required: true
                },
                OnlineTime: {
                    required: true
                },
                OfflineTime: {
                    required: true,
                    compareOnlineTime: true
                },
                ExchangeStartTime: {
                    required: true
                },
                ExchangeEndTime: {
                    required: true,
                    compareExchangeTime: true
                },
                Bonus: {
                    required: true,
                    digits: true,
                },
                MPPrice: {
                    digits: true,
                },
                Content: {
                    checkImg: true
                },
                MarketPrice:
                {
                    required: false,
                    min:0.01,
                    max: 1000000,
                    isValidatePrice:true
                },
                PayMoney:
                {
                    required: false,
                    min: 0.01,
                    max: 1000000,
                    isValidatePrice: true
                },
            },

            messages: {
                Name: {
                    required: "请填写礼品名称"
                },
                StockCount: {
                    required: "请填写库存数",
                    digits: "请输入整数",
                    min: "库存数必须为大于等于0的整数",
                    compareThirdCount:"库存不能大于第三方实时库存"
                },
                MaxChangeCount: {
                    required: "请填写限购数量",
                    digits: "请输入整数",
                    min: "限购数量必须为大于等于0的整数"
                },
                OrderRank: {
                    required: "请填写排序权重",
                    digits: "请输入整数",
                    min: "排序权重必须为大于等于0的整数"
                },
                Photo: {
                    required: "请上传礼品图片"
                },
                OnlineTime: {
                    required: "请选择上架时间",
                },
                OfflineTime: {
                    required: "请选择下架时间",
                    compareOnlineTime: "下架时间不能小于上架时间"
                },
                ExchangeStartTime: {
                    required: "请选择兑换开始时间"
                },
                ExchangeEndTime: {
                    required: "请选择兑换结束时间",
                    compareExchangeTime: "兑换结束时间不能小于兑换开始时间"
                },
                Bonus: {
                    required: "所需积分",
                    digits: "所需积分为大于等于0的整数",
                },
                MPPrice: {
                    digits: "所需积分为大于等于0的整数",
                },
                Content: {
                    checkImg: "请上传图片，不要直接粘贴图片"
                },
                MarketPrice:
                {
                    min: "市场价不能小于0.01",
                    max: "市场价不能大于1000000",
                },
                PayMoney: {
                    min: "支付金额不能小于0.01",
                    max: "支付金额不能大于1000000",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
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

        jQuery.validator.addMethod('checkImg', function (value, element)
        {
            return !(/(src="data:image\/)/gi.test(value));
        }, '请上传图片，不要直接粘贴图片');
        jQuery.validator.addMethod("compareOnlineTime", function (value, element) {//上架时间
            return !App.compareDateTime($("#OnlineTime").val(), value);
        }, "上架时间不能小于下架时间");
        jQuery.validator.addMethod("compareExchangeTime", function (value, element) {//上架时间
            return !App.compareDateTime($("#ExchangeStartTime").val(), value);
        }, "兑换结束时间不能小于兑换开始时间");
        jQuery.validator.addMethod("compareThirdCount", function (value, element) {//库存校验
            if ($($("#GiftType option:selected")[0]).data("type") == "CRMGift") {
                // 使用第三方crm
                if (parseInt($("#ThirdStockCount").val()) < parseInt(value))
                {
                    return false;
                }
            }
            return true;
        }, "库存不能大于第三方实时库存");

        jQuery.validator.addMethod("isValidatePrice", function (value, element) {//库存校验
            if (value == "" || value==null) {
                return true;
            }
            return App.isPrice(value);
        }, "最多保留两位小数");
        

        $(".form_datetime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd hh:ii',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        //礼品列表
        $("#CrmItemNo").select2({
            placeholder: "请输礼品名称",
            minimumInputLength: 0,
            ajax: {
                type: "POST",
                url: "/Gift/Gift/GetThirdGiftList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        name: term, // search term
                        limit: 100,
                        mallID: $("#mallID").val(),
                    };
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter remote JSON data
                    return {
                        results: data.cards
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            initSelection: function (element, callback) {
                form.find(".select2-chosen").text($("#Name").val());
            },
            formatResult: cardFormatResult, // omitted for brevity, see the source of this page
            formatSelection: cardFormatSelection, // omitted for brevity, see the source of this page
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) {
                return m;
            } // we do not want to escape markup since we are displaying html in results
        });

        $('#btnSave').click(function () {
            saveCategory();
        });

        $("#IsHaveThumbnail").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked")
            {
                $(this).val(true);
                $("#ThumbnailDiv").show();
            }
            else
            {
                $(this).val(false);
                $("#ThumbnailDiv").hide();
            }
        });

        $("#IsAdvancedRestriction").change(function () {
            var isSelected = $(this).attr("checked");
            if (typeof (isSelected) != "undefined" && isSelected == "checked") {
                $(this).val(true);
                $("#AdvancedRestrictionDiv").show();
            }
            else {
                $(this).val(false);
                $("#AdvancedRestrictionDiv").hide();
            }
        });

        $('#divShowKbActivity').off('hidden.bs.modal').on('hidden.bs.modal', function () {
            doAddContent(selectActivity);
        })
    }

    //格式化下列表选项
    var cardFormatResult = function (card) {
        var markup = "<table class='movie-result'><tr>";
        markup += "<td valign='top'><h5 style='margin-left:5px;'>" + card.Title + "</h5>";
        markup += "</td></tr></table>"

        return markup;
    }

    //选中方法
    var cardFormatSelection = function (card) {
        $("#Name").val(card.Title);
        $("#CrmGiftName").val(card.Title);
        $("#Bonus").val(card.Point);
        $("#StockCount").val(card.StockCount);
        $("#ItemNo").val(card.ID);
        // 设置库存、积分不可改变
        $("#Bonus").attr("readonly", "readonly");
        $("#ItemNo").attr("readonly", "readonly");
        //$("#StockCount").attr("readonly", "readonly");
        $("#ThirdStockCount").val(card.StockCount);
        // 客服台礼品
        $("#MPPrice").val(card.Point);
        $("#MPPrice").attr("readonly", "readonly");
        // 附加字段
        if (card.Remark != "" && card.Remark!=null)
        {
            $("#Remark").val(card.Remark);
        }
        else
        {
            $("#Remark").val("");
        }

        return card.Title;
    }

    var saveCategory = function () {
        if (form.validate().form()) {
            var data = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            if ($("#IsHaveThumbnail").val() == "true" && $("#Thumbnail").val() == "")
            {
                App.unblockUI(pageContent);
                App.showTips('请上传列表图片');
                return false;
            }


            if ($("#CouponTd").length == 0 && parseInt(data.ID) <= 0)
            {
                App.unblockUI(pageContent);

                App.showTips('请选择投放的券!');
                return false;
            }

            // 分类 GiftCategoryName
            data.GiftCategoryName = $($("#GiftCategoryID option:selected")[0]).data("name");

            //会员卡类型
            var mallCardTypeList = [];
            data.IsNeedCard = $("#IsNeedCard").is(':checked');
            if (data.IsNeedCard) {
                if (data.MallCardTypeIDList != null && data.MallCardTypeIDList != '') {
                    var mallCardTypeIDList = data.MallCardTypeIDList.split(',');
                    if (mallCardTypeIDList.length > 0) {
                        $.each($("#MallcardTypeListDiv span[class='checked']"), function (i, v) {
                            mallCardTypeList.push({ ID: $(v).find("[name='MallCardTypeIDList']").val(), Name: $.trim($(v).parent().parent().text().replace(/[\r\n]/g, "")) });
                        });
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips('请选择对应的会员类型');
                        return false;
                    }
                } else {
                    App.unblockUI(pageContent);
                    App.showTips('请选择对应的会员类型');
                    return false;
                }

            }

            data.IsMPGift = false;
            data.MPPrice = 0;
            // 
            var mkPrice = $("#MarketPrice").val();
            if (mkPrice != "" && !App.isPrice(mkPrice))
            {
                App.unblockUI(pageContent);
                App.showTips('市场价为最多保留两位小数的数值!');
                return false;
            }

            data.MallCardTypeList = mallCardTypeList;
            data.VoucherCoupon = VoucherCouponObj;

            if (VoucherCouponObj == null && parseInt(data.ID) <= 0) {
                App.unblockUI(pageContent);
                App.showTips('请选择投放的券');
                return false;
            }
            data.CardVoucherRuleID = VoucherCouponObj.ID;

            if (parseInt(data.ID) <= 0 && VoucherCouponObj.StoreOverCount < parseInt($("#StockCount").val())) {
                App.unblockUI(pageContent);
                App.showTips('礼品库存数量不能大于投放券的可用数量');
                return false;
            }
            // 投放时间与兑换开始与结束时间的对比
            if (VoucherCouponObj.BeginTime > $("#ExchangeStartTime").val())
            {
                App.unblockUI(pageContent);
                App.showTips('兑换开始-结束时间在营销活动时间段外，请修改后再保存');
                return false;
            }
            if (VoucherCouponObj.EndTime < $("#ExchangeEndTime").val()) {
                App.unblockUI(pageContent);
                App.showTips('兑换开始-结束时间在营销活动时间段外，请修改后再保存');
                return false;
            }
            
            // 礼品说明
            var gdesc = data.Content;
            delete data.Content;
            var exdesc = data.ExchangeDesc;
            delete data.ExchangeDesc;
            data.PayType = $("input[name='PayType']:checked").val();
            
            if (data.PayType == "1")// 混合支付
            {
                if ((parseInt($("#Bonus").val()) || 0) <= 0)
                {
                    App.unblockUI(pageContent);
                    App.showTips('混合支付积分必须大于0');
                    return false;
                }
            }

            data.IsNotShowInGiftList = $("#IsNotShowInGiftList").is(':checked');
            data.CouponType = 1;
            var postData = {
                postData: JSON.stringify(data),
                content: gdesc,
                desc: exdesc
            };

            
            $.ajax({
                url: "/Gift/Gift/SaveKoubeiGift",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                            //window.opener.location.reload();
                            window.close();
                            //setTimeout(function () { window.location.href = "/Gift/Gift/Edit?mallID=" + $("#mallID").val() + "&ID=" + res.ID + "&groupID=6"; }, 500);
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
    }

    var handleUploadify = function () {
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "gif" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG、GIF格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 4)
                    {
                        window.alert("请上传小于4M的礼品图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (ph < 320) {
                            window.alert("请上传最小宽度为320px的礼品图片");
                            return false;
                        }
                        if (pw / ph != 75 / 32) {
                            window.alert("请上传宽、高比为75:32的礼品图片");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var delPhoto = function () {
        $("#imgLogo").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Photo").val("");
    }

    var ThumbnailUploadify = function () {
        App.uploadifive("ThumbnailUploadify", "上传", 56, 25, "divThumbnailForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "gif" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG、GIF格式的图片");
                        return false;
                    }
                   
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的礼品图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (ph < 375) {
                            window.alert("请上传最小宽度为375px的图片");
                            return false;
                        }
                        if (pw / ph != 1 / 1) {
                            window.alert("请上传宽、高比为1:1的图片");
                            return false;
                        }
                        $("#imgThumbnail").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Thumbnail").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var delThumbnailPhoto = function () {
        $("#imgThumbnail").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#Thumbnail").val("");
    }


    var xhEditor = function () {
        //初始化
        $('#Content').xheditor({
            tools: 'skin1',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });

        $('#ExchangeDesc').xheditor({
            tools: 'skin1',
            //以下是添加代码
            cleanPaste: 2,
            inlineScript: false,
            internalScript: false,
            linkTag: false,
            onPaste: function (res) {
                res = res.replace(/<img.*?(?:>|\/>)/gi, '');
                return res;
            },
            //以上是添加代码
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }

    var GetCouponView = function (mallid) {
        if ($("#StockCount").val() == "" || parseInt($("#StockCount").val()) <= 0) {
            App.showTips('请先输入礼品库存!');
            return false;
        }
        // 弹框提示
        $("#messageTips").modal("show");
    }

    var SelectKBCouponType = function()
    {
        var selectKBCouponType = $("input[name='SelectKBCouponType']:checked").val();
        $("#messageTips").modal("hide");

        //var pageContent = $("#divShowKbActivity");
        //App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteMP_Koubei + "temp/activity/list?mallID=" + Menu.mallID,
            success: function (res) {
                //App.unblockUI(pageContent);
                $("#divKbActivityHtml").html(res);
                $("#divShowKbActivity").modal("show");
            },
            error: function (res) {
                App.showTips("加载数据失败！");
                //App.unblockUI(pageContent);
            },
        });
    }

    var VoucherCouponObj = null;
    var doAddContent = function (coupon) {
        var selectedCoupon = coupon;
        if (selectedCoupon == "" || selectedCoupon == null) {
            App.showTips('请先选择投放的口碑券!');
            return false;
        }
        if (parseInt($("#StockCount").val()) > selectedCoupon.residueInventory) {
            App.showTips('您输入的礼品库存是' + parseInt($("#StockCount").val()) + ',已大于券的可用库存' + selectedCoupon.residueInventory + ',请重新选择券!');
            return false;
        }
        VoucherCouponObj = new Object();
        // 拼接html
        var trHtml = "<tr>";
        // 活动ID
        VoucherCouponObj.ID = selectedCoupon.id;
        trHtml += "<td>" + selectedCoupon.id + "</td>";
        // 活动名称
        VoucherCouponObj.Name = selectedCoupon.name;
        trHtml += "<td>" + selectedCoupon.name + "</td>";
        // 活动类型     
        VoucherCouponObj.TypeName = selectedCoupon.typeDesc;
        trHtml += "<td>" + selectedCoupon.typeDesc + "</td>";
        // 库存
        VoucherCouponObj.StoreOverCount = selectedCoupon.residueInventory;
        trHtml += "<td>" + selectedCoupon.residueInventory + "</td>";
        //活动开始时间
        VoucherCouponObj.BeginTime = selectedCoupon.startTime;
        trHtml += "<td>" + selectedCoupon.startTime + "</td>";
        //活动结束时间
        VoucherCouponObj.EndTime = selectedCoupon.endTime;
        trHtml += "<td>" + selectedCoupon.endTime + "</td>";
        // 券信息
        VoucherCouponObj.StatuName = selectedCoupon.voucherNames;
        trHtml += "<td>" + selectedCoupon.voucherNames + "</td>";
        trHtml += "<td><a id = 'CouponTd' class='btn btn-default green'>删除</a></td>";
        trHtml += "</tr>";
        $("#couponBody").html(trHtml);

        $(document).delegate("#CouponTd", "click", function () {
            $(this).parents('tr').remove();
            selectActivity = null;
        });
        $('#CardVoucherRuleID').val(selectedCoupon.id);
    }


    //显示商家信息
    var showShopList = function (shoplistStr) {
        App.showTips(unescape(shoplistStr),1000*60*5);
    }

    var SelectMallcardType = function (target, relatedID) {
        if ($(target).is(':checked')) {
            $("#" + relatedID).show();
        }
        else {
            $("#" + relatedID).hide();
        }
    }

    var SelectChange = function (target, relatedID, type) {
        $("#Name").val("");
        $("#Bonus").val(0);
        $("#StockCount").val(0);
        $("#ItemNo").val("");
        $("#CrmGiftName").val("");
        $("#ThirdStockCount").val(0);

        if (type == "category") {
            if ($($("#GiftType option:selected")[0]).data("type") == "CRMGift") {
                $("#ItemNoDiv .select2-chosen").text("");
                // 使用第三方crm
                $(relatedID).show();
                $("#ThirdStockCountDiv").show();
            }
            else {
                $(relatedID).hide();
                $("#Bonus").attr("readonly", false);
                $("#ItemNo").attr("readonly", false);
                $("#StockCount").attr("readonly", false);
                $("#ThirdStockCountDiv").hide();
            }
            return false;
        }
        if ($(target).val() == "true") {
            $("input[name='" + relatedID + "']").val(1);
            $("#" + relatedID).hide();
        }
        else {
            $("#" + relatedID).show();
        }
    }


    return {
        init: function () {
            handleBasicInfo();
            handleUploadify();
            ThumbnailUploadify();
            $("#refresh").click(function () {
                reloadCategory();
            })
            xhEditor();
        },
        delPhoto: delPhoto,
        delThumbnailPhoto: delThumbnailPhoto,
        GetCouponView: GetCouponView,
        SelectChange: SelectChange,
        SelectMallcardType: SelectMallcardType,
        showShopList: showShopList,
        SelectKBCouponType: SelectKBCouponType
    }
}();
