var park = {
    //停车场列表
    list: function (res) {
        if (res != null && res.d != null) {
            var str = "";
            var listcount = res.d.length;
            if (listcount > 1) {
                for (var i = 0; i < res.d.length; i++) {
                    var remaincount = 1;
                    if (!res.d[i].IsHideVacancy) {
                        remaincount = 0;
                    }
                    str += "<div class=\"carParkList\" data-href=\"/Park/Details?pid=" + res.d[i].ID + "\">" +
                    "<i class=\"icon-carPark-p\">P</i>" +
                    "<strong>" + res.d[i].ParkName + "</strong>" +
                    "<a odata-href='/Park/Details?pid=" + res.d[i].ID + "') class=\"icon-goInPage\"></a></div>";
                    $(".carPark-container").html(str).show();
                    $(".error-container").hide();
                }
            }
            else {
                $(".error-container").show();
                $(".carPark-container").hide();
            }
        }
    },
}