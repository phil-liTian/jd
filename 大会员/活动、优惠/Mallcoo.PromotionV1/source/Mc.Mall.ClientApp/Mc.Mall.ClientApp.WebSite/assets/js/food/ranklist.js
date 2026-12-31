/// <reference path="http://res-t.mallcoo.net/mobile/js/app/1.0.0/app.js?v=1.1" /> 
;
window.$mcMoveIcon = { hasHome: true, hasRefresh: true, hasTop: true };

var pageIndex = 1, pageSize = 10;
var over = false; //所有数据
var loading = false; //加载状态

var rlist = {
    activeList: function (isAppend) {
        if (over) {
            return false;
        }
        isloading = true;
        var postData = {
            MallID: $mid,//商场ID
            pageIndex: pageIndex,
            pageSize: pageSize
        };
        invokeAPI($SiteDomain_API + "Restaurant/GetLineUpList", postData, {
            successCallback: function (res) {

                var Data = res.d;

                if (pageIndex != 1) {
                    // 最后一页
                    if (Data != null && Data.length < pageSize) {
                        over = true;
                        $('#loadmore').html('以上为全部');
                        if (Data.length == 0) {
                            return;
                        }
                    }
                    else {
                        $('#loadmore').html('<span>正在加载中...</span>');
                    }
                }

                pageIndex += 1;
                var str = '';

                if (Data != null && Data.length > 0) {
                    for (var i = 0; i < Data.length; i++) {
                        var title = '<h3 class="sec_tit font14">更新时间 ' + util.dateFormat(Data[i].UpdateTime, "yyyy-MM-dd HH:mm:ss") + '</h3>';
                        var foodname = '<div class="foodname font16" id="foodname" data-href="' + $SiteDomain + $mid + '/shop/detail?id=' + Data[i].ShopID + '">' + Data[i].ShopName + '</div>';
                        //var CurrentTicketD = util.isNullOrEmpty(Data[i].CurrentTicketDisplayNum) ? '--' : Data[i].CurrentTicketDisplayNum;
                        var CurrentTicket = '';
                        if (!util.isNullOrEmpty(Data[i].CurrentTicketDisplayNum)) {
                            CurrentTicket = '<span class="taR"><cite class="f_color666 marb10">当前叫号</cite><cite class="font16">' + Data[i].CurrentTicketDisplayNum + '</cite></span>'
                        }
                        var bar = '<span class="taL"><cite class="f_color666 marb10">' + Data[i].SitType + '</cite><cite class="font16">' + Data[i].TicketDisplay + '</cite></span><span class="taR"><cite class="f_color666 marb10">还需等待</cite><cite><em class="fc_default font16">' + Data[i].WaitCount + '</em>桌</cite></span>' + CurrentTicket;
                        var state = rlist.getStatus(Data[i].TicketStatus, Data[i]);

                        str += title + '<div class="queuewait">' + foodname + '<div class="bar" id="bar" data-href="' + $SiteDomain + $mid + '/food/rankdetail?sid=' + Data[i].ShopID + '&tid=' + Data[i].ShopTicketID + '">' + bar + '</div>' + '<div class="state que_item">' + state + '</div>' + '</div>';
                    }
                }
                else {
                    str += "<div class=\"nodata\">暂无数据</div>";
                    $('#loadmsg').text('');
                }
                if (isAppend) {
                    $('#queuepg').append(str);
                }
                else {
                    $('#queuepg').html(str);
                }
                // 加载结束
                loading = false;
            },
            errorCallback: function (err) {
                if (err.m == 1003) {
                    $('#queuepg').html('<div class="nodatas">' + err.e + '</div>');
                    return;
                }
                ui_ctrl.showTip(err.e);
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    getStatus: function (status, data) {//排号状态 (-1:用户已取消;0:过号未到达;1:已领号；2：用户已到达；3：处理中（适用于遥控餐厅等异步领号的设备）;4:叫号;5:失败)
        var html = '';
        switch (status) {
            case 1:
                html = '<span class="q-state2 font14">取号成功</span><button class="takeque font14 fr color_orange" id="takeque" data-sid="' + data.ShopID + '" data-tid="' + data.ShopTicketID + '">放弃</button>';
                break;
            case 4:
                html = '<span class="q-state2 font14">叫到我啦，请及时用餐</span>';
                break;
            case 0:
                html = '<span class="q-state1 font14">已过号</span><button class="takeque font14 fr color_orange" id="takeque" data-sid="' + data.ShopID + '" data-pnum="' + data.PeopleNum + '" data-mob="' + data.Mobile + '">重排</button>';
                break;
            case 3:
                html = '<span class="q-state3 font14">正在领号中...</span><button class="takeque font14 fr color_orange" id="takeque" data-sid="' + data.ShopID + '" data-tid="' + data.ShopTicketID + '">放弃</button>';
                break;
            case 2:
                html = '<span class="q-state2 font14">已到店</span>';
                break;
            default:
                break;
        }

        return html;
    }

};

//$('#queuepg').delegate("#foodname", "click", function () {
//    var herf = $(this).attr("data-href");
//    app.gotoPage(herf);
//});

//$('#queuepg').delegate("#bar", "click", function () {
//    var herf = $(this).attr("data-href");
//    app.gotoPage(herf);
//});

$('#queuepg').delegate("#takeque", "click", function () {
    var text = this.textContent;
    var shopid = $(this).attr("data-sid");
    if (text == '放弃') {
        var shopticketid = $(this).attr("data-tid");
        ui_ctrl.mcDialog('确定放弃排号？', '确定', function () {
            var postData = {
                MallID: _mid,
                ShopID: shopid,
                ShopTicketID: shopticketid
            };
            invokeAPI($SiteDomain_API + "Restaurant/CancelLineUp", postData, {
                successCallback: function (res) {
                    if (res != null && res.d != null && res.d) {
                        lib.showLoading('成功取消排号');
                        app.pageRefresh();
                    } else {//取消失败
                        lib.showTip(res.e);
                    }
                }
            });
        }, '取消');

    } else if (text == '重排') {
        var peoplenum = $(this).attr("data-pnum");
        var mobile = $(this).attr("data-mob");
        ui_ctrl.mcDialog('确定重新排号？', '确定', function () {
            var postData = {
                MallID: _mid,
                ShopID: shopid,
                PeopleNum: peoplenum,
                Mobile: mobile
            };
            invokeAPI($SiteDomain_API + "Restaurant/LineUp", postData, {
                successCallback: function (res) {
                    if (res != null && res.m == 1 && res.d.IsSuccess == true) {
                        lib.showLoading('重新排号成功');
                        var herf = $SiteDomain + $mid + '/food/rankdetail?sid=' + shopid + "&tid=" + res.d.ShopTicketID;
                        app.gotoPage(herf);
                    } else {//重新排号失败
                        lib.showTip(res.e);
                    }
                }
            });
        }, '取消');

    }
});

var loadNewList = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !isloading) {
        rlist.activeList(true);
    }
}
// 继续加载
window.addEventListener('scroll', loadNewList, false);