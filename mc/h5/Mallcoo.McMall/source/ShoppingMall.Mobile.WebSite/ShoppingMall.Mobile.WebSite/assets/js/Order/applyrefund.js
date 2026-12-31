//退款申请页面js
var applyRefund = {
    fileSelect: function (e) {
        e = e || window.event;
        var files = this.files;
        var pID = $(this).siblings(".img").attr("id")
        var p = document.getElementById(pID);

        for (var i = 0, f; f = files[i]; i++) {
            var reader = new FileReader();
            reader.onload = (function (file) {
                return function (e) {
                    p.innerHTML = '<img src="' + this.result + '" alt="' + file.name + '" id="' + pID + 'result"/><i id="result_del"></i>'
                    var tempResultID = pID + 'result';
                    var tempResult = $('#' + tempResultID);
                    var w = tempResult.width(), h = tempResult.height();
                    if (w / h > 1) {
                        tempResult.width('100%');
                    } else {
                        tempResult.height('100%');
                    }
                    p.style.visibility = 'visible';
                };
            })(f);
            //读取文件内容
            reader.readAsDataURL(f);
        }
    },
    getData: function (data) {
        invokeAPIAsync("/Order/GetOrderDetailById", data, true, "  post", function (res) {
            if (res.m == 1) {
                var priceDesc = priceUtil.getPriceDesc2(res.d.SalePrice, res.d.Points);
                //$("#skuStoreCount").val(res.d.Quantity - res.d.BackQuantity);
                salePrice = res.d.SalePrice;
                points = res.d.Points;
                backQuantity = 0;
                qtyLimit = res.d.Quantity - res.d.BackQuantity;
                qtyMin = 0;
                //$("#spanRefundPrice").html(0);
                //$("#skuStoreCount").val(0);
                $("#quantity").val(0);
                
                if (res.d.ProductSource3TP == 2) {//JD订单只支持全数量退款
                    backQuantity = qtyMin = qtyLimit;

                    $("#quantity").val(qtyLimit);
                    var priceDesc = priceUtil.getPriceDesc2(salePrice * qtyLimit, points * qtyLimit);
                    $("#spanRefundPrice").html(priceDesc);
                }
                $('.mc_count').mcCount({
                    min: qtyMin,
                    max: qtyLimit,
                    callback: function (e, obj) {
                        backQuantity = e;
                        var priceDesc = priceUtil.getPriceDesc2(salePrice * e, points * e);
                        $("#spanRefundPrice").html(priceDesc);
                    }
                });
            }
            else {
                dialog(res.e);
            }
        });
    },
    init: function () {
        var data = {
            orderDetailId: orderDetailId,
        };
        applyRefund.getData(data);
        
        appNative.header.rightText("提交申请", "submitRefund");       
    },
    event: function () {
        $('input[name="filePhotoBox"]').bind('change', applyRefund.fileSelect);

        $('#preview,#previewSec,#previewThi').bind('tap', function (e) {
            if (e.target.tagName.toLowerCase() == 'i') {
                setTimeout(function () {
                    $(e.target).parent().html('').css('visibility', 'hidden');
                }, 10)
            }
        })

        //退款原因切换
        $(document).tapDelegate("#divWay li", function () {
            $("#divWay em").removeClass('cofcoic-radio');
            if ($(this)[0].innerHTML.indexOf("em") > -1) {
                $(this).find("em").addClass('cofcoic-radio');
                reason = $(this).find("em").attr("data-val");
                $("#otherReason").val("");
            }
            else {
                reason = "";
            }
        });

        $("#SubmitRefund").tapLive(function () {
            submitRefund();
        });
    }
}