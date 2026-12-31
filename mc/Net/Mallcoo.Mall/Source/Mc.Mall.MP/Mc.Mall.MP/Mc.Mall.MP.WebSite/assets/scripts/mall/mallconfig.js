var MallConfig = function () {
    var formCardVoucher = $('#formCardVoucher');
    var formCardSetting = $('#formCardSetting');

    var postData = function () {
        var formData = formCardVoucher.serializeObject();
        var formDataCard = formCardSetting.serializeObject();

        formData.MallID = $("#MallID").val();
        formDataCard.MallID = $("#MallID").val();



        //if (formData.IsWXCoupon == "on" || $("#IsWXCoupon").attr("disabled") != undefined) {
        //    formData.IsWXCoupon = true;
        //}
        //else {
        //    formData.IsWXCoupon = false;
        //};
        //if (formData.IsWXAPN == "on") {
        //    formData.IsWXAPN = true;
        //}
        //else {
        //    formData.IsWXAPN = false;
        //};
        //if (formData.IsVerifyPhone == "on") {
        //    formData.IsVerifyPhone = true;
        //}
        //else {
        //    formData.IsVerifyPhone = false;
        //};
        //if (formData.IsPwdForVerify == "on") {
        //    formData.IsPwdForVerify = true;
        //}
        //else {
        //    formData.IsPwdForVerify = false;
        //};
        //var IsComment = false;
        //if (formData.IsComment == "on") {
        //    IsComment = true;
        //}
        //else {
        //    IsComment = false;
        //};
        //delete formData.IsComment;
        //var IsRegVerifiCode = false;
        //if (formDataCard.IsRegVerifiCode == "on") {
        //    IsRegVerifiCode = true;
        //}
        //else {
        //    IsRegVerifiCode = false;
        //};
        //delete formDataCard.IsRegVerifiCode;
        //if (formData.TypeList != null && formData.TypeList != "") {
        //    formData.TypeList = formData.TypeList.split(',');
        //} else {
        //    formData.TypeList = [];
        //}

        if ($("#rdoThirdMap").is(":checked") && ($("#hidThirdMapModelUrl").val() == "" || $("#hidThirdMapModelUrl").val() == undefined)) {
            App.showTips("请填写第三方地图地址");
            return;
        }

        if ($("#rdoBaseNavigate2").is(":checked") && (!$("#LiteAppPluginAppID").val() || !$("#LiteAppPluginAppID").val() || !$("#LiteAppPluginUrl").val() || !$("#BaseNavigate2ModelUrl").val())) {
            App.showTips("请填写基础版2.0地图配置信息");
            return;
        }

        var thirdMap = $("#hidThirdMapModelUrl").val();
        if ($("#rdoBaseNavigate2").is(":checked")) {
            thirdMap = $("#BaseNavigate2ModelUrl").val();
        }
        var productModuleCodeList = [];
        $("#table_2 input:checkbox:checked").each(function () {
            productModuleCodeList.push($(this).val());
        });
        $("#table_2 input:radio:checked").each(function () {
            var parname = $(this).attr("Name").split('_')[1];
            if ($("input[name='" + parname + "']").is(":checked")) {
                productModuleCodeList.push($(this).val());
            }
        });

        if ($("#divMobileCode").length > 0 && $("#divMobileCode").is(":hidden") == false && MobileCodeList == "") {
            App.showTips("请选择支持的国家手机代码");
            return;
        }

        //if (formDataCard.IsThirdCRM == "on") {
        //    formDataCard.IsThirdCRM = true;
        //}
        //else {
        //    formDataCard.IsThirdCRM = false;
        //};


        if ($("#IsOpenCard").is(":checked")) {
            formDataCard.IsOpenCard = true;
        }
        else {
            formDataCard.IsOpenCard = false;
        };
        if ($("#IsBingMallCard").is(":checked")) {
            formDataCard.IsBingMallCard = true;
        }
        else {
            formDataCard.IsBingMallCard = false;
        };
        if ($("#IsChangeMallCard").is(":checked")) {
            formDataCard.IsChangeMallCard = true;
        }
        else {
            formDataCard.IsChangeMallCard = false;
        };
        ////if ($("#IsModifyFields").is(":checked")) {
        ////    formDataCard.IsModifyFields = true;
        ////}
        ////else {
        ////    formDataCard.IsModifyFields = false;
        ////};
        if ($("#IsRegisterOpenCard").is(":checked")) {
            formDataCard.IsRegisterOpenCard = true;
        }
        else {
            formDataCard.IsRegisterOpenCard = false;
        };
        if ($("#IsWXOpenCard").is(":checked")) {
            formDataCard.IsWXOpenCard = true;
        }
        else {
            formDataCard.IsWXOpenCard = false;
        };
        //if (formDataCard.HaveAppPassword == "on") {
        //    formDataCard.HaveAppPassword = true;
        //}
        //else {
        //    formDataCard.HaveAppPassword = false;
        //};
        if (formDataCard.IsWXCreatUser == "on") {
            formDataCard.IsWXCreatUser = true;
        }
        else {
            formDataCard.IsWXCreatUser = false;
        };
        //if (formDataCard.IsDefaultUserAgreementContent == "on") {
        //    formDataCard.IsDefaultUserAgreementContent = true;
        //}
        //else {
        //    formDataCard.IsDefaultUserAgreementContent = false;
        //};
        //var useragreementcontent = formDataCard.UserAgreementContent;
        //delete formDataCard.UserAgreementContent;

        var crmSnsTypeList = [];
        $("input[type='checkbox'][name='CRMSNSTypeList']").each(function () {
            if ($(this).is(":checked")) {
                crmSnsTypeList.push($(this).val());
            }
        });
        if ($("#ckbAliPay").is(":checked") && $("input[type='checkbox'][name='AliPaySNSTypeList']:checked").length == 0) {
            App.showTips("请选择支付宝联名卡");
            return;
        }
        var aliPaySnsTypeList = [];
        $("input[type='checkbox'][name='AliPaySNSTypeList']:checked").each(function () {
            aliPaySnsTypeList.push($(this).val());
        });
        var oauthLogin = [];
        $("input[type='checkbox'][name='authlogin']:checked").each(function () {
            oauthLogin.push($(this).val());
        });

        console.log(aliPaySnsTypeList);
        var productPackage = $("input[type='radio'][name='ProductPackage']:checked");
        var selMobileCodeList = attachMobileCodeList();
        var data = {
            productModuleCodeList: JSON.stringify(productModuleCodeList),
            //formData: JSON.stringify(formData),
            formDataCard: JSON.stringify(formDataCard),
            isChangeAccount: formDataCard.IsChangeAccount == "on" ? true : false,
            IsUseBlockMap: $('#IsUseBlockMap').bootstrapSwitch().is(':checked'),
            crmSnsTypeList: JSON.stringify(crmSnsTypeList),
            thirdMap: encodeURIComponent(thirdMap),
            liteAppPluginVersion: encodeURIComponent($("#LiteAppPluginVersion").val()),
            liteAppPluginAppID: encodeURIComponent($("#LiteAppPluginAppID").val()),
            liteAppPluginUrl: encodeURIComponent($("#LiteAppPluginUrl").val()),
            productPackageID: 1,//默认猫酷标准包  $(productPackage).attr("data-ID"),
            productPackageCode: "mallcooStandard",//默认猫酷标准包  $(productPackage).attr("data-Code"),
            isInternationalMobileNumber: $("#IsInternationalMobileNumber").is(':checked'),
            isEffectiveAcrossAllChannels: $("#IsEffectiveAcrossAllChannelsYes").is(':checked'),
            mobileCodeList: JSON.stringify(selMobileCodeList),
            aliPaySnsTypeList: aliPaySnsTypeList,
            faceBaseVendorType: $("#FaceBaseVendorType").val(),
            oauthlogin: oauthLogin
            //useragreementcontent: useragreementcontent,
            //iscomment: IsComment,table_2
            //contract: $("#Contract").val(),
            //remark: $("#Remark").val(),
            //isregverificode: IsRegVerifiCode,
            //issupwebnavi: $("#IsSupWebNavi").is(":checked") ? true : false,
            //ishavemaproute: $("#IsHaveMapRoute").is(":checked") ? true : false
        }
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: data,
            url: "/Mall/PostMallConfig",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success == true) {
                    if ($("#CRMType1").is(":checked") || $("#CRMType3").is(":checked") || $("#CRMType6").is(":checked")) {
                        $("#aBonusRule").show();
                    } else {
                        $("#aBonusRule").hide();
                    }
                    //$("#divSaveShowTip").modal("show");
                    App.showTips("保存成功");
                   /* setTimeout(function () {
                        window.location.reload();
                    }, 2000);*/
                } else {
                    App.showTips("保存失败," + res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
    }


    var LoadMallCardSetting = function () {
        var rqData = "mallID=" + $("#MallID").val();
        var pageContent = $('#mallcardsetting');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "GET",
            data: rqData,
            url: CallUrl.clientUserUrl + "/Service/MallCardSettingEditor",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#mallcardsetting").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("卡配置加载失败!");
            }
        });
    }

    ///启用微信券体系
    var changeWX = function () {
        if ($("#IsWXCoupon").is(":checked")) {
            $("#divwx").slideDown();
        } else {
            $("#divwx").slideUp();
        }
    }
    ///启用口令核销
    var changeCD = function () {
        if ($("#IsPwdForVerify").is(":checked")) {
            $("#divpass").slideDown();
        } else {
            $("#divpass").slideUp();
        }
    }
    var changeAccount = function () {
        if ($("#IsWXCreatUser").is(":checked")) {
            $("#divchangeaccount").slideUp();
            doToggle("IsChangeAccount", false);
        } else {
            $("#divchangeaccount").slideDown();
        }
    }

    //开关按钮操作
    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };

    var checkClick = function (elem) {
        if ($(elem).is(":checked")) {
            var c = $("input[name='ModuleCode_" + $(elem).attr("Name") + "']");
            if (!c.is(":checked")) {
                if (c.length > 0) {
                    $(c[0]).attr("checked", true);
                    $(c[0]).parent('span').addClass("checked");
                }
            }
        } else {
            var c = $("input[name='ModuleCode_" + $(elem).attr("Name") + "']");
            if (c.length > 0) {
                c.each(function () {
                    $(this).attr("checked", false);
                    $(this).parent('span').removeClass("checked");
                })

            }
        }
    }

    ///是否启用第三方会员系统
    var changeCRMType = function () {

        var crmtype =$("input[name='CRMType']:checked").val()
        if (crmtype==2) {
            $("#divchange").slideDown();
            //$("#divmallcoocrm").slideUp();
            //开通第三方会员系统 微信关注及开卡不可用
            $("#IsWXOpenCard").attr("checked", false);
            $("#IsWXOpenCard").parent().removeClass("checked");
            $("#divIsWXOpenCard").hide();
            //----
            if ($("#IsOpenCard").is(":checked")) {
                $("#divIsRegisterOpenCard").show();
            } else {
                $("#divIsRegisterOpenCard").hide();
            }

        } else {
            $("#divchange").slideUp();
            //$("#divmallcoocrm").slideDown();
            $("#IsChangeMallCard").attr("checked", false);
            $("#IsChangeMallCard").parent().removeClass("checked");
            if (crmtype == 4 || crmtype==5) {
                $("#IsOpenCard").attr("checked", true);
                $("#IsOpenCard").parent().removeClass("checked");
                $("#IsBingMallCard").attr("checked", true);
                $("#IsBingMallCard").parent().removeClass("checked");
            } else {
                $("#IsOpenCard").attr("checked", false);
                $("#IsOpenCard").parent().removeClass("checked");
                $("#IsBingMallCard").attr("checked", false);
                $("#IsBingMallCard").parent().removeClass("checked");
            }
           
            //$("#IsModifyFields").attr("checked", false);
            //$("#IsModifyFields").parent().removeClass("checked");

            //开通第三方会员系统 微信关注及开卡不可用
            if ($("#Isgroup").val() == 1) {
                $("#divIsWXOpenCard").hide();
            } else {
                if ($("#IsWXOpenCard").is(":checked")) {
                    $("#divIsWXOpenCard").show();
                }
            }
            //---
            $("#divIsRegisterOpenCard").show();
        }
    }

    //是否支持开卡
    var changeOpenCard = function () {
        if ($("input[name='CRMType']:checked").val()==2 && !$("#IsOpenCard").is(":checked")) {
            $("#IsRegisterOpenCard").attr("checked", false);
            $("#IsRegisterOpenCard").parent().removeClass("checked");
            $("#divIsRegisterOpenCard").hide();
        } else {
            $("#divIsRegisterOpenCard").show();
        }
    }

    //已选择手机代码ID集合
    var MobileCodeList = "";
    //中国区号(86)的ID=37，开启国际手机号后默认选中且不允许取消
    var cnMobileCodeID = 37;
    //加载商户数据
    var LoadMobileCode = function (isAsync, JoinMobileList, isFirst) {
        if (!$("#IsInternationalMobileNumber").is(":checked")) {
            return false;
        }

        $("#divMobileCode").show();

        var PostData = {};
        PostData.mallID = $("#MallID").val();
        $.ajax({
            type: "Post",
            data: PostData,
            async: isAsync,//同步
            url: "/Mall/MobileCodeList/",
            success: function (res) {
                //判断是否获取成功
                if (res.success) {
                    var html = "";
                    MobileCodeList = res.selData;

                    JoinMobileList = eval('[' + MobileCodeList + ']');
                    MobileCodeList = "";
                    //循环组装数据
                    $(res.data).each(function (index, item) {
                        //判断当前国际手机代码是否为已经选择过的
                        var isSelected = false;
                        if (!jQuery.isEmptyObject(JoinMobileList)) {
                            $(JoinMobileList).each(function (index1, itemID) {
                                if (itemID == item.ID) {
                                    isSelected = true;
                                }
                            });
                        }
                        //中国区号(86, ID=37)强制选中，不允许取消
                        if (item.ID == cnMobileCodeID) {
                            isSelected = true;
                        }
                        //判断当前国际手机代码是否需要设置为选中状态
                        if (isSelected) {
                            MobileCodeList += item.ID + ",";
                            html += "<option value='" + item.ID + "' selected>+" + item.Code + "(" + item.Name + ")</option>";
                        } else {
                            html += "<option value='" + item.ID + "'>+" + item.Code + "(" + item.Name + ")</option>";
                        }
                    });
                    $("#dll_MobileCode").html(html);
                    //初始化手机代码选择控件
                    $('#dll_MobileCode').multiSelect({
                        selectableOptgroup: true,
                        selectableHeader: "<lable class='control-label' style='font-weight:bolder'>可选择的国际区号</lable><input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        selectionHeader: "<lable class='control-label' style='font-weight:bolder'>支持的国际区号</lable> <input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                        afterInit: function (ms) {
                            var that = this,
                                $selectableSearch = that.$selectableUl.prev(),
                                $selectionSearch = that.$selectionUl.prev(),
                                selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                                selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                            that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                                .on('keydown', function (e) {
                                    if (e.which === 40) {
                                        that.$selectableUl.focus();
                                        return false;
                                    }
                                });

                            that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                                .on('keydown', function (e) {
                                    if (e.which == 40) {
                                        that.$selectionUl.focus();
                                        return false;
                                    }
                                });
                        },
                        afterSelect: function (t) {
                            this.qs1.cache();
                            this.qs2.cache();
                            MobileCodeList += t + ",";
                        },
                        afterDeselect: function (t) {
                            console.log('[MobileCode] afterDeselect', t, 'cnID=', cnMobileCodeID, 'MobileCodeList=', MobileCodeList);
                            this.qs1.cache();
                            this.qs2.cache();
                            $.each(t, function (i, value) {
                                MobileCodeList = MobileCodeList.replace(value + ",", "");
                            });
                            //中国区号(86, ID=37)不允许取消，自动重新选中
                            var hasCn = false;
                            $.each(t, function (i, value) {
                                if (value == cnMobileCodeID || value == String(cnMobileCodeID)) {
                                    hasCn = true;
                                }
                            });
                            console.log('[MobileCode] hasCn=', hasCn);
                            if (hasCn) {
                                $('#dll_MobileCode').multiSelect("select", String(cnMobileCodeID));
                            }
                        }
                    });
                    $('#dll_MobileCode').multiSelect("refresh");
                } else {
                    alert("获取国际手机代码数据失败");
                }
            },
            error: function (res) {
                alert("网络异常，获取国际手机代码失败");
            }
        });

    };

    var attachMobileCodeList = function () {
        if (!$("#divMobileCode").is(":hidden")) {
            var str = "";
            if (MobileCodeList.lastIndexOf(',') > -1) {
                str = MobileCodeList.substring(0, MobileCodeList.length - 1);
            }
            var arr = str.length > 0 ? str.split(',') : [];
            //兜底：确保中国区号(86, ID=37)始终包含在提交集合中
            var cnStr = String(cnMobileCodeID);
            var hasCn = false;
            for (var i = 0; i < arr.length; i++) {
                if (arr[i] == cnStr) {
                    hasCn = true;
                    break;
                }
            }
            if (!hasCn) {
                arr.push(cnStr);
            }
            return arr;
        }
        return [];
    }

    return {
        init: function () {
            //$('#UserAgreementContent').xheditor({
            //    tools: 'simple',
            //    //upLinkUrl: "upload.php", upLinkExt: "zip,rar,txt",
            //    upImgUrl: "!/assets/xheditor/upload.html", upImgExt: "jpg,jpeg,gif,png",
            //    //upFlashUrl: "upload.php", upFlashExt: "swf", upMediaUrl: "upload.php", upMediaExt: "avi"
            //});
            //LoadMallCardSetting();
            $("#btnPost").click(function () {
                postData();
            })
            //$("#IsWXCoupon").change(function () {
            //    changeWX();
            //});
            //$("#IsPwdForVerify").change(function () {
            //    changeCD();
            //});
            //changeWX();
            //changeCD();
            //$("#IsDefaultUserAgreementContent").change(function () {
            //    if ($(this).is(":checked")) {
            //        $("#UserAgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
            //    } else {
            //        $("#UserAgreementContent").xheditor().setSource("");
            //    }
            //});

            $("#CRMType1").change(function () {
                changeCRMType();
            });
            $("#CRMType3").change(function () {
                changeCRMType();
            });
            $("#CRMType4").change(function () {
                changeCRMType();
            });
            $("#CRMType2").change(function () {
                changeCRMType();
            });
            $("#CRMType5").change(function () {
                changeCRMType();
            });
            $("#CRMType6").change(function () {
                changeCRMType();
            });
            changeCRMType();
            $("#IsOpenCard").change(function () {
                changeOpenCard();
            });
            changeOpenCard();
            $("#IsWXCreatUser").change(function () {
                changeAccount();
            });

            $("#thirdMapEdit").click(function () {
                var modelUrl = $("#hidThirdMapModelUrl").val();
                $("#ThirdMapModelUrl").val(modelUrl);
                $("#divThirdMapEdit").modal('show');
            });
            $("#BaseNavigate2Edit").click(function () {
                $("#divBaseNavigate2Edit").modal('show');
            });

            $("#btnThirdMapCancel").click(function () {
                var modelUrl = $("#hidThirdMapModelUrl").val();
                $("#ThirdMapModelUrl").val(modelUrl);
            });

            $("#btnThirdMapEdit").click(function () {

                var modelUrl = $("#ThirdMapModelUrl").val();
                if (modelUrl == "" || modelUrl == undefined) {
                    App.showTips("请填写第三方地图地址", 3000, function () {
                        $("#divThirdMapEdit").modal('show');
                    });
                } else {
                    $("#hidThirdMapModelUrl").val(modelUrl);
                    $("#divThirdMapEdit").modal('hide');
                }

            });

            $("#rdoThirdMap").click(function () {
                if ($(this).is(":checked")) {
                    $("#thirdMapEdit").attr("style", "display:block");
                    var modelUrl = $("#hidThirdMapModelUrl").val();
                    $("#ThirdMapModelUrl").val(modelUrl);
                    $("#divThirdMapEdit").modal('show');
                }
            });

            $("#rdoBaseNavigate2").click(function () {
                if ($(this).is(":checked")) {
                    $("#BaseNavigate2Edit").attr("style", "display:block");
                    $("#divBaseNavigate2Edit").modal('show');
                }
            });

            $("#table_2 input:radio").click(function () {
                if ($(this).val() == "ThirdMap") {
                    $("#thirdMapEdit").attr("style", "display:block");
                    $("#BaseNavigate2Edit").attr("style", "display:none");
                } else if ($(this).val() == "BaseNavigate2.0")
                {
                    $("#BaseNavigate2Edit").attr("style", "display:block");
                    $("#thirdMapEdit").attr("style", "display:none");
                } else if ($(this).val() == "AdvancedMap") {
                    $("#thirdMapEdit").attr("style", "display:none");
                    $("#BaseNavigate2Edit").attr("style", "display:none");
                }
                else {
                    $("#thirdMapEdit").attr("style", "display:none");
                    $("#BaseNavigate2Edit").attr("style", "display:none");
                }
            });

            //根据“是否支持国际手机号”与“全渠道下生效”的组合切换说明文案
            function refreshAllChannelDesc() {
                var intlOn = $("#IsInternationalMobileNumber").is(":checked");
                var allOn = $("#IsEffectiveAcrossAllChannelsYes").is(':checked');
                $("#desc_intl_off_all_off").css("display", (!intlOn && !allOn) ? "block" : "none");
                $("#desc_intl_off_all_on").css("display", (!intlOn && allOn) ? "block" : "none");
                $("#desc_intl_on_all_off").css("display", (intlOn && !allOn) ? "block" : "none");
                $("#desc_intl_on_all_on").css("display", (intlOn && allOn) ? "block" : "none");
            }

            $("#IsInternationalMobileNumber").change(function () {
                if ($(this).is(":checked")) {
                    $("#divMobileCode").show();
                    LoadMobileCode(true, '');
                } else {
                    $("#divMobileCode").hide();
                }
                refreshAllChannelDesc();
            });

            $("input[name='IsEffectiveAcrossAllChannels']").change(function () {
                refreshAllChannelDesc();
            });

            $("#ckbAliPay").change(function () {
                if ($(this).is(":checked")) {
                    $("#divAliPaySNSTypeList").show();
                    $("#ckbKouBei").closest("span").addClass("checked");
                    $("#ckbKouBei").attr("checked", "checked");
                } else {
                    $("#divAliPaySNSTypeList").hide();
                    $("input[type='checkbox'][name='AliPaySNSTypeList']").removeAttr("checked");
                    $("input[type='checkbox'][name='AliPaySNSTypeList']").closest("span").removeClass("checked");
                }
            });

            LoadMobileCode(true, '');

        },
        checkClick: checkClick
    };
}();