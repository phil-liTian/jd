/// <reference path="../common.js" />
/// <reference path="../zepto.min.js" />
/// <reference path="../ejs.js" />
/// <reference path="../app.js?v=1.1" />
/// <reference path="../global.js" />
;
$st_isLazy = true;//是否延迟调用埋点方法
var $st_type = '';
if (util.getQueryString('t')) {
    if (util.getQueryString('t') == 1) {
        $st_type = 'activity';
    } else if (util.getQueryString('t') == 2) {
        $st_type = 'promotion';
    }
}

var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
//正常优惠是否存在数据
var GetProIndexListData = true;
//是否需要展示往期优惠列表（true：展示）
var IsLookBackShow = true;

var index = {
    cateAndProList: function () {
        statistics.doTrackPv({ currPn: $st_type });//埋点方法

        var hasData = true;
        var postData = {
            MallID: $mid,
            Type: _t
        };

        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetListIndex", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    res.d.ShareTitle = res.d.Title;
                    PAShare(res.d);
                    //$("title").html(res.d.Title);
                    //IOS 修改微信title无效方案
                    var $body = $('body');
                    document.title = res.d.Title == null ? (_t == 1 ? "活动列表" : "优惠列表") : res.d.Title;
                    var $iframe = $("<iframe style='display:none;' src='" + $SiteDomain_Res + "img/noimage2.png'></iframe>");
                    $iframe.on('load', function () {
                        setTimeout(function () {
                            $iframe.off('load').remove();
                        }, 0);
                    }).appendTo($body);

                    $('#proCateTitle').html(res.d.Title);
                    $('#proCateImage').attr('src', util.formatImgUrl(res.d.Photo, 750, 340));
                    $('tit font18').html(res.d.Title);

                    var tempCL = doT.template($('#CateListTemp').html());
                    var html = tempCL(res.d);
                    $("#proCateList").html(html);
                    //加载分类的“更多”样式
                    index.InitMore();

                    IsLookBackShow = res.d.IsLookBackShow;

                    index.proMotionList(pageIndex);

                }
            }
        });
    },
    //控制按钮显示
    showButtons: function () {
        if ($st_type != 'promotion') {
            $('#btnPromotionCouponRecords').hide();
        }
    },
    //正常活动优惠列表
    proMotionList: function (pindex) {
        if (over) {
            return false;
        }
        loading = true;
        var postData = {
            MallID: $mid,
            Type: _t,
            pageIndex: pindex,
            pageSize: pageSize,
            dataType: 0,
            orderField: 1
        };
        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetProIndexList", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res.d.PromotionModelList == null || res.d.PromotionModelList.length == 0) {
                    GetProIndexListData = false;
                    index.proMotionListLast(pageIndex);
                    if (!IsLookBackShow) {
                        $('#loadmsg').html('暂无数据');
                    }
                    over = true;
                }

                if (res.d.PromotionModelList.length < pageSize) {
                    index.proMotionListLast(pageIndex);
                    if (!IsLookBackShow) {
                        $('#loadmsg').html('以上为全部');
                    }
                    over = true;
                }
                pageIndex += 1;
                //展示优惠活动列表
                var tempL = doT.template($('#ListTemp').html());
                var html = tempL(res.d);
                $("#div_List").append(html);

                loading = false;//加载结束
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        }, 1);

    },

    //往期活动优惠列表
    proMotionListLast: function (pindex) {
        if (over) {
            return false;
        }
        if (!IsLookBackShow) {
            return false;
        }
        loading = true;
        //只会展示最新的十条过期优惠，所以直接将pageIndex设置为1
        //注：按照之前的逻辑，设置为其它值会有问题（不能直接衔接未过期优惠页码且每次会调用两次ajx，具体看页面js和接口）
        var postData = {
            MallID: $mid,
            Type: _t,
            pageIndex: 1,
            pageSize: pageSize,
            dataType: 1,
            orderField: 5
        };
        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetProIndexList", postData, {
            successCallback: function (res) {
                if ((res.d.PromotionModelList == null || res.d.PromotionModelList.length == 0) && GetProIndexListData == false) {
                    $('#loadmsg').html('暂无数据');
                    over = true;
                    return;
                }
                if (res.d.PromotionModelList == null || res.d.PromotionModelList.length == 0) {
                    over = true;
                }
                if (res.d.PromotionModelList.length < pageSize) {
                    over = true;
                }
                pageIndex += 1;

                //展示优惠活动列表
                var tempL = doT.template($('#ListTemp').html());
                var html = tempL(res.d)
                //显示“往期回顾”的标题
                if (res.d.PromotionModelList && res.d.PromotionModelList.length > 0) {
                    $("#div_wqhgTitle").show();
                }
                $("#shoplistDiv").append(html);

                loading = false;//加载结束
                if (over) {
                    $('#loadmsg').html('以上为全部');
                }
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        }, 1);

    },

    detailHref: function (id, version) {
       
        if (_t == 1) {//活动
            if (version == 2) {
                return $SiteDomain + $mid + '/activity/detailV2?id=' + id;
            } else {
                return $SiteDomain + $mid + '/activity/detail?id=' + id;
            }        
        }
        else if (_t == 2) {//优惠
            return $SiteDomain + $mid + '/promotion/detail?id=' + id;
        }
    },
    listToHref: function (id) {//列表
        return $SiteDomain + $mid + '/promotion/list?cateID=' + id + '&t=' + _t + '&orderF=5&subCateID=-1' + "&isNew=true";
    },
    getStatus: function (status) {//活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        if (status == 1) {
            return '进行中';
        } else if (status == 2) {
            return '即将开始';
        } else if (status == 3) {
            return '已结束';
        }
    },
    getStatusFlag: function (status) {//活动、优惠状态对应的标签class (1:进行中；2：即将开始；3：已结束)
        if (status == 1) {
            return 'flag2';
        } else if (status == 2) {
            return 'flag1';
        } else if (status == 3) {
            return 'flag3';
        }
    },
    //超过一定数量时，最后一个分类变为“更多”
    InitMore: function () {
        //图文类
        if ($(".chart_ex .item").length >= 9) {
            var $item7 = $(".chart_ex .item:eq(7)");  //第八个元素
            var $item7Html = $item7.html();
            var dataHref = $item7.attr("data-href");
            $item7.attr("data-href", "");
            //var itemHtml7 = "<img src='" + $SiteDomain + "assets/images/more.png' class='logopic'/><span class='font14 ellipsis'>更多</span>"
            var itemHtml7 = "<img src='" + $SiteDomain_Res + "2.0.0/smc_home/images/more.png' class='logopic'/><span class='font14 ellipsis'>更多</span>"
            $item7.html(itemHtml7);
            for (var i = 8; i < $(".chart_ex .item").length; i++) {
                $(".chart_ex .item:eq(" + i + ")").hide();
            }
            $item7.one("click", function () {
                $item7.attr("data-href", dataHref);
                $item7.html($item7Html);
                for (var i = 8; i < $(".chart_ex .item").length; i++) {
                    $(".chart_ex .item:eq(" + i + ")").show();
                }
                return false;
            })
        }
        //表格类
        if ($(".grid_ex .item").length >= 7) {
            var $item5 = $(".grid_ex .item:eq(5)");  //第六个元素
            var text = $item5.find("span").html();  //存储第六个元素的数据
            var dataHref = $item5.attr("data-href");
            $item5.attr("data-href","");
            for (var i = 6; i < $(".grid_ex .item").length; i++) {
                $(".grid_ex .item:eq(" + i + ")").hide();
            }
            $item5.find("span").html("更多");
            $item5.one("click", function () {
                $item5.attr("data-href", dataHref);
                $item5.find("span").html(text);
                for (var i = 6; i < $(".grid_ex .item").length; i++) {
                    $(".grid_ex .item:eq(" + i + ")").show();
                }
                return false;
            })
        }
    }
}

var loadNew = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        index.proMotionList(pageIndex);
    }
}
// 继续加载
window.addEventListener('scroll', loadNew, false);

$('#btnPromotionCouponRecords').bind('click', function (e) {
    app.gotoPage($SiteDomain + $mid + '/Promotion/PrizeList ');
})