var _id = util.getQueryString('id');//支付单编号
var seconds = 0;//订单超时间
var returnUrl = "";
var payOrder = {
    initOrder: function () {
        //查询支付单信息
        var postData = {
            OrderId: _id,
            DataSource: payOrder.getEnv(),
            MallId: $mid,
            SupportAliOpenPay: $IsFromApp && appNative.pay.supportaliopenpay != null && appNative.pay.supportaliopenpay(),
        };
        var needLogin = $("#needLogin").val();
        //var locationUrl = window.location.href;
        // alert("本页面地址："+locationUrl);
        //alert("请求数据"+JSON.stringify(postData));
        var url = needLogin == "1" ? config.OrderInfoUrl : config.OrderInfoWithOutLogin;
        invokeAPI(url, postData, {
            successCallback: function (res) {
                if (res.m !== 1) {
                    //todo 错误提示
                } else {
                    returnUrl = res.d.ReturnUrl;
                    var d = res.d;
                    d.StateString = payOrder.getPayStateStr(d.State, d.ExpireSeconds - 10);
                    payOrder.renderTemplate("#orderInfoTemplate", "#orderInfo", d);
                    payOrder.setTitle(res.d);
                    payOrder.setPayTime(res.d);
                    if (res.d.RefundList.length > 0) {
                        payOrder.renderTemplate('#refundTemplate', "#refundInfo", res.d.RefundList);
                    }
                    if ((res.d.State === payState.Watting || res.d.State === payState.Paying || res.d.State === payState.NoSecFail) && d.ExpireSeconds>10) {
                        payOrder.renderChannel(res.d);
                        $(document).delegate(".payment-content", "click", payOrder.selectPayChannel);
                        $(document).delegate("#payInvoke", "click", function () {
                            var channel = parseInt($(".Sicon-radio").attr('val'));
                            var useNewExecute = $(".Sicon-radio").data('usenewexecute');
                            var executeType = $(".Sicon-radio").data('executetype');
                            pay.invoke(_id, channel, useNewExecute, executeType, payOrder.getPayResultUrl(), $(this));
                        });

                    }
                    $(document).delegate(".consumer-list .list-content .content", "click", function () {
                        if ($(this).hasClass("open")) {
                            $(this).removeClass("open");
                            $(this).siblings().hide();
                        } else {
                            $(this).addClass("open");
                            $(this).siblings().show();
                        }
                    });
                }
            }
        });
    },
    /*
     *设置标题 
     * @param {} data 
     * @returns {} 
     */
    setTitle: function (data) {
        switch (data.State) {
            case payState.Watting:
            case payState.Paying:
            case payState.Closed:
                $("#proCateTitle").html("支付订单");
                break;
            case payState.Success:
                //IOS 修改微信title无效方案 
                var $body = $('body');
                document.title = '支付明细';
                var $iframe = $("<iframe style='display:none;' src='//res.mallcoo.net/img/noimage1.png'></iframe>");
                $iframe.on('load', function () {
                    setTimeout(function () {
                        $iframe.off('load').remove();
                    }, 0);
                }).appendTo($body);
                //$("#proCateTitle").html("支付明细");
                break;
            default:
                break;
        }
    },
    /**
     * 绑定模板
     * @param {} tmplId  模板ID
     * @param {} containerId  容器ID
     * @param {} dataSource  数据源
     * @returns {} 
     */
    renderTemplate: function (tmplId, containerId, dataSource) {
        var interText = doT.template($(tmplId).text());
        $(containerId).html(interText(dataSource));
    },
    /**
     * 支付时间设置
     * @param {} data 
     * @returns {} 
     */
    setPayTime: function (data) {
        switch (data.State) {
            case payState.Watting:
            case payState.Paying:
                if (data.ExpireSeconds > 10) {
                    //设置定时器
                    payOrder.setTimeTrick(data);
                }
                else {
                    $("#payTime").html('<div class="flm-prot font14 bg-ove"><i class="Sicon-failure"></i>交易关闭</div>');
                }
                return "";
            case payState.Success:
                $("#payTime").html('<div class="consumer-list bg_box cor_f_1"><div class="list-content"><label>支付时间</label><span class="list_del cor_f_2">' + data.PaymentTime + '</span></div></div>');
                break;
            case payState.Closed:
                $("#payTime").html('<div class="flm-prot font14 bg-ove"><i class="Sicon-failure"></i>交易关闭</div>');
                break;
            default:
                return "";
        }
    },
    /**
     * 设置定时器
     * @param {} time 
     * @returns {} 
     */
    setTimeTrick: function (data) {
        seconds = data.ExpireSeconds-10;
        var min1 = parseInt(seconds / 60);//分
        var second1 = seconds % 60;//秒
        $("#payTime").html('<div class="flm-prot font14 fc_default bg-def"><i class="Sicon-time"></i>请在' + min1 + "分" + second1 + '秒内完成支付，超时将取消订单</div>');

        //获取系统时间和本地时间的差额
        var timeSpan = new Date(data.ServiceTime.replace(/-/g, "/")).getTime() - new Date().getTime();

        var timer = setInterval(function () {
            //获取此刻服务器时间
            var nowServiceTime = new Date().getTime() +timeSpan;
            //获取过期时间与当前服务器时间的差值
            var spanMillisecond = new Date(data.ExpireTime.replace(/-/g, "/")).getTime() - nowServiceTime;
            //剩余秒数
            var spanSecond = (spanMillisecond / 1000)-10;
            if (spanSecond > 0) {
                var min = parseInt(spanSecond / 60);//分
                var second = parseInt(spanSecond % 60);//秒
                $("#payTime").html('<div class="flm-prot font14 fc_default bg-def"><i class="Sicon-time"></i>请在' + min + "分" + second + '秒内完成支付，超时将取消订单</div>');
                seconds--;
            } else {
                clearInterval(timer);
                $('#payInvoke').attr('disabled', 'disabled');
                $("#payTime").html('<div class="flm-prot font14 bg-ove"><i class="Sicon-failure"></i>订单超时，请重新下单</div>');
                ui_ctrl.mcDialog("订单已经取消，请重新下单", "确定", function () {
                    location.reload();
                });

            }
        }, 1000);
    },
    /**
     * 设置支付渠道
     * @param {} order 
     * @returns {} 
     */
    renderChannel: function (order) {
        var channelObjs = [];
        if (order.PayChannels) {
            var channels = order.PayChannels;
            for (var i = 0; i < channels.length; i++) {
                var channel = channels[i];
                var c = {
                    css: payOrder.getChannelIcon(channel.Channel),
                    name: channel.ChannelName,
                    val: channel.Channel,
                    checked: i === 0,
                    des: channel.Description,
                    showdes: channel.ShowDescription,
                    useNewExecute: channel.UseNewExecute,
                    executeType: channel.ExecuteType
                };
                if (c.des != null && c.des.length > 15) {
                    c.des = c.des.substring(0, 15);
                }
                if (channel.IconUrl == null || channel.IconUrl == '')
                    c.img = '';
                else
                    c.img = util.formatImgUrl(channel.IconUrl, 100, 100);
                channelObjs.push(c);
            }
        }
        if (channelObjs[0])
            channelObjs[0].checked = true;
        payOrder.renderTemplate('#channelInfoTemplate', "#channelinfo", channelObjs);
    },
    /**
     * 过滤可用支付渠道
     * @param {} channels 支付渠道列表
     * @returns {} 
     */
    filterChannels: function (channels) {
        var returnChannels = [];
        var supportAliOpenPay = $IsFromApp && appNative.pay.supportaliopenpay != null && appNative.pay.supportaliopenpay();
        switch (_type) {
            case dataSource.Android:
            case dataSource.IOS:
                if (supportAliOpenPay && channels.AliAppPay != undefined)
                    returnChannels.push({
                        val: 88,
                        name: channels.AliAppPay
                    });
                else if (channels.AliAppPayV1)
                    returnChannels.push({
                        val: 2,
                        name: channels.AliAppPayV1
                    });
                if (channels.WxOpenPay)
                    returnChannels.push({
                        val: 9,
                        name: channels.WxOpenPay
                    });

                break;
            case dataSource.Web:
                if (channels.AliWapPay)
                    returnChannels.push({
                        val: 89,
                        name: channels.AliWapPay
                    });
                else if (channels.AliWapPayV1)
                    returnChannels.push({
                        val: 10,
                        name: channels.AliWapPayV1
                    });
                break;
            case dataSource.Wechat:
                if (channels.WxMpPay)
                    returnChannels.push({
                        val: 8,
                        name: channels.WxMpPay
                    });
                break;
        }
        if (channels.UnionPay) {
            returnChannels.push({
                val: 13,
                name: channels.UnionPay
            });
        };
        var needLogin = $("#needLogin").val() == "1";
        if (channels.PaPay && needLogin) {
            returnChannels.push({
                val: 18,
                name: channels.PaPay
            });
        };
        return returnChannels;
    },

    /**
     * 获取支付回跳地址
     */
    getPayResultUrl: function () {
        if (returnUrl != "")
            return returnUrl;
        var resultUrl = $SiteDomain + $mid + '/PayResult/Index?id=' + _id;
        return resultUrl;
    },
    /**
     * 获取支付状态字符串
     * @param {} state 支付状态
     * @returns {} 
     */
    getPayStateStr: function (state, expiredSeconds) {
        switch (state) {
            case 1:
            case 2:
                if (expiredSeconds > 0)
                    return "待支付";
                else return "交易关闭";
            case 3:
                return "已支付";
            case 4:
                return "交易关闭";
            default:
                return "";
        }
    },
    selectPayChannel: function () {
        var channels = $(".payment-content");
        for (var i = 0; i < channels.length; i++) {
            $(channels[i]).children('.info-checker').children('.Sicon-nocheck').removeClass('Sicon-radio');
        }
        $(this).children('.info-checker').children('.Sicon-nocheck').addClass('Sicon-radio');
    },
    /**
     * 获取支付渠道图标
     * @param {} channel 
     * @returns {} 
     */
    getChannelIcon: function (channel) {
        switch (channel) {
            case payChannel.AliAppPay:
            case payChannel.AliAppPayV1:
            case payChannel.AliWapPay:
            case payChannel.AliWapPayV1:
            case payChannel.AliNoSec:
            case payChannel.AliJsPay:
                return "icon-alipay item-1";
            case payChannel.WxMpPay:
            case payChannel.WxOpenPay:
                return "icon-wechat item-2";
            case payChannel.UnionPay:
                return "icon-union";
            case payChannel.PaPay:
                return "icon-papay";
            default:
                return "";
        }
    },
    /**
     * 获取当前环境
     * */
    getEnv: function () {
        var datasource = _type;
        if (datasource == 1)
            datasource = 2;
        else if (datasource == 5) {
            //如果在小程序内则传10
            if (window.IsWXminiprogramEnv) { datasource = 10; }
        }
        else if (datasource == 3 && navigator.userAgent.indexOf("MPBank") >= 0) {
            datasource = 11;
        }
        return datasource;
    },


};