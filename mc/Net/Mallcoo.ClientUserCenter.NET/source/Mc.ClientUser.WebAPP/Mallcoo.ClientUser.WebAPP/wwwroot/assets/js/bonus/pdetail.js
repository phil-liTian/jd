;
var _sid = util.getQueryString('id');
var weixin_timeout;
var detail = {
    getPdetail: function () {
        var url = $SiteDomain_API + "Bonus/GetPreUserBonus";
        var postData = {
            MallID: $mid,
            ID: _sid
        };
        invokeAPI(url, postData, {
            successCallback: function (res) {
                var $body = $('body');
                document.title = res.d.BonusAction == 1 ? "消费详情" : "积分详情";
                if (weixin_timeout == undefined) {
                    var $iframe = $("<iframe style='display:none;' src='//res-t.mallcoo.net/img/noimage1.png'></iframe>");
                    $iframe.on('load', function () {
                        weixin_timeout = setTimeout(function () {
                            $iframe.off('load').remove();
                            clearTimeout(weixin_timeout);
                        }, 0);
                    }).appendTo($body);
                }
                $("#lday").html(res.d.LimitDays);
                if (res.d.BonusAction == 1) {
                    $("#maintitle").html("消费详情");
                    $("#subtitle").html("消费信息");
                    $("#label_1").html("消费金额");
                    $("#div_1").html("￥" + res.d.Amount);
                    $("#label_2").html("消费商户");
                    $("#div_2").html(res.d.ShopName);
                    $("#label_3").html("消费时间");
                    $("#div_3").html(util.dateFormat(res.d.ConsumeTime,"yyyy-MM-dd HH:mm:ss"));
                }
                else {
                    $("#maintitle").html("积分详情");
                    $("#subtitle").html("积分信息");
                    $("#label_1").html("积分类型");
                    $("#div_1").html(res.d.ActionName);
                    $("#label_2").html("积分产生时间");
                    $("#div_2").html(res.d.BonusTime);
                    $("#label_3").html("积分值");
                    $("#div_3").html(res.d.Bonus);
                }
                if (res.d.IsOpenMallCard) {
                    $("#tips").hide();
                    $("#opresult").show();
                    $("#cardtips").html("您已成功开卡，");
                    if (res.d.ProcessStatus == 2) {
                        $("#failtips").html("积分已成功发放至您账号");
                    } else {
                        $("#failtips").html("积分发放失败，失败原因：" + res.d.Remark);
                    }
                    $("#btnNext").text("查看积分记录");
                } else {
                    $("#tips").show();
                    $("#opresult").hide();
                    $("#btnNext").text("开通会员卡");
                }
                
            },
            errorCallback: function (res) {
                //console.log(res);
            }
        });
    }
}

//开通会员卡 或  查看积分
$(document).tapDelegate('#btnNext', function () {
    if ($("#btnNext").text() == "开通会员卡") {
        app.gotoPage(obcUrl);
    } else {
        app.gotoPage(pointListUrl);
    }
   
})

