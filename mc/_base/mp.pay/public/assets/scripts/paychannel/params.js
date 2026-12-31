; (function () {
    //初始化基础事件
    var handForm = function () {
        $("#btnSave").click(saveParamsConfig);

        //新增参数配置
        $(document).delegate(".addParams", "click", function () {
            addParamsConfig("Add");
        });
        //删除配置
        $(document).delegate(".btnDelete", "click", function () {
            $(this).parents('tr').remove();
        });
    }

    //添加addParamsConfig
    var addParamsConfig = function (type) {
        var fieldsetHtml = "<tr>";
        fieldsetHtml += "<td style='text-align: center'><input type='text' data-name='paramsLabel' class='form-control' ></td>";
        fieldsetHtml += "<td style='text-align: center'><input type='text' data-name='paramsName' class='form-control' ></td>";
        fieldsetHtml += "<td style='text-align: center'><input type='text' data-name='paramsDesc' class='form-control' ></td>";

        fieldsetHtml += "<td style='text-align: center'><select class='form-control paramsSourceTypeSel'>";
        fieldsetHtml += "<option value='0'>请选择</option>";
        fieldsetHtml += "<option value='1'>文本框</option>";
        fieldsetHtml += "<option value='2'>证书文件</option>";
        fieldsetHtml += "<option value='3'>是否选项</option>";
        fieldsetHtml += "<option value='4'>带数据源的列表</option>";
        fieldsetHtml += "</select></td>";

        fieldsetHtml += "<td style='text-align: center'><select class='form-control paramsUseTypeSel'>";
        fieldsetHtml += "<option value='0'>请选择</option>";
        fieldsetHtml += "<option value='1'>普通</option>";
        fieldsetHtml += "<option value='2'>商户号</option>";
        fieldsetHtml += "<option value='3'>AppId</option>";
        fieldsetHtml += "</select></td>";

        fieldsetHtml += "<td style='text-align: center'>";
        fieldsetHtml += "<a href='javascript:void(0);' class='btn default btn-xs purple btnDelete'><i class='icon-remove'>删除</i></a>";
        fieldsetHtml += "</td></tr>";
        //初始化
        $("#tbParamsConfigList").append(fieldsetHtml);
    }

    //保存参数结构配置
    function saveParamsConfig() {
        var pageContent = $('#configtable');
        var data = {
            Id: $("#hidParamsConfigId").val(),
            ExcuteType: $("#excuteTypeSel").val(),
            Channel: $("#hidChannel").val(),
            ChannelEnum: $("#hidChannelEnum").val(),
            AccountParamsItems: []
        };

        var length = $("#tbParamsConfigList").find('tr').length;
        var operateParamsList = new Array();

        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var config = {};
                var obj = $("#tbParamsConfigList").find('tr').eq(i);

                var paramsLabel = obj.find('input[data-name="paramsLabel"]').val();
                if ($.inArray(paramsLabel, operateParamsList) >= 0) {

                    ShowError("标记" + paramsLabel + "存在多条记录，每个标记只能存在一条记录。");
                    return false;
                }
                //添加
                operateParamsList.push(paramsLabel);

                config.ParamsLabel = paramsLabel;
                config.ParamsName = obj.find('input[data-name="paramsName"]').val();
                config.ParamsDesc = obj.find('input[data-name="paramsDesc"]').val();
                config.ParamsUseType = obj.find('.paramsUseTypeSel').val();
                config.ParamsSourceType = obj.find('.paramsSourceTypeSel').val();
                if (config.ParamsLabel == "" || config.ParamsName == "" || config.ParamsDesc == "") {
                    ShowError("参数" + (i + 1) + "信息填写不完整,请填写完整后再保存");
                    return false;
                }
                data.AccountParamsItems.push(config);
            }
        }
        else {
            ShowError("参数" + (i + 1) + "信息填写不完整,请填写完整后再保存");
            return false;
        }
        App.blockUI(pageContent, false);
        $.ajax({
            data: data,
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/PayChannelApi/SaveChannelParams"),
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功！", 1000, function () {
                        location.href = mpGlobalUtils.createPageRoutePath("/PayChannel/List");
                    });
                    return false;
                }
                App.showTips(res.Message);
            },
            error: function (res) {
                App.showTips(res.Message);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        }); 
    }

    //获取参数配置
    function getParamsConfig() {
        var pageContent = $('#configtable');
        App.blockUI(pageContent, false);
        $.ajax({
            data: { ChannelId: App.getURLParameter("id")},
            type: "POST",
            url: mpGlobalUtils.createRequestPath("/api/PayChannelApi/GetChannelParams"),
            success: function (res) {
                if (res.Code == 1 && res.Data) {
                    var paramsConfig = res.Data;
                    var strHtml = doT.template($("#ChannelParamsTemplate").html())(paramsConfig);
                    $('#divParamsConfig').html(strHtml);
                }
            },
            error: function (res) {
                App.showTips(res.Message);
            },
            complete: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    window.params = {
        init: function () {
            handForm();
            getParamsConfig();
          
        },
        addParamsConfig: addParamsConfig,
        saveParamsConfig: saveParamsConfig,
        getParamsConfig: getParamsConfig
    };
})();