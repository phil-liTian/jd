
﻿var Edit = function () {

    var formInfo = $("#formInfo");
    var formDev = $("#formDev");
    $("input[name='PricingPattern']").eq(0).attr("checked", "checked");
   
    if (PricingPattern == 1) {
        $("#Unit").html("年");
        $("#RenewalUnit").html("年");
        $("input[name='PricingPattern'][value=1]").attr("checked",true); 
    } else if (PricingPattern == 2) {
        $("#Unit").html("次");
        $("#RenewalUnit").html("次");
        $("input[name='PricingPattern'][value=2]").attr("checked", true);  
    } else if (PricingPattern == 3) {
        document.getElementById("price").style.display = "none";
        $("input[name='PricingPattern'][value=3]").attr("checked", true);
    } else {
        if ($("#Price").val() != "" && $("#Price").val() != 0) {
            $("#QuantityUnit").val("1");
        }
        if ($("#RenewalPrice").val() != "" && $("#RenewalPrice").val() != 0) {
            $("#RenewalQuantityUnit").val("1");
        } else {
            $("#RenewalPrice").val("");
            $("#RenewalQuantityUnit").val("");
        }
        $("input[name='PricingPattern'][value=1]").attr("checked", true);
    }

    var handleBasicInfo = function () {
        var error = $(".alert-danger", formInfo);
        var success = $(".alert-success", formInfo);
        formInfo.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                    //NameVadilate: true,
                    rangelength: [1, 44]
                },
                Url: {
                    required: true,
                    //url: true
                },
                ShortDesc: {
                    required: true,
                    NameVadilate: true,
                    maxlength: 60
                },
                Rank: {
                    required: true,
                    range: [0, 99999],
                    digits: true
                },
                FreeDays: {
                    ValVadilate: true
                },
                BuyWay: {
                    required: true,
                    maxlength: 400
                },
                Price: {
                    required: true,
                    range: [0, 1000000]
                },
                PluginTypeID: {
                required: true,
                        //url: true
                },

            },

            messages: {
                Name: {
                    required: "请填写应用名称",
                    //NameVadilate: "只能输入汉字、数字、字母"
                },
                Url: {
                    required: "请填写应用URL"
                },
                ShortDesc: {
                    required: "请输入应用简介",
                    NameVadilate: "只能输入汉字、数字、字母"
                },
                Rank: {
                    required: "请填写排序权重"
                },
                FreeDays: {
                    ValVadilate: "请输入大于0小于365的正整数"
                },
                BuyWay: {
                    required: "请输入购买方式",
                },
                PluginTypeID:
                 {
                     required: "请选择分类",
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

        jQuery.validator.addMethod("NameVadilate", function (value, element) {//地址
            var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
            return regex.test(value);
        }, "只能输入汉字、数字、字母");

        jQuery.validator.addMethod("ShortDesc", function (value, element) {//地址
            var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
            return regex.test(value);
        }, "只能输入汉字、数字、字母");

        jQuery.validator.addMethod("ValVadilate", function (value, element) {//试用期校验
            return true;
            //var freeRadio = $("input[name='FreeUseDaysRadio']:checked").val();
            //if (parseInt(freeRadio) === -1) {
            //    // 不支持试用
            //    return true;
            //}
            //return value>0&& value < 365 && /^[0-9]*[1-9][0-9]*$/.test(value);
        }, "请输入大于0小于365的正整数");

        jQuery.validator.addMethod("ServiceItemVadilate", function (value, element) {
            // 正整数 1-365
            if (!/^d+$/.test(value)) {
                return false;
            }
            var price = $(element).next().next().val();
            return /^d+(.d+)?$/.test(price);
        }, "输入的数字不合法，请检查");
        
        var devError = $(".alert-danger", formDev);
        var devSsuccess = $(".alert-success", formDev);
        formDev.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                ThirdDevName: {
                    ThirdDevNameVadilate: true,
                    maxlength:44
                }
            },
            messages: {},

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
        jQuery.validator.addMethod("ThirdDevNameVadilate", function (value, element) {//开发者
            var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
            return value==""||regex.test(value);
        }, "只能输入汉字、数字、字母");


        $("i[class^='icon-arrow-']").parent('button').click(function () {
            var index = $(this).data("index");
            var option = $(this).data("option");
            if (option === 1) {
                // 下一步校验当前页面输入参数的合法性
                if (index === 2) {
                    // 试用期校验
                    var freeRadio = $("input[name='FreeUseDaysRadio']:checked").val();
                    if (parseInt(freeRadio) === 1) {
                        // 支持试用
                        var freeDays = $("#FreeDays").val();
                        if (!(freeDays > 0 && freeDays < 365 && /^[0-9]*[1-9][0-9]*$/.test(freeDays))) {
                            App.showTips("试用期请输入大于0小于365的正整数！", 2000);
                            return false;
                        }
                    }
                    if (!formInfo.validate().form()) {
                        return false;
                    }
                    if ($("#IsExperienceQRCode").is(":checked") && !$("#CUrl").val()) {
                        App.showTips("请填写应用体验URL！", 3000);
                        return false;
                    }
                    var type = $("#ExperienceType").val();
                    if (type == "1" && !$("#CUrl").val()) {
                        App.showTips("请填写应用体验URL！", 3000);
                        return false;
                    } else if (type == "2") {
                        //if (!$("#AppletsAppID").val()) {
                        //    App.showTips("请填写小程序AppID！", 3000);
                        //    return false;
                        //}
                        if (!$("#AppletsAccountID").val()) {
                            App.showTips("请填写小程序原始账号！", 3000);
                            return false;
                        }
                        if (!$("#AppletsUrl").val()) {
                            App.showTips("请填写小程序页面路径！", 3000);
                            return false;
                        }
                    }
                } else if (index === 4) {
                    // 开发者
                    var developer = $("#developerRow").closest("tbody").find("i.icon-check");
                    if (developer.length === 0) {
                        App.showTips("请选择开发者！", 3000);
                        return false;
                    }
                }
                $(".progressive").find("div[data-count='" + index + "']").addClass("active");
                $("div[data-index='" + (index-1) + "']").hide();
                $("div[data-index='" + index + "']").show();
            } else {
                $(".progressive").find("div[data-count='" + (parseInt(index)+1) + "']").removeClass("active");
                $("div[data-index='" + (index + 1) + "']").hide();
                $("div[data-index='" + index + "']").show();
            }
        });

        $("input[name='FreeUseDaysRadio']").click(function() {
            if ($(this).val() === "-1") {
                $("#FreeDays").val(0);
            }
        });

        $("#PluginTypeID").on("change", function () {
            twoPluginTypeData($(this).val());
        });


        //如果是修改
        if (OnePluginTypeIDSelect != "" &&$("#ID").val()>0)
        {
            twoPluginTypeData(OnePluginTypeIDSelect);
        }
        else {
            var html = " <option value=''>请选择</option>";
            $("#SubPluginTypeID").append(html);
        }

        $(".make-switch").bootstrapSwitch();

        $("#IsExperienceQRCode").change(function () {
            if ($(this).is(":checked")) {
                $("#isCURL").show();
            } else {
                $("#isCURL").hide();
            }
        });

        $("#ExperienceType").change(function () {
            var type = $("#ExperienceType").val();
            if (type == "0")
            {
                $("#Applets").hide();
                $("#isCURL").hide();

            } else if (type == "1")
            {
                $("#Applets").hide();
                $("#isCURL").show();

            } else if (type == "2")
            {
                $("#Applets").show();
                $("#isCURL").hide();
            }
        
        });

        //$(".txt_data").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd hh:ii:ss',
        //    pickerPosition: 'bottom-left',
        //    language: 'cn',
        //    clearBtn: true,
        //    minuteStep: 1,
        //    keyboardNavigation: true,
        //    todayHighlight: true,
        //    todayBtn:true
            
        //});
        $('#ManualVersionTime').daterangepicker({
            "timePicker": true,
            "singleDatePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            //"startDate": "2021-01-01 12:34:56",
        }
            //, function(start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
            //}
        );

        $('#ManualVersionTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#ManualVersionTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        
    }

    var twoPluginTypeData = function (id) {
        $("#SubPluginTypeID").html("");
        $.ajax({
            type: "POST",
            data: { Id: id },
            async: false,
            url: "/PlugIn/TwoPluginTypeList",
            success: function (res) {
                debugger;
                App.unblockUI(pageContent);
                if (res.code == 1) {
                    var html = " <option value=''>请选择</option>";
                    for (var i = 0; i < res.data.length; i++) {
                        html += " <option value= '" + res.data[i].ID + "' " + (res.data[i].ID == TwoPluginTypeIDSelect ? 'selected' : '') + " >" + res.data[i].Name + "</option>";
                    }

                    $("#SubPluginTypeID").append(html);
                }
                else {
                    App.showTips(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('二级分类信息获取失败');
            }
        });

    }


    var savePlugIn = function () {
        var message = "确认保存应用信息吗？";

            if (confirm(message)) {
                var data = formInfo.serializeObject();

                var pageContent = $('.portlet-body');
                // 应用类型
                data.PluginTypeName = $("#PluginTypeID option:selected").text();

                if ($("#SubPluginTypeID").val() == null || $("#SubPluginTypeID").val() == "") {
                    data.SubPluginTypeID = "";
                    data.SubPluginTypeName = "";
                }
                else {
                    data.SubPluginTypeName = $("#SubPluginTypeID option:selected").text();
                }
                if ($("#Price").val() == null || $("#Price").val() == "") {
                    data.Price = 0;
                }
                if ($("#QuantityUnit").val() == null || $("#QuantityUnit").val()  == "") {
                    data.QuantityUnit = 0;
                }
                if ($("#RenewalPrice").val() == null || $("#RenewalPrice").val()  == "") {
                    data.RenewalPrice = 0;
                }
                if ($("#RenewalQuantityUnit").val() == null || $("#RenewalQuantityUnit").val()  == "") {
                    data.RenewalQuantityUnit = 0;
                }
                if ($("#Price").val() != "" && $("#QuantityUnit").val() == "") {
                    data.QuantityUnit = 1;
                }
                if ($("#RenewalPrice").val() != "" && $("#RenewalQuantityUnit").val() == "") {
                    data.RenewalQuantityUnit = 1;
                }
                data.IsExperienceQRCode = $("#IsExperienceQRCode").is(":checked");
                data.CUrl = data.ExperienceType == "1" ? data.CUrl : "";
                //data.AppletsAppID = data.ExperienceType == "2" ? data.AppletsAppID : "";
                data.AppletsAccountID = data.ExperienceType == "2" ? data.AppletsAccountID : "";
                data.AppletsUrl = data.ExperienceType == "2" ? data.AppletsUrl : "";
                // 开发者
                var developer = $("#developerRow").closest("tbody").find("i.icon-check");
                if (developer.length===0) {
                    App.showTips("请选择开发者！", 3000);
                    return false;
                }
                //if (data.IsExperienceQRCode && !$("#CUrl").val()) {
                //    App.showTips("请填写应用体验URL！", 3000);
                //    return false;
                //}
                if (!!$("#ManualTitle").val() || !!$("#ManualVersionTime").val() || !!$("#ManualContent").val())
                {
                    if (!$("#ManualTitle").val() || !$("#ManualVersionTime").val() || !$("#ManualContent").val())
                    {
                        App.showTips("应用操作手册请填写完整", 3000);
                        return false;
                    }
                }

                var developerTds = $(developer).closest("td").siblings("td");
                data.PluginDeveloper = { ID: $(developerTds[0]).text(), Name: $(developerTds[1]).text(), Email: $(developerTds[2]).text(), RealName: $(developerTds[3]).text(), Phone: $(developerTds[4]).text() };
                data.ManualTitle = $("#ManualTitle").val();
                data.ManualVersionTime = $("#ManualVersionTime").val();
                data.ManualContent = $("#ManualContent").val();
                App.blockUI(pageContent, false);
                var postData = {
                    postData: JSON.stringify(data),
                    desc: $("#Description").val()
                };

                $.ajax({
                    url: "/PlugIn/DoSave",
                    type: "POST",
                    data: postData,
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success) {
                            App.showTips('保存成功', 1000, function () {
                                setTimeout(function () { window.location.href = "/PlugIn/List"; }, 500);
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
                    if (!(fileType == "png" || fileType == "jpg" || fileType == "jpeg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 1) {
                        window.alert("请上传小于1M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph)
                        {
                            window.alert("请上传宽高比为1:1的图片");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1));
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


    var xhEditor = function () {
        //初始化
        $('#Description').xheditor({
            tools: 'skin1',
            width: "90%",
            height: "300px",
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        $('#ManualContent').xheditor({
            tools: 'skin1',
            width: "90%",
            height: "300px",
            forcePtag: false,
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }

    function addServiceItem() {
        // 首先校验参数的合法性
        var sc = $("input[name='ServiceCount']");
        // 以选择的货币单位
        var scurc = $("input[name='ServiceUnit']");
        var su = $("select[name='ServiceUnit']");
        var sp = $("input[name='ServicePrice']");
        // 正整数 1-365
        var scVal = $(sc[0]).val();
        if (!/^[0-9]*[1-9][0-9]*$/.test(scVal)) {
            App.showTips("服务周期:时间请输入1~365之间的正整数", 3000);
            return false;
        }
        var spVal = $(sp[0]).val();
        if (spVal === "" || parseFloat(spVal) < 0) {
            App.showTips("服务周期:价格请输入0~99999之间的正数", 3000);
            return false;
        }
        var suVal = $(su[0]).val();
        // 判断该区间是否已添加
        var isExist = false;
        sc.each(function (index, item) {
            // 从第二行算起
            if (index > 1) {
                var scCur = $(sc[index]).val();
                var suCur = $(scurc[index-1]).val();
                if (scVal === scCur && $(su[0]).find("option:selected").text() === suCur) {
                    isExist = true;
                    return false;
                }
            }
        });
        if (isExist) {
            App.showTips("服务周期:时间选择重复", 3000);
            return false;
        }
        // 拼接
        var itemDiv = $("#ServiceItemDiv1");
        $(itemDiv.find("input[name='ServiceCount']")[0]).val(scVal);
        $(itemDiv.find("input[name='ServicePrice']")[0]).val(spVal);
        $(itemDiv.find("input[name='ServiceUnit']")[0]).attr("data-val", suVal).val($(su[0]).find("option:selected").text());
        itemDiv.after(itemDiv.clone(true).removeAttr("id").removeClass("display-hide"));

        // 清空以输入的值
        $(sc[0]).val("");
        $(sp[0]).val("");
        return true;
    }
  

    function removeServiceItemBtn(target) {
        $(target).closest("div.row").remove();
    }

    var pageContent = $(".page-content");
    function developSearch() {
        var searchKey = $("#ThirdDevName").val();
        App.blockUI(pageContent, false);
        var developorRow = $("#developerRow");
       
        $.ajax({
            type: "POST",
            data: { "searchKey": searchKey },
            async: false,
            url: "/PlugIn/SearchDeveloper",
            success: function (res) {
                App.unblockUI(pageContent);
                $("#developerRow ~tr").remove();
                if (res != null && res.d!==null) {
                    res.d.forEach(function (item) {
                        var devCols = developorRow.find("td");
                        $(devCols[0]).text(item.ID);
                        $(devCols[1]).text(item.Name);
                        $(devCols[2]).text(item.Email);
                        $(devCols[3]).text(item.RealName);
                        $(devCols[4]).text(item.PhoneNumber);
                        developorRow.after(developorRow.clone(true).removeAttr("id").removeClass("display-hide"));
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    function selectDeveloper(target) {
        var msg = "是否选择此开发者";
        var isSelected = true;
        if ($(target).find("i").hasClass("icon-check")) {
            msg = "是否取消该开发者";
            isSelected = false;
        }
        if (confirm(msg)) {
            if (!isSelected) {
                $(target).find("i").removeClass("icon-check").addClass("icon-check-empty");
            } else {
                $(target).closest("tbody").find("i").removeClass("icon-check").addClass("icon-check-empty");
                $(target).find("i").removeClass("icon-check-empty").addClass("icon-check");
            }
            App.showTips("操作成功",2000);
        }
    }

    return {
        init: function () {
            handleBasicInfo();
            handleUploadify();
            xhEditor();
        },
        delPhoto: delPhoto,
        addServiceItem: addServiceItem,
        removeServiceItemBtn: removeServiceItemBtn,
        developSearch: developSearch,
        selectDeveloper: selectDeveloper,
        savePlugIn: savePlugIn
    }
}();