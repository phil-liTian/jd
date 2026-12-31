var accountList = function () {
    //查询列表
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
            data: postData,
            url: "/PlatformAccount/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });

    }

    //添加AppIdConfig
    var addAppIdConfig = function (type) {

        var count = parseInt($("#appIdListdiv").find('.appIdConfig').length) + 1;
        var txtConfig = "<span class='configCount'>配置" + count + "</span> ";
        var fieldsetHtml = "<fieldset class='appIdConfig'><legend>" + txtConfig + " <button class='btnDelete' style='float: right; font-size: 14px;'>删除</button></legend>";
        fieldsetHtml += "<div class='row'><div class='col-md-12'><div class='form-group'><label class='control-label col-md-3'><span class='required'>*</span>";
        fieldsetHtml += "所属商场mallid：</label>";
        fieldsetHtml += "<div class='col-md-9'>";

        fieldsetHtml += "<select id='mallIdHidden" + count + "' class='form-control select2me mallId2' name='MallIds' multiple>";
        fieldsetHtml += $("#hiddenMallId").html();
        fieldsetHtml +="</select>";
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
        //初始化
        $("#btnAdd").before(fieldsetHtml);
        $("#mallIdHidden" + count).select2({
            placeholder: "请选择",
            allowClear: true
        });
    }



    //获待appId配置列表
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
            url: "/PlatformAccount/AppIdConfigListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#appIdListdiv').html(res);
                }
                else {
                    ShowError(res.Message);
                    return false;
                }

               
                $('.mallId2').select2({
                    placeholder: "请选择",
                    allowClear: true
                });
                //selectMallIdList = new Array();
                //var objArray = $("#appIdListdiv").find('.appIdConfig');
                //objArray.each(function () {
                //   $(this).find("select[name='MallIds'] option:selected").each(function () {
                //        var mid = $(this).val();
                //        if ($.inArray(mid, selectMallIdList) < 0) {
                //            selectMallIdList.push(mid);
                //        }
                //    })
                //})

            },
            error: function (res) {
                //alert("获取列表失败");
                ShowError(res.Message);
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
                $.ajax({
                    url: '/PlatformAccount/Remove/' + id,
                    type: 'post',
                    success: function (res) {
                        if (res.Code != 1) {
                            ShowError(res.err);
                        } else {
                            getlist();
                        }
                    }
                });
            }
        });
        $("#btnSearch").click(function () {
            getlist();
        });
        //新增appId配置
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

                //if (mallIdCount > 0) {
                //    var isExist = false;
                //    obj.find("select[name='MallIds'] option:selected").each(function () {
                //        var mid = $(this).val();
                //        if ($.inArray(mid, selectMallIdList) < 0) {
                //            selectMallIdList.push(mid);
                //        }
                //        else {
                //            isExist = true;
                //            return false;
                //        }
                //    })
                //}
                var appId = obj.find('input[data-name="appId"]').val();
                var paltFrom = obj.find('select[data-name="paltFrom"]').val();
                var appSecret = obj.find('input[data-name="appSecret"]').val();
                if (mallIdCount > 0 && paltFrom!="" && appId != "" && appSecret != "") {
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
        //删除绑定的appId配置
        $(document).delegate(".btnDelete", "click", function () {
            $(this).parents('.appIdConfig').remove();
            var objArray = $("#appIdListdiv").find('.appIdConfig');
            var count = 1;
        });


        //保存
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
                        ShowError("一个电商平台账号不能保存多个相同的商场");
                        return false;
                    }
                    config.MallIdList = mallIdList;
                    config.AppId = obj.find('input[data-name="appId"]').val();
                    config.PlatformType = obj.find('select[data-name="paltFrom"]').val();
                    config.AppSecret = obj.find('input[data-name="appSecret"]').val();

                    if (config.PlatformType==""||config.MallId == "" || config.AppId == "" || config.AppSecret == "") {

                        ShowError("配置" + (i + 1) + "信息填写不完整,请填写完整后再保存");
                        return false;
                    }
                    postData.BindAppIdConfigList.push(config);
                }

                if (!isExist) {
                    $.ajax({
                        url: '/PlatformAccount/DoBindAppIdConfigEdit/',
                        type: 'post',
                        data: postData,
                        success: function (res) {
                            if (res != null && res.Code == 1) {
                                $('#divShowAppIdConfig').modal('hide');
                                App.showTips("保存成功", 1500, function () {
                                    window.location.href = "/PlatformAccount/list";
                                });
                            }
                            else {
                                ShowError(res.Message);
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
}()