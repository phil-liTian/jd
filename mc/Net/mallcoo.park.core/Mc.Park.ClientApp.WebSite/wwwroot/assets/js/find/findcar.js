var pagejs = function () {
    var platenum = "";
    
    var handle = function (park) {
        
        $(document).on("click", ".wrap", function () {
            platenum = "";
            $(".weui-flex__item").each(function (index, obj) {
                platenum += $(obj).html();
            });
            if (platenum.length == 7 || platenum.length == 8) {
                $("#paybtn").removeClass("disabled");
            } else {
                $("#paybtn").addClass("disabled");
            }
        });
        
        //查缴停车费
        $(document).on("click", "#paybtn", function () {
            //lib.showLoading();
            var url = 'https://indoorview.map.qq.com/ea16641026a711e8a60503d340d9f49e?navigation=;' + platenum;
            newGoToPage(url);
        });
        
        //加载按钮
        editBtn(park);
        //meun.parkDetail(park.ID, 12);

        var parkdata = park;
        if (parkdata != null && parkdata.ParkIndexLogo != "" && parkdata.ParkIndexLogo != null) {
            readimg();
            //窗口变化时实时读取上传图片的宽度大小
            $(window).resize(function () {
                readimg();
            })
            function readimg() {
                var img = new Image();
                img.src = parkdata.ParkIndexLogo.indexOf("http:") > -1 ? parkdata.ParkIndexLogo : util.formatImgUrl(parkdata.ParkIndexLogo, 750, 240, 3, 80, "_raw");
                img.onload = function () {
                    var imgscale = (img.height) / (img.width);
                    var wh = $("body").width();
                    var ht = wh * imgscale;
                    $("#ParkIndexLogo").css({ background: "url('" + img.src + "') no-repeat 0 0", backgroundSize: "100% auto", height: ht });
                }
            }
        }
        else {
            $("#ParkIndexLogo").attr("style", "");
        }
    }

    //var editBtn = function (res) {
    //    console.log(res);
    //    $("#homeMenu").empty();
    //    var btnName = "";
    //    var btnUrl = "";
    //    var btnIcon = "";
    //    var ParkBtnList = res.ParkingButtonList;
    //    if (ParkBtnList.length > 0) {
    //        var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
    //        if (btnurldata != null && btnurldata.length > 0) {
    //            console.log(btnurldata);
    //            for (var i = 0; i < ParkBtnList.length; i++) {
    //                if (ParkBtnList[i].IsUsed) {
    //                    btnUrl = ParkBtnList[i].ButtonUrl;
    //                    btnName = ParkBtnList[i].ButtonShowName;
    //                    //var imgUrlCurrent = ParkBtnList[i].ParkingButtonType == 1 ? highUrl : imgUrl;
    //                    var css = ParkBtnList[i].ParkingButtonType == 10 ? "cur" : "";
    //                    var html = '<li class="footer_href ' + css + '" data-href="' + btnUrl + '">';
    //                    html += '<svg class="icon icon-picon' + (i + 1) + '"><use xmlns:xlink="http://www.w3.org/1999/xlink" xlink:href="#icon-picon' + (i + 1) + '"></use></svg>';
    //                    //html += '<i style="display:none;background-image:url(' + imgUrlCurrent + ');"></i>';
    //                    html += '<p class="tit">' + btnName + '</p>';
    //                    html += '</li>';
    //                    //$(".clearfixed").append('<li class="footer_href" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
    //                    $("#homeMenu").append(html);
    //                }
    //            }
    //        }
    //    }
    //}
    var editBtn = function (res) {
        $("#homeMenu").empty();
        var btnName = "";
        var btnUrl = "";
        var btnIcon = "";
        var ParkBtnList = res.ParkingButtonList;
        if (ParkBtnList.length > 0) {
            var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
            if (btnurldata != null && btnurldata.length > 0) {
                for (var i = 0; i < ParkBtnList.length; i++) {
                    btnUrl = ParkBtnList[i].ButtonUrl;
                    btnName = ParkBtnList[i].ButtonShowName;
                    btnIcon = '<i style="background-image:url(' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>'

                    if (ParkBtnList[i].IsUsed) {
                        $("#homeMenu").append('<li class="footer_href" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
                    }
                }
            }
        }
    }
    return {
        init: function (park) {
            handle(park);
        }
    }
}();