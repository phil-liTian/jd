var Edit = function () {

    // 添加一行
    var addConfig = function () {
        if ($("#MallID").val() == "") {
            App.showTips('请先选择项目');
            return false;
        }
        var rowHtml = "<tr>";
        rowHtml += "<td>";
        rowHtml += "<input name=\"KeyArgs\" type=\"text\"  class=\"form-control\" data-id=\"\" value=\"\">";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<input name=\"ValueArgs\" type=\"text\"  class=\"form-control\"  value=\"\">";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<input name=\"DescriptionArgs\" type=\"text\"  class=\"form-control\" data-isnew=\"1\"  value=\"\">";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<button onclick=\"Edit.removeConfig(this)\" class=\"btn btn-danger\" >删除</button>";
        rowHtml += "</td>";
        rowHtml += "</tr>";

        $("#configRows").append(rowHtml)

    }

    // 删除一行
    var removeConfig = function (target) {
        $(target).parents("tr").remove();
    }

    var saveConfig = function () {
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);
        var rows = $("#configRows tr");
        if (rows.length == 0) {
            App.unblockUI(pageContent);
            App.showTips('未添加有效的配置信息');
            return false;
        }
        var mallid = $("#MallID").val();
        var mallName = $("#MallID").find("option:selected").data("mn");

        var saveObj = [];
        var keyArr = [];
        $.each(rows, function (i, item) {
            var keyCol = $(item).find("[name='KeyArgs']");
            var ConfigKey = $.trim($(keyCol).val());
            var id = $(keyCol).data("id");
            var valueCol = $(item).find("[name='ValueArgs']");
            var ConfigValue = $.trim($(valueCol).val());
            var descCol = $(item).find("[name='DescriptionArgs']");
            var Description = $(descCol).val();

            if (ConfigKey == "") {
                saveObj = [];
                App.unblockUI(pageContent);
                App.showTips('第' + (i + 1) + '行未添加有效的配置信息');
                return false;
            }

            if ($.inArray(ConfigKey, keyArr) != -1) {
                saveObj = [];
                App.unblockUI(pageContent);
                App.showTips('存在相同的配置项名称, 请检查..');
                return false;
            }

            if (descCol.attr("data-isnew") == "1") {
                if ($.trim(Description) == "") {
                    saveObj = [];
                    App.unblockUI(pageContent);
                    App.showTips('配置描述不能为空');
                    return false;
                }
            }
            keyArr.push(ConfigKey);
            saveObj.push({ ID: id, MallID: mallid, MallName: mallName, ConfigValue: ConfigValue, ConfigKey: ConfigKey, Description: Description });
        });
        if (saveObj.length == 0) {
            return false;
        }
        $.ajax({
            type: "POST",
            data: { postData: JSON.stringify(saveObj) },
            url: "/MallExtentionConfig/Save",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功", 800, function () {
                        setTimeout(function () { window.location.href = "/MallExtentionConfig/Edit?mallID=" + mallid; }, 500);
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    return {
        init: function () {
            //handleForm();
        },
        addConfig: addConfig,
        removeConfig: removeConfig,
        saveConfig: saveConfig
    };
}();
