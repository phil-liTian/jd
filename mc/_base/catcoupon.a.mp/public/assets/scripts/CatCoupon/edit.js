var Edit = function () {

    //已选择的券规则集合[最后提交用]
    var PutInInfoList = [];

    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    }

    ///发券方选择
    var radioSel = function () {
        var shopstr = '<label class="control-label col-md-3"></label><div class="col-md-9"><select multiple="multiple" class="multi-select" id="dll_Shop" name="dll_Shop[]"></select><span id="span_Shop" class="help-block text-muted" style="color: red;"></span></div>';

        var malluserStr = '<label class="control-label col-md-3"></label><div class="col-md-9"><select multiple="multiple" class="multi-select" id="dll_MallUser" name="dll_MallUser[]"></select><span id="span_MallUser" class="help-block text-muted" style="color: red;"></span></div>';

        //已选择商户ID集合
        Edit.ShopIDList = "";
        //商户集合
        Edit.ShopList = {};
        //已选择项目用户ID集合
        Edit.MallUserIDList = "";
        //项目用户集合
        Edit.MallUserList = {};
        if ($("#radShop").is(":checked") == true) {
            $("#lbltotalCount").html("<em class='font-color'>*</em>单商家投放量");
            $("#div_Mall").html(malluserStr);
            $("#div_Mall").hide();
            $("#div_Shop").show();
            $("#divAttribute").show();
            Edit.LoadShop(null, false);
        }
        else if ($("#radMall").is(":checked") == true) {
            $("#lbltotalCount").html("<em class='font-color'>*</em>总投放量");
            $("#div_Shop").html(shopstr);
            $("#div_Mall").show();
            $("#div_Shop").hide();
            $("#divAttribute").hide();
            Edit.LoadMallUser(null, false);

        }
    }

    ///新增数据
    var btnSel = function () {
        $("#hxTitle").html("新增领取内容");
        GetCouponView(Menu.mallID);
    }

    //弹出奖励计划(卡券页面)
    var GetCouponView = function (mallid) {
        if ($("#hidTr").val() == "11") {
            $("#tbodyTr").html("");
        }

        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.site_Coupon + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);

                $('#divcouponModel').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });

        //}
    }

    //显示商户名称
    var showShopName = function (name) {
        $("#divMsg1").html(name);
        $('#divConfirm1').modal('show');
    }

    //确认选择时赋值
    var getCouponEntity = function () {
        var selectedCoupon = confirmOn();
        if (selectedCoupon == "") {
            return;
        }

        /* 判断当前券是否已经选择过 如果没有选择则写入集合 */
        for (var index in Edit.PutInInfoList) {
            if (Edit.PutInInfoList[index] == selectedCoupon.ID) {
                alert("已经选择过相同的券");
                return;
            }
        }
        Edit.PutInInfoList.push(selectedCoupon.ID);

        /* 使用模板开始 */

        var html = $($("#couponContent").text()).clone();
        html.attr("id", "tr_Coupon" + selectedCoupon.ID);
        html.find('td:eq(0) span').html(selectedCoupon.TypeName);
        html.find('td:eq(0) input:eq(0)').attr("value", selectedCoupon.Type);
        html.find('td:eq(1) span').html(selectedCoupon.RuleNo);
        html.find('td:eq(1) input:eq(0)').attr("value", selectedCoupon.ID);
        html.find('td:eq(2) span').html(selectedCoupon.Name);
        html.find('td:eq(3) span').html(selectedCoupon.StoreCount);
        html.find('td:eq(4) span').html(selectedCoupon.StoreOverCount);
        html.find('td:eq(4) input:eq(0)').val(selectedCoupon.StoreOverCount);
        html.find('td:eq(5) input:eq(0)').attr("id", "td_PutStoreCount" + selectedCoupon.ID);
        html.find('td:eq(5) input:eq(0)').blur(function () {
            Edit.EPMaxGetChange("td_PutStoreCount" + selectedCoupon.ID, selectedCoupon.StoreOverCount);
        });
        html.find('td:eq(9) span').html(selectedCoupon.MallOrShopName);
        if (selectedCoupon.Verification == 3) {//选择商家
            var shopstr = ''
            if (selectedCoupon.Verification == 3) {
                if (selectedCoupon.JoinShopList.length > 0) {
                    shopstr = "";
                    selectedCoupon.JoinShopList.forEach(function (s) {
                        shopstr += "," + s.Name;
                    });
                    if (shopstr.indexOf(',') > -1) {
                        shopstr = shopstr.substr(1);
                    }
                    shopstr = "'" + shopstr + "'";
                }
            }
            html.find('td:eq(9) img').attr("src", Menu.siteUrl + 'assets/img/search.png');
            html.find('td:eq(9) img').click(function () {
                ShowStrShopTips(shopstr);
            });
        }
        //html.find('td:eq(9) span').html(selectedCoupon.StatuName);
        //删除
        html.find('td:eq(10) a:eq(0)').click(function () {
            Edit.DeleteCouponRule("tr_Coupon" + selectedCoupon.ID, selectedCoupon.ID);
        });
        $("#tbodyTr").append(html);
        $('#divcouponModel').modal('hide');
        /* 使用模板结束 */
    }

    /* 删除行
       trID:删除行ID
    */
    var DeleteCouponRule = function (trID, selectedCouponID) {
        //        Edit.PutInInfoList.find()
        for (var index in Edit.PutInInfoList) {
            if (Edit.PutInInfoList[index] == selectedCouponID) {
                Edit.PutInInfoList.splice(index, 1);
            }
        }
        $("#" + trID).remove();
    }

    /* 判断投放量是否小于等于可用
       totalStoreOver:可用 
       epStore：投放量
    */
    var EPMaxGetChange = function (epStore, totalStoreOver) {
        if ($("#" + epStore).val() > totalStoreOver) {
            alert("投放库存不能大于可用库存");
            $("#" + epStore).val(0);
        }
    }

    //删除记录
    var delContent = function (obj) {
        $("#divaddCoupon").show();
        $("#tbodyTr").html("");
        $("#hidCVRID").val("0");
        $("#hidCouponType").val("");
        $(obj).parent().parent().remove();
        if ($("#tbodyTr").html().replace(/\s/g, "") == "") {
            var str = '<tr><td colspan="9" style="text-align:center;">请选择券</td><td><input type="hidden" id="hidTr" value="11" /></td></tr>';
            $("#tbodyTr").html(str);
        }
    }

    /* 多券提交 */
    var moreCouponCommit = function () {
        $("#btn_Save").attr("disabled", true);
        if ($("#radShop").is(":checked") == true && Edit.ShopIDList.length == 0) {
            alert("请选择商家");
            $("#btn_Save").attr("disabled", false);
            return;
        }
        if ($("#radMall").is(":checked") == true && Edit.MallUserIDList.length == 0) {
            alert("请选择项目用户");
            $("#btn_Save").attr("disabled", false);
            return;
        }
        if ($("#hidTr").val() == "11" || $("#tbodyTr").html().replace(/\s/g, "") == "") {
            alert("请先选择券");
            $("#btn_Save").attr("disabled", false);
            return;
        }
        var isOpenCouponReceiveLimit = $("#isOpenCouponReceiveLimit").is(":checked");
        var couponReceiveLimitType = 1;

        if ($("#couponReceiveMember").is(":checked") == true) {
            couponReceiveLimitType = 1;
        }
        else if ($("#couponReceiveMemberCardLevel").is(":checked") == true) {
            couponReceiveLimitType = 2;
        }

        var memberCardIDList = [];
        if (isOpenCouponReceiveLimit && couponReceiveLimitType == 2) {
            $("#mallCardCheckboxDiv input[name='MallCardTypes']:checked").each(function (i, o) {
                memberCardIDList.push($(this).val());
            });
            if (memberCardIDList.length == 0) {
                ShowError("请选择会员卡类型");
                $("#btn_Save").attr("disabled", false);
                return;
            }
        }

        /* 判断投放量与每人最多领取量是否足够 */
        var trList = $("#tbSelCoupon tbody tr");
        if (trList.length > 0) {
            var isPass = true;
            for (var i = 0; i < trList.length; i++) {
                var tfCount = $.trim(trList.eq(i).find('input[data-name="txtTFCount"]').val());//投放
                var epCount = $.trim(trList.eq(i).find('input[data-name="txtEPGet"]').val());//每人最多领取
                var epedCount = $.trim(trList.eq(i).find('input[data-name="txtEPEDGet"]').val());//每人每日最多领取
                var kyCount = $.trim(trList.eq(i).find('input[data-name="hidkyCount"]').val());//可用库存
                if (tfCount == "" || tfCount == "0") {
                    isPass = false;
                    var err = "第" + (i + 1) + "行，投放库存为空或为0"
                    ShowError(err);
                    $("#btn_Save").attr("disabled", false);
                    return;
                } else if (epCount == "" || epCount == "0") {
                    isPass = false;
                    var err = "第" + (i + 1) + "行，每人最多领取为空或为0"
                    ShowError(err);
                    $("#btn_Save").attr("disabled", false);
                    return;
                }

                /* 投放量判断 如果选择的是商家 投放量则以商家个数倍增 */
                if ($("#radShop").is(":checked") == true) {
                    var arr = Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',');
                    if (Number(tfCount) * arr.length > Number(kyCount)) {
                        var err = "第" + (i + 1) + "行，商家数量*投放库存数量大于可用库存";
                        ShowError(err);
                        $("#btn_Save").attr("disabled", false);
                        return;
                    }
                } else {
                    if (Number(tfCount) > Number(kyCount)) {
                        var err = "第" + (i + 1) + "行，投放库存数量大于可用库存";
                        ShowError(err);
                        $("#btn_Save").attr("disabled", false);
                        return;
                    }
                }
            }
            if (!isPass) {
                return;
            }
        }

        /* 赋值相关数据 */
        var formData = $('#formInfo').serializeObject();
        formData.MallID = Menu.mallID;
        formData.AttributeType = $("#sel_Attribute").val();

        formData.IsOpenCouponReceiveLimit = isOpenCouponReceiveLimit;
        formData.CouponReceiveLimit = {};
        var couponReceiveLimitPara = {};
        couponReceiveLimitPara.MermberCardLevelIds = [];
        if (isOpenCouponReceiveLimit) {
            couponReceiveLimitPara.LimitType = couponReceiveLimitType;
            if (couponReceiveLimitType == 2) {               
                couponReceiveLimitPara.MermberCardLevelIds = memberCardIDList;
            }
        }
        formData.CouponReceiveLimit = couponReceiveLimitPara;


        if ($("#radShop").is(":checked") == true) {
            formData.JoinShopList = [];
            $(Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',')).each(function (index, item) {
                var JoinShop = {};
                JoinShop.ID = item;
                $(Edit.ShopList.data).each(function (index1, item0) {
                    if (item0.ID == item) {
                        JoinShop.Name = item0.Name;
                        JoinShop.Logo = item0.Logo;
                    }
                });
                formData.JoinShopList.push(JoinShop);
            });

        } else {
            formData.JoinMallUserIDList = [];
            $(Edit.MallUserIDList.substring(0, Edit.MallUserIDList.length - 1).split(',')).each(function (index, item) {
                var JoinMallUser = {};
                JoinMallUser.ID = item;
                $(Edit.MallUserList.data).each(function (index1, item0) {
                    if (item0.ID == item) {
                        JoinMallUser.UName = item0.Name;
                    }
                });
                formData.JoinMallUserIDList.push(JoinMallUser);
            });
        }
        /* 拼接选择券数据 */
        if (trList.length > 0) {
            var optCouponList = [];
            for (var i = 0; i < trList.length; i++) {
                var optCoupon = {};
                optCoupon.CardVoucherRuleID = $.trim(trList.eq(i).find('input[data-name="hidCVRID"]').val());//券ID
                optCoupon.CardVoucherRuleNO = $.trim(trList.eq(i).find('span[data-name="spCVRNO"]').html());//券编号
                optCoupon.CardVoucherRuleName = $.trim(trList.eq(i).find('span[data-name="spCVRName"]').html());//券名称
                optCoupon.Type = $.trim(trList.eq(i).find('input[data-name="hidType"]').val());//券类型
                optCoupon.StoreCount = $.trim(trList.eq(i).find('input[data-name="txtTFCount"]').val());//券投放量
                optCoupon.EPMaxGet = $.trim(trList.eq(i).find('input[data-name="txtEPGet"]').val());//券每人最多领取
                optCoupon.EPEDMaxGet = $.trim(trList.eq(i).find('input[data-name="txtEPEDGet"]').val()) || 0;//券每人每天最多领取
                optCoupon.EDMaxSend = $.trim(trList.eq(i).find('input[data-name="txtEDMaxSend"]').val());//每日最多发放
                optCouponList.push(optCoupon);
            }
        }
        formData.OptCouponList = optCouponList;
        var rqData = {
            strForm: JSON.stringify(formData)
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/catcoupon/CatCoupon/PostModify",
            success: function (res) {
                if (res) {
                    if (res.success == false) {
                        if (res.data != null) {
                            var str = "";
                            res.data.forEach(function (item) {
                                str += "<tr><td style='text-align:center'>" + item.CardVoucherRuleNO + "</td><td style='text-align:center'>" + item.CardVoucherRuleName + "</td><td style='text-align:center'>" + item.JoinShop.Name + "</td></tr>";
                            });
                            $("#tbList").html(str);
                            $('#divConfirm2').modal('show');
                        } else {
                            alert(res.mess);
                            $("#btn_Save").attr("disabled", false);
                        }
                    } else {
                        alert("保存成功！");
                        Edit.PutInInfoList = [];
                        window.location.href = Menu.sitePath + '/CatCoupon/List.html?__its=1&groupID=1&mallID=' + Menu.mallID;
                    }
                } else {
                }
            },
            error: function (res) {
            }
        });

    };

    /* 多券确认提交 */
    var moreCouponSureCommit = function () {
        //获取数据
        $("#btn_Save").attr("disabled", true);
        if ($("#radShop").is(":checked") == true && Edit.ShopIDList.length == 0) {
            alert("请选择商家");
            $("#btn_Save").attr("disabled", false);
            return;
        }
        if ($("#radMall").is(":checked") == true && Edit.MallUserIDList.length == 0) {
            alert("请选择项目用户");
            $("#btn_Save").attr("disabled", false);
            return;
        }
        if ($("#hidTr").val() == "11" || $("#tbodyTr").html().replace(/\s/g, "") == "") {
            alert("请先选择券");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        var isOpenCouponReceiveLimit = $("#isOpenCouponReceiveLimit").is(":checked");
        var couponReceiveLimitType = 1;
        if ($("#couponReceiveMember").is(":checked") == true) {
            couponReceiveLimitType = 1;
        }
        else if ($("#couponReceiveMemberCardLevel").is(":checked") == true) {
            couponReceiveLimitType = 2;
        }

        var memberCardIDList = [];
        if (isOpenCouponReceiveLimit && couponReceiveLimitType == 2) {
            $("#mallCardCheckboxDiv input[name='MallCardTypes']:checked").each(function (i, o) {
                memberCardIDList.push($(this).val());
            });
            if (memberCardIDList.length == 0) {
                ShowError("请选择会员卡类型");
                $("#btn_Save").attr("disabled", false);
                return;
            }
        }

        /* 判断投放量与每人最多领取量是否足够 */
        var trList = $("#tbSelCoupon tbody tr");
        if (trList.length > 0) {
            var isPass = true;
            for (var i = 0; i < trList.length; i++) {
                var tfCount = $.trim(trList.eq(i).find('input[data-name="txtTFCount"]').val());//投放
                var epCount = $.trim(trList.eq(i).find('input[data-name="txtEPGet"]').val());//每人最多领取
                var epedCount = $.trim(trList.eq(i).find('input[data-name="txtEPEDGet"]').val());//每人每日最多领取
                var kyCount = $.trim(trList.eq(i).find('input[data-name="hidkyCount"]').val());//可用库存
                if (tfCount == "" || tfCount == "0") {
                    isPass = false;
                    var err = "第" + (i + 1) + "行，投放库存为空或为0"
                    ShowError(err);
                    $("#btn_Save").attr("disabled", false);
                    return;
                } else if (epCount == "" || epCount == "0") {
                    isPass = false;
                    var err = "第" + (i + 1) + "行，每人最多领取为空或为0"
                    ShowError(err);
                    $("#btn_Save").attr("disabled", false);
                    return;
                }

                /* 投放量判断 如果选择的是商家 投放量则以商家个数倍增 */
                if ($("#radShop").is(":checked") == true) {
                    var arr = Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',');
                    if (Number(tfCount) * arr.length > Number(kyCount)) {
                        var err = "第" + (i + 1) + "行，商家数量*投放库存数量大于可用库存";
                        ShowError(err);
                        $("#btn_Save").attr("disabled", false);
                        return;
                    }
                } else {
                    if (Number(tfCount) > Number(kyCount)) {
                        var err = "第" + (i + 1) + "行，投放库存数量大于可用库存";
                        ShowError(err);
                        $("#btn_Save").attr("disabled", false);
                        return;
                    }
                }
            }
            if (!isPass) {
                return;
            }
        }

        /* 赋值相关数据 */
        var formData = $('#formInfo').serializeObject();
        formData.MallID = Menu.mallID;
        formData.AttributeType = $("#sel_Attribute").val();

        formData.IsOpenCouponReceiveLimit = isOpenCouponReceiveLimit;
        formData.CouponReceiveLimit = {};
        var couponReceiveLimitPara = {};
        couponReceiveLimitPara.MermberCardLevelIds = [];
        if (isOpenCouponReceiveLimit) {
            couponReceiveLimitPara.LimitType = couponReceiveLimitType;
            if (couponReceiveLimitType == 2) {
                couponReceiveLimitPara.MermberCardLevelIds = memberCardIDList;
            }
        }
        formData.CouponReceiveLimit = couponReceiveLimitPara;

        if ($("#radShop").is(":checked") == true) {
            formData.JoinShopList = [];
            $(Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',')).each(function (index, item) {
                var JoinShop = {};
                JoinShop.ID = item;
                $(Edit.ShopList.data).each(function (index1, item0) {
                    if (item0.ID == item) {
                        JoinShop.Name = item0.Name;
                        JoinShop.Logo = item0.Logo;
                    }
                });
                formData.JoinShopList.push(JoinShop);
            });

        } else {
            formData.JoinMallUserIDList = [];
            $(Edit.MallUserIDList.substring(0, Edit.MallUserIDList.length - 1).split(',')).each(function (index, item) {
                var JoinMallUser = {};
                JoinMallUser.ID = item;
                $(Edit.MallUserList.data).each(function (index1, item0) {
                    if (item0.ID == item) {
                        JoinMallUser.UName = item0.Name;
                    }
                });
                formData.JoinMallUserIDList.push(JoinMallUser);
            });
        }
        /* 拼接选择券数据 */
        if (trList.length > 0) {
            var optCouponList = [];
            for (var i = 0; i < trList.length; i++) {
                var optCoupon = {};
                optCoupon.CardVoucherRuleID = $.trim(trList.eq(i).find('input[data-name="hidCVRID"]').val());//券ID
                optCoupon.CardVoucherRuleNO = $.trim(trList.eq(i).find('span[data-name="spCVRNO"]').html());//券编号
                optCoupon.CardVoucherRuleName = $.trim(trList.eq(i).find('span[data-name="spCVRName"]').html());//券名称
                optCoupon.Type = $.trim(trList.eq(i).find('input[data-name="hidType"]').val());//券类型
                optCoupon.StoreCount = $.trim(trList.eq(i).find('input[data-name="txtTFCount"]').val());//券投放量
                optCoupon.EPMaxGet = $.trim(trList.eq(i).find('input[data-name="txtEPGet"]').val());//券每人最多领取
                optCoupon.EPEDMaxGet = $.trim(trList.eq(i).find('input[data-name="txtEPEDGet"]').val()) || 0;//券每人每天最多领取
                optCoupon.EDMaxSend = $.trim(trList.eq(i).find('input[data-name="txtEDMaxSend"]').val());//每日最多发放
                optCouponList.push(optCoupon);
            }
        }
        formData.OptCouponList = optCouponList;
        var rqData = {
            strForm: JSON.stringify(formData)
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/catcoupon/CatCoupon/PostShopModify",
            success: function (res) {
                if (res) {
                    if (res.success == false) {
                        if (res.data) {
                            var str = "";
                            res.data.forEach(function (item) {
                                str += "<tr><td style='text-align:center'>" + item.CardVoucherRuleNO + "</td><td style='text-align:center'>" + item.CardVoucherRuleName + "</td><td style='text-align:center'>" + item.JoinShop.Name + "</td></tr>";
                            });
                            $("#tbList").html(str);
                            $('#divConfirm2').modal('show');
                        } else {
                            alert(res.mess);
                            $("#btn_Save").attr("disabled", false);
                        }
                    } else {
                        alert("保存成功！");
                        Edit.PutInInfoList = [];
                        window.location.href = Menu.sitePath + '/CatCoupon/List.html?__its=1&groupID=1&mallID=' + Menu.mallID;
                    }
                } else {
                }
            },
            error: function (res) {
            }
        });

    };


    //提交
    var formCommit = function () {
        $("#btn_Save").attr("disabled", true);
        if ($("#radShop").is(":checked") == true && Edit.ShopIDList.length == 0) {
            alert("请选择商家");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        if ($("#radMall").is(":checked") == true && Edit.MallUserIDList.length == 0) {
            alert("请选择项目用户");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        if ($("#hidTr").val() == "11" || $("#tbodyTr").html().replace(/\s/g, "") == "") {
            alert("请先选择券");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        /* 判断投放量与每人最多领取量是否足够 */
        var trList = $("#tbSelCoupon tbody tr");
        if (trList.length > 0) {
            var isPass = true;
            for (var i = 0; i < trList.length; i++) {
                var tfCount = $.trim(trList.eq(i).find('input[data-name="txtTFCount"]').val());//投放
                var epCount = $.trim(trList.eq(i).find('input[data-name="txtEPGet"]').val());//每人最多领取
                var edepCount = $.trim(trList.eq(i).find('input[data-name="txtEPEDGet"]').val());//每人每日最多领取
                var kyCount = $.trim(trList.eq(i).find('input[data-name="hidkyCount"]').val());//可用库存
                if (tfCount == "" || tfCount == "0") {
                    isPass = false;
                    var err = "第" + (i + 1) + "行，投放库存为空或为0"
                    ShowError(err);
                    $("#btn_Save").attr("disabled", false);
                    return;
                } else if (epCount == "" || epCount == "0") {
                    isPass = false;
                    var err = "第" + (i + 1) + "行，每人最多领取为空或为0"
                    ShowError(err);
                    $("#btn_Save").attr("disabled", false);
                    return;
                }

                /* 投放量判断 如果选择的是商家 投放量则以商家个数倍增 */
                if ($("#radShop").is(":checked") == true) {
                    var arr = Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',');
                    if (Number(tfCount) * arr.length > Number(kyCount)) {
                        var err = "第" + (i + 1) + "行，商家数量*投放库存数量大于可用库存";
                        ShowError(err);
                        $("#btn_Save").attr("disabled", false);
                        return;
                    }
                } else {
                    if (Number(tfCount) > Number(kyCount)) {
                        var err = "第" + (i + 1) + "行，投放库存数量大于可用库存";
                        ShowError(err);
                        $("#btn_Save").attr("disabled", false);
                        return;
                    }
                }
            }
            if (!isPass) {
                return;
            }
        }

        //if ($("#txtTouFang").val() == "" || $("#txtTouFang").val() == "0") {
        //    alert("请输入投放量");
        //    $("#btn_Save").attr("disabled", false);
        //    return;
        //}

        //if ($("#txtEPMaxGet").val() == "" || $("#txtEPMaxGet").val() == "0") {
        //    alert("请输入每人最多领取量");
        //    $("#btn_Save").attr("disabled", false);
        //    return;
        //}

        ////判断剩余量是否足够
        //var _storeOverCount = $("#hidKYStore").val();
        ////投放
        //var _storeCount = $("#txtTouFang").val();

        ////选择商家
        //if ($("#radShop").is(":checked") == true) {
        //    var arr = Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',');
        //    if ((Number(_storeCount) * arr.length) > Number(_storeOverCount)) {
        //        alert("投放量不能大于可用库存");
        //        $("#btn_Save").attr("disabled", false);
        //        return;
        //    }
        //}

        //选择项目用户
        //else if ($("#radMall").is(":checked") == true) {
        //    if (Number(_storeCount) > Number(_storeOverCount)) {
        //        alert("投放量不能大于可用库存");
        //        $("#btn_Save").attr("disabled", false);
        //        return;
        //    }
        //}

        var initInfoForm = $('#formInfo');
        if (initInfoForm.validate().form()) {
            var formData = initInfoForm.serializeObject();
            formData.MallID = Menu.mallID;
            formData.CardVoucherRuleID = $("#hidCVRID").val();
            formData.CardVoucherRuleNO = $("#lblRuleNO").html();
            formData.CardVoucherRuleName = $("#lblRuleName").html();
            formData.AttributeType = $("#sel_Attribute").val();
            formData.Type = $("#hidCouponType").val();
            if (formData.Verification == 3) {
                formData.JoinShopList = [];
                $(Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',')).each(function (index, item) {
                    var JoinShop = {};
                    JoinShop.ID = item;
                    $(Edit.ShopList.data).each(function (index1, item0) {
                        if (item0.ID == item) {
                            JoinShop.Name = item0.Name;
                            JoinShop.Logo = item0.Logo;
                        }
                    });
                    formData.JoinShopList.push(JoinShop);
                });

            } else if (formData.Verification == 2) {
                formData.JoinMallUserIDList = [];
                $(Edit.MallUserIDList.substring(0, Edit.MallUserIDList.length - 1).split(',')).each(function (index, item) {
                    var JoinMallUser = {};
                    JoinMallUser.ID = item;
                    $(Edit.MallUserList.data).each(function (index1, item0) {
                        if (item0.ID == item) {
                            JoinMallUser.UName = item0.Name;
                        }
                    });
                    formData.JoinMallUserIDList.push(JoinMallUser);
                });
            }

            formData.StoreCount = $("#txtTouFang").val();
            formData.EPMaxGet = $("#txtEPMaxGet").val();

            var rqData = {
                couponFomr: JSON.stringify(formData)
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/catcoupon/CatCoupon/PostEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == false) {
                            if (res.data != null) {
                                var str = "";
                                res.data.forEach(function (item) {
                                    str += "<tr><td style='text-align:center'>" + item.CardVoucherRuleNO + "</td><td style='text-align:center'>" + item.CardVoucherRuleName + "</td><td style='text-align:center'>" + item.JoinShop.Name + "</td></tr>";
                                });
                                $("#tbList").html(str);
                                $('#divConfirm2').modal('show');
                            } else {
                                alert(res.mess);
                                $("#btn_Save").attr("disabled", false);
                            }
                        } else {
                            alert("保存成功！");
                            window.location.href = Menu.sitePath + '/CatCoupon/List.html?__its=1&groupID=1&mallID=' + Menu.mallID;
                        }
                    } else {
                    }
                },
                error: function (res) {
                }
            });

        }



    }

    //提交(商家重复确认提交)
    var formSureCommit = function () {
        $("#btn_Save").attr("disabled", true);
        if ($("#radShop").is(":checked") == true && Edit.ShopIDList.length == 0) {
            alert("请选择商家");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        if ($("#radMall").is(":checked") == true && Edit.MallUserIDList.length == 0) {
            alert("请选择项目用户");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        if ($("#tbodyTr").html().replace(/\s/g, "") == "") {
            alert("请先选择券");
            $("#btn_Save").attr("disabled", false);
            return;
        }
        if ($("#txtTouFang").val() == "" || $("#txtTouFang").val() == "0") {
            alert("请输入投放量");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        if ($("#txtEPMaxGet").val() == "" || $("#txtEPMaxGet").val() == "0") {
            alert("请输入每人最多领取量");
            $("#btn_Save").attr("disabled", false);
            return;
        }

        //判断剩余量是否足够
        var _storeOverCount = $("#hidKYStore").val();
        //投放
        var _storeCount = $("#txtTouFang").val();

        //选择商家
        if ($("#radShop").is(":checked") == true) {
            var arr = Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',');
            if ((Number(_storeCount) * arr.length) > Number(_storeOverCount)) {
                alert("投放量不能大于可用库存");
                $("#btn_Save").attr("disabled", false);
                return;
            }

        }//选择项目用户
        else if ($("#radMall").is(":checked") == true) {
            if (Number(_storeCount) > Number(_storeOverCount)) {
                alert("投放量不能大于可用库存");
                $("#btn_Save").attr("disabled", false);
                return;
            }
        }

        var initInfoForm = $('#formInfo');
        if (initInfoForm.validate().form()) {
            var formData = initInfoForm.serializeObject();
            formData.MallID = Menu.mallID;
            formData.CardVoucherRuleID = $("#hidCVRID").val();
            formData.CardVoucherRuleNO = $("#lblRuleNO").html();
            formData.CardVoucherRuleName = $("#lblRuleName").html();
            formData.AttributeType = $("#sel_Attribute").val();
            formData.Type = $("#hidCouponType").val();
            if (formData.Verification == 3) {
                formData.JoinShopList = [];
                $(Edit.ShopIDList.substring(0, Edit.ShopIDList.length - 1).split(',')).each(function (index, item) {
                    var JoinShop = {};
                    JoinShop.ID = item;
                    $(Edit.ShopList.data).each(function (index1, item0) {
                        if (item0.ID == item) {
                            JoinShop.Name = item0.Name;
                            JoinShop.Logo = item0.Logo;
                        }
                    });
                    formData.JoinShopList.push(JoinShop);
                });

            } else if (formData.Verification == 2) {
                formData.JoinMallUserIDList = [];
                $(Edit.MallUserIDList.substring(0, Edit.MallUserIDList.length - 1).split(',')).each(function (index, item) {
                    var JoinMallUser = {};
                    JoinMallUser.ID = item;
                    $(Edit.MallUserList.data).each(function (index1, item0) {
                        if (item0.ID == item) {
                            JoinMallUser.UName = item0.Name;
                        }
                    });
                    formData.JoinMallUserIDList.push(JoinMallUser);
                });
            }

            formData.StoreCount = $("#txtTouFang").val();
            formData.EPMaxGet = $("#txtEPMaxGet").val();

            var rqData = {
                couponFomr: JSON.stringify(formData)
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/catcoupon/CatCoupon/PostEdit1",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == false) {
                            if (res.data != null) {
                                var str = "";
                                res.data.forEach(function (item) {
                                    str += "<tr><td style='text-align:center'>" + item.CardVoucherRuleNO + "</td><td style='text-align:center'>" + item.CardVoucherRuleName + "</td><td style='text-align:center'>" + item.JoinShop.Name + "</td></tr>";
                                });
                                $("#tbList").html(str);
                                $('#divConfirm2').modal('show');
                            } else {
                                alert(res.mess);
                                $("#btn_Save").attr("disabled", false);
                            }
                        } else {
                            alert("保存成功！");
                            window.location.href = Menu.sitePath + '/CatCoupon/List.html?__its=1&groupID=1&mallId=' + Menu.mallID;
                        }
                    } else {
                    }
                },
                error: function (res) {
                }
            });

        }
    }

    /* 返回  */
    var btnReset = function () {
        window.location.href = Menu.sitePath + '/CatCoupon/List.html?groupID=1&mallID=' + Menu.mallID;
    }

    var handleForm = function () {

        $("#btnSearch").click(function () {
            btnSel();
        });

        $("#btn_Reset").click(function () {
            btnReset();
        })
        ///有重复数据时取消
        $("#btnCancel").click(function () {
            $("#btn_Save").attr("disabled", false);
        });

        radioSel();


        $("#openCouponReceiveLimitSwitch").change(function () {
            var open = $("#isOpenCouponReceiveLimit").is(":checked");
            if (open) {
                $("#radioCouponReceiveSel").show();
                if ($("#couponReceiveMemberCardLevel").is(":checked") == true) {
                    $("#mallCardCheckboxDiv").show();
                }
                else {
                    $("#mallCardCheckboxDiv").hide();
                }

            }
            else {
                $("#radioCouponReceiveSel").hide();
                $("#mallCardCheckboxDiv").hide();
            }
        });


        $("input:radio[name='CouponReceiveSel']").change(function () {
            var value = $(this).val();
            if (value == "2") {
                $("#mallCardCheckboxDiv").show();
            }
            else {
                $("#mallCardCheckboxDiv").hide();
            }
        });
    }

    var initData = function () {
        $.ajax({
            type: "GET",
            data: {
                mallId: Menu.mallID
            },
            url: "/api/catcoupon/CatCoupon/Edit",
            success: function (res) {
                if(res) {
                    var actionsContainer = document.getElementById('mallCardCheckboxDiv');
                    var template = document.getElementById('mallCardCheckboxDiv-actions-template').innerHTML;
                    actionsContainer.innerHTML = nunjucks.renderString(template, {
                        memberCardList: res.MemberCardList
                    });
                }
                
            },
            complete: function (res) {
                handleForm()
            }
        })
    }

    return {
        init: function () {
            initData()
            window.PositiveInteger = PositiveInteger;
        },
        EPMaxGetChange: EPMaxGetChange,
        DeleteCouponRule: DeleteCouponRule,
        radioSel: radioSel,
        btnSel: btnSel,
        getCouponEntity: getCouponEntity,
        delContent: delContent,
        formSureCommit: formSureCommit,
        moreCouponSureCommit: moreCouponSureCommit,
        showShopName: showShopName,
        formCommit: formCommit,
        moreCouponCommit: moreCouponCommit,
        PutInInfoList: PutInInfoList,
        //已选择商户ID集合
        ShopIDList: "",
        //商户集合
        ShopList: {},

        //已选择项目用户ID集合
        MallUserIDList: "",
        //项目用户集合
        MallUserList: {},

        //加载商户数据
        LoadShop: function (isAsync, JoinShopList) {
            //判断是否已经加载过商户数据
            var PostData = {};
            PostData.mallID = Menu.mallID;
            $.ajax({
                type: "Post",
                data: PostData,
                async: isAsync,//同步
                url: "/api/catcoupon/Service/GetShopList/",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        var html = "";
                        //是否选中
                        var isCheck = false;
                        Edit.ShopList = res;
                        //循环组装数据
                        $(Edit.ShopList.data2).each(function (index, item) {
                            html += "<optgroup label='" + item.ID + "' text='" + item.Name + "'>";
                            $(Edit.ShopList.data).each(function (index2, item2) {
                                if (item2.MCT.ID == item.ID) {
                                    //判断是否为修改时的初始化
                                    if (jQuery.isEmptyObject(JoinShopList)) {
                                        html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                                    } else {
                                        //判断当前商户是否为已经选择过的
                                        $(JoinShopList).each(function (index3, item3) {
                                            if (item3.ID == item2.ID) {
                                                isCheck = true;
                                            }
                                        });
                                        //判断当前商户是否需要设置为选中状态
                                        if (isCheck) {
                                            html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
                                            isCheck = false;
                                        } else {
                                            html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                                        }
                                    }
                                }
                            });
                            html += "</optgroup>";
                        });
                        $("#dll_Shop").html(html);
                        //初始化商户选择控件
                        $('#dll_Shop').multiSelect({
                            selectableOptgroup: true,
                            selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                            selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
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
                                //取得商户ID，存入集合
                                Edit.ShopIDList += t + ",";
                                //AwardInfo.ShopVerification();
                            },
                            afterDeselect: function (t) {
                                this.qs1.cache();
                                this.qs2.cache();
                                //取得商户ID，移出集合
                                Edit.ShopIDList = Edit.ShopIDList.replace(t + ",", "");
                            }
                        });
                    } else {
                        App.showTips("获取商户数据失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取商户数据失败");
                }
            });
        },


        LoadMallUser: function (isAsync, JoinMallUserList) {
            //判断是否已经加载过商户数据
            var PostData = {};
            PostData.mallID = Menu.mallID;
            $.ajax({
                type: "Post",
                data: PostData,
                async: isAsync,//同步
                url: "/api/catcoupon/Service/GetMallUserList/",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        var html = "";
                        //是否选中
                        var isCheck = false;
                        Edit.MallUserList = res;
                        //循环组装数据
                        //$(Edit.MallUserList.data2).each(function (index, item) {
                        html += "<optgroup label='" + Menu.mallID + "' text='项目'>";
                        $(Edit.MallUserList.data).each(function (index2, item2) {
                            //if (item2.MCT.ID == item.ID) {
                            //判断是否为修改时的初始化
                            if (jQuery.isEmptyObject(JoinMallUserList)) {
                                html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                            } else {
                                //判断当前商户是否为已经选择过的
                                $(JoinMallUserList).each(function (index3, item3) {
                                    if (item3.ID == item2.ID) {
                                        isCheck = true;
                                    }
                                });
                                //判断当前商户是否需要设置为选中状态
                                if (isCheck) {
                                    html += "<option value='" + item2.ID + "' selected>" + item2.Name + "</option>";
                                    isCheck = false;
                                } else {
                                    html += "<option value='" + item2.ID + "'>" + item2.Name + "</option>";
                                }
                            }
                            //}
                        });
                        html += "</optgroup>";
                        //});
                        $("#dll_MallUser").html(html);
                        //初始化商户选择控件
                        $('#dll_MallUser').multiSelect({
                            selectableOptgroup: true,
                            selectableHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
                            selectionHeader: "<input type='text' class='form-control' autocomplete='off' placeholder='请输入关键字搜索'>",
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
                                //取得商户ID，存入集合
                                Edit.MallUserIDList += t + ",";
                                //AwardInfo.ShopVerification();
                            },
                            afterDeselect: function (t) {
                                this.qs1.cache();
                                this.qs2.cache();
                                //取得商户ID，移出集合
                                Edit.MallUserIDList = Edit.MallUserIDList.replace(t + ",", "");
                            }
                        });
                    } else {
                        App.showTips("获取项目用户数据失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取项目用户数据失败");
                }
            });
        }

    }
}();