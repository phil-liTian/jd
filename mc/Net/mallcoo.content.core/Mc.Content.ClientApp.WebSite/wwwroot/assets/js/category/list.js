var _this = {
    getList: function () {
        // 初次加载
        var step1 = 1,
            step2 = 1,
            unit = 20,//一组20条
            over = false,//所有数据
            loading = false;//加载状态

        categoryOver = false;
        hasCategory = false;

        getData();

        // 继续加载
        window.addEventListener('scroll', loadonnew, false);

        function loadonnew() {
            var h = document.documentElement.clientHeight,
                h1 = document.documentElement.scrollHeight,
                h2 = document.body.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400 && !loading && !over) {
                getData();
            }
        }
        // 填充数据
        function getData() {
            if (over || loading) {
                return false;
            }

            // 使用ajax替换
            if (!loading && !over) {
                if (!categoryOver) {
                    getCategoryList();
                }
                else {
                    getContentList();
                }
            }

            function getContentList() {
                if (over || loading) {
                    return false;
                }
                loading = true;
                var postData = { mallid: $mid, cid: util.getQueryString("pid"), scid: util.getQueryString("scid"), pi: step2, ps: unit };
                invokeAPI($SiteDomain_API + "article/GetList", postData, {
                    successCallback: function (res) {
                        var count = res.d.l.length;

                        var templateId = "contentList";
                        var html = new EJS({ text: $('#' + templateId).html() }).render({ data: res.d });

                        // 添加新条目
                        if (res.d.c.com == 3) {
                            if (step2 == 1) {
                                html = '<div class="art-item-modle3 art-item-modle4">' + html + '</div>';
                                $('.comment-item .loadTips').before(html);
                            }
                            else {
                                $('.art-item-modle4').append(html);
                            }
                        }
                        else {
                            $('.comment-item .loadTips').before(html);
                        }

                        if (count < unit) {
                            if (step2 == 1 && count == 0) {
                                if (!hasCategory)
                                    $("#nodata").show().siblings("div").hide();
                            }
                            over = true;
                            $(".loadTips").text("以上为全部");
                        }
                        // 加载结束
                        loading = false;
                        ++step2;
                    },
                    errorCallback: function (res) {
                        if (res.Code == 320) { app.gotoPage($login_url); return false; }
                    },
                    showLoadingFun: function () {
                        lib.showLoading("加载中");
                    },
                    hideLoadingFun: function () {
                        lib.hideLoading();
                    }
                }, 1);
            }

            function getCategoryList() {
                if (over || loading) {
                    return false;
                }
                loading = true;
                var postData = { mallid: $mid, pid: util.getQueryString("pid"), pi: step1, ps: unit };
                invokeAPI($SiteDomain_API + "Category/GetList", postData, {
                    successCallback: function (res) {
                        var count = res.d.l.length;

                        var templateId = "categoryList";
                        var html = new EJS({ text: $('#' + templateId).html() }).render({ data: res.d });

                        // 添加新条目
                        $('.comment-item .loadTips').before(html);
                        if (count < unit) {
                            categoryOver = true;
                        }

                        if (step1 == 1) {
                            if (count > 0) {
                                hasCategory = true;
                            }
                            $(".hd_nav .tit,title").text(res.d.n);
                        }
                        // 加载结束
                        loading = false;
                        if (categoryOver) {
                            if (util.getQueryString("pid") == null) {
                                $(".loadTips").text("以上为全部");
                                over = true;
                            }
                            else {
                                getContentList();
                            }
                        }

                        ++step1;
                    },
                    errorCallback: function (res) {
                        if (res.Code == 320) { app.gotoPage($login_url); return false; }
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
}

$(function () {
    $(".comment-item").on("click", "li", function () {
        if (parseInt($(this).data("scc")) > 0) {
            app.gotoPage($SiteDomain + $mid + "/category/list?pid=" + $(this).data("id") + "&t=" + encodeURIComponent($(this).find(".inner .tit").text()));
            return;
        }
        //当前是一级分类
        if (util.getQueryString("pid") == null) {
            if (parseInt($(this).data("scc")) > 0) {
                app.gotoPage($SiteDomain + $mid + "/category/list?pid=" + $(this).data("id") + "&t=" + encodeURIComponent($(this).find(".inner .tit").text()));
                return;
            }

            if (parseInt($(this).data("ac")) > 0) {
                app.gotoPage($SiteDomain + $mid + "/article/list?cid=" + $(this).data("id") + "&t=" + encodeURIComponent($(this).find(".inner .tit").text()));
                return;
            }
        }
        else {
            //分类下有文章
            if (parseInt($(this).data("ac")) > 0) {
                app.gotoPage($SiteDomain + $mid + "/article/list?scid=" + $(this).data("id") + "&cid=" + util.getQueryString("pid") + "&t=" + encodeURIComponent($(this).find(".inner .tit").text()));
                return;
            }
        }

        app.gotoPage($SiteDomain + $mid + "/category/list?pid=" + $(this).data("id") + "&t=" + encodeURIComponent($(this).find(".inner .tit").text()));
    });

    $(".comment-item").on("click", "div[data-id],a[data-id]", function () {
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