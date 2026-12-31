var accountList = function () {

    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            model: {
                Account: $("#txt_account").val(),
                MallId: $("#mallId").val(),
                AppId: $("#txt_appid").val(),
                AccountName: $("#txt_accountName").val(),
                PlatformSubject: $("#subjectType").val(),
                Status: $("#accountStatus").val(),
                BusinessType: $("#businessType").val(),
            },
            jsFunc: "accountList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            url: mpGlobalUtils.createRequestPath("/PlatformAccount/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        dataList: res.d.List || []
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data
                    });
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "accountList.getlist({0})"
                    });
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var addAppIdConfig = function (type) {
        var count = parseInt($("#appIdListdiv").find('.appIdConfig').length) + 1;
        var txtConfig = "<span class='configCount'>配置" + count + "</span> ";
        var fieldsetHtml = "<fieldset class='appIdConfig'><legend>" + txtConfig + " <button class='btnDelete' style='float: right; font-size: 14px;'>删除</button></legend>";
        fieldsetHtml += "<div class='row'><div class='col-md-12'><div class='form-group'><label class='control-label col-md-3'><span class='required'>*</span>";
        fieldsetHtml += "所属项目mallid：</label>";
        fieldsetHtml += "<div class='col-md-9'>";

        fieldsetHtml += "<select id='mallIdHidden" + count + "' class='form-control select2me mallId2' name='MallIds' multiple>";
        fieldsetHtml += $("#hiddenMallId").html();
        fieldsetHtml += "</select>";
        fieldsetHtml += "</div></div></div></div>";

        fieldsetHtml += "<div class='row'><div class='col-md-12'><div class='form-group'><label class='control-label col-md-3'><span class='required'>*</span>";
        fieldsetHtml += "appId：</label>";
        fieldsetHtml += "<div class='col-md-9'>";
        fieldsetHtml += "<input data-name='appId' type='text'  class='form-control'>";
        fieldsetHtml += "</div></div></div></div>";

        fieldsetHtml += "<div class='row'><div class='col-md-12'><div class='form-group'><label class='control-label col-md-3'><span class='required'>*</span>";
        fieldsetHtml += "appId所属平台：</label>";
        fieldsetHtml += "<div class='col-md-9'>";
        fieldsetHtml += " <select data-name='paltFrom' class='form-control select2me required'>";
        fieldsetHtml += "<option value =''>请选择</option ><option value='1'>小程序</option></select>";
        fieldsetHtml += "</div></div></div></div>";

        fieldsetHtml += "<div class='row'><div class='col-md-12'><div class='form-group'><label class='control-label col-md-3'><span class='required'>*</span>";
        fieldsetHtml += "AppSecret：</label>";
        fieldsetHtml += "<div class='col-md-9'>";
        fieldsetHtml += "<input data-name='appSecret' type='text'  class='form-control'>";
        fieldsetHtml += "</div></div></div></div>";

        fieldsetHtml += "<div class='row'><div class='col-md-12'><div class='form-group'>";
        fieldsetHtml += "<div class='col-md-9'>";
        fieldsetHtml += "</div></div></div></div></fieldset>";
        $("#btnAdd").before(fieldsetHtml);
        $("#mallIdHidden" + count).select2({
            placeholder: "请选择",
            allowClear: true
        });
    }

    var getAppIdConfigList = function (id) {
        $('#divShowAppIdConfig').modal('show');
        $('#appIdListdiv').empty();
        var postData = {
            accountId: id
        };
        var pageContent = $('#appIdListdiv');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/PlatformAccount/AppIdConfigListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        AppIdConfigInfo: res.d.AppIdConfigInfo || {},
                        mallList: res.d.MallList || [],
                        AccountId: id
                    };
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'appIdListdiv',
                        templateId: 'appIdConfig-template',
                        data: data
                    });
                }

                $('.mallId2').select2({
                    placeholder: "请选择",
                    allowClear: true
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var handForm = function () {
        $("#btnModel").click(function () {
            $('#myModal').modal({ backdrop: 'static' });
        });
        $(document).delegate("a[name=del]", "click", function () {
            if (window.confirm("确定删除吗？")) {
                var id = $(this).data("id");
                var postData = {
                    id: id,
                }
                $.ajax({
                    url: mpGlobalUtils.createRequestPath('/PlatformAccount/Remove'),
                    data: JSON.stringify(postData),
                    type: 'post',
                    success: function (res) {
                        if (res.m !== 1) {
                            ShowError(res.e);
                        } else {
                            App.showTips("删除成功", 1500, function () {
                                getlist(1);
                            });
                        }
                    }
                });
            }
        });
        $("#btnSearch").click(function () {
            getlist();
        });
        $(document).delegate("#btnAdd", "click", function () {
            var objArray = $("#appIdListdiv").find('.appIdConfig');
            var count = objArray.length;
            if (count > 0) {
                if (count >= 20) {
                    ShowError("微信电商平台账号最多绑定20个");
                    return false;
                }
                var obj = $("#appIdListdiv").find('.appIdConfig').eq(parseInt(count) - 1);
                var mallIdCount = obj.find("select[name='MallIds'] option:selected").length;

                var appId = obj.find('input[data-name="appId"]').val();
                var paltFrom = obj.find('select[data-name="paltFrom"]').val();
                var appSecret = obj.find('input[data-name="appSecret"]').val();
                if (mallIdCount > 0 && paltFrom != "" && appId != "" && appSecret != "") {
                    addAppIdConfig("add");
                    $("#appIdListCount").val(parseInt(count) + 1);
                }
                else {
                    ShowError("请先把配置填写完整再新增");
                    return false;
                }
            }
            else {
                addAppIdConfig("add");
            }
        });
        $(document).delegate(".btnDelete", "click", function () {
            $(this).parents('.appIdConfig').remove();
        });

        $(document).delegate("#btnSave", "click", function () {
            var postData = {};
            postData.accountId = $("#hidAccountId").val();
            var length = $("#appIdListdiv").find('.appIdConfig').length;
            postData.BindAppIdConfigList = [];
            var selectMallIdList = new Array();

            var isExist = false;
            if (length > 0) {
                for (var i = 0; i < length; i++) {
                    var config = {};
                    var obj = $("#appIdListdiv").find('.appIdConfig').eq(i);
                    var mallIdList = [];
                    obj.find("select[name='MallIds'] option:selected").each(function () {
                        var mid = $(this).val();
                        if ($.inArray(mid, mallIdList) < 0) {
                            mallIdList.push(mid);
                        }
                        if ($.inArray(mid, selectMallIdList) < 0) {
                            selectMallIdList.push(mid);
                        }
                        else {
                            isExist = true;
                            return false;
                        }
                    })
                    if (isExist) {
                        ShowError("一个电商平台账号不能保存多个相同的项目");
                        return false;
                    }
                    config.MallIdList = mallIdList;
                    config.AppId = obj.find('input[data-name="appId"]').val();
                    config.PlatformType = obj.find('select[data-name="paltFrom"]').val();
                    config.AppSecret = obj.find('input[data-name="appSecret"]').val();

                    if (config.PlatformType == "" || config.MallId == "" || config.AppId == "" || config.AppSecret == "") {
                        ShowError("配置" + (i + 1) + "信息填写不完整,请填写完整后再保存");
                        return false;
                    }
                    postData.BindAppIdConfigList.push(config);
                }

                if (!isExist) {
                    $.ajax({
                        url: mpGlobalUtils.createRequestPath('/PlatformAccount/DoBindAppIdConfigEdit'),
                        type: 'post',
                        data: postData,
                        success: function (res) {
                            if (res.m === 1) {
                                $('#divShowAppIdConfig').modal('hide');
                                App.showTips("保存成功", 1500, function () {
                                    window.location.href = mpGlobalUtils.createPageRoutePath('/PlatformAccount/List');
                                });
                            }
                            else {
                                ShowError(res.e || '保存失败');
                            }
                        }
                    });
                }
            }
            else {
                ShowError("请添加配置信息");
            }
        });
    }

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist,
        getAppIdConfigList: getAppIdConfigList,
        addAppIdConfig: addAppIdConfig
    }
}();
