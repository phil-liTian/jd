//加载并显示项目数据
function showMallOptions(elecment, selectedMallID) {
    elecment.append("<option disabled hidden value='-1'>数据加载中...</option>");
    $.ajax({
        type: "POST",
        async: true,
        url: "/Service/GetMallSearch?groupID=" + Tools.GetParam("mgroupID"),
        success: function (res) {
            if (res.msg) {
                App.showTips(res.msg, 2500);
            } else {
                if (res != null && res.model != "") {
                    var malls = JSON.parse(res.model);
                    elecment.empty();
                    elecment.html("<option value='0'>全部</option>");
                    for (var i = 0; i < malls.length; i++) {
                        var selected = (selectedMallID != "" && malls[i].ID == selectedMallID) ? "selected" : "";
                        elecment.append("<option " + selected + " value=" +
                            malls[i].ID +
                            ">[" +
                            malls[i].ID +
                            "]" +
                            malls[i].Name +
                            "</option>");

                    }
                    elecment.removeAttr("disabled");
                    elecment.trigger("change");
                }
            }
        },
        error: function (res) {
            App.showTips("处理失败，请重试!");
        }
    });
}