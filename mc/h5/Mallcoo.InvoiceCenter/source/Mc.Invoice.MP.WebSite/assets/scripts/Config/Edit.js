var Edit = function () {
    var base64Image = "";
    function convert64Image(src, callback) {
        var image = new Image();
        image.src = src + '?v=' + Math.random(); // 处理缓存
        image.crossOrigin = "*";  // 支持跨域图片
        image.onload = function () {
            var base64 = getBase64Image(image);
            callback(base64);
        }
    }

    function getBase64Image(img) {
        var canvas = document.createElement("canvas");
        canvas.width = img.width;
        canvas.height = img.height;
        var ctx = canvas.getContext("2d");
        ctx.drawImage(img, 0, 0, img.width, img.height);
        var dataURL = canvas.toDataURL("image/png");  // 可选其他值 image/jpeg
        return dataURL;
    }

    var form = $('#formInfo');
    var SaveCompany = function () {
        var pageContent = $('form');
        var formData = form.serializeObject();

        formData.Company = {};

        var isValidate = true;
        $("#div" + formData.Platform).find("input[type='text'],input[type='password'],input[type='checkbox'],select").each(function (index, item) {
            if (form.validate().element($(item))) {
                if ($(item).attr('name') != 'InvoiceDesc' && $(item).attr('name') != "TaxVersion") {
                    formData.Company[$(item).attr('name').substring(11)] = $(item).val();
                } else {
                    formData[$(item).attr('name')] = $(item).val()
                }
            }
            else {
                isValidate = false;
            }
        })
        if (isValidate) {
            if (formData.Platform == 2) {
                var icon = $("#icon").val();
                if (!icon) {
                    App.showTips('请上传税务登记证图片!');
                    return;
                }
                formData.Company.Photo = icon;
                formData.Company.PhotoBase64 = base64Image;
            }
            if (formData.Platform == 7) {
                if (!formData.Company.InvoiceDeviceType) {
                    App.showTips('请选择开票设备!');
                    return;
                }
                if (!formData.Company.InvoiceTypeCode) {
                    App.showTips('请选择发票类型!');
                    return;
                }
                if (!formData.Company.PreferentialMark) {
                    App.showTips('请选择是否使用优惠政策!');
                    return;
                }
                if (formData.Company.InvoiceDeviceType == "1") {
                    if (!formData.Company.TaxDiskNo || formData.Company.TaxDiskNo == "") {
                        App.showTips('请填写税控盘编号!');
                        return;
                    }
                }
            }
            if (formData.Platform == 9) {
                if (!formData.TaxVersion) {
                    App.showTips('请输入税收分类编码版本号!');
                    return;
                }
            }
            if (formData.Platform == 11) {
                if (!formData.Company.InvoiceTypeCode) {
                    App.showTips('请选择发票类型!');
                    return;
                }
            }
            formData.Company.InvoicingTypes = []

            // 获取checkbox选中值
            var cks = $("input[name='TaxCompany.InvoicingTypes']").closest("div[class*='checked']");
            if (cks.length > 0) {
                cks.each((idx, item) => {
                    formData.Company.InvoicingTypes.push($(item).find("input").val())
                })
            }
            if (formData.Platform == 12) {
                if (formData.Company.InvoicingTypes.length == 0) {
                    App.showTips('请选择发票类型!');
                    return;
                }
            }

            formData.IsValidate = false;
            formData.MallID = Menu.mallID;

            console.log(formData);
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: formData,
                url: "/Config/DoTaxCompany",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            $("#baseInfoDiv").show();

                            $("#ID").val(res.id);
                            $("#IsValidate").val(1);
                            $("#SalesTaxNameLabel").text(res.nsrmc).attr("style", "color:#333");
                            $("#SalesTaxNoLabel").text(res.nsrsbh).attr("style", "color:#333");
                            $("#saveDiv").show();
                            $("#basedetailDiv").show();
                            if ($("#Platform").val() == "2") {
                                $(".ptrelsing").show()
                            }
                            $(".ptrelsover,.ptrel").hide()
                        }
                        else {
                            $("#saveDiv").hide();
                            $("#IsValidate").val(0);
                            $("#basedetailDiv").hide();
                            //$("#SalesTaxNameLabel").text("账号验证失败").attr("style", "color:red");
                            //$("#SalesTaxNoLabel").text(res.message).attr("style", "color:red");
                            $(".ptrelsing,.ptrelsover,.ptrel").hide()
                            App.showTips(res.message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
        }
        else {
            $("#saveDiv").hide();
        }
    }

    //新增、编辑
    var SaveConfig = function () {
        var pageContent = $('form');

        var formData = form.serializeObject();
        // 功能模块名称
        if (formData.IsValidate != 1) {
            App.showTips('请先验证账号!');
            return;
        }
        if (form.validate().element($("#SalesTaxShorter")) && form.validate().element($("#SalesTaxPhone")) && form.validate().element($("#MaxInvoiceAmount"))) {
            formData.IsValidate = true;
            formData.MallID = Menu.mallID;
            /**
             * 限制开票时间开始
             **/
            if (formData.IsTimeLimitedValue == "on") {
                formData.IsTimeLimited = true;
                if (formData.TimeLimitedType == "1") {
                    formData.TimeLimitedValue = $("#TimeLimitedInputValue").val();
                    if (formData.TimeLimitedValue == "" || formData.TimeLimitedValue == null) {
                        App.showTips('请输入正确的开票时间限制值');
                        return;
                    }
                } else if (formData.TimeLimitedType == "2") {
                    formData.TimeLimitedValue = $("#TimeLimitedSelectValue").val();
                }
            } else {
                formData.IsTimeLimited = false;
                FormData.TimeLimitedType = "";
                formData.TimeLimitedValue = "";
            }
            /**
             * 限制开票时间结束
             **/
            if (formData.OpenRemark == "on") {
                formData.OpenRemark = true;
                if (!formData.Remark || formData.Remark == "") {
                    App.showTips('请输入开票备注');
                    return;
                }
            } else {
                formData.OpenRemark = false;
                formData.Remark = "";
            }
            formData.Email = true;
            formData.SMS = $("#SMS").is(":checked");
            formData.WeChat = $("#WeChat").is(":checked");
            formData.Alipay = $("#Alipay").is(":checked");
            var postData = {
                formData: JSON.stringify(formData)
            };
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Config/DoConfigEdit",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "保存成功！" : res.message, 3000, function () {
                            if (res.success) {
                                location.href = "/Config/List?mallID=" + Menu.mallID + "&groupID=3";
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
                Account: {
                    required: true,
                    maxlength: 36,
                    CheckZS: true
                },
                Secret: {
                    required: true,
                    maxlength: 300,
                    CheckZS: true
                },
                SalesTaxShorter: {
                    required: true,
                    maxlength: 9
                },
                SalesTaxPhone: {
                    required: true,
                    maxlength: 18
                },
                MaxInvoiceAmount: {
                    required: true,
                    max: 20000000,
                    min: 0.01,
                    CheckF2: true
                }
            },

            messages: {

            },

            invalidHandler: function (event, validator) {
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.row').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.row').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.row').removeClass('has-error'); // set success class to the control group
            },
            errorPlacement: function (error, element) {
                var name = $(element).attr("name");
                if (name != "TimeLimitedInputValue") {
                    error.appendTo(element.parent());
                }
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        $.validator.addMethod("CheckF2", function (value, element, params) {
            var check = /(^[1-9](\d+)?(\.\d{1,2})?$)|(^0$)|(^\d\.\d{1,2}$)/;
            return this.optional(element) || (check.test(value));
        }, "请输入大于零的两位小数金额！");
        $.validator.addMethod("CheckZS", function (value, element, params) {
            return value != "";
        }, "请先填写账号与密码！");
        // 图片初始化
        convert64Image($("#photoUrl").attr("src"), function (url) {
            base64Image = url;
        });
    }


    var CheckAccount = function () {
        var account = $("#Account").val();
        var secret = $("#Secret").val();
        if (!(account && secret)) {
            App.showTips('请先填写账号与密码！');
            return;
        }
        $.ajax({
            url: "/Config/CheckAccount",
            type: "POST",
            data: { mallID: Menu.mallID, account: account, secret: secret },
            success: function (res) {
                if (res.success) {
                    $("#IsValidate").val(1);
                    $("#SalesTaxNameLabel").text(res.data.nsrmc).attr("style", "color:#333");
                    $("#SalesTaxName").val(res.data.nsrmc);
                    $("#SalesTaxNoLabel").text(res.data.nsrsbh).attr("style", "color:#333");

                    $("#SalesTaxNo").val(res.data.nsrsbh);
                    $("#saveDiv").show();
                }
                else {
                    $("#saveDiv").hide();
                    $("#IsValidate").val(0);

                    //$("#SalesTaxNameLabel").text("账号验证失败").attr("style", "color:red");
                    $("#SalesTaxName").val("");
                    //$("#SalesTaxNoLabel").text(res.message).attr("style", "color:red");
                    App.showTips(res.message);
                    $("#SalesTaxNo").val("");
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        });
    }


    var ChangeTaxControlType = function () {
        var platform = $("#taxType").val();
        if (platform == "3") {
            $("#TaxControlUrl").show();
        } else {
            $("#TaxControlUrl").hide();
        }
    };

    var ChangeInvoiceDeviceType = function () {
        taxDiskNoFun();
    };

    var taxDiskNoFun = function () {
        var platform = $("#Platform").val();
        var deviceType =$("#div" + platform).find("select[id='DeviceType']").val()
        // var deviceType = $("#DeviceType").val();
        if (deviceType == "1") {
            $("#div" + platform).find("#taxDiskNo_div").show();
            $("#div" + platform).find("#TaxDiskNo").attr("required", "required");
        } else {
            $("#div" + platform).find("#taxDiskNo_div").hide();
            $("#div" + platform).find("#TaxDiskNo").removeAttr("required");
        }
    };

    var TaxControlTypeLoad = function () {
        var platform = $("#taxTypeHidden").val();
        if (platform == "3") {
            $("#TaxControlUrl").show();
        } else {
            $("#TaxControlUrl").hide();
        };
    };

    var ChangePlatform = function () {
        var platform = $("#Platform").val();
        $("div[name='companyinfo']").hide();
        $("#div" + platform).show();
        // 隐藏
        if (parseInt($("#PlatformHidden").val()) == parseInt(platform)) {
            $("#baseInfoDiv").show();
        }
        else {
            $("#baseInfoDiv").hide();
        }
        if (platform == "10") {
            $("#lab_SMS").show();
        } else {
            $("#lab_SMS").hide();
        }
    };
    var ChangeRegion = function (targ) {
        var pid = $(targ).find("option:selected").data("id");
        $(targ).next().find("option[value!='']").hide();
        $(targ).next().find("option[data-val='" + pid + "']").show();
        $(targ).next().val("");
    }

    var handleUploadify = function () {
        App.uploadifive("photoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            console.log(arguments[2])
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 60 || ph != 60) {

                        //    return false;
                        //}
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 200, 1);
                        $("#photoUrl").attr("src", src);
                        convert64Image(src, function (url) {
                            base64Image = url;
                        });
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
    var yhzcChange = function (val) {
        if ($(".yhzc").val() == 0) {
            $(".zzstsgl").show()
            $(".zzstsglrow").show()
        } else {
            $(".zzstsgl").val("")
            $(".zzstsgl").hide()
            $(".zzstsglrow").hide()
        }
    }

    var yhzc2Change = function (target) {
        if ($(target).val() == 1)
            $(target).closest("div[class='row']").next().show()
        else 
            $(target).closest("div[class='row']").next().hide()
    }
    var fplxChange = function (target) {
        var currNode = $("#div" + $("#Platform").val());
        if ($(target).val() == "026")//普通发票
        {
            $(currNode).find("div[name='InvoiceTypeCode026']").show()
            $(currNode).find("div[name='InvoiceTypeCodeOther']").hide()
        }
        else {
            $(currNode).find("div[name='InvoiceTypeCode026']").hide()
            $(currNode).find("div[name='InvoiceTypeCodeOther']").show()
        }
    }

    var tsydlxChange = function (obj) {
        let showVal = $(obj).data("bdc");
        if ($(obj).val() == showVal) {
            $(obj).parents(".row").next(".bdcjyzlfw").show()
        } else {
            $(obj).parents(".row").next(".bdcjyzlfw").hide()
        }
    }

    return {
        init: function () {
            handleEdit();
            ChangePlatform();
            handleUploadify();
            TaxControlTypeLoad();
            taxDiskNoFun();
            $.fn.bootstrapSwitch.defaults.onText = '<i class="fa fa-check"></i>';
            $.fn.bootstrapSwitch.defaults.offText = '<i class="fa fa-times"></i>';
            $("#IsTimeLimitedValue").bootstrapSwitch({
                //切换事件
                onSwitchChange: function (event, state) {
                    if (state) {
                        $("#TimeLimited").show();
                        $("#TLHelpBlock").hide();
                    } else {
                        $("#TimeLimited").hide();
                        $("#TLHelpBlock").show();
                    }
                }
            });
            $("#OpenRemark").bootstrapSwitch({
                //切换事件
                onSwitchChange: function (event, state) {
                    if (state) {
                        $("#OpenRemarked").show();
                    } else {
                        $("#OpenRemarked").hide();
                    }
                }
            });

            $("input[name='TaxCompany.InvoicingTypes']").iCheck({
                checkboxClass: 'icheckbox_minimal',
                radioClass: 'iradio_minimal',
            });
            yhzcChange();
            for (let i of $(".tdys")) {
                tsydlxChange(i);
            }
        },
        checkAccout: CheckAccount,
        saveConfig: SaveConfig,
        changeRegion: ChangeRegion,
        changePlatform: ChangePlatform,
        saveCompany: SaveCompany,
        changeTaxControlType: ChangeTaxControlType,
        changeInvoiceDeviceType: ChangeInvoiceDeviceType,
        yhzcChange: yhzcChange,
        yhzc2Change: yhzc2Change,
        tsydlxChange: tsydlxChange,
        fplxChange: fplxChange
    };
}();