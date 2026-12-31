var parkid = util.getQueryString("pid");
var oldlength = 0;
var apply = {
    element: undefined, //容器
    ajaxUrl: '', //接口地址
    maxPage: 0, //最大页码
    pageSize: 5, //每页请求数量
    currentPage: 1, //当前页
    loading: true, //是否可以加载 , true 可加载 , fasle 不可加载
    data: new Array(), //存放JSON 数据
    advance: 100, //提前加载区域
    init: function (type) { //初始化
        this.type = type;
        //this.getMaxPage();
        $("#loadmsg").html('<span>正在加载中...</span>');

        $(".js-confirmApply-cancel").click(function () {
            var url = (CreateWholeUrl("/Order/List?pid=" + parkid));
            location.replace(url);
        });


        $(document).on("click", '.list-wrapper', function () {
            var $this = $(this);

            if ($this.hasClass("disabled")) { return; }
            $this.toggleClass("cur");
            var data = $(".list-wrapper");
            var parkId = $this.attr('data-name');
            console.log(parkId);
            if ($(".list-wrapper.cur").length > 0) {
                $(".confirmApply").removeClass("disabled");
                if (IsPark == 1) {
                   
                    $.each(data, function (i) {
                        if ($(data[i]).attr('data-name') != parkId && !($(data[i]).hasClass("disabled") || $(data[i]).hasClass("disabled Ispark"))) {
                            $(data[i]).addClass("disabled  Ispark");
                        }
                    })
                }
                var sum = 0;
                $(".list-wrapper.cur").each(function () {
                    var count = Math.signFigures(parseFloat($(this).find("strong").attr("data-price") * 100));
                    sum += count;
                    $("#totalnum").html(Math.signFigures(parseFloat(sum / 100.0).toFixedNew(2)));
                })
            } else {
                if (IsPark == 1) {
                    $(".Ispark").removeClass("disabled Ispark");
                }
                $("#totalnum").html(0);
                $(".confirmApply").addClass("disabled");
            }
        })



        this.getJson();
        this.scrollEvent();
        menu.parkDetail(parkid, 57);
    },
    getJson: function () {
        if (!this.loading) { return false; }; //表示之前请求未完成
        //进入方法设置不可加载防止二次请求
        this.loading = false;
        //$('.loadon').html('<span></span>');

        // ajax start

        //this.ajaxUrl
        // 使用ajax替换 params 当作参数使用
        var params = {
            pageSize: this.pageSize,
            currentPage: this.currentPage
        };

        var postData = {
            //UID: $uid,
            MallID: $mid,
            IsCheckInvoice: true,
            pageIndex: params.currentPage,
            pageSize: params.pageSize,
            UUID: getLightUID()
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetOrderListICenter", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    for (var i = 0; i < res.d.length; i++) {
                        var obj = {
                            "id": res.d[i].OrderID,
                            "title": res.d[i].ParkName,
                            //"url": "/Order/Details?orderid=" + res.d[i].OrderID,
                            "item1": "" + revert(res.d[i].ParkingMinutes) + "",
                            "item2": "" + parseFloat(res.d[i].NeedPayAmount / 100).toFixedNew(2),
                            "item3": "" + res.d[i].PayTime + "",
                            "status": res.d[i].OrderStatus == true ? "2" : "1", // 1失败 2成功,
                            "invoiceStatus": res.d[i].InvoiceStatus,
                            "ParkOrderStatus": res.d[i].ParkOrderStatus,
                            "PayChannel": res.d[i].PayChannel,
                            "ParkID": res.d[i].ParkID
                        };
                        apply.data.push(obj);
                    }
                    apply.append();
                }
                else {
                    $('#loadmsg').html('请求失败');
                }
            },
            errorCallback: function (res) {
                if (res.m == 320) {
                    newGoToPage(getLoginParam("发票申请"));
                    return false;
                };
            }
        }, 1);
    },
    append: function () {//添加数据
      
        var html = '';
        for (var i = (this.currentPage - 1) * this.pageSize; i < apply.data.length; i++) {
            //console.log(apply.data[i].invoiceStatus);
            html += '<div data-id="' + apply.data[i].id + '" data-name="' + apply.data[i].ParkID + '"  class="list-wrapper  ' + (((!(apply.data[i].PayChannel == 0 || apply.data[i].PayChannel == 2)) || apply.data[i].item2 == 0 || apply.data[i].status == 1 || apply.data[i].invoiceStatus) ? " disabled" : "") + '">'; //active disabled
            html += '<div class="list-title"><cite class="checkicon"></cite>' + apply.data[i].title;
            switch (apply.data[i].ParkOrderStatus) {
                case 1://待支付
                    html += '<span class="f-blue fr">未支付</span>';
                    break;
                case 2://已支付
                    html += '<span class="f-blue fr">已支付</span>';
                    break;
                case 3://退款中
                    html += '<span class="f-green fr">交易成功</span>';
                    break;
                case 4://已退款
                    html += '<span class="f-red fr">交易失败';
                    switch (apply.data[i].paystatus) {
                        case 0://无需退款
                            //html += '<em class="f-color999">(无需退款)</em>';
                            break;
                        case 1://退款中
                            html += '<em class="f-color999">(退款中)</em>';
                            break;
                        case 2://已退款
                            html += '<em class="f-color999">(已退款)</em>';
                            break;
                        case 3://退款失败
                            html += '<em class=f-color999">(退款失败)</em>';
                            break;
                        default:
                            break;
                    }
                    html += '</span>';
                    break;
                default:
                    break;
            }
            html += '</div>';
            html += '<div class="list-contents dis_box">';
            html += '<div class="list-cell-info box_flex">';
            html += '<p>停车时长：<span class="f_color999">' + apply.data[i].item1 + '</span></p>';
            html += '<p>支付时间：<span class="f_color999">' + apply.data[i].item3 + '</span></p>';
            html += '</div>';
            html += '<span class="totalnum taR font14 marr10"><strong class="font20"  data-price="' + apply.data[i].item2 + '">' + apply.data[i].item2 + '</strong>元</span>';
            html += '</div>';
            html += '</div>';
        };
        this.element.append(html);
        if (IsPark == 1) {
            var parkdata = $(".list-wrapper");
            var parkId = $(".list-wrapper.cur").attr('data-name');
          
            if ($(".list-wrapper.cur").length > 0) {
                $.each(parkdata, function (i) {
                    if ($(parkdata[i]).attr('data-name') != parkId && !($(parkdata[i]).hasClass("disabled") || $(parkdata[i]).hasClass("disabled Ispark"))) {
                        $(parkdata[i]).addClass("disabled  Ispark");
                    }
                })
            }
        }
        if (this.currentPage * this.pageSize == apply.data.length && apply.data.length != oldlength) {
            this.currentPage++; this.loading = true; $('#loadmsg').html('');
            if (!(document.documentElement.clientHeight < document.body.offsetHeight - 100)) {
                this.getJson();
            };
            oldlength = apply.data.length;
        } else {
            $('#loadmsg').html($('.list-wrapper').length == 0 ? '暂无数据' : '以上为全部');
        };
    },
    getPageHeight: function () {//获取页面总高度（总高度 = 卷去高度 + 可视区域高度）
        return document.documentElement.scrollHeight || document.body.scrollHeight;
    },
    getScrollTop: function () {// 获取页面卷去的高度
        return document.documentElement.scrollTop || document.body.scrollTop;
    },
    getClientHeigth: function () {// 获取页面可视区域宽度
        return document.documentElement.clientHeight || document.body.clientHeight;
    },
    scrollEvent: function () {
        var that = this;
        window.addEventListener('scroll', function () {
            if (that.loading && that.getPageHeight() <= that.getClientHeigth() + that.getScrollTop() + that.advance /*&& that.maxPage >= that.currentPage*/) {
                that.getJson();
            };
        }, false);
    }
};



$('.confirmApply').click(function () {
    var $this = $(this);
    if ($this.hasClass("disabled")) {
        return;
    }
    $this.addClass("disabled ");
    var data = $(".list-wrapper.cur");
    if (data.length < 1) { ui_ctrl.showTip('请选择需要申请的订单'); return false; }
    var sum = 0;
    $(".list-wrapper.cur").each(function () {
        var count = Math.signFigures(parseFloat($(this).find("strong").attr("data-price") * 100));
        sum += count;
        $("#totalnum").html(Math.signFigures(parseFloat(sum / 100.0).toFixedNew(2)));
    })
    if (sum == 0) { ui_ctrl.showTip('发票金额为0元，请继续选择'); return false; }
    //$this.unbind("click");
    var ids = [];
    var pkids = [];
    for (i = 0; i < data.length; i++) {
        ids.push(parseInt($(data[i]).data('id')));
        if (IsPark == 1) {
            pkids.push(parseInt($(data[i]).attr('data-name')));
        }
    }
    if (IsPark == 1) {
        $.unique(pkids.sort());
        if (pkids.length > 2) {
            ui_ctrl.showTip('系统错误，请刷新下页面重新选择'); return false; 
        }
    }
    //发票中心回调地址
    var ReturnUrl = $SiteDomain + $mid + "/Order/List?pid=" + parkid;
    var postData = {
        MallID: $mid,
        OrderIDs: ids,
        ReturnUrl: ReturnUrl,
        UID: uid,
        UUID: getLightUID()
    };
    if (IsPark == 1) {
        postData = {
            MallID: $mid,
            OrderIDs: ids,
            ReturnUrl: ReturnUrl,
            UID: uid,
            IsPark: IsPark,
            pkids: pkids,
            UUID: getLightUID()
        };
    }
    invokeAPI($SiteDomain_API + "Invoice/ApplyIC", postData, {
        successCallback: function (res) {
            console.log(res);
            $this.removeClass("disabled ");
            //$this.bind("click");
            if (res != null && res.d != null) {
                if (res.d.ReturnUrl != null && res.d.ReturnUrl != "") {
                    newGoToPage(res.d.ReturnUrl);
                    return false;
                } else if (res.d.InvoiceOrderNo != null && res.d.InvoiceOrderNo != "") {
                    newGoToPage($SiteDomain_Invoice_Center + $mid + "/Invoice/Apply?orderno=" + res.d.InvoiceOrderNo);
                    return false;
                }
            }
            else {
                ui_ctrl.showError("请求失败");
            }
        },
        errorCallback: function (res) {
            console.log(res);
            $this.removeClass("disabled ");
            // $this.bind("click");
            if (res.m == 320) {
                newGoToPage(getLoginParam("发票申请"));
                return false;
            };

            ui_ctrl.mcAlert(res.e, "开票申请失败", function () {
                return;
            }, "确认");
            $(".alertBoxPop .ZebraDialog_Button_1").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Button_1").attr("style") || ""));
            

            //newGoToPage(CreateWholeUrl("/Error/Error?msg=" + res.e));
            return false;
        }
    }, 1);
});