var accountAdd = function () {
    var serilizeAccountConfig = function (type) {
        var postData = {};
        postData.AccountName = $("#accountname").val();
        postData.AccountType = type;
        postData.createtime = $("#createtime").val();
        postData.CreateUserId = $("#creatUserId").val();
        postData.ruleid = $("#ruleId").val();
        postData.Creator = $("#creator").val();
        postData.ID = $("#accountId").val();
        postData.WxMpCert = $("textarea[name=wx_Certificate]").val();
        postData.WxOpenCert = $("textarea[name=wxopen_Certificate]").val();
        postData.UnionCert = $("textarea[name=union_cert]").val();
        postData.WxMinCert = $("textarea[name=wxmin_Certificate]").val();
        postData.ServiceAccountId = $("#serviceAccount").val();
        postData.MinServiceAccountId = $("#minserviceAccount").val();
        postData.JdCert = $("textarea[name=jd_Certificate]").val();
        postData.JdNoSecApiCert = $("textarea[name=jdnosec_ApiCertificate]").val();
        postData.JdNoSecAgreeMentCert = $("textarea[name=jdnosec_AgreementCert]").val();
        postData.JsbPrivateCert = $("textarea[name=jsb_Certificate]").val();
        postData.JsbBankPubCert = $("textarea[name=jsb_BankPubCert]").val();
        postData.InJoyWxMinPrivateCert = $("textarea[name=injoy_wxminprivatecert]").val();
        postData.InJoyWxMinPublicCert = $("textarea[name=injoy_wxminpubliccert]").val();
        postData.YsfMinPrivateCert = $("textarea[name=ysfminpay_cert]").val();
        postData.YsfMinMinPublicCert = $("textarea[name=ysfminpay_pubcert]").val();

        //通用渠道支付账号
        postData.CommonPayAccountList = [];
        var commonChannelAccounts = $(".commonChannelAccount");
        for (var i = 0; i < commonChannelAccounts.length; i++) {
            var commonPayAccount = {};
            var channelId = commonChannelAccounts.eq(i).find(".hidChannelId").val();
            commonPayAccount.ChannelId = channelId;
            commonPayAccount.ParamsItems = [];
            //获取渠道账号参数
            var fieldList = commonChannelAccounts.eq(i).find(".paramsfiled");
            for (var index = 0; index < fieldList.length; index++) {
                //参数配置
                var paramsConfig = {};
                var sourceType = fieldList.eq(index).attr("data-sourcetype");
                var paramsLabel = fieldList.eq(index).attr("data-paramslabel");
                var useType = fieldList.eq(index).attr("data-usetype");
                paramsConfig.ParamsSourceType = sourceType;
                paramsConfig.ParamsUseType = useType;
                paramsConfig.ParamsLabel = paramsLabel;
                //判断bool值
                if (sourceType == 3) {
                    paramsConfig.ParamsValue = fieldList.eq(index).is(':checked');
                }
                else {
                    paramsConfig.ParamsValue = fieldList.eq(index).val().trim();
                }
                //添加
                commonPayAccount.ParamsItems.push(paramsConfig);
            }
            postData.CommonPayAccountList.push(commonPayAccount);
        }


        switch (type) {
            //集团账号
            case "2":
            case "Project":
                postData.ProjectId = $("#projectid").val();
                break;
            case "3":
            case "Mall":
                postData.MallID = $("#mallId").val();
                break;
            case "4":
            case "MallApp":
                postData.MallID = $("#mallId").val();
                postData.AppId = $("#appId").val();
                break;
            case "5":
            case "Customer":
                postData.MallID = $("#mallId").val();
                postData.AppId = $("#appId").val();
                postData.Paramers = [];
                var values = $("input[name=Paramers]");
                for (var i = 0; i < values.length; i++) {
                    var param = {};
                    param.name = $(values[i]).data("id");
                    param.DisplayName = $(values[i]).data("name");
                    param.paramValue = $(values[i]).val();
                    postData.Paramers.push(param);
                }
                break;
        }
        postData.AccountGroup = accountGroup.serilizeAccount();
        return postData;
    }
    var validateForm = function (type) {
        if (!$('#formInfo').validate().form())
            return false;
        if ($("#accountname").val() == null || $("#accountname").val() == "") {
            alert("请输入账号名称");
            return false;
        }
        switch (type) {
            //集团账号
            case "2":
            case "Project":
                var project = $("#projectid").val();
                if (project == null || project == "") {
                    alert("请输入集团ID");
                    return false;
                }
                break;
            case "3":
            case "Mall":
                var mallID = $("#mallId").val();
                if (mallID == null || mallID == "0" || mallID == "") {
                    alert("请选择项目");
                    return false;
                } break;
            case "4":
            case "MallApp":
                var mallID = $("#mallId").val();
                if (mallID == null || mallID == "0" || mallID == "") {
                    alert("请选择项目");
                    return false;
                }
                var appid = $("#appId").val();
                if (appid == null || appid == "0" || appid == "") {
                    alert("请选择应用");
                    return false;
                } break;
            case "5":
            case "Customer":
                var mallID = $("#mallId").val();
                if (mallID == null || mallID == "0" || mallID == "") {
                    alert("请选择项目");
                    return false;
                }
                var appid = $("#appId").val();
                if (appid == null || appid == "0" || appid == "") {
                    alert("请选择应用");
                    return false;
                }
                var values = $("input[name=Paramers]");
                for (var i = 0; i < values.length; i++) {
                    var paramValue = $(values[i]).val();
                    if (paramValue == null || paramValue == "") {
                        alert("请输入路由参数值");
                        return false;
                    }
                }
        }

        if (!checkWeixinMinGroup()) {
            alert("微信小程序的Appid存在相同的！");
            return false;
        }
        if (!checkAlixinMinGroup()) {
            alert("支付宝小程序的Appid存在相同的！");
            return false;
        }
        return true;
    }

    //检查微信小程序支付方式配置，查看是否存在appid相同的
    var checkWeixinMinGroup = function () {
        var items = [];
        $("#wxminpay").find("input[name='wxmin_Appid']").each(function (i, item) { items.push($(item).val()) });
        var items = items.sort();
        for (var i = 1; i < items.length - 1; i++) {
            if (items[i] == items[i + 1]) {
                return false;
            }
        }
        return true;
    }

    //检查支付宝小程序支付方式配置，查看是否存在appid相同的
    var checkAlixinMinGroup = function () {
        var items = [];
        $("#aliminpay").find("input[name='zfbmin_Appid']").each(function (i, item) { items.push($(item).val()) });
        var items = items.sort();
        for (var i = 1; i < items.length - 1; i++) {
            if (items[i] == items[i + 1]) {
                return false;
            }
        }
        return true;
    }


    /**
     *  加载服务商号下拉控件
     * @param {any} pridid 父级 APPID
     * @param {any} serviceAccount 插件显示位置
     * @param {any} selectId select元素的ID，一个页面加载多个时用以区分
     */
    var getServiceAccount = function (pridid, serviceAccount, selectId) {
        $.ajax({
            method:'POST',
            url: mpGlobalUtils.createRequestPath('/ServiceAccount/ServiceAccountSelect?selectId=' + selectId),
            success: function (res) {
                var data = res.d || {};
                mpGlobalUtils.renderNjkTemplate({
                    containerId: serviceAccount,
                    templateId: 'service-account-select-template',
                    data: {
                        SelectId: data.SelectId || selectId, 
                        dataList: data.List || []
                    },
                });
                var prid = $("#" + pridid).val();
                if (prid) {
                    $("#" + serviceAccount).find("option[name='" + prid + "']").attr("selected", true);
                }
            }
        });
    };

    //新增同样的方法，适应小程序的修改 add by jiangzhiwei
    var getServiceAccountFunc = function (pridid, selectId, callback) {
        $.ajax({
            method:'POST',
            url: mpGlobalUtils.createRequestPath('/ServiceAccount/ServiceAccountSelect?selectId=' + selectId),
            success: function (res) {
                var data = res.d || {};
                var template = document.getElementById('service-account-select-template').innerHTML;
                var html = nunjucks.renderString(template, { SelectId: data.SelectId || selectId, dataList: data.List || [] });
                callback(html);
            }
        });
    };


    var showSubInfo = function () {
        $("#subTooltip").html('');
        $("#parTooltip").html('');
        if ($("#subAccount").val() == 0) {
            $("#parentInfo").hide();
            $("#subinfo").show();
            $("span[name=subname]").html("");
            $("#serviceAccountList").html('');
            $("#unSubAccountInfo").show();
            $("#subAccountInfo").hide();
        } else {
            $("#parentInfo").show();
            $("#subinfo").hide();
            $("span[name=subname]").html("子账号支付");
            getServiceAccount("pr_appid", "serviceAccountList", "serviceAccount");
            $("#unSubAccountInfo").hide();
            $("#subAccountInfo").show();
        }
    }
    var showminSubInfo = function () {
        var miniAccount = $(".wxminiAccount");
        for (let i = 0; i < miniAccount.length; i++) {
            //miniAccount[i].find();
            if ($(miniAccount[i]).find("#minsubAccount").val() == 0) {
                $(miniAccount[i]).find("#minparentInfo").hide();
                $(miniAccount[i]).find("#minsubinfo").show();
                $(miniAccount[i]).find("span[name=minsubname]").html("");
                $(miniAccount[i]).find("#wxminserviceAccountList").html('');
                $(miniAccount[i]).find("#minunSubAccountInfo").show();
                $(miniAccount[i]).find("#minsubAccountInfo").hide();
            } else {
                $(miniAccount[i]).find("#minparentInfo").show();
                $(miniAccount[i]).find("#minsubinfo").hide();
                $(miniAccount[i]).find("span[name=minsubname]").html("子账号支付");

                getServiceAccountFunc("minpr_appid", "minserviceAccount", function (res) {
                    $(miniAccount[i]).find("#wxminserviceAccountList").html(res);
                    var prid = $(miniAccount[i]).find("#minpr_appid").val();
                    if (prid) {
                        $(miniAccount[i]).find("#wxminserviceAccountList").find("option[name='" + prid + "']").attr("selected", true);
                    }
                });

                //getServiceAccount("minpr_appid", "wxminserviceAccountList", "minserviceAccount");
                $(miniAccount[i]).find("#minunSubAccountInfo").hide();
                $(miniAccount[i]).find("#minsubAccountInfo").show();
            }
        }
    }
    /*
    查看微信公众号是否授权给猫酷
    */
    var getIsAuthorized = function () {
        var appid = $("input[name=wx_Appid]").val();
        var isSub = $("#subAccount").val() == 1;
        if (!appid || appid == "") {
            var html = $("#authorFail").html();
            if (isSub) {
                $("#subTooltip").html(html);
                $("#parTooltip").html('');
            } else {
                $("#subTooltip").html('');
                $("#parTooltip").html(html);
            }
            return;
        }
        $.ajax({
            url: mpGlobalUtils.createRequestPath('/PayAccount/AuthorizeState?appid=' + appid),
            success: function (res) {
                if (res.m == 1) {
                    var html = '';
                    if (res.d.Message==='未授权') {
                        html = $("#authorFail").html();
                    } else {
                        html = $("#authorSuccess").html();
                    }
                    if (isSub) {
                        $("#subTooltip").html(html);
                        $("#parTooltip").html('');
                    } else {
                        $("#subTooltip").html('');
                        $("#parTooltip").html(html);
                    }
                } else {
                    alert(res.e);
                }
            }
        });
    }

    /*
  查看支付宝小程序appid是否授权给猫酷
  */
    var getAliMinIsAuthorized = function () {
        var aliMinAccounts = $(".aliMinAccount");
        for (var i = 1; i < aliMinAccounts.length; i++) {
            var mchAppId = $(".aliMinAccount").eq(i).find("select[name=zfbmin_MchAppid]").val() ? $(".aliMinAccount").eq(i).find("select[name=zfbmin_MchAppid]").val().trim() : '';
            if (!mchAppId || mchAppId == "") {
                var authHtml = $("#aliAuthorFail").html();
                $(aliMinAccounts[i]).find(".aliAuthTooltip").html(authHtml);
                continue;
            }
            var index= i;
            DoAliMinAuthorizedFun(index, mchAppId);
        }
    }

    var DoAliMinAuthorizedFun = function (j, mchAppId) {
        $.ajax({
            url: mpGlobalUtils.createRequestPath('/PayAccount/AliMinAuthorizeState?appid=' + mchAppId),
            success: function (res) {
                if (res.m == 1) {
                    var authHtml = '';
                    if (res.IsAuthorized) {
                        authHtml = $("#aliAuthorSuccess").html();
                    } else {
                        authHtml = $("#aliAuthorFail").html();
                    }
                    $(".aliMinAccount").eq(j).find(".aliAuthTooltip").html(authHtml);
                } else {
                    alert(res.Message);
                }
            }
        });
    }

    var validateAccountId = function (element) {
        $("#errorMsg").remove();
        //账号类型
        var accountType = $("#accountType").val();
        if (accountType != "3" && accountType != "Mall" && accountType != "4" && accountType != "MallApp")
            return;
        var mallid = $("#mallId").val();
        var appid = $("#appId").val();
        if (mallid == "0")
            return;
        if ((accountType == "4" || accountType == "MallApp") && appid == "0")
            return;
        $.ajax({
            url: mpGlobalUtils.createRequestPath('/PayAccount/ValidateAccountId'),
            data: { 'accountType': accountType, 'mallId': mallid, 'appid': appid },
            success: function (res) {
                if (res.m == 1) {
                    if (res.d.Exist) {
                        var html = '<span id="errorMsg" class="help-block" style="color:red">已存在账号，去 <a href="javascript:void(0);" data-href="/PayAccount/AddCustomerAccount?id=' + res.d.AccountId + '" style="color:blue">编辑</a></span>';
                        $(element).parent().append(html);
                    }
                } else {
                    alert(res.Message);
                }
            }
        });
    }

    //检查是否已经绑定uploadfive
    var checkUploadBind = function (item) {
        return item.parent(".uploadifive-button").length > 0
    }
    //获取支付宝小程序商户appid列表
    var GetAliMinAppidList = function () {
        //账号类型
        var mallId = $("#mallId").val();
        if (mallId != '') {

            $.ajax({
                url: mpGlobalUtils.createRequestPath('/PayAccount/GetAliMinAppIds'),
                data: { mallId: mallId },
                type: 'post',
                success: function (res) {

                    var strHtml = "";
                    strHtml += "<option value=''>请选择appId</option>";
                    if (res.m === 1 && res.d != null && res.d.AppIds != null) {
                        var data = res.d.AppIds;
                        for (var i = 0; i < data.length; i++) {
                            strHtml += "<option value='" + data[i] + "'>" + data[i] + "</option>";
                        }
                    }
                    $("select[name=zfbmin_MchAppid]").each(function (index) {
                        $(this).html(strHtml);
                    });
                }
            });

        }
    }


    //加载通用渠道证书文件初始化
    var commonChannelUploadFileInit = function () {

        $.ajax({
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/PayChannelApi/GetChannelCertList"),
            success: function (res) {
                if (res.Code == 1 && res.Data) {
                    var certFieldList = res.Data.ChannelCertlist || [];
                    for (var i = 0; i < certFieldList.length; i++) {
                        (function (i) {
                            var fileId = certFieldList[i].CommonCharacter + "_FileId";
                            var fileName = certFieldList[i].CommonCharacter + "_FileName";
                            var fileCert = certFieldList[i].CommonCharacter + "_FileCert";

                            if (!checkUploadBind($("#" + fileId))) {
                                App.uploadifile(fileId, "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                                    var sdata = $.parseJSON(data);
                                    $("#" + fileName).html(sdata.FileName);
                                    $("textarea[name='" + fileCert + "']").val(sdata.KeyContent);
                                });
                            }
                        })(i)
                    }
                }
                else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips(res.Message);
            },
            complete: function (res) {

            }
        });
    }



    //为上传文件添加时间
    var uploadFileInit = function () {

        if (!checkUploadBind($("#file_wx"))) {
            App.uploadifile("file_wx", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#wx_KeyFileName").html(sdata.d.FileName);
                $("textarea[name='wx_Certificate']").val(sdata.d.KeyContent);
            });
        }

        if (!checkUploadBind($("#file_wxopen"))) {
            App.uploadifile("file_wxopen", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#wxopen_KeyFileName").html(sdata.d.FileName);
                $("textarea[name='wxopen_Certificate']").val(sdata.d.KeyContent);
            });
        }

        if (!checkUploadBind($("#file_union"))) {
            App.uploadifile("file_union", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#union_KeyFileName").html(sdata.d.FileName);
                $("textarea[name='union_cert']").val(sdata.d.KeyContent);
            });
        }

        if (!checkUploadBind($("#file_jd"))) {
            App.uploadifile("file_jd", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#jd_KeyFileName").html(sdata.d.FileName);
                $("textarea[name='jd_Certificate']").val(sdata.d.KeyContent);
            });
        }

        //小程序
        var count = $(".file_wxmin").length;
        for (let i = 1; i < count; i++) {
            if (!checkUploadBind($("#" + "wxminpay .file_wxmin:eq(" + i + ")"))) {
                App.uploadifile("wxminpay .file_wxmin:eq(" + i + ")", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                    var sdata = $.parseJSON(data);
                    //$("#wxmin_KeyFileName").html(sdata.FileName);
                    $("textarea[name='wxmin_Certificate']:eq(" + i + ")").val(sdata.d.KeyContent);
                });
            }
        }

        if (!checkUploadBind($("#file_jdnosecapi"))) {
            App.uploadifile("file_jdnosecapi", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#jdnosec_ApiFileName").html(sdata.d.FileName);
                $("textarea[name='jdnosec_ApiCertificate']").val(sdata.d.KeyContent);
            });
        }

        if (!checkUploadBind($("#file_jdnosecagreement"))) {
            App.uploadifile("file_jdnosecagreement", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#jdnosec_AgreementFileName").html(sdata.d.FileName);
                $("textarea[name='jdnosec_AgreementCert']").val(sdata.d.KeyContent);
            });
        }
        if (!checkUploadBind($("#file_jsb"))) {
            App.uploadifile("file_jsb", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#jsb_KeyFileName").html(sdata.d.FileName);
                $("textarea[name='jsb_Certificate']").val(sdata.d.KeyContent);
            });
        }

        if (!checkUploadBind($("#file_ysfmin_Pri"))) {
            App.uploadifile("file_ysfmin_Pri", "上传证书文件", 90, 25, "file_certificates_queueID", App.UpLoadType.File, function (file, data) {
                var sdata = $.parseJSON(data);
                $("#ysfmin_PriKeyFileName").html(sdata.d.FileName);
                $("textarea[name='ysfminpay_cert']").val(sdata.d.KeyContent);
            });
        }
    }


    var handForm = function () {
        $("input[data-type=des]").each(function (i) {
            var len = 15 - $(this).val().length;
            if (len < 0)
                len = 0;
            $(this).next().children('span').text(len);
        });

        $(document).delegate("input[data-type=des]", 'keyup', function () {
            var len = 15 - $(this).val().length;
            if (len < 0)
                len = 0;
            $(this).next().children('span').text(len);
        });

        uploadFileInit();

        commonChannelUploadFileInit();

        $(document).delegate("#btnSave", 'click', function () {
            var type = $("#accountType").val();
            if (!validateForm(type))
                return;
            var postData = serilizeAccountConfig(type);
            $.ajax({
                url: mpGlobalUtils.createRequestPath('/PayAccount/Add'),
                type: 'post',
                data: JSON.stringify(postData),
                contentType: 'application/json',
                success: function (res) {
                    if (res != null && res.m == 1) {
                        $('#modal_tip_body').html("保存成功！");
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.href = mpGlobalUtils.createPageRoutePath('/PayAccount/List');
                        }, 2000);
                    }
                    else {
                        $('#modal_tip_body').html(res.Message);
                        $('#modal_tip').modal('show');
                    }
                }
            });
        });
        showSubInfo();
        showminSubInfo();
        $("#authorSuccess").hide();
        $("#authorFail").hide()
        $(document).delegate("#subAccount", 'change', function () {
            showSubInfo();
            getIsAuthorized();
        });
        $(document).find(".minsubAccount").live('change', function () {
            showminSubInfo();
            //getIsAuthorized();
        });
        getIsAuthorized();
        $(document).delegate("input[name=wx_Appid]", "blur", function () {
            getIsAuthorized();
        });
        $(document).delegate("input[name=wx_Appid]", "blur", function () {
            getIsAuthorized();
        });
        $(document).delegate('#mallId', 'change', function () {
            validateAccountId($(this));
            //获取支付宝小程序商户appid
            GetAliMinAppidList();
        });
        $(document).delegate('#appId', 'change', function () {
            validateAccountId($(this));
        });
        $(document).delegate('#alipayopen', 'click', function () {
            $("#myTab>li").removeClass('active');
            $("#aliopen").addClass('active');
            $(".tab-pane").removeClass('active');
            $("#alipayaccountopen").addClass('active');
        });
        $(document).delegate('#alipayaccounthref', 'click', function () {
            $("#myTab>li").removeClass('active');
            $("#ali").addClass('active');
            $(".tab-pane").removeClass('active');
            $("#alipayaccount").addClass('active');
        });
        //项目下拉框变更事件
        $(document).delegate("#mallId", 'change', function () {
            $.ajax({
                url: mpGlobalUtils.createRequestPath('/PayAccount/SpecialChannels'),
                data: { mallId: $("#mallId").val() },
                type: 'post',
                success: function (res) {
                    if (res.m === 1) {
                        var mallOwnChannelLentgh = $(".mallOwnChannel").length;
                        for (var i = 0; i < mallOwnChannelLentgh; i++) {
                            //获取支付枚举值
                            var channelEnum = $(".mallOwnChannel").eq(i).attr("data-channelenum");
                            if (res.d.indexOf(channelEnum) != -1) {
                                $(".mallOwnChannel").eq(i).show();
                            } else {
                                $(".mallOwnChannel").eq(i).hide();
                            }
                        }
                    } else {
                        $('#modal_tip_body').html(res.e);
                        $('#modal_tip').modal('show');
                    }
                }
            });
        });

        $('#btnRemovePapayIcon').click(function () {
            $("#imgPapayIcon").attr("src", $("#imgPapayIcon").attr("defaultSrc"));
            $("#papayIcon").val('');
        });
        $('#btnRemoveUmswxpayIcon').click(function () {
            $("#imgUmsIcon").attr("src", $("#imgUmsIcon").attr("defaultSrc"));
            $("#umswxpayIcon").val('');
        });

        //复制小程序账号信息
        $(".copyWxminAccount").click(function () {
            $(".wxminiAccount").parent().append($(".wxminiAccount").first().prop("outerHTML"));
            $(".wxminiAccount").last().show();
            uploadFileInit();
        });

        //小程序账号删除
        $(".removeWxminAccount").live("click", function () {
            if ($(".wxminiAccount").length < 3) {
                alert("只有一个微信小程序账号，不能删除！");
                return false;
            }
            if (confirm("确认删除吗？")) {
                $(this).closest(".wxminiAccount").remove();
            }
        });

        //复制支付宝小程序账号信息
        $(".copyAliminAccount").click(function () {
            $(".aliMinAccount").parent().append($(".aliMinAccount").first().prop("outerHTML"));
            $(".aliMinAccount").last().show();
        });

        //支付宝小程序账号删除
        $(".removeAliMinAccount").live("click", function () {
            if ($(".aliMinAccount").length < 2) {
                alert("只有一个支付宝小程序账号，不能删除！");
                return false;
            }
            if (confirm("确认删除吗？")) {
                $(this).closest(".aliMinAccount").remove();
            }
        });



        getAliMinIsAuthorized();


        //$('#btnRemoveAliIcon').click(function () {
        //    $("#imgAliIcon").attr("src", $("#imgAliIcon").attr("defaultSrc"));
        //    $("#aliIcon").val('');
        //});
        //$('#btnRemoveAliOpenIcon').click(function () {
        //    $("#imgAliOpenIcon").attr("src", $("#imgAliOpenIcon").attr("defaultSrc"));
        //    $("#aliOpenIcon").val('');
        //});
        //$('#btnRemoveWxIcon').click(function () {
        //    $("#imgWxIcon").attr("src", $("#imgWxIcon").attr("defaultSrc"));
        //    $("#wxIcon").val('');
        //});
        //$('#btnRemoveWxopenIcon').click(function () {
        //    $("#imgWxopenIcon").attr("src", $("#imgWxopenIcon").attr("defaultSrc"));
        //    $("#wxopenIcon").val('');
        //});
        //$('#btnRemoveUnionIcon').click(function () {
        //    $("#imgUnionIcon").attr("src", $("#imgUnionIcon").attr("defaultSrc"));
        //    $("#unionIcon").val('');
        //});
    }

    //加载上传图片信息738*410
    //var handleUploadifyAliIcon = function () {

    //     App.uploadifive("aliIconUploadify", "上传", 56, 25, "divQueueForUploadifyAliIcon", App.img_folder, App.UpLoadType.File, function () {
    //         if (arguments[3] != null && arguments[2] != null) {
    //             var resJSON = eval('(' + arguments[3] + ')');
    //             if (resJSON.err == '') {
    //                 var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
    //                 App.imgLoad(upUrl, function (pw, ph) {
    //                     if (pw != 100 && ph != 100)  {
    //                         ShowError('图片尺寸不符!');
    //                         return;
    //                     }
    //                     $("#imgAliIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
    //                     $("#aliIcon").val(App.img_folder + "/" + resJSON.filePath);
    //                     $('#aliIcon').attr("photowidth", pw).attr("photoheight", ph);
    //                 });
    //             }
    //             else {
    //                 window.alert(resJSON.err);
    //             }
    //         }
    //     });
    // }
    //var handleUploadifyAliOpenIcon = function () {

    //    App.uploadifive("aliOpenIconUploadify", "上传", 56, 25, "divQueueForUploadifyAliOpenIcon", App.img_folder, App.UpLoadType.File, function () {
    //        if (arguments[3] != null && arguments[2] != null) {
    //            var resJSON = eval('(' + arguments[3] + ')');
    //            if (resJSON.err == '') {
    //                var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
    //                App.imgLoad(upUrl, function (pw, ph) {
    //                    if (pw != 100 && ph != 100) {
    //                        ShowError('图片尺寸不符!');
    //                        return;
    //                    }
    //                    $("#imgAliOpenIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
    //                    $("#aliOpenIcon").val(App.img_folder + "/" + resJSON.filePath);
    //                    $('#aliOpenIcon').attr("photowidth", pw).attr("photoheight", ph);
    //                });
    //            }
    //            else {
    //                window.alert(resJSON.err);
    //            }
    //        }
    //    });
    //}
    //var handleUploadifyWxIcon = function () {

    //    App.uploadifive("wxIconUploadify", "上传", 56, 25, "divQueueForUploadifyWxIcon", App.img_folder, App.UpLoadType.File, function () {
    //        if (arguments[3] != null && arguments[2] != null) {
    //            var resJSON = eval('(' + arguments[3] + ')');
    //            if (resJSON.err == '') {
    //                var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
    //                App.imgLoad(upUrl, function (pw, ph) {
    //                    if (pw != 100 && ph != 100) {
    //                        ShowError('图片尺寸不符!');
    //                        return;
    //                    }
    //                    $("#imgWxIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
    //                    $("#wxIcon").val(App.img_folder + "/" + resJSON.filePath);
    //                    $('#wxIcon').attr("photowidth", pw).attr("photoheight", ph);
    //                });
    //            }
    //            else {
    //                window.alert(resJSON.err);
    //            }
    //        }
    //    });
    //}
    //var handleUploadifyWxopenIcon = function () {

    //    App.uploadifive("wxopenIconUploadify", "上传", 56, 25, "divQueueForUploadifyWxopenIcon", App.img_folder, App.UpLoadType.File, function () {
    //        if (arguments[3] != null && arguments[2] != null) {
    //            var resJSON = eval('(' + arguments[3] + ')');
    //            if (resJSON.err == '') {
    //                var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
    //                App.imgLoad(upUrl, function (pw, ph) {
    //                    if (pw != 100 && ph != 100) {
    //                        ShowError('图片尺寸不符!');
    //                        return;
    //                    }
    //                    $("#imgWxopenIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
    //                    $("#wxopenIcon").val(App.img_folder + "/" + resJSON.filePath);
    //                    $('#wxopenIcon').attr("photowidth", pw).attr("photoheight", ph);
    //                });
    //            }
    //            else {
    //                window.alert(resJSON.err);
    //            }
    //        }
    //    });
    //}
    var handleUploadifyUnionIcon = function () {
        App.uploadifive("umswxpayIconUploadify", "上传", 56, 25, "divQueueForUploadifyumswxpayIcon", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 100 && ph != 100) {
                            ShowError('图片尺寸不符!');
                            return;
                        }
                        $("#imgUmsIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#umswxpayIcon").val(App.img_folder + "/" + resJSON.filePath);
                        $('#umswxpayIcon').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    var handleUploadifyPapayIcon = function () {
        App.uploadifive("papayIconUploadify", "上传", 56, 25, "divQueueForUploadifyPapayIcon", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 100 && ph != 100) {
                            ShowError('图片尺寸不符!');
                            return;
                        }
                        $("#imgPapayIcon").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#papayIcon").val(App.img_folder + "/" + resJSON.filePath);
                        $('#papayIcon').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    //获取支付宝小程序appId
    $(document).delegate("select[name=zfbmin_MchAppid]", 'change', function () {
        var appid = $(this).val();
        var obj = $(this).parents(".row").siblings(".aliAuthTooltip");
        if (!appid || appid == "") {
            var authHtml = $("#aliAuthorFail").html();
            $(this).parents(".row").siblings(".aliAuthTooltip").html(authHtml);
            return;
        }
        var html = '';
        $.ajax({
            url: mpGlobalUtils.createRequestPath('/PayAccount/AliMinAuthorizeState?appid=' + appid),
            success: function (res) {
                if (res.m == 1) {
                    html = '';
                    if (res.d.IsAuthorized) {
                        html = $("#aliAuthorSuccess").html();
                    } else {
                        html = $("#aliAuthorFail").html();
                    }
                    obj.html(html);

                } else {
                    alert(res.Message);
                }
            }
        });

    });

    $(document).delegate("#appId", 'change', function () {
        $.ajax({
            url: mpGlobalUtils.createRequestPath('/PayAccount/GetRouteParamerList'),
            data: { appId: $("#appId").val() },
            type: 'post',
            success: function (res) {
                if (res.m === 1 && res.d != null) {
                    if (res.d.Paramers != null) {
                        var data = res.d.Paramers;
                        var strHtml = doT.template($("#ruteParamerListTemplate").html())(data);
                        $('#divParamers').html(strHtml);
                        $("#ruleId").val(res.d.RuleId);
                    }
                    else {
                        $('#divParamers').html("");
                    }
                } else {
                    $('#divParamers').html("");
                    ShowError(res.Message);
                    return;                 
                }
            }
        });
    });
 



    return {
        init: function () {
            handleUploadifyPapayIcon();
            handleUploadifyUnionIcon();
            handForm();
        },
        getIsAuthorized: getIsAuthorized,
    }
}()