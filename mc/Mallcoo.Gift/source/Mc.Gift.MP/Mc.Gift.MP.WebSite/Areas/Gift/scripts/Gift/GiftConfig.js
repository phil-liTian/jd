var GiftConfig = function () {
    var form = $('#formInfo');
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                CoinName: {
                    required: true
                },
                SigleExchangeMaxCount: {
                    required: true,
                    min: 1,
                    max:99,
                    digits: true,
                },
                StockReminderCount: {
                    required: true,
                    digits: true,
                    min: 0,
                },
                StockReminderStartHour: {
                    digits: true,
                    required: true,
                    min: 0,
                    max: 24,
                    compareEndHour: true
                },
                StockReminderEndHour: {
                    digits: true,
                    required: true,
                    min: 0,
                    max: 24,
                    compareStartHour: true
                },
                RateMoney: {
                    //min: 0.01,
                    max: 1000000,
                    isValidatePrice: true
                },
                RateBonus: {
                    digits: true,
                }
            },

            messages: {
                CoinName: {
                    required: "请填写用户积分货币名称"
                },
                SigleExchangeMaxCount: {
                    required: "请填写用户单次选择数",
                    digits: "请输入整数",
                    min: "用户单次选择数必须为大于0的整数",
                    max: "用户单次选择数为不能大于99的整数"
                },
                RateMoney: {
                    min: "金额不能小于0.01",
                    max: "金额不能大于1000000"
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
                error.appendTo(element.closest('.col-md-4') || element.closest('.col-md-9'));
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

        jQuery.validator.addMethod("compareEndHour", function (value, element) {//开始时间

            return parseFloat($("#StockReminderEndHour").val()) > parseFloat($("#StockReminderStartHour").val());
        }, "");

        jQuery.validator.addMethod("compareStartHour", function (value, element) {//开始时间
            
            return parseFloat($("#StockReminderEndHour").val()) > parseFloat($("#StockReminderStartHour").val());
        }, "结束时段须大于开始时段");

        jQuery.validator.addMethod("isValidatePrice", function (value, element) {
            if (value == "" || value == null) {
                return true;
            }
            return App.isPrice(value);
        }, "最多保留两位小数");

        //$('#btnSave').click(function () {
        //    saveConfig();
        //});
        $("input[name='IsUseBonusCoin']").change(function () {
            if ($(this).val() == "true")
            {
                $("#CoinName").val("积分");
                $("#CoinName").attr("type","hidden");
            }
            else
            {
                $("#CoinName").val("");
                $("#CoinName").attr("type", "text");
            }
        });

        $('.nav-tabs a').click(function (e) {
            e.preventDefault();
            $(this).tab('show');
        });
    }

    var xhEditor = function () {
        //初始化
        $('#ExchangeNotes').xheditor({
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

    var SwitchTab = function(target)
    {
        var refId = $(target).attr("id");
        var divID = "";
        if (refId == "IsShowCountdown") {
            divID = "#IsShowCountdownDiv";
        }
        if (refId == "IsExpiredReturnStock")
        {
            divID = "#ReturnStockAndFeeDiv";
        }
        else if(refId == "IsOpenStockReminder")
        {
            divID = "#StockReminderDiv";
        }
        else if (refId == "IsHasCarousel")
        {
            divID = "#CarouselDiv";
        }
        else if (refId == "PayType")
        {
            //divID = "#exchangeRate";
        }
        if ($(target).is(':checked') && divID != "") {
            $(divID).show();
        }
        else
        {
            if (divID != "")
            {
                $(divID).hide();
            }
            
            if (refId == "IsOpenStockReminder")
            {
                $("#StockReminderCount").val(0);
                $("#StockReminderStartHour").val(0);
                $("#StockReminderEndHour").val(1);
            }
        }
    }

    var saveConfig = function (type) {
        if (form.validate().form()) {
            var data = form.serializeObject();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var exchangeNotes = data.ExchangeNotes;
            delete data.ExchangeNotes;
            data.IsCaptcha = $("#IsCaptcha").is(':checked');
            data.IsHasCarousel = $("#IsHasCarousel").is(':checked');
            data.IsShowSellOut = $("#IsShowSellOut").is(':checked');
            data.IsExpiredReturnStock = $("#IsExpiredReturnStock").is(':checked');
            data.IsReturnStockAndFee = $("#IsReturnStockAndFee").is(':checked');
            data.IsOpenStockReminder = $("#IsOpenStockReminder").is(':checked');
            data.IsArrivalNotice = $("#IsArrivalNotice").is(':checked');
            data.IsShowCountdown = $("#IsShowCountdown").is(':checked');
            data.IsShowCountdownByList = !$("#IsShowCountdownByList").is(':checked');
            data.IsSupportExpress = $("#IsSupportExpress").is(':checked');
            // 支付方式
            data.PayType = $("#PayType").is(':checked') ? 1 : 0;
            data.CouponType = $("#CouponType").is(':checked') ? 1 : 0;
            //if (data.PayType == 1 && (data.RateBonus == "" || data.RateMoney == ""))
            //{
            //    App.showTips("请输入积分金额通兑比例");
            //    App.unblockUI(pageContent);
            //    return false;
            //}
            data.ExchangeRate = {};
            //if (data.PayType == 1)
            //{
            //    data.ExchangeRate = { Money: data.RateMoney, Bonus: data.RateBonus };
            //}
            // 转发内容

            //图片定制大小
            var PhotoSize_Width = $("#PhotoSize_Width").val();
            var PhotoSize_Height = $("#PhotoSize_Height").val();
            var ThumbnailSize_Width = $("#ThumbnailSize_Width").val();
            var ThumbnailSize_Height = $("#ThumbnailSize_Height").val();
            if (PhotoSize_Width && PhotoSize_Height) {
                data.PhotoSize = {
                    Width: PhotoSize_Width,
                    Height: PhotoSize_Height
                }
            }
            if (ThumbnailSize_Width && ThumbnailSize_Height) {
                data.ThumbnailSize = {
                    Width: ThumbnailSize_Width,
                    Height: ThumbnailSize_Height
                }
            }
            //
            data.IsShowAIHelpWrite = $("#IsShowAIHelpWrite").is(':checked');
            data.ShareContent = {
                Content: data.ShareContentContent,
                Title: data.ShareContentTitle,
                Photo: data.ShareContentPhoto
            };
            if (data.IsOpenStockReminder)
            {
                if ($.trim($("#StockReminderMobileList").val())=="")
                {
                    App.showTips("请输入库存提醒联系人");
                    App.unblockUI(pageContent);
                    return false;
                }
                data.StockReminder = { Count: $("#StockReminderCount").val(), MobileList: $.trim($("#StockReminderMobileList").val()), StartHour: $("#StockReminderStartHour").val(), EndHour: $("#StockReminderEndHour").val() };
            }
            var postData = {
                postData: JSON.stringify(data),
                exchangeNotes: window.filterXSSVal(exchangeNotes),
                type: type
            };

            $.ajax({
                url: "/Gift/Gift/SaveGiftConfig",
                type: "POST",
                data: postData,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功', 1000);
                    }
                    else {
                        App.showTips('操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    //初始化分享图片
    var sharePhotoUploadify = function () {
        $('.SharePhotoUploadify').cropper({
            message: {
                'iframeUrl': `${Menu.SiteDomain_MP}a/publicpage/cropper`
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
                if (data.resJSON && data.key == "SharePhotoUploadify") {
                    var resJSON = data.resJSON;
                    $("#imgSharePhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        })
        //App.uploadifive("SharePhotoUploadify", "上传", 56, 25, "divSharePhotoForUploadify", App.img_folder, App.UpLoadType.File, function () {
        //    if (arguments[3] != null && arguments[2] != null) {
        //        var resJSON = eval('(' + arguments[3] + ')');
        //        if (resJSON.err == '') {
        //            var fileType = resJSON.fileType.toLowerCase();
        //            if (!(fileType == "png" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
        //            {
        //                window.alert("请选择PNG、JPG、JPEG格式的图片");
        //                return false;
        //            }

        //            if (resJSON.fileSize / (1024 * 1024) > 4) {
        //                window.alert("请上传小于4M的礼品图片");
        //                return false;
        //            }
        //            var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
        //            //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
        //            App.imgLoad(upUrl, function (pw, ph) {
        //                if (pw != 500 || ph != 400) {
        //                    window.alert("请上传尺寸为500*400的图片");
        //                    return false;
        //                }
        //                $("#imgSharePhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
        //                $("#SharePhoto").val(App.img_folder + "/" + resJSON.filePath);
        //            });
        //        }
        //        else {
        //            window.alert(resJSON.err);
        //        }
        //    }
        //});
    }
    //删除分享图片
    var delSharePhoto = function () {
        $("#imgSharePhoto").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#SharePhoto").val("");
    }
    var gotoRecommend = function () {
        window.open(`${SiteDomain_Content}Recommend/Recommend/List?mallID=${Menu.mallID}&groupID=7`);
    }
    var resetPhopSize = function () {
        $("#PhotoSize_Width").val("750")
        $("#PhotoSize_Height").val("320")
        $("#ThumbnailSize_Width").val("375")
        $("#ThumbnailSize_Height").val("375")
    }
    return {
        init: function () {
            handleForm();
            xhEditor();
            sharePhotoUploadify();
        },
        SwitchTab: SwitchTab,
        saveConfig: saveConfig,
        delSharePhoto: delSharePhoto,
        gotoRecommend: gotoRecommend,
        resetPhopSize: resetPhopSize
    };
}();