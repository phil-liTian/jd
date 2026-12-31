var Edit = function () {
    var form = $('#formEdit');
    var isSaving = false;

    var setSavingState = function (saving) {
        isSaving = saving;
        $("#btnSave").prop("disabled", saving);
    };

    var postData = function () {
        if (isSaving) {
            return;
        }
        if (form.validate().form()) {
            var formData = form.serializeObject();
            formData.TagList = formData.TagList.split(",");

            if (formData.CommercialTypeID == 0 || formData.SubCommercialTypeID == 0) {
                App.showTips("必须选择商户业态");
                return;
            }

            if (formData.IsComment == "on") {
                formData.IsComment = true;
            } else {
                formData.IsComment = false;
            }

            var desc = formData.Desc;
            delete formData.Desc;

            // 组装大众点评配置
            var dianpingUrl = $.trim($("#AiAssistantConfig_Url").val());
            if (dianpingUrl !== "" && !/^https?:\/\/.+/.test(dianpingUrl)) {
                App.showTips("大众点评URL格式不正确，请以 http:// 或 https:// 开头");
                return;
            }
            formData.AiAssistantConfig = {
                ChannelType: 1,
                Url: dianpingUrl
            };
            delete formData.AiAssistantConfig_Url;
            delete formData.AiAssistantConfig_ChannelType;

            var rqData = {
                formInfo: JSON.stringify(formData),
                Desc: desc
            };

            setSavingState(true);
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Shop/DoEdit",
                success: function (res) {
                    if (res != null && res != "" && res.success) {
                        App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                            window.location.reload();
                        });
                    } else {
                        setSavingState(false);
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    setSavingState(false);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    };

    //查询二级业态
    var initSubCategoryType = function () {
        var optionStr = "";
        var subTypeId = 0;
        var flag = false;

        var rqData = {
            code: $("#CommercialTypeID").val(),
            mallId: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/GetSubCategoryList",
            success: function (res) {
                if (res != null && res != "") {

                    subTypeId = $("#SubCommercialTypeID_choose").val();
                    $.each(res.SubCategoryList, function (i, item) {

                        if (item.val == subTypeId) {
                            optionStr += "<option value='" + item.val + "' selected>" + item.txt + "</option>";
                        }
                        else {
                            optionStr += "<option value='" + item.val + "'>" + item.txt + "</option>";
                        }
                    });
                    $("#SubCommercialTypeID").html(optionStr);
                }
            },
            error: function (res) {
                App.showTips("获取二级业态失败，请重试!");
            }
        });
    };


    var handleUploadify = function () {
        //var folder = "mc";
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadifyLogo", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //$("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 160, 160));
                    //$("#Logo").val(App.img_folder + "/" + resJSON.filePath);

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 160 || ph != 160) {
                            window.alert("请上传160像素*160像素的图片");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 160, 1));
                        $("#Logo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("PhotoUploadify", "上传", 56, 25, "divQueueForUploadifyPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //$("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 750, 564));
                    //$("#Photo").val(App.img_folder + "/" + resJSON.filePath);

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph != 564) {
                            window.alert("请上传750像素*564像素的图片");
                            return false;
                        }
                        $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 750, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        }, "divQueueForUploadify1");
    };


    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        //表单验证
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: { required: true, maxlength: 50 },
                SecondaryName: { required: true, maxlength: 50 },
                PinYin: { required: true },
                ShopCode: {  maxlength: 50 },
                Address: { maxlength: 50 },
                SearchNum: { maxlength: 50 },
                Desc: { maxlength: 1000 },
                CommercialType: { required: true },
                SubCommercialType: { required: true },
                ShopType: { required: true },
                ShopMode: { required: true },
                OpStatus: { required: true },
                Area: { number: true },
                //Telphone: { required: true },
                Corner: { maxlength: 50 },
                PerCost: { required: true, digits: true },
                Rank: { required: true, digits: true }
            },
            messages: {
                Name: { required: "请填写商户名称", maxlength: "长度不能超过50个字符" },
                SecondaryName: { required: "请填写商户别名", maxlength: "长度不能超过50个字符" },
                PinYin: { required: "请填写商户名称拼音" },
                ShopCode: {  maxlength: "长度不能超过50个字符" },
                Address: { maxlength: "长度不能超过50个字符" },
                SearchNum: { maxlength: "长度不能超过50个字符" },
                Desc: { maxlength: "长度不能超过1000个字符" },
                CommercialType: { required: "请选择一级业态" },
                SubCommercialType: { required: "请选择二级业态" },
                ShopType: { required: "请选择商户类型" },
                ShopMode: { required: "请选择商户模式" },
                OpStatus: { required: "请选择营业状态" },
                Area:{number:"格式不正确"},
                //Telphone: { required: "请填写联系电话" },
                Corner: { maxlength: "长度不能超过50个字符" },
                PerCost: { digits: "请输入不小于0的整数", required: "请填写人均消费" },
                Rank: { digits: "请输入不小于0的整数", required: "请填写显示权重" }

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

        //控件效果初始化


        //控件事件绑定

        $("#BlockID").change(function () {
            var blockID = $(this).find("option:selected");
            if (blockID.val() == "0") {
                $("#BlockName").val("");
            } else {
                $("#BlockName").val(blockID.text());
            }
        });

        $('#CommercialTypeID').change(function () {
            initSubCategoryType();
            $("#CommercialTypeName").val($(this).find("option:selected").text());
        });

        $('#SubCommercialTypeID').change(function () {
            $("#SubCommercialTypeID_choose").val($(this).val());
            $("#SubCommercialTypeName").val($(this).find("option:selected").text());
        });

        $("#btnGetPinYin").click(function () {
            App.getPinYin($("#Name").val(), "PinYin");
        });

        //保存
        $('#btnSave').click(function () {

            postData();

        });

        $("#TagList").select2({
            tags: ["休闲小憩", "随便吃吃", "情侣约会", "朋友聚会", "家庭聚会", "商务宴请"],
            maximumInputLength: 10,
        });

        $('#ConerColor').colorpicker({
            format: 'hex'
        });

        //$(".make-switch").bootstrapSwitch();

    };

    return {
        init: function () {
            handleEdit();
            handleUploadify();
            initSubCategoryType();
        }

    };
}();