;
// 初次加载
var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
var categoryID = util.getQueryString("cid") || 0;//商户的一级业态
var orderField = 1;//排序
var blockID = util.getQueryString("bid") || null;//街区
var floorID = null;//楼层
var firColData = '';  //两列显示左侧数据(或一列显示数据)
var secColData = '';//两列显示右侧数据
var cateData = '';   //分类数据
var sortData = '';   //排序数据
var scrobar0 = null;
var scrobar1 = null;//滚动条全局变量  
var mapBtnName = '', mapBtnJS = '';//app用
$("#txtKeyword").val(decodeURI(util.getQueryString("key") || ""));
var mapUrl = $SiteDomain_Map_WebSite + $mid;
var shopListDisplayType = 1;//列表展示样式 1|通用列表  2|品牌墙

app.onReady(function () {
    showLogoWall();
    getRecommend();
    if (categoryID == 0) {
        getData(false);
    }
    else {//指定分类
        //加载分类数据
        spList.cateList(function () {
            //触发指定分类的点击事件
            if ($("#showbox_1 a[data-key='" + categoryID + "']").length == 1) {
                var ele = $("#showbox_1 a[data-key='" + categoryID + "']");
                fnShowBox(ele)
            }
        });
    }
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
    if (shopListDisplayType == 1) {
        normalList(isAppend);
        $("#thelist").show();
        $("#brandWallList").hide();
    } else if (shopListDisplayType == 2) {
        brandWallList(isAppend);
        $("#thelist").hide();
        $("#brandWallList").show();
    }
}

function normalList(isAppend) {
    var key = $("#txtKeyword").val();
    if (over) {
        return false;
    }
    // 加载中
    loading = true;
    var postData = {
        MallID: $mid,
        BlockID: blockID,//街区
        FloorID: floorID,//楼层
        CategoryID: categoryID,//一级分类
        Key: decodeURI(key),
        OrderField: orderField,//排序
        pageIndex: pageIndex,
        pageSize: pageSize
    };
    invokeAPI($SiteDomain_API + "shop/GetList", postData, {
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
            var result = res.d.ShopList;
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
                for (var i = 0; i < result.length; i++) {
                    var promotion = result[i].HasGroupon ? '<span class="shopicon1">团</span>' : '';
                    promotion += result[i].HasPromotion ? '<span class="shopicon3">惠</span>' : '';
                    promotion += result[i].HasActivity ? '<span class="shopicon6">活</span>' : '';
                    var corner = (!util.isNullOrEmpty(result[i].Corner) ? ('<em class="tag1" style="background-color:' + result[i].ConerColor + ' !important">' + result[i].Corner + '</em>') : '');//角标
                    var subCate = !util.isNullOrEmpty(result[i].SubCommercialTypeName) ? result[i].SubCommercialTypeName : '';
                    var address = result[i].AddressExt;
                    //var address = (!util.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName + '/' : '') + (!util.isNullOrEmpty(result[i].FloorNameExt) ? result[i].FloorNameExt + ' ' : '') + ' ' + (!util.isNullOrEmpty(result[i].DoorNoExt) ? result[i].DoorNoExt + '/' : '');
                    var iconAddress = '';//'class="Sicon-Address"';
                    var mapURL = "javascript:void();";
                    //以/结尾时，则去掉/
                    //address = address.trimRight();
                    if (hasMap) {
                        iconAddress = 'smc smclocation';
                        var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
                        mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
                    }
                    //if (address!=null && address.length > 0) {
                    //    //if (address[address.length - 1] == "/") {
                    //    //    address = address.substring(0, address.length - 1);
                    //    //}
                    //    //var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
                    //    //mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
                    //}
                    //else {
                    //    address = "";
                    //    iconAddress = '';
                    //}
                    //虚拟商户无地址
                    if (result[i].ShopMode == 2) {
                        iconAddress = '';
                    }
                    var dataHref = $SiteDomain + $mid + '/shop/detail?id=' + result[i].ID;
                    //if (result[i].ShopType == 3) {//电影
                    //    dataHref = $SiteDomain + $mid + '/shop/detail?id=' + result[i].ID + '&_st_type=movie&_st_rid=' + result[i].ID;
                    //    //dataHref = $SiteDomain_Movie_WebSite + $mid + '/movie/MovieShopDetail?shopID=' + result[i].ID;
                    //}

                    //卡优惠信息
                    var promotionInfo = "";
                    if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                        var pArray = result[i].PromotionInfo.split('<br />');
                        promotionInfo = '<div class="coupon"><span class="coupon_style">卡优惠</span>' + pArray[0] + '</div>';
                    }

                    str += '<li data-href="' + dataHref + '">' +
                        '<div class="s_item dis_box"><div class="pic">' +
                        '<img src="' + util.formatImgUrl(result[i].Logo, 160, 160) + '" />' + corner + (result[i].OpStatus != "营业中" ? '<cite class="mark"><span>' + result[i].OpStatus + '</span></cite>' : "") + '</div>' +
                        '<div class="caption box_flex">' +
                        '<div class="tit"><span class="shopname font16">' + result[i].Name + '</span><div class="sicons">' + promotion + '</div></div>' +
                        '<div class="infor"><span>' + subCate + '</span><span class="address">' + address + '</span></div>' +
                        //去掉商户列表点赞数显示
                        //'<div class="state"><span><i class="Sicon-assist"></i>' + result[i].PraiseSum + '</span></div>' +
                        //卡优惠说明
                        promotionInfo +
                        '<i data-href="' + mapURL + '" class="' + iconAddress + '"></i></div></div></li>';
                }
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

function brandWallList(isAppend) {
    var key = $("#txtKeyword").val();
    if (over) {
        return false;
    }
    // 加载中
    loading = true;
    var postData = {
        MallID: $mid,
        BlockID: blockID,//街区
        FloorID: floorID,//楼层
        CategoryID: categoryID,//一级分类
        Key: decodeURI(key),
        OrderField: orderField,//排序
        pageIndex: pageIndex,
        pageSize: 40
    };
    invokeAPI($SiteDomain_API + "shop/GetList", postData, {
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
            var result = res.d.ShopList;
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
                for (item of result) {
                    var dataHref = $SiteDomain + $mid + '/shop/detail?id=' + item.ID;
                    str += "<div class='item' data-href=" + dataHref + "><img src=" + "'" + util.formatImgUrl(item.Logo, 160, 160) + "'" + "/>"
                        + "<div class='bname'>" + (item.Name == null ? "" : item.Name) + "</div> </div>";
                }
            }
            else {
                str += "<div class=\"nodata\">暂无数据</div>";
                $('#loadmsg').text('');
            }
            if (isAppend) {
                $('#brandWallList').append(str);
            }
            else {
                $('#brandWallList').html(str);
            }
            // 加载结束
            loading = false;
            createSearchHeader();
        },
        showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
        hideLoadingFun: function () { $('#loadmsg').html(''); }
    })

}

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
            searchStr = decodeURI(searchStr);
        }
        else {
            searchStr = encodeURI($("#txtKeyword1").val())
        }
        app.redirectUrl($SiteDomain + $mid + "/shop/list?key=" + searchStr);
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
    invokeAPI($SiteDomain_API + "shop/GetListSearch", postData, {
        successCallback: function (res) {
            var str = '';
            $(".shopwrap").hide();
            $(".hispanel").show();
            if (res != null && res.d != null && res.d.length > 0) {
                for (var i = 0; i < res.d.length; i++) {
                    //var address = (!util.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!util.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') + ' ' + (!util.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '');
                    var addresExt = res.d[i].AddressExt;
                    var id = res.d[i].ID;
                    var name = res.d[i].Name;
                    var subCategory = res.d[i].SubCommercialTypeName;
                    str += '<li data-url="' + $SiteDomain + $mid + '/shop/detail?id=' + id + '" data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="' + addresExt + '"><span class="shopname">' + name + '</span><em class="type">' + subCategory + '</em><span class="addr fr">' + addresExt + '</span></li>';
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


// 确认键搜索
$(".hispanel .ipt_sear").keyup(function () {
    if (event.keyCode == 13) {
        searchJS();
    }
})
// 实时监听 suggestion
var origtxt = '';
$(".hispanel .ipt_sear").bind('input propertychange', function(){
    var v1 = $.trim($(this).val());
    if(v1!=='' && v1 != origtxt){
        suggestJS();
        origtxt = v1;
    }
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

//将搜索记录保存在本地
var setLocalShopSearch = function (id, name, subCategory, address) {
    var listOld = util.getLocalData('shopSearch' + $mid);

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
    util.setLocalData("shopSearch" + $mid, strList);
}

//清除搜索历史
$('#removeLocalShop').click(function () {
    lib.mcDialog('确认清除全部历史搜索记录？', '确认', function () {
        util.removeLocalData('shopSearch' + $mid);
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

/*历史记录*/
$(".shopwrap .ipt_sear").focus(function () {
    $(".shopwrap").hide();
    $(".hispanel").show();
    searchHistoryList();
    $("#txtKeyword1").focus();
    if ($("#txtKeyword").val() != "") {
        $("#txtKeyword1").val($("#txtKeyword").val());
        $(".hispanel .ipt_sear").trigger("keyup")
    }
})

$(".hispanel .icon-back_previous_v2").click(function () {
    $(".shopwrap").show();
    $(".hispanel").hide();
})

//历史记录列表
function searchHistoryList() {
    var list = '';
    var ss = "[" + util.getLocalData('shopSearch' + $mid) + "]";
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

/****************搜索的数据展示（楼层、业态、排序）********************/
//楼层数据展示
$('#spanSelector1').click(function () {
    //spList.showSection($(this).parent(), 0);//下面已统一处理弹出
    if (firColData == '') {
        spList.floorList();
    } else {
        getFloorData();
    }
})

//业态数据展示
$('#spanSelector2').click(function () {
    //spList.showSection($(this).parent(), 1);//下面已统一处理弹出
    if (cateData == '') {
        spList.cateList();
    } else {
        getCateData();
    }
})

//排序
$('#spanSelector3').click(function () {
    //spList.showSection($(this).parent(), 2);//下面已统一处理弹出
    if (sortData == '') {
        spList.sort();
    } else {
        getSortData();
    }
})

//（楼层、业态、排序）数据展示
var spList = {
    //showSection: function (_this, index) {//搜索菜单
    //    var idx = index;
    //    if (_this.hasClass('cur')) {
    //        _this.removeClass('cur');
    //        $("#showbox_" + idx).hide();
    //        $("body").css("position", "static");
    //        $('.searbox_mask').hide();
    //        return false;
    //    } else {
    //        $('.show-box').hide();
    //        $('.searbox_mask').show();
    //        _this.addClass('cur').siblings().removeClass('cur');
    //        $("#showbox_" + idx).show();
    //        $("body").css("position", "fixed");
    //    }
    //},
    floorList: function () {//商户街区、楼层数据
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "shop/GetBlockAndFloor", postData, {
            successCallback: function (res) {
                var str = '';
                if (res != null && res.d != null) {
                    var bList = res.d.BlockList;
                    var fList = res.d.FloorList;
                    var strB = '', strF = '';
                    strB = '<li data-key="" data-name="楼层" ' + (blockID == null ? 'class=cur' : '') + '>全部</li>';
                    if (bList != null && bList.length > 0) {
                        $('#seclist').empty();
                        //有街区，则使用街区中的楼层数据
                        //一个空的二级，对应街区“全面”选项
                        secColData = secColData + spList.setFloor(res.d.AllBFloorList, 0, true, "", "楼层");

                        for (var i = 0; i < bList.length; i++) {
                            strB += '<li data-key="' + bList[i].ID + '" data-name="' + bList[i].Name + '"' + (bList[i].ID == blockID ? 'class=cur' : '') + '>' + bList[i].Name + '</li>';
                            //设置楼层
                            secColData = secColData + spList.setFloor(bList[i].FloorList, i + 1, true, bList[i].ID, bList[i].Name);
                        }

                        strB = '<ul>' + strB + '</ul>';
                        firColData = strB;
                        $('#list-news-inner').html(strB);
                        $("#showbox_0 .submenu").eq(0).show();
                    }
                    else if (fList != null && fList.length > 0) {
                        //无街区，则使用商户的楼层数据
                        spList.setFloorOnly(fList, 0, true, "", "楼层");
                    }
                    else {//楼层街区都没有数据时
                        strB = '<ul>' + strB + '</ul>';
                        firColData = strB;
                        $('#list-news-inner').html(strB);
                        //$('#seclist').html('<div class="searnodata"><img src="' + $SiteDomain+'assets/images/sec-default.png' + '"><p></p></div>');
                        $("#showbox_0 .submenu").eq(0).show();
                    }

                    initIscroll(0);
                }
            }
        });
    },
    setFloor: function (fList, index, hasAll, blockID, blockName) {
        strF = hasAll == true ? '<li data-key="" data-name="' + blockName + '" data-blockid="' + blockID + '">全部</li>' : "";//楼层ID有可能被设为0，因此用空字符串来判断“全部”选项
        if (fList != null && fList.length > 0) {
            //无街区，则使用商户的楼层数据
            for (var j = 0; j < fList.length; j++) {
                strF += '<li data-key="' + fList[j].ID + '" data-name="' + fList[j].Name + '" data-blockid="' + blockID + '">' + fList[j].Name;
                if (!util.isNullOrEmpty(fList[j].Tag)) {
                    strF += '<span class="des">' + fList[j].Tag + '</span>';
                }
                strF += '</li>';
            }
        }
        strF = '<div class="submenu" id="showsec' + index + '"><ul>' + strF + '</ul></div>';
        $('#seclist').append(strF);
        return strF;
    },
    //只有楼层无街区的情况
    setFloorOnly: function (fList, index, hasAll, blockID, blockName) {
        strF = hasAll == true ? '<li data-key="" data-name="' + blockName + '" data-blockid="' + blockID + '">全部</li>' : "";//楼层ID有可能被设为0，因此用空字符串来判断“全部”选项
        if (fList != null && fList.length > 0) {
            //无街区，则使用商户的楼层数据
            for (var j = 0; j < fList.length; j++) {
                strF += '<li data-key="' + fList[j].ID + '" data-name="' + fList[j].Name + '" data-blockid="' + blockID + '">' + fList[j].Name;
                if (!util.isNullOrEmpty(fList[j].Tag)) {
                    strF += '<span class="des">' + fList[j].Tag + '</span>';
                }
                strF += '</li>';
            }
        }
        strF = '<ul class="searsub-list submenu">' + strF + '</ul>';
        firColData = strF;
        $('#showbox_0').removeClass("tw-box");
        $('#showbox_0').html(strF);
    },
    cateList: function (myFunc) {//商户业态数据
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "shop/GetListMallCategory", postData, {
            successCallback: function (res) {
                if (res == null || res.d == null) {
                    return;
                }
                else {
                    res.DefaultIcon = res.d.Icon;
                    res.d = res.d.List;
                }
                var str = ''; 
                var defCateUrl = "//i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png";
                if (util.isNullOrEmpty(res.DefaultIcon) == false) {
                    defCateUrl = util.formatImgUrl(res.DefaultIcon, 60, 60, 2,100,'_raw');//默认分类图片;
                }
                if (res != null && res.d != null && res.d.length > 0) {
                    str += '<a class="item ' + (categoryID == 0 ? "cur" : "") + '" data-key="0" data-name="分类"><i><img src="' + defCateUrl + '" class="cmsimg"></i><br /><span>全部</span></a>';
                    for (var i = 0; i < res.d.length; i++) {
                        var id = res.d[i].Code;
                        var name = res.d[i].Name;
                        str += '<a class="item ' + (id == categoryID ? "cur" : "") + '" data-key="' + id + '" data-name="' + name + '"><i><img src="' + util.formatImgUrl(res.d[i].Icon, 60, 60, 2, 100, '_raw') + '" class="cmsimg"></i><br /><span>' + res.d[i].Name + '</span></a>';
                    }
                }
                else {
                    str += "<div class=\"nodata\">暂无数据</div>";
                }
                cateData = str;
                $('#thelistCate').html(str);
                initIscroll(1);
                if (typeof (myFunc) == "function") {
                    myFunc();
                }
            }
        });
    },
    sort: function () {//排序
        invokeAPI($SiteDomain_API + 'MallConfig/GetByMallID', { MallID: $mid }, {
            successCallback: function (res) {
                var ssList = res.d.ShopCollateList;
                var strSort = '';
                for (i = 0; i < ssList.length; i++) {
                    strSort += '<li class="' + (ssList[i].ShopSort == orderField ? 'cur' : '') + '" data-key="' + ssList[i].ShopSort + '">' + ssList[i].Name + '</li>';
                }
                sortData = strSort;
                $('#showbox_2').show();
                $('#thelistSort').html(strSort);
                initIscroll(2);
            }
        })

    }
}

//隐藏当前阴影
$('.searbox_mask').click(function () {
    $(this).hide();
    $(".nav-sear .section").removeClass('cur');
    $('.show-box').hide();
});
$('.searbox_mask').bind('tap', function () {
    $(this).hide();
    $(".nav-sear .section").removeClass('cur');
    $('.show-box').hide();
});

/********************* 操作（楼层、业态、排序）***********************/
//获取楼层数据
function getFloorData() {
    var idx = $('#spanSelector1').data('idx');
    $('#showbox_0').show();
    if ($('#list-news-inner').length > 0) {
        var idx0 = $('#spanSelector1').data('idx0') == undefined ? 0 : $('#spanSelector1').data('idx0');
        $('#list-news-inner').html(firColData);
        $('#seclist').html(secColData);
        $("#showbox_0 li").removeClass("cur");
        $("#showbox_0 .iscla-one li").eq(idx0).addClass("cur");
        $('#seclist .submenu').eq(idx0).show();
        if (idx != undefined) {
            $('#seclist .submenu').eq(idx0).find("li").removeClass("cur");
            $('#seclist .submenu').eq(idx0).find("li").eq(idx).addClass("cur");
        }
        scrobar12 = new IScroll("#showsec"+idx0,{
            mouseWheel: !0,
            scrollbars: !0,
            click: iScrollClick()
        });
        scrobar12();
    } else {
        $('#showbox_0').html(firColData);
        if (idx != undefined) {
            $('#showbox_0 .submenu li').removeClass("cur");
            $('#showbox_0 .submenu li').eq(idx).addClass("cur");
        }
        scrobar13 = new IScroll("#showbox_0",{
            mouseWheel: !0,
            scrollbars: !0,
            click: iScrollClick()
        });
        scrobar13();
    }
    
}

//获取业态数据
function getCateData() {
    $('#showbox_1').show();
    var idx = $('#spanSelector2').data('idx');
    $('#thelistCate').html(cateData);
    if (idx != undefined) {
        $('#thelistCate a').removeClass('cur');
        $("#thelistCate a").eq(idx).addClass("cur");
    }
    initIscroll(1);
}

//推荐墙
function showLogoWall() {
    invokeAPI($SiteDomain_API + 'MallConfig/GetByMallID', { MallID: $mid }, {
        async: false,//同步，需要先取得商户展示模式 shopListDisplayType
        successCallback: function (res) {
            var logWall = res.d.ShopConfigExt;
            shopListDisplayType = logWall.ShopListDisplayType;
            if (logWall.IsBranWallEnable) {
                $(".hotbrand").show();
                if (logWall.BranWallPhoto != "") {
                    $(".hdpic").show();
                    $(".hdpic").attr("src", util.formatImgUrl(logWall.BranWallPhoto));
                } else {
                    $(".hdpic").hide();
                }
                if (logWall.RecommendShopList.length > 0) {
                    var html = "";
                    for (item of logWall.RecommendShopList) {
                        var dataHref = $SiteDomain + $mid + '/shop/detail?id=' + item.ID;
                        html += "<div class='item' data-href=" + dataHref + "><img src=" + "'" + util.formatImgUrl(item.Logo, 160, 160) + "'" + "/>"
                            + "<div class='bname'>" + item.Name + "</div> </div>";
                    }
                    $("#logWall").html(html);
                } else {
                    $("#logWall").hide();
                }
                
            }


        }
    })
}

//推荐位
function getRecommend() {
    var postData = {
        MallID: $mid,
        ModuleID: 1,    //1、 商户
        SubModuleID: 12 //11、商户列表
    };
    invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
        successCallback: function (res) {
            if (res.d != null) {
                $("#recommend").show();
                if (!!res.d.ResUrl) {
                    $("#recommend").attr("data-href", res.d.ResUrl);
                }
                $("#recommendImg").attr("src", util.formatImgUrl(res.d.Photo, 343, 90));
            }
        }
    });
}

//获取排序数据
function getSortData() {
    $('#showbox_2').show();
    var idx = $('#spanSelector3').data('idx');
    $('#thelistSort').html(sortData);
    if (idx != undefined) {
        $(".searsub-list li").removeClass("cur");
        $("#showbox_2 .searsub-list li").eq(idx).addClass("cur");
    }
    initIscroll(2);
}
/***********************点击事件*****************************/
/*楼层*/
//左右两级
$("#showbox_0").on('click', '.iscla-one li', function () {
    var idx = $(this).index();
    var height = $("#showbox_0 .iscla-one").css("height");
    $('#spanSelector1').data('idx0', idx);
    $("#showbox_0 .submenu").hide();
    $("#showbox_0 .submenu").eq(idx).show();
    $("#showbox_0 li").removeClass("cur");
    $(this).addClass("cur");
    scrobar0.destroy();
    scrobar0 = new IScroll('#showsec' + idx, { mouseWheel: true, scrollbars: true, click: iScrollClick() });
});

$("#showbox_0").on('click', '.submenu li', function () {
    $('#spanSelector1').data('idx', $(this).index());
    $('#showbox_0 .submenu li').removeClass("cur");
    $(this).addClass("cur");
    setTimeout(function () {
        $("#showbox_0").hide();
        $(".searbox_mask").hide();
    }, 200);

    /***查数据***/
    $('#spFloor').html($(this).data('name'));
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

//业态
$('#showbox_1').on('click', 'a', function () {
    $('#spanSelector2').data('idx', $(this).index());
    $('#thelistCate a').removeClass('cur')
    fnShowBox($(this))
})

function fnShowBox($obj) {
    $obj.addClass("cur");
    $('#spCate').html($obj.data('name'))
    setTimeout(function () {
        $("#showbox_1").hide();
        $(".searbox_mask").hide();
    }, 200);

    /***查数据***/
    categoryID = $obj.data('key');

    if (categoryID != 0) {
        $('.section').eq(1).addClass('curr');
    } else {
        $('.section').eq(1).removeClass('curr');
    }
    $(".nav-sear .section").removeClass("cur");
    over = false;
    pageIndex = 1;
    getData(false);
}

//排序
$("#showbox_2").on('click', '.searsub-list li', function () {
    $('#spanSelector3').data('idx', $(this).index());
    $(".searsub-list li").removeClass("cur");
    $(this).addClass("cur");
    setTimeout(function () {
        $("#showbox_2").hide();
        $(".searbox_mask").hide();
    }, 200);
    $(".nav-sear .section").removeClass("cur");

    /***查数据***/
    $('#spSort').html($(this).html());
    orderField = $(this).data('key');
    if (orderField != 1) {
        $('.section').eq(2).addClass('curr');
    } else {
        $('.section').eq(2).removeClass('curr');
    }
    over = false;
    pageIndex = 1;
    getData(false);
});

/********************* 新样式 ***********************/
//计算头部高度
function topheadHeight() {
    var topheadHeight = $(".topheadId").height();
     $(".searbox_mask,.sear_showbox").css("top", topheadHeight);
}
$(".nav-sear .section").click(function (e) {
    $(".nav-sear .section").removeClass("cur");
    var idx = $(this).index();
    $('.show-box').hide();
    $('.searbox_mask').show();
    $(this).addClass('cur')
    $("#showbox_" + idx).show();
    topheadHeight();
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
            new IScroll("#showbox_0", { mouseWheel: true, scrollbars: true, click: iScrollClick() });//一级滚动条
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

document.querySelector('.sear_showbox') && document.querySelector('.sear_showbox').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
document.querySelector('.sear_showbox .list') && document.querySelector('.sear_showbox .list').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
document.querySelector('.searsub-list') && document.querySelector('.searsub-list').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
document.querySelector('.hd_nav') && document.querySelector('.hd_nav').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
//禁止阴影滚动
document.querySelector('.searbox_mask') && document.querySelector('.searbox_mask').addEventListener('touchmove', function (e) { e.preventDefault(); }, false);
