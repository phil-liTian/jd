var Edit = function () {
    var rowid = 0;
    var form = $('#formGlobalConfig');

    // 新增、编辑
    var postData = function () {
        console.log('form.validate()', form.validate());
        
        if (form.validate().form()) {
            var pageContent = $('.form');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            formData.Captch = $('#Captch:checked').length > 0;
            formData.CaptchForFlash = $('#CaptchForFlash:checked').length > 0;
            formData.CaptchForGroup = $('#CaptchForGroup:checked').length > 0;
            formData.MinDeductAmount = Number($("#MinDeductAmount").val() * 100).toFixed();
            formData.SharePicture = $("#sharePicture").val();
            formData.ShareTitle = $("#shareTitle").val();
            formData.ShareContent = $("#shareContent").val();
            formData.IsOpenBuyerMsg = $("#isOpenBuyerMsg").is(":checked");
            formData.PushMins = $("#pushMins").val();
            formData.ImageShowType = $("input[name='ImageShowType']:checked").val();


            //分账配置
            formData.SharingConfig = {};
            var sharingConfig = {};
            sharingConfig.EnableShareProfit = $('#enableShareProfit').is(":checked");
            sharingConfig.MallCommissionMchId = $('#enableShareProfit').is(":checked") ? $('#mallCommissionMchId').val() : 0;
            sharingConfig.AutoShareHours = $('#enableShareProfit').is(":checked") && $('#autoShareHours').val() > 0 ? $('#autoShareHours').val() : 0;
            formData.SharingConfig = sharingConfig;


            var postData = {
                formData: encodeURIComponent(JSON.stringify(formData)),
                mallID: Tools.GetParam("mallid")
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/api/tuan/DoGlobalConfigEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips("保存成功", 1500, function () {
                                location.href = "/tuan/GlobalConfigEdit?MallId=" + $('#mallID').val() + "&groupID=" + Menu.groupID;
                            });
                        }
                        else {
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
    //初始化数据
    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        console.log('handleEdit====');
        

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                RefundReadme: {
                    required: true
                },

                MinDeductScore: {
                    validateScore: true,
                },
                MinDeductAmount: {
                    validateAmount: true,
                    number: true,
                    decimalPriceChecked: true
                },
                PushMins: {
                    checkInteger: true,
                },
                MallCommissionMchId: {
                    checkMallCommissionMchId: true,
                },
                AutoShareHours: {
                    checkAutoShareHoursInteger: true,
                },
            },

            messages: {
                RefundReadme: {
                    required: "退款说明不能为空"
                },

                MinDeductScore: {
                    validateIntegral: "请输入大于0的整数",
                },
                MinDeductAmount: {
                    validateAmount: "金额需大于0",
                    number: "团购价为数字类型",
                    decimalPriceChecked: "请保留2位小数"
                },
                PushMins: {
                    checkInteger: "请输入大于0的整数",
                },

                MallCommissionMchId: {
                    checkMallCommissionMchId: "请选择商场抽佣账号",
                },

                AutoShareHours: {
                    checkAutoShareHoursInteger: "请输入大于等于0的整数",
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

        $('#btnSave').click(function () {
            console.log('btnSave--->');
            
            postData();
        });

        $("input[name='TuanListType']").change(function () {
            var value = $(this).val();
            if (value == "0") {
                $("#imgSharePictureBig").show();
                $("#imgSharePictureSmall").hide();
            }
            else {
                $("#imgSharePictureSmall").show();
                $("#imgSharePictureBig").hide();
            }
        });

        $("input[name='ImageShowType']").change(function () {
            var value = $(this).val();
            if (value == "2") {
                $("#imgSquare").show();
                $("#imgRectangle").hide();
            }
            else {
                $("#imgRectangle").show();
                $("#imgSquare").hide();
            }
        });

        $("#mixedPaySwitch").change(function () {
            var refund = $("#CanMixedPay").is(":checked");
            if (refund)
                $("#deductRuleDiv").show();
            else {
                $("#deductRuleDiv").hide();
            }
        });


        $("#shareBtnSwitch").change(function () {
            var enableShare = $("#enableShareProfit").is(":checked");
            if (enableShare)
                $(".tuanShareDiv").show();
            else {
                $(".tuanShareDiv").hide();
            }
        });

        jQuery.validator.addMethod("validateScore", function (value, element) {
            if ($('#CanMixedPay').is(':checked')) {
                var regex = /^[1-9]\d*$/;
                if (!regex.test(value)) {
                    $("#ruleWarn").show();
                    return false;
                }
                return true;
            }
            return true;
        }, "请输入大于0的整数");


        jQuery.validator.addMethod("validateAmount", function (value, element) {
            if ($('#CanMixedPay').is(':checked')) {
                var amount = $.trim($("#MinDeductAmount").val());
                if (amount > 0) {
                    return true;
                }
                return false;
            }
            return true;
        }, "金额需大于0");

        jQuery.validator.addMethod("decimalPriceChecked", function (value, element) {
            var regex = /^\d+(?:\.\d{1,2})?$/
            if (!regex.test(value)) {
                return false;
            }
            return true;
        }, "请保留2位小数");
        //删除团购分享图片
        $('#btnRemoveSharePicture').click(function () {
            $("#imgSharePicture").attr("src", $("#imgSharePicture").attr("defaultSrc"));
            $("#sharePicture").val('');
        });

        jQuery.validator.addMethod("checkInteger", function (value, element) {
            var regex = /^[1-9]\d*$/;
            if (!regex.test(value)) {
                return false;
            }
            return true;
        }, "请输入大于0的整数");


        jQuery.validator.addMethod("checkMallCommissionMchId", function (value, element) {

            if ($('#enableShareProfit').is(':checked')) {

                var mchId = $("#mallCommissionMchId").val();

                //if (mchId == '' || parseInt(mchId) <= 0) { //20251128改为抽佣账号可不填写，不填写时 商场抽佣比例只能设置为0
                if (mchId == '' || parseInt(mchId) < 0) {
                    return false;
                }
            }
            return true;
        }, "请选择商场抽佣账号");


        jQuery.validator.addMethod("checkAutoShareHoursInteger", function (value, element) {

            if ($('#enableShareProfit').is(':checked')) {
                var regex = /^[0-9]\d*$/;
                if (!regex.test(value)) {
                    return false;
                }
            }
            return true;
        }, "请输入大于等于0的整数");

    }

    //加载上传图片信息500*400
    var handleUploadifySharePicture = function () {
        $('.LogoUploadifyRefSharePicture').cropper({
            message: {
                // 'iframeUrl': Menu.$SiteDomain_MP+ 'a/publicpage/cropper'
                'iframeUrl': "https://mp.mallcoo.cn/a/publicpage/cropper"
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
                'buttonText':"上传"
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
                if (data.resJSON && data.key == "LogoUploadifyRefSharePicture") {
                    var resJSON = data.resJSON;
                    $("#imgSharePicture").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#sharePicture").val(App.img_folder + "/" + resJSON.filePath);
                    $('#sharePicture').attr("photowidth", 500).attr("photoheight", 400);
                }
            }
        })
    }

    return {
        init: function () {
            handleEdit();
            handleUploadifySharePicture();
        },
        //ShiftTop: ShiftTop,
        //ShiftBotton: ShiftBotton,
        //ShiftUp: ShiftUp,
        //ShiftDown: ShiftDown,
        //editCategoryingCategory: editCategoryingCategory,
        //saveData: saveData
    };
}();