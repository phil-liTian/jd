//埋点
var $st_rid = '', $st_title = '';

var _this = {
    getDetail: function () {
        var _that = this;
        var postData = { mallid: $mid, id: util.getQueryString("id"), ir: 0, ispreview: util.getQueryString("ispreview") };
        //if (((document.referrer || "") == "" || (document.referrer.toLowerCase().indexOf("article/list") > -1 || document.referrer.toLowerCase().indexOf("category/list") > -1)) && _PrePage.indexOf("comment/detail") < -1)
        postData.ir = 1;

        invokeAPI($SiteDomain_API + "article/getdetail", postData, {
            successCallback: function (res) {
                var detail = res.d;
                $st_rid = detail.ID;
                $st_title = detail.t;
                $mcShare.Title = detail.st;
                $mcShare.Content = detail.sc;
                $mcShare.Image = util.formatImgUrl(detail.sp, 100, 100, 1, false, 80, '', 1);

                //app分享
                initHeaderRightAppShareHeader();

                //详情
                $("title").text(detail.t);
                aname = detail.t;

                $("#detail .des").html(detail.c);
                $("#detail").show();


                //自由模式
                if (detail.vt == 2) {
                    $(".headtop").remove();
                    $("#detail .des").siblings().remove();
                    return;
                }
                //if (detail.isns) {
                //    $("#btnShare").attr("style", "display:none;");//隐藏div
                //} else {
                //    $("#btnShare").attr("style", "display:block;");//显示div
                //}

                $("#detail .art-detail .tit").text(detail.t);

                if (detail.s != "") {
                    $("#detail .art-sketch").text("概要：" + detail.s);
                }
                else {
                    $("#detail .art-sketch").remove();
                }

                if (detail.a != "")
                    $("#detail #auth_mod").html('<span class="person">作者:</span>' + detail.a);

                //发表时间
                if (!detail.isndpt)
                    $("#detail .time").text(detail.pt);
                else {
                    $("#detail .time").remove();
                    $("#auth_mod span").css("padding-left", "0px");
                }

                $("#detail img").eq(0).attr("src", util.formatImgUrl(detail.p, 750, 380, 1, false, 80, "", 1))


                //底部阅读，评论等
                if (!detail.isndb) {
                    $(".detail-bill .item").eq(0).find("span").text(detail.rc);
                    var likeCount = detail.lc;
                    if (likeCount > 999) {
                        likeCount = "999+";
                    }
                    var lc = '<i class="Sicon-assist"></i>' + likeCount;

                    //是否可以点赞
                    var canLike = _that.canLikeArticle();
                    $(".detail-bill .item").eq(1).html(lc);
                    if (canLike) {
                        $(".detail-bill .item").eq(1).removeClass("cur");
                    }
                    else {
                        $(".detail-bill .item").eq(1).addClass("cur");
                    }


                    //是否可以评论
                    if (detail.ec) {
                        $("#goComment").remove();
                        $(".detail-bill .item").eq(1).after('<div class="item" id="goComment"><i class="Sicon-comment"></i>评论</div>');
                        //加载评论
                        $('#comment_list').empty();
                        _that.getCommentList();
                    }
                    $(".detail-bill").show();
                }
                mcShareObj.init($mcShare || {});
                statistics.doTrackPv();//埋点
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($lapplogin_url); return false; }
                lib.showError(res.e);
                $("body").removeClass("bodyClass");
                $(".art-sketch").hide();
                $("#detail").show();
                $(".pic").remove();
            },
            showLoadingFun: function () {
                lib.showLoading("加载中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    getCommentList: function () {
        // 初次加载
        var step = 1,
            unit = 10,//一组10条
            over = false,//所有数据
            loading = false;//加载状态
        var _that = this;
        getData(step);

        // 继续加载
        window.addEventListener('scroll', loadonnew, false);

        function loadonnew() {
            var h = document.documentElement.clientHeight,
                h1 = document.documentElement.scrollHeight,
                h2 = document.body.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 450 && !loading && !over && !isShowingComment) {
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
            if (step != 1)
                lib.showLoading("评论加载中");
            var postData = { MallID: $mid, aid: util.getQueryString("id"), pi: step, ps: unit };
            invokeAPI($SiteDomain_API + "comment/GetCommentList", postData, {
                successCallback: function (res) {
                    var html = "";
                    var count = res.d.length;
                    $.each(res.d, function (index, item) {
                        html += '<div class="comment_box" data-commentID=' + item.ID + " data-revertcount=" + item.RevertCount + '>';
                        if (item.IsSelection) {
                            html += '<div class="comment-top"><img src="../../assets/images/comm-top.png" alt="" width="100%"></div>';
                        }

                        $("#hHeight").html(item.Content);
                        var height = $("#hHeight").height() - 16;
                        var showAll = false;
                        if (height > 88) {
                            showAll = true;
                        }
                        html += '<div class="headPortrait"><img src="';
                        if (item.Avatar.toLowerCase().indexOf("http") > -1) {
                            html += item.Avatar.substr(item.Avatar.indexOf("//"));
                        }
                        else {
                            html += util.formatImgUrl(item.Avatar, 50, 50, 1, false, 80, "", 1)
                        }
                        html += '" alt=""></div>';
                        html += '<div class="comment_content"><div class="inner clearfixed"><span class="userName">' + item.NickName + '</span><span class="comment_time">' + revertTime(item.CreateTime) + '</span></div>';
                        html += '<p class="comment_info font14">' + item.Content + '</p>';
                        if (showAll) {
                            html += '<p class="comment_info-more">全文</p>';
                        }


                        if (item.PhotoList != null && item.PhotoList.length > 0) {
                            html += '<div class="comment-pic">';
                            $.each(item.PhotoList, function (index, item) {
                                html += '<img src="' + util.formatImgUrl(item, 88, 88, 1) + '" data-img="' + util.formatImgUrl(item, 750, 750) + '"  alt="">';
                            });
                            html += "</div>";
                        }

                        html += '<div class="comment-active-btn cor_f_1"><span class="' + (_that.canLikeComment(item.ID) ? "" : "cur") + '"><i class="Sicon-assist"></i>';
                        if (item.LikeCount > 999) {
                            html += '999+';
                        }
                        else {
                            html += item.LikeCount;
                        }

                        html += '</span><span class="gr"><i class="Sicon-comment"></i>回复</span></div>';

                        var revertCount = 0;
                        if (item.Revert != null && item.Revert.length > 0)
                            revertCount = item.Revert.length;


                        html += '<div class="per-comment dis_box bg_high_box cor_f_1"' + (revertCount <= 0 ? ' style="display:none !important"' : "") + '><div class="per-comment-icon"><i class="Sicon-comment"></i></div><div class="box_flex per-comment-flex">';
                        if (revertCount > 0) {
                            $.each(item.Revert, function (index, item) {
                                html += '<p class="per-infor" data-uid="' + item.UserID + '"><span class="name">' + item.NickName;
                                if (item.ToName != "") {
                                    html += ' </span><em class="reply"> 回复</em><span class="name"> ' + item.ToName + '：</span>';
                                }
                                else {
                                    html += '：</span>'
                                }
                                html += item.Content + "</p>";
                            });
                            var rc = parseInt(item.RevertCount);
                            if (rc > 2) {
                                html += '<p class="pre-infor reply-more">查看更多<span>' + (rc - 2) + '</span>条回复</p>';
                            }
                        }
                        html += "</div></div>";
                        html += "</div></div>";
                    })

                    // 添加新条目
                    $('#comment_list').append(html);

                    function showPic(elm, type) {
                        type = type == undefined ? true : type;
                        $(elm).on('click', '[data-img]', function () {
                            $('body').css('overflow', 'hidden');
                            var img = type ? $(this).closest(elm).find('[data-img]') : $(this);
                            var idx = img.index(this);
                            var html = '<div class="swiper-container mcPicShow" style="position:fixed;left:0;top:0;z-index:999;height:100%;width:100%;background:#000;"><div class="swiper-wrapper">';

                            img.each(function () {
                                html += '<div class="swiper-slide"><div class="swiper-zoom-container"><img data-src="' + this.getAttribute('data-img') + '" class="swiper-lazy"><div class="swiper-lazy-preloader"></div></div></div>';
                            })
                            if (type && img.length > 1) { html += '</div><div class="swiper-pagination swiper-pagination-white" style="text-align:center !important;"></div></div>'; }
                            $('body').append(html);
                            // 初始化
                            var swiper = new Swiper('.mcPicShow', {
                                zoom: true,
                                lazyLoading: true,
                                pagination: '.swiper-pagination',
                                initialSlide: idx   // 初始化高亮索引
                            });
                        });
                        $(document).on('click', '.mcPicShow', function () {
                            $('body').css('overflow', 'auto');
                            $('.mcPicShow').remove();
                        });
                    }
                    showPic('.comment-pic');

                    if (count < unit) {
                        if (step == 1) {
                            if (count > 0)
                                $(".comments-bottom").show();
                        }
                        else {
                            $(".comments-bottom").show();
                        }
                        over = true;
                    }

                    if (step == 1 && count > 0) {
                        $('.art-comments').show();
                    }

                    //调整滚动条位置
                    var _scrollTop = detailHeight > 0 ? detailHeight : myScrollTop;
                    detailHeight = 0;
                    if (step == 1 && _scrollTop != 0) {
                        document.body.scrollTop = _scrollTop;
                    }
                    // 加载结束
                    lib.hideLoading();
                    loading = false;
                },
                errorCallback: function (res) {
                    if (res.Code == 320) { app.gotoPage($login_url); return false; }
                    lib.showError(res.e);
                },
                showLoadingFun: function () {
                    //lib.showLoading();
                },
                hideLoadingFun: function () {
                    //lib.hideLoading();
                }
            }, 1);
        }
    },
    Like: function (obj) {
        if ($(obj).hasClass("cur")) return;
        var _that = this;
        var postData = { MallID: $mid, id: util.getQueryString("id") };
        invokeAPI($SiteDomain_API + "article/like", postData, {
            successCallback: function (res) {
                var lc = parseInt($(obj).text()) + 1;
                $(obj).addClass("cur").html('<i class="Sicon-assist"></i>' + lc);

                //写localstorage
                util.setLocalData(util.getQueryString("id") + "_AT" + "_" + _that.uid(), 1);
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($login_url); return false; }
                lib.showTip(res.e);
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    loadBigImages: function (obj) { //可以优化处，使用lazyload
        setTimeout(function () {
            $.each($(obj).find("img"), function (index, item) {
                var $item = $(item);
                $item.attr("src", $item.data("src"));
            });
        }, 500);
    },
    canLikeArticle: function () {
        return util.getLocalData(util.getQueryString("id") + "_AT" + "_" + this.uid()) != 1;
    },
    uid: function () {
        return util.getCookie("_uid") || "";
    },
    canLikeComment: function (id) {
        return util.getLocalData(id + "_CO" + "_" + this.uid()) != 1;
    }
}

//var $mcShare = {};
//评论部分js
var _comment = {
    imagesObj: {},
    images: [],
    init: function (isRevert) {
        if (isRevert != 1) {
            $(".photoboxs").show();
        }
        else {
            $(".photoboxs").hide();
        }
        var _that = this;

        $('input[name="filePhotoBox"]').makeThumb({
            width: 1500,
            height: 1500,
            success: function (dataURL, tSize, file, sSize, fEvt) {
                var index = $(this).data("id");
                var img = $(this).next();
                var fileInput = $(this);
                img.html('<img src="' + dataURL + '"/><i class="result_del"><i class="result_x"></i></i>');
                _that.imagesObj["p" + index] = dataURL;

                //按钮是否可点击
                _that.initButtonStatus();

                $('.result_del').unbind('click').bind('click', function () {//删除
                    deleteImages(this, _that);
                });
            }
        });
    },
    add: function () {
        var _that = this;
        _that.getImages();
        var img = [];
        var count = 0;
        var imageLength = this.images.length;
        if (imageLength > 0) {
            $.each(this.images, function (index, item) {
                File.UploadBase64(null, File.Img_folder, item, {
                    successCallback: function (res) {
                        count++;
                        img.push(File.Img_folder + "/" + res.filePath);
                        if (count == imageLength) {
                            var data = { mallid: $mid, aid: util.getQueryString("id"), pl: img, tn: toName, c: $("#ta3").val(), pid: commentID }
                            add(data);
                        }
                    },
                    errorCallback: function (err) {
                        console.log(err);
                    }
                })
            })
        }
        else {
            var data = { mallid: $mid, aid: util.getQueryString("id"), pl: [], tn: toName, c: $("#ta3").val(), pid: commentID }
            add(data);
        }
    },
    hasImage: function () {
        var count = 0;
        for (var key in this.imagesObj) {
            count++;
        }
        if (count == 0) {
            //$(".btn_send").addClass("disabled");
            return false;
        }
        else {
            //$(".btn_send").removeClass("disabled");
            return true;
        }
    },
    getImages: function () {
        this.images = [];
        for (var key in this.imagesObj) {
            var val = this.imagesObj[key]
            this.images.push(val);
        }
    },
    initButtonStatus: function () {
        this.getImages();
        var $text = $("#ta3");
        if ($.trim($text.val()) != "" || this.hasImage())
            $(".btn_send").removeClass("disabled");
        else
            $(".btn_send").addClass("disabled");
    },
    deleteImagesAndText: function () {
        //删除图片
        $('.result_del').each(function () {
            deleteImages(this, _comment);
        })
        //删除评论
        $("textarea").val("");
    }
}

var toName = "";
var lastToName = null; //保存上一次的toName
var commentID = 0;
var revertCount = 0;
var revertIndex = 0;
//var aname = ""; //文章标题
var myScrollTop = 0; //滚动条位置
var detailHeight = 0;//文章详情高度
var isShowingComment = false; //是否是在评论或回复页


var target = { toName: "", lastToName: null, isRevert: 0, lastIsRevert: null, commentID: 0, lastCommentID: null };

$(function () {
    //回复
    $("#comment_list").on("click", ".gr", function () {
        isShowingComment = true;
        target.toName = "";
        target.isRevert = 1;
        myScrollTop = document.body.scrollTop;
        target.commentID = commentID = $(this).parents(".comment_box").data("commentid");
        revertCount = $(this).parents(".comment_box").data("revertcount");

        if ((target.lastToName != null && target.toName != target.lastToName)
            || (target.lastIsRevert != null && target.lastIsRevert != target.isRevert)
            || (target.lastCommentID != null && target.lastCommentID != target.commentID)
            ) {
            _comment.deleteImagesAndText();
        }
        $("#w2 h3.tit").text("回复");
        gotoComment({ pl: "给个回复吧", revert: 1 });
    })

    //回复某个回复
    $('body').on('click', '.per-infor', function () {
        if ($(this).data("uid") == util.getCookie("_uid"))
            return false;

        isShowingComment = true;
        toName = $.trim($(this).find('span:first-child').text()).replace("：", "");
        target.isRevert = 1;
        myScrollTop = document.body.scrollTop;
        target.commentID = commentID = $(this).parents(".comment_box").data("commentid");
        revertCount = $(this).parents(".comment_box").data("revertcount");
        var text = "回复 " + toName;

        if ((target.lastToName != null && target.toName != target.lastToName)
        || (target.lastIsRevert != null && target.lastIsRevert != target.isRevert)
        || (target.lastCommentID != null && target.lastCommentID != target.commentID)
        ) {
            _comment.deleteImagesAndText();
        }
        $("#w2 h3.tit").text("回复");
        gotoComment({ pl: $.trim(text), revert: 1 });
    });

    //去评论
    $(".detail-bill").on("click", ".item#goComment", function () {
        isShowingComment = true;
        toName = "";
        target.commentID = commentID = 0;
        target.isRevert = 0;
        if ((target.lastToName != null && target.toName != target.lastToName)
        || (target.lastIsRevert != null && target.lastIsRevert != target.isRevert)
        || (target.lastCommentID != null && target.lastCommentID != target.commentID)
        ) {
            _comment.deleteImagesAndText();
        }
        detailHeight = $("#detail").height();
        myScrollTop = document.body.scrollTop;
        $("#w2 h3.tit").text("评论");
        gotoComment({ pl: "说说你的心声吧" });
    })

    function gotoComment(data) {
        if (!$IsLogin) {
            app.gotoPage($login_url); return false;
        }
        _comment.initButtonStatus();

        var $w2 = $("#w2");
        $w2.show().find("textarea").attr("placeholder", data.pl);
        $("#w1").hide();
        $("body").removeClass("bodyClass");
        _comment.init(data.revert || 0);
    }

    //查看更多回复
    $("#comment_list").on("click", ".reply-more", function () {
        app.gotoPage($SiteDomain + $mid + "/comment/detail?aid=" + util.getQueryString("id") + "&id=" + $(this).parents(".comment_box").data("commentid"));
    });

    //全文
    $("#comment_list").on("click", ".comment_info-more", function () {
        var $comment = $(this).siblings(".comment_info.font14");
        $comment.toggleClass("maxHeight")
        if ($comment.hasClass("maxHeight")) {
            $(this).html("收缩");
        }
        else {
            $(this).html("全文");
        }
    });


    //文章点赞
    $(".detail-bill .item:nth-child(2)").on("click", function () {
        _this.Like(this);
    })

    //评论点赞
    $(".art-comments").on("click", ".comment-active-btn span:nth-child(1)", function () {
        var data = { id: $(this).parents(".comment_box").data("commentid"), mallid: $mid, aid: util.getQueryString("id") };
        commentLike(data, this, _this.uid());
    })

    //大图片
    /*$('#comment_list').on("click", ".comment-pic img", function () {
        $('.mask').show();
        $(this).closest(".comment-pic").next().show().find("img").eq($(this).index()).show().siblings().hide();
    });
    */

    //隐藏大图片, 或者回复框
    $(document).on("click", ".mask, .big-img", function () {
        //隐藏大图片
        $('.mask').hide();
        $('.big-img').hide();
    });

    //-----------------回复页面的事件------------------
    //提交评论或回复
    $(".btn_send").on("click", function () {
        if ($(this).hasClass("disabled"))
            return;
        _comment.add();
    })

    //提交按钮是否可以点击
    $("#ta3").on("input propertychange", function () {
        if ($.trim($(this).val()) != "")
            $(".btn_send").removeClass("disabled");
        else
            $(".btn_send").addClass("disabled");
    });

    //回复页的返回
    $("#w2 .icon-back_previous").on("click", function () {
        isShowingComment = false;
        $("#w1").show();
        $("#w2").hide();
        $("body").addClass("bodyClass");
        target.lastToName = target.toName;
        target.lastClickIsRevert = target.isRevert;
        target.lastCommentID = target.commentID;
        document.body.scrollTop = myScrollTop;
    })
})

//添加评论
function add(data) {
    addComment(data, function (res) {
        isShowingComment = false;
        if (commentID > 0) {
            var html = "";
            if (revertCount < 2) {
                html += '<p class="per-infor" data-uid="' + _this.uid() + '"><span class="name">' + nickName;
                if (toName != "") {
                    html += ' </span><em class="reply"> 回复</em><span class="name"> ' + toName + '：</span>';
                }
                else {
                    html += '：</span>';
                }
                html += data.c + "</p>";

                $("[data-commentid='" + commentID + "']").find(".per-comment-flex").append(html);
            }

            $("[data-commentid='" + commentID + "']").find(".per-comment-flex").closest(".per-comment").show();
            $("[data-commentid='" + commentID + "']").data("revertcount", ++revertCount);

            if (revertCount > 2) {
                if (revertCount == 3)
                    $("[data-commentid='" + commentID + "']").find(".per-comment-flex").append('<p class="pre-infor reply-more">查看更多<span>' + (revertCount - 2) + '</span>条回复</p>');
                else
                    $("[data-commentid='" + commentID + "']").find(".reply-more span").html(revertCount - 2);
            }
            $("#w1").show().siblings().hide();
            $("textarea").val("");
            document.body.scrollTop = myScrollTop;
        }
        else {
            $("#w1").show().siblings().hide();
            $("textarea").val("");
            $("#comment_list").empty();
            $(".comments-bottom").hide();

            $('.result_del').each(function () {
                deleteImages(this, _comment);
            })

            _this.getCommentList();
        }
    }, function (res) {
        lib.showTip(res.e);
    });
}


function deleteImages(obj, _that) {
    $(obj).closest(".img").prev().val("");
    var index = $(obj).closest(".img").prev().data("id");
    $(obj).prev().remove();
    $(obj).remove();
    //按钮是否可点击
    delete _that.imagesObj["p" + index];
    _that.initButtonStatus();
}