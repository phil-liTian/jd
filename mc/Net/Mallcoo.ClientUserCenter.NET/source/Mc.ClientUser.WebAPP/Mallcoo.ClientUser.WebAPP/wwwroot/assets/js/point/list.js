;
// 初次加载
var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
app.onReady(function () {
    point.list(false);
    point.BonusTips();

    $(document).tapDelegate("#thelist .item", function () {

        // "&Desc=" + $(this).find("h6").text();
        //var data = "BonusType=" + encodeURIComponent($(this).find(".c_BonusType").text())
        //    + "&BonusTime=" + encodeURIComponent($(this).find("#point_time").text())
        //    + "&Bonus=" + encodeURIComponent($(this).find(".c_Bonus").text())
        //    + "&Desc=" + encodeURIComponent($(this).find(".c_desc").text())
        //    + "&Remark1=" + encodeURIComponent($(this).find(".r1").text())
        //    + "&Remark2=" + encodeURIComponent($(this).find(".r2").text())
        //    + "&Remark3=" + encodeURIComponent($(this).find(".r3").text())
        //    + "&Remark4=" + encodeURIComponent($(this).find(".r4").text())
        //    + "&MallName=" + encodeURIComponent($(this).find(".c_MallName").text())

        var consumeSkuList = $(this).find(".c_ConsumeSkuList").text();
        if (!util.isNullOrEmpty(consumeSkuList) && IsJSON(consumeSkuList)) {
            consumeSkuList = JSON.parse(consumeSkuList);
        }
        var obj = {
            BonusType: encodeURIComponent($(this).find(".c_BonusType").text()),
            BonusTime: encodeURIComponent($(this).find("#point_time").text()),
            Bonus: encodeURIComponent($(this).find(".c_Bonus").text()),
            Desc: encodeURIComponent($(this).find(".c_desc").text()),
            Remark1: encodeURIComponent($(this).find(".r1").text()),
            Remark2: encodeURIComponent($(this).find(".r2").text()),
            Remark3: encodeURIComponent($(this).find(".r3").text()),
            Remark4: encodeURIComponent($(this).find(".r4").text()),
            MallName: encodeURIComponent($(this).find(".c_MallName").text()),
            TotalAmount: encodeURIComponent($(this).find(".c_TotalAmount").text()),
            PromotionAmount: encodeURIComponent($(this).find(".c_PromotionAmount").text()),
            ConsumeSkuList: consumeSkuList,
        }

        util.setCookie('_BonusDetail', JSON.stringify(obj), $CookieExpiresDays, '', $CookieCommonDomain);
        var url = domain + $mid + "/point/listDetails";
        app.gotoPage(url);
    });



    //拨打电话
    // $(document).delegate("#telphone", 'click', function () {
    $(document).delegate("#telphone", 'click', function () {
        var tel = $(this).attr("data-tel");
        var telList = $(this).attr("data-telList") || '';
        if (telList.indexOf(',') !== -1) {
            var str = '';
            telList = telList.split(',');
            for (var key in telList) {
                str += '<a data-tel="' + telList[key] + '" class="fc_default">' + telList[key] + '</a>';
            }
            $.Zebra_Dialog('', {
                'source': { 'inline': str },
                'buttons': false,
                'custom_class': 'tel_pop',
                'title': '拨打电话',
                'show_close_button': false,
            });
        } else {
            if ($IsFromApp) {
                appNative.device.phoneCall(tel);
            } else {
                window.location.href = 'tel:' + tel;
            }
        }
    });


});
function IsJSON(str) {
    if (typeof str == 'string') {
        try {
            var obj = JSON.parse(str);
            if (typeof obj == 'object' && obj) {
                return true;
            } else {
                return false;
            }

        } catch (e) {
            return false;
        }
    }

    return false;
}
// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        point.list(true);
    }
}
window.addEventListener('scroll', loadonnew, false);

function GetHtml(list) {
    var str = "";
    for (var i = 0; i < list.length; i++) {
        str += "<div class='item' ><h3 class='font14 ellipsis'>" + (list[i].Desc == null ? "" : list[i].Desc) + "&nbsp;&nbsp;&nbsp;"
            + (list[i].Bonus >= 0 ? "<span class='font15 f-green'>+" + list[i].Bonus + "积分</span>" :
                "<span class='font18 f-brown'>" + list[i].Bonus + "积分</span>") + "</h3>"

            + "<p> " + util.dateFormat(list[i].BonusTime, 'yyyy-MM-dd  HH:mm:ss') + "</p>"
            + "<span class='score'><em class='font14'>" + list[i].BonusType + "</em></span>"
            + "<h6 style='display: none;'>" + list[i].ID + "</h6> </div>";
    }
    return str;
}

var point = {
    // 填充数据 isAppend：是否是继续加载
    list: function (isAppend) {
        if (over) {
            return false;
        }
        // 加载中
        loading = true;
        var requestData = { MallID: $mid, PageIndex: pageIndex, PageSize: pageSize };
        invokeAPI($SiteDomain_API + "Bonus/GetBonusHistoryList", requestData, {
            successCallback: function (res) {
                var result = res.d;
                if (pageIndex != 1) {
                    // 最后一页
                    if (result != null && result.GetBonusHistoryList.length < pageSize) {
                        over = true;
                        if ($('#thelist .nodata').length == 0) {
                            $('#loadmsg').html('以上为全部');
                        }
                        if (result.GetBonusHistoryList.length == 0) {
                            return;
                        }
                    }
                    else {
                        $('#loadmsg').html('<span>正在加载中...</span>');
                    }
                }
                pageIndex += 1;
                if (res.m == 1) {
                    $('#totalBonus').html(result.TotalBonusStr);
                    $("#telphone").attr("data-tel", result.TelPhone);   //TelPhone
                    $("#telphone").attr("data-tellist", result.TelPhone)
                    var str = '';
                    var list = result.GetBonusHistoryList;
                    if (list.length > 0) {
                        //for (var i = 0; i < list.length; i++) {
                        //    str += '<div class="item"><h3 class="font14 ellipsis">' + list[i].BonusType +
                        //        '</h3><p>' + util.dateFormat(list[i].BonusTime, 'yyyy.MM.dd HH:mm:ss') +
                        //        '</p><span class="score">' + (list[i].Bonus>=0?+'<em class="font18 f-brown">' + list[i].Bonus + '</em>'+:+'')
                        //        '<em class="font18 f-brown">' + list[i].Bonus + '</em>' +
                        //        '积分</span></div>';
                        //}
                        // str = GetHtml(list);

                        var tempMC = doT.template($('#listItem').html(), undefined);
                        for (var i = 0; i < list.length; i++) {
                            str += tempMC(list[i]);
                        }
                    }
                    else {
                        str = '<div class="nodata">暂无数据</div>';
                    }
                    //$('#thelist').html(str);
                    if (isAppend) {
                        $('#thelist').append(str);
                    }
                    else {
                        $('#thelist').html(str);
                    }
                    // 加载结束
                    loading = false;
                }
            },
            showLoadingFun: function () {
                $('#loadmsg').html('<span>正在加载中...</span>');
            },
            hideLoadingFun: function () {
                $('#loadmsg').html('');
            }
        });
    },
    BonusTips: function () {
        var requestData = { MallID: $mid };
        invokeAPI($SiteDomain_API + "Bonus/GetUserExpiredBonus", requestData, {
            successCallback: function (res) {
                if (res != null && res != "" && res.d != null && res.d != "" && !util.isNullOrEmpty(res.d.ExpiredBounsTips)) {
                    $("#bonusTipsDetail").html(res.d.ExpiredBounsTips);
                    $("#divBonusTips").show();
                }
            }
        });
    }
}