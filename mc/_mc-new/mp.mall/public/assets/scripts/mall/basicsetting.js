var BasicSetting = function () {

    var form = $('#formBasicSetting');
    var formother = $('#formOtherSetting');

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    var postBasicSetting = function () {

        if (form.validate().form() && formother.validate().form()) {

            //var pageContent = $(window.document.body);
            //App.blockUI(pageContent, false);
            var formJson = form.serializeObject();
            formJson.City = $("#Citys").find("option:selected").text().replace(/^\s+|\s+$/g, "");
            if (formJson.City == "") {
                formJson.District = "";
            }

            var desc = window.filterXSSVal(formJson.Desc);//XSS过滤
            delete formJson.Desc;

            var formOther = formother.serializeObject();

            // 口令核销校验：开启时至少勾选一种券类型
            if (formOther.IsPwdForVerify == "on") {
                if (formOther.TypeList == null || formOther.TypeList == "") {
                    App.showTips("请至少勾选一种口令核销的券类型!");
                    return;
                }
            }

            // 撤销核销校验：开启时时间不能为空，关闭时重置为默认24小时
            if (formOther.IsAllowCancelRecord == "on") {
                if ($("#AllowRevokeHours").val() == "") {
                    App.showTips("撤销核销时间不能为空!");
                    return;
                }
            } else {
                $("#AllowRevokeHours").val("24");
            }

            formOther.MallID = $("#formBasicSetting #ID").val();
            if (formOther.IsCheckPhoneForLogin == "on") {
                formOther.IsCheckPhoneForLogin = true;
            }
            else {
                formOther.IsCheckPhoneForLogin = false;
            };
            if (formOther.IsComment == "on") {
                formOther.IsComment = true;
            }
            else {
                formOther.IsComment = false;
            };
            if (formOther.IsAllowChangeMobile == "on") {
                formOther.IsAllowChangeMobile = true;
            }
            else {
                formOther.IsAllowChangeMobile = false;
            };
            if (formOther.HaveAppPassword == "on") {
                formOther.HaveAppPassword = true;
            }
            else {
                formOther.HaveAppPassword = false;
            };
            if (formOther.IsDefaultUserAgreementContent == "on") {
                formOther.IsDefaultUserAgreementContent = true;
            }
            else {
                formOther.IsDefaultUserAgreementContent = false;
            };
            if (formOther.IsUserAccountLogout == "on") {
                formOther.IsUserAccountLogout = true;
            }
            else {
                formOther.IsUserAccountLogout = false;
            };
            // 口令核销开关序列化
            if (formOther.IsPwdForVerify == "on") {
                formOther.IsPwdForVerify = true;
            }
            else {
                formOther.IsPwdForVerify = false;
            };
            // TypeList 序列化为数组
            if (formOther.TypeList != null && formOther.TypeList != "") {
                formOther.TypeList = formOther.TypeList.split(',');
            } else {
                formOther.TypeList = [];
            }
            // 允许撤销核销开关序列化
            if (formOther.IsAllowCancelRecord == "on") {
                formOther.IsAllowCancelRecord = true;
            }
            else {
                formOther.IsAllowCancelRecord = false;
            };
            var useragreementcontent = window.filterXSSVal(formOther.UserAgreementContent);//XSS过滤
            delete formOther.UserAgreementContent;
            var useragreementdiydesc = window.filterXSSVal(formOther.UserAgreementDiyDesc);//XSS过滤
            var re1 = new RegExp("<.+?>", "g");//匹配html标签的正则表达式，"g"是搜索匹配多个符合的内容
            var msg = useragreementdiydesc.replace(re1, '');
            if (formOther.UserAgreementVersion == 1 && msg.length > 50) {
                App.showTips("自定义用户协议内容最多填写50个字");
                return;
            }

            delete formOther.UserAgreementDiyDesc;


            var data = {
                formdata: JSON.stringify(formJson),
                formotherdata: JSON.stringify(formOther),
                Desc: desc,
                UserAgreementContent: useragreementcontent,
                UserAgreementDiyDesc: useragreementdiydesc
            }

            $.ajax({
                type: "POST",
                data: data,
                url: "/api/mp/Mall/BasicSettingEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (typeof res === 'object') {
                            if (res.m === 1) {
                                App.showTips("保存成功", 1000, function () {
                                    window.location.reload();
                                });
                            } else {
                                App.showTips(res.err || res.e || "保存失败", 1500, function () {
                                });
                            }
                        } else if (res.success) {
                            App.showTips("保存成功", 1000, function () {
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.err, 1500, function () {
                            });
                        }
                    }
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    //初始加载城市
    var initCitys = function () {
        if ($("#MallProvinces").val()) {
            var optionStr = "";
            var postData = {
                parentId: $("#MallProvinces").val()
            };
            //debugger;
            $.ajax({
                type: "GET",
                data: postData,
                url: "/api/mp/Service/GetRegionListByParent",
                success: function (res) {
                    if (res != null && res != "" && res.d.count > 0) {
                        optionStr = "<option value=''>请选择城市</option>";
                        var selectedValue = 0;
                        $.each(res.d.data, function (i, item) {
                            if (item.ID == Number($("#CityID").val())) {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                selectedValue = item.ID;
                            }
                            else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        });
                        $("#Citys").html(optionStr);
                        $("#Citys").val(selectedValue);
                        $("#s2id_Citys").find('.select2-chosen').text($('#Citys option:selected').text());
                        initDistricts();
                    }
                }
            });
        }
        else {
            $("#Citys").html("<option value=''>请选择城市</option>");
            $("#s2id_Citys").find('.select2-chosen').text("请选择城市");
            $("#Districts").html("<option value=''>请选择区县</option>");
            $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
        }
    };

    //区县
    var initDistricts = function () {

        if ($("#Citys").val()) {
            var optionStr = "";
            var postData = {
                parentId: $("#Citys").val()
            };
            //if ($("#District").val() != "") {
            //    $("#s2id_Districts").find('.select2-chosen').text($("#District").val());
            //}
            $.ajax({
                type: "GET",
                data: postData,
                url: "/api/mp/Service/GetRegionListByParent",
                success: function (res) {
                    if (res != null && res != "" && res.d.count > 0) {
                        optionStr = "<option value=''>请选择</option>";
                        var selectedValue = 0;
                        $.each(res.d.data, function (i, item) {
                            if (item.ID == Number($("#DistrictID").val())) {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                selectedValue = item.ID;
                            }
                            else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        });
                        $("#Districts").html(optionStr);
                        $("#Districts").val(selectedValue);
                        $("#s2id_Districts").find('.select2-chosen').text($('#Districts option:selected').text());
                    } else {
                        $("#Districts").html("<option value=''>请选择区县</option>");
                        $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
                    }
                }
            });
        } else {

            $("#Districts").html("<option value=''>请选择区县</option>");
            $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
        }
    }

    var handleUploadify = function () {
        //var folder = "mc";
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 500 || ph > 500) {
                            var tips = MpTools.getUploadPhotoTips(11, 500, 500, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Logo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("PhotoUploadify", "上传", 56, 25, "divQueueForUploadify1", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 750 || ph != 450) {
                            var tips = MpTools.getUploadPhotoTips(1, 750, 450, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        }, "divQueueForUploadify1");
    }

    var handleBasicSettingEdit = function () {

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
                },
                Province: {
                    required: true,
                },
                City: {
                    required: true,
                },
              /*  District: {
                    required: true,
                },*/
                Address: {
                    required: true,
                },
                Telphone: {
                    required: true,
                },

            },

            messages: {
                Name: {
                    required: "请输入项目名称",
                },
                Province: {
                    required: "请选择省份",
                },
                City: {
                    required: "请选择城市",
                },
               /* District: {
                    required: "请选择区县",
                },*/
                Address: {
                    required: "请输入项目地址",
                },
                longitude: {
                    required: "请设置项目地图坐标"
                },
                latitude: {
                    required: "请设置项目地图坐标"
                },
                Telphone: {
                    required: "请输入联系人手机",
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

        var error1 = $('.alert-danger', formother);
        var success1 = $('.alert-success', formother);
        formother.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                RegisterSuccessTip: {
                    required: true,
                },
                OpenSuccsessTip: {
                    required: true,
                }
            },

            messages: {
                RegisterSuccessTip: {
                    required: "请输入注册成功提示文案",
                },
                OpenSuccsessTip: {
                    required: "请输入开卡成功提示文案",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success1.hide();
                error1.show();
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
            submitHandler: function (formother) {
                success1.show();
                error1.hide();
            }
        });


        $('#btnRemoveLogo').click(function () {
            $("#imgLogo").attr("src", $("#imgLogo").attr("defaultSrc"));
            $("#Logo").val('');
        });

        $('#btnRemovePhoto').click(function () {
            $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
            $("#Photo").val('');
        });

        $('#btnPost').click(function () {
            postBasicSetting();
        });

        // 省份改变
        $("#MallProvinces").change(function () {
            $("#ProvinceID").val($(this).val());
            $("#Province").val("");
            $("#City").val("");
            $("#CityID").val(0);
            $("#District").val("");
            $("#DistrictID").val(0);

            if ($("#MallProvinces option:selected").val() != "") {
                $("#Province").val($("#MallProvinces option:selected").text());
            } else {
                $("#Province").val("");
            }

            $("#Province").valid();
            $("#City").valid();
            $("#District").valid();

            if ($("#MallProvinces").val() != "") {

                var optionStr = "";

                var postData = {
                    parentId: $("#MallProvinces").val()
                };
                $.ajax({
                    type: "GET",
                    data: postData,
                    url: "/api/mp/Service/GetRegionListByParent",
                    success: function (res) {
                        if (res != null && res != "" && res.d.count > 0) {
                            optionStr = "<option value=''>请选择城市</option>";
                            $.each(res.d.data, function (i, item) {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            });
                            $("#Citys").html(optionStr);
                            $("#Citys").val("");
                            $("#s2id_Citys").find('.select2-chosen').text("请选择城市");

                            $("#Districts").html("<option value=''>请选择区县</option>");
                            $("#Districts").val("");
                            $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
                        }
                    }
                });

            } else {
                $("#Citys").html("<option value=''>请选择城市</option>");
                $("#Citys").val("");
                $("#s2id_Citys").find('.select2-chosen').text("请选择城市");

                $("#Districts").html("<option value=''>请选择区县</option>");
                $("#Districts").val("");
                $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
            }
        });

        //城市选中变更
        $('#Citys').change(function () {
            $("#CityID").val($(this).val());
            $("#City").val("");
            $("#District").val("");
            $("#DistrictID").val(0);
            if ($("#Citys option:selected").val() != "") {
                $("#City").val($("#Citys option:selected").text());
            } else {
                $("#City").val("");
            }

            $("#City").valid();
            $("#District").valid();

            if ($('#Citys').val() != "") {

                var optionStr = "";
                $("#s2id_Districts").find('.select2-chosen').text("请选择");
                var postData = {
                    parentId: $("#Citys").val()
                };

                $.ajax({
                    type: "GET",
                    data: postData,
                    url: "/api/mp/Service/GetRegionListByParent",
                    success: function (res) {
                        console.log('res.d', res.d);
                        
                        if (res != null && res != "" && res.d.count > 0) {
                            optionStr = "<option value=''>请选择</option>";
                            $.each(res.d.data, function (i, item) {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            });
                            $("#Districts").html(optionStr);
                            $("#Districts").val("");
                            $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
                        } else {
                            $("#Districts").html("<option value=''>请选择区县</option>");
                            $("#Districts").val("");
                            $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
                        }
                    }
                });
            } else {
                $("#Districts").html("<option value=''>请选择区县</option>");
                $("#Districts").val("");
                $("#s2id_Districts").find('.select2-chosen').text("请选择区县");
            }
        });

        //区县
        $('#Districts').change(function () {
            $("#DistrictID").val($(this).val());
            if ($("#Districts option:selected").val() != "") {
                $("#District").val($("#Districts option:selected").text());
                $("#DistrictID").val($(this).val());
            } else {
                $("#District").val("");
                $("#DistrictID").val(0);
            }
            $("#District").valid();
        });

        //上传图片提示文案
        var tips = MpTools.getUploadPhotoTips(11, 500, 500, 4);
        $("#spanTips_Logo").html(tips);

        tips = MpTools.getUploadPhotoTips(1, 750, 450, 4);
        $("#spanTips_Photo").html(tips);

        $("input[type='radio'][name='UserAgreementVersion']").click(function () {
            if ($(this).val() == 0) {
                $("#divUAV1").show();
                $("#divUAV2").hide();
                $("#UserAgreementDiyDesc").val("");
            } else {
                $("#divUAV1").hide();
                $("#divUAV2").show();
            }
        });

    }

    return {
        //main function to initiate the module
        init: function () {
            initCitys();
            window.PositiveInteger = PositiveInteger;
            handleUploadify();
            handleBasicSettingEdit();
            $("#IsDefaultUserAgreementContent").change(function () {
                if ($(this).is(":checked")) {
                    $("#UserAgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
                    $("#divUserAgreementConfig").show();
                } else {
                    $("#UserAgreementContent").xheditor().setSource("");
                    $("#divUserAgreementConfig").hide();
                }
            });
            // 口令核销开关：控制券类型和口令输入区的显示/隐藏
            $("#IsPwdForVerify").change(function () {
                if ($(this).is(":checked")) {
                    $("#divpass").slideDown();
                } else {
                    $("#divpass").slideUp();
                }
            });
            // 初始化口令核销区域显示状态
            if ($("#IsPwdForVerify").is(":checked")) {
                $("#divpass").show();
            }
            // 允许撤销核销开关：控制撤销核销时间/次数输入区的显示/隐藏
            $("#IsAllowCancelRecord").change(function () {
                if ($(this).is(":checked")) {
                    $("#allowCancelRecord").show();
                } else {
                    $("#allowCancelRecord").hide();
                }
            });
            // 初始化撤销核销区域显示状态
            if ($("#IsAllowCancelRecord").is(":checked")) {
                $("#allowCancelRecord").show();
            }
        }
    };
}();