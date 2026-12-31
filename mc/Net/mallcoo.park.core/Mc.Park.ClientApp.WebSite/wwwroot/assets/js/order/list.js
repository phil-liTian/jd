var parkid = util.getQueryString("pid");
var oldlength = 0;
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
        //if (!list.verify()) {
        //    return;
        //}
        //this.getMaxPage();
        $("#loadmsg").html('<span>正在加载中...</span>');
        this.invoice();
        this.getJson();
        this.scrollEvent();

        $(document).on("click", "#bill", function () {
            var url = (CreateWholeUrl("/Invoice/Apply?pid=" + parkid));
            if (invoiceType == 1) {//电子
                url = (CreateWholeUrl("/Invoice/ApplyInvoice?pid=" + parkid));
            }
            location.replace(url);
        });


        $(document).on("click", "#billRecord", function () {
            var url = (CreateWholeUrl("/Invoice/List"));
            if (invoiceType == 1) {//电子
                url = $SiteDomain_Invoice_Center + $mid + "/Invoice/List?refid=" + getLightUID();
            }
            newGoToPage(url);
        });

        //this.parkDetail();
        menu.parkDetail(parkid, 57);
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
            UUID: getLightUID()
            //ParkID: parkid
        };

        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeOrderListNew", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    for (var i = 0; i < res.d.length; i++) {
                        var obj = {
                            "id": res.d[i].ParkID,
                            "title": res.d[i].PlateNo == "" ? res.d[i].Barcode : res.d[i].PlateNo,
                            "orderid": res.d[i].OrderID,
                            "url": CreateWholeUrl("/Order/Details?orderid=" + res.d[i].OrderID + "&channel=fromlist"),
                            "item1": "" + revert(res.d[i].ParkingMinutes) + "",
                            "item2": "" + parseFloat(res.d[i].NeedPayAmount / 100).toFixedNew(2),
                            "item3": "" + res.d[i].PayTime + "",
                            "status": res.d[i].OrderStatus == true ? "2" : "1", // 1成功 2失败
                            "paystatus": res.d[i].ParkRefundStatus,
                            "ParkOrderStatus": res.d[i].ParkOrderStatus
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
    },
    append: function () {//添加数据
        var html = '';
        for (var i = (this.currentPage - 1) * this.pageSize; i < list.data.length; i++) {
            html += '<div class="list-wrapper ">';
            html += '<div class="list-title"><cite class="perch"></cite>' + list.data[i].title;
            switch (list.data[i].ParkOrderStatus) {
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
                    switch (list.data[i].paystatus) {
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
                        case 5://已申请退款
                            html += '<em class=f-color999">(已申请退款)</em>';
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
            html += '<div class="list-contents dis_box" data-href="' + (list.data[i].paystatus == 1 ? CreateWholeUrl("/ParkFee/FeeSnapShot?orderid=" + list.data[i].orderid + "&pid=" + list.data[i].id) : list.data[i].url) + '">';
            html += '<div class="list-cell-info box_flex">';
            html += '<p>停车时长：<span class="f_color999">' + list.data[i].item1 + '</span></p>';
            html += '<p>支付时间：<span class="f_color999">' + list.data[i].item3 + '</span></p>';
            html += '</div>';
            html += '<span class="totalnum taR font14 marr10"><strong class="font20">' + list.data[i].item2 + '</strong>元</span>';
            html += '</div>';
            html += '</div>';
            html += '</div>';
        };
        this.element.append(html);
        if (list.data.length % this.pageSize == 0 && list.data.length != oldlength) {//显示所有页，与2.0不同
            this.currentPage++; this.loading = true; $('#loadmsg').html('');
            if (!(document.documentElement.clientHeight < document.body.offsetHeight - 100)) {
                this.getJson();
            };
            oldlength = list.data.length;
        } else {
            $('#loadmsg').html($('.list-wrapper').length == 0 ? '暂无数据' : '以上为全部');
            if ($('.list-wrapper').length == 0) {
                $(".invoicebtns_footer").hide()
            } else {
                $(".invoicebtns_footer").show()
            }
        };
    },
    getOffsetHeight: function () {//
        return document.documentElement.offsetHeight || document.body.offsetHeight;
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
        var that = this, $container = $(".order-list-container");
        console.log($container.css("position"));
        if ($container.css("position") == "absolute") {
            $container.scroll(function () {
                if (that.loading && that.getPageHeight() <= that.getClientHeigth() + that.getScrollTop() + that.advance /*&& that.maxPage >= that.currentPage*/) {
                    that.getJson();
                };
            });
        } else {
            window.addEventListener('scroll', function () {
                if (that.loading && that.getPageHeight() <= that.getClientHeigth() + that.getScrollTop() + that.advance /*&& that.maxPage >= that.currentPage*/) {
                    that.getJson();
                };
            }, false);
        }
    },
    //editBtn: function (res) {
    //    var btnName = "";
    //    var btnUrl = "";
    //    var btnIcon = "";
    //    var ParkBtnList = res.d.ParkingButtonList;
        
    //    if (ParkBtnList!=null && ParkBtnList.length > 0) {
    //        var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
    //        if (btnurldata != null && btnurldata.length > 0) {
    //            for (var i = 0; i < ParkBtnList.length; i++) {
    //                btnUrl = ParkBtnList[i].ButtonUrl;
    //                btnName = ParkBtnList[i].ButtonShowName;
    //                btnIcon = '<i style="background-image:url(' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>'

    //                if (ParkBtnList[i].IsUsed) {
    //                    $(".clearfixed").append('<li class="footer_href" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
    //                }
    //            }
    //        }
    //    }
    //},
    //parkDetail: function () {
    //    var postData = {
    //        ParkID: parkid
    //    };

    //    invokeAPI($SiteDomain_API + "Park/ParkDetail", postData, {
    //        successCallback: function (res) {
    //            if (res != null && res.d != null) {
    //                list.editBtn(res);
    //            }
    //        },
    //        errorCallback: function (res) {

    //        }
    //    }, 1);
    //}
};