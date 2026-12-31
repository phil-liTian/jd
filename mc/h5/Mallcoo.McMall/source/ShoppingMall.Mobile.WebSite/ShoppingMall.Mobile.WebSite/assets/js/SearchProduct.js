$("#goToSearch").click(function () {
    searchJS();
});

$(".hispanel .ipt_sear").keyup(function () {
    event.keyCode == 13 && searchJS()
});

$("#thelistSearch").bind("click", function (n) {
        var i = $(n.target)
            , t = i.closest("li");
        t.length && (setLocalProductSearch(t.data("id"), t.data("name"), t.data("subcategory"), t.data("address")),
            app.gotoPage(t.data("url")));
});

$("#removeLocalProduct").click(function () {
    $mcConfirm("确认清除全部历史搜索记录？", "提示", function () {
        util.removeLocalData("productSearch" + mallId);
        searchHistoryList()

    }, "确认", null, "取消");
});

function searchJS() {
    try {

        var n = $("#txtKeyword1").val().trim();
        if (!util.isNullOrEmpty(n)) {
            var orderDetailUrl = domain + mallId + "/product/list?key=" + n;
            app.gotoPage(orderDetailUrl);
            setLocalProductSearch(n);
        }

    } catch (t) {
        alert(t)
    }
}

///获取本地搜索历史记录
function searchHistoryList() {
    var n = "", r = "[" + util.getLocalData("productSearch" + mallId) + "]", i, t;
    if (n = JSON.parse(r),
        i = "",
        n != null && n.length > 0) {
        for (t in n)
            i += '<li data-href="' +  domain + mallId + "/product/list?key="+n[t].name+ '"><span class="shopname">' + n[t].name + "<\/span><\/li>";
        $(".sear_recorded h4").text("历史搜索记录");
        $("#removeLocalProduct").show()
    } else
        i = "",
            $(".sear_recorded h4").text("无历史搜索记录"),
            $("#removeLocalProduct").hide();
    $("#thelistSearchHistory").html(i)
}

//设置本地存储
function setLocalProductSearch(name) {
    var localProductSearch = util.getLocalData("productSearch" + mallId);//s
    var data = '{ "name": "' + name + '"}';//h
    var dataArray = [];//o
    var jsonLocalProductSearch, e, f;
    if (dataArray.push(JSON.parse(data)),
        !util.isNullOrEmpty(localProductSearch) && (jsonLocalProductSearch = JSON.parse("[" + localProductSearch + "]"),
        jsonLocalProductSearch.length > 0))
        for (e in jsonLocalProductSearch)
            if (jsonLocalProductSearch[e].name == name.trim() || (dataArray.push(jsonLocalProductSearch[e]),
                e >= 9))
                return !1;
    f = JSON.stringify(dataArray);
    f = f.substr(1).substr(0, f.length - 2);
    util.setLocalData("productSearch" + mallId, f)
};