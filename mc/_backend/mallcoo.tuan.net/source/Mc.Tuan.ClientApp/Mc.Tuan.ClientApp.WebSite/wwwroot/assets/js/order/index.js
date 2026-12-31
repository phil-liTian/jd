var loading = false; //加载状态
var count = 5;//订单查询数量
var last = '';//最后一条记录Id 
var orderStatus = "";
var allLoad = false;//是否全部加载

var index = {
    init: function () {
        var _this = this;

        //选项卡点击事件
        $(".orderstate").click(function () {
            $(".orderstate").removeClass().addClass("orderstate");
            $(this).addClass("cur");

            orderStatus = $(this).attr("data-state");
            _this.get(true, false);
        });

        //第一个点击
        $(".orderstate").eq(0).click();
    },


    get: function (first, isAppend) {//first:是否初次加载,isAppend：是否是继续加载
        //first && !(last = "") && (allLoad = false);//如果是第一次访问，last置为空
        if (first) {
            last = "";
            allLoad = false;
            $('#grouponlist').html("");
        }

        if (allLoad) { return; }//如果已经加载完毕就不用在查询后台数据
        var postData = {
            MallId: $mid,
            Count: count,
            CutId: last,
            OrderStatus: orderStatus
        };
        loading = true;
        invokeAPI($SiteDomain_API + "Order/ListById2", postData, {
            successCallback: function (res) {
                var list = null;//订单List
                if (res != null && res.d != null)
                    list = res.d.Orders;
                var html = '';
                if (list == null) {
                    allLoad = true;
                    if (first) {
                        html += "<div class=\"nodata\">暂无数据</div>";
                        $('#loadmsg').text('');
                    } else {
                        $('#loadmsg').html('以上为全部');
                    }
                } else {
                    if (list.length == 0) {
                        allLoad = true;
                        if (first) {
                            html += "<div class=\"nodata\">暂无数据</div>";
                            $('#loadmsg').text('');
                        } else {
                            $('#loadmsg').html('以上为全部');
                        }
                    } else {
                        $('#loadmsg').html('<span>正在加载中...</span>');
                        html = index.handel(list, res.d.NewPay);
                        if (list.length < count)
                            $('#loadmsg').html('以上为全部');
                    }
                }
                if (isAppend) {
                    $('#grouponlist').append(html);
                }
                else {
                    $('#grouponlist').html(html);
                }
                // 加载结束
                loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        })
    },
    handel: function (data, newPay) {
        var html = '';
        var bindButton = false;
        for (var i in data) {
            last = data[i].Id;
            var imgSrc = '';//Logo
            if (!util.isNullOrEmpty(data[i].TuanSmallImage))
                imgSrc = util.formatImgUrl(data[i].TuanSmallImage, 80, 80);
            else
                imgSrc = util.formatImgUrl(data[i].TuanBigImage, 80, 80, 1);
            
            var title = data[i].TuanName;
            var price = '<span class="cost fc_default"><em>' + ShowMoney(data[i].TuanPrice) + '</em></span>';
            if (data[i].MarketPrice != null && data[i].MarketPrice>0) {
                price += "<del>" + ShowMoney(data[i].MarketPrice) + '</del>';
            }             
            var type = data[i].TuanType == 1 ? '普通团购' : data[i].TuanType == 3 ? '秒杀' : '多人拼团';
            var c_time = util.dateFormat(new Date(data[i].CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
            var timeCounter = util.dateFormat(new Date(data[i].CreateTimestamp * 1000), "yyyy-MM-dd HH:mm:ss");
            var statusText = '';
            var statusClass = '';
            var orderRedirect = '';
            var orderClass = '';
            var oldPayUri = $SiteDomain + $mid + '/Order/Payment?oid=' + data[i].Id;
            var newPayUri = GetNewPayUri(data[i].Id);
            var orderDetailUri = $SiteDomain + $mid + '/order/detail?oid=' + data[i].Id;
            switch (data[i].OrderStatus) {
                case 0://初始化
                case 10://待支付
                    statusText = '待支付';
                    statusClass = 'cor-blue';
                    if (newPay) {
                        if (data[i].PayOrderCreated)
                            orderRedirect = orderDetailUri;//   newPayUri;
                        else {
                            bindButton = true;
                            orderClass = 'createpayorderbtn';
                        }
                    } else {
                        orderRedirect = oldPayUri;
                    }
                    timeCounter = '倒计时：<em class="m"></em>分<em class="s"></em>秒';
                    countdown('#state_' + data[i].Id, +new Date(data[i].ExpireTimestamp * 1000), +new Date(data[i].ServiceTimestamp * 1000));
                    break;
                case 20://已取消
                case 30://已过期
                    statusText = '订单关闭';
                    statusClass = 'f_color999';
                    orderRedirect = orderDetailUri;
                    break;
                case 40://已支付
                case 50://等待发货
                case 60://已完成
                case 61://发货失败
                    statusText = '已支付';
                    statusClass = 'cor-green';
                    orderRedirect = orderDetailUri;
                    break;
            }
            html += ' <div class="group-sitem ' + orderClass + '" data-href="' + orderRedirect + '" data-oid="' + data[i].Id + '"><div class="inner dis_flex"><div class="pic"><img src="' + imgSrc + '" width="100%"/></div><div class="con box_flex"><div class="tit">' + title + '</div><div class="prices">' + price + '<span class="num fr">' + type + '</span></div></div></div><div id="state_' + data[i].Id + '" class="state" data-time="' + c_time + '"><span class="date font14">' + timeCounter + '</span><span class="fr font14 ' + statusClass + '">' + statusText + '</span></div></div>';
        }
        if (bindButton) {
            html += '<script type="text/javascript">index.bindPayButtonEvent();</script>';
        }
        return html;
    },
    bindPayButtonEvent: function () {
        $(document).tapUnDelegate('.createpayorderbtn');
        $(document).tapDelegate('.createpayorderbtn', function () {
            if (this.committing) return false;
            this.committing = true;
            var btn = $(this);
            btn.css("background-color", "#cccccc !important");
            var postData = {
                MallId: $mid,
                SSL: 'https:' == document.location.protocol,
                Id: btn.attr('orderid'),
            };
            invokeAPI($SiteDomain_API + "Order/CreatePayOrder", postData, {
                successCallback: function (res) {
                    if (res != null && res.m == 1) {
                        var href = GetNewPayUri(btn.attr('orderid'));//跳转支付页
                        app.gotoPage(href);
                    } else {
                        btn[0].committing = false;
                        btn.removeAttr("style");
                    }
                },
                errorCallback: function (res) {
                    btn[0].committing = false;
                    btn.removeAttr("style");
                }
            });
        });
    },
}

var countdown = function (obj, end, service) {//obj:dom对象 end:过期时间戳，service:系统时间戳
    var now = +new Date();
    //获取系统时间和本地时间的差额
    var timeSpan = service - now;
    var timer = setInterval(function () {
        //获取此刻服务器时间
        var nowServiceTime = new Date().getTime()+timeSpan;
        //获取过期时间与当前服务器时间的差值
        var spanMillisecond = end - nowServiceTime;
        //剩余秒数
        var spanSecond = spanMillisecond / 1000;
        if (spanSecond > 0) {
            var s = parseInt(spanSecond % 60);//秒
            var m = parseInt(spanSecond / 60);//分
            var mobj = obj + ' .m';
            $(mobj).html(m);
            var sobj = obj + ' .s';
            $(sobj).html(s);
        }
        else {
            clearInterval(timer);
            $(obj).html('<span class="date font14">' + $(obj).data('time') + '</span><span class="fr font14 f_color999">订单关闭</span>');
        }
    }, 1000);
}