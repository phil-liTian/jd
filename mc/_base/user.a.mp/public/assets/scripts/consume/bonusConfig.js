
var shopModuleListObj = {
    NotPosTicketBonusShopList: [],
    StrongSerialNumberShopIDList: [],
    UsersJudgedRepeatShopList: []
};

var BonusConfig = function () {

    var formConfig = $("#FormBonusConfig");
    var formValidDateConfig = $("#FormBonusValidDateConfig");
    var formPosTicketConfig = $("#FormPosTicketBonusConfig");
    var indexNum = 100;

    var vm = {
        Load: function () {
            
            $('#BonusGuide').xheditor({
                tools: 'skin1',
                loadCSS:  Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/xheditorResetSet.css",
                upImgUrl: "!" + Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
            });
            $("#btn_BonusGuide").find("button").bind("click", function () {
                vm.UpdateMsg(this);
            })

            /// Tab 显示 Start
            var showTabType = App.getQueryStringByName('ShowTabType');
            $("li[name='liTab']").removeClass("active");
            $("div[name='divContent']").hide();

            if (showTabType == "2") {
                $("li[name='liTab']").eq(1).addClass("active");
                $("#divContent2").show();
            } else if (showTabType == "3") {
                $("li[name='liTab']").eq(2).addClass("active");
                $("#divContent3").show();
            } else {
                $("li[name='liTab']").eq(0).addClass("active");
                $("#divContent1").show();
            }

            $("#ManyPhotoMinNumber").change(function () {
                if ($(this).valid()) {
                    $("#ManyPhotoMaxNumber").valid();
                }
            })

            $("#ManyPhotoMaxNumber").change(function () {
                if ($(this).valid()) {
                    $("#ManyPhotoMinNumber").valid();
                }
            })

            /// Tab 显示 End

            //选择商户数据
            $("#seller_Choose").click(function () {
                curHandleKey = "NotPosTicketBonusShopList";
                curHandleShopCountKey = "spNotPosTicketBonusShopListCount";
                vm.InitSelShopList();
            });
            //选择商户数据
            $("#seller_Choose_v").click(function () {
                curHandleKey = "StrongSerialNumberShopIDList";
                curHandleShopCountKey = "spStrongSerialNumberShopIDCount";
                vm.InitSelShopList();
            });
            //选择多用户模式商户数据
            $("#seller_UsersChoose_v").click(function () {
                curHandleKey = "UsersJudgedRepeatShopList";
                curHandleShopCountKey = "spUsersJudgedRepeatShopCount";
                vm.InitSelShopList();
            });
            ////导入商户 按钮点击事件
            //$(document).delegate("#btn_ImportShop", "click", function () {
            //    $("#div_ImportShop").modal('show');
            //});

            $("#btnSave").bind("click", vm.SubmitFrom);
            $("#btnValidDateSave").bind("click", vm.SubmitValidDateFrom);
            $("#btnPosTicketSave").bind("click", vm.SubmitPosTicketFrom);
            vm.loadValidate();
            $("#chkYes").bind("click", vm.IsUserDataChk);
            $("#chkNo").bind("click", vm.IsUserDataChk);
            $("#IsBonusGuideOpencard").change(function () {
                if ($("#IsBonusGuideOpencard").is(':checked')) {
                    $('#BonusGuideOpencardDay').rules("add", { required: true, messages: { required: "请输入天数" } });
                } else {
                    $('#BonusGuideOpencardDay').rules("remove");
                }
            })
            $("#CsTicketBonusAboveAmount").inputmask("decimal", { digits: 2, allowMinus: false });
            validCsTicketBonusAboveAmount($("#IsCsTicketBonusAboveAmountUploadImage").is(':checked'));
            $("#IsCsTicketBonusAboveAmountUploadImage").change(function () {
                validCsTicketBonusAboveAmount($(this).is(':checked'));
            })

            $("a[name='doEditData']").click(function () {
                $(this).hide();
                $(this).parent().find("a[name='doSaveData']").show();
                var td1 = $(this).closest("tr").find("td:eq(1)");
                var td2 = $(this).closest("tr").find("td:eq(2)");
                var td3 = $(this).closest("tr").find("td:eq(3)");
                var newRowID = indexNum = indexNum + 1;
                var showName_newRowID = "ShowName_" + newRowID;
                td1.html("<div class='form-group col-md-10'><input type='text' name='" + showName_newRowID + "' value=" + td1.text() + "  class='form-control'></div>");
                td2.html("<select class='form-control input-small input-inline' autocomplete='off'><option value='1' " + (td2.text() == "是" ? "selected =selected" : "") + ">是</option><option value='0'" + (td2.text() == "否" ? "selected =selected " : "") + " >否</option></select>");
                td3.html("<select class='form-control input-small input-inline' autocomplete='off'><option value='1' " + (td3.text() == "是" ? "selected =selected" : "") + ">是</option><option value='0'" + (td3.text() == "否" ? "selected =selected " : "") + " >否</option></select>");

                validShowName($(td1).find("[name='" + showName_newRowID + "']"));
                $(this).closest("tr").find("td:eq(1) input").blur();
            })

            $("a[name='doSaveData']").click(function () {
                if (!$(this).closest("tr").find("td:eq(1) input").valid()) {
                    return;
                }
                $(this).hide();
                $(this).parent().find("a[name='doEditData']").show();
                var td1 = $(this).closest("tr").find("td:eq(1)");
                var td2 = $(this).closest("tr").find("td:eq(2)");
                var td3 = $(this).closest("tr").find("td:eq(3)");
                td1.html($(td1).find("input").val());
                td2.html($(td2).find("select option:selected").text());
                td3.html($(td3).find("select option:selected").text());
            })
        },
        loadValidate: function () {
            var error = $('.alert-danger', formConfig);
            var success = $('.alert-success', formConfig);
            $("#FormBonusConfig").validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input

                ignore: "",
                rules: {
                    BonusGuide: {
                        required: true,
                        BonusGuide_v: true
                    },
                    ConsumeDesc: {
                        //required: true,
                        rangelength: [0, 16],
                    },
                    GuideCopy: {
                        rangelength: [0, 14],
                    },
                    BonusGuideOpencardDay: {
                        digits: true,
                        min: 1
                    },
                    ConsumeCenterDesc: {
                        maxlength: 50
                    },
                    CsTicketBonusAboveAmount: {
                        required: true,
                        //number: true,
                        isFloatAndZero: true,
                        maxlength: 11,
                        max: 99999999
                    }
                },

                messages: {
                    ConsumeDesc: {
                        //required: "请输入自助积分页提示文案!",
                        rangelength: "最多可输入16个字符"
                    },

                    GuideCopy: {
                        rangelength: "最多可输入14个字符"
                    },
                    BonusGuideOpencardDay: {
                        digits: "请输入大于0的整数",
                        min: "请输入大于0的整数",
                    },
                    ConsumeCenterDesc: {
                        maxlength: "最多可输入50个字"
                    },
                    PosTicketBonusBottomDesc: {
                        maxlength: "最多可输入50个字"
                    },
                    CsTicketBonusAboveAmount: {
                        required: "请输入金额",
                        isFloatAndZero: "请输入大于等于0的值",
                        maxlength: "最多输入11位",
                        max: "最大输入99999999"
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

            var error2 = $('.alert-danger', formValidDateConfig);
            var success2 = $('.alert-success', formValidDateConfig);
            $("#FormBonusValidDateConfig").validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input

                ignore: ":hidden",
                rules: {
                    ConsumeDay: {
                        required: true,
                        digits: true,
                        IsInt30: true,
                    },
                    ConsumeDayAfter: {
                        required: false,
                        digits: true,
                        IsZeroInt2: true,
                    }
                },

                messages: {
                    ConsumeDay: {
                        required: "请输入消费天数!",
                        digits: "请输入整数",
                    },
                    ConsumeDayAfter: {
                        required: "请输入天数!",
                        digits: "请输入整数",
                    }
                },

                invalidHandler: function (event, validator) { //display error alert on form submit
                    success2.hide();
                    error2.show();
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
                    success2.show();
                    error2.hide();
                }

            });

            var error3 = $('.alert-danger', formPosTicketConfig);
            var success3 = $('.alert-success', formPosTicketConfig);
            $("#FormPosTicketBonusConfig").validate({
                errorElement: 'span', //default input error message container
                errorClass: 'help-block', // default input error message class
                focusInvalid: true, // do not focus the last invalid input

                ignore: "",
                rules: {
                    PosTicketBonusBottomDesc: {
                        maxlength: 50
                    },
                    ManyPhotoMinNumber: {
                        compareMin: true
                    },
                    ManyPhotoMaxNumber: {
                        compareMax: true
                    }

                },

                messages: {
                    PosTicketBonusBottomDesc: {
                        maxlength: "最多可输入50个字"
                    },
                    ManyPhotoMinNumber: {

                    },
                    ManyPhotoMaxNumber: {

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
        },
        UpdateMsg: function (btn) {
            var id = $(btn).attr("id");
            var txtId = id + "_code";
            if (id == "btn4") {
                // 撤销修改 - 使用MpService API
                MpService.Consume.getBonusConfigModel({
                    ID: $("#ID").val(),
                    mallID: $("#mallID").val()
                }).then(function (res) {
                    if (res.Code == 1) {
                        $("#BonusGuide").val(res.Data);
                    }
                    else {
                        $("#BonusGuide").val("");
                    }
                }).catch(function (err) {
                    $("#BonusGuide").val("");
                });
            }
            else {
                $("#BonusGuide").val($("#" + txtId).html());
            }

        },
        ///基础设置
        SubmitFrom: function () {

            //if ($("#BonusGuide").val().replace(/<[^<>]+?>/g, '').replace(/(\s|&nbsp;)+/g, '') == "") {
            //   // $("#BonusGuide").css({ "border": "1px solid red" });
            //    $("#BonusGuide_v").text("请填写自助积分指南");
            //    return false;
            //}

            if ($("#IsBonusGuideOpencard").is(':checked')) {
                $('#BonusGuideOpencardDay').rules("add", { required: true, messages: { required: "请输入天数" } });
            } else {
                $('#BonusGuideOpencardDay').rules("remove");
            }
            if ($("#FormBonusConfig").validate().form()) {
                if (!$("#IsScanBonus").is(':checked') && !$("#IsPhotoBonus").is(':checked')) {
                    alert("至少选择一种积分配置方式");
                    return false;
                }

                if ($("#ConsumeCenterDescURL").val() != "") {
                    if (!Tools.isURL($("#ConsumeCenterDescURL").val())) {
                        App.showTips("无效的超链接地址");
                        return false;
                    }
                }

                var BonusConfigModel = {
                    Type: 1,
                    IsScanBonus: $("#IsScanBonus").is(':checked'),
                    IsPhotoBonus: $("#IsPhotoBonus").is(':checked'),
                    BonusGuide: window.filterXSSVal($("#BonusGuide").val()),//XSS过滤$("#BonusGuide").val(),
                    //ConsumeDay: $("#ConsumeDay").val(),
                    ConsumeDesc: $("#ConsumeDesc").val(),
                    ConsumeCenterDesc: $("#ConsumeCenterDesc").val(),
                    ConsumeCenterDescURL: $("#ConsumeCenterDescURL").val(),
                    MallID: $("#mallID").val(),
                    ID: $("#ID").val(),
                    GuideCopy: $("#GuideCopy").val(),
                    //IsUserInfo: $("#chkYes").parent().attr("class") == "checked" ? true : false,
                    IsBonusGuideOpencard: $("#IsBonusGuideOpencard").is(':checked'),
                    BonusGuideOpencardDay: $("#BonusGuideOpencardDay").val(),
                    //IsOpenGetUserBonusHistory: $("#IsOpenGetUserBonusHistory").is(':checked'),
                    //IsCsTicketBonusAboveAmountUploadImage: $("#IsCsTicketBonusAboveAmountUploadImage").is(':checked'),
                    //CsTicketBonusAboveAmount: $("#CsTicketBonusAboveAmount").val(),
                    //PosTicketBonusDataList: bonusData,
                    //IsManyPhoto: $("#IsManyPhoto").is(":checked"),
                    //PhotoNumber: $("#PhotoNumber").val(),
                    //PosTicketBonusBottomDesc: $("#PosTicketBonusBottomDesc").val()
                };

                var pageContent = $('form');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: BonusConfigModel,
                    url: "/api/user/Consume/BonusConfig",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code === 1) {
                            App.showTips(res.Message || '保存成功', 1500, function () {
                                window.location.href = "/a/user/Consume/BonusConfig?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID') + "&ShowTabType=1";
                            });
                        } else {
                            App.showTips(res.Message || res.msg || '保存失败');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('保存失败，请重试!');
                    }
                });
            }


        },
        //积分有效期设置
        SubmitValidDateFrom: function () {

            if ($("#FormBonusValidDateConfig").validate().form()) {
                var BonusConfigModel = {
                    Type: 2,
                    ConsumeDay: $("#ConsumeDay").val(),
                    ConsumeDayAfter: $("#ConsumeDayAfter").val(),
                    MallID: $("#mallID").val(),
                    ID: $("#ID").val(),
                    StrongSerialNumberShopList : shopModuleListObj.StrongSerialNumberShopIDList,
                    UsersJudgedRepeatShopList : shopModuleListObj.UsersJudgedRepeatShopList
                };

                var pageContent = $('form');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: BonusConfigModel,
                    url: "/api/user/Consume/BonusConfig",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code === 1) {
                            App.showTips(res.Message || '保存成功', 1500, function () {
                                window.location.href = "/a/user/Consume/BonusConfig?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID') + "&ShowTabType=2";
                            });
                        } else {
                            App.showTips(res.Message || res.msg || '保存失败');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('保存失败，请重试!');
                    }
                });
            }


        },
        //拍照积分设置
        SubmitPosTicketFrom: function () {
            if ($("#FormPosTicketBonusConfig").validate().form()) {
                var bonusData = [];
                $.each($('#divDataList table tbody tr[name="yesdata"]'), function (i, value) {
                    if ($(value).attr("name") != "nodata") {
                        var td1 = $(value).find("td:eq(1)");
                        var td2 = $(value).find("td:eq(2)");
                        var td3 = $(value).find("td:eq(3)");
                        var showName = "";
                        var isRequired = false;
                        var isShow = false;
                        if (td1.find("input").val() == undefined && td1.text() != undefined && td1.text() != "") {
                            showName = td1.text();
                        } else {
                            showName = td1.find("input").val();
                        }

                        if (td2.find("select").val() == undefined && td2.text() != undefined && td2.text() != "") {
                            isRequired = td2.text() == "是" ? true : false;
                        } else {
                            isRequired = td2.find("select").val() == "1" ? true : false;
                        }
                        if (td3.find("select").val() == undefined && td3.text() != undefined && td3.text() != "") {
                            isShow = td3.text() == "是" ? true : false;
                        } else {
                            isShow = td3.find("select").val() == "1" ? true : false;
                        }
                        bonusData.push({
                            Name: $(value).find("td:eq(0)").text(),
                            ShowName: showName,
                            IsRequired: isRequired,
                            IsShow: isShow
                        });
                    }
                });

                var BonusConfigModel = {
                    Type: 3,
                    MallID: $("#mallID").val(),
                    ID: $("#ID").val(),
                    IsUserInfo: $("#chkYes").parent().attr("class") == "checked" ? true : false,
                    PosTicketBonusDataList: bonusData,
                    IsManyPhoto: $("#IsManyPhoto").is(":checked"),
                    ManyPhotoType: $("input[type='radio'][name='ManyPhotoType']:Checked").val(),
                    ManyPhotoMinNumber: $("#ManyPhotoMinNumber").val(),
                    ManyPhotoMaxNumber: $("#ManyPhotoMaxNumber").val(),
                    PhotoNumber: $("#PhotoNumber").val(),
                    PosTicketBonusBottomDesc: $("#PosTicketBonusBottomDesc").val(),
                    NotPosTicketBonusShopList: shopModuleListObj.NotPosTicketBonusShopList,
                    ConsumeAmountRemind: $("#ConsumeAmountRemind").val(),

                    IsOpenGetUserBonusHistory: $("#IsOpenGetUserBonusHistory").is(':checked'),
                    IsCsTicketBonusAboveAmountUploadImage: $("#IsCsTicketBonusAboveAmountUploadImage").is(':checked'),
                    CsTicketBonusAboveAmount: $("#CsTicketBonusAboveAmount").val(),

                    IsOpenCsTicketBonusAboveLimit:$("#IsOpenCsTicketBonusAboveLimit").is(":checked")
                };

                var pageContent = $('form');
                App.blockUI(pageContent, false);
                $.ajax({
                    type: "POST",
                    data: BonusConfigModel,
                    url: "/api/user/Consume/BonusConfig",
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.Code === 1) {
                            App.showTips(res.Message || '保存成功', 1500, function () {
                                window.location.href = "/a/user/Consume/BonusConfig?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID') + "&ShowTabType=3";
                            });
                        } else {
                            App.showTips(res.Message || res.msg || '保存失败');
                        }
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('保存失败，请重试!');
                    }
                });
            }


        },
        IsUserDataChk: function () {
            var chk = $(this).val();
            if (chk == "1") {
                $("#chkYes").parent().addClass("checked");
                $("#chkNo").parent().removeClass("checked");
                $("#divDataList").show();
            }
            if (chk == "0") {
                $("#chkYes").parent().removeClass("checked");
                $("#chkNo").parent().addClass("checked");
                $("#divDataList").hide();
            }

        },
        ulTabsClick: function (obj) {
            var index = $(obj).attr("data-index");
            $("li[name='liTab']").removeClass("active");
            $(obj).addClass("active");
            $("div[name='divContent']").hide();
            $("#divContent" + index).show();
        },
        //弹出选择商户控件
        // TODO: [MISSING API] /Module/ShowShop 公共商户选择组件，待补充到 MpService
        InitSelShopList: function () {
            var pageContent = $('#seller_DivModal');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                //url: SiteDomain_MallMp + "SelBusiness/Index?mallId=" + $("#mallID").val(),
                url: "/a/user/Module/ShowShop?mallID=" + $("#mallID").val(),
                success: function (res) {
                
                    $("#seller_Content").html(res);
                    App.unblockUI(pageContent);
                    //
                    //$("#seller_DivModal").addClass('seller_SelShopCss');
                    $('#seller_Modal').modal('show');
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });
        }
    };
    //拓展验证方法

    jQuery.validator.addMethod("IsInt30", function (value, element) {
        // value = parseInt(value);
        return this.optional(element) || (value > 0 && value <= 30);

    }, "天数只能为1到30数字");

    jQuery.validator.addMethod("IsZeroInt2", function (value, element) {
        // value = parseInt(value);
        return this.optional(element) || (value >= 0 && value <= 2);

    }, "天数只能为0到2数字");


    jQuery.validator.addMethod("v_bonusConfig", function (value, element, params) {
        if ($("#IsScanBonus").is(':checked') || $("#IsPhotoBonus").is(':checked')) {
            return true;
        }
        return false;
    }, "至少选择一种积分配置方式");

    jQuery.validator.addMethod("compareMin", function (value, element, params) {
        var maxPhotoNumber = $("#ManyPhotoMaxNumber").val();
        if (value < maxPhotoNumber) {
            return true;
        }

        return false;
    }, "图片张数必须小于最大张数");

    jQuery.validator.addMethod("compareMax", function (value, element, params) {
        var minPhotoNumber = $("#ManyPhotoMinNumber").val();
        if (value > minPhotoNumber) {
            return true;
        }

        return false;
    }, "图片张数必须大于最小张数");
    // 判断浮点数value是否大于等于0
    jQuery.validator.addMethod("isFloatAndZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value >= 0;
    }, "请输入大于等于0的值");

    //添加规则
    function validShowName(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, maxlength: 10, messages: { required: "前端显示名称不能为空", maxlength: "最多可输入10个字" } });
    }

    //添加规则
    function validCsTicketBonusAboveAmount(isValid) {
        if (isValid) {
            $('#CsTicketBonusAboveAmount').rules("add", { required: true, messages: { required: "请输入金额" } });
        } else {
            $('#CsTicketBonusAboveAmount').rules("remove", "required");
        }
    }


    return {
        init: function () {
            vm.Load();
            window.ulTabsClick = vm.ulTabsClick;
        }
    };





}();