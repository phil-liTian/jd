//商品列表页js
var productList = {
    callback: function (res) {
        pc = res.d.page;
        if (res.d.ProducList) {
            $("#nothings").hide();
            var html = listviewTemp.render({ itemlist: res.d.ProducList });
            $("#itemList").append(html);
        }
        if (!res.d.ProducList || (res.d.ProducList && res.d.ProducList.length == 0) || pi >= pc) {
            $("#nothings").show();
            if ($("#itemList").children().length == 0) {
                $("#nothings").html("很遗憾，没有找到所查询的商品～");
            }
            else {
                $("#nothings").html("已加载全部");
            }
        }
    },
    //获取数据
    getData: function (data, callback) {
        invokeAPIAsync("/Product/GetList", data, true, "post", function (res) {
            if (res.m == 1) {
                callback(res);
            }
            else {
                dialog(res.e);
            }
        }, null, null, null);
    },
    //获取列表信息
    getList: function () {
        var data = {
            categoryId: cateID,
            _sid: sid,
            typeId: typeID,
            pNameLike: key,
            pi: pi,
            ps: ps
        };
        productList.getData(data, productList.callback);
    },
    //加载更多数据
    getMore: function () {
        pi++;
        if (pi <= pc) {
            var data = {
                categoryId: cateID,
                _sid: sid,
                typeId: typeID,
                pNameLike: key,
                pi: pi,
                ps: ps
            };
            productList.getData(data, productList.callback);
        }
    },
    init: function () {
        //价格
        $("#sortPrices").attr("data-type", "202");

        var data = {
            categoryId: cateID,
            _sid: sid,
            typeId: typeID,
            pNameLike:key,
            pi: 0,
            ps: 10
        };
        productList.getData(data, productList.callback);
    },
    event: function () {
        //新品
        $("#sortNews").tapLive(function () {
            selectedType.removeClass("cur");
            selectedType = $("#sortNews");
            selectedType.addClass("cur");
            typeID = 1;
            pi = 1;
            pc = 1;
            $("#itemList").html("");
            productList.getList();
        });
        //价格排序
        $("#sortPrices").tapLive(function () {
            selectedType.removeClass("cur");
            selectedType = $("#sortPrices");
            selectedType.addClass("cur");

            if ($(this).attr("data-type") == "201") {
                $(this).find('i').addClass("sort_rotate");
                $(this).attr("data-type", "202");
            }
            else {
                $(this).find('i').removeClass("sort_rotate");
                $(this).attr("data-type", "201");
            }

            typeID = $(this).attr("data-type");
            pi = 1;
            pc = 1;
            $("#itemList").html("");
            productList.getList();
        });
        //下拉加载更多
        $(window).scroll(function () {
            if ($(document).scrollTop() >= $(document).height() - $(window).height()) {
                productList.getMore();
            }
        });
    }
}