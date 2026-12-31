var search = function () {
    // 初次加载
    var pageIndex = 1, pageSize = 10;
    var over = false; //所有数据
    var loading = false; //加载状态
  

    var initiali = function () {
        $('.shop-search').bind('input propertychange', function () {
            var $uDelBtn = $('.u-del-btn');
            if ($(this).val()) {
                $uDelBtn.show();
                return;
            }
            $uDelBtn.hide();
        });

        $('.u-del-btn').click(function () {
            $('.shop-search').val('').focus();
            $(this).hide();
        });

        getUnFinishedShop($("#labTime").text());

        $("#ApproveStatus").on("change", function () {
            pageIndex = 1;
            over = false; //所有数据
            loading = false; //加载状态
            $('#SalesData').html("");
            var shopGroupID = 0;
            if (!!$('#navDropDown .u-nav-list .cur').attr('data-id')) {
                shopGroupID = $('#navDropDown .u-nav-list .cur').attr('data-id');
            }
            searchData($("#ApproveStatus").val(), $("#labTime").text(), $("#txtShopName").val(), shopGroupID);
        })

        $("#btnSearch").click(function () {
            pageIndex = 1;
            over = false; //所有数据
            loading = false; //加载状态
            $('#SalesData').html("");
            //searchData(-9999, $("#labTime").text(), $("#txtShopName").val());
            var shopGroupID = 0;
            if (!!$('#navDropDown .u-nav-list .cur').attr('data-id')) {
                shopGroupID = $('#navDropDown .u-nav-list .cur').attr('data-id');
            }
            getUnFinishedShop($("#labTime").text(), shopGroupID);

            $("#ApproveStatus option[value='-9999']").prop('selected', 'true');

            $('body').append('<div class="fixed-mask" style="position:fixed;top:0;left:0;width:100%;height: 100%;z-index: 999;"></div>');

        });

        //插入数据之后再判断
        var dheight = $('#navDropDown').find('.u-nav-list').outerHeight();
        if (dheight > 42) {
            $('#navDropDown').addClass('u-nav-dropdown--close');
        }
        $("#navDropDown .u-nav-open").click(function () {
            $('#navDropDown').removeClass('u-nav-dropdown--close');
            $("#navDropDown .u-nav-close").show();
        });
        $("#navDropDown .u-nav-close span").click(function () {
            $('#navDropDown').addClass('u-nav-dropdown--close');
        });

      //  searchData($("#ApproveStatus").val(), $("#labTime").text(), "");

        $(document).keyup(function (event) {
            if (event.keyCode == 13) {
               btnSub();
            }
        });

        $("#pageHeightDiv").css({ "min-height": (document.documentElement.clientHeight + 10) + "px" });

        window.addEventListener('scroll', loadonnew, false);

        //返回后 选中之前的状态
        $("#navDropDown").on('click', '.u-nav-list span', function () {
            $('#navDropDown .u-nav-list span').removeClass("cur");
            $(this).addClass("cur");

            pageIndex = 1;
            over = false; //所有数据
            loading = false; //加载状态
            $('#SalesData').html("");
            getUnFinishedShop($("#labTime").text(), $(this).attr('data-id'));
        });


    };

    var searchData = function (state, time, shopName, shopGroupID) {
        if (over) {
            return false;
        }
        if (shopGroupID == undefined) {
            if (!!$('#navDropDown .u-nav-list .cur').attr('data-id')) {
                shopGroupID = $('#navDropDown .u-nav-list .cur').attr('data-id');
            }
        }
        var postData = {
            State: state,
            Time: time,
            ShopName: shopName,
            shopGroupID: shopGroupID,
            PageIndex: pageIndex,
            pageSize:pageSize,
        };
        // 加载中
        loading = true;
        lib.showLoading("列表加载中...");
        $.ajax({
            url: "/a/sale/Sales/salesMall/searchData?v="+new Date().getTime(),
            type: "Post",
            data: postData,
            success: function (res) {
                $(".fixed-mask").remove();
                lib.hideLoading();
                if (pageIndex != 1) {
                    // 最后一页
                    if (res != null && res.d.Data.length < pageSize) {
                        $('#loadmsg').html("");
                        over = true;
                        if ($('#SalesData .dis_flex').length == 0) {
                            $('#loadmsg').html('以上为全部');
                            return;
                        }
                        if (res.d.Data.length == 0) {
                            return;
                        }
                    }
                    else {
                        $('#loadmsg').html('<span>正在加载中...</span>');
                    }
                }
                pageIndex += 1;

                if (res != null && res.m == 1) {
                    var html = "";
                    if (res.d.Data.length < pageSize)
                    {
                        over = true;
                    }
                    if (res.d.Data.length > 0) {
                        for (var i = 0; i < res.d.Data.length; i++) {
                            var d = { name: res.d.Data[i].ShopName, state: res.d.Data[i].StatusStr, stateclass: getClass(res.d.Data[i].Status), shopId: res.d.Data[i].ShopId, time: time }
                            html += getHtml(d);
                        }
                    }
                    else {
                      html="<div class=\"u3-item font14 taC\">暂无数据</div>";
                    }
                    $("#shopNameCount").html("已上报商户数据(" + res.d.Count + ")");
                    $('#SalesData').append(html);
                    // 加载结束
                    loading = false;
                }
            },
            error: function () {
                $(".fixed-mask").remove();
            }
        })
    };

    var showLoadingFun = function () {
        $('#loadmsg').html('<span>正在加载中...</span>');
    };
    var  hideLoadingFun= function () {
        $('#loadmsg').html('');
    }

    //加载未上报数据，加载完再加载已上报数据
    var getUnFinishedShop = function (_t, shopGroupID=0)
    {
        lib.showLoading("加载中...");
        $.ajax({
            url: "/a/sale/Sales/salesMall/GetUnFinishedShop?v="+new Date().getTime(),
            type: "Post",
            data: { t: _t, shopGroupID: shopGroupID, shopName: $("#txtShopName").val()},
            success: function (res) {
                lib.hideLoading();
               
                if (res.m != 1) {
                    lib.showError(res.e);
                    return;
                }
                else {
                    $("#shopMsg").text("未上报与审核未通过的商户(" + res.Count + ")");
                    var h = "";
                    
                    for (var i = 0; i < res.List.length; i++) {
                        h += res.List[i]+"、"
                    }
                    h = h.substring(0, h.length - 1);
                    if (res.Count > 10) {
                        h = h + "...";
                    }

                    $("#ShopNameList").html(h);
                    
                }
                searchData($("#ApproveStatus").val(), $("#labTime").text(), $("#txtShopName").val(), shopGroupID);
            },
            error: function () {
              
            }
        })

    }

    var getHtml = function (d) {
        var html = "";
        html += " <div class=\"u3-item font14 dis_flex\" onclick=\"search.location(" + d.shopId + ", '" + d.time + "');\"><span class='ellipsis box_flex'>" + d.name + "</span>";
        html += "<span class='" + d.stateclass + "'>" + d.state + "</span><i class='u-arrow-r'></i></div>";
        return html;
    }

    var getClass = function (a)
    {
        switch (a) {
            case 0:
                return "status-u2";
            case 1:
                return "status-u1";
            case 2:
                return "status-u3";
        }
    }

    var getshopNameCount = function (state,count)
    {
        state = state + "";
        switch (state) {
            case "0":
                return "待审核商户数据(<em>"+count+"</em>)";
            case "1":
                return "已审核商户数据(<em>"+count+"</em>)";
            case "2":
                return "未通过商户数据(<em>"+count+"</em>)";
            case "-9999":
                return "所有上报商户数据(<em>"+count+"</em>)";
        }
    }


    var btnSub = function () {
        pageIndex = 1;
        $('#SalesData').html("");
        searchData(-9999, $("#labTime").text(), $("#txtShopName").val());
    }

    // 继续加载
    var loadonnew = function () {
        var h = document.documentElement.clientHeight;
        var h1 = document.documentElement.scrollHeight;
        var h2 = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;

        // 离底部100px && 非加载中状态
        if (h2 >= h1 - h - 400 && !loading) {
            searchData($("#ApproveStatus").val(), $("#labTime").text(), $("#txtShopName").val());
        }
    }

    var location = function (shopid,time)
    {
        window.location.href = "/a/sale/Sales/salesMall/SalesDetails?sId=" + shopid + "&Time=" + time;
    }

    return {
        location:location,
        init: initiali,
        btnSub: btnSub,
    };
}();