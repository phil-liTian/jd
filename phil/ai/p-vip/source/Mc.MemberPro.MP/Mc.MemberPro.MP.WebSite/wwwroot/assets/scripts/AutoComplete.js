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
                    return { results: data };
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
    //通用的搜索结果序列化
    pubFormatResult: function (repo) {
        if (repo.id == "-1") {
            if (repo.name == "") {
                return "【清空】";
            }
            return "搜索：" + repo.name;
        }
        var markup = repo.name;
        return markup;
    }
}