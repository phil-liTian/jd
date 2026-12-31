;
var myscroll0 = null;
var myscroll1 = null;
var myscroll2 = null;
var myscroll3 = null;
var loading = false; //加载状态
$st_isLazy = true;//是否延迟调用埋点方法
var $st_type = '';
if (util.getQueryString('t')) {
    if (util.getQueryString('t') == 1) {
        $st_type = 'activity';
    } else if (util.getQueryString('t') == 2) {
        $st_type = 'promotion';
    }
}

var list = {
    //分类数据临时存储变量
    ClassifyData: {},
    //一级菜单数据
    OneClassifyData: [],
    //二级菜单数据
    TowClassifyData: new HashMap(),
    //正常页数
    pageIndex: 0,
    //数量
    pageSize: 10,
    //是否结束加载数据（正常）
    isOver: false,
    //是否结束加载数据（往期回顾）
    isOldOver: false,
    //是否需要展示往期优惠列表（true：展示）
    IsLookBackShow: true,
    //本地存储数据Key
    localDataName: "promotion/list" + $mid,
    //本地存储数据
    localData: {
        //一级分类ID
        oneID: -1,
        //二级分类ID
        towID: -1,
        //活动时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
        timeType: 0,
        //是否需要报名 null：不限制 true:需要 false：不需要
        isNeedSign: null,
        //排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
        orderField: 1,
    },
    //初始化
    init: function () {
        statistics.doTrackPv({ currPn: $st_type });//埋点方法
        //是否为第一次进入页面
        if (util.getQueryString("isNew") == "true" || localStorage[list.localDataName] == undefined) {
            //取得一级分类ID
            list.localData.oneID = util.getQueryString("cateID");
            //取得二级分类ID
            list.localData.towID = util.getQueryString("subCateID") == 0 ? null : util.getQueryString("subCateID");
            localStorage[list.localDataName] = JSON.stringify(list.localData);
            //更新URL
            history.replaceState(null, document.title, location.href.replace('&isNew=true', ''));
        } else {
            list.localData = $.parseJSON(localStorage[list.localDataName]);
            list.UpdateCategoryID(list.localData.oneID, list.localData.towID, util.getQueryString("t"), false);
            $("#li_TimeType0").removeClass("cur");
            list.UpdateTimeType(list.localData.timeType, false);
            $("#li_TimeType" + list.localData.timeType).addClass("cur");
            list.UpdateIsNeedSign(list.localData.isNeedSign, false);
            $("#li_IsNeedSign" + list.localData.isNeedSign).addClass("cur");
            list.UpdateOrderField(list.localData.orderField, false);
            $("#li_OrderField2" + list.localData.orderField).addClass("cur");
            if (list.localData.timeType == 0 && list.localData.isNeedSign != null) {
                $("#cite_FilterMenu").text($("#li_IsNeedSign" + list.localData.isNeedSign).text());
            }
        }
        list.LoadCategory();
        //  list.LoadPromotionOrActivityList(false);
        // 继续加载
        window.addEventListener('scroll', loadonnew, false);
        function loadonnew() {
            var h = document.documentElement.clientHeight;
            var h1 = document.documentElement.scrollHeight;
            var h2 = document.body.scrollTop || document.documentElement.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400 && !loading) {
                list.LoadPromotionOrActivityList(true);
            }
        }
        if (util.getQueryString("t") == 2) {
            $(".nav-sear").addClass('nav-sec');
            $("#h_HeadTitle").text("优惠列表");
        } else {
            $("#h_HeadTitle").text("活动列表");
        }
    },
    //加载分类
    LoadCategory: function () {
        var postData = {};
        var url = $SiteDomain_Promotion_API + "Promotion/GetCategoryListAll?mallID=" + $mid + "&type=" + util.getQueryString("t");
        invokeAPI(url, postData, {
            successCallback: function (res) {
                $(res.d).each(function (index, item) {
                    if (item.ID == -2) {
                        if (util.getQueryString("t") == "2") {
                            res.d.ShareTitle = "优惠列表";
                        } else if (util.getQueryString("t") == "1") {
                            res.d.ShareTitle = "活动列表";
                        }
                        res.d.SharePhoto = item.TypeIcon;
                        PAShare(res.d);
                    }
                    //所有item的IsLookBackShow都一样，都是基于根结点来的
                    list.IsLookBackShow = item.IsLookBackShow;
                    if (item.ParentID == -1) {
                        list.OneClassifyData.push(item);
                        $(res.d).each(function (index, item1) {
                            if (item1.ParentID == item.ID) {
                                list.TowClassifyData.put(item.ID, item1);
                            }
                        });
                        if (!list.TowClassifyData.containsKey(item.ID)) {
                            list.TowClassifyData.put(item.ID, null);
                        }
                    }
                });

                list.ClassifyData = res.d;
                //var html = new EJS({ text: $("#ClassifyTemplate").html() }).render({ data: res.d });
                var tempOC = doT.template($('#ClassifyTemp').html());
                var html = tempOC(res.d);
                $("#div_Classify").html(html);

                list.initMenu();

                if (list.localData.towID == null || list.localData.towID == -1) {
                    if (list.localData.oneID != -2) {
                        $("#div_ClassifyMenu").addClass("cur");
                        $("#div_ClassifyMenu").addClass("curr");
                    }
                    $("#cite_ClassifyMenu").text($("#li_OneLevel" + list.localData.oneID).text());
                    $("#li_OneLevel" + list.localData.oneID).addClass("cur");
                    $("#li_TowLevel" + list.localData.oneID).addClass("cur");
                    $("div[gid='showsec" + list.localData.oneID + "']").attr("style", "overflow: hidden; display: block;");
                } else {
                    $("#div_ClassifyMenu").addClass("cur");
                    $("#div_ClassifyMenu").addClass("curr");
                    $("#cite_ClassifyMenu").text($("#li_TowLevel" + list.localData.towID).text());
                    $("#li_OneLevel" + list.localData.oneID).addClass("cur");
                    $("#li_TowLevel" + list.localData.towID).addClass("cur");
                    $("div[gid='showsec" + list.localData.oneID + "']").attr("style", "overflow: hidden; display: block;");
                }
                list.LoadPromotionOrActivityList(false);// 菜单完了 再加载 列表
            }
        });
    },
    //初始化菜单
    initMenu: function () {
        function initIscroll(idx) {
            if (idx == 0) {
                if ($("#list-news-inner1").length > 0) {
                    var i = $("#list-news-inner1 >ul .cur").index();
                    if (myscroll0 != null) {
                        myscroll0.destroy();
                    }
                    if (myscroll1 != null) {
                        myscroll1.destroy();
                    }
                    myscroll0 = new IScroll("#list-news-inner1", { mouseWheel: true, scrollbars: true });
                    myscroll1 = new IScroll("#showsec" + i, { mouseWheel: true, scrollbars: true });
                } else {
                    new IScroll("showbox_0", { mouseWheel: true, scrollbars: true });
                }
            } else if (idx == 1) {
                if ($("#list-news-inner").length > 0) {
                    var j = $("#list-news-inner >ul .cur").index();
                    if (myscroll0 != null) {
                        myscroll0.destroy();
                    }
                    if (myscroll2 != null) {
                        myscroll2.destroy();
                    }
                    myscroll0 = new IScroll("#list-news-inner", { mouseWheel: true, scrollbars: true });
                    myscroll2 = new IScroll("#showsecc" + j, { mouseWheel: true, scrollbars: true });
                } else {
                    new IScroll("#showbox_1", { mouseWheel: true, scrollbars: true });
                }
            } else {
                if (myscroll3 != null) {
                    myscroll3.destroy();
                }
                myscroll3 = new IScroll('#showbox_' + idx, { mouseWheel: true, scrollbars: true });
            }
        }

        $(".nav-sear .section").click(function (e) {
            $(".nav-sear .section").removeClass("cur");
            var idx = $(this).index();
            $('.show-box').hide();
            $('.searbox_mask').show();
            $(this).addClass('cur');
            //$("#showbox_" + idx).show();
            $("#showbox_0").show()
            $('.js-pop').hide()
            $('.js-pop').eq(idx).show()
            initIscroll(idx);
        });

        $(".sear_showbox,.searbox_mask").css("top", $(".hd_nav").height());//js读取高度，为了微信合并头部

        $('.searbox_mask').click(function () {
            $(this).hide();
            //$(".nav-sear .section").removeClass('cur');
            $('.show-box').hide();
            if ($("#cite_ClassifyMenu").text() == "分类") {
                $("#div_ClassifyMenu").removeClass('cur');
            }

            if ($("#cite_FilterMenu").text() == "筛选") {
                $("#div_FilterMenu").removeClass('cur');
            }

            if ($("#cite_SortMenu").text() == "排序") {
                $("#div_SortMenu").removeClass('cur');
            }
        });

        /*分类*/
        $("#showbox_0 #list-news-inner1 li,#list-news-inner li").click(function () {
            listclick(this)
        });

        function listclick(item) {
            var _this = $(item);
            var $parent = _this.closest('.iscla-one'), id = $parent.attr('id'), $rightItem = $parent.next('.iscla-tw')
            var idx = $(item).index();
            var $curRight = $rightItem.find(".submenu").eq(idx);
            var rightId = $curRight.attr('id')

            $("#" + id + " li").removeClass("cur");
            _this.addClass("cur");
            $rightItem.find(".submenu").hide();
            $curRight.show();

            if (myscroll1 != null) {
                myscroll1.destroy();
            }
            myscroll1 = new IScroll('#' + rightId, { mouseWheel: true, scrollbars: true });
        }

        //});
        $("#showbox_0 .submenu li").click(function () {
            $('#showbox_0 .submenu li').removeClass("cur");
            $(this).addClass("cur");
            setTimeout(function () {
                $("#showbox_0").hide();
                $(".searbox_mask").hide();
            }, 200);
            //$(".nav-sear .section").removeClass("cur");
        });
        //如果当前是活动则初始化筛选，否则不初始化筛选
        if (util.getQueryString("t") == 1) {
            /*筛选*/
            $("#showbox_1 .iscla-one li").click(function () {
                var _this = $(this);
                var height = $("#showbox_1 .iscla-one").css("height");
                var idx = $(this).index();
                $("#showbox_1 .submenu").hide();
                $("#showbox_1 .submenu").eq(idx).show();
                $("#showbox_1 li").removeClass("cur");
                $(this).addClass("cur");
                myscroll2.destroy();
                myscroll2 = new IScroll('#showsecc' + idx, { mouseWheel: true, scrollbars: true });
            });
            $("#showbox_1 .submenu li").click(function () {
                $('#showbox_1 .submenu li').removeClass("cur");
                $(this).addClass("cur");
                setTimeout(function () {
                    $("#showbox_1").hide();
                    $(".searbox_mask").hide();
                }, 300);
                //$(".nav-sear .section").removeClass("cur");
            });
        } else {
            $("#div_FilterMenu").hide();
        }

        //排序
        $(".searsub-list li").click(function () {
            $(".searsub-list li").removeClass("cur");
            $(this).addClass("cur");
            setTimeout(function () {
                $("#showbox_0").hide();
                //$("#showbox_2").hide();
                $(".searbox_mask").hide();
            }, 200);
            //$(".nav-sear .section").removeClass("cur");
        });
        document.querySelector('.sear_showbox') && document.querySelector('.sear_showbox').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        document.querySelector('.hd_nav') && document.querySelector('.hd_nav').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
        document.querySelector('.searbox_mask') && document.querySelector('.searbox_mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);//禁止阴影滚动
    },
    //更新选中分类筛选条件 level 1：一级 2：二级
    UpdateCategoryID: function (oneid, towid, level, isLoadData) {
        if (typeof (isLoadData) == "undefined" || isLoadData == null) {
            isLoadData = true;
        }
        if (level == 1) {
            list.localData.oneID = oneid;
            list.localData.towID = -1;
            if (oneid == -2) {
                $("#div_ClassifyMenu").removeClass("curr");
                $("#div_ClassifyMenu").removeClass("cur");
            } else {
                $("#div_ClassifyMenu").addClass("curr");
            }

            $("#cite_ClassifyMenu").text($("#li_OneLevel" + oneid).text());
            $(".searbox_mask").hide(500);
            $(".sear_showbox").hide(500);
        } else if (level == 2) {
            list.localData.oneID = oneid;
            list.localData.towID = towid;
            //$("#div_ClassifyMenu").addClass("curr");
            $("#cite_ClassifyMenu").text($("#li_TowLevel" + towid).text());
        }
        localStorage[list.localDataName] = JSON.stringify(list.localData);
        list.resetPageAndOverStatus();
        if (isLoadData) {
            list.LoadPromotionOrActivityList(false);
        }
    },
    //更新活动时间筛选条件
    UpdateTimeType: function (timeType, isLoadData) {
        if (timeType == null) {
            return;
        }
        if (typeof (isLoadData) == "undefined" || isLoadData == null) {
            isLoadData = true;
        }
        list.localData.timeType = timeType;
        list.localData.isNeedSign = null;
        list.resetPageAndOverStatus();
        if (isLoadData) {
            list.LoadPromotionOrActivityList(false);
        }
        localStorage[list.localDataName] = JSON.stringify(list.localData);
        if ($("#li_TimeType" + timeType).text() == "全部活动时间") {
            $("#cite_FilterMenu").text("筛选");
            $("#div_FilterMenu").removeClass("cur");
            $("#div_FilterMenu").removeClass("curr");
        } else {
            $("#div_FilterMenu").addClass("curr");
            $("#cite_FilterMenu").text($("#li_TimeType" + timeType).text());
        }
    },
    //更新报名筛选条件
    UpdateIsNeedSign: function (isNeedSign, isLoadData) {
        if (isNeedSign == null) {
            return;
        }
        if (typeof (isLoadData) == "undefined" || isLoadData == null) {
            isLoadData = true;
        }
        list.localData.isNeedSign = isNeedSign;
        list.localData.timeType = 0;
        list.resetPageAndOverStatus();
        if (isLoadData) {
            list.LoadPromotionOrActivityList(false);
        }
        localStorage[list.localDataName] = JSON.stringify(list.localData);
        if ($("#li_IsNeedSign" + isNeedSign).text() == "全部") {
            $("#cite_FilterMenu").text("筛选");
            $("#div_FilterMenu").removeClass("cur");
            $("#div_FilterMenu").removeClass("curr");
        } else {
            $("#div_FilterMenu").addClass("curr");
            $("#cite_FilterMenu").text($("#li_IsNeedSign" + isNeedSign).text());
        }
    },
    //更新排序筛选条件
    UpdateOrderField: function (orderField, isLoadData) {
        if (typeof (isLoadData) == "undefined" || isLoadData == null) {
            isLoadData = true;
        }
        list.localData.orderField = orderField;
        list.resetPageAndOverStatus();
        if (isLoadData) {
            list.LoadPromotionOrActivityList(false);
        }
        localStorage[list.localDataName] = JSON.stringify(list.localData);
        if ($("#li_OrderField" + orderField).text() == "默认排序") {
            $("#cite_SortMenu").text("排序");
            $("#div_SortMenu").removeClass("cur");
            $("#div_SortMenu").removeClass("curr");
        } else {
            $("#div_SortMenu").addClass("curr");
            $("#cite_SortMenu").text($("#li_OrderField" + orderField).text());
        }
    },

    // 加载优惠或活动集合 isPage 是否为分页加载
    LoadPromotionOrActivityList: function (isPage) {
        //往期加载完
        if (list.isOldOver) {
            return;
        }

        // 需加载往期 + 有效期活动数据 + 往期未加载完
        if (list.IsLookBackShow && list.isOver && !list.isOldOver) {
            list.Load_Old_PromotionOrActivityList();
        }

        //有效期数据加载完
        if (list.isOver) {
            return;
        }

        loading = true;
        list.pageIndex++;
        var postData = {};
        postData.MallID = $mid;
        postData.Type = util.getQueryString("t");
        postData.shopID = null;
        postData.CategoryID = list.localData.oneID;
        postData.SubCategoryID = list.localData.towID == 0 ? null : list.localData.towID;
        postData.pageIndex = list.pageIndex;
        postData.pageSize = list.pageSize;
        postData.orderField = list.localData.orderField;
        postData.timeType = list.localData.timeType;
        postData.isNeedSign = list.localData.isNeedSign;
        postData.dataType = 0;
        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetList", postData, {
            successCallback: function (res) {
                var proList = res.d.PromotionModelList ? res.d.PromotionModelList : [];
                if ((proList.length == 0) && $("#div_displayStyle").html() == "") {
                    if (!list.IsLookBackShow) {
                        $('#loadmsg').html('暂无数据');
                        return;
                    }
                }
                var tempOC = doT.template($('#displayStyleTemp').html());
                var html = tempOC(res.d)
                if (isPage) {
                    $("#div_displayStyle").append(html);
                } else {
                    $("#div_displayStyle").html(html);
                }
                if (proList.length < list.pageSize) {
                    list.isOver = true;
                    if (!list.IsLookBackShow) {
                        $("#loadmsg").html("以上为全部");
                        return;
                    }

                }
                // 加载结束
                loading = false;

                // 需加载往期 + 有效期活动数据 + 往期未加载完
                if (list.IsLookBackShow && list.isOver && !list.isOldOver) {
                    list.Load_Old_PromotionOrActivityList();
                }
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //加载优惠或活动集合（往期回顾）（只取最新的一页10条数据就行）
    Load_Old_PromotionOrActivityList: function () {

        loading = true;
        //list.isOldOver = true;
        //list.pageIndex++;

        var postData = {};
        postData.MallID = $mid;
        postData.Type = util.getQueryString("t");
        postData.shopID = null;
        postData.CategoryID = list.localData.oneID;
        postData.SubCategoryID = list.localData.towID == 0 ? null : list.localData.towID;
        postData.pageIndex = list.pageIndex++;

        postData.pageSize = list.pageSize;
        postData.orderField = list.localData.orderField;
        postData.timeType = list.localData.timeType;
        postData.isNeedSign = list.localData.isNeedSign;
        postData.dataType = 1;
        invokeAPI($SiteDomain_Promotion_API + "Promotion/GetList", postData, {
            successCallback: function (res) {
                var proList = res.d.PromotionModelList ? res.d.PromotionModelList : [];
                $("#div_wqhgTitle").hide();
                if ((proList.length == 0) && $("#shoplistDiv").html() == "") {
                    $('#loadmsg').html('暂无数据');
                    return;
                }
                var tempOC = doT.template($('#displayStyleTemp').html());
                var html = tempOC(res.d);
                if (postData.pageIndex == 1)
                {
                    $("#shoplistDiv").html(html);
                }
                else
                {
                    $("#shoplistDiv").append(html);
                }
                $("#div_wqhgTitle").show();

                if (proList.length < list.pageSize) {
                    $("#loadmsg").html("以上为全部");
                    list.isOldOver = true;  //往期加载已结束
                }
                // 加载结束
                loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //取得状态名称
    GetStatusName: function (status) {
        switch (status) {
            case 1:
                return "进行中";
            case 2:
                return "即将开始";
            case 3:
                return "已结束";
        }
    },
    GetStatusFlag: function (status) {//活动、优惠状态对应的标签class (1:进行中；2：即将开始；3：已结束)
        if (status == 1) {
            return 'flag2';
        } else if (status == 2) {
            return 'flag1';
        } else if (status == 3) {
            return 'flag3';
        }
    },
    //重置page索引和数据加载结束状态
    resetPageAndOverStatus: function () {
        list.pageIndex = 0;
        list.isOver = false;
        list.pageIndex2 = 0;
        list.isOldOver = false;
    },
    //跳转页面
    Jump: function (id, version) {
        if (util.getQueryString("t") == 1) {
            if (version == 2) {
                return $SiteDomain + $mid + '/activity/detailV2?id=' + id;
            } else {
                return $SiteDomain + $mid + '/activity/detail?id=' + id;
            }
        } else {
            return $SiteDomain + $mid + '/promotion/detail?id=' + id;
        }
    },
};