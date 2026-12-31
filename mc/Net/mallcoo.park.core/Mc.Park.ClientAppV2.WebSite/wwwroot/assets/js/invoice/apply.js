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
        this.getJson();
        this.scrollEvent();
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
            pageSize: params.pageSize
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderList", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    for (var i = 0; i < res.d.length; i++) {
                        var obj = {
                            "id": res.d[i].OrderID,
                            "title": res.d[i].ParkName,
                            //"url": "/Order/Details?orderid=" + res.d[i].OrderID,
                            "item1": "" + revert(res.d[i].ParkingMinutes) + "",
                            "item2": "" + parseFloat(res.d[i].NeedPayAmount / 100).toFixed(2),
                            "item3": "" + res.d[i].PayTime + "",
                            "status": res.d[i].OrderStatus == true ? "2" : "1", // 1成功 2失败,
                            "invoiceStatus": res.d[i].InvoiceStatus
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
                    app.gotoPage($LoginUrl);
                    return false;
                };
            }
        }, 1);

        ////请求成功
        //this.data = [
        //    {
        //        "title": "橘子停车场",
        //        "url": "http://wwww",
        //        "item1": "1天23小时45分钟",
        //        "item2": "20元",
        //        "item3": "2016-3-1  15:36",
        //        "status": "1" // 2 成功 1失败
        //    },
        //    { "title": "橘子停车场", "item1": "1天23小时45分钟", "item2": "20元", "item3": "2016-3-1 15:36", "status": "2" },
        //    { "title": "橘子停车场", "item1": "1天23小时45分钟", "item2": "20元", "item3": "2016-3-1 15:36", "status": "2" },
        //    { "title": "橘子停车场", "item1": "1天23小时45分钟", "item2": "20元", "item3": "2016-3-1 15:36", "status": "2" },

        //   { "title": "橘子停车场", "item1": "1天23小时45分钟", "item2": "20元", "item3": "2016-3-1 15:36", "status": "2" }
        //];

        //$('.loadon').html('以上为全部');



        //请求失败

        //网络异常

        // ajax end

    },
    append: function () {//添加数据
        console.log(this.type)
        var html = '';
        for (var i = (this.currentPage - 1) * this.pageSize; i < apply.data.length; i++) {
            html += '<div data-id="' + apply.data[i].id + '" class="list-wrapper' + (apply.data[i].status == 1 || apply.data[i].invoiceStatus ? " disabled" : "") + '">'; //active disabled
            html += '<div class="list-title"><i class="icon-radio"></i>' + apply.data[i].title + '</div>';
            html += '<div class="list-contents newList">';
            html += '<a href="javascript:void(0);">'; //data-href="' + apply.data[i].url + '">';
            html += '<div class="list-cell-info">';
            html += '<p>停车时长：<strong>' + apply.data[i].item1 + '</strong></p>';
            html += '<p>停车费用：<strong class="price" data-price="' + apply.data[i].item2 + '">' + apply.data[i].item2 + '元</strong></p>';
            html += '<p>支付时间：<strong>' + apply.data[i].item3 + '</strong></p>';
            html += '</div>';
            html += '<div class="info-checker"><span class="checkbar"></span></div>';
            html += '<div class="list-cell-icon"><i class="icon-result ' + (apply.data[i].status == 1 ? 'item-1' : 'item-2') + '"></i></div>';
            html += '</a>';
            html += '</div>';
            html += '</div>';
            html += '</div>';
        };
        this.element.append(html);
        if (this.pageSize == apply.data.length) {
            this.currentPage++; this.loading = true; $('#loadmsg').html('');
            if (!(document.documentElement.clientHeight < document.body.offsetHeight - 100)) {
                this.getJson();
            };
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

var totalPrice = 0;
$('.carPark-list').delegate(".list-wrapper", 'click', function () {
    if ($(this).hasClass('disabled')) return false;
    $(this).toggleClass('cur');

    var price = parseFloat($(this).find('.price').data('price'));
    if ($(this).hasClass('cur'))
        totalPrice += price;
    else
        totalPrice -= price;

    if (totalPrice > 0)
        $('.confirmApply').html('确定申请(总计' + totalPrice + '元)');
    else
        $('.confirmApply').html('确定申请');
});

$('.confirmApply').click(function () {
    var data = $(".list-wrapper.cur");
    if (data.length < 1) { ui_ctrl.showTip('请选择需要申请的订单'); return false; }
    if (totalPrice == 0) { ui_ctrl.showTip('发票金额为0元，请继续选择'); return false; }
    $(this).unbind("click");
    var ids = [];
    for (i = 0; i < data.length; i++) {
        ids.push(parseInt($(data[i]).data('id')));
    }
    var postData = {
        MallID: $mid,
        OrderIDs: ids
    };

    invokeAPI($SiteDomain_API + "Invoice/Apply", postData, {
        successCallback: function (res) {
            if (res != null && res.d != null) {
                app.gotoPage(CreateWholeUrl('/invoice/details?id=' + res.d.ID));
            }
            else {
                $('#loadmsg').html('请求失败');
            }
        },
        errorCallback: function (res) {
            if (res.m == 320) {
                app.gotoPage($LoginUrl);
                return false;
            };
            app.gotoPage(CreateWholeUrl("/Error/Error?msg=" + res.e));
        }
    }, 1);
    $(this).bind("click");
});