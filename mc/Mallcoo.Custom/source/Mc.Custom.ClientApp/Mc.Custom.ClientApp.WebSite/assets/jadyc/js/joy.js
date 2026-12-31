var articleIdArray = {
    '10008': '151',
    '10069': '154',
    '10057': '161',
    '10024': '1899'
};

var initPhoto = function () {
    // 图片放大滚动初始化
    //var imgLen = 0;
    //$("figure a").each(function () {
    //    var img = new Image();
    //    img.src = $(this).data("link");
    //    var that = this;
    //    img.onload = function () {
    //        var imgscale = (img.height) / (img.width);
    //        var ht = 750 * imgscale;
    //        $(that).attr("data-size", "750x" + ht);
    //        //if (++imgLen == $("figure a").size()) {
    //            initPhotoSwipeFromDOM('.my-gallery');
    //       // }
    //    }
    //})

    var items = [];
    var openPhotoSwipe = function (pos, item) {
        var pswpElement = document.querySelectorAll('.pswp')[0], items = item || [];
        var options = {     
            history: false,
            focus: false,
            index: pos || 0,
            showAnimationDuration: 0,
            hideAnimationDuration: 0,
            loop: false
        };
        //if (gallery != null && typeof gallery.close === "function") {
        //    gallery.close();
        //}
        gallery = new PhotoSwipe(pswpElement, PhotoSwipeUI_Default, items, options);
    };

    var gallery = null;
    var getItems = function (obj) {
        var $obj = obj;
        var items = [], pics = $obj.find("img"), length = pics.length;
        if (length > 0) {
            for (var i = 0; i < length; i++) {
                var $img = pics[i];
                var item = {
                    src: $img.src,
                    w: $img.naturalWidth,
                    h: $img.naturalHeight
                };
                items.push(item);
            }
        }
        return items;
    };
    $(".my-gallery img").unbind("click");
    $(".my-gallery img").click(function (e) {
        var $this = $(this), index = parseInt($this.attr("data-index"), 10), obj = $this.closest(".my-gallery");
        openPhotoSwipe(index, getItems(obj));
        gallery.init();
    });
}

function getArticleId(key) {
    return articleIdArray[key];
}

var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态

var formateUrl = function (openUrl) {
    if (openUrl.indexOf("//") == 0) {
        openUrl = "https:" + openUrl;
    }
    return openUrl;
}

var page = {
    tabIndex: 0,
    typeList: [],
    init: function () {
        var _this = this;
        //tab切换
        $(".navtabs li").click(function () {
            if (!$(this).hasClass("cur")) {
                $(this).addClass("cur").siblings().removeClass("cur");
            }
            var idx = $(this).index();
            _this.tabIndex = idx;
            util.setCookie("_tabIndex", idx, $CookieExpiresDays, "", $CookieCommonDomain);
            $(".navcon:eq(" + idx + ")").show().siblings(".navcon").hide();
            reLoadData();
        })

        //搜索删除
        $(".searbox input").keyup(function () {
            $(".closebtn").show();
            if ($(this).val() == "") {
                $(".closebtn").hide();
            }
        })
        $(".closebtn").click(function () {
            $(".searbox input").val("");
            $(".closebtn").hide();
            reLoadData();
        })
        $('#postComment').click(function () {
            var url = $SiteDomain + $mid + '/JADYC/MyComment?articleId=' + getArticleId($mid);
            //_this.showNextPage(url);
            xcxGotoPage(url);
        })
        //评论点赞
        $("#message_list").on("click", ".comment-active-btn span:nth-child(1)", function () {
            var data = { id: $(this).parents("#commentList").data("commentid"), mallid: $mid, aid: $(this).parents("#commentList").data("articleid") };
            _this.commentLike(data, this, _this.uid());
        })
        //评论回复
        $("#message_list").on("click", ".comment-active-btn span:nth-child(2)", function () {
            var data = { id: $(this).parents("#commentList").data("commentid"), mallid: $mid, aid: $(this).parents("#commentList").data("articleid") };
            var url = $SiteDomain + $mid + '/JADYC/MyComment?articleId=' + data.aid + '&commentid=' + data.id;//+ '&toName=' + data.id
            //_this.showNextPage(url);
            xcxGotoPage(url);
        })
        //更多评论
        $("#message_list").on("click", "#replyMore", function () {
            var data = { id: $(this).parents("#commentList").data("commentid"), mallid: $mid, aid: $(this).parents("#commentList").data("articleid") };
            var url = $SiteDomain_Content + $mid + '/comment/detail?aid=' + data.aid + '&id=' + data.id;//+ '&toName=' + data.id
            xcxGotoPage(url);
        })
    },
    getMallExtentionConfig: function () {
        var _this = this;
        var postData = {
            MallID: $mid,
            ConfigKey: "JADYC_XCX_Joy"
        }
        invokeAPI($SiteDomain_API + "MallExtentionConfig/GetMallExtentionConfig", postData, {
            successCallback: function (res) {
                var ConfigValue = res.d.ConfigValue;

                if (ConfigValue != null) {
                    var typelist = JSON.parse(ConfigValue);
                    _this.typeList = typelist;
                    _this.getArticleList();

                    //var category = doT.template($('#officialcategory').html())(typeList);
                    //$('#official_category').html(category);

                    //for (var i in typeList) {
                    //    var type = typeList[i];
                    //    _this.getCategoryList(type, i);
                    //}
                }
            },
            errorCallback: function (err) {

            }
        });
    },
    getCategoryList: function (pid, index) {
        var _this = this;
        pid = pid || '315';

        var postData = {
            MallID: $mid,
            PID: pid
        }
        invokeAPI($ContentServiceUrl + "category/getList", postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.l != null) {
                    var count = res.d.l.length;
                    if (count > 0) {
                        var idname = 'category_' + index;

                        var category = doT.template($('#categoryList').html())(res.d);
                        $('#' + idname).html(category);


                        //var templateId = "categoryList";
                        //var html = new EJS({ text: $('#' + templateId).html() }).render({ data: res.d });
                        //// 添加新条目
                        //$('#' + idname).before(html);

                    }
                }
            },
            errorCallback: function (err) {
            }
        });
    },
    gotoListPage: function (cid, scid) {
        var _this = this;
        var postData = {
            MallID: $mid,
            CID: cid,
            SCID: scid,
            PI: 1,
            PS: 2,
        };
        invokeAPI($ContentServiceUrl + 'Article/GetList', postData, {
            successCallback: function (res) {
                var data = res.d;
                if (data != null && data.l != null) {
                    if (data.l.length == 1) {
                        var pageurl = data.l[0].olu;
                        if (pageurl != null) {
                           // _this.showNextPage(pageurl);
                            xcxGotoPage(pageurl);
                        }
                    } else if (data.l.length > 1) {
                        var pageurl = $SiteDomain + $mid + '/JADYC/OfficialList?cid=' + cid + '&scid=' + scid;
                        //_this.showNextPage(pageurl);
                        xcxGotoPage(pageurl);
                    }
                }
            },
            errorCallback: function (err) {

            }

        })
    },
    getArticleList: function () {
        var _this = this;

        var pid = '';
        var scid = '';
        if (_this.typeList.length >= 2) {
            pid = _this.typeList[0];
            scid = _this.typeList[1];
        }

        if (over) {
            return false;
        }
        // 加载中
        loading = true;

        var postData = {
            MallID: $mid,
            CID: pid,
            SCID: scid,
            PS: pageSize,
            PI: pageIndex
        }
        invokeAPI($ContentServiceUrl + "Article/GetList", postData, {
            successCallback: function (res) {

                var Data = res.d;
                // 最后一页
                if (Data != null && Data.l != null) {
                    if (Data.l.length < pageSize) {
                        over = true;
                        if (pageIndex != 1 && Data.l.length == 0) {
                            $("#loadmsg").show();
                            return;
                        }
                    }
                }
                else {
                    over = true;
                    $("#loadmsg").show();
                    return;
                }

                pageIndex += 1;
                var official_str = '';

                if (Data != null && Data.l != null && Data.l.length > 0) {
                    $(".nodatas").hide();
                    var official_list = doT.template($('#officialList').html());
                    official_str = official_list(Data);
                }
                else {
                    $(".nodatas").show();
                }
                if (pageIndex == 2) {
                    $('#official_list').html(official_str);
                }
                else {
                    $('#official_list').append(official_str);
                }


                // 加载结束
                loading = false;
                if (over && $(".nodatas").css("display") == "none") {
                    $("#loadmsg").show();
                }
            },
            errorCallback: function (err) {
                // 加载结束
                loading = false;
                $(".nodatas").show();
                $('#gift_list').html("");
            },

        });
    },
    showNextPage: function (pageurl) {
        if (pageurl.indexOf("//") == 0) {
            pageurl = "https:" + pageurl;
        }
        if (window.IsWXminiprogramEnv) {
            wx.miniProgram.navigateTo(
            {
                url: '/pages/emptypage/emptypage?openUrl=' + encodeURIComponent(pageurl)
            });
        }
        else {
            app.gotoPage(pageurl);
        }
    },
    getShopList: function () {
        var _this = this;
        if (over) {
            return false;
        }
        // 加载中
        loading = true;

        var postData = {
            MallID: $mid,
            Key: $("#searchShopKey").val(),
            OrderField: 1,
            pageSize: pageSize,
            pageIndex: pageIndex
        }
        invokeAPI($sp_api_home + "shop/GetList", postData, {
            successCallback: function (res) {

                var Data = res.d;
                // 最后一页
                if (Data != null && Data.ShopList != null) {
                    if (Data.ShopList.length < pageSize) {
                        over = true;
                        if (pageIndex != 1 && Data.ShopList.length == 0) {
                            $("#loadmsg").show();
                            return;
                        }
                    }
                }
                else {
                    over = true;
                    $("#loadmsg").show();
                    return;
                }

                pageIndex += 1;
                var shopListHtml = "";
                if (Data != null && Data.ShopList != null && Data.ShopList.length > 0) {
                    var shopListHtml = doT.template($('#shoplist').html())(Data.ShopList);
                    $(".nodatas").hide();
                }
                else {
                    $(".nodatas").show();
                }
                if (pageIndex == 2) {
                    $('.searlist').html(shopListHtml);
                }
                else {
                    $('.searlist').append(shopListHtml);
                }

                // 加载结束
                loading = false;
                if (over && $(".nodatas").css("display") == "none") {
                    $("#loadmsg").show();
                }

            },
            errorCallback: function (err) {
                // 加载结束
                loading = false;
                $(".nodatas").show();
                $('.searlist').html("");
            },
        });
    },
    getCommentList: function () {
        var _this = this;
        if (over) {
            return false;
        }
        // 加载中
        loading = true;


        var postData = {
            MallID: $mid,
            AID: getArticleId($mid),
            PI: pageIndex,
            PS: pageSize,
        }
        invokeAPI($ContentServiceUrl + '/Comment/GetCommentList', postData, {
            successCallback: function (res) {

                var Data = res.d;
                // 最后一页
                if (Data != null) {
                    if (Data.length < pageSize) {
                        over = true;
                        if (pageIndex != 1 && Data.length == 0) {
                            $("#loadmsg").show();
                            return;
                        }
                    }
                }
                else {
                    over = true;
                    $("#loadmsg").show();
                    return;
                }

                pageIndex += 1;
                var messageListHtml = "";
                if (Data != null && Data.length > 0) {
                    messageListHtml = doT.template($('#messagelist').html())(res.d);
                    $(".nodatas").hide();
                }
                else {
                    $(".nodatas").show();
                }
                if (pageIndex == 2) {
                    $('#message_list').html(messageListHtml);
                    initPhoto();
                }
                else {
                    $('#message_list').append(messageListHtml);
                    initPhoto();
                }
                // initPhotoSwipeFromDOM('.my-gallery');



                // 加载结束
                loading = false;
                if (over && $(".nodatas").css("display") == "none") {
                    $("#loadmsg").show();
                }
            },
            errorCallback: function (err) {
                // 加载结束
                loading = false;
                $(".nodatas").show();
                $('.searlist').html("");
            }
        });
    },
    gotoPage: function (pageurl, isIol, aid, title) {
        if (isIol) {
            xcxGotoPage(pageurl);
        } else {
            var openurl = $SiteDomain_Content + $mid + '/article/detail?id=' + aid + '&t=' + encodeURIComponent(title);
            xcxGotoPage(openurl);
        }
    },
    //添加评论或回复 点赞
    commentLike: function (data, obj, uid) {
        if ($(obj).hasClass("cur"))
            return false;
        invokeAPI($ContentServiceUrl + "comment/like", data, {
            successCallback: function (res) {
                var lc = parseInt($(obj).text()) + 1;
                $(obj).addClass("cur").html('<i class="Sicon-assist"></i>' + lc);

                //写localstorage
                util.setLocalData(data.id + "_CO" + "_" + uid, 1);
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showTip(res.e);
            }
        }, 1);
    },
    //判断是否可以继续点赞
    canLikeArticle: function () {
        return util.getLocalData(util.getQueryString("id") + "_AT" + "_" + this.uid()) != 1;
    },
    uid: function () {
        return util.getCookie("_uid") || "";
    },
    canLikeComment: function (id) {
        return util.getLocalData(id + "_CO" + "_" + this.uid()) != 1;
    }
};

var reLoadData = function (flag) {
    var tabIndex = page.tabIndex;
    flag = flag || false;
    if (!flag) {
        pageIndex = 1;
        over = false; //所有数据
        loading = false; //加载状态
    }

    if (tabIndex == 0) {
        // 官方发布数据加载
        if(!flag){
            page.getMallExtentionConfig();
        } else {
            page.getArticleList();
        }
    }
    else if (tabIndex == 1) {
        // 商户数据加载
        page.getShopList();
    }
    else if (tabIndex == 2) {
        // 发言数据加载
        page.getCommentList();
    }
}

var loadNewList = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading && !over) {
        reLoadData(true);
    }
}


var doSearchShop = function () {
    setTimeout(function () {
        reLoadData();
    }, 300);
}

var showDetail = function (sid) {
    var openUrl = $SiteDomain_Home + $mid + "/shop/detail?id=" + sid;
    if (openUrl.indexOf("//") == 0) {
        openUrl = "https:" + openUrl;
    }
    if (window.IsWXminiprogramEnv) {
        wx.miniProgram.navigateTo(
        {
            url: '/pages/emptypage/emptypage?openUrl=' + encodeURIComponent(openUrl)
        });
    }
    else {
        app.gotoPage(openUrl);
    }
}


