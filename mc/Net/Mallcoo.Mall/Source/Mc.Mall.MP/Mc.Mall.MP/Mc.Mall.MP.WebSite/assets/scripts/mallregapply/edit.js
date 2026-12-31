var ApplyEdit = function () {

    var form = $('#formInfo');

    //保存
    var saveInfo = function () {
        if (form.validate().form()) {
            var pageContent = $('form');
            App.blockUI(pageContent, false);

            var formJson = form.serializeObject();
            formJson.Location = getLocation();

            //

            $.ajax({
                type: "POST",
                data: "data=" + encodeURIComponent(JSON.stringify(formJson)),
                url: "/MallRegApply/SaveApplyInfo",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            //保存卡券信息
                            PostAdvancedConfig(res.mid);
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    JumpUrl("/MallRegApply/List");
                                });
                            })
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    }

    var handleBasicInfo = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                MallName: {
                    required: true,
                },
                MallCity: {
                    required: true,
                },
                MallProvince: {
                    required: true,
                },
                MallDistrict: {
                    required: true,
                },
                MallAddress: {
                    required: true,
                },
                longitude: {
                    required: true
                },
                latitude: {
                    required: true
                },
                MallTelphone: {
                    required: true,
                    //phone:true
                },
                //MallCMSUser: {
                //    required: true,
                //},
                //MallCMSTelphone: {
                //    required: true,
                //    mobile: true
                //},
                CompanyTelphone: {
                    mymobile: true
                },
                CompanyEmail:{
                    email:true
                },
                CompanyQQ: {
                    qq:true
                }
            },

            messages: {
                MallName: {
                    required: "请填写商场名称"
                },
                MallProvince: {
                    required: "请选择商场省市",
                },
                MallCity: {
                    required: "请选择商场城市",
                },
                MallDistrict: {
                    required: "请选择商场区县",
                },
                MallAddress: {
                    required: "请填写商场地址",
                },
                longitude: {
                    required: "请设置商场地图坐标"
                },
                latitude: {
                    required: "请设置商场地图坐标"
                },
                MallTelphone: {
                    required: "请输入商场客服电话",
                    //phone: "请输入格式正确的固话号码，如0712-3614072"
                },
                //MallCMSUser: {
                //    required: "请输入商场管理员帐号",
                //},
                //MallCMSTelphone: {
                //    required: "请输入商场管理员手机",
                //},
                CompanyTelphone: {
                    mymobile: "请输入格式正确的手机号码"
                },
                CompanyEmail: {
                    email: "请输入格式正确的邮箱"
                },
                CompanyQQ: {
                    qq: "请输入格式正确的QQ号码"
                }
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

        $('#btnRemoveLogo').click(function () {
            $("#imgLogo").attr("src", $("#imgLogo").attr("defaultSrc"));
            $("#Logo").val('');
        });

        $('#btnSave').click(function () {
            saveInfo();
        });

        //设置地图坐标
        $("#btnSetMap").click(function () {
            setMap();
        });

        //商场省份 商场省份变更时 城市是没办法选中的
        $("#MallProvinces").change(function () {            
            $("#MallProvinceID").val($(this).val());
            $("#MallCityID").val(0);
            $("#MallDistrictID").val(0);
            $("#MallProvince").val("");
            $("#MallCity").val("");
            $("#MallDistrict").val("");
            if ($("#MallProvinces option:selected").val() != "") {
                $("#MallProvince").val($("#MallProvinces option:selected").text());
            } else {
                $("#MallProvince").val("");
            }
            $("#MallProvince").valid();
            $("#MallCity").valid();
            $("#MallDistrict").valid();

            if ($("#MallProvinces").val() != "") {

                var optionStr = "";
                $("#s2id_MallCitys").find('.select2-chosen').text("请选择城市");
                var postData = {
                    parentId: $("#MallProvinces").val()
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/Service/GetRegionListByParent",
                    success: function (res) {
                        if (res != null && res != "" && res.count > 0) {
                            optionStr = "<option value=''>请选择城市</option>";
                            $.each(res.data, function (i, item) {
                               
                                //if (item.ID == Number($("#MallCityID").val())) {
                                //    optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                //    $("#MallCity").val(item.Name);
                                //}
                                //else {
                                //    optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                                //}
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            });

                            $("#MallCitys").html(optionStr);
                            $("#MallCitys").val("");
                            $("#MallCity").val("");
                            $("#s2id_MallCitys").find('.select2-chosen').text("请选择城市");

                            $("#MallDistricts").html("<option value=''>请选择区县</option>");
                            $("#MallDistricts").val("");
                            $("#s2id_MallDistricts").find('.select2-chosen').text("请选择区县");
                        }
                    }
                });
            } else {

                $("#MallCitys").html("<option value=''>请选择城市</option>");
                $("#MallCitys").val("");
                $("#s2id_MallCitys").find('.select2-chosen').text("请选择城市");

                $("#MallDistricts").html("<option value=''>请选择区县</option>");
                $("#MallDistricts").val("");
                $("#s2id_MallDistricts").find('.select2-chosen').text("请选择区县");
            }
        });

        //商场城市
        $('#MallCitys').change(function () {
            $("#MallCityID").val($(this).val());
            $("#MallDistrictID").val(0);
            $("#MallDistrict").val("");
            if ($("#MallCitys option:selected").val() != "") {
                $("#MallCity").val($("#MallCitys option:selected").text());
            } else {
                $("#MallCity").val("");
            }

            $("#MallCity").valid();
            $("#MallDistrict").valid();

            if ($("#MallCitys").val() != "") {    

                var optionStr = "";

                $("#s2id_MallDistricts").find('.select2-chosen').text("请选择区县");

                var postData = {
                    parentId: $("#MallCitys").val()
                };

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/Service/GetRegionListByParent",
                    success: function (res) {
                        if (res != null && res != "" && res.count > 0) {
                            optionStr = "<option value=''>请选择区县</option>";
                            //var selectedValue = 0;
                            $.each(res.data, function (i, item) {
                                //if (item.ID == Number($("#MallDistrictID").val())) {
                                //    optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                //    selectedValue = item.ID
                                //}
                                //else {
                                //    optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                                //}
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            });
                            $("#MallDistricts").html(optionStr);
                            $("#MallDistricts").val("");
                            $("#s2id_MallDistricts").find('.select2-chosen').text("请选择区县");
                        }
                    }
                });
                $("#MallDistricts").val("");
                $("#MallDistrict").val("");
            } else {
                $("#MallDistricts").html("<option value=''>请选择区县</option>");
                $("#MallDistricts").val("");
                $("#s2id_MallDistricts").find('.select2-chosen').text("请选择区县");
            }
        });

        //商场区县
        $('#MallDistricts').change(function () {
            $("#MallDistrictID").val($(this).val());

            if ($("#MallDistricts option:selected").val() != "") {
                $("#MallDistrict").val($("#MallDistricts option:selected").text());
            } else {
                $("#MallDistrict").val("");
            }

            $("#MallDistrict").valid();

        });

        //公司省份变更
        $("#CompanyProvinces").change(function () {
            $("#CompanyProvinceID").val($(this).val());
            $("#CompanyCityID").val(0);
            $("#CompanyDistrictID").val(0);

            if ($("#CompanyProvinces option:selected").val() != "") {
                $("#CompanyProvince").val($("#CompanyProvinces option:selected").text());
            } else {
                $("#CompanyProvince").val("");
            }

            if ($("#CompanyProvinces").val() != "") {             

                var optionStr = "";
                $("#s2id_CompanyCitys").find('.select2-chosen').text("请选择城市");
                var postData = {
                    parentId: $("#CompanyProvinces").val()
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/Service/GetRegionListByParent",
                    success: function (res) {
                        if (res != null && res != "" && res.count > 0) {
                            optionStr = "<option value=''>请选择城市</option>";
                            $.each(res.data, function (i, item) {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            });

                            $("#CompanyCitys").html(optionStr);
                            $("#CompanyCitys").val("");
                            $("#s2id_CompanyCitys").find('.select2-chosen').text("请选择城市");

                            $("#CompanyDistricts").html("<option value=''>请选择区县</option>");
                            $("#CompanyDistricts").val("");
                            $("#s2id_CompanyDistricts").find('.select2-chosen').text("请选择区县");
                        }
                    }
                });
            } else {
                $("#CompanyCitys").html("<option value=''>请选择城市</option>");
                $("#CompanyCitys").val("");
                $("#s2id_CompanyCitys").find('.select2-chosen').text("请选择城市");

                $("#CompanyDistricts").html("<option value=''>请选择区县</option>");
                $("#CompanyDistricts").val("");
                $("#s2id_CompanyDistricts").find('.select2-chosen').text("请选择区县");
            }

        });

        //公司城市
        $('#CompanyCitys').change(function () {
            $("#CompanyCityID").val($(this).val());
            $("#CompanyDistrictID").val(0);

            if ($("#CompanyCitys option:selected").val() != "") {
                $("#CompanyCity").val($("#CompanyCitys option:selected").text());
            } else {
                $("#CompanyCity").val("");
            }

            if ($('#CompanyCitys').val() != "") {
                $("#CompanyCity").valid();

                var optionStr = "";
                
                $("#s2id_CompanyDistricts").find('.select2-chosen').text("请选择区县");
                var postData = {
                    parentId: $("#CompanyCitys").val()
                };

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/Service/GetRegionListByParent",
                    success: function (res) {
                        if (res != null && res != "" && res.count > 0) {
                            optionStr = "<option value=''>请选择区县</option>";
                            $.each(res.data, function (i, item) {
                                //if (item.Name == districtName) {
                                //    optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                //    $("#CompanyDistrict").val(item.Name);

                                //}
                                //else {
                                //    optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                                //}
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            });
                            $("#CompanyDistricts").html(optionStr);
                            $("#CompanyDistricts").val("");
                            $("#s2id_CompanyDistricts").find('.select2-chosen').text("请选择区县");
                        } else {
                            $("#CompanyDistricts").html("<option value=''>请选择区县</option>");
                            $("#CompanyDistricts").val("");
                            $("#s2id_CompanyDistricts").find('.select2-chosen').text("请选择区县");
                        }
                    }
                });
            } else {
                $("#CompanyDistricts").html("<option value=''>请选择区县</option>");
                $("#CompanyDistricts").val("");
                $("#s2id_CompanyDistricts").find('.select2-chosen').text("请选择区县");
            }
        });

        //公司区县
        $('#CompanyDistricts').change(function () {
            if ($('#CompanyDistricts').val() != "") {
                $("#CompanyDistrictID").val($(this).val());
            } else {
                $("#CompanyDistrictID").val(0);
            }
            if ($("#CompanyDistricts option:selected").val() != "") {
                $("#CompanyDistrict").val($("#CompanyDistricts option:selected").text());
            } else {
                $("#CompanyDistrict").val("");
            }
        });


        $.validator.addMethod('mymobile', function (value, element) {
            var length = value.length;
            //var reg = /^(?:13\d|15[789])-?\d{5}(\d{3}|\*{3})$/;
            var reg = /^(((13[0-9]{1})|(15[0-9]{1})|(18[0-9]{1}))+\d{8})$/;
            return this.optional(element) || (length == 11 && reg.test(value));
        }, '请输入格式正确的手机号码');

        $.validator.addMethod('phone', function (value, element) {
            var length = value.length;
            var reg = /^0\d{2,3}-\d{7,8}(-\d{1,6})?$/;
            return this.optional(element) || (reg.test(value));
        }, '请输入格式正确的固话号码');

        $.validator.addMethod('email', function (value, element) {
            var length = value.length;
            var reg = /^([a-zA-Z0-9]+[_|\_|\.]?)*[a-zA-Z0-9]+@([a-zA-Z0-9]+[_|\_|\.]?)*[a-zA-Z0-9]+\.[a-zA-Z]{2,3}$/;
            return this.optional(element) || (reg.test(value));
        }, '请输入格式正确的邮箱');

        $.validator.addMethod('qq', function (value, element) {
            var length = value.length;
            var reg = /^[1-9]\d{4,9}$/;
            return this.optional(element) || (reg.test(value));
        }, '请输入格式正确的QQ号码');


        //上传图片提示文案
        var tips = MpTools.getUploadPhotoTips(11, 500, 500, 4);
        $("#spanTips_Logo").html(tips);
    }

    var LoadAdvancedConfig = function () {
        var rqData = {
            mid: $("#MallID").val()
        };
        var pageContent = $('#advancedconfig');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/Mall/AdvancedConfig",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#advancedconfig").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("页面加载失败!");
            }
        });
    }

    //弹框设定地图坐标
    var setMap = function () {
        var divControl = {}, divMapData = {};

        divControl["divLng"] = 'Longitude';
        divControl["divLat"] = 'Latitude';

        divControl["divZoom"] = 'MapZoom';
        divControl["divName"] = 'divMallSetMap';

        divMapData["defaultCityName"] = $("#MallCity").val();
        divMapData["defZoomLevel"] = $("#MapZoom").val();
        divMapData["defMarkPointLng"] = $("#Longitude").val();
        divMapData["defMarkPointLat"] = $("#Latitude").val();

        divMapData["defRectLng1"] = "";
        divMapData["defRectLat1"] = "";
        divMapData["defRectLng2"] = "";
        divMapData["defRectLat2"] = "";

        //地址
        divMapData["address"] = $("#MallAddress").val();
        divMapData["isPassValue"] = "nopass";

        // 画框配置,矩形,点标记
        divMapData['mode'] = [BMAP_DRAWING_RECTANGLE, BMAP_DRAWING_MARKER];

        setTimeout(function () {
            addMap(divControl, divMapData);
        }, 200);

        //show
        $('#divSetMap').modal('show');

        $("#btnConfirm").click(function () {
            setDivLng();

            $("#Longitude").valid();
            $("#Latitude").valid();
        });
    }

    //获取坐标信息
    var getLocation = function () {
        var Location = {};
        Location.longitude = $("#Longitude").val();
        Location.latitude = $("#Latitude").val();

        return Location;
    }

    //初始化城市
    var initMallCitys = function () {
        if ($("#MallProvinces").val() != "") {
            var postData = {
                parentId: $("#MallProvinces").val()
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Service/GetRegionListByParent",
                success: function (res) {
                    if (res != null && res != "" && res.count>0) {
                        optionStr = "<option value=''>请选择城市</option>";
                        var selectedValue = 0;
                        $.each(res.data, function (i, item) {
                            if (item.ID == Number($("#MallCityID").val())) {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                $("#MallCity").val(item.Name);
                                selectedValue = item.ID;
                            }
                            else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        });
                        $("#MallCitys").html(optionStr);
                        $("#MallCitys").val(selectedValue);
                        $("#s2id_MallCitys").find('.select2-chosen').text($('#MallCitys option:selected').text());
                        initMallDistricts();
                    }
                }
            });
        }
    };

    //商场区县
    var initMallDistricts = function () {

        var optionStr = "";

        var postData = {
            parentId: $("#MallCitys").val()
        };

        //if ($("#MallDistrict").val() != "") {
        //    $("#s2id_MallDistricts").find('.select2-chosen').text($("#MallDistrict").val());
        //}

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Service/GetRegionListByParent",
            success: function (res) {
                if (res != null && res != "" && res.count > 0) {
                    //debugger;
                    optionStr = "";// "<option value=''>请选择区县</option>";
                    var selectedValue = 0;
                    $.each(res.data, function (i, item) {
                        if (item.ID == Number($("#MallDistrictID").val())) {
                            optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            $("#MallDistrict").val(item.Name);
                            selectedValue = item.ID;
                        }
                        else {
                            optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        }
                    });
                    $("#MallDistricts").html(optionStr);
                    $("#MallDistricts").val(selectedValue);

                    $("#s2id_MallDistricts").find('.select2-chosen').text($('#MallDistricts option:selected').text());

                }
            }
        });
    }

    //公司城市
    var initCompanyCitys = function () {
        if ($("#CompanyProvinces").val() != "") {
            var postData = {
                parentId: $("#CompanyProvinces").val()
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Service/GetRegionListByParent",
                success: function (res) {
                    if (res != null && res != "" && res.count > 0) {
                        optionStr = "<option value=''>请选择城市</option>";
                        var selectedValue = 0;
                        $.each(res.data, function (i, item) {
                            if (item.ID == Number($("#CompanyCityID").val())) {
                                optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                                $("#CompanyCity").val(item.Name);
                                selectedValue = item.ID;
                            }
                            else {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            }
                        });
                        $("#CompanyCitys").html(optionStr);
                        $("#CompanyCitys").val(selectedValue);
                        $("#s2id_CompanyCitys").find('.select2-chosen').text($('#CompanyCitys option:selected').text());
                        initCompanyDistricts();
                    }
                }
            });
        }
    };
    //公司区县
    var initCompanyDistricts = function () {

        var optionStr = "";
       

        var postData = {
            parentId: $("#CompanyCitys").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Service/GetRegionListByParent",
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择区县</option>";
                    var selectedValue = 0;
                    $.each(res.data, function (i, item) {
                        if (item.ID == Number($("#CompanyDistrictID").val())) {
                            optionStr += "<option value='" + item.ID + "' selected>" + item.Name + "</option>";
                            selectedValue = item.ID;
                        }
                        else {
                            optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        }
                        $("#CompanyDistricts").html(optionStr);
                        $("#CompanyDistricts").val(selectedValue);
                        $("#s2id_CompanyDistricts").find('.select2-chosen').text($('#CompanyDistricts option:selected').text());
                    });
                }
            }
        });
    }

    var handleUploadify = function () {
        //var folder = "mc";
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //$("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    //$("#Logo").val(App.img_folder + "/" + resJSON.filePath);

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
                    $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#Photo").val(App.img_folder + "/" + resJSON.filePath);
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        }, "divQueueForUploadify1");
    }

    return {
        //main function to initiate the module
        init: function () {
            LoadAdvancedConfig();
            handleBasicInfo();
            initMallCitys();
            //initCompanyDistricts();
            initCompanyCitys();
            handleUploadify();
        }
    };

}();