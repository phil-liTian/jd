
var count = 10;//团购查询数量
var categoryID = util.getQueryString('cid');//分类编号
var lasttuanID = 0;//最后一个团购编号
var loading = false; //加载状态
var tuanListType = 0;//0精选模式  1小图模式
var prokind = new EJS({ text: $('#prokinds').html() });
var dropdown = new EJS({ text: $('#dropdown').html() });
var bigImage = new EJS({ text: $('#BigImages').html() });
var smallImage = new EJS({ text: $('#SmallImages').html() });
var _loadTuan = true;//是否加载团购，如果团购列表已到达尾部，不需要再加载
var _showSoldout = false;//显示已售馨
var cache = [];//缓存已在执行定时器的团购;
var intervalStarted = false;//定时器是否开启
//菜单滚动
var mySwiper = null;


var index = {
    get: function (first, isAppend) {//first:是否初次加载,isAppend：是否是继续加载
        if (!_loadTuan)
            return;
        index.getRecommend();//查询推荐位
        var postData = {
            MallId: $mid,
            CategoryId: categoryID,
            PageIndex: lasttuanID,
            Count: count,
            QueryCategory: false,
            QueryListType: false
        };
        if (first) {//初次加载
            postData.QueryCategory = true;
            postData.QueryListType = true;
        }
        // 加载中
        loading = true;

        invokeAPI($SiteDomain_API + "Tuan/List", postData, {
            successCallback: function (res) {
                var result = res.d;
                _showSoldout = result.ShowSoldout;
                if (first) {
                    var prokindHtml = prokind.render({ Categories: result.Categories, cid: categoryID });
                    var dropdownHtml = dropdown.render({ Categories: result.Categories, cid: categoryID });
                    $('#prokind').append(prokindHtml);
                    mySwiper = new Swiper('.swiper-container', {
                        slidesPerView: 4,
                        onClick: function (swiper) {
                            var index = swiper.clickedIndex;
                            var idx = Math.max(0, swiper.clickedIndex - 2);
                            swiper.slideTo(idx, 200, false);
                            swiper.slides.removeClass('cur');
                            $(swiper.clickedSlide).addClass('cur');
                            $(".t_submenu dd").eq(index).addClass("fc_default").siblings().removeClass("fc_default")
                        }
                    });
                    $("#dropdownMenu").append(dropdownHtml);
                    if (result.TuanListType != null)
                        tuanListType = result.TuanListType;

                    var switchbtnclass = tuanListType == 0 ? 'Sicon-charttype' : 'Sicon-graphics';
                    $('#listtype').addClass(switchbtnclass);
                }
                //if (!util.isNullOrEmpty(result.CurrentCategoryImage)){
                //    $('#CurrentCategoryImage').attr('src', util.formatImgUrl(result.CurrentCategoryImage), 750, 160);
                //    $('#CurrentCategoryImage').show();
                //}
                //else
                //    $('#CurrentCategoryImage').hide();

                var html = '';
                if (result.Tuans == null || result.Tuans.length == 0) {
                    _loadTuan = false;
                    if (first || !isAppend) {
                        html += "<div class=\"nodata\">暂无数据</div>";
                        $('#loadmsg').text('');
                    } else {
                        $('#loadmsg').html('以上为全部');
                    }
                } else {
                    $('#loadmsg').html('<span>正在加载中...</span>');
                    lasttuanID += 1;
                    html = index.handel(result.Tuans, isAppend, result.ServerTime);
                    if (result.Tuans.length < count) {
                        _loadTuan = false;
                        $('#loadmsg').html('以上为全部');
                    }
                }

                if (isAppend) {
                    $('#grouponlist').append(html);
                }
                else {
                    $('#grouponlist').html(html);
                }
                // 加载结束
                loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        })
    },
    handel: function (data, isAppend,serverTime) {
        var html = '';
        var tuans = [];
        for (var j in data) {
            var tuan = data[j];
            tuan.ServerTime = serverTime;
            var activityDetails = tuan.ActivityInfo.activityDetails;
            if (activityDetails.length > 0) {
                activityDetails.forEach(element => {
                    if (element.ActivityTagName.length > 5) {
                        element.ActivityTagName = element.ActivityTagName.substring(0, 5)
                    }
                });
            }
            tuans.push(tuan);
        }
        if (tuanListType == 0) {//大图模式
            html = bigImage.render({ data: tuans });
        } else {
            html = smallImage.render({ data: tuans });
        }
        handleInterval(data, isAppend, serverTime);
        //$.each(data, function (i, item) {
        //    if (item.Type == 3) {
        //        var start = +new Date(item.BeginTime * 1000);//团购开始时间
        //        var end = +new Date(item.EndTime * 1000);//团购结束时间
        //        if (tuanListType == 0) {
        //            countdown2(item.Id, start, end);
        //        } else {
        //            countdown1(item.Id, start, end);
        //        }
        //    }
        //})
        return html;
    },
    showSoldout: function () {
        return _showSoldout;
    },
    getRecommend: function () {
        $('#CurrentCategoryImage').hide();
        $(document).tapUnDelegate('#CurrentCategoryImage');
        if (categoryID == null || categoryID == 0)
            return;
        var postData = {
            RefID: categoryID,
            MallID: $mid,
            ModuleID: 3,
            SubModuleID: 31
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.Photo != null) {
                    $('#CurrentCategoryImage').attr('src', util.formatImgUrl(res.d.Photo), 750, 160);

                    if (res.d.ResUrl != null) {
                        $(document).tapDelegate('#CurrentCategoryImage', function () {
                            app.gotoPage(res.d.ResUrl);
                        });
                    }
                    $('#CurrentCategoryImage').show();
                }
            }
        });
    },
    getShare: function () {
        var postData = {
            MallID: _mid
        };
         //获取分享数据
        invokeAPI($SiteDomain_API + "Tuan/TuanHomeShare", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var data = res.d;
                    if (data.Title)
                        $mcShare.Title = data.Title;

                    if (data.Content) {
                        $mcShare.Content = data.Content;
                    }
                    else {
                        $mcShare.Content = "超多爆款，超高人气，快来团到你想要的！";
                    }
                    if (data.Picture) {
                        $mcShare.Image = util.formatFullImgUrl(data.Picture, 100, 100, 1);
                    }
                    else {
                        $mcShare.Image = util.formatFullImgUrl("sp_mall/6e/5b/od/3b-0f45-4ec9-8bbb-953228400d93.png", 100, 100, 1);
                    }
                    mcShareObj.init($mcShare || {});//底部分享栏组件化
                    initHeaderRightAppShareHeader();
                }
            }
        });    
    }
}

//小图模式团购倒计时处理 弃用
function countdown1(obj, start, end) {
    var dateNow = +new Date();
    var status = "#s" + obj;
    var num = "#num" + obj;
    if ($(status).html() == null) {
        setTimeout(function () {
            countdown1(obj, start, end);
        }, 1000);
    }
    if (tuanListType == 1) {
        if (dateNow < start) {//团购未开始
            var leftTime = parseInt((start - dateNow) / 1000);
            var day = parseInt(leftTime / 3600 / 24)+1;
            var html = '';
            if (day == 1) {//团购开始倒计时
                html = '<span class="time">距开始还有<span class="start">' + wen(leftTime) + '</span><span class="fc_default font14 fr">秒杀！</span></span>';
            } else {//距团购开始大于一天
                html = '<span>还有<em class="fc_default font16">' + day + '</em>天开抢</span><span class="fc_default font14 fr">秒杀！</span>';
            }
            $(status).html(html);
            setTimeout(function () {
                countdown1(obj, start, end);
            }, 1000);
        } else if (dateNow < end) {//团购进行中
            var leftTime = parseInt((end - dateNow) / 1000);
            var day = parseInt(leftTime / 3600 / 24)+1;
            $(num).html('<i class="Sicon-fire"></i>疯狂抢购中！');
            var html = '';
            if (day == 1) {//团购开始倒计时
                html = '<span class="time">距结束仅剩<span>' + wen(leftTime) + '</span></span><span class="fc_default font14 fr">秒杀！</span>';
            } else {//距团购开始大于一天 
                html = '<span>距结束还有<em class="fc_default font16">' + day + '</em>天</span><span class="fc_default font14 fr">秒杀！</span>';
            }
            $(status).html(html);
            setTimeout(function () {
                countdown1(obj, start, end);
            }, 1000);
        } else {//团购结束
            $(num).html('<i class="Sicon-fire"></i>已结束');
            $(status).html(' <span class="discount" style="border-color: transparent !important;"></span><span class="fc_default font14 fr">秒杀！</span>');
        }
    }
}

//大图模式团购倒计时处理 弃用
function countdown2(obj, start, end) {
    var dateNow = +new Date();
    var status = "#b" + obj;
    var num = "#num" + obj;
    if ($(status).html() == null) {
        setTimeout(function () {
            countdown2(obj, start, end);
        }, 1000);
    }
    if (tuanListType == 0) {
        if (dateNow < start) {//团购未开始
            var leftTime = parseInt((start - dateNow) / 1000);
            var day = parseInt(leftTime / 3600 / 24)+1;
            var html = '';
            $(status).attr("class", "tag3");
            if (day == 1) {//团购开始倒计时
                html = '<p class="tit">距开始时间还有</p><p class="time">' + wen(leftTime) + '</p>';
            } else {//距团购开始大于一天
                html = '<h2 class="font14">还有' + day + '天开抢！</h2>';
            }
            $(status).html(html);
            setTimeout(function () {
                countdown2(obj, start, end);
            }, 1000);
        } else if (dateNow < end) {//团购进行中
            var leftTime = parseInt((end - dateNow) / 1000);
            var day = parseInt(leftTime / 3600 / 24)+1;
            $(num).html('<i class="Sicon-fire"></i>疯狂抢购中！');
            var html = '';
            $(status).attr("class", "tag3 end");
            if (day == 1) {//团购开始倒计时
                html = '<p class="tit">距结束时间仅剩</p><p class="time">' + wen(leftTime) + '</p>';
            } else {//距团购开始大于一天
                html = '<h2 class="font14">距结束还有' + day + '天</h2>';
            }
            $(status).html(html);
            setTimeout(function () {
                countdown2(obj, start, end);
            }, 1000);
        } else {//团购结束
            $(num).html('<i class="Sicon-fire"></i>已结束');
            $(status).attr("class", "tag2");
            $(status).html('<h2 class="font16">已结束</h2>');
        }
    }
}

var wen = function (leftTime) {
    var s = leftTime % 60;
    var m = parseInt(leftTime / 60 % 60);
    var h = parseInt(leftTime / 3600 % 24);

    var ss = s < 10 ? ('0' + s) : s;
    var mm = m < 10 ? ('0' + m) : m;
    var hh = h < 10 ? ('0' + h) : h;

    var html = '<em>' + hh + '</em>:<em>' + mm + '</em>:<em>' + ss + '</em>';

    return html;
}

//点击分类
var categoryClick = function (cid,obj) {
    lasttuanID = 0;
    categoryID = cid;
    //categoryID = $(obj).attr('data');
    //var cur = isdrop ? 'fc_default' : 'cur';
    //$(obj).addClass(cur).siblings().removeClass(cur);
    $("div[data-id='" + categoryID + "']").addClass('cur').siblings().removeClass('cur');

    // $(obj).addClass('fc_default').siblings().removeClass('fc_default');
    $("dd[data-id='" + categoryID + "']").addClass('fc_default').siblings().removeClass('fc_default');
    if (obj) {
        var idx = $(obj).index();
        if (idx > 4) {
            mySwiper.slideTo(idx - 3, 200, false);
        } else {
            mySwiper.slideTo(0, 200, false);
        }
    }
    $(".t_submenu").hide();
    _loadTuan = true;
    index.get(false, false);
};
//处理定时器
var handleInterval = function (tuans, isAppend, serverTime) {
    if (!isAppend)
        cache = [];
    if (tuans == null || tuans.length == 0)
        return;

    for (var j in tuans) {
        var tuan = tuans[j];
        if (tuan.Type == 3) {
            var start = +new Date(tuan.BeginTime * 1000);//团购开始时间
            var end = +new Date(tuan.EndTime * 1000);//团购结束时间
            cache.push({
                status: "#" + (tuanListType == 0 ? "b" : "s") + tuan.Id,
                num: "#num" + tuan.Id,
                start: start,
                end: end,
                serverTime: serverTime,
                stock:tuan.Stock
            });
        }
    }
    if (intervalStarted || cache.length == 0)
        return;
    intervalStarted = true;
    //todo 开启定时器
    timeInterval();
}
//团购倒计时定时器
var timeInterval = function () {
    setInterval(function () {
        if (cache.length == 0)
            return;
        for (var i in cache) {
            var tuan = cache[i];
            tuan.serverTime += 1;
            var dateNow = +new Date(tuan.serverTime*1000);
            //大图
            if (dateNow < tuan.start) {//团购未开始
                var leftTime = parseInt((tuan.start - dateNow) / 1000);
                var day = parseInt(leftTime / 3600 / 24);
                var html = '';
                if (tuanListType == 0)
                    $(tuan.status).attr("class", "tag3");
                if (day == 0) {//团购开始倒计时
                    if (tuanListType == 0)
                        html = '<p class="tit">距开始时间还有</p><p class="time">' + wen(leftTime) + '</p>';
                    else
                        html = '<span class="time">距开始还有<span class="start">' + wen(leftTime) + '</span><span class="fc_default font14 fr">秒杀！</span></span>';
                } else {//距团购开始大于一天
                    if (tuanListType == 0)
                        html = '<h2 class="font14">还有' + day + '天开抢！</h2>';
                    else
                        html = '<span>还有<em class="fc_default font16">' + day + '</em>天开抢</span><span class="fc_default font14 fr">秒杀！</span>';
                }
                $(tuan.status).html(html);
            } else if (dateNow < tuan.end) {//团购进行中
                var endTime = parseInt((tuan.end - dateNow) / 1000);
                var endday = parseInt(endTime / 3600 / 24);
                $(tuan.num).html('');
                if (tuan.stock > 0) {
                    $(tuan.num).html('<i class="Sicon-fire"></i>疯狂抢购中！');
                }
                var inghtml = '';
                if (tuanListType == 0)
                    $(tuan.status).attr("class", "tag3 end");
                if (endday == 0) {//团购开始倒计时
                    if (tuanListType == 0)
                        inghtml = '<p class="tit">距结束时间仅剩</p><p class="time">' + wen(endTime) + '</p>';
                    else
                        inghtml = '<span class="time">距结束仅剩<span>' + wen(endTime) + '</span></span><span class="fc_default font14 fr">秒杀！</span>';
                } else {//距团购开始大于一天
                    if (tuanListType == 0)
                        inghtml = '<h2 class="font14">距结束还有' + endday + '天</h2>';
                    else
                        inghtml = '<span>距结束还有<em class="fc_default font16">' + endday + '</em>天</span><span class="fc_default font14 fr">秒杀！</span>';
                }
                $(tuan.status).html(inghtml);
            } else {//团购结束
                $(tuan.num).html('<i class="Sicon-fire"></i>已结束');
                if (tuanListType == 0) {
                    $(tuan.status).attr("class", "tag2");
                    $(tuan.status).html('<h2 class="font16">已结束</h2>');
                } else
                    $(tuan.status).html(' <span class="discount" style="border-color: transparent !important;"></span><span class="fc_default font14 fr">秒杀！</span>');
            }
        }

    }, 1000);
}

//切换模式
$(document).tapDelegate('#listtype', function () {
    tuanListType = tuanListType == 0 ? ++tuanListType : --tuanListType;
    var switchbtnclass = tuanListType == 0 ? 'Sicon-charttype' : 'Sicon-graphics';
    $('#listtype').attr('class', switchbtnclass);

    lasttuanID = 0;
    _loadTuan = true;
    index.get(false, false);
});
//菜单展开
$(".switchbtn").click(function () {
    $(".t_submenu").show();
});
//$(".t_submenu>dl>dd").click(function () {
//    var cid = $(this).data('id');
//    categoryClick(cid);
//    var idx = $(this).index();
//    //$(this).addClass("fc_default").siblings().removeClass("fc_default");
//    //$(this).parents(".t_submenu").prev(".prokind").find(".swiper-slide").eq(idx - 1).addClass("cur").siblings().removeClass("cur");
//    if (idx > 4) {
//        mySwiper.slideTo(idx - 3, 200, false);
//    } else {
//        mySwiper.slideTo(0, 200, false);
//    }
//    $(".t_submenu").hide();
//});
//菜单折叠
$(".t_submenu").click(function () {
    $(".t_submenu").hide();
}); 
$(".arrow-b").click(function () {
    $(".t_submenu").hide();
}); 