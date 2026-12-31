var shopList = function () {

    var invoiceConfig = {};
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            model: {
                MchId: $("#txt_MchId").val(),
                MallId: $("#mallId").val(),
                ShopName: $("#txt_shopName").val(),
                AccountType: $("#merchantAccountType").val(),
                OrgType: $("#orgType").val(),
                ApplyMentStatus: $("#applyMentStatus").val(),
                ShopId: $("#txt_shopId").val(),
                PayBusinessStatus: $("#txtPayBusinessStatus").val(),
                ShopStatus: $("#shopStatus").val(),
                ApplyChannel: $("#applyChannel").val()

            },
            jsFunc: "shopList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/ShopListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });

    }

    //修改支付业务状态弹框
    var editBusinessStatus = function (id, status, version) {
        var txtShow = "确认是否停用该支付账号业务，停用后该账号在任何其他业务均无法收款";
        if (status == 1) {
            txtShow = "确认是否启用该账号支付业务？";
            $("#txtStopWarn").hide();
        }
        else if (status == 2) {
            $("#txtStopWarn").show();
        }

        $('#hidBusinessAccountId').val(id);
        $('#hiddenStatus').val(status);
        $('#hiddenVersion').val(version);
        $("#editBusinessStatusLabel").text(txtShow);
        $("#divEditBusinessStatus").modal("show");
    }

    //修改支付业务状态
    var doEditBusinessStatus = function () {

        var shopAccountId = $('#hidBusinessAccountId').val();
        if (shopAccountId == "0" || shopAccountId == "") {
            $("#divEditBusinessStatus").modal("hide");
            ShowError("支付账号为空");
            return false;
        }
        var status = $('#hiddenStatus').val();
        var postData = {
            id: shopAccountId,
            status: status,
            initVersion: $('#hiddenVersion').val(),
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/DoChangeBusinessStatus",
            success: function (res) {
                if (res != null && res != "") {
                    $('#divEditBusinessStatus').modal('hide');
                    if (res.success) {
                        App.showTips("保存成功", 1500, function () {
                            getlist();
                        });
                    }
                    else {
                        ShowError(res.err);
                        getlist();
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });

    }



    //修改息费承担状态弹框
    var editMerchantFeeStatus = function (id, merchantFee, version) {

        if (id == "0" || id == "") {
            $("#divEditBusinessStatus").modal("hide");
            ShowError("支付账号为空");
            return false;
        }
        var txtShow = "确认由商户承担息费？";
        if (merchantFee == 1) {
            txtShow = "确认取消商户承担息费？";
        }
        $("#editMerchantFeeLabel").text(txtShow);
        $("#btnSureMerchantFeeStatus").attr("data-accountId", id);
        $("#btnSureMerchantFeeStatus").attr("data-version", version);
        $("#divEditMerchantFeeStatus").modal("show");
    }


    var doSetInterval = function () {

        //展示五秒钟后才能确认保存
        var okSeconds = 5;
        intervalId = setInterval(function () {
            okSeconds -= 1;
            if (okSeconds > 0) {
                $("#btnResetApplyMent").text("确定（" + okSeconds + "）");
            }
            else {
                $("#btnResetApplyMent").text("确定");
            }
            if (okSeconds <= 0) {
                $("#btnResetApplyMent").attr("disabled", false).removeClass("btn-gray").addClass("btn-primary");
                clearInterval(intervalId);
            }
        }, 1000);
    }

    var pageInit = function () {
        //经营者/法人证件类型
        idDocLoad();
        //结算信息加载
        AccountInfoLoad();
        //组织机构类型加载
        OrgInfoLoad();
    }


    //进件渠道加载
    var applyChannelLoad = function () {
        var channel = $('#applyChannel').val();
        if (channel == "1") {

            $('#orgType').select2('destroy').empty();
            $("#orgType").append("<option value=''> 请选择主体类型</option >");
            $("#orgType").append("<option value='10'> 小微商户</option >");
            $("#orgType").append("<option value='20'> 个体工商户</option >");
            $("#orgType").append("<option value='30'> 企业</option >");
            $("#orgType").append("<option value='40'> 党政、机关及事业单位</option >");
            $("#orgType").append("<option value='50'> 其他组织</option >");
            $("#orgType").show();


            $('#applyMentStatus').select2('destroy').empty();
            $("#applyMentStatus").append("<option value=''> 请选择进件状态</option >");
            $("#applyMentStatus").append("<option value='20'> 未进件</option >");
            $("#applyMentStatus").append("<option value='30'> 已申请进件</option >");
            $("#applyMentStatus").append("<option value='40'> 进件完成</option >");
            $("#applyMentStatus").show();
        }
        else if (channel == "") {
            $('#orgType').select2('destroy').empty();
            $("#orgType").append("<option value=''> 请选择主体类型</option >");
            $('#applyMentStatus').select2('destroy').empty();
            $("#applyMentStatus").append("<option value=''> 请选择进件状态</option >");
            //$("#orgType").hide();
            //$("#applyMentStatus").hide();

        }
        else {
            $('#orgType').select2('destroy').empty();
            $("#orgType").append("<option value=''> 请选择主体类型</option >");
            $("#orgType").append("<option value='2'> 个人</option >");
            $("#orgType").append("<option value='4'> 个体工商户</option >");
            $("#orgType").append("<option value='1'> 公司企业</option >");
            $("#orgType").append("<option value='8'> 事业单位</option >");
            $("#orgType").show();

            $('#applyMentStatus').select2('destroy').empty();
            $("#applyMentStatus").append("<option value=''> 请选择进件状态</option >");
            $("#applyMentStatus").append("<option value='20'> 未进件</option >");
            $("#applyMentStatus").append("<option value='30'> 已申请进件</option >");
            $("#applyMentStatus").append("<option value='40'> 进件完成</option >");
            $("#applyMentStatus").show();

        }
    }


    //跳转开票账号配置
    var goInvoiceAccountConfig = function () {

        var mallId = $("#mallId").val();
        if (mallId == "" || mallId == "0") {
            ShowError("支付账号所属商场有误");
            return false;
        }
        var invoiceAccountConfigUrl = $("#hiddenInvoiceCenterDomain").val() + "Config/List/?mallID=" + mallId + "&groupID=3";
        window.open(invoiceAccountConfigUrl);
    }


    // 弹出选择商户控件
    var initSelShopList = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.$SiteDomain_MP + "SelBusiness/Index?mallId=" + $('#mallId').val(),
            success: function (res) {
                $("#seller_Content").html(res);
                $("#btnConfirmSeller").html("确认");
                $("#btnConfirmSeller").attr("data-dismiss", "");
                App.unblockUI(pageContent);
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }


    // 弹框选择商户控件确认按钮
    $(document).delegate("#btnConfirmSeller", "click", function () {
        if (seller_shopIdList.length === 0) {
            App.showTips("请选择商户");
            return;
        }
        $('#seller_Modal').modal('hide');
        $("#overseaShopHref").text("已选择" + seller_shopIdList.length + "家商户，点击配置");
    })






    var handForm = function () {
        //$("#btnModel").click(function () {
        //    $('#myModal').modal({ backdrop: 'static' });
        //});


        //支付渠道变更
        $('#applyChannel').change(function () {
            applyChannelLoad();
        });


        //查询
        $("#btnSearch").click(function () {
            var mallId = $("#mallId").val();
            if (mallId == "0") {
                ShowError("请刷新页面，选择商场");
            }
            else {
                getlist();
            }
        });

        //进件工单列表
        $("#btnShopApplyMentOrders").click(function () {

            var mallId = $("#mallId").val();
            if (mallId == "" || mallId == "0") {
                ShowError("请刷新页面，选择商场");
                return false;
            }

            var linkUrl = "/PayAccount/ShopApplyMentOrders?mid=" + mallId;
            window.location.href = linkUrl;
        });


        //选择商场
        $("#btnConFirm").click(function () {
            var mallId = $("#mallId").val();
            if (mallId == "0") {
                ShowError("请选择所属商场");
            }
            else {
                $("#divMallForm").modal("hide");
                getlist();
            }
        });
        //进件记录
        $(document).delegate("a[name=history]", "click", function () {

            var mallId = $("#mallId").val();
            if (mallId == "" || mallId == "0") {
                ShowError("请刷新页面，选择商场");
                return false;
            }
            var accountId = $(this).attr("data-id");
            var linkUrl = "/PayAccount/ShopApplyMentOrders?mid=" + mallId + "&accountId=" + accountId;
            window.location.href = linkUrl;
        })

        //申请进件
        $(document).delegate("a[name=apply]", "click", function () {

            var mallId = $("#mallId").val();
            if (mallId == "" || mallId == "0") {
                ShowError("支付账号所属商场有误");
            }
            else {

                var accountId = $(this).attr("data-id");
                var type = $(this).attr("data-type");
                var postData = {
                    MallId: $("#mallId").val(),
                    ShopAccountId: accountId
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/CheckApplyPayAccount",
                    success: function (res) {
                        if (res != null) {
                            if (res.Code == 1) {
                                var d = res.Data;
                                //清空div
                                $("#applyPayAccountDiv").empty();

                                var isCanApply = true;

                                if (type == "1") {
                                    $("#hxShopAccountTitle").text("申请商户支付账号");
                                    $("#txtChannelContent").html("请选择需要发起申请的支付渠道，如果该商户此前通过申请已经成功在该支付渠道有当前有效的账号，在该账号失效前在该渠道不能重新申请。");
                                }
                                else if (type == "2") {
                                    $("#hxShopAccountTitle").text("申请商场支付账号");
                                    $("#txtChannelContent").html("请选择需要发起申请的支付渠道，以商场的名义申请支付账号。");
                                }
                                else if (type == "3") {
                                    $("#hxShopAccountTitle").text("申请猫酷平台支付账号");
                                    $("#txtChannelContent").html("请选择需要发起申请的支付渠道，以猫酷平台的名义申请支付账号。");
                                }

                                var channelListHtml = "<h4>微信电商收付通</h4>";
                                //数据数据集合中该条数据
                                var dataWx = d.find(function (item, index) {
                                    return item.ApplyChannel == 1;
                                });

                                if (!dataWx.IsCanApply) {

                                    isCanApply = false;

                                    channelListHtml += " &nbsp&nbsp<span style='color: red; '>" + dataWx.ErrMsg + "</span>";
                                    channelListHtml += "<div class='resetitem'>";
                                    channelListHtml += " <input style='margin-left: 0;' type='radio' class='channelRadioBox' name='applyPayAccountRadio' data-id='" + accountId + "' data-type='" + type + "' disabled='disabled' data-channel='1'  data-ApplyType='1' />新增收款账号</div>";
                                }
                                else {
                                    channelListHtml += "<div class='resetitem'>";
                                    channelListHtml += " <input style='margin-left: 0;' type='radio' class='channelRadioBox' name='applyPayAccountRadio' data-id='" + accountId + "'  data-type='" + type + "' data-channel='1'  data-ApplyType='1' />新增收款账号</div>";
                                }


                                //数据数据集合中该条数据
                                var dataWxbCircle = d.find(function (item, index) {
                                    return item.ApplyChannel == 6;
                                });
                                channelListHtml += "<h4>微信商圈收付通</h4>";

                                var circleCanApply = dataWxbCircle.IsCanApply;

                                if (!circleCanApply) {
                                    isCanApply = false;
                                    channelListHtml += " &nbsp&nbsp<span style='color: red; '>" + dataWxbCircle.ErrMsg + "</span>";
                                }


                                var circleHtml = "";

                                if (type == "2") {
                                    channelListHtml += "<div class='resetitem'>";
                                    if (circleCanApply) {
                                        channelListHtml += " <input style='margin-left: 0;' class='channelRadioBox'  type='radio' name='applyPayAccountRadio'  data-type='" + type + "' data-channel='6' data-ApplyType='1' data-id='" + accountId + "' />新增收款账号</div>";
                                    }
                                    else {
                                        channelListHtml += " <input style='margin-left: 0;' class='channelRadioBox' type='radio' name='applyPayAccountRadio'  data-type='" + type + "' disabled='disabled' data-channel='6' data-ApplyType='1' data-id='" + accountId + "' />新增收款账号</div>";
                                    }
                                }
                                channelListHtml += "<div class='resetitem'>";
                                if (circleCanApply) {
                                    channelListHtml += " <input style='margin-left: 0;' type='radio' class='channelRadioBox' name='applyPayAccountRadio'  data-type='" + type + "' data-channel='6' data-ApplyType='2' data-id='" + accountId + "'/>关联已有收款账号</div>";
                                }
                                else {
                                    channelListHtml += " <input style='margin-left: 0;' type='radio' class='channelRadioBox' name='applyPayAccountRadio'  data-type='" + type + "' data-channel='6' disabled='disabled' data-ApplyType='2' data-id='" + accountId + "' />关联已有收款账号</div>";
                                }


                                //数据数据集合中该条数据
                                var dataAppIn = d.find(function (item, index) {
                                    return item.ApplyChannel == 7;
                                });
                                channelListHtml += "<h4>通联支付</h4>";

                                var allInCanApply = dataAppIn.IsCanApply;

                                if (!allInCanApply) {
                                    isCanApply = false;
                                    channelListHtml += " <span style='color: red; '>" + dataAppIn.ErrMsg + "</span>";
                                }

                                channelListHtml += "<div class='resetitem'>";
                                if (allInCanApply) {
                                    channelListHtml += " <input style='margin-left: 0;' class='channelRadioBox'  type='radio' name='applyPayAccountRadio'  data-type='" + type + "' data-channel='7' data-ApplyType='1' data-id='" + accountId + "' />新增收款账号</div>";
                                }
                                else {
                                    channelListHtml += " <input style='margin-left: 0;' class='channelRadioBox' type='radio' name='applyPayAccountRadio'  data-type='" + type + "' disabled='disabled' data-channel='7' data-ApplyType='1' data-id='" + accountId + "' />新增收款账号</div>";
                                }


                                $("#applyPayAccountDiv").append(channelListHtml);
                                if (isCanApply == false) {
                                    $("#applyChannelHref").css({ 'background-color': 'gray' });
                                    $("#applyChannelHref").attr("disabled", true);
                                }
                                else {
                                    $("#applyChannelHref").css({ 'background-color': 'gray' });
                                    $("#applyChannelHref").attr("disabled", true);
                                }
                                $("#divApplyPayAccountDialog").modal("show");
                            }
                            else {
                                $("#applyChannelHref").css({ 'background-color': 'gray' });
                                $("#applyChannelHref").attr("disabled", true);
                                ShowError(res.Message);
                                return false;
                            }
                        }

                    },
                    error: function (res) {
                        $.uniform.update();
                        ShowError(res.Message);
                        return false;
                    }
                });
            }


        });


        //申请支付渠道
        $(".channelRadioBox").live("click", function () {

            var isDisabled = $(this).is(":disabled");
            if (!isDisabled) {
                $("#applyChannelHref").removeAttr("disabled");
                $("#applyChannelHref").css({ 'background-color': 'dodgerblue' });
                $(this).attr("checked", true);

                //账号类型
                var type = $(this).attr("data-type");

                //渠道
                var channel = $(this).attr("data-channel");
                //申请类型
                var applyType = $(this).attr("data-ApplyType");

                ////支付账号版本
                //var version = $(this).find("input[name='applyMentChannelRadios']").attr("data-verison");

                var mallId = $("#mallId").val();
                var accountId = $(this).attr("data-id");

                if (channel == "1") {
                    var linkUrl = "/PayAccount/ShopEdit?type=" + type + "&mid=" + mallId + "&accountId=" + accountId;
                    $("#applyChannelHref").attr("href", linkUrl);
                }
                else if (channel == "6") {

                    if (applyType == "2") {

                        $("#divApplyPayAccountDialog").modal("hide");

                        $("#btnSureRelatedAccount").attr("data-accountId", 0);

                        $("#inputRelateMchNo").val("");
                        $("#inputRelateMchName").val("");

                        $("#btnSureRelatedAccount").attr("data-accountId", accountId)

                        $("#btnSureRelatedAccount").attr("data-accountType", type)

                        if (type == "1") {

                            $("#hxRelatedAccountTitle").text("商户商圈收付通账号申请");
                        }
                        else if (type == "2") {
                            $("#hxRelatedAccountTitle").text("商场商圈收付通账号申请");
                        }
                        else if (type == "3") {
                            $("#hxRelatedAccountTitle").text("平台商圈收付通账号申请");
                        }
                        $("#divRelatedPayAccountDialog").modal("show");
                    }
                    else {
                        var linkUrl = "/PayAccount/ShopCircleEdit?type=" + type + "&mid=" + mallId + "&accountId=" + accountId;
                        $("#applyChannelHref").attr("href", linkUrl);
                    }
                }
                else {
                    $("#applyChannelHref").attr("href", "javascript:;");
                }
            }
        });



        //关联支付账号，确认
        $("#btnSureRelatedAccount").live("click", function () {
            var mchNo = $("#inputRelateMchNo").val();
            var mchName = $("#inputRelateMchName").val();

            var accountId = $("#btnSureRelatedAccount").attr("data-accountId")

            var mallId = $("#mallId").val();

            var type = $("#btnSureRelatedAccount").attr("data-accountType");
            if (mchNo == "" || mchName == "" || parseInt(mallId) <= 0 || parseInt(type) <= 0) {
                ShowError("请先填写相关账号信息。");
                return false;
            }
            else {
                var postData = {
                    AccountId: accountId,
                    MallId: parseInt(mallId),
                    AccountType: parseInt(type),
                    ReceiveType: 1,
                    MchNo: mchNo,
                    MchName: mchName
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/BindShareProfitReceiver",
                    success: function (res) {
                        if (res != null) {
                            if (res.success) {
                                $("#divRelatedPayAccountDialog").hide();
                                ShowError(res.err);
                                return true;
                            }
                            else {
                                ShowError(res.err);
                                return false;
                            }
                        }
                    },
                    error: function (res) {
                        ShowError(res.err);
                        return false;
                    }
                });
            }
        });

        //重置进件弹窗
        $(document).delegate("a[name=applyReset]", "click", function () {
            var accountId = $(this).attr("data-id");
            $("#btnResetApplyMent").attr("data-accountId", accountId);

            var postData = {
                shopAccountId: accountId
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/GetPayAccountChannelInfos",
                success: function (res) {
                    if (res != null) {
                        if (res.Code == 1 && res.Data != null && res.Data.length > 0) {
                            $("#btnResetApplyMent").attr("disabled", true).removeClass("btn-primary").addClass("btn-gray");
                            var dataList = res.Data
                            $("#applyChannelDiv").empty();
                            var channelListHtml = "<h4 style='padding-top: 0px;'>请选择需要重置进件的支付业务渠道</h4>";

                            for (var i = 0; i < res.Data.length; i++) {
                                var li = dataList[i];
                                $(".payAccountLabel").text("");
                                channelListHtml += "<div class='resetitem'>";
                                var channelDetail = "<ul class='radiolabel'>";
                                if (li.ApplyMentOrderId != "") {
                                    channelDetail += "<li class='orderIdLabel' style='text-align:left;'>进件工单：" + li.ApplyMentOrderId + "</li>";
                                }

                                var channelRadioHtml = "<div class='radiobox'><input style='margin-left:0;' type='radio' class='applyMentRadios' id='applyMenteRadio" + li.Channel + "' name='applyMentChannelRadios'  data-channel="
                                    + li.Channel + "' data-verison=" + li.Version + " />" + li.ChannelName + "</div>";

                                if (li.ApplyMentStatus == 40) {
                                    if (li.Balance <= 0) {
                                        channelDetail += "<li class='payAccountLabel' style='text-align:left;'>支付账号：" + li.MchId + "</li></ul></div>";
                                    }
                                    else {
                                        channelDetail += "<li class='payAccountLabel' style='text-align:left;'>支付账号：" + li.MchId +
                                            "（余额：<span style='color:red'>" + li.Balance + "元</span>）" + "</li></ul></div>";

                                        channelRadioHtml = "<div class='radiobox'><input style='margin-left:0;' type='radio' class='applyMentRadios' id='applyMenteRadio" + li.Channel + "' name='applyMentChannelRadios' disabled='disabled' data-channel="
                                            + li.Channel + "' data-verison=" + li.Version + " />" + li.ChannelName + "</div>";
                                    }
                                }
                                channelListHtml += channelRadioHtml + channelDetail;
                            }

                            channelListHtml += " <br /><p style='text-align:left;font-size:12px;color: #160c0c;'>注：请确认该支付渠道账号已提现，若账号有余额将无法重置</p>";


                            $("#applyChannelDiv").append(channelListHtml);

                            $("#btnResetApplyMent").attr("disabled", "disabled");
                            $("#btnResetApplyMent").text("确定");

                            $("#divResetDialog").modal("show");
                        }
                        else {
                            ShowError(res.Message);
                            return false;
                        }
                    }
                },
                error: function (res) {
                    $.uniform.update();
                    ShowError(res.Message);
                    return false;
                }
            });
        });

        //重置进件，单选支付渠道
        $(".radiobox").live("click", function () {

            $("#btnResetApplyMent").attr("data-channel", 0);
            var isDisabled = $(this).find("input[name='applyMentChannelRadios']").is(":disabled");
            if (!isDisabled) {
                $("#btnResetApplyMent").removeAttr("disabled");
                $("#btnResetApplyMent").removeClass("btn-gray").addClass("btn-primary");
                $(this).find("input[name='applyMentChannelRadios']").attr("checked", true);
                //渠道
                var channel = $(this).find("input[name='applyMentChannelRadios']").attr("data-channel");
                $("#btnResetApplyMent").attr("data-channel", channel);
                //支付账号版本
                var version = $(this).find("input[name='applyMentChannelRadios']").attr("data-verison");
                $("#btnResetApplyMent").attr("data-verison", parseInt(version));
            }
        });

        //重置进件,确认
        $("#btnResetApplyMent").live("click", function () {
            var item = $("input[name='applyMentChannelRadios']:checked");
            var len = item.length;
            if (len != 1) {
                ShowError("支付业务渠道选择异常");
                return false;
            }
            var shopAccountId = $(this).attr("data-accountId");
            var channel = $(this).attr("data-channel");
            var verison = $(this).attr("data-verison");
            if (shopAccountId == "0" || shopAccountId == "" || channel == "0" || channel == "" || parseInt(channel) <= 0) {
                ShowError("请选择需要重置进件的支付业务渠道");
                return false;
            }
            else {
                $("#divResetDialog").modal("hide");
                var postData = {
                    AccountId: shopAccountId,
                    Channel: parseInt(channel),
                    Verison: parseInt(verison)
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/DoResetApplyMent",
                    success: function (res) {
                        if (res != null) {
                            if (res.success) {
                                getlist();
                            }
                            else {
                                ShowError(res.Message);
                                return false;
                            }
                        }
                    },
                    error: function (res) {

                    }
                });
            }
        });

        //商户保证金设置变更
        $(".depositBaseRadiobox").click(function () {
            if ($(this).val() == 2) {
                $("#shopBaeDepositRadio").prop("checked", true);
                $("#inputPayShopBaseDeposit").val(0);
                $("#wxbShopBaseDepositDiv").show();
            }
            else {
                $("#MallBaseDepositRadio").prop("checked", true);
                $("#inputPayShopBaseDeposit").val(0);
                $("#wxbShopBaseDepositDiv").hide();
            }
        });


        //商户手续费设置变更
        $(".chargeBaseRadiobox").click(function () {
            if ($(this).val() == 2) {
                $("#shopBaseChargeRadio").prop("checked", true);
                $("#inputShopPayChargeRate").val(0);
                $("#wxbCircleShopBaseChargeDiv").show();
            }
            else {
                $("#MallBaseChargeRadio").prop("checked", true);
                $("#inputShopPayChargeRate").val(0);
                $("#wxbCircleShopBaseChargeDiv").hide();
            }
        });

        //白条息费设置变更
        $(".MerchantFeeBaseRadiobox").click(function () {
            if ($(this).val() == true) {
                $("#BaseMerchantRadio").prop("checked", true);
            }
            else {
                $("#BaeCustomerRadio").prop("checked", true);
            }
        });


        //商户渠道基础设置设置弹窗
        $(document).delegate("a[name=btnShopBaseConfig]", "click", function () {

            var accountId = $(this).attr("data-id");
            var version = $(this).attr("data-Version");
            var postData = {
                id: accountId
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/GetShopChannelBaseConfig",
                success: function (res) {
                    if (res != null && res.Code == 1 && res.Data != null) {
                        var d = res.Data;


                        //给accountId和Version版本赋值
                        $("#btnSureChannelBaseConfig").attr("data-accountId", accountId);
                        $("#btnSureChannelBaseConfig").attr("data-version", version);

                        if (d.JdaEnabled || d.WxbCircleEnabled || d.WxBusinessEnabled) {
                            $("#noChannelDiv").hide();
                        }
                        else {
                            $("#noChannelDiv").show();
                        }

                        //商场开启电商收付通
                        if (d.WxBusinessEnabled) {
                            if (d.DepositType == 2) {
                                $("#shopBaeDepositRadio").prop("checked", true);
                                $("#inputPayShopBaseDeposit").val(d.DepositAmount);
                                $("#wxbShopBaseDepositDiv").show();
                            }
                            else {
                                $("#MallBaseDepositRadio").prop("checked", true);
                                $("#inputPayShopBaseDeposit").val(0);
                                $("#wxbShopBaseDepositDiv").hide();
                            }
                            $("#wxbChannelBaseDiv").show();
                        }
                        else {
                            $("#wxbChannelBaseDiv").hide();
                        }

                        //商场开启商圈收付通
                        if (d.WxbCircleEnabled) {

                            $("#wxbCircleChannelBaseDiv").show();

                            if (d.ChargeType == 2) {
                                $("#shopBaseChargeRadio").prop("checked", true);
                                $("#inputShopPayChargeRate").val(d.CricleChargeRate);
                                $("#wxbCircleShopBaseChargeDiv").show();
                            }
                            else {
                                $("#MallBaseChargeRadio").prop("checked", true);
                                $("#inputShopPayChargeRate").val(0);
                                $("#wxbCircleShopBaseChargeDiv").hide();
                            }
                        }
                        else {
                            $("#wxbCircleChannelBaseDiv").hide();
                        }

                        //商场开启四方聚合
                        if (d.JdaEnabled) {

                            $("#jdaChannelBaseDiv").show();
                            if (d.MerchantFee == true) {
                                $("#BaseMerchantRadio").prop("checked", true);
                            }
                            else {
                                $("#BaeCustomerRadio").prop("checked", true);
                            }
                        }
                        else {
                            $("#jdaChannelBaseDiv").hide();
                        }
                        $.uniform.update();
                        $("#divShopPayChannelBaseDialog").modal("show");
                    }
                    else {
                        ShowError(res.Message);
                        return false;
                    }
                },
                error: function (res) {
                    ShowError(res.Message);
                    return false;
                }
            });

        });


        //商户支付渠道基础设置确认
        $("#btnSureChannelBaseConfig").live("click", function () {

            var accountId = $(this).attr("data-accountId");
            var version = $(this).attr("data-version");
            if (accountId == "" || accountId == "0" || version == "") {
                ShowError("支付账号所属商场有误");
                return false;
            }
            else {
                $("#divShopPayChannelBaseDialog").modal("hide");

                var depositType = $("input[name='baseDepositType']:checked").val();
                var chargeType = $("input[name='baseChargeType']:checked").val();
                var feeType = $("input[name='baseMerchantFeeType']:checked").val();

                var depositAmount = $("#inputPayShopBaseDeposit").val();
                if (depositType == 2 && (depositAmount == "" || parseInt(depositAmount) < 0)) {
                    ShowError("保证金金额设置有误");
                    return false;
                }

                var postData = {
                    AccountId: accountId,
                    DepositType: depositType == 2 ? depositType : 1,
                    DepositAmount: depositAmount,
                    ChargeType: chargeType == 2 ? chargeType : 1,
                    CricleChargeRate: $("#inputShopPayChargeRate").val(),
                    MerchantFee: feeType,
                    InitVersion: version,
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/DoEditShopChannelBaseConfig",
                    success: function (res) {
                        if (res != null && res.Code == 1) {
                            getlist();
                        }
                        else {
                            ShowError(res.err);
                            return false;
                        }
                    },
                    error: function (res) {
                        ShowError(res.err);
                        return false;
                    }
                });
            }
        });

        //点击查看渠道支付商户号
        $(document).delegate("a[name=checkHeLiMchIds]", "click", function () {

            $(".QrWxMch").html("");
            $(".QrAliMch").html("");
            $(".QrUmsMch").html("");
            $(".PosMch").html("");

            //账号Id
            var accountId = $(this).attr("data-id");
            var postData = {
                id: accountId
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/GetHeLiMchNums",
                success: function (res) {
                    if (res != null && res.Code == 1 && res.Data != null) {
                        var d = res.Data;

                        $(".QrWxMch").html(d.QrWxMchId);
                        $(".QrAliMch").html(d.QrAliMchId);
                        $(".QrUmsMch").html(d.QrUmsMchId);
                        $(".PosMch").html(d.PosMchId);
                        $("#divHeLiMchNums").modal("show");
                    }
                    else {
                        ShowError(res.Message);
                        return false;
                    }
                },
                error: function (res) {
                    ShowError(res.Message);
                    return false;
                }
            });
        });

        //商场支付渠道开票参数配置弹窗
        $("#invoiceParameterConfig").live("click", function () {
            $("#divInvoiceConfigDialog").modal("show");
        });

        //商户支付渠道开票参数配置确认
        $("#btnSureInvoiceConfig").live("click", function () {
            invoiceConfig = [];
            $("#divInvoiceConfigDialog").modal("hide");
        });

        //商户跨境支付商户境外主体信息配置弹窗
        $(document).delegate("a[name=btnWxOverseaBusiness]", "click", function () {

            var accountId = $(this).attr("data-id");
            var postData = {
                id: accountId
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/GetShopOverseaBusinessInfo",
                success: function (res) {
                    if (res != null && res.Code == 1 && res.Data != null) {
                        var d = res.Data;

                        $("#btnSureFundOverseaConfig").attr("data-MchId", accountId);

                        $("#inputPayeeId").val(d.PayeeId);
                        $("#selForeignCurrency").val(d.Currency);
                        $("#inputBusinessName").val(d.OverseaBusinessName);
                        $("#inputBusinessShopName").val(d.OverseaShopName);
                        $("#businessShopIdlabel").text(d.ShopId);
                        $.uniform.update();
                        $("#divFundOverseaConfigDialog").modal("show");
                    }
                    else {
                        $("#divFundOverseaConfigDialog").modal("hide");
                        ShowError(res.Message);

                        return false;
                    }
                },
                error: function (res) {
                    ShowError(res.Message);
                    return false;
                }
            });

        });


        //跨境支付商户境外主体信息配置确认
        $("#btnSureFundOverseaConfig").live("click", function () {

            var mchId = $(this).attr("data-MchId");
            if (mchId == "" || mchId == "0") {
                ShowError("支付账号所属商场有误");
                return false;
            }
            $("#divFundOverseaConfigDialog").modal("hide");
            //电商收付通
            var payeeId = $("#inputPayeeId").val();
            var overseaBusinessName = $("#inputBusinessName").val();
            var overseaShopName = $("#inputBusinessShopName").val();
            var currency = $("#selForeignCurrency").val();

            var postData = {
                MchId: mchId,
                Currency: currency,
                PayeeId: payeeId,
                OverseaShopName: overseaShopName,
                OverseaBusinessName: overseaBusinessName,
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: "/PayAccount/DoSaveShopOverseaBusinessInfo",
                success: function (res) {
                    if (res != null && res.Code == 1) {
                        getlist();
                    }
                    else {
                        ShowError(res.Message);
                        return false;
                    }
                },
                error: function (res) {
                    ShowError(res.err);
                    return false;
                }
            });

        });

        //跨境支付选中商户
        $("#overseaShopHref").click(function () {
            // 弹出选择商户控件
            initSelShopList();
        });


        //商场支付渠道管理弹窗
        $("#btnshopMallChannel").live("click", function () {

            $("#wxb_Enable").attr('checked', '');
            $("#jdAggregate_Enable").attr('checked', '');
            $("#wxbCircle_Enable").attr('checked', '');

            $('#divShopMallPayChannelDialog').find('make-switch').bootstrapSwitch('setState', false);

            $('#chargeSel').empty();
            $('#shopPaymentSel').empty();


            var mallId = $("#mallId").val();
            if (mallId == "" || mallId == "0") {
                ShowError("支付账号所属商场有误");
                return false;
            }
            else {
                var postData = {
                    id: mallId
                };

                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/GetMallShopChannelConfig",
                    success: function (res) {
                        if (res != null && res.Code == 1 && res.Data != null) {
                            var d = res.Data;
                            var wxPayNewData = d.WxPayNewConfig;
                            seller_shopIdList = [];
                            //电商收付通
                            if (wxPayNewData.Enabled) {
                                $("#wxb_Enable").attr('checked', 'checked');
                                $('#wxbSwitch').bootstrapSwitch('setState', true);
                                $("#wxbSwitch wxPayNewRow").show();

                                if (!$("#wxPayNewEnableStyle").hasClass('active')) {
                                    $("#wxPayNewEnableStyle").addClass('active');
                                }

                                $("#wxPayNewEnableStyle").text("已启用");
                                //资金出境相关
                                if (wxPayNewData.FundOverseaEnabled) {
                                    $("#wxbOversea_Enable").attr('checked', 'checked');
                                    $('#wxbOverseaSwitch').bootstrapSwitch('setState', true);
                                    var open = $("#wxbOversea_Enable").is(":checked");
                                    if (open)
                                        $(".overseaConfig").show();
                                    else {
                                        $(".overseaConfig").hide();
                                    }
                                }
                                else {
                                    $("#wxbOversea_Enable").attr('checked', '');
                                    $('#wxbOverseaSwitch').bootstrapSwitch('setState', false);
                                    $(".overseaConfig").hide();
                                }

                            }
                            else {
                                $("#wxb_Enable").attr('checked', '');
                                $("#wxbSwitch wxPayNewRow").hide();
                                $('#wxbSwitch').bootstrapSwitch('setState', false);
                                //资金出境相关
                                $("#wxbOversea_Enable").attr('checked', '');
                                $('#wxbOverseaSwitch').bootstrapSwitch('setState', false);
                                $(".overseaConfig").hide();

                                if ($("#wxPayNewEnableStyle").hasClass('active')) {
                                    $("#wxPayNewEnableStyle").removeClass('active');
                                }
                                $("#wxPayNewEnableStyle").text("未启用");
                            }

                            $("#inputPayMallDeposit").val(wxPayNewData.DepositAmount);

                            //电商收付通退款期限
                            if (parseFloat(wxPayNewData.RefundPeriod) <= 0) {
                                $("#inputWxbRefundPeriod").val("");
                            }
                            else {
                                $("#inputWxbRefundPeriod").val(wxPayNewData.RefundPeriod);
                            }

                            //已选中的商户
                            $.each(wxPayNewData.ShopIds, function (index, e) {
                                seller_shopIdList.push(parseInt(e));
                            });
                            $("#overseaShopHref").text("已选择" + seller_shopIdList.length + "家商户，点击配置");

                            //业务
                            var selectWxPayNewAppIdList = [];

                            $.each(wxPayNewData.AppIds, function (index, value) {
                                if ($.inArray(value, selectWxPayNewAppIdList) < 0) {
                                    selectWxPayNewAppIdList.push(value);
                                }
                            });
                            $("#wxPayNewAppListDiv").empty();
                            //添加业务选项
                            $.each(wxPayNewData.PlatformAppList, function (index, item) {
                                //选中得业务
                                if ($.inArray(item.AppId, selectWxPayNewAppIdList) >= 0) {
                                    $("#wxPayNewAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='wxPayNewAppIds' checked='checked' value=" + item.AppId + " />" + item.AppName + "</label>");
                                }
                                else {
                                    $("#wxPayNewAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='wxPayNewAppIds'  value=" + item.AppId + " />" + item.AppName + "</label>");

                                }
                            });

                            $("#wxPayNewOrgListDiv").empty();
                            //添加进件主体选项
                            $.each(wxPayNewData.OrgInfoList, function (index, item) {
                                if (item.IsSupport) {
                                    $("#wxPayNewOrgListDiv").append("<label class='applyOrglabel'><input type='checkbox' name='wxPayNewOrgIds' checked='checked' value=" + item.Id + " />" + item.Name + "</label>");
                                }
                                else {
                                    $("#wxPayNewOrgListDiv").append("<label class='applyOrglabel'><input type='checkbox' name='wxPayNewOrgIds'  value=" + item.Id + " />" + item.Name + "</label>");
                                }
                            });


                            var wxbCircleData = d.WxbCirclePayConfig;
                            //商圈收付通
                            if (wxbCircleData.Enabled) {
                                $("#wxbCircle_Enable").attr('checked', 'checked');
                                $('#wxbCircleSwitch').bootstrapSwitch('setState', true);
                                $("#wxbCircleSwitch").closest(".row").siblings().show();

                                if (!$("#wxbcEnableStyle").hasClass('active')) {
                                    $("#wxbcEnableStyle").addClass('active');
                                }
                                $("#wxbcEnableStyle").text("已启用");
                            }
                            else {
                                $("#wxbCircle_Enable").attr('checked', '');
                                $("#wxbCircleSwitch").closest(".row").siblings().hide();
                                $('#wxbCircleSwitch').bootstrapSwitch('setState', false);

                                if ($("#wxbcEnableStyle").hasClass('active')) {
                                    $("#wxbcEnableStyle").removeClass('active');
                                }
                                $("#wxbcEnableStyle").text("未启用");
                            }


                            //业务
                            var selectWxbCircleAppIdList = [];

                            $.each(wxbCircleData.AppIds, function (index, value) {
                                if ($.inArray(value, selectWxbCircleAppIdList) < 0) {
                                    selectWxbCircleAppIdList.push(value);
                                }
                            });
                            $("#wxbCircleeAppListDiv").empty();
                            //添加业务选项
                            $.each(wxbCircleData.PlatformAppList, function (index, item) {
                                //选中得业务
                                if ($.inArray(item.AppId, selectWxbCircleAppIdList) >= 0) {
                                    $("#wxbCircleeAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='wxbCircleAppIds' checked='checked' value=" + item.AppId + " />" + item.AppName + "</label>");
                                }
                                else {
                                    $("#wxbCircleeAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='wxbCircleAppIds'  value=" + item.AppId + " />" + item.AppName + "</label>");

                                }
                            });

                            //商圈收付通进件主体
                            $("#wxbCircleOrgListDiv").empty();
                            //添加进件主体
                            $.each(wxbCircleData.OrgInfoList, function (index, item) {
                                //选中得进件主体
                                if (item.IsSupport) {
                                    $("#wxbCircleOrgListDiv").append("<label class='applyOrglabel'><input type='checkbox' name='wxbCircleOrgIds' checked='checked' value=" + item.Id + " />" + item.Name + "</label>");
                                }
                                else {
                                    $("#wxbCircleOrgListDiv").append("<label class='applyOrglabel'><input type='checkbox' name='wxbCircleOrgIds'  value=" + item.Id + " />" + item.Name + "</label>");

                                }
                            });

                            //收款账号
                            $('#shopPaymentSel').empty();
                            $("#shopPaymentSel").prepend("<option value='' >请选择</option >");
                            $.each(wxbCircleData.PaymentAccounts, function (index, item) {

                                if (item.MchId == wxbCircleData.PaymentMchId) {
                                    $("#shopPaymentSel").append("<option value='" + item.MchId + "'data-mchno='" + item.MchNo + "' selected>" + item.MchNo + "</option >");
                                }
                                else {
                                    $("#shopPaymentSel").append("<option value='" + item.MchId + "'data-mchno='" + item.MchNo + "'>" + item.MchNo + "</option >");
                                }
                            });
                            //手续费账号
                            $('#chargeSel').empty();
                            $("#chargeSel").prepend("<option value='' >请选择</option >");
                            $.each(wxbCircleData.ChargeAccounts, function (index, item) {

                                if (item.MchId == wxbCircleData.ChargeMchId) {
                                    $("#chargeSel").append("<option value='" + item.MchId + "'data-mchno='" + item.MchNo + "' selected>" + item.MchNo + "</option >");
                                }
                                else {
                                    $("#chargeSel").append("<option value='" + item.MchId + "'data-mchno='" + item.MchNo + "'>" + item.MchNo + "</option >");
                                }
                            });

                            //交易手续费费率
                            $("#inputPayChargeRate").val(wxbCircleData.ChargeRate);

                            //开票参数配置
                            $("#inputInvoiceGoodsCode").val(wxbCircleData.GoodsCode);
                            $("#inputInvoiceGoodsName").val(wxbCircleData.GoodsName);
                            $("#inputInvoiceRate").val(wxbCircleData.Rate);
                            $("#inputInvoiceSpecs").val(wxbCircleData.Specs);
                            $("#inputInvoiceUnit").val(wxbCircleData.Unit);

                            if (parseFloat(wxbCircleData.RefundPeriod) <= 0) {
                                $("#inputRefundPeriod").val("");
                            }
                            else {
                                $("#inputRefundPeriod").val(wxbCircleData.RefundPeriod);
                            }
                            //开票按钮开启
                            if (wxbCircleData.InvoiceEnabled) {
                                $("#wxbcInvoice_Enable").attr('checked', 'checked');
                                $('#wxbcInvoiceSwitch').bootstrapSwitch('setState', true);
                                $("#invoiceConfigDiv").show();
                            }
                            else {
                                $("#wxbcInvoice_Enable").attr('checked', '');
                                $('#wxbcInvoiceSwitch').bootstrapSwitch('setState', false);
                                $("#invoiceConfigDiv").hide();
                            }

                            //费用承担方
                            if (wxbCircleData.PlatformBearFee) {
                                $("#platformFeelabel").text("平台承担");
                            }
                            else {
                                $("#platformFeelabel").text("商户承担");
                            }

                            var jdaData = d.JdAggregateConfig;
                            //聚合支付
                            if (jdaData.Enabled) {
                                $("#jdAggregate_Enable").attr('checked', 'checked');
                                $('#jdAggregateSwitch').bootstrapSwitch('setState', true);

                                $("#jdAggregateSwitch").closest(".row").siblings().show();

                                if (!$("#jdAggregateEnableStyle").hasClass('active')) {
                                    $("#jdAggregateEnableStyle").addClass('active');
                                }
                                $("#jdAggregateEnableStyle").text("已启用");
                            }
                            else {
                                $("#jdAggregate_Enable").attr('checked', '');
                                $('#jdAggregateSwitch').bootstrapSwitch('setState', false);

                                $("#jdAggregateSwitch").closest(".row").siblings().hide();

                                if ($("#jdAggregateEnableStyle").hasClass('active')) {
                                    $("#jdAggregateEnableStyle").removeClass('active');
                                }
                                $("#jdAggregateEnableStyle").text("未启用");

                            }

                            //业务
                            var selectJdAggregateAppIdList = [];

                            $.each(jdaData.AppIds, function (index, value) {
                                if ($.inArray(value, selectJdAggregateAppIdList) < 0) {
                                    selectJdAggregateAppIdList.push(value);
                                }
                            });
                            $("#jdAggregateAppListDiv").empty();
                            //添加业务选项
                            $.each(jdaData.PlatformAppList, function (index, item) {
                                //选中得业务
                                if ($.inArray(item.AppId, selectJdAggregateAppIdList) >= 0) {
                                    $("#jdAggregateAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='jdAggregateAppIds' checked='checked' value=" + item.AppId + " />" + item.AppName + "</label>");
                                }
                                else {
                                    $("#jdAggregateAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='jdAggregateAppIds'  value=" + item.AppId + " />" + item.AppName + "</label>");
                                }
                            });

                            //通联支付
                            var allInData = d.AllInPayConfig;
                            //聚合支付
                            if (allInData.Enabled) {
                                $("#allinpay_Enable").attr('checked', 'checked');
                                $('#allinpaySwitch').bootstrapSwitch('setState', true);

                                $("#allinpaySwitch").closest(".row").siblings().show();


                                $("#allinPayEnableStyle").text("已启用");
                            }
                            else {
                                $("#allinpay_Enable").attr('checked', '');
                                $('#allinpaySwitch').bootstrapSwitch('setState', false);

                                $("#jdAggregateSwitch").closest(".row").siblings().hide();


                                $("#allinPayEnableStyle").text("未启用");

                            }
                            $("#allInPayAccountConfigId").val(allInData.PayAccountConfigId);

                            $("#mallAllInSettlementAccountNo").val(allInData.MallAllInSettlementAccountNo);

                            $("#allInPaySubsidyAccountNo").val(allInData.SubsidyAccountNo);
                            $("#thirdOrgId").val(allInData.ThirdOrgId);
                            $("#allInPayRefundPeriod").val(allInData.RefundPeriod);
                            $("#allInPayShortestSharingPeriod").val(allInData.ShortestSharingPeriod);
                            $("#allInPayShortestCommissionPeriod").val(allInData.ShortestCommissionPeriod);
                            $("#allInPayShortestSubsidyPeriod").val(allInData.ShortestSubsidyPeriod);
                            $("#allInPayChargeRate").val(allInData.ChargeRate);

                            $("#allinpayAppListDiv").empty();
                            //添加业务选项
                            $.each(allInData.PlatformAppList, function (index, item) {
                                //选中得业务
                                if ($.inArray(item.AppId, allInData.AppIds) >= 0) {
                                    $("#allinpayAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='allInAppIds' checked='checked' value=" + item.AppId + " />" + item.AppName + "</label>");
                                }
                                else {
                                    $("#allinpayAppListDiv").append("<label class='shiyonglabel'><input type='checkbox' name='allInAppIds'  value=" + item.AppId + " />" + item.AppName + "</label>");
                                }
                            });
                            $("#allInPayAccountConfigId").empty();
                            $("#allInPayAccountConfigId").append('<option value="">请选择</option>');
                            $.each(allInData.PayAccountList, function (index, item) {
                                //选中得业务
                                if (allInData.PayAccountConfigId == item.Id) {
                                    $("#allInPayAccountConfigId").append('<option value="' + item.Id + '" selected>' + item.Name + '</option>');
                                }
                                else {
                                    $("#allInPayAccountConfigId").append('<option value="' + item.Id + '">' + item.Name + '</option>');
                                }
                            });

                            $("#divShopMallPayChannelDialog").modal("show");
                        }
                    },
                    error: function (res) {
                        ShowError(res.err);
                        return false;
                    }
                });
            }
        });

        //商场支付渠道变更
        $('.ds-sidebar .ds-sidebar-item').click(function () {
            var index = $(this).index();
            $(this).addClass('active').siblings().removeClass('active');
            $('.ds-config-list').find('.ds-config-item').eq(index).show().siblings().hide();
        })




        //商圈收付通统一收款账号变更
        $("#shopPaymentSel").change(function () {
            //验证电商收付通是否启用
            var open = $("#wxbCircle_Enable").is(":checked");
            if (open) {
                //手续费账号
                $('#chargeSel').empty();
                $("#chargeSel").prepend("<option value='' >请选择</option >");

                var mchNo = $(this).find("option:selected").attr("data-mchno");
                if (mchNo == "") {
                    ShowError("请先选择统一收款账号");
                    return false;
                }
                var postData = {
                    mallId: $("#mallId").val(),
                    type: 2,
                    mchNo: mchNo
                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/GetPaymentAccounts",
                    success: function (res) {
                        if (res != null && res.Code == 1 && res.Data != null && res.Data.length > 0) {
                            $.each(res.Data, function (index, item) {
                                $("#chargeSel").append("<option value='" + item.MchId + "'data-mchno='" + item.MchNo + "'>" + item.MchNo + "</option >");
                            });
                        }
                    },
                    error: function (res) {
                        ShowError(res.Message);
                        return false;
                    }
                });
            }
        });

        //电商收付通开通支付变更
        $("#wxbSwitch").change(function () {
            var open = $("#wxb_Enable").is(":checked");
            if (open) {
                $("#wxbSwitch").closest(".row").siblings().show();

                var overseaOpen = $("#wxbOversea_Enable").is(":checked");
                if (overseaOpen)
                    $(".overseaConfig").show();
                else {
                    $(".overseaConfig").hide();
                }

                if (!$("#wxPayNewEnableStyle").hasClass('active')) {
                    $("#wxPayNewEnableStyle").addClass('active');
                }
                $("#wxPayNewEnableStyle").text("已启用");
            }
            else {
                $("#wxbSwitch").closest(".row").siblings().hide();

                if ($("#wxPayNewEnableStyle").hasClass('active')) {
                    $("#wxPayNewEnableStyle").removeClass('active');
                }
                $("#wxPayNewEnableStyle").text("未启用");
            }
        });


        //电商收付通开通跨境支付变更
        $("#wxbOverseaSwitch").change(function () {
            var open = $("#wxbOversea_Enable").is(":checked");
            if (open)
                $(".overseaConfig").show();
            else {
                $(".overseaConfig").hide();
            }
        });


        //商圈收付通开通支付变更
        $("#wxbCircleSwitch").change(function () {
            var open = $("#wxbCircle_Enable").is(":checked");
            if (open) {
                $("#wxbCircleSwitch").closest(".row").siblings().show();

                if (!$("#wxbcEnableStyle").hasClass('active')) {
                    $("#wxbcEnableStyle").addClass('active');
                }
                $("#wxbcEnableStyle").text("已启用");
            }
            else {
                $("#wxbCircleSwitch").closest(".row").siblings().hide();

                if ($("#wxbcEnableStyle").hasClass('active')) {
                    $("#wxbcEnableStyle").removeClass('active');
                }
                $("#wxbcEnableStyle").text("未启用");
            }
        });
        //通联支付开通支付变更
        $("#allinpaySwitch").change(function () {
            var open = $("#allinpay_Enable").is(":checked");
            if (open) {
                $("#allinpaySwitch").closest(".row").siblings().show();

                if (!$("#allinPayEnableStyle").hasClass('active')) {
                    $("#allinPayEnableStyle").addClass('active');
                }
                $("#allinPayEnableStyle").text("已启用");
            }
            else {
                $("#allinpaySwitch").closest(".row").siblings().hide();

                if ($("#allinPayEnableStyle").hasClass('active')) {
                    $("#allinPayEnableStyle").removeClass('active');
                }
                $("#allinPayEnableStyle").text("未启用");
            }
        });

        //聚合开通支付变更
        $("#jdAggregateSwitch").change(function () {
            var open = $("#jdAggregate_Enable").is(":checked");
            if (open) {
                $("#jdAggregateSwitch").closest(".row").siblings().show();
                if (!$("#jdAggregateEnableStyle").hasClass('active')) {
                    $("#jdAggregateEnableStyle").addClass('active');
                }
                $("#jdAggregateEnableStyle").text("已启用");
            }
            else {
                $("#jdAggregateSwitch").closest(".row").siblings().hide();

                if ($("#jdAggregateEnableStyle").hasClass('active')) {
                    $("#jdAggregateEnableStyle").removeClass('active');
                }
                $("#jdAggregateEnableStyle").text("未启用");
            }
        });

        //开票按钮变更
        $("#wxbcInvoiceSwitch").change(function () {
            var open = $("#wxbcInvoice_Enable").is(":checked");
            if (open)
                $("#invoiceConfigDiv").show();
            else {
                $("#invoiceConfigDiv").hide();
            }
        });

        //商场支付渠道管理确认
        $("#btnSureMallPayChannel").live("click", function () {
            var mallId = $("#mallId").val();
            if (mallId == "" || mallId == "0") {
                ShowError("支付账号所属商场有误");
                return false;
            }
            else {

                //电商收付通
                var depositAmount = $("#inputPayMallDeposit").val();
                var wxPayNewEnabled = $("#wxb_Enable").is(":checked");


                //跨境支付相关
                var wxbRefundPeriod = $("#inputWxbRefundPeriod").val();
                //跨境支付
                var wxbOverseaEnabled = $("#wxbOversea_Enable").is(":checked");
                var wxbShopIds = [];
                $.each(seller_shopIdList, function (index, e) {
                    wxbShopIds.push(parseInt(e));
                })


                var wxPayNewAppIds = [];
                //进件类型
                var wxPayNewOrgIds = [];
                if (wxPayNewEnabled) {
                    if (depositAmount == "" || parseInt(depositAmount) < 0) {
                        ShowError("保证金金额设置有误");
                        return false;
                    }

                    $("input[name='wxPayNewAppIds']:checked").each(function (i, o) {
                        wxPayNewAppIds.push($(this).val());
                    });

                    //判断跨境支付是否开启
                    var allowFundOversea = $("#wxbOversea_Enable").is(":checked");
                    if (allowFundOversea) {
                        if (wxbRefundPeriod == "") {
                            ShowError("请先配置微信电商收付通交易完成后退款期限。");
                            return false;
                        }
                        if (parseFloat(wxbRefundPeriod) <= 0) {
                            ShowError("微信电商收付通交易完成后退款期限应大于0。");
                            return false;
                        }
                    }


                    $("input[name='wxPayNewOrgIds']:checked").each(function (i, o) {
                        wxPayNewOrgIds.push($(this).val());
                    });

                    if ($("input[name='wxPayNewOrgIds']:checked").length <= 0) {
                        ShowError("请先设置微信电商收付通进件主体类型。");
                        return false;
                    }

                }

                var wxbCircleEnabled = $("#wxbCircle_Enable").is(":checked");
                var cricleMchId = $("#shopPaymentSel").val();
                var cricleChargeMchId = $("#chargeSel").val();
                var cricleChargeRate = $("#inputPayChargeRate").val();


                //开票相关
                var cricleRefundPeriod = $("#inputRefundPeriod").val();
                var cricleInvoiceEnabled = $("#wxbcInvoice_Enable").is(":checked");
                var cricleInvoiceGoodsCode = $("#inputInvoiceGoodsCode").val();
                var cricleInvoiceGoodsName = $("#inputInvoiceGoodsName").val();
                var cricleInvoiceRate = $("#inputInvoiceRate").val();
                var cricleInvoiceSpecs = $("#inputInvoiceSpecs").val();
                var cricleInvoiceUnit = $("#inputInvoiceUnit").val();
                var cricleInvoiceClassificationCode = $("#inputInvoiceClassificationCode").val();


                var wxbCircleAppIds = [];
                //进件类型
                var wxbCircleOrgIds = [];

                if (wxbCircleEnabled) {
                    if (parseInt(cricleMchId) <= 0 || parseInt(cricleChargeMchId) <= 0) {
                        ShowError("请先设置微信商圈收付通相关配置。");
                        return false;
                    }
                    //判断开票是否开启
                    var openInvoice = $("#wxbcInvoice_Enable").is(":checked");
                    if (openInvoice) {
                        if (cricleRefundPeriod == "") {
                            ShowError("请先配置微信商圈收付通交易完成后退款期限。");
                            return false;
                        }
                        if (parseFloat(cricleRefundPeriod) <= 0) {
                            ShowError("微信商圈收付通交易完成后退款期限应大于0。");
                            return false;
                        }
                    }
                    else {
                        if (parseFloat(cricleRefundPeriod) == 0) {
                            ShowError("微信商圈收付通交易完成后退款期限应大于0。");
                            return false;
                        }
                    }
                    //适用业务
                    $("input[name='wxbCircleAppIds']:checked").each(function (i, o) {
                        wxbCircleAppIds.push($(this).val());
                    });

                    //进件主体
                    $("input[name='wxbCircleOrgIds']:checked").each(function (i, o) {
                        wxbCircleOrgIds.push($(this).val());
                    });

                    if ($("input[name='wxbCircleOrgIds']:checked").length <= 0) {
                        ShowError("请先设置微信商圈收付通进件主体类型。");
                        return false;
                    }

                }
                var jdAggregateEnabled = $("#jdAggregate_Enable").is(":checked");
                var jdaAppIds = [];
                if (jdAggregateEnabled) {
                    $("input[name='jdAggregateAppIds']:checked").each(function (i, o) {
                        jdaAppIds.push($(this).val());
                    });
                }
                var allInPayEnabled = $("#allinpay_Enable").is(":checked");
                var allInPayAccountConfigId = 0;
                var mallAllInSettlementAccountNo = "";
                var allInPaySubsidyAccountNo = "";
                var allInPayRefundPeriod = "";
                var allInPayShortestSharingPeriod = "";
                var allInPayShortestCommissionPeriod = "";
                var allInPayShortestSubsidyPeriod = "";
                var thirdOrgId = "";
                var chargeRate = "";


                var allInPayAppIds = [];
                if (allInPayEnabled) {
                    allInPayAccountConfigId = $("#allInPayAccountConfigId").val();
                    if (!allInPayAccountConfigId) {
                        ShowError("请先设置通联支付相关配置。");
                        return false;
                    }
                    thirdOrgId = $("#thirdOrgId").val();
                    if (!thirdOrgId) {
                        ShowError("请先设置商场在通联侧开通的机构号。");
                        return false;
                    }
                    mallAllInSettlementAccountNo = $("#mallAllInSettlementAccountNo").val();
                    if (!mallAllInSettlementAccountNo) {
                        ShowError("请先设置通联支付商场通联结算户。");
                        return false;
                    }
                    allInPaySubsidyAccountNo = $("#allInPaySubsidyAccountNo").val();
                    if (!allInPaySubsidyAccountNo) {
                        ShowError("请先设置通联支付补差账户。");
                        return false;
                    }
                    allInPayRefundPeriod = $("#allInPayRefundPeriod").val();
                    if (!allInPayRefundPeriod || parseFloat(allInPayRefundPeriod) <= 0) {
                        ShowError("请先设置通联支付交易完成后退款期限。");
                        return false;
                    }
                    allInPayShortestSharingPeriod = $("#allInPayShortestSharingPeriod").val();
                    if (!allInPayShortestSharingPeriod || parseFloat(allInPayShortestSharingPeriod) <= 0) {
                        ShowError("请先设置通联支付交易最短支付分账期限。");
                        return false;
                    }
                    allInPayShortestCommissionPeriod = $("#allInPayShortestCommissionPeriod").val();
                    if (!allInPayShortestCommissionPeriod || parseFloat(allInPayShortestCommissionPeriod) <= 0) {
                        ShowError("请先设置通联支付交易最短抽佣分账期限。");
                        return false;
                    }
                    allInPayShortestSubsidyPeriod = $("#allInPayShortestSubsidyPeriod").val();
                    if (!allInPayShortestSubsidyPeriod || parseFloat(allInPayShortestSubsidyPeriod) <= 0) {
                        ShowError("请先设置通联支付交易最短补差分账期限。");
                        return false;
                    }

                    if (parseFloat(allInPayRefundPeriod) > parseFloat(allInPayShortestSharingPeriod)) {
                        ShowError("通联支付交易最短支付分账期限需大于交易完成后退款期限。");
                        return false;
                    }
                    if (parseFloat(allInPayRefundPeriod) > parseFloat(allInPayShortestCommissionPeriod)) {
                        ShowError("通联支付交易最短抽佣分账期限需大于交易完成后退款期限。");
                        return false;
                    }
                    if (parseFloat(allInPayRefundPeriod) > parseFloat(allInPayShortestSubsidyPeriod)) {
                        ShowError("通联支付交易最短补差分账期限需大于交易完成后退款期限。");
                        return false;
                    }
                    if (parseFloat(allInPayShortestCommissionPeriod) < parseFloat(allInPayShortestSharingPeriod)) {
                        ShowError("通联支付交易最短抽佣分账期限需大于最短支付分账期限。");
                        return false;
                    }

                    if (parseFloat(allInPayShortestSharingPeriod) < parseFloat(allInPayShortestSubsidyPeriod)) {
                        ShowError("通联支付交易最短支付分账期限需大于最短补差分账期限。");
                        return false;
                    }
                    chargeRate = $("#allInPayChargeRate").val();
                    //适用业务
                    $("input[name='allInAppIds']:checked").each(function (i, o) {
                        allInPayAppIds.push($(this).val());
                    });
                }

                var postData = {
                    MallId: mallId,
                    WxPayNewEnabled: wxPayNewEnabled,
                    DepositAmount: depositAmount,
                    FundOverseaEnabled: wxbOverseaEnabled,
                    WxPayNewShopIds: wxbShopIds,
                    WxPayNewRefundPeriod: wxbRefundPeriod,

                    WxbCircleEnabled: wxbCircleEnabled,
                    CricleMchId: cricleMchId,
                    CricleChargeMchId: cricleChargeMchId,
                    CricleChargeRate: cricleChargeRate,

                    JdAggregateEnabled: jdAggregateEnabled,
                    JdaAppIds: jdaAppIds,
                    WxbCircleAppIds: wxbCircleAppIds,
                    WxPayNewAppIds: wxPayNewAppIds,
                    InvoiceEnabled: cricleInvoiceEnabled,
                    RefundPeriod: cricleRefundPeriod,
                    InvoiceGoodsCode: cricleInvoiceGoodsCode,
                    InvoiceGoodsName: cricleInvoiceGoodsName,
                    InvoiceRate: cricleInvoiceRate,
                    InvoiceSpecs: cricleInvoiceSpecs,
                    InvoiceUnit: cricleInvoiceUnit,
                    InvoiceClassificationCode: cricleInvoiceClassificationCode,
                    WxPayNewOrgIds: wxPayNewOrgIds,
                    WxbCircleOrgIds: wxbCircleOrgIds,

                    allInPayEnabled: allInPayEnabled,
                    allInPayAccountConfigId: allInPayAccountConfigId,
                    mallAllInSettlementAccountNo: mallAllInSettlementAccountNo,
                    allInPaySubsidyAccountNo: allInPaySubsidyAccountNo,
                    allInPayRefundPeriod: allInPayRefundPeriod,
                    allInPayShortestSharingPeriod: allInPayShortestSharingPeriod,
                    allInPayShortestCommissionPeriod: allInPayShortestCommissionPeriod,
                    allInPayShortestSubsidyPeriod: allInPayShortestSubsidyPeriod,
                    allInPayAppIds: allInPayAppIds,
                    thirdOrgId: thirdOrgId,
                    chargeRate: chargeRate

                };
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/PayAccount/DoShopMallChannelConfig",
                    success: function (res) {
                        if (res != null) {
                            if (res.success) {
                                $("#divShopMallPayChannelDialog").modal("hide");
                                setTimeout(function () {
                                    getlist();
                                }, 1000)
                            }
                            else {
                                ShowError(res.Message);
                                return false;
                            }
                        }
                    },
                    error: function (res) {

                    }
                });
            }
        });
    }

    //通联支付相关
    var allinPayConfig = {
        mallId: 0,
        shopAccountId: 0,
        channelMerchantNum: "",
        applyMentStatus: 20,
        isPost: false,
        type: 0
    }

    function allinPayDialog(shopAccountId, mchId, mentStatus) {
        allinPayConfig.shopAccountId = shopAccountId;
        allinPayConfig.channelMerchantNum = mchId;
        allinPayConfig.applyMentStatus = mentStatus == 0 ? 20 : mentStatus;
        if (mentStatus == 40) {
            $("#allinPay_Config_Enable").attr('checked', 'checked');
        } else {
            $("#allinPay_Config_Enable").attr('checked', false);
        }
        $('#aipSwitch').bootstrapSwitch('setState', mentStatus == 40);
        $("#inputAllinPayMchId").val(mchId);
        allinPayConfig.type = 0;
        $("#divAllinPayDialog").modal("show")
    }

    function btnSureAllinPayConfig() {
        allinPayConfig.mallId = $("#mallId").val();
        if (allinPayConfig.isPost) {
            ShowError("正在请求中...");
            return false;
        }
        allinPayConfig.channelMerchantNum = $("#inputAllinPayMchId").val();
        if (!allinPayConfig.channelMerchantNum) {
            ShowError("请输入通联支付商户号");
            return false;
        }
        allinPayConfig.isPost = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        allinPayConfig.applyMentStatus = $("#allinPay_Config_Enable").is(':checked') ? 40 : 20;
        $.ajax({
            type: "POST",
            data: allinPayConfig,
            url: "/PayAccount/ShopAllInPayConfig",
            success: function (res) {
                if (res != null) {
                    if (res.m == 1) {
                        getlist();
                        $("#divAllinPayDialog").modal("hide")
                    }
                    else {
                        ShowError(res.e);
                    }
                }
                App.unblockUI(pageContent);
                allinPayConfig.isPost = false;
            },
            error: function (res) {
                App.unblockUI(pageContent);
                allinPayConfig.isPost = false;
            }
        });
    }

    function allinPayBatchDialog() {
        var mallId = $("#mallId").val();
        $("#allin_tis").hide();
        $("#btnSureAllinPayConfigBatch").hide();
        $("#allInEnableCount").html("0");
        $("#allInUnEnableCount").html("0");
        $('#allIn_sel_fileName').text("");
        $('#input_allIn_file').replaceWith($('#input_allIn_file').val('').clone(true));

        $.ajax({
            type: "POST",
            data: {},
            url: "/PayAccount/CheckAllInAccount?mallId=" + mallId,
            success: function (res) {

                if (res.d == null) {
                    $("#divAllinPayBatchDialog").modal("show")
                    return;
                }
                $("#allInEnableCount").html(res.d.Item1);
                $("#allInUnEnableCount").html(res.d.Item2);
                $("#divAllinPayBatchDialog").modal("show")

            },
            error: function (res) {

            }
        });



    }

    function exportAllInShop() {
        window.open("/PayAccount/ExoprtAllInAccount?mallId=" + $("#mallId").val());
    }

    function importAllInShop() {
        $("#input_allIn_file").click();
    }

    function uploadFile() {
        var fileInput = $('#input_allIn_file')[0];
        if (fileInput.files.length === 0) return;
        var file = fileInput.files[0];
        var formData = new FormData();
        formData.append('file', file);
        var mallId = $("#mallId").val();
        formData["mallId"] = $("#mallId").val();
        xmlHttpPost('/PayAccount/CheckImportAllInShopData?mallId=' + mallId, formData, function (res) {
            if (res.m != 1) {
                ShowError(res.e);
                return false;
            }
            $("#allinShopCount").html(res.d.Item2);
            $("#haveAllInNoCount").html(res.d.Item1);
            $("#allin_tis").show();
            $("#btnSureAllinPayConfigBatch").show();
        })
    }

    var isBatchPost = false;

    function allInBatchConfig() {
        var fileInput = $('#input_allIn_file')[0];
        if (fileInput.files.length === 0) return;
        if (isBatchPost) {
            ShowError("正在处理请稍后");
            return false;
        }
        var file = fileInput.files[0];
        var formData = new FormData();
        formData.append('file', file);
        var mallId = $("#mallId").val();
        formData["mallId"] = $("#mallId").val();
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        isBatchPost = true;
        xmlHttpPost('/PayAccount/SaveAllInShopConfigBatch?mallId=' + mallId, formData, function (res) {
            isBatchPost = false;
            if (res.m != 1) {
                ShowError(res.e);
                return false;
            }
            App.unblockUI(pageContent);
            $("#divAllinPayBatchDialog").modal("hide")
            getlist();
        })

    }

    function xmlHttpPost(url, fromData, func) {
        var xhr = new XMLHttpRequest();

        // 配置请求类型、URL 以及是否异步处理
        xhr.open('post', url, true);

        // 设置请求完成后的回调函数
        xhr.onreadystatechange = function () {
            // readyState 为 4 表示请求已完成
            if (xhr.readyState === 4) {
                // status 为 200 表示请求成功
                if (xhr.status === 200) {
                    func(JSON.parse(xhr.responseText)); // 在控制台输出响应文本
                } else {
                    console.error('Error: ' + xhr.status); // 输出错误信息
                }
            }
        };

        // 发送请求
        xhr.send(fromData);
    }


    $("#applyChannelHref").click(function () {
        var that = $("#applyPayAccountDiv input[name='applyPayAccountRadio']:checked");
        //账号类型
        var type = $(that).attr("data-type");

        //渠道
        var channel = $(that).attr("data-channel");
        if (channel != 7) {
            return;
        }
        $("#allinPay_Config_Enable").attr('checked', false);
        $('#aipSwitch').bootstrapSwitch('setState', false);
        $("#inputAllinPayMchId").val("");
        allinPayConfig.type = type == 2 ? 1 : 2;
        //申请类型
        var applyType = $(that).attr("data-ApplyType");
        $("#divAllinPayDialog").modal("show");
        $("#divApplyPayAccountDialog").modal("hide");
    })

    return {
        init: function () {
            handForm();
            //getlist();
            $('#divMallForm').modal({ backdrop: 'static' });
            //$("#divMallForm").modal("show");
            $('.make-switch').bootstrapSwitch('setActive', true);//启用

            $('#input_allIn_file').change(function () {
                if ($(this).val()) {
                    $('#allIn_sel_fileName').text($(this).val().replace(/^.*[\\\/]/, ''));
                    uploadFile();
                }
            });
        },
        getlist: getlist,
        editBusinessStatus: editBusinessStatus,
        doEditBusinessStatus: doEditBusinessStatus,
        doSetInterval: doSetInterval,
        editMerchantFeeStatus: editMerchantFeeStatus,
        goInvoiceAccountConfig: goInvoiceAccountConfig,
        allinPayDialog: allinPayDialog,
        allinPayBatchDialog: allinPayBatchDialog,
        btnSureAllinPayConfig: btnSureAllinPayConfig,
        exportAllInShop: exportAllInShop,
        importAllInShop: importAllInShop,
        allInBatchConfig: allInBatchConfig,

    }
}()