var Edit = function () {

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
            Edit.LoadShop(null, false);
        }
        else if ($("#radMall").is(":checked") == true) {
            $("#lbltotalCount").html("<em class='font-color'>*</em>总投放量");
            $("#div_Shop").html(shopstr);
            $("#div_Mall").show();
            $("#div_Shop").hide();
            Edit.LoadMallUser(null, false);

        }
    }

    ///新增数据
    var btnSel = function () {
        $("#hxTitle").html("新增领取内容");
        GetCouponView($("#hidMallID").val());
    }

    //弹出奖励计划(卡券页面)
    var GetCouponView = function (mallid) {
        if ($("#hidTr").val() == "11") {
            $("#tbodyTr").html("");
        }
        if ($("#tbodyTr").html().replace(/\s/g, "") != "") {
            alert("只能添加一种券");
            return;
        } else {
            var pageContent = $('#divShowCardVoucher');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "Get",
                xhrFields: { withCredentials: true },
                url: Menu.siteUrl + "CVRuleTemp/SelCVRule/List?mallid=" + mallid,
                success: function (res) {
                    $("#divShowCardVoucher").html(res);
                    //var divConfirmF = $("#divConfirm").html();
                    //$("#divConfirm").remove();
                    //$("#divSelClose").html(divConfirmF);
                    //$('#divSelClose').attr('id', 'divConfirm');
                    App.unblockUI(pageContent);

                    $('#divcouponModel').modal('show');
                },
                error: function (res) {
                    App.showTips('加载数据失败!');
                    App.unblockUI(pageContent);
                }
            });

        }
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
        var prositiveStr = 'onkeyup="PositiveInteger(this.value) == true ? this.value = ' + ("''") + ' : this.value" onblur="    PositiveInteger(this.value) == true ? this.value =  ' + ("''") + ' : this.value"';

        var str = '<tr><td style="text-align:center;width:8%">' + selectedCoupon.TypeName + '</td><td style="text-align:center;width:10%"><label id="lblRuleNO">' + selectedCoupon.RuleNo + '</label></td><td style="text-align:center"><label id="lblRuleName">' + selectedCoupon.Name + '</label></td><td style="text-align:center;width:8%">' + selectedCoupon.StoreCount + '</td><td style="text-align:center;width:8%">' + selectedCoupon.StoreOverCount + '</td><td style="text-align:center;width:10%"><input id="txtTouFang" maxlength="9" type="text" ' + prositiveStr + ' /></td><td style="text-align:center;width:10%"><input id="txtEPMaxGet" maxlength="9" type="text" ' + prositiveStr + ' /></td><td style="text-align:center;width:10%">' + selectedCoupon.MallOrShopName;
        if (selectedCoupon.Verification == 3) {
            str = str + '<img src="' + Menu.siteUrl + 'assets/img/search.png" onclick="Edit.showShopName(' + shopstr + ')" />';
        }
        str = str + '</td><td style="text-align:center;width:10%">' + selectedCoupon.StatuName + '</td><td style="text-align:center;width:8%"><a class="btn btn-xs default black" onclick="Edit.delContent(this)"><i class="icon-trash"></i>删除</a></td></tr>';
        $("#hidCVRID").val(selectedCoupon.ID);
        $("#hidCouponType").val(selectedCoupon.Type);
        $("#hidKYStore").val(selectedCoupon.StoreOverCount);
        $("#tbodyTr").html(str);
        $("#divaddCoupon").hide();
        $('#divcouponModel').modal('hide');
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
            formData.MallID = $("#hidMallID").val();
            formData.CardVoucherRuleID = $("#hidCVRID").val();
            formData.CardVoucherRuleNO = $("#lblRuleNO").html();
            formData.CardVoucherRuleName = $("#lblRuleName").html();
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
                url: "/OfflineCoupon/PostEdit",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success == false) {
                            alert(res.mess);
                            $("#btn_Save").attr("disabled", false);
                        } else {
                            alert("保存成功！");
                            window.location.href = '/OfflineCoupon/DeliveryList?__its=1&groupID=1&mallID=' + $("#hidMallID").val();
                        }
                    } else {
                    }
                },
                error: function (res) {
                }
            });

        }
    }

    var btnReset = function () {
        window.location.href = '/OfflineCoupon/DeliveryList?groupID=1&mallID=' + $("#hidMallID").val();
    }

    var handleForm = function () {

        $("#btnSearch").click(function () {
            btnSel();
        });
        $("#btn_Reset").click(function () {
            btnReset();
        })

        radioSel();
    }

    return {
        init: function () {
            handleForm();
            window.PositiveInteger = PositiveInteger;
        },
        radioSel: radioSel,
        btnSel: btnSel,
        getCouponEntity: getCouponEntity,
        delContent: delContent,
        showShopName: showShopName,
        formCommit: formCommit,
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
            PostData.mid = $('#hidMallID').val();
            $.ajax({
                type: "Post",
                data: PostData,
                async: isAsync,//同步
                url: "/Service/GetShopList/",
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
            PostData.mid = $('#hidMallID').val();
            $.ajax({
                type: "Post",
                data: PostData,
                async: isAsync,//同步
                url: "/Service/GetMallUserList/",
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        var html = "";
                        //是否选中
                        var isCheck = false;
                        Edit.MallUserList = res;
                        //循环组装数据
                        //$(Edit.MallUserList.data2).each(function (index, item) {
                        html += "<optgroup label='" + $('#hidMallID').val() + "' text='项目'>";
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