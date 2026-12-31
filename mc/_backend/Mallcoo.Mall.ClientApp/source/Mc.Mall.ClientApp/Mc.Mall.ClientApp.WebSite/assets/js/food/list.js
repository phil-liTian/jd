;
// 初次加载
var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
var subCategoryID = 0;//商户的二级业态
var orderField = 1;//排序
var reflashCuisinesData = true;//重新获取菜系数据
var reflashSort = true;//重新刷新排序
var firColData = '';   //一列显示数据
var sortData = '';    //排序数据
var scrobar0 = null;  //滚动条变量 
var scrobar1 = null;
var scrobar2 = null;
var mapBtnName = '', mapBtnJS = '';//app用
$("#txtKeyword").val(decodeURI(util.getQueryString("key") || ""));
app.onReady(function () {
    getData(false);
})

// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        getData(true);
    }
}
window.addEventListener('scroll', loadonnew, false);

// 填充数据 isAppend：是否是继续加载
function getData(isAppend) {
    var key = $("#txtKeyword").val();
    if (over) {
        return false;
    }
    // 加载中
    loading = true;
    var postData = {
        MallID: $mid,
        Key: decodeURI(key),
        SubCategoryID: subCategoryID,
        OrderField: orderField,//排序
        pageIndex: pageIndex,
        pageSize: pageSize
    };
    invokeAPI($SiteDomain_API + "Restaurant/GetList", postData, {
        successCallback: function (res) {
            var str = '';
            var hasMap = res.d.HasMap;
            if (hasMap) {
                mapBtnName = '地图';
                mapBtnJS = 'gotoMapJS';
                $('.nbar_tit_v2').show();
                $(".shopwrap .nbar_c_v2").css("marginRight", 55);
            } else {
                $(".shopwrap .nbar_c_v2").css("marginRight", 20);
            }
            if (!res.d.HasFood) {
                str += "<div class=\"nodata\">未开通此功能</div>";
                $('#loadmsg').text('');
                $('#thelist').html(str);
                return;
            }
            var result = res.d.FoodList;
            if (pageIndex != 1) {
                // 最后一页
                if (result != null && result.length < pageSize) {
                    over = true;
                    if ($('#thelist .nodata').length == 0) {
                        $('#loadmsg').html('以上为全部');
                    }
                    if (result.length == 0) {
                        return;
                    }
                }
                else {
                    $('#loadmsg').html('<span>正在加载中...</span>');
                }
            }
            pageIndex += 1;
            if (result != null && result.length > 0) {
                var sidList = [];
                for (var i = 0; i < result.length; i++) {
                    var promotion = result[i].HasGroupon ? '<span class="shopicon1">团</span>' : '';
                    promotion += result[i].HasPromotion ? '<span class="shopicon3">惠</span>' : '';
                    var corner = (!util.isNullOrEmpty(result[i].Corner) ? ('<em class="tag1" style="background-color:' + result[i].ConerColor + ' !important">' + result[i].Corner + '</em>') : '');//角标
                    var subCate = !util.isNullOrEmpty(result[i].SubCommercialTypeName) ? result[i].SubCommercialTypeName : '';
                    var address = result[i].AddressExt;
                    var iconAddress = '';//'class="Sicon-Address"';
                    var mapURL = "javascript:void();";
                    //以/结尾时，则去掉/
                    //address = address.trimRight();
                    if (hasMap) {
                        var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
                        iconAddress = 'Sicon-Address';
                        mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
                    }
                    //if (address != null && address.length > 0) {
                    //    var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
                    //    mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
                    //}
                    //else {
                    //    address = "";
                    //    iconAddress = '';
                    //}
                    //虚拟商户无地址
                    if (result[i].ShopMode == 2) {
                        iconAddress = '';
                    }

                    //卡优惠信息
                    var promotionInfo = "";
                    if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                        var pArray = result[i].PromotionInfo.split('<br />');
                        promotionInfo = '<div class="coupon marb10"><span class="coupon_style">卡优惠</span>' + pArray[0] + "..." + '</div>';
                    }

                    sidList.push(result[i].ID);
                    str += '<li>';
                    str += '<div data-href="' + $SiteDomain + $mid + '/shop/detail?id=' + result[i].ID + '" class="s_item dis_box" id="fd' + result[i].ID + '">';
                    str += '<div class="pic"><img src="' + util.formatImgUrl(result[i].Logo, 160, 160) + '" />' + corner + (result[i].OpStatus != "营业中" ? '<cite class="mark"><span>' + result[i].OpStatus + '</span></cite>' : "") + '</div>';
                    str += '<div class="caption box_flex">';
                    str += '<div class="tit"><span class="shopname font16">' + result[i].Name + '</span>';
                    str += '<span id="proList' + result[i].ID + '">' + promotion + '</span></div>';
                    str += '<div class="infor"><span>' + subCate + '</span><span>' + address + '</span></div>';
                    //去掉商户列表点赞数显示
                    //str += '<div class="state"><span><i class="Sicon-assist"></i>' + result[i].PraiseSum + '</span>';
                    //卡优惠说明
                    str += promotionInfo;
                    if (result[i].PerCost > 0) {
                        str += '<span>￥' + result[i].PerCost + '/人</span>';
                    }
                    str += '<i data-href="' + mapURL + '" class="' + iconAddress + '"></i>';
                    str += '</div>';
                    str += '</div></div></li>';
                }
                getLineList(sidList);
            }
            else {
                str += "<div class=\"nodata\">暂无数据</div>";
                $('#loadmsg').text('');
            }
            if (isAppend) {
                $('#thelist').append(str);
            }
            else {
                $('#thelist').html(str);
            }
            // 加载结束
            loading = false;
            createSearchHeader();
        },
        showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
        hideLoadingFun: function () { $('#loadmsg').html(''); }
    })
}

////app头部
//function createSearchHeader() {
//    if ($IsFromApp) {
//        var initSearchContent = {
//            hintstring: '输入商户名或品牌名',
//            rightstring: mapBtnName,
//            suggestjavascript: 'suggestJS',
//            searchjavascript: 'searchJS',
//            rightstringjavascript: mapBtnJS,
//        }
//        appNative.createSearchHeader(initSearchContent);
//    }
//}

//APP 头部
function createSearchHeader() {
    if ($IsFromApp) {
        var initSearchContent = {
            hintstring: '输入商户名或品牌名',
            rightstring: mapBtnName,
            focusjavascript: 'appFocusJS',//获取光标事件
            suggestjavascript: 'suggestJS',//回车事件
            searchjavascript: 'searchJS',//搜索按钮事件
            rightstringjavascript: mapBtnJS,
            leftbackjavascript: 'appBackJS'//返回事件
        }
        appNative.createSearchHeader(initSearchContent);
    }
}

var isAppBack = false;
//APP 返回事件
function appBackJS() {
    if (isAppBack) {
        isAppBack = false;
        $(".hispanel").hide();
        $(".shopwrap").show();
    } else {
        isAppBack = true;
        app.backPage();
    }
}

//APP 获取光标事件，展示历史记录
function appFocusJS() {
    if ($IsFromApp) {
        isAppBack = true;
        $(".shopwrap").hide();
        $(".hispanel").show();
        searchHistoryList();
    }
}


//搜索按钮funciton
function searchJS(searchStr) {
    try {
        if (typeof (searchStr) != "undefined" && !util.isNullOrEmpty(searchStr)) {
            searchStr = encodeURI(searchStr);
        }
        else {
            searchStr = encodeURI($("#txtKeyword1").val())
        }
        app.redirectUrl($SiteDomain + $mid + "/food/list?key=" + searchStr);
    } catch (ex) { alert(ex); }
}

//suggest funciton
function suggestJS(suggestStr) {
    var v = '';
    if (typeof (suggestStr) != "undefined" && !util.isNullOrEmpty(suggestStr)) {
        v = decodeURI(suggestStr.trim());
    }
    else {
        v = decodeURI($("#txtKeyword1").val().trim())
    }
    if (v != "") {
        $(".sear_recording").show();
        $(".sear_recorded").hide();
    }
    else {
        $(".sear_recording").hide();
        $(".sear_recorded").show();
    }

    pageIndex = 1;
    var postData = {
        MallID: $mid,
        Key: v,
        pageIndex: pageIndex,
        pageSize: pageSize
    };
    invokeAPI($SiteDomain_API + "Restaurant/GetListSearch", postData, {
        successCallback: function (res) {
            var str = '';
            $(".shopwrap").hide();
            $(".hispanel").show();
            if (res != null && res.d != null && res.d.length > 0) {
                for (var i = 0; i < res.d.length; i++) {
                    var address = (!util.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!util.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') + ' ' + (!util.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '');
                    var id = res.d[i].ID;
                    var name = res.d[i].Name;
                    var subCategory = res.d[i].SubCommercialTypeName;
                    str += '<li data-url="' + $SiteDomain + $mid + '/shop/detail?id=' + id + '" data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="' + address + '">' +
                        '<span class="shopname">' + name + '</span>' +
                        '<em class="type">' + subCategory + '</em>' +
                        '<span class="addr fr">' + address + '</span></li>';
                }

            }
            else {
                str += "<div class=\"nodata\">暂无数据</div>";
            }

            $('#thelistSearch').html(str);
        }
    });
}

//goto Map
function gotoMapJS() {
    app.gotoPage(mapUrl);
}

//排号
function getLineList(sidList) {
    setTimeout(function () {
        var postData = {
            MallID: $mid,
            ShopIDList: sidList
        };
        invokeAPI($SiteDomain_API + "Restaurant/GetLineStatusBatch", postData, {
            successCallback: function (res) {
                if (res.d.IsQueue) {//该商场是否支持排号
                    var list = res.d.ShopQueueStatusList;
                    if (list != null) {
                        for (var i = 0; i < list.length; i++) {
                            var str = '';
                            var status = list[i].ShopQueueStatus;
                            var id = list[i].ShopID;
                            switch (status) {
                                case 0://排号状态:正常可领号
                                    var seatList = list[i].SeatModelList;
                                    var waitNum = 0;
                                    for (var j = 0; j < seatList.length; j++) {
                                        waitNum += seatList[j].WaitNum;
                                    }
                                    str = '<div class="que_item font14" id="line" data-href="' + $SiteDomain + $mid + '/food/RankNumber?sid=' + id + '">' +
                                        '<span class="q_tit"><i class="Sicon-time"></i>排号</span>' +
                                        '<span class="q_num"><em>' + waitNum + '桌</em>正在排队</span>' +
                                        '<button class="takeque font14 fr" id="lineUp">领号</button></div>';
                                    break;
                                case 1://排号状态:线下取号
                                    str = '<div class="que_item font14">' +
                                        '<span class="q_tit"><i class="Sicon-time"></i>需要现场取号~</span></div>';
                                    break;
                                case 2://排号状态:不用排队
                                    str = '<div class="que_item font14">' +
                                        '<span class="q_tit"><i class="Sicon-time"></i>当前不需要排队~</span></div>';
                                    break;
                                case 3://排号状态:商户休息中
                                    str = '<div class="que_item font14">' +
                                        '<span class="q_tit"><i class="Sicon-time"></i>休息中~</span></div>';
                                    break;
                                case 4://排号状态:暂停取号
                                    str = '<div class="que_item font14">' +
                                        '<span class="q_tit"><i class="Sicon-time"></i>暂停取号~</span></div>';
                                    break;
                            }
                            var sidID = '#fd' + id;
                            var proID = '#proList' + list[i].ShopID;
                            $(proID).after('<span class="shopicon2">排</span>');
                            $(sidID).after(str);
                        }
                    }
                }
            },
            errorCallback: function () { },
            showLoadingFun: function () { },
        })

    }, 200)
}

//搜索下拉
$(".hispanel .ipt_sear").keyup(function () {
    if (event.keyCode == 13) {
        searchJS();
        //app.gotoPage($SiteDomain + $mid + "/food/list?key=" + encodeURI($("#txtKeyword1").val()));
        //alert("捕捉住回车提交事件!");
    }
    suggestJS();
    //var v = $(this).val().trim();
    //if (v != "") {
    //    $(".sear_recording").show();
    //    $(".sear_recorded").hide();
    //}
    //else {
    //    $(".sear_recording").hide();
    //    $(".sear_recorded").show();
    //}

    //pageIndex = 1;
    //var postData = {
    //    MallID: $mid,
    //    Key: v,
    //    pageIndex: pageIndex,
    //    pageSize: pageSize
    //};
    //invokeAPI($SiteDomain_API + "Restaurant/GetListSearch", postData, {
    //    successCallback: function (res) {
    //        console.log(res);
    //        var str = '';
    //        if (res != null && res.d != null && res.d.length > 0) {
    //            for (var i = 0; i < res.d.length; i++) {
    //                var address = (!util.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!util.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') + ' ' + (!util.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '');
    //                var id = res.d[i].ID;
    //                var name = res.d[i].Name;
    //                var subCategory = res.d[i].SubCommercialTypeName;
    //                str += '<li data-url="' + $SiteDomain + $mid + '/shop/detail?id=' + id + '" data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="' + address + '"><span class="shopname">' + name + '</span><em class="type">' + subCategory + '</em><span class="addr fr">' + address + '</span></li>';
    //            }
    //        }
    //        else {
    //            str += "<div class=\"nodata\">暂无数据</div>";
    //        }

    //        $('#thelistSearch').html(str);
    //    }
    //});
})

//goto Map 按钮
$(document).tapDelegate('#gotoMap', function () {
    gotoMapJS();
});

//当用户搜索到某个商户，并且点击时，将本商户保存至本地
$('#thelistSearch').bind('click', function (e) {
    var $tar = $(e.target), $li = $tar.closest('li');

    if ($li.length) {
        setLocalShopSearch($li.data('id'), $li.data('name'), $li.data('subcategory'), $li.data('address'));
        //跳转至详情页
        app.gotoPage($li.data("url"));
    }
})

//$('#thelist').bind('click', function (e) {
//    var $tar = $(e.target), $line = $tar.closest('#line');
//    if ($line.length) {
//        app.gotoPage();
//    }
//})

//将搜索记录保存在本地
var setLocalShopSearch = function (id, name, subCategory, address) {
    var listOld = util.getLocalData('foodSearch' + $mid);

    var listNew = '{ "id": ' + id + ', "name": "' + name + '", "subCategory": "' + subCategory + '", "address": "' + address + '"}';
    var list = [];
    list.push(JSON.parse(listNew)); //list.push(listNew);//$.parseJSON(listNew);//
    //判断本地是否有保存记录，如果有记录，push到lish的后面，保证最新搜索记录在最上面
    if (!util.isNullOrEmpty(listOld)) {
        var arrOld = JSON.parse("[" + listOld + "]");
        if (arrOld.length > 0) {
            for (var i in arrOld) {
                if (arrOld[i].id == id) {
                    return false;
                }
                list.push(arrOld[i]);
                if (i >= 9) {//本地只保存10条记录
                    return false;
                }
            }
        }
    }
    var strList = JSON.stringify(list);
    strList = strList.substr(1).substr(0, strList.length - 2)
    util.setLocalData("foodSearch" + $mid, strList);
}

//清除搜索历史
$('#removeLocalShop').tapDelegate(function () {
    lib.mcDialog('确认清除全部历史搜索记录？', '确认', function () {
        util.removeLocalData('foodSearch' + $mid);
        searchHistoryList();
    }, '取消');
})

//APP用 ios隐藏键盘
$('.sear_list.sear_recorded').on('touchstart', function () {
    appNative.onHiddenKeyBoard();
});
$('.sear_list.sear_recording').on('touchstart', function () {
    appNative.onHiddenKeyBoard();
});
//$('#removeLocalShop').click(function () {
//})

/*历史记录*/
$(".shopwrap .ipt_sear").focus(function () {
    $(".shopwrap").hide();
    $(".hispanel").show();
    searchHistoryList();
    if ($("#txtKeyword").val() != "") {
        $("#txtKeyword1").val($("#txtKeyword").val());
        //$("#txtKeyword1").trigger("keyup");
        $(".hispanel .ipt_sear").trigger("keyup")
    }
})

$('.hispanel .icon-back_previous_v2').tapDelegate(function () {
    $(".shopwrap").show();
    $(".hispanel").hide();
})

//$(".hispanel .icon-back_previous_v2").click(function () { 
//})

//历史记录列表
function searchHistoryList() {
    var list = '';
    var ss = "[" + util.getLocalData('foodSearch' + $mid) + "]";
    list = JSON.parse(ss);
    var str = '';
    if (list != null && list.length > 0) {
        for (var i in list) {
            str += '<li data-href="' + $SiteDomain + $mid + '/shop/detail?id=' + list[i].id + '"><span class="shopname">' + list[i].name + '</span><em class="type">' + list[i].subCategory + '</em><span class="addr fr">' + list[i].address + '</span></li>';
        }
        $('.sear_recorded h4').text('历史搜索记录');
        $('#removeLocalShop').show();
    }
    else {
        str = '';
        $('.sear_recorded h4').text('无历史搜索记录');
        $('#removeLocalShop').hide();
    }
    $('#thelistSearchHistory').html(str);
}

/****************搜索的数据展示（菜系、排序）********************/
//菜系数据展示
$('#spanSelector0').tapDelegate(function () {
    //spList.showSection($(this).parent(), 0);//下面已统一处理弹出
    if (firColData == '') {
        spList.cuisinesList();
    } else {
        getCuisinesData();
    }
})

//排序
$('#spanSelector1').tapDelegate(function () {
    //spList.showSection($(this).parent(), 1);//下面已统一处理弹出
    if (sortData == '') {
        spList.sort();
    } else {
        getSortData();
    }
})

//（菜系、排序）数据展示
var spList = {
    cuisinesList: function () {//菜系
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "Restaurant/GetCuisineList", postData, {
            successCallback: function (res) {
                if (res == null || res.d == null) {
                    return;
                }
                var str = '';
                if (res != null && res.d != null && res.d.length > 0) {
                    str += '<li class="' + (subCategoryID == 0 ? 'cur' : '') + '" data-key="0" data-name="全部">全部</li>';
                    for (var i = 0; i < res.d.length; i++) {
                        var id = res.d[i].SubCommercialTypeID;
                        var name = res.d[i].Name;
                        str += '<li class="' + (id == subCategoryID ? 'cur' : '') + '" data-key="' + id + '" data-name="' + name + '">' + name + '</li>';
                    }
                }
                else {
                    str += "<div class=\"nodata\">暂无数据</div>";
                }
                firColData = str;
                $('#thelistCuisine').html(str);
                initIscroll(0);
            }
        });
    },
    sort: function () {//排序
        var strSort = '';
        $.each(shopSort, function (key, value) {
            strSort += '<li class="' + (key == orderField ? 'cur' : '') + '" data-key="' + key + '">' + value + '</li>';
        })
        sortData = strSort;
        $('.showbox_1').show();
        $('#thelistSort').html(strSort);
        initIscroll(1);

    }
}

//隐藏当前阴影
$('.searbox_mask').tapDelegate(function () {
    $(this).hide();
    $(".nav-sear .section").removeClass('cur');
    $('.show-box').hide();
});

/********************* 操作（菜系）***********************/
//菜系
$('#showbox_0').bind('click', function (e) {
    $("#showbox_0 div li").removeClass("cur");
    var $tar = $(e.target), $item = $tar.closest('li');
    var idx = $item.index();
    $('#spanSelector0').data('idx', idx);
    if ($item.length) {
        $item.addClass("cur");
        $('#spCuisine').html($item.data('name'))
        setTimeout(function () {
            $("#showbox_0").hide();
            $(".searbox_mask").hide();
        }, 200);

        /***查数据***/
        subCategoryID = $item.data('key');
        if (subCategoryID != 0) {
            $('.section').eq(0).addClass('curr');
        } else {
            $('.section').eq(0).removeClass('curr');
        }
        $(".nav-sear .section").removeClass("cur");
        over = false;
        pageIndex = 1;
        getData(false);
    }
})


/********************* 新样式 ***********************/
$(".nav-sear .section").tapDelegate(function (e) {
    $(".nav-sear .section").removeClass("cur");
    var idx = $(this).index();
    $('.show-box').hide();
    $('.searbox_mask').show();
    $(this).addClass('cur')
    $("#showbox_" + idx).show();
});

//初始化iscroll
function initIscroll(idx) {
    if (idx == 0) {
        if ($("#list-news-inner").length > 0) {
            if ($("#list-news-inner").children().length > 0) {//无children时iScroll会出错
                new IScroll("#list-news-inner", { mouseWheel: true, scrollbars: true, click: iScrollClick() });//左侧菜单滚动条
            }
            scrobar0 = new IScroll("#showsec0", { mouseWheel: true, scrollbars: true, click: iScrollClick() });//右侧菜单滚动条
        } else {
            if (scrobar2 != null) {
                scrobar2.destroy();
            }
            scrobar2 = new IScroll("#showbox_0", { mouseWheel: true, scrollbars: true, click: iScrollClick() });//一级滚动条
        }
    } else {
        if (scrobar1 != null) {
            scrobar1.destroy();
        }
        scrobar1 = new IScroll('#showbox_' + idx, { mouseWheel: true, scrollbars: true, click: iScrollClick() });
    }
}

function iScrollClick() {
    return false
    // if (/iPhone|iPad|iPod|Macintosh/i.test(navigator.userAgent)) return false;
    // if (/Chrome/i.test(navigator.userAgent)) return (/Android/i.test(navigator.userAgent));
    // if (/Silk/i.test(navigator.userAgent)) return false;
    // if (/Android/i.test(navigator.userAgent)) {
    //     var s = navigator.userAgent.substr(navigator.userAgent.indexOf('Android') + 8, 3);
    //     return parseFloat(s[0] + s[3]) < 44 ? false : true
    // }
}
$('.searbox_mask').tapDelegate(function () {
    $(this).hide();
    $(".nav-sear .section").removeClass('cur');
    $('.show-box').hide();
});

/*菜系*/
function initCuisineClick() {
    $("#showbox_0 .iscla-one li").click(function () {
        var _this = $(this);
        var height = $("#showbox_0 .iscla-one").css("height");
        var idx = $(this).index();
        $("#showbox_0 .submenu").hide();
        $("#showbox_0 .submenu").eq(idx).show();
        $("#showbox_0 li").removeClass("cur");
        $(this).addClass("cur");

        if ($(this).data('iscroll') == undefined) {
            if (idx == 0) { return }
            var myscroll1 = new iScroll('showsec' + idx, { mouseWheel: true, scrollbars: true, click: iScrollClick() });
            _this.data('iscroll', 1);
        }
    });
    $("#showbox_0 .submenu li").click(function () {
        $('#showbox_0 .submenu li').removeClass("cur");
        $(this).addClass("cur");
        setTimeout(function () {
            $("#showbox_0").hide();
            $(".searbox_mask").hide();
        }, 200);
        //$(".nav-sear .section").removeClass("cur");

        /***查数据***/
        $('#spFloor').html($(this).data('name'))
        floorID = $(this).data('key');
        blockID = $(this).data('blockid');
        $('.section').eq(0).removeClass('curr');
        if (floorID !== "" || blockID !== "") {
            //$(this).addClass("cur");
            $('.section').eq(0).addClass('curr');
        }
        $(".nav-sear .section").removeClass("cur");
        over = false;
        pageIndex = 1;
        getData(false);
    });
}
/********************获取数据********************/
//获取菜系数据
function getCuisinesData() {
    var idx = $('#spanSelector0').data('idx');
    $('#showbox_0').show();
    $('#showbox_0 .searsub-list').html(firColData);
    if (idx != undefined) {
        $('#showbox_0 .searsub-list li').removeClass("cur");
        $('#showbox_0 .searsub-list li').eq(idx).addClass("cur");
    }
    initIscroll(0);
}

//获取排序数据
function getSortData() {
    var idx = $('#spanSelector1').data('idx');
    $('#showbox_1').show();
    $('#thelistSort').html(sortData);
    if (idx != undefined) {
        $(".searsub-list li").removeClass("cur");
        $("#showbox_1 .searsub-list li").eq(idx).addClass("cur");
    }
    initIscroll(1);
}

/*******************点击事件********************/
$("#showbox_1").on('click', '.searsub-list li', function () {
    $('#spanSelector1').data('idx', $(this).index());
    $(".searsub-list li").removeClass("cur");
    $(this).addClass("cur");
    setTimeout(function () {
        $("#showbox_1").hide();
        $(".searbox_mask").hide();
    }, 200);
    $(".nav-sear .section").removeClass("cur");

    /***查数据***/
    $('#spSort').html($(this).html());
    orderField = $(this).data('key');
    if (orderField != 1) {
        $('.section').eq(1).addClass('curr');
    } else {
        $('.section').eq(1).removeClass('curr');
    }
    over = false;
    pageIndex = 1;
    getData(false);
});

document.querySelector('.sear_showbox') && document.querySelector('.sear_showbox').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
document.querySelector('.hd_nav') && document.querySelector('.hd_nav').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
//禁止阴影滚动
document.querySelector('.searbox_mask') && document.querySelector('.searbox_mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
