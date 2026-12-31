;
// 初次加载
var pageIndex = 1, pageSize = 15;
var over = false; //所有数据
var loading = false; //加载状态

app.onReady(function () {
    applyRecord.list(false);
    //跳转到拍照申请记录
    $(document).tapDelegate(".photorecords .item", function () {
        var url = domain + $mid + "/ApplyRecordDetals?id=" + $(this).attr("sid");
        app.gotoPage(url);
    });

});

// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        applyRecord.list(true);
    }
}
window.addEventListener('scroll', loadonnew, false);

var applyRecord = {
    // 填充数据 isAppend：是否是继续加载
    list: function (isAppend) {
        if (over) {
            return false;
        }
        // 加载中
        loading = true;
        var requestData = { MallID: $mid, PageIndex: pageIndex, PageSize: pageSize };
        invokeAPI($SiteDomain_API + "user/GetPosTicketBonusListAll", requestData, {
            successCallback: function (res) {
                //console.log(res)
                var result = res.d;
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
                if (res.m == 1) {
                    var str = '';
                    var list = result;
                    if (list.length > 0) {
                        for (var i = 0; i < list.length; i++) {
                            // str += '<div class="item"><h3 class="font14">' + list[i].BonusType + '</h3><p>' + util.dateFormat(list[i].BonusTime, 'yyyy.MM.dd HH:mm:ss') + '</p><span class="score"><em class="font18 f-brown">' + list[i].Bonus + '</em>积分</span></div>';
                            //var template = $("#ApplyRecordTemplate").html();
                            //str = new EJS({ text: template }).render({ data: list });
                            str += '<div class="item dis_box" sid="' + list[i].ID + '"><img src="' + util.formatImgUrl($DynamicImgFolder + "/" + list[i].PosTicketPhoto, 50, 50) + '" /><div class="con taR box_flex">';
                            if (list[i].Status == 0 || list[i].Status == -2 || list[i].Status == 2) {
                                str += '<p class="font14 f-bluetip marb10">审核中</p>';
                            }
                            else if (list[i].Status == 1) {
                                if (list[i].IsOnlyMark) {
                                    str += '<p class="font14 f-greentip marb10">消费' + list[i].Amount + '元 审核通过</p>';
                                }
                                else {
                                    str += '<p class="font14 f-greentip marb10">消费' + list[i].Amount + '元 获得' + list[i].Bonus + '积分</p>';
                                }
                            }
                            else if (list[i].Status == -1) {
                                str += '<p class="font14 f-redtip marb10" name="BonusReject" data-Reason="' + list[i].Reason + '">审核未通过(点击查看)</p>';
                            }
                            str += '<p class="f_color666">' + util.dateFormat(list[i].CreateTime, "yyyy-MM-dd HH:mm:ss") + '</p></div></div>';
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

                    //$("p[name='BonusReject']").unbind().bind("click", function () {
                    //    var reason = $(this).attr("data-Reason");
                    //    ui_ctrl.mcDialog("<span style='color:black;'>" + reason + "</span>", '确定');
                    //});
                }
            },
            showLoadingFun: function () {
                $('#loadmsg').html('<span>正在加载中...</span>');
            },
            hideLoadingFun: function () {
                $('#loadmsg').html('');
            }
        });
    }
}


function getUrlParam(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)"); //构造一个含有目标参数的正则表达式对象
    var r = window.location.search.substr(1).match(reg);  //匹配目标参数
    if (r != null) return unescape(r[2]); return null; //返回参数值
}
