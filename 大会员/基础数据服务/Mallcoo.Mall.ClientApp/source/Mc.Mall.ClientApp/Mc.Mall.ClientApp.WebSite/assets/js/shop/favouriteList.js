;
// 初次加载
var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态
getData(false);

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
    if (over) {
        return false;
    }
    // 加载中
    loading = true;
    var postData = {
        MallID: $mid,
        pageIndex: pageIndex,
        pageSize: pageSize
    };
    invokeAPI($SiteDomain_API + "shop/GetFavouriteList", postData, {
        successCallback: function (res) {
            var str = '';
            var hasMap = res.d.HasMap;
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
                    var corner = (!util.isNullOrEmpty(result[i].Corner) ? ('<em class="tag1" style="background-color:' + result[i].ConerColor + '">' + result[i].Corner + '</em>') : '');//角标
                    var subCate = !util.isNullOrEmpty(result[i].SubCommercialTypeName) ? result[i].SubCommercialTypeName : '';
                    var address = (!util.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName + '/' : '') + (!util.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName + ' ' : '') + ' ' + (!util.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo + '/' : '');
                    var iconAddress = '';//'class="Sicon-Address"';
                    var mapURL = "javascript:void();";
                    //以/结尾时，则去掉/
                    if (hasMap) {
                        iconAddress = 'Sicon-Address';
                        var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
                        mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
                    }
                    //address = address.trimRight();
                    //if (address.length > 0) {
                    //    if (address[address.length - 1] == "/") {
                    //        address = address.substring(0, address.length - 1);
                    //    }
                    //    var floorID = result[i].FloorID == null ? 0 : result[i].FloorID;
                    //    mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + result[i].ID;
                    //}
                    //else {
                    //    iconAddress = '';
                    //}
                    //虚拟商户无地址
                    if (result[i].ShopMode == 2) {
                        iconAddress = '';
                    }

                    var dataHref = $SiteDomain + $mid + '/shop/detail?id=' + result[i].ID;
                    //if (result[i].ShopType == 3) {//电影
                    //    dataHref = $SiteDomain + $mid + '/shop/detail?id=' + result[i].ID + '&_st_type=shop&_st_rid=' + result[i].ID;
                    //    //dataHref = $SiteDomain_Movie_WebSite + $mid + '/movie/MovieShopDetail?shopID=' + result[i].ID;
                    //}
                    str += '<li data-href="' + dataHref + '"><div class="s_item dis_box"><div class="pic"><img src="'
                        + util.formatImgUrl(result[i].Logo, 160, 160) + '" />'
                        + corner + '</div><div class="caption box_flex">' +
                        '<div class="tit">' +
                        '<span class="shopname font16" data-href="' + $SiteDomain + $mid + '/shop/detail?id=' + result[i].ID + '">' + result[i].Name + '</span><div class="sicons">'
                        + promotion + '</div></div><div class="infor"><span>' + subCate + '</span>' +
                        '<span>' + address + '</span></div>' +
                        '<div class="state"><span><i class="Sicon-assist"></i>' + result[i].PraiseSum + '</span></div>' +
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
        },
        showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
        hideLoadingFun: function () { $('#loadmsg').html(''); }
    })

}
//数据展示 end