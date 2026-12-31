/// <autosync enabled="true" />
/// <reference path="../app.js" />

(function ($) {

    //空方法，用来控制ajax方法的加载中提示
    function NullFunc() { }

    //初始化商品分类
    function InitCategoryCustomer() {
        invokeAPIAsync("/Category/GetCategoryList", null, true, "post",
            function (res) {
                var cateListHtml = cateListView.render({ cateListView: res.d.GetCustomerCategoryList });
                $("#div_cateList").html(cateListHtml);
            }
        )
    }
    //获取当前的商户别名
    function InitShopName() {
        var data = {
            sid: sid
        }
        invokeAPIAsync("/Shop/GetSecondaryName", data, true, "post",
            function (res) {
                $("#shopName").html(res.d + "<small>良食局</small>");
                InitAppHeader(res.d);
            }, null, null, NullFunc
        )
    }
    //初始化文本框输入商品名称并在点击回车后搜索的事件
    function InitSearch() {
        $(document).tapDelegate("#nav-search", function () {
            app.gotoPage(url_ProductList);
        });
    }

    //在APP中绑定头部相关的东西
    function InitAppHeader(shopNickName) {
        //头部右边的图片绑定
        var imgUrl = domain + "assets/images/utils/HeaderSearchImg.png";
        appNative.header.onHeaderRightImage(imgUrl, "indexforshop.onHeaderRightImageResultJavaScript");
        //头部中间的文字绑定
        //var htmlStr = '<big><font color="#ffffff">' + shopNickName + '</font></big><font color="#50e3c2">&nbsp;良食局</font>';
        var htmlStr = '<big style="font-size:19px;"><font color="#ffffff">' + shopNickName + '</font></big><font style="font-size:15px;" color="#50e3c2">&nbsp;良食局</font>';
        var titleImg = domain + "assets/images/utils/DownArrow.png";
        appNative.header.onHeaderTitle(htmlStr, titleImg, "indexforshop.onHeaderTextResultJavaScript");
    }

    function IndexForShop() {
        this.init = function () {
            //初始化文本框输入商品名称并在点击回车后搜索的事件
            InitSearch();
            //获取当前的商户名称
            InitShopName();
            //初始化商品分类
            InitCategoryCustomer();
        };
        this.action = function () {

        };
        //头部右边图片的点击事件
        this.onHeaderRightImageResultJavaScript = function () {
            app.gotoPage(url_ProductList);
        }
        //头部左边文字的点击事件
        this.onHeaderTextResultJavaScript = function () {
            app.gotoPage(url_shopList);
        }
    }

    window.indexforshop = new IndexForShop;

})(Zepto || jQuery);