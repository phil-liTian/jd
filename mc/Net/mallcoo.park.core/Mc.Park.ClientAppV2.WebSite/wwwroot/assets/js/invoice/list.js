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

        var postData = {
            MallID: parseInt($mid),
            pageIndex: this.pageSize,
            pageSize: this.currentPage
        };

        invokeAPI($SiteDomain_API + "Invoice/List", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    for (var i = 0; i < res.d.length; i++) {
                        var obj = {
                            "url": "/Invoice/Details?id=" + res.d[i].ID,
                            "item1": "" + parseFloat(res.d[i].Price / 100).toFixed(2) + "元",
                            "item2": "" + res.d[i].CreateTime + "元",
                            "item3": "" + (res.d[i].IsGetInvoice ? '已申领' : '待领取'),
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
        for (var i = (this.currentPage - 1) * this.pageSize; i < list.data.length; i++) {
            html += '<div class="list-wrapper ">'; //active disabled
            html += '<div class="list-contents newList">';
            html += '<a data-href="' + list.data[i].url + '">';
            html += '<div class="list-cell-info">';
            html += '<p>申领金额：<strong>' + list.data[i].item1 + '</strong></p>';
            html += '<p>申领时间：<strong>' + list.data[i].item2 + '</strong></p>';
            html += '<p>当前状态：<strong ' + (list.data[i].status ? '' : 'class="active"') + '>' + list.data[i].item3 + '</strong></p>';
            html += '</div>';
            html += '<div class="list-cell-icon"><i class="icon-goInPage"></i></div>';
            html += '</a>';
            html += '</div>';
            html += '</div>';
        };
        this.element.append(html);
        if (this.pageSize == list.data.length) {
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