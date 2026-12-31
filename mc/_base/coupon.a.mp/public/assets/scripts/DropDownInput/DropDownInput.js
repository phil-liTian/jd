Window.selecinputboxInit = function (divBoxID) {
    //弹出下拉框
    $(divBoxID).click(function () {
        $(divBoxID).addClass("bordercolor");
        $(divBoxID + " .selelist").show();
    });

    //点击其它地方关闭下拉框
    $(document).click(function (e) {
        var $item = $(e.target), $parent = $item.closest(".selecinputbox");
        if ($parent.length == 0) {
            $(".selelist").hide();
            $(".showoption").removeClass("bordercolor");
        }
    });

    //点击一个选项
    $(document).on("click", divBoxID + " .selelist li", function () {
        var txt = $(this).html();
        $(divBoxID + " .showoption").html(txt);
        $(divBoxID + " .selelist").hide();
        $(divBoxID + " .showoption").removeClass("bordercolor");

        $(divBoxID + " .showoption").data("value", $(this).data("value"));
    });

    //点击添加后将新加的数据添加进数据中
    $(divBoxID + " .selelist .seleinput button").click(function () {
        var type = $(divBoxID + " .seleinput input").data("type");
        var val = $(divBoxID + " .seleinput input").val();
        if (!val || val == "") { return false; }

        var opt = "<li>第" + val + "天</li>";
        //延后生效天数从 0 开始，有效天数从 1 开始，为了兼容老数据
        if (type) {
            var valAlert = "请至少从 第 2 天 开始";
            if (type == "DelayEffective") { //延后生效天数
                val = val - 1;
                if (val <= 0) { alert(valAlert); return false; }
            }
            else if (type == "Effective") { //有效天数
                if (val <= 1) { alert(valAlert); return false; }
            }
        }

        getArr();
        if (($.inArray(parseInt(val), arr) == -1)) {
            $(divBoxID + " .selelist ul").append(opt);
            $(divBoxID + " .showoption").html(opt);
            $(divBoxID + " .showoption").data("value", val);
            $(divBoxID + " .selelist").hide();
            $(divBoxID + " .showoption").removeClass("bordercolor");
        }
        return false;
    });

    //取列表中的天数，用于判断新输入的值是否在已有数据里
    var arr = [];
    function getArr() {
        //arr = [];
        //$(divBoxID + " .selelist li").each(function (index, item, array) {
        //    arr.push(parseInt($(this).data("value")));
        //});
    }

}