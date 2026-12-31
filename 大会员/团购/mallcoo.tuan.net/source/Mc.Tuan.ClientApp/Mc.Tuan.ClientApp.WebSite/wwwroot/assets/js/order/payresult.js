var _oid = util.getQueryString('oid');//订单ID

var payresult = {
    init: function () {
        var postData = {
            MallId: $mid,
            OrderId: _oid
        };
        invokeAPI($SiteDomain_API + "Order/GetPayResult", postData, {
            successCallback: function (res) {
                payresult.handel(res.d.Payed);
                if (res.d.Payed) {

                    var html = '<ul>';
                    if (res.d.Coupons.length > 0) {
                        for (var i in res.d.Coupons) {
                            var coupon = res.d.Coupons[i];
                            html += '<li class="dis_flex" data-name="' + coupon.Name + '" data-imgurl="' + encodeURIComponent($SiteDomain_Home + coupon.ImgUrl)
                                + '" data-code="' + coupon.CardVcode + '" name="showCard"><label class="marr10">券码</label><div class="box_flex"><span class="fc_default">' +
                                coupon.CardVcode + '</span>（' + coupon.CouponStatus + '）</div><i class="Sicon-code fr"></i></li>';
                        }
                    } else {
                        html += '<li class="dis_flex"><div class="box_flex" style="text-align: center">已预扣金额<br>若发券失败，将自动退还支付金额</div></li>';
                    }

                    html += '</ul>';
                    $("#coupons").html(html);
                }
            }
        });
        payresult.getRecommend();
    },
    handel: function (suc) {
        var p_href = $SiteDomain + $mid + '/order/detail?oid=' + _oid;//查看订单链接
        var h_href = $SiteDomain_Home + $mid;//首页链接
        if (suc) {
            $("#check1").attr("data-href", p_href);
            $("#goback1").attr("data-href", h_href);
            $('#failwrap').hide();
            $('#successwrap').show();
        } else {
            $("#check2").attr("data-href", p_href);
            $("#goback2").attr("data-href", h_href);
            $('#successwrap').hide();
            $('#failwrap').show();
        }
    },
    getRecommend: function () {
        var imageIds = ['#CurrentRecommendImage', '#FailCurrentRecommendImage'];
        payresult.hideImage(imageIds);
        payresult.tapUnDelegateImage(imageIds);
        var postData = {
            MallID: $mid,
            ModuleID: 3,
            SubModuleID: 32
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.Photo != null) {
                    payresult.bindImage(imageIds, res);
                    if (res.d.ResUrl != null) {
                        payresult.tapDelegateImage(imageIds, res);
                    }
                    payresult.showImage(imageIds);
                }
            }
        });
    },
    hideImage: function (imageIds)
    {
        var handler = function(imageId) {
            $(imageId).hide();
        }
        payresult.batchHandler(imageIds, handler);
    },
    showImage: function (imageIds) {
        var handler = function (imageId) {
            $(imageId).show();
        }
        payresult.batchHandler(imageIds, handler);
    },
    bindImage: function (imageIds, res)
    {
        var handler = function (imageId, res) {
            $(imageId).attr('src', util.formatImgUrl(res.d.Photo, 750, 240, 1));
        }
        payresult.batchHandler(imageIds, handler, res);
        
    },
    tapUnDelegateImage: function (imageIds) {
        var handler = function (imageId) {
            $(document).tapUnDelegate(imageId);
        }
        payresult.batchHandler(imageIds, handler);
    },
    tapDelegateImage : function(imageIds, res){
        var handler = function (imageId, res) {
            $(document).tapDelegate(imageId, function () {
                app.gotoPage(res.d.ResUrl);
            });
        }
        payresult.batchHandler(imageIds, handler, res);
    },
    batchHandler:function(imageIds, handler, res) {
        $.each(imageIds,
            function(i, item) {
                handler(item, res);
            });
    }
}
$(document).delegate("li[name=showCard]", "click", function () {
    var name = $(this).data("name");
    var url = $(this).data("imgurl");
    var code = $(this).data("code");
    ui_ctrl.mcAlert("<p class='taC'><img style='width:50%' src='" + decodeURIComponent(url) + "'/><br/><div class='mart10 taC font18'>" + code + "</div></p>", name);

});