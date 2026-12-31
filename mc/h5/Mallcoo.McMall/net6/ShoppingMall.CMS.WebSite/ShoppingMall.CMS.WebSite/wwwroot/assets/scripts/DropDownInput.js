Window.selecinputboxInit = function (n) {
    function i() { }
    $(n).click(function () {
        $(n).addClass("bordercolor");
        $(n + " .selelist").show()
    });
    $(document).click(function (n) {
        var t = $(n.target)
            , i = t.closest(".selecinputbox");
        i.length == 0 && ($(".selelist").hide(),
            $(".showoption").removeClass("bordercolor"))
    });
    $(document).on("click", n + " .selelist li", function () {
        var t = $(this).html();
        $(n + " .showoption").html(t);
        $(n + " .selelist").hide();
        $(n + " .showoption").removeClass("bordercolor");
        $(n + " .showoption").data("value", $(this).data("value"));
        $(n + " .showoption").attr("data-value", $(this).data("value"));
    });
    $(n + " .selelist .seleinput button").click(function () {
        var u = $(n + " .seleinput input").data("type"), r = $(n + " .seleinput input").val(), f, e;
        if (!r || r == "")
            return !1;
        if (f = "<li>第" + r + "天<\/li>",
            u)
            if (e = "请至少从 第 2 天 开始",
                u == "DelayEffective") {
                if (r = r - 1,
                    r <= 0)
                    return alert(e),
                        !1
            } else if (u == "Effective" && r <= 1)
                return alert(e),
                    !1;
        return i(),
            $.inArray(parseInt(r), t) == -1 && ($(n + " .selelist ul").append(f),
                $(n + " .showoption").html(f),
                $(n + " .showoption").data("value", r),
                $(n + " .selelist").hide(),
                $(n + " .showoption").removeClass("bordercolor")),
            !1
    });
    var t = []
}