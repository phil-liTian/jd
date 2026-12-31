window.onload = function () {
    $('.btn-slider').click(function () {
        $(this).parents('.carPark-sliderBox').toggleClass('active');
    });
}
function redict(url) {
    app.gotoPage(url);
}

var park = {
    recommend: function () {
        var postData = {
            RefID: 0,
            MallID: $mid,
            ModuleID: 2,    //车场
            SubModuleID: 22 //车场首页详情
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    var html = new EJS({ text: $("#shopRecommend").html() }).render({ recommend: res.d });
                    $("#div_Recommend").append(html);
                    $("#div_Recommend").show();
                }
            },
            errorCallback: function (e) {
                alert(e);
            }
        });
    },
     
    detail: function (parkid, res) {
        if (res != null && res.d != null) {
            if (res.d.Ad.length > 0) {
                var adArr = res.d.Ad.split(',');
                $('.parkingActivity .slider-title').html('<a data-href="' + adArr[1] + '">' + adArr[0] + '<i class="icon-goInPage"></i></a>');
                $('.parkingActivity').show();
            }
            if (res.d.PayDesc.length > 0) {
                $(".paydesc").html(res.d.PayDesc.replace(/\r\n/g, "</br>"));
                $(".paydesc").parents(".carPark-sliderBox").show();
            }
            if (!res.d.IsHideVacancy) {
                $("#remainCount").find("em").html('<span class="fc_default">' + res.d.RemainCount + "</span>空位/" + res.d.TotalCount + "总车位");
            }
            else {
                $("#remainCount").find("em").html(res.d.TotalCount + "总车位");
            }
            if (res.d.Tel.length > 0) {
                var html = '<div class="que_item"  data-tel="' + res.d.Tel + '" data-telList="' + res.d.Tel + '" ><span class="q_tit"><i class="Sicon-call color_orange"></i>' + res.d.Tel.split(',')[0] + '</span><button class="takeque">拨打</button></div>';
                $('.tel').append(html);
                $('.tel').parents(".carPark-sliderBox").show();
            }

            var btnName = "";
            var btnUrl = "";
            var typeUrl = "";
            var ParkBtnList = res.d.ParkingButtonList;
            if (ParkBtnList.length > 0) {
                var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
                if (btnurldata != null && btnurldata.length > 0) {
                    for (var i = 0; i < ParkBtnList.length; i++) {
                        typeUrl = ParkBtnList[i].ButtonUrl;
                        btnName = ParkBtnList[i].ButtonShowName;
                        btnUrl = '<i style="background:none !important"><img src="' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + '" width="100%" height="100%" alt="" /></i>';
                        if (ParkBtnList[i].IsUsed) {
                            $(".carPark-menu ul").append("<li><a data-href=\"" + typeUrl + "\">" + btnUrl + "<strong>" + btnName + "</strong></a></li>");
                        }
                    }
                } else {
                    var btnclass = "";
                    var payUrl = "";
                    switch (res.d.PaymentSearchType) {
                        case 2:
                            payUrl = "/ParkFee/PayByQrcode?pid=" + parkid;
                            break;
                        case 3:
                            payUrl = "/ParkFee/PayByBarcode?pid=" + parkid;
                            break;
                        default:
                            payUrl = "/ParkFee/PayByPlate?pid=" + parkid;
                            break;
                    }
                    for (var i = 0; i < ParkBtnList.length; i++) {
                        switch (ParkBtnList[i].ParkingButtonType) {
                            case 2:
                                btnclass = "Sicon-pen";
                                typeUrl = $MapWebSite + $mid + "/shop/p0#parkfn=markcar";
                                break;
                            case 1:
                                btnclass = "Sicon-wallet";
                                typeUrl = payUrl;
                                break;
                            case 3:
                                btnclass = "Sicon-car";
                                var payurl = res.d.IsSupportOnlinePay ? CreateWholeUrl(payUrl) : "";
                                if (res.d.RemeberSpaceType == 1) {
                                    typeUrl = "/Park/FindCar?pid=" + parkid + "&payurl=" + encodeURIComponent(payurl);
                                }
                                else {
                                    typeUrl = $MapWebSite + $mid + "/shop/p0#parkfn=findcar&payurl=" + encodeURIComponent(payurl);
                                }
                                break;
                            case 4:
                                btnclass = "Sicon-CarPlace";
                                typeUrl = "/Park/CarPlaceList?pid=" + parkid + "";
                                break;
                        }
                        btnName = ParkBtnList[i].ButtonShowName != "" ? ParkBtnList[i].ButtonShowName : ParkBtnList[i].ButtonDefaultName;
                        btnUrl = ParkBtnList[i].ButtonIcon == "" ? "<i class=\"" + btnclass + "\"></i>" : '<i style="background:none !important"><img src="' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + '" width="100%" height="100%" alt="" /></i>';
                        if (ParkBtnList[i].IsUsed) {
                            $(".carPark-menu ul").append("<li><a data-href=\"" + typeUrl + "\">" + btnUrl + "<strong>" + btnName + "</strong></a></li>");
                        }
                    }
                }
            }
            $(".carPark-container").show();
        }
    }
}