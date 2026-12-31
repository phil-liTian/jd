var btnSubmit = $('.btn-submit');
var plateSearch = $('#plateSearch');
var keyListContent = $('.keyList-content');
var searchListContent = $('.searchList-content');
var parkid = util.getQueryString('pid');
var payurl = util.getQueryString('payurl');
var keyListCount = 5;
var type = false; //是否无图
var pageSize = 16; //显示数量
var pageIndex = 1; //页码
var type0_Space = 500; //有图的时候 可视区域
var type1_Space = 200; //无图的时候 可视区域
var stopScroll = false; //暂无数据的时候停止事件
var getJson = true; //防止重复请求接口
var parkfindcar = {
    init: function () {
        //浏览器窗口高度 - 头高度 - 查询区域高度 - 44px
        $('.searchList-wraper').height($(window).height() - $('.hd_nav').height() - $('.carPlate-search').height() + 62);
        $('.manualFindCar').attr('data-href', $MapWebSite + $mid + "/shop/p0#parkfn=findcar&payurl=" + payurl);

        if ((plateSearch.val() !== '') && (plateSearch.val().length >= 3)) {
            btnSubmit.addClass('active');
        };

        getCarKeyList();
        menu.parkDetail(parkid, 12);
    }
}

plateSearch.bind('input propertychange', function () {
    var val = $.trim($(this).val());
    if (val == '') {
        btnSubmit.removeClass('active');
    } else {
        if (val.length >= 3)
            btnSubmit.addClass('active');
        else
            btnSubmit.removeClass('active');
    }
});

btnSubmit.click(function () {
    if (!$(this).hasClass('active')) { return false; }
    var carKeyList = util.getCookie('carKeyList');
    var serchKey = plateSearch.val();
    var newCarKeyList = [];
    searchListContent.html('');
    pageIndex = 1; //页码
    stopScroll = false; //暂无数据的时候停止事件
    $('.searchList-wraper').show();
    if (carKeyList == null) {
        carKeyList = serchKey;
    } else {
        newCarKeyList = carKeyList.split(',');
        carKeyList = '';
        for (var i = 0; i < newCarKeyList.length; i++) {
            if (newCarKeyList[i] !== serchKey) {
                carKeyList += ',' + newCarKeyList[i];
            }
        }
        carKeyList = serchKey + carKeyList;
    }
    util.setCookie('carKeyList', carKeyList);
    $('.carPlate-keyList').hide();
    $('.carPlate-searchList').show();
    //submit
    getSearchList();
});

$('#del-keyList').click(function () {
    util.delCookie('carKeyList');
    getCarKeyList();
});

function getCarKeyList() {
    var carKeyList = util.getCookie('carKeyList');
    if (carKeyList == null) { $('.carPlate-keyList').hide(); return false; }
    $('.carPlate-keyList').show();
    var isArray = carKeyList.split(',');
    var str = '';
    for (var i = 0; i < isArray.length; i++) {
        if (keyListCount == i) { break; }
        str += '<li><em>' + isArray[i] + '</em><span>常用车牌</span></li>';
    }
    keyListContent.html(str);
    keyListContent.find('li').click(function () {
        plateSearch.val($(this).find('em').text());
        btnSubmit.addClass('active');
    });

}

function getSearchList() {
    if (getJson) { getJson = false; } else { return false; }
    var postData = {
        MallID: $mid,
        ParkID: parkid,
        PlateNo: plateSearch.val(),
        PageIndex: pageIndex,
        PageSize: pageSize
    };
    invokeAPI($SiteDomain_API + "Park/GetCarLocation", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null && res.d.length > 0) {
                var str = '';
                type = res.ips;
                var arr = res.d;
                var redicturl = $MapWebSite + $mid + "/shop/p0#parkfn=findcar&payurl=";
                if (type) {
                    searchListContent.removeClass('typeList');
                    for (var key in arr) {
                        var url = redicturl + (payurl == "" ? "" : encodeURIComponent(decodeURIComponent(payurl) + "&plateNo=" + arr[key].PlateNo)) + "&maid=" + arr[key].MapAreaID + '&fid=' + arr[key].FloorID + "&plateNo=" + encodeURIComponent(arr[key].PlateNo) + '&spaceNo=' + arr[key].SpaceNo;
                        str += '<li><a data-href="' + url + '" class="isMap"><img src="' + arr[key].CarImage + '" alt="" /></a><a href="' + url + '" class="isName">' + (arr[key].PlateNo == '' ? '&nbsp;' : arr[key].PlateNo) + '</a></li>';
                    }
                } else {
                    for (var key in arr) {
                        var url = redicturl + (payurl == "" ? "" : encodeURIComponent(decodeURIComponent(payurl) + "&plateNo=" + arr[key].PlateNo)) + "&maid=" + arr[key].MapAreaID + '&fid=' + arr[key].FloorID + "&plateNo=" + encodeURIComponent(arr[key].PlateNo) + '&spaceNo=' + arr[key].SpaceNo;
                        str += '<li><a data-href="' + url + '" class="isName">' + (arr[key].PlateNo == '' ? '&nbsp;' : arr[key].PlateNo) + '<span class="isPosition"><i class="Sicon-addr"></i>' + arr[key].Area + " " + arr[key].SpaceNo + '</span></a></li>';
                    }
                    searchListContent.addClass('typeList');
                }
                searchListContent.append(str).show();

                $('.noSearchResults').hide();
                if (arr.length < pageSize) {
                    stopScroll = true;
                    searchListContent.append('<li class="lastListTip">以上为全部</li>').show();
                } else {
                    stopScroll = false;
                }
            }
            else {
                stopScroll = true;
                if (searchListContent.find('li').length > 0) {
                    searchListContent.append('<li class="lastListTip">以上为全部</li>').show();
                }
                else {
                    $('.searchList-wraper').hide();
                    if (pageIndex == 1) {
                       $('.noSearchResults').show();
                    }
                }
            }
            getJson = true;
        },
        errorCallback: function (res) {
            getJson = true;
        }
    }, 1);
}


$('.searchList-wraper').scroll(function () {
    var space = $('.searchList-content').height() - $(this).scrollTop() - $(this).height();
    if (type) {
        space = space - type0_Space;
    } else {
        space = space - type1_Space;
    }

    if (!stopScroll && space < 0) {
        stopScroll = true;
        pageIndex++;
        getSearchList();
    };
});

//var editBtn = function (res) {
//    $(".clearfixed").empty();
//    var btnName = "";
//    var btnUrl = "";
//    var btnIcon = "";
//    var ParkBtnList = res.d.ParkingButtonList;
//    if (ParkBtnList.length > 0) {
//        var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
//        if (btnurldata != null && btnurldata.length > 0) {
//            for (var i = 0; i < ParkBtnList.length; i++) {
//                btnUrl = ParkBtnList[i].ButtonUrl;
//                btnName = ParkBtnList[i].ButtonShowName;
//                btnIcon = '<i style="background-image:url(' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>'

//                if (ParkBtnList[i].IsUsed) {
//                    $(".clearfixed").append('<li class="footer_href" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
//                }
//            }
//        }
//    }
//}

//var parkDetail = function () {
//    var postData = {
//        ParkID: parkid
//    };

//    invokeAPI($SiteDomain_API + "Park/ParkDetail", postData, {
//        successCallback: function (res) {
//            if (res != null && res.d != null) {
//                editBtn(res);
//            }
//        },
//        errorCallback: function (res) {

//        }
//    }, 1);
//}

//parkDetail();