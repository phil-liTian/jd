/// <autosync enabled="true" />
/// <reference path="../data.js" />
/// <reference path="../app.js" />

(function ($) {
    //空方法，用来控制ajax方法的加载中提示
    function NullFunc() { }

    //初始化商品分类
    function InitCategoryCustomer() {
        invokeAPIAsync("/Category/GetCategoryList", null, true, "post",
            function (res) {
                var cateListHtml = cateListView.render({ cateListView: res.d.GetCustomerCategoryList });
                $("#tag-img").html(cateListHtml);
            }, null, null, NullFunc
        )
    }

    ////获取我的积分
    //function InitMyBonus() {
    //    invokeAPIAsync("/Member/GetMyBonus", null, true, "post",
    //        function (res) {
    //            myBonus = res.d;
    //        }, null, null, NullFunc
    //    )
    //}

    //初始化文本框输入商品名称并在点击回车后搜索的事件
    function InitSearch() {
        $(document).delegate("#txtSearch", "keydown", function () {
            if (event.keyCode == 13) {
                InitProductList();
            }
        });
    }

    //根据相关条件获取商品列表（分页） Start
    var callback = function (res, isReload) {
        pc = res.d.page;
        if (res.d.ProducList) {
            $("#loadALl ").hide();
            var html = productListView.render({ productListView: res.d.ProducList });
            if (isReload) {
                $("#itemList").append(html);
            }
            else {
                $("#itemList").html(html);
            }
        }
        if (!res.d.ProducList || (res.d.ProducList && res.d.ProducList.length == 0) || pi >= pc) {
            $("#loadALl ").show();
            if ($("#itemList").children().length == 0) {
                $("#loadALl ").html("很遗憾，没有找到所查询的商品～");
            }
            else {
                $("#loadALl ").html("已加载全部");
            }
        }
    };

    //获取数据信息
    function getData(data, callback, isReload) {
        invokeAPIAsync("/Product/GetList", data, true, "post"
            , function (res) {
                if (res.m == 1) {
                    callback(res, isReload);
                }
                else {
                    dialog(res.e);
                }
            });
    }
    function getMore() {
        pi++;
        if (pi <= pc) {
            var data = InitParam();
            //$("#itemList").html("");
            getData(data, callback, true);
        }
    }

    function InitProductList(searchStr) {
        pi = 1;
        pc = 1;
        var data = InitParam(searchStr);
        getData(data, callback);
    }
    //根据相关条件获取商品列表（分页） End

    //初始化筛选按钮
    var isGetMyBonus = false;
    function InitButton() {
        $(document).tapDelegate("#spanSelector1", function () {
            var _tp = $('.cofco').offset().top;
            $('.all-mask').css({ "top": _tp });
            $('.tag-all').css({ "top": _tp });
            $(this).addClass('cur');
            //$('body').scrollTop($('.nav-sear').offset().top - $('.nav-sear').height());
            //$('body').toggleClass('scrollHidden');
            $('.all-mask').toggle();
            $('.up_arrow').toggle();
            $('#tag-img').toggle();
        })
        $(document).tapDelegate("#spanSelector2", function () {
            var II = this;
            if (!isGetMyBonus) {
                invokeAPIAsync("/Member/GetMyBonus", null, true, "post",
                    function (res) {
                        ICan(II);

                        isGetMyBonus = true;
                        myBonus = res.d;
                        //根据筛选条件显示商品
                        InitProductList();
                    }
                )
            }
            else {
                ICan(II);
                //根据筛选条件显示商品
                InitProductList();
            }
        })
        //“我可兑换”的样式切换
        function ICan(e) {
            $(e).toggleClass('cur');
            $('.all-mask').hide();
            $('#tag-img').hide();
            if ($(e).hasClass("cur")) {
                iCan = true;
            }
            else {
                iCan = false;
            }
        }
        $(document).tapDelegate("#spanSelector3", function () {
            $(this).parent().addClass('cur');
            $('.all-mask,#tag-none,#acorn-null,#tag-img').hide();
            if ($('.up-down').hasClass('d-san')) {
                orderType = 302
                $('.up-down').removeClass('d-san').addClass('u-san');
            }
            else if ($('.up-down').hasClass('u-san')) {
                orderType = 301
                $('.up-down').removeClass('u-san').addClass('d-san');
            }
            else {
                $('.up-down').addClass('d-san');
                orderType = 301;
            }
            //根据筛选条件显示商品
            InitProductList();
        });

        //商品分类选择事件
        $(document).tapDelegate("#tag-img li", function () {
            var _this = $(this);
            _this.addClass('cofcoic-check').siblings().removeClass('cofcoic-check');
            setTimeout(function () {
                $('.up_arrow').hide();
                $('.all-mask').hide();
                _this.parents('#tag-img').hide();
            }, 300);
            cateID = _this.attr("data-tid");
            $("#showTypeName")[0].innerHTML = _this.attr("data-tName");

            //根据筛选条件显示商品
            InitProductList();
        });

        $(document).tapDelegate(".all-mask", function () {
            $('.up_arrow').hide();
            $(this).hide();
            $('#tag-img,#acorn-null').hide();
        })
    }

    //初始化搜索头
    function InitSearchHeader() {
        var initSearchContent = {
            hintstring: "请输入商品关键字搜索",
            rightstring: "我的订单",
            searchjavascript: "listforshop.homeSearchjavascript",
            rightstringjavascript: "listforshop.homeRightJavaScript"
        };
        appNative.createSearchHeader(initSearchContent);
    }

    //拼接商品列表查询参数
    function InitParam(searchStr) {
        searchStr = searchStr || $("#txtSearch").val();
        var data = {
            categoryId: cateID,
            typeId: orderType,
            pi: pi,
            ps: ps,
            pNameLike: searchStr,
            iCan: iCan,
            myBonus: myBonus
        };
        return data;
    }

    function ListForShop() {
        this.init = function () {
            //初始化搜索头
            InitSearchHeader();

            //初始化文本框搜索
            InitSearch();

            //初始化筛选按钮
            InitButton();

            ////获取我的积分
            //InitMyBonus();

            //初始化商品分类信息
            InitCategoryCustomer();

            //初始化商品列表
            $(window).scroll(function () {
                if ($(document).scrollTop() >= $(document).height() - $(window).height()) {
                    getMore();
                }
            });
            InitProductList();
        };
        this.action = function () {

        };
        this.homeSearchjavascript = function (searchStr) {
            $("#txtSearch").val(searchStr);
            InitProductList(searchStr);
        };
        this.homeRightJavaScript = function () {
            app.gotoPage(myOrder);
        }
    }

    window.listforshop = new ListForShop;

})(Zepto || jQuery);