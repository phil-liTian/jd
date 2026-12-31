var _this = {
    getDetail: function () {
        var _that = this;
        var postData = { mallid: $mid, id: util.getQueryString("id"), aid: util.getQueryString("aid") };
        invokeAPI($SiteDomain_API + "comment/GetCommentDetail", postData, {
            successCallback: function (res) {
                var detail = res.d;
                var avatar = "";
                if (detail.Avatar.indexOf("http") > -1) {
                    avatar = detail.Avatar.substr(detail.Avatar.indexOf("//"));
                }
                else {
                    avatar = util.formatImgUrl(detail.Avatar, 50, 50, 1, false, 80, "", 1);
                }
                $(".art-comments .headPortrait img").attr("src", avatar);
                $(".art-comments .comment_info").html(detail.Content);
                $(".art-comments .userName").html(detail.NickName);
                $(".art-comments .comment_time").html(revertTime(detail.CreateTime));

                if (detail.PhotoList != null && detail.PhotoList.length > 0) {
                    var html = "";
                    $.each(detail.PhotoList, function (index, item) {
                        html += '<img src="' + util.formatImgUrl(item, 88, 88, 1, false, 80, "", 1) + '">';
                        $(".big-img").append('<img data-src="' + util.formatImgUrl(item, 360, 260, 0, false, 80, "", 1) + '" style="display:none">')
                    });
                    _that.loadBigImages(".big-img");
                    $(".comment-pic").html(html);
                }
                var lc = detail.LikeCount;
                if (lc > 999) {
                    lc = "999+";
                }
                var $like = $(".art-comments .comment-active-btn span:first-child").html('<i class="Sicon-assist"></i>' + lc);
                if (_that.canLike(util.getQueryString("id"))) {
                    $like.removeClass("cur")
                }
                else {
                    $like.addClass("cur")
                }
                $(".art-comments").show();

                //加载回复
                _that.getRevertList();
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
    },
    getRevertList: function () {
        // 初次加载
        var step = 1,
            unit = 30,//一组40条
            over = false,//所有数据
            loading = false;//加载状态

        getData(step);

        // 继续加载
        window.addEventListener('scroll', loadonnew, false);

        function loadonnew() {
            var h = document.documentElement.clientHeight,
                h1 = document.documentElement.scrollHeight,
                h2 = document.body.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 450 && !loading && !over) {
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


            var postData = { mallid: $mid, aid: util.getQueryString("aid"), pi: step, ps: unit, pid: util.getQueryString("id") };
            invokeAPI($SiteDomain_API + "comment/GetRevertList", postData, {
                successCallback: function (res) {
                    var html = "";
                    var count = res.d.length;

                    $.each(res.d, function (index, item) {
                        html += '<p class="per-infor" data-uid="' + item.UserID + '"><span class="name">' + item.NickName;
                        if (item.ToName != "") {
                            html += ' </span><em class="reply"> 回复</em><span class="name"> ' + item.ToName + '：</span>';
                        }
                        else
                            html += '：</span>'
                        html += item.Content + "</p>";
                    });

                    // 添加新条目
                    $('.per-comment-flex').append(html);
                    if (count < unit) {
                        if (step == 1 && count == 0) {
                            $("#nodata").show().siblings("div").hide();
                        }
                        over = true;
                    }

                    if (step == 1 && count > 0) {
                        $('.per-comment').show();
                    }

                    // 加载结束
                    loading = false;
                },
                errorCallback: function (res) {
                    if (res.Code == 320) { app.gotoPage($login_url); return false; }
                },
                showLoadingFun: function () {
                },
                hideLoadingFun: function () {
                }
            }, 1);
        }
    },
    loadBigImages: function (obj) {
        setTimeout(function () {
            $.each($(obj).find("img"), function (index, item) {
                var $item = $(item);
                $item.attr("src", $item.data("src"));
            });
        }, 500);
    },
    canLike: function (id) {
        return util.getLocalData(id + "_CO" + "_" + (util.getCookie("_uid") || "")) != 1;
    }
}

var toName = "";
var lastToName = null; //保存上一次的toName
var myScrollTop = 0; //滚动条位置

$(function () {
    //回复
    $('#comment-reply').click(function (e) {
        toName = "";
        if (lastToName != null && toName != lastToName) {
            $("textarea").val("");
        }
        myScrollTop = document.body.scrollTop;
        gotoComment({ pl: "给个回复吧", revert: 1 });
    });

    //回复某个回复
    $('body').on('click', '.per-infor', function () {
        if ($(this).data("uid") == util.getCookie("_uid"))
            return false;

        toName = $.trim($(this).find('span:first-child').text()).replace("：", "");
        if (lastToName != null && toName != lastToName) {
            $("textarea").val("");
        }
        var text = "回复 " + toName;
        myScrollTop = document.body.scrollTop;
        gotoComment({ pl: $.trim(text), revert: 1 });
    });


    //评论点赞
    $(".comment-active-btn").on("click", "span:nth-child(1)", function () {
        var data = { id: util.getQueryString("id"), mallid: $mid, aid: util.getQueryString("aid") };
        commentLike(data, this, util.getCookie("_uid") || "");
    })


    //大图
    $('.art-comments').on("click", ".comment-pic img", function () {
        $('.mask').show();
        $('.big-img').show().find("img").eq($(this).index()).show().siblings().hide();
    });

    //大图隐藏
    $('.mask, .big-img').click(function () {
        $('.mask').hide();
        $('.big-img').hide();
    });

    //评论回复按钮是否可以点击
    $("textarea").on("input propertychange", function () {
        if ($.trim($(this).val()) != "") {
            $(".btn_send").removeClass("disabled");
        }
        else {
            $(".btn_send").addClass("disabled");
        }
    })


    //回复页返回
    $("#w2 .icon-back_previous").on("click", function () {
        $("#w1").show().siblings().hide();
        lastToName = toName;
        document.body.scrollTop = myScrollTop;
    })

    //提交回复
    $(".btn_send").on("click", function () {
        if ($(this).hasClass("disabled"))
            return false;

        var data = { mallid: $mid, aid: util.getQueryString("aid"), pl: [], tn: toName, c: $("textarea").val(), pid: util.getQueryString("id") }
        addComment(data, function (res) {
            location.reload(true);
        }, function (res) {
            lib.showTip(res.e);
        });
    })

    function gotoComment(data) {
        if (!$IsLogin) {
            app.gotoPage($login_url); return false;
        }

        var $w2 = $("#w2");
        $w2.show().find("textarea").attr("placeholder", data.pl);
        $w2.siblings().hide();
        $("body").removeClass("bodyClass");
    }
})