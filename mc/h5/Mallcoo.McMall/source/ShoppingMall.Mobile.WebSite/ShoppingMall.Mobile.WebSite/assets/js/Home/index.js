//首页js
var index = {
    //分类按钮
    typeClick: function () {
        app.gotoPage(urlP_CategoryList);
    },

    sleep: function (d) {
        for (var t = Date.now(); Date.now() - t <= d;);
    },

    //商品 start
    getItemChosenListMore: function () {
        var callback = function (res) {
            var str = '';
            if (res.m == 1 && res.d) {
                str = new EJS({ text: $('#ItemChosenList').html() }).render({ list: res.d.ProductCategoryList });
            }
            $('#divItemChosenList').html(str);

            if (res.d.ChosenCategoryList) {
                var html = new EJS({ text: $('#categoryChosenListView').html() }).render({ categoryChosenlist: res.d.ChosenCategoryList });
                $("#divCategoryChosenList").html(html);
            }

            //微信分享
            $mcShare = {
                Image: domain + "assets/images/common/shareHome.png",
                Url: domain + mallId,
                Content: "您的品质生活之选(" + res.d.MallName + ")",
                Title: "积分商城"
            }
            //if (ShareOPModel.AppPhoto.indexOf(window.location.protocol) < 0) {
            //    $mcShare.Image = window.location.protocol + ShareOPModel.AppPhoto;
            //}

        };

        index.getlist({ cid: '' }, callback, 1, "/Chosen/GetList");
    },

    //判断 积分、金额 以那种方式展示
    showPriceOrPoint: function (price, point) {
        price = priceUtil.getPrice({ value: price });
        point = priceUtil.getBonus({ value: point });
        var str = '<p class="box_flex">';
        str += '<span class="f-priceIn font14">' + price + '</span> 元';
        str += '+ ';
        str += '<span class="f-priceIn font14">' + point + '</span> 积分';
        str += '</p>';
        return str;
    },
    hidePriceOrPoint: function () {
        var str = '<p class="box_flex">';
        str += '<span class="f-priceIn font14">&nbsp;</span>&nbsp;';
        str += '&nbsp;';
        str += '<span class="f-priceIn font14">&nbsp;</span>&nbsp;';
        str += '</p>';
        return str;
    },
    //商品 end

    getlist: function (data, callback, type, apiurl) {
        invokeAPIAsync(apiurl, data, true, "post"
            , function (res) {
                if (res.m == 1) {
                    callback(res);
                }
                else {
                    dialog(res.e);
                }
            });
    },

    init: function () {

        /*滚动轮播图*/
        var mySwiper = new Swiper('.swiper-container', {
            pagination: '.pagination',
            paginationClickable: true,
            autoplay: 5000,
            loop: false  //手动循环
        })

        //在微信里面
        if (isFromMp == "True") {
            //防止iphone5在返回到首页后会出现整个首页都无法点击的问题
            index.sleep(500);
            //防止少部分手机跳转后出现ajax请求失败的错误（小米4、华为荣耀6）
            setTimeout(function () {
                index.getItemChosenListMore();
            }, 200);
        }
        else {
            index.getItemChosenListMore();
        }

        appNative.header.rightText("分类", "typeClick");

        //Header右上角的分类按钮
        $("#aIndexType").tapLive(function () {
            index.typeClick();
        });

        /*首页搜索*/
        $(".wrap-index .ipt_sear").tapLive(function () {
            $(".wrap-index").hide();
            $(".hispanel").show();
            searchHistoryList();
            $("#txtKeyword1").focus();
            $("#txtKeyword").val() != "" && ($("#txtKeyword1").val($("#txtKeyword").val()),$(".hispanel .ipt_sear").trigger("keyup"));
        });

        $(".hispanel .icon-back_previous").click(function () {
            $(".wrap-index").show();
            $(".hispanel").hide()
        });
         /*首页搜索End*/

    }
}