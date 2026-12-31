/// <autosync enabled="true" />
/// <reference path="~/assets_v2/js/_references.js" />
/// <reference path="../app.js" />

//商场名称
var MallName;
//商户名称
var ShopName;
//商品名称
var ProductName;
//商品价格
var Price;

//商品价格计费方式
var product_et = 0;

//分享原始数据实体
var ShareModel;

//分享拼接后的实体
var ShareOPModel = {
    ShareContent: "",   //文案：{商场}{商户}{商品名称}{价格}抢购
    ShareLink: "",      //链接
    PhotoUrl: "",       //图片
    SinaPhoto: "",      //新浪微博的图片
    QQzonePhoto: "",    //QQ空间图片
    TcentPhoto: "",     //腾讯微博图片
    AppPhoto: ""         //传递给APP的分享的图片
};

(function ($) {
    window.ways = [];
    window.maps = [];

    function InitAttributeData(attrl, skul) {
        if (!attrl) {
            return;
        }
        var num = 1;
        for (var i = 0; i < attrl.length; i++) {
            var arr = attrl[i];
            if (attributes[arr.PropertyID]) {
                attributes[arr.PropertyID].pp.push({ avi: arr.ID, pn: arr.PropertyValue, img: arr.PropertyImg });
                attributes[arr.PropertyID].ids.push(arr.ID);
            }
            else {
                attributesCount++;
                attributes[arr.PropertyID] = { ai: arr.PropertyID, an: arr.PropertyName, pp: [], ids: [] };
                attributes[arr.PropertyID].pp.push({ avi: arr.ID, pn: arr.PropertyValue, img: arr.PropertyImg });
                attributes[arr.PropertyID].ids.push(arr.ID);
            }
        }
        var index = 0;
        //计算sku选择数据
        for (var ai in attributes) {
            maps.push([]);
            for (var j = 0; j < attributes[ai].ids.length; j++) {
                maps[index].push(attributes[ai].ids[j]);
            }
            index++;
        }

        if (skul.length > 0 && skul[0].PropertyValueIds != -1)// !util.isNullOrEmpty(skul[0].PropertyValueIds))
        { }
        else { isBuyOK = true; }
        //存在规格属性
        if (attrl.length > 0) {
            $("#chooseSku").parent("li").show();
        }
        else {
            $("#chooseSku").parent("li").hide();
        }
    }

    //规格选中
    function AVSelected(avi, ai) {
        if ($("#avi_" + avi).hasClass("disableNone")) {
            return;
        }

        var $Selected = $("[data-vi='" + ai + "']" + ".cur");

        var isSelected = $("#avi_" + avi).hasClass("cur");
        $(".av" + ai).removeClass("cur");
        if (!isSelected) {
            var k;
            $("#avi_" + avi).addClass("cur");
            if ($Selected.length > 0) {
                k = $Selected.attr("data-key");
                pathFinder.remove(JSON.parse("[" + k + "]"));
            }

            k = $("#avi_" + avi).attr("data-key");
            pathFinder.add(JSON.parse("[" + k + "]"));
            //默认选中规格的图片
            setSkuImg($("#avi_" + avi).data("img"), k);
        }
        else {
            var k = $("#avi_" + avi).attr("data-key");
            pathFinder.remove(JSON.parse("[" + k + "]"));
        }

        $("[data-avi].disableNone").removeClass("disableNone");
        var l = pathFinder.light;
        for (var x = 0; x < l.length; x++) {
            for (var y = 0; y < l[x].length; y++) {
                switch (l[x][y]) {
                    case 0:
                        $("[data-key='" + x + "," + y + "']").addClass("disableNone");
                        break;
                }
            }
        }
        isBuyOK = pathFinder.selected.length == attributesCount;
        formatSkuInfo();
    }

    function Get(url, data, callback, errCallback) {
        var showloading;
        var hideloading;

        invokeAPIAsync(url, data, this, "post"
            , function (res) {
                callback(res);
            }, function (err) {
                if (errCallback) { errCallback(err); }
            })
    }

    function SwiperAct() {
        function getW() {
            return $('.swiper-container').width();
        }
        $('.swiper-container').width(getW());
        var rate = $('.swiper-container').data('rate');
        $('.swiper-container li img').width(getW()).height(getW() * rate);
        var n = $('.swiper-container li').size();
        $('.swiper-wrapper').width(n * 100 + '%');
        $(window).resize(function () {
            $('.swiper-container').width(getW()).height(getW() * rate);
            $('.swiper-container li img').width(getW()).height(getW() * rate);
        });

        /*滚动轮播图*/
        var swiper = new Swiper('.swiper-container', {
            pagination: ".swiper-pagination",
            paginationClickable: true,
            autoplay: 5000,
            loop: true
        });
    }
    var buyNowAgain = false;
    function BuyNow() {
        $('#salesmask').show();
        $('#salesmask').css({ "opacity": 0, "background": "#000" });
        $('#salespop').show();

        var saleHgt = $("#salespop").height();
        $('#salespop').animate({ translate3d: '0,' + saleHgt + 'px,0' }, 0);
        $("body").css({ "height": $(window).height() + "px", "overflow": "hidden" });

        setTimeout(function () {
            $('#salesmask').animate({ "opacity": 0.5 }, 300, 'ease-out');
            $('#salespop').animate({ translate3d: '0,0,0' }, 300, 'ease-out');
        }, 1);

        if (!buyNowAgain) {
            buyNowAgain = true;
            //弹出框滚动
            if ($(this).data('iscroll') == undefined) {
                var myiScroll = new iScroll('salescroll');
                $(this).data('iscroll', 1);
                $(document).bind('touchmove', function (e) { e.preventDefault(); });
            }
        }
    }

    var addShopCartFlag = true;
    //添加到购物车
    function AddShopCart() {

        if (!addShopCartFlag) {
            return;
        }
        addShopCartFlag = false;
        if (!isBuyOK) {
            dialog("请选择您要的商品信息!");
            return;
        }

        proids = getSelectIds();
        var quantity = parseInt($("#quantity").val());
        //库存数据校验
        var checkStoreCountResult = checkStoreCount(quantity);
        if (!checkStoreCountResult) {
            return false;
        }

        if (onSaleStatus != 1) {
            dialog("商品已上架或还未下架，无法购买!");
            return;
        }

        doAddShopCart(sid, itemID, proids, quantity);

        //invokeAPIAsync("userinfo/GetShoppingCartListCountByWhere", { productId: itemID, propertyValueIds: proids }, true, "get", function (resc) {
        //    if (resc.m == 1 && resc.d > 0) {
        //        if (resc.d + quantity > qtyLimit) {
        //            dialog("请重新选择购买的商品数量，您选择的商品超过可购买数量!");
        //            return null;
        //        }
        //        else {
        //            doAddShopCart(sid, itemID, proids, quantity);
        //        }
        //    }
        //    else {
        //        doAddShopCart(sid, itemID, proids, quantity);
        //    }
        //});
    }

    function doAddShopCart(sid, itemID, proids, quantity) {

        var data = {
            sid: sid,
            productId: itemID,
            propertyValueIds: proids,
            quantity: quantity
        };
        var callback = function (res) {
            addShopCartFlag = true;
            $('#salesmask').hide();
            $('#salespop').hide();

            //购物车数量
            shopcartCount += parseInt(quantity);
            if (shopcartCount > 0) {
                $("#shoppingCartCount span").addClass("num");
                $("#shoppingCartCount .num").html(shopcartCount);
                $("#shoppingCartCount .num").show();
            }
            else {
                $("#shoppingCartCount .num").hide();
            }

            $mcConfirm("商品已成功添加到购物车", "提示", function () {
                //执行去结算
                app.gotoPage(urlShoppingcart);

            }, "去结算", function () {
                //执行去继续购物

            }, "继续购物");
        };
        Get("userinfo/AddShoppingCart", data, callback, function (res) {
            
            addShopCartFlag = true;
            //会员权限专用提示
            if (typeof (res.m) != "undefined" && res.m == 50004) {
                //lib.mcDialogNoBold('以下卡等级可购买', '', function () { });

                var str = "<h2 class='font12' style='text-align: center;' >" + res.e + "</h2>";
                var yesBtn = "<h2 class='font16'>以下卡等级可购买</h2>"

                $mcAlert(str, yesBtn, function () { }, "确定");


                //ui_ctrl.mcDialogCustom(str, "确定", function () { }, "", function () { });
                return;
            }
            dialog(errMsg(res));
            return;
            ////商品已冻结或还未上下架
            //if (res.m == 800) {
            //    dialog(errMsg(res), app.backPage);
            //    return;
            //}
            //else if (res.m == 803) {
            //    dialog(errMsg(res));
            //    return;
            //}
        });
    }

    var buyFlag = true;
    //立即购买
    function Buy() {

        //if (!buyFlag) {
        //    return;
        //}
        if (!isBuyOK) {
            dialog("请选择您要的商品信息!");
            return;
        }

        if (onSaleStatus != 1) {
            dialog("商品已上架或还未下架，无法购买!");
            return;
        }

        var proids = getSelectIds();
        var quantity = parseInt($("#quantity").val());
        //库存数据校验
        var checkStoreCountResult = checkStoreCount(quantity);
        if (!checkStoreCountResult) {
            return false;
        }
        var url = urlConfirm + "?productId=" + itemID + "&propertyValueIds=" + proids + "&quantity=" + quantity;
        buyFlag = false;
        app.gotoPage(url);
    }

    //库存数据校验
    function checkStoreCount(quantity) {
        if (quantity <= 0) {
            dialog("请选择购买的商品数量!");
            return false;
        }
        var skuStoreCount = parseInt($("#skuStoreCount").data("storecount"));
        if (skuStoreCount <= 0) {
            dialog("抱歉，当前规格已经没有库存了!");
            return false;
        }
        if (quantity > skuStoreCount) {
            dialog("抱歉，当前规格库存不足，请重新选择要购买的库存!");
            return false;
        }
        return true;
    }

    //获取用户当前选中的规格值
    function getSelectIds() {
        var selectedSku = $(".skuProperty.cur");
        var selectedIds = new Array();
        var selectedIdsStr = "";
        for (var i = 0; i < selectedSku.length; i++) {
            var id = selectedSku[i].id.split('_')[1];
            selectedIds.push(id);
        }
        selectedIds.sort();
        for (var i = 0; i < selectedIds.length; i++) {
            selectedIdsStr += selectedIds[i] + ",";
        }
        selectedIdsStr = selectedIdsStr.substring(0, selectedIdsStr.length - 1);
        return selectedIdsStr;
    }

    function Init() {
        var callback = function (res) {
            sid = res.d.ShopID;
            var shopName = res.d.ShopName;
            var productName = res.d.Name;
            var price = priceUtil.getPrice({ value: res.d.Price });
            var point = priceUtil.getBonus({ value: res.d.Bonus });

            //商品详情页埋点单独处理
            for (var j = 0; j < _mc_st.length; j++) {
                if (_mc_st[j]._mc_title != undefined) {
                    _mc_st[j]._mc_title = productName;
                }
            }
            s.parentNode.insertBefore(_mc_hm, s);

            //分享的数据
            ShareModel = {
                ShopName: shopName,
                MallName: res.d.MallName,
                ProductName: productName,
                Price: price,
                Point: point,
                PhotoList: res.d.PhotoList
            }

            //商品数据
            productData = {
                p: price,
                mp: res.d.MarketPrice,
                b: point,
                c: res.d.StoreCount,
                n: productName,
                sn: shopName
            };

            //规格数据
            for (var i = 0; i < res.d.SkuList.length; i++) {
                var skul = res.d.SkuList[i];
                skuData[skul.PropertyValueIds] = skul;
                var _temp = [];
                _.each(skul.PropertyValueIds.split(','), function (n) {
                    _temp.push(parseInt(n));
                });
                ways.push(_temp);
            }
            var html = new EJS({ text: $('#busidetail_template').html() }).render({ itemdetail: res.d });
            $("#busidetail").html(html);
            $("#productDesc").html(res.d.Desc);

            InitAttributeData(res.d.PropertyValueList, res.d.SkuList);

            var htmlsalespop = new EJS({ text: $('#salespop_template').html() }).render({ itemdetail: res.d });
            $("#salespop").html(htmlsalespop);

            SwiperAct();
            $('#btnEnsure').tapLive(function () {
                addShopCartFlag = true;

                if (productData.c <= 0) {
                    dialog("很遗憾，该商品已经被抢光了~");
                    return;
                }

                if ($(this).attr("enable") == 1) {
                    $(this).attr("enable", 0);
                    setTimeout(function () {
                        $("#btnEnsure").attr("enable", 1);
                    }, 2000);
                }

                if (isAddToshopCar) {
                    AddShopCart();
                }
                else {
                    Buy();
                }
            });
            $('#closeSalePop').tapLive(function () {
                $(document).unbind('touchmove'); //弹出框关闭时解绑详情页禁止的touchmove事件
                var saleHgt = $("#salespop").height();
                $('#salespop').animate({ translate3d: '0,0,0' }, 0);

                setTimeout(function () {
                    $("body").css({ "height": "", "overflow": "" });
                    $('#salesmask').animate({ "opacity": 0.5 }, 200, 'ease-in', function () {
                        $('#salesmask').hide();
                    });
                    $('#salespop').animate({ translate3d: '0,' + saleHgt + 'px,0' }, 200, 'ease-in', function () {
                        $('#salespop').hide();
                    });
                }, 1);

            });
            isSaleStatus = res.d.OnSaleStatus;

            $("#chooseSkuBox").tapLive(function () {

                $("#btnEnsure").hide();

                if (isSaleStatus == 1) {
                    $("#addToShopCart_buybar").show();
                    $("#buynow_buybar").show();

                    $("#overTwo").hide();
                }
                else {
                    $("#addToShopCart_buybar").hide();
                    $("#buynow_buybar").hide();

                    $("#overTwo").show();
                }

                BuyNow();
            });
            //在点击加号前的数量（用于判断当前点击加号时的数量是否已经达到限购数量）
            var isBeforeE = 1;
            $('.mc_count').mcCount({
                callback: function (e, obj) {
                    if (typeof (obj) != "undefined") {
                        //限购数量
                        var qtyLimit = $(obj.children()[1]).attr("data-maxcount");
                        //点击加号且当前数量已达到上限
                        if (isBeforeE == e) {
                            if (e == qtyLimit) {
                                dialog("当前商品已到达购买上限");
                            }
                            return;
                        }
                    }
                    isBeforeE = e;

                    quantity = e;
                    formatSkuInfo();
                }
            });

            $(".doub-btns").show();

            formatSkuInfo();
            if (maps.length > 0) {
                pathFinder = new PathFinder(maps, ways);
            }

            //设置默认规则自动选中
            setDefaultSku(res.d.SkuList, res.d.PropertyValueList);

            //APP电话处理
            if (_type == 1 || _type == 2) {
                $('a[data-tel]').each(function () {
                    var tel = $(this).attr("data-tel");
                    if (!util.isNullOrEmpty) {
                        appNative.device.phoneCall(tel);
                    }
                });
            }
            //判断该商品是否下架
            if (isSaleStatus == 1) {
                $('#addToShopCart').show();
                $('#buynow').show();
            }
            else {
                $('#addToShopCart').hide();
                $('#buynow').hide();
                $('#over').show();
            }
        };
        if (resData.m == 1) {
            callback(resData);
        }
        else {
            dialog(resData.e);
        }
    }

    //设置默认规则自动选中
    function setDefaultSku(skuData, propertyValueData) {
        var defaultSku = null;
        for (var i = 0; i < skuData.length; i++) {
            if (skuData[i].isDefault) {
                defaultSku = skuData[i];
                break;
            }
        }
        if (defaultSku == null) {
            return;
        }
        var proidArray = defaultSku.PropertyValueIds.split(",");
        for (var i = 0; i < proidArray.length; i++) {
            var proid = parseInt(proidArray[i]);
            for (var j = 0; j < propertyValueData.length; j++) {
                if (propertyValueData[j].ID == proid) {
                    AVSelected(propertyValueData[j].ID, propertyValueData[j].PropertyID);
                    break;
                }
            }
        }
    }

    function InitAction() {
        //购物车数量
        if (isLogin) {
            getShopcartCount();
        }
    }

    //购物车数量
    var shopcartCount = 0;

    function getShopcartCount() {
        invokeAPIAsync("/userinfo/GetShoppingCartCount?", {}, true, "get"
            , function (res) {
                if (res.m == 1 && res.d > 0) {
                    shopcartCount = parseInt(res.d);
                    $("#shoppingCartCount span").addClass("num");
                    $("#shoppingCartCount .num").html(res.d);
                    $("#shoppingCartCount .num").show();
                }
                else {
                    $("#shoppingCartCount .num").hide();
                }
            }, null, function () { }, function () { });
    }

    //
    function formatSkuInfo() {
        var _data;
        //可下单
        if (isBuyOK && pathFinder) {
            var selectedAttr = pathFinder.selected.sort().join(",");
            if (skuData[selectedAttr]) {
                _data = {
                    b: skuData[selectedAttr].Bonus,
                    p: skuData[selectedAttr].SkuPrice,
                    mp: skuData[selectedAttr].MarketPrice,
                    c: skuData[selectedAttr].StoreCount
                };

            }
            else {
                isBuyOK = false;
            }
        } else {
            _data = productData;
        }
        //当前选择的规格的库存
        $("#skuStoreCount").html("库存" + _data.c);
        $("#skuStoreCount").data("storecount", _data.c);

        var htmlStr = skuInfoBoxTemp.render({ data: _data });
        $("#skuInfoBox").html(htmlStr);
        htmlStr = priceTotalBoxTemp.render({ data: _data });
        $("#priceTotalBox").html(htmlStr);
    }

    //分享商品数据拼接
    function shareProductModel() {
        //分享标题（直接展示“积分商城”）
        var title = "积分商城";
        var shareContent = ShareModel.ProductName;
        //文案：{商场}{商户}{商品名称}{价格/积分}抢购
        //var shareContent = ShareModel.MallName + ' ' + ShareModel.ShopName + " " + ShareModel.ProductName + " ";
        //var price = priceUtil.getPrice({ value: ShareModel.Price });
        //var point = priceUtil.getBonus({ value: ShareModel.Point });
        //shareContent += price + '元 ';
        //shareContent += '+ ';
        //shareContent += point + "积分";
        //shareContent += ' 抢购';
        //shareContent = encodeURIComponent(shareContent);
        ShareOPModel.ShareContent = shareContent;
        //链接
        ShareOPModel.ShareLink = domain + mallId + "/" + "Product/Detail?id=" + itemID;
        var shareLink = encodeURIComponent(ShareOPModel.ShareLink);
        //app下载地址
        //var appLink = "http://m.mallcoo.cn/test/tjdyc.apk";
        //图片
        ShareOPModel.PhotoUrl = "";
        for (var i = 0; i < ShareModel.PhotoList.length; i++) {
            if (i < ShareModel.PhotoList.length - 1) {
                ShareOPModel.PhotoUrl += util.formatImgUrl(ShareModel.PhotoList[i].Url) + "||"
            }
            else {
                ShareOPModel.PhotoUrl += util.formatImgUrl(ShareModel.PhotoList[i].Url);
            }
        }
        //新浪微博的图片
        ShareOPModel.SinaPhoto = encodeURIComponent(ShareOPModel.PhotoUrl);
        //QQ空间图片
        ShareOPModel.QQzonePhoto = ShareOPModel.PhotoUrl.replace("||", "|");
        //腾讯微博图片
        ShareOPModel.TcentPhoto = ShareOPModel.QQzonePhoto;
        //传递给APP的分享的图片
        if (ShareModel.PhotoList != null && ShareModel.PhotoList.length > 0) {
            ShareOPModel.AppPhoto = util.formatImgUrl(ShareModel.PhotoList[0].Url);
        }

        //新浪微博
        $("#item_sinat").attr("href", "http://service.weibo.com/share/share.php?title=" + title + "&url=" + shareLink + "&pic=" + ShareOPModel.SinaPhoto);
        //QQ空间
        $("#item_qqzone").attr("href", "http://sns.qzone.qq.com/cgi-bin/qzshare/cgi_qzshare_onekey?url=" + shareLink + "&title=" + title + "&desc=" + shareContent + "&summary=" + shareContent + "&site=" + shareContent + "&pics=" + ShareOPModel.QQzonePhoto);
        //腾讯微博
        $("#item_tcent").attr("href", "http://v.t.qq.com/share/share.php?title=" + title + "&site=" + shareLink + "&url=" + shareLink + "&pic=" + ShareOPModel.TcentPhoto);

        //微信分享
        $mcShare = {
            Image: ShareOPModel.AppPhoto,
            Url: ShareOPModel.ShareLink,
            Content: decodeURIComponent(ShareOPModel.ShareContent),
            Title: title
        }
        if (ShareOPModel.AppPhoto.indexOf(window.location.protocol) < 0) {
            $mcShare.Image = window.location.protocol + ShareOPModel.AppPhoto;
        }
    }

    //按钮点击分享商品
    function shareButton() {
        var sc = ShareOPModel.ShareContent + "（" + ShareOPModel.ShareLink + "）";
        appNative.webview.share(sc, sc, ShareOPModel.ShareLink, sc, ShareOPModel.AppPhoto, ShareOPModel.ShareContent, "");
    }

    function Detail() {
        this.init = function () {
            skuInfoBoxTemp = new EJS({ text: $("#skuInfoBoxTemp").html() });
            priceTotalBoxTemp = new EJS({ text: $("#priceTotalBoxTemp").html() });

            $('#salesmask').hide();
            $('#salespop').hide();

            Init();

            $('#buynow').tapLive(function () {
                isAddToshopCar = false;

                $("#btnEnsure").show();
                $("#addToShopCart_buybar").hide();
                $("#buynow_buybar").hide();

                BuyNow();
            });
            $("#addToShopCart").tapLive(function () {
                isAddToshopCar = true;

                $("#btnEnsure").show();
                $("#addToShopCart_buybar").hide();
                $("#buynow_buybar").hide();

                BuyNow();
            });

            $("#addToShopCart_buybar").tapLive(function () {
                AddShopCart();
            });

            $("#buynow_buybar").tapLive(function () {
                Buy();
            });

            $(".J_minus").tapLive(function () {
                if ($(".J_input").val() <= 1) {
                    $(this).removeClass("cur")
                }
            });

            $(".J_add").tapLive(function () {
                if ($(".J_input").val() >= 0) {
                    $(".J_minus").addClass("cur")
                }
            });

            //商品规格选择
            $("#salescroll .skuProperty").tapLive(function () {
                var avi = $(this).attr("data-avi");
                var vi = $(this).attr("data-vi");
                var img = $(this).data("img");
                var key = $(this).data("key");
                AVSelected(avi, vi);

                //将小图片设置为用户当前选中的sku的图片
                setSkuImg(img, key);
            });

            //分享商品数据实体拼接
            shareProductModel();

            //分享商品
            $("#aShare").tapLive(function () {
                shareButton();
            });
        },
            this.initAction = function () {
                //重置当前页面的购买状态
                buyFlag = true;
                //InitAction();
            },
            this.shareButton = function () {
                shareButton();
            }
    }

    //将小图片设置为用户当前选中的sku的图片
    function setSkuImg(img, key) {
        //只有点击第一排时才需要变更 规则图片，第二排没有规则图片，所以无需变更
        if (!util.isNullOrEmpty(key) && key.indexOf("0") != 0) {
            return;
        }
        var _img = defaultSkuImgUrl;
        if (!util.isNullOrEmpty(img)) {
            _img = util.formatImgUrl(dynamicImagePath + img, 80, 80, 0, 0, 100, 'jpg');
        }
        $("#img_sku").attr("src", _img);
    }

    window.detail = new Detail;

})(Zepto || jQuery);

(function () {
    var util = {
        hasOwn: {}.hasOwnProperty,
        each: function () {
        },

        getPrime: function (num) {
            var i, k, line;
            var arr = [];

            for (i = 2; i <= num; i++) {
                arr.push(i);
            }

            for (i = 0; i < arr.length; i++) {
                for (k = i + 1; k < arr.length; k++) {
                    if (arr[k] % arr[i] === 0) {
                        arr.splice(k, 1);
                    }
                }
            }

            return arr;
        },
        /**
         * param {array} arrCd [4, 4, 5, 6, 3]
         * param {array} opt_prime array
         * return {array} array of condition
         */
        getMaps: function (arrCd, opt_primes) {
            var i, j = 0, ret = [];
            opt_primes = opt_primes || this.getPrime(300);

            for (i = 0; i < arrCd.length; i++) {
                var n = 0;
                ret.push([]);
                while (n < arrCd[i]) {
                    ret[i].push(opt_primes[j]);
                    j++;
                    n++;
                }
            }

            return ret;
        },
        /**
         * support two level array clone
         */
        cloneTwo: function (o) {
            var ret = [];
            for (var j = 0; j < o.length; j++) {
                var i = o[j];
                ret.push(i.slice ? i.slice() : i);
            }
            return ret;
        },

        /**
         * sort the array given, and push soem zore in is, that means you may do not
         * choose any item of an array. the number of zero rest with the max len and
         * the length of array. At the end, the return array's length equal to the
         * numble max
         * param {array} arr  the arry to sort randum
         */
        sortRand: function (arr, max) {
            var arrTmp = this.cloneTwo(arr);

            var i = max - arrTmp.length;
            while (i) {
                arrTmp.push(0);
                i--;
            }

            function rsort() {
                return Math.random() - 0.5;
            }

            arrTmp.sort(rsort);
            //delete one item
            arrTmp.splice(Math.floor(max / 2), 1);
            arrTmp.push(0);
            arrTmp.sort(rsort);

            return arrTmp;
        }
    };

    /**
     * get the way can path throught
     * param {array} points the points can select
     * return {array} a list of opened way
     */
    function openWay(points) {
        var ret = [], i, col, line;
        var max = 7;

        for (var j = 0; j < 5; j++) {
            for (i = 0; i < points.length; i++) {
                col = points[i];
                line = util.sortRand(col, 7);
                for (var k = 0; k < max; k++) {
                    var n = k + j * max;
                    ret[n] = ret[n] || [];
                    if (line[k]) ret[n].push(line[k]);
                }
            }
        }

        var r = [];
        for (i = 0; i < ret.length; i++) {
            line = ret[i];
            if (line.length > 2) r.push(line.slice());
        }

        return r;
    }

    function PathFinder(maps, openway) {
        this.openway = openway || [];
        //map of primes
        this.maps = maps || [];

        this._way = {};
        //light of array, 0 mean not availabe, 1 mean availabe, map to the this.maps
        this.light = [];
        this.selected = [];
        //计数器
        this.count = 0;

        this.init();
    }


    PathFinder.prototype = {

        constructor: PathFinder,

        init: function () {
            this.light = util.cloneTwo(this.maps);
            var light = this.light;

            for (var i = 0; i < light.length; i++) {
                var l = light[i];
                for (var j = 0; j < l.length; j++) {
                    this._way[l[j]] = [i, j];
                    l[j] = 1;
                }
            }

            for (i = 0; i < this.openway.length; i++) {
                this.openway[i] = eval(this.openway[i].join('*'));
            }

            this._check();
        },

        _check: function (isAdd) {
            var light = this.light;
            var maps = this.maps;
            this.count = 0;

            for (var i = 0; i < light.length; i++) {

                var li = light[i];
                var selected = this._getSelected(i);

                for (var j = 0; j < li.length; j++) {
                    if (li[j] !== 2) {
                        //如果是加一个条件，只在是light值为1的点进行选择
                        if (isAdd) {
                            if (li[j]) {
                                light[i][j] = this._checkItem(maps[i][j], selected);
                                this.count++;
                            }
                        } else {
                            light[i][j] = this._checkItem(maps[i][j], selected);
                            this.count++;
                        }
                    }
                }

            }

            return this.light;
        },

        _checkItem: function (item, selected) {
            var openway = this.openway;
            var val = item * selected;
            for (var i = 0; i < openway.length; i++) {
                this.count++;
                if (openway[i] % val === 0) {
                    return 1;
                }
            }

            return 0;
        },

        _getSelected: function (xpath) {
            var selected = this.selected;
            var _way = this._way;
            var x = 0;
            var ret = 1;

            if (selected.length) {
                for (var j = 0; j < selected.length; j++) {
                    var s = selected[j];
                    //xpath表示同一行，当已经被选择的和当前检测的项目再同一行的时候
                    //需要忽略。
                    //必须选择了 [1, 2],检测的项目是[1, 3]，不可能存在[1, 2]和[1, 3]
                    //的组合，他们在同一行
                    if (_way[s][0] !== xpath) ret = ret * s;
                }
            }

            return ret;
        },

        /**
         * param {array} point [x, y]
         */
        add: function (point) {
            var val = this.maps[point[0]][point[1]];
            if (!this.light[point[0]][point[1]]) {
                throw new Error('this point [' + point +
                    '] is no availabe, place choose an other');
            }

            if (val in this.selected) return;

            this._dealChange(point, val);
            this.selected.push(val);
            this.light[point[0]][point[1]] = 2;
            this._check(true);
        },

        _dealChange: function (point, val) {
            var selected = this.selected;
            var maps = this.maps;
            for (var i = 0; i < selected.length; i++) {
                var line = this._way[selected[i]];
                if (line[0] === point[0]) {
                    this.light[line[0]][line[1]] = 1;
                    selected.splice(i, 1);
                    break;
                }
            }
        },

        remove: function (point) {
            try {
                var val = this.maps[point[0]][point[1]];
            } catch (e) { }

            if (val) {
                for (var i = 0; i < this.selected.length; i++) {
                    if (this.selected[i] == val) {
                        var line = this._way[this.selected[i]];
                        this.light[line[0]][line[1]] = 1;
                        this.selected.splice(i, 1);
                    }
                }

                this._check();
            }
        },

        getWay: function () {
            var light = this.light;
            var way = util.cloneTwo(light);
            for (var i = 0; i < light.length; i++) {
                var line = light[i];
                for (var j = 0; j < line.length; j++) {
                    if (line[j]) way[i][j] = this.maps[i][j];
                }
            }

            return way;
        }
    };

    window.PathFinder = PathFinder;

})();

