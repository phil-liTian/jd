//自动补全控件通用js
var autoComplete = {
    //初始化自动补全控件通用方法
    initAutoComplete: function (complete) {
        complete.input.select2({
            ajax: {
                url: complete.url,
                dataType: 'json',
                quietMillis: 250,
                delay: 250,
                type: "POST",
                data: function (params) {
                    complete.textChanged && complete.textChanged(params);
                    return complete.data(params);
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter the remote JSON data
                    //这边一个注意事项：data中必须含有id的字段
                    return { results: data.data };
                },
                cache: true
            },
            //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                // the input tag has a value attribute preloaded that points to a preselected repository's id
                // this function resolves that id attribute to an object that select2 can render
                // using its formatResult renderer - that way the repository name is shown preselected
                var id = $(element).val();
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
        });
    },
    //券模板编号控件的部分名称
    txtRuleNoNamePart: "",
    //券模板编号名称选择事件处理
    ruleNameFormatSelection: function (repo, model) {
        //赋值前先清理相关自动补全内容
        model.selectRuleID = 0;
        model.selectGroupRuleID = 0;
        $("#s2id_txt_RuleNo").find(".select2-chosen").text("");
        $("#txt_RuleNo").val("");
        $("#s2id_txt_GroupRuleNo").find(".select2-chosen").text("");
        $("#txt_GroupRuleNo").val("");
        $("#s2id_txt_Name").find(".select2-chosen").text("");

        $("#txt_Name").val(repo.name);

        if (repo.id != "-1") {
            var levelType = autoComplete.getLevelTypeByRuleNo(repo.ruleno);
            if (levelType == 2) {
                model.selectGroupRuleID = repo.id;
                autoComplete.txtRuleNoNamePart = "txt_GroupRuleNo";
            }
            else if (levelType == 3) {
                model.selectShopRuleID = repo.id;
                autoComplete.txtRuleNoNamePart = "txt_ShopRuleNo";
            }
            else {
                model.selectRuleID = repo.id;
                autoComplete.txtRuleNoNamePart = "txt_RuleNo";
            }

            $("#s2id_" + autoComplete.txtRuleNoNamePart).find(".select2-chosen").text(repo.ruleno);
            $("#" + autoComplete.txtRuleNoNamePart).val(repo.ruleno);
        }
        return repo.name;
    },
    //根据券模板编号 获取 其对应层级
    getLevelTypeByRuleNo: function (ruleNo) {
        if (ruleNo.indexOf("KQJT") == 0) {
            //集团券
            return 2;
        }
        else if (ruleNo.indexOf("KQSH") == 0) {
            //商户券
            return 3;
        }
        //项目券
        return 1;
    },
    //通用的搜索结果序列化
    pubFormatResult: function (repo) {
        if (repo.id == "-1") {
            if (repo.ruleno == "") {
                return "【清空】";
            }
            return "搜索：" + repo.ruleno;
        }
        var markup = repo.ruleno + "[" + repo.name + "]";;
        return markup;
    },
    //通用的选择结果处理Part
    pubFormatSelectionPart: function (repo) {
        var repoName = repo.name;
        if (repo.id == "-1" && repo.name != "") {
            repoName = "";
        }
        $("#s2id_txt_Name").find(".select2-chosen").text(repoName);
        $("#txt_Name").val(repoName);
        return repo.ruleno;
    }
}