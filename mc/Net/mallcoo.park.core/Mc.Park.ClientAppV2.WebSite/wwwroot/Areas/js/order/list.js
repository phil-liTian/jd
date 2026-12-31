var parkid = util.getQueryString("pid");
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
        this.invoice();
        this.getJson();
        this.scrollEvent();
        this.parkDetail();
    },
    invoice: function () {
        var postData = {
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "Park/list", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.length > 0) {
                    //申领记录 申领发票
                    //if (res.d[0].IsForInvoice) $('.invoice').show();
                    //else $('.invoice').hide();
                }
            }
        }, 1);
    },
    getJson: function () {
        if (!this.loading) { return false; }; //表示之前请求未完成
        //进入方法设置不可加载防止二次请求
        this.loading = false;

        // 使用ajax替换 params 当作参数使用
        var params = {
            pageSize: this.pageSize,
            currentPage: this.currentPage
        };

        var postData = {
            MallID: $mid,
            pageIndex: params.currentPage,
            pageSize: params.pageSize,
            //ParkID: parkid
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderList", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    for (var i = 0; i < res.d.length; i++) {
                        var obj = {
                            "id": res.d[i].ParkID,
                            "title": res.d[i].ParkName,
                            "orderid": res.d[i].OrderID,
                            "url": CreateWholeUrl("/ParkV3/Order/Details?orderid=" + res.d[i].OrderID + "&channel=fromlist"),
                            "item1": "" + revert(res.d[i].ParkingMinutes) + "",
                            "item2": "" + parseFloat(res.d[i].NeedPayAmount / 100).toFixed(2),
                            "item3": "" + res.d[i].PayTime + "",
                            "status": res.d[i].OrderStatus == true ? "2" : "1", // 1成功 2失败
                            "paystatus": res.d[i].OrderPayStatus
                        };
                        console.log(res.d[i].OrderPayStatus);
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
    },
    append: function () {//添加数据
        var html = '';
        for (var i = (this.currentPage - 1) * this.pageSize; i < list.data.length; i++) {
            html += '<div class="list-wrapper ">';
            html += '<div class="list-title">' + list.data[i].title;
            switch (list.data[i].paystatus) {
                case 1://待支付
                    html += '<span class="f-blue fr">待支付';
                    break;
                case 2://已支付
                    html += '<span class="f-green fr">支付成功';
                    break;
                case 3://退款中
                    html += '<span class="f-blue fr">退款中';
                    break;
                case 4://已退款
                    html += '<span class="f-color999 fr">已退款';
                    break;
                case -3://退款失败
                    html += '<span class="f-red fr">退款失败';
                    break;
                default:
                    break;
            }
            html += '</span></div>';
            html += '<div class="list-contents dis_box" data-href="' + (list.data[i].paystatus == 1 ? CreateWholeUrl("/ParkV3/ParkFee/FeeSnapShot?orderid=" + list.data[i].orderid + "&pid=" + list.data[i].id) : list.data[i].url) + '">';
            html += '<div class="list-cell-info box_flex">';
            html += '<p>停车时长：<span class="f_color999">' + list.data[i].item1 + '</span></p>';
            html += '<p>支付时间：<span class="f_color999">' + list.data[i].item3 + '</span></p>';
            html += '</div>';
            html += '<span class="totalnum taR font14 marr10"><strong class="font20">-' + list.data[i].item2 + '</strong>元</span>';
            html += '</div>';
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
    },
    editBtn: function (res) {
        var btnName = "";
        var btnUrl = "";
        var btnIcon = "";
        var ParkBtnList = res.d.ParkingButtonList;
        if (ParkBtnList.length > 0) {
            var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
            if (btnurldata != null && btnurldata.length > 0) {
                for (var i = 0; i < ParkBtnList.length; i++) {
                    btnUrl = ParkBtnList[i].ButtonUrl;
                    btnName = ParkBtnList[i].ButtonShowName;
                    btnIcon = '<i style="background-image:url(' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>'

                    if (ParkBtnList[i].IsUsed) {
                        $(".clearfixed").append('<li class="footer_href" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
                    }
                }
            }
        }
    },
    parkDetail: function () {
        var postData = {
            ParkID: parkid
        };

        invokeAPI($SiteDomain_API + "Park/ParkBaseInfo", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    list.editBtn(res);
                }
            },
            errorCallback: function (res) {

            }
        }, 1);
    }
};