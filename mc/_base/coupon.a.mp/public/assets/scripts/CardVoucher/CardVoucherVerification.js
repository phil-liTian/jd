/// <reference path="../../plugins/jquery-1.10.2.min.js" />
var CVV = {
    //商户集合
    ShopList: [],
    //校验结果
    CheckData: {},
    //格式化券码
    formatVCode: function (vcode_old, char) {
        var vcode = vcode_old.replace(/ |\ /gi, '');
        var newVCode = "";
        for (var i = 0; i < vcode.length; i++) {
            if (i % 4 == 0 && i > 0) {
                newVCode += char;
            }
            newVCode += vcode[i];
        }
        return newVCode;
    },
    //初始化
    init: function () {
        $("#btn_Check").click(function () {
            CVV.CheckVCode();
        });
        if (Tools.GetParam("shopID") == null) {
            //项目核销
            $("#btn_Save").click(function () {
                CVV.Bdelete();
            });
        }
        //商家核销
        $("#btn_ShopSave").click(function () {
            CVV.ShopBdelete();
        });
        //重置
        $("#btn_Reset").click(function () {
            CVV.FormReset();
        });
        //进入使券码输入框获得焦点
        $("#txt_VCode").focus();

        //加入券名称和券模板自动补全
        CVV.initAutoCompleteForPage();

        /* Enter键时点击按钮 */
        document.onkeydown = function (e) {
            if (!e) e = window.event;
            if ((e.keyCode || e.which) == 13) {
                if ($("#btn_Check").is(":hidden") == false) {
                    $("#btn_Check").click();
                } else {
                    if ($("#btn_Save").is(":hidden") == false) {
                        $("#btn_Save").click();
                    } else {
                        $("#btn_ShopSave").click();
                    }
                }
            }
        }
    },
    //预览
    //获取券类型简称
    GetCouponTypeName: function (couponType) {
        switch (couponType) {
            case 1:
                return "代金券";
            case 2:
                return "折扣券";
            case 3:
                return "兑换券";
            case 4:
                return "优惠券";
            case 5:
                return "停车券";
            case 6:
                return "团购券";
            case 7:
                return "入场券";
        }
    },
    //校验VCode是否正确
    CheckVCode: function () {
        //判断VCode是否输入
        if ($("#txt_VCode").val().trim() == null || $("#txt_VCode").val().trim() == "") {
            ShowErrMess("请输入验证码", true);
            return;
        }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            vcode: $("#txt_VCode").val().replace(/ |\s/g, ""),
            mallID: Tools.GetParam("mallID")
        };

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CardVoucher/CheckVCode",
            success: function (res) {
                $("#btn_Reset").show();
                App.unblockUI(pageContent);
                if (res.code == true) {

                    CVV.CheckData = res.data;

                    $("#txt_VCode").attr("readonly", true);
                    $("#div_qxx").show();
                    $("#div_Name").html(CVV.GetCouponTypeName(res.data.CouponInfos[0].Type) + " | " + res.data.Name);
                    $("#div_Desc").html(res.data.Desc);

                    $("#div_subTitle").html(res.data.Subtitle || " ");//副标题
                    $("#div_Desc").html(res.data.Desc || " ");//简介
                    $("#div_AvailableTimeDesc").html(res.data.UsePartTime || " ");//使用时段
                    $("#div_ConsumerHotline").html(res.data.ConsumerHotline || " ");//客服电话
                    $("#div_notice").html(res.data.UseDesc || " ");//使用须知
                    $("#div_NickName").html(res.data.CouponInfos[0].NickName || " ");//用户昵称
                    $("#txt_Mobile").html(res.data.CouponInfos[0].Mobile || " ");//手机号码
                    $("#div_notice").removeAttr("style");
                    $("#div_notice").attr("style", "white-space:normal;overflow:hidden");

                    CVV.ToggleNotice(true);
                    //商家核销
                    if (res.data.ShopInfo != null && res.data.ShopInfo.length > 0) {
                        if (Tools.GetParam("shopID") == null) {
                            $("#div_hxdx").show();
                        }
                        $("#btn_Save").hide();
                        $("#btn_ShopSave").show();
                        //商户选择数据
                        if (res.data.ShopInfo.length > 0) {
                            for (var item in res.data.ShopInfo) {
                                res.data.ShopInfo[item].id = res.data.ShopInfo[item].ShopID;;
                            }
                            $("#text_Shop").select2({
                                data: { results: res.data.ShopInfo, text: "ShopName" },
                                minimumInputLength: 0,
                                initSelection: function (element, callback) {
                                    var id = $(element).val();
                                },
                                formatResult: function (repo) {
                                    return repo.ShopName;
                                },
                                formatSelection: function (repo) {
                                    $("#text_Shop").val(repo.ShopID);
                                    return repo.ShopName;
                                },
                                dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
                                escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
                            });
                            //如果只有一个核销商户，则直接选中
                            if (res.data.ShopInfo.length == 1) {
                                $("#text_Shop").val(res.data.ShopInfo[0].ShopID);
                                $("#s2id_text_Shop").find(".select2-chosen").text(res.data.ShopInfo[0].ShopName);
                            }
                        } else {
                            setTimeout(function () { ShowErrMess("核销方不存在！", true); }, 500);
                            //ShowError("核销方不存在！");
                        }
                    } else {
                        //项目核销
                        $("#div_hxdx").hide();
                        $("#btn_Save").show();
                    }
                    $("#div_sj").show();
                    $("#btn_Check").hide();

                    //设置最大核销限制
                    CVV.setUseMax();
                } else {
                    setTimeout(function () { ShowErrMess(res.mess, true); }, 500);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });

    },
    //设置最大核销限制
    setUseMax: function () {
        var maxCount = CVV.CheckData.CouponInfos.length;
        $("#span_usecount_max").html(maxCount);

        $("#txt_UseCount").attr("max", maxCount);
    },
    //核销
    Bdelete: function () {
        var vcodeList = CVV.getUseVCodeList();
        if (!vcodeList) { return; }

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            operatorMallID: Tools.GetParam("mallID"),
            vcodeList: vcodeList,
            mobile: $("#txt_Mobile").html(),//$("#txt_Mobile").val(),
            mallID: Tools.GetParam("mallID")
        };

        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/coupon/CardVoucher/MallVerification",
            success: function (res) {
                $("#divCoupon").show();
                App.unblockUI(pageContent);
                if (res.code == true || res.code==1 && res.data != null) {
                    $("#txt_VCode").attr("readonly", false);
                    $("#div_sj").hide();
                    $("#div_qxx").hide();
                    $("#btn_Save").hide(); 
                    $("#btn_Check").show();
                    $("#btn_Reset").hide();
                    $("#div_Name").html("");
                    $("#div_Desc").html("");
                    $("#txt_VCode").val("");
                    // $("#txt_Mobile").val("");
                    $("#txt_Mobile").html("");

                    //当前已核销券列表
                    CVV.useTable(res.data);
                } else {
                    setTimeout(function () { ShowErrMess('发生异常', true); }, 500);
                    //ShowError(res.mess);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //商户核销
    ShopBdelete: function () {
        var vcodeList = CVV.getUseVCodeList();
        if (!vcodeList) { return; }

        var pageContent = $('#divList');
        if ($("#text_Shop").val() == "") {
            ShowErrMess("未选择核销对象！", true);
            return;
        }
        App.blockUI(pageContent, false);
        var postData = {
            operatorShopID: $("#text_Shop").val(),
            vcodeList: vcodeList,
            mobile: $("#txt_Mobile").val(), //$("#txt_Mobile").val(),
            mallID: Tools.GetParam("mallID")
        };
        if (Tools.GetParam("shopID") != null) {
            postData.operatorShopID = Tools.GetParam("shopID");
        }

        $.ajax({
            type: "Post",
            data: postData,
            url: "/api/coupon/CardVoucher/ShopVerification",
            success: function (res) {
                $("#divCoupon").show();
                App.unblockUI(pageContent);
                if (res.code == true && res.data != null) {
                    $("#txt_VCode").attr("readonly", false);
                    $("#div_sj").hide();
                    $("#div_qxx").hide();
                    $("#btn_Save").hide();
                    $("#btn_ShopSave").hide();
                    $("#btn_Check").show();
                    $("#btn_Reset").hide();
                    $("#div_hxdx").hide();
                    $("#text_Shop").html("");
                    $("#div_Name").html("");
                    $("#div_Desc").html("");
                    $("#txt_VCode").val("");
                    //$("#txt_Mobile").val("");
                    $("#txt_Mobile").html("");

                    //当前已核销券列表
                    CVV.useTable(res.data);
                } else {
                    setTimeout(function () { ShowErrMess(res.mess, true); }, 500);
                    //ShowError(res.mess);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    },
    //获取要核销的券码数组，并对其数量做验证
    getUseVCodeList: function () {
        var useCount = $("#txt_UseCount").val();
        if (useCount <= 0) {
            ShowErrMess("请至少要核销一张券！", true);
            return null;
        }
        if (useCount > CVV.CheckData.CouponInfos.length) {
            ShowErrMess("超出最大核销数量限制！", true);
            return null;
        }

        var vcodeList = [];
        for (var i = 0; i < useCount; i++) {
            vcodeList.push(CVV.CheckData.CouponInfos[i].VCode);
        }

        return vcodeList;
    },
    //当前已核销券列表
    useTable: function (data) {
        for (var i = 0; i < data.CouponList.length; i++) {
            var coupon = data.CouponList[i];
            if (coupon.Mobile == null) {
                coupon.Mobile = "";
            }
            var tr = '<tr>' + CVV.getTdByValue(data.TypeDesc) +
                CVV.getTdByValue(data.RuleNo) +
                CVV.getTdByValue(data.Name) +
                CVV.getTdByValue(data.Desc) +
                CVV.getTdByValue(CVV.formatVCode(coupon.VCode, " ")) +
                CVV.getTdByValue(coupon.ReceiveTimeDesc) +
                CVV.getTdByValue(coupon.OperatorTimeDesc) +
                CVV.getTdByValue(coupon.Mobile) +
                CVV.getTdByValue(coupon.UseStateDesc) +
                CVV.getTdByValue(coupon.OperatorBodyName) +
                CVV.getTdByValue(coupon.OperatorName) +
                '</tr>';
            $("#tblist").append(tr);
        }
    },
    //根据指定值生成带td标签的字符串
    getTdByValue: function (str) {
        return '<td>' + str + '</td>'
    },
    //取消
    FormReset: function () {
        $("#txt_VCode").val("");
        $("#btn_Reset").hide();
        $("#txt_VCode").attr("readonly", false);
        $("#div_sj").hide();
        $("#div_qxx").hide();
        $("#btn_Save").hide();
        $("#btn_ShopSave").hide();
        $("#btn_Check").show();
        $("#div_hxdx").hide();
        $("#text_Shop").html("");
    },

    oldheight: 0,
    //Toggle 使用须知
    ToggleNotice: function (first) {
        first && (CVV.oldheight = $("#div_notice").height());
        var appropriateHeight = parseFloat($("#div_notice").css('line-height')) * 6;
        var rowNum = Math.round($("#div_notice").height() / parseFloat($("#div_notice").css('line-height')));
        if (rowNum > 6 || $("#div_notice").html().indexOf('<img') > -1) {
            $("#div_notice").css("height", appropriateHeight);
            $("#href_toggleNotice").show();
        }
        else {
            $("#div_notice").css("height", CVV.oldheight);
            $("#href_toggleNotice").hide();
        }
    },
    //弹出提示
    ToggleNoticeTips: function () {
        $("#div_notice").css("height", "100%");
        $("#href_toggleNotice").hide();
    },
    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function () {
        //初始化集团券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_GroupRuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: 0,
                    groupID: $("#GroupID").val(),
                    blevelType: 1
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_GroupRuleNo").val(repo.ruleno);
                IndexRule.selectGroupRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
            }
        });
        //初始化项目券模板编号
        autoComplete.initAutoComplete({
            input: $("#txt_RuleNo"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "RuleNo",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 2
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_RuleNo").val(repo.ruleno);
                IndexRule.selectRuleID = repo.name == "" ? 0 : repo.id;
                return autoComplete.pubFormatSelectionPart(repo);
            }
        });

        //初始化券名称
        autoComplete.initAutoComplete({
            input: $("#txt_Name"),
            url: "/api/coupon/Service/AutoCompleteSuggestForRuleAll",
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: Tools.GetParam('mallID'),
                    blevelType: 4
                };
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                return autoComplete.ruleNameFormatSelection(repo, IndexRule);
            }
        });
    }

};