var _this = {
    getList: function () {
        // 初次加载
        var step = 1,
            unit = 20,//一组6条改为20条
            over = false,//所有数据
            loading = false;//加载状态

        getData(step);

        // 继续加载
        window.addEventListener('scroll', loadonnew, false);

        function loadonnew() {
            var h = document.documentElement.clientHeight,
                h1 = document.documentElement.scrollHeight,
                h2 = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400 && !loading && !over) {
                getData(++step);
            }
        }
        // 填充数据
        function getData(step) {
            if (over) {
                return false;
            }
            // 加载中
            loading = true;
            // 使用ajax替换

            var postData = { mallid: $mid, cid: util.getQueryString("cid"), scid: util.getQueryString("scid"), pi: step, ps: unit, showArt: util.getQueryString("showArt") };
            invokeAPI($SiteDomain_API + "article/GetList", postData, {
                successCallback: function (res) {
                    var count = res.d.l.length;
                    if (count == 0 && step == 1) {
                        $("#nodata .tit").html(res.d.c.t);
                        $("title").text(res.d.c.t);
                        $("#nodata").show().siblings().hide();
                        return;
                    }

                    var templateId = "contentList";
                    var html = new EJS({ text: $('#' + templateId).html() }).render({ data: res.d });
                    // 添加新条目
                    if (res.d.c.com == 3) {
                        if (step == 1) {
                            html = '<div class="art-item-modle3 art-item-modle4">' + html + '</div>';
                            $('#list').append(html);
                        }
                        else {
                            $('#list .art-item-modle4').append(html);
                        }
                    }
                    else {
                        $('#list').append(html);
                    }

                    if (count < unit) {
                        if (step == 1 && count == 0) {
                            over = true;
                            $("#nodata").show().siblings("div").hide();
                        }
                        over = true;
                        $(".loadTips").text("以上为全部");
                    }

                    if (step == 1) {
                        $("#category img").attr("src", util.formatImgUrl(res.d.c.p, 750, 400, 1, false, 80, "", 1));
                        $("#category .tit").text(res.d.c.t);
                        $("title").text(res.d.c.t);
                        $("#category .des").text(res.d.c.st).parent().show();
                    }

                    $("#listcon").show();
                    // 加载结束
                    loading = false;
                },
                errorCallback: function (res) {
                    if (res.Code == 320) { app.gotoPage($login_url); return false; }
                    lib.showError(res.e);
                },
                showLoadingFun: function () {
                    lib.showLoading("加载中");
                },
                hideLoadingFun: function () {
                    lib.hideLoading();
                }
            }, 1);
        }
    }
}

$(function () {
    $("#list").on("click", "[data-id]", function () {
        var isOuterLink = $(this).data("iol");
        var outerLinkUrl = $(this).data("olu");

        var url;

        if (isOuterLink)
            url = outerLinkUrl;
        else
            url = $SiteDomain + $mid + "/article/detail?id=" + $(this).data("id") + "&t=" + encodeURIComponent($(this).find(".inner .tit").text());
        app.gotoPage(url);
    })
})