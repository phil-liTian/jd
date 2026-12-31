var index = function () {
    var Initiali = function () {

        GetData($("#selectTime").find("option:selected").text());
        $("#selectTime").on("change", function () {
            GetData($(this).find("option:selected").text());
        });
    };
    var GetData = function (_t) {

        lib.showLoading("加载中...");
            $.ajax({
                url: "/a/sale/Sales/salesMall/GetDayStatistic",
                type: "Post",
                data: { t: _t },
                success: function (res) {
                    debugger;
                    if (res != null && res.m == 1) {
                        var tempOC = doT.template($('#DayDataTmpl').html());
                        var html = tempOC(res.d)
                        $("#DayDataDiv").html(html);
                        lib.hideLoading();
                    }
                },
                error: function () {
                    lib.hideLoading();
                    lib.showError("加载出错");
                }

            })
        };


    return {
        init: Initiali,
        Details: function (_t) {
            location.href = "/a/sale/Sales/salesMall/SalesSearch?t="+_t;
        }
    };

}();