var list = {
    element: undefined, //容器
    ajaxUrl: '', //接口地址
    maxPage: 0, //最大页码
    pageSize: 5, //每页请求数量
    currentPage: 1, //当前页
    loading: true, //是否可以加载 , true 可加载 , fasle 不可加载
    data: new Array(), //存放JSON 数据
    advance: 100, //提前加载区域
    init: function (type) { //初始化

        //$(document).on('click', '.item', function () {
        //    var $this = $(this), url = $this.attr("data-href");
        //    newGoToPage(url,true);
        //});
        //if (!list.verify()) {
        //    return;
        //}
        this.type = type;
        //this.getMaxPage();
        $("#loadmsg").html('<span>正在加载中...</span>');
        this.getJson();
        this.scrollEvent();
    },
    verify: function () {
        if (!$IsLogin || uid == 0) {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    newGoToPage(getLoginParam("缴费记录"));
                }
            }
            else {
                newGoToPage(getLoginParam("缴费记录"));
            }
            return false;
        }
        return true;
    },
    getJson: function () {
        if (!this.loading) { return false; }; //表示之前请求未完成
        //进入方法设置不可加载防止二次请求
        this.loading = false;
        //$('.loadon').html('<span></span>');

        // ajax start

        //this.ajaxUrl
        // 使用ajax替换 params 当作参数使用

        var postData = {
            MallID: parseInt($mid),
            pageIndex: this.pageSize,
            pageSize: this.currentPage,
            UUID: getLightUID()
        };

        invokeAPI($SiteDomain_API + "Invoice/List", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    for (var i = 0; i < res.d.length; i++) {
                        var obj = {
                            "url": "/Invoice/Details?id=" + res.d[i].ID,
                            "item1": "" + parseFloat(res.d[i].Price / 100).toFixedNew(2) + "元",
                            "item2": "" + res.d[i].CreateTime,
                            "item3": "" + (res.d[i].IsGetInvoice ? '已领取' : '待领取'),
                            "status": res.d[i].IsGetInvoice// true领取 false待领取
                        };
                        list.data.push(obj);
                    }
                    list.append();
                }
                else {
                    $('#loadmsg').html('请求失败');
                }
            },
            errorCallback: function (res) {
                if (res.m == 320) {
                    newGoToPage(getLoginParam("缴费记录"));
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
        for (var i = (this.currentPage - 1) * this.pageSize; i < list.data.length; i++) {
            html += '<div class="item dis_flex" data-href="' + list.data[i].url + '">';
          //  html += '<a data-href="' + list.data[i].url + '">';
            html += '<div class="box_flex">';
            html += '<p>申领金额：<span class="fc_default">' + list.data[i].item1 + '</span></p>';
            html += '<p>申领时间：<span class="f_color333">' + list.data[i].item2 + '</span></p>';
            html += '<p>当前状态：<span class="f-green">' + list.data[i].item3 + '</span></p>';
            html += '</div>';
            html += '<i class="arrow-r fr"></i>'; ;
           // html += '</a>';
            html += '</div>';
        };
        this.element.append(html);
        if (this.currentPage * this.pageSize == list.data.length) {
            this.currentPage++; this.loading = true; $('#loadmsg').html('');
            if (!(document.documentElement.clientHeight < document.body.offsetHeight - 100)) {
                this.getJson();
            };
        } else {
            $('#loadmsg').html($('.item').length == 0 ? '暂无数据' : '以上为全部');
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