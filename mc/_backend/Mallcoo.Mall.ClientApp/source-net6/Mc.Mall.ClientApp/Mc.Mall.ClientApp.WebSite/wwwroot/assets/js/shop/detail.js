/// <reference path="D:\fl\Git_New_Project\Mallcoo.Mall.ClientApp\source\Mc.Mall.ClientApp\Mc.Mall.ClientApp.WebSite\Views/Shop/Detail.cshtml" />
;
//**************************************************商户详情 begin
var sname = '', $st_title = '', $st_type = '';
var isCancel = false;//是否收藏，true：取消；false：收藏
var _sid = $st_rid = util.getQueryString('id');
var shopUrl = $SiteDomain + $mid + "/shop/list?key=";
var weixin_timeout;

////取当前页面的url，不用location.href的理由：app中会有_type,导致页面无法打开。
//$mcShare.URL = $SiteDomain + _mid + '/shop/detail?id=' + _sid;

//点赞
$('#btnLaud').click(function () {
    if (util.isNullOrEmpty($token)) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    }
    else {
        var postData = {
            RID: _sid,
            MID: $mid,
            Type: 1//1、商户
        };
        invokeAPI($SiteDomain_API + "shop/LaudInsertAsy", postData, {
            successCallback: function (res) {
                $('#btnLaud').addClass('cur');
                //更新点赞数
                var count = res.d;
                if (count > 0 && count < 1000) {
                    $('#laudCount').html(count);
                }
                else if (count >= 1000) {
                    $('#laudCount').html("999+");
                }
            },
            showLoadingFun: function () {
            }
        });
    }
})

//收藏
$('#btnFavourite').click(function () {
    if (util.isNullOrEmpty($token)) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    }
    else {
        var postData = {
            Type: 3,
            RID: _sid,
            MID: $mid,
            IsCancel: isCancel
        };
        invokeAPI($SiteDomain_API + "shop/Favourite", postData, {
            successCallback: function (res) {
                if (res.d) {//true收藏
                    $('#btnFavourite').addClass('cur').find("span").html("已收藏");
                    isCancel = true;
                }
                else {//false 取消收藏
                    $('#btnFavourite').removeClass('cur').find("span").html("收藏");
                    isCancel = false;
                }
            }
        });
    }
})

//拨打电话
$(document).tapDelegate('.callPhone', function () {
    if ($IsFromApp) {
        appNative.device.phoneCall($(this).data('tel'));
    } else {
        $(this).attr('href', "tel:" + $(this).data('tel'));
    }
})

var shop = {
    detail: function () {//商户详情
        var postData = {
            ID: _sid,
            MallID: _mid
        };
        invokeAPI($SiteDomain_API + "shop/get", postData, {
            successCallback: function (res) {
                $('#loadon').hide();
                if (res != null && res.d != null) {
                    sname = $st_title = res.d.Name;
                    //分享信息
                    //$mcShare.Title = sname;
                    //$mcShare.Content = util.subHtmlString(res.d.Desc, 0, 40);
                    //$mcShare.Image = res.d.Logo ? util.formatImgUrl(res.d.Logo, 100, 100) : '';
                    $mcShare.Title = res.d.STitle;
                    $mcShare.Content = util.subHtmlString(res.d.SContent, 0, 40);
                    $mcShare.Image = res.d.SPhoto ? util.formatImgUrl(res.d.SPhoto, 100, 100) : '';
                    initHeaderRightAppShareHeader();//app分享
                    mcShareObj.init($mcShare || {});//底部分享栏组件化

                    var address = res.d.AddressExt;
                    switch (res.d.ShopType) {//埋点统计shop/detail类型（商户、电影、美食）
                        case 1:
                            $st_type = 'shop';
                            break;
                        case 2:
                            $st_type = 'food';
                            break;
                        case 3:
                            $st_type = 'movie';
                            break;
                    }
                    statistics.doTrackPv();//埋点方法
                    if (res.d.Photo && res.d.Photo.length > 0) {
                        $('#shopPhoto').attr('src', util.formatImgUrl(res.d.Photo, 750, 562, "", "", "", "", 2));//头图
                        $("#shopPhoto").show();
                        $("#div_logo").removeClass("page_logo2").addClass("page_logo");
                    }
                    else {
                        $("#div_logo").removeClass("page_logo").addClass("page_logo2");
                    }
                    $('#shopLogo').attr('src', util.formatImgUrl(res.d.Logo, 160, 160));//Logo
                    if (util.isNullOrEmpty(res.d.Corner) == false) {
                        $('#shopLogo').after('<span style="background-color:' + res.d.ConerColor + '">' + res.d.Corner + '</span>');
                    }
                    $('#shopName').html(sname);//title
                    //$('title').text(sname);
                    document.title = sname;

                    //IOS 修改微信title无效方案
                    var $body = $('body');
                    if (weixin_timeout == undefined) {
                        var $iframe = $("<iframe style='display:none;' src='" + $SiteDomain_Res + "img/noimage1.png'></iframe>");
                        $iframe.on('load', function () {
                            weixin_timeout = setTimeout(function () {
                                $iframe.off('load').remove();
                                clearTimeout(weixin_timeout);
                            }, 0);
                        }).appendTo($body);
                    }

                    if (res.d.PerCost > 0) {
                        $('#perCost').show();
                        $('#perCost').find('span').html(res.d.PerCost);
                    }

                    //卡优惠信息
                    var promotionInfo = "";
                    if (res.d.PromotionInfo && res.d.PromotionInfo.length > 0) {
                        $(".shop_coupon").show();
                        $(".coupon_detail").html(res.d.PromotionInfo);
                    }

                    //虚拟商户无地址
                    if (res.d.ShopMode == 2) {
                        $('#divAddress').hide();
                    }
                    //判断是否有地图，如果没有，则不显示行
                    if (res.d.HasMap) {
                        var floorID = res.d.FloorID == null ? 0 : res.d.FloorID;
                        var mapURL = $SiteDomain_Map_WebSite + $mid + "/shop/p0#p=p1&mode=shop&fid=" + floorID + "&searchType=3&searchVal=" + _sid;
                        $("#map").show();//.attr("data-href", mapURL);
                        $('#divAddress').attr("data-href", mapURL);
                    }
                    if (!util.isNullOrEmpty(address)) {
                        $('#shopAddress').html(address);
                    }
                    else {
                        $('#divAddress').hide();
                    }

                    if (res.d.IsComment) {
                        $('#btnComment').show();
                    }

                    //电话
                    if (res.d.TelphoneList && res.d.TelphoneList.length > 0) {
                        var template = $("#phone").html();
                        var html = new EJS({ text: template }).render({ TelphoneList: res.d.TelphoneList });
                        $('#div_Phone').append(html);
                    }

                    //营业时间
                    if (!util.isNullOrEmpty(res.d.BusinessHours)) {
                        $('#div_BusinessHours').show();
                        $('#span_BusinessHours').html('营业时间：' + res.d.BusinessHours);
                    }

                    //商户简介相关 Start
                    if (!util.isNullOrEmpty(res.d.Desc)) {
                        $("#div_shopDesc").show();
                        $("#shop_title").show();
                        if (res.d.Desc.indexOf('<p>') < 0) {
                            $('#shopDesc').html("<p>" + res.d.Desc + "</p>");
                        }
                        else {
                            $('#shopDesc').html(res.d.Desc);
                        }
                    }

                    if (!util.isNullOrEmpty(res.d.Tag)) {//标签
                        var tagList = res.d.Tag.split(',');
                        var str = '';
                        for (var i = 0; i < tagList.length ; i++) {
                            str += '<li><a data-href="' + shopUrl + encodeURI(tagList[i]) + '">' + tagList[i] + '</a></li>';
                        }
                        $("#div_shopDesc").show();
                        $('#shopTag').html(str);
                    }
                    //商户简介相关 End

                    var idList = [];
                    idList.push(res.d.ID);
                    if (res.d.HasQueue) {//判断是否有排号，如果有，则显示排号信息
                        shop.getLineList(idList);
                    }

                    if (res.d.HasBook) {
                        shop.getBookIdleList(res.d.ID);
                    }

                    if (res.d.HasOrderDishes) {
                        shop.getOrderDishesStatusList(res.d.ID);
                    }
                }
                shop.commentList();
                shop.promotionList();
                if (!util.isNullOrEmpty(util.getCookie($TokenName)) && uid > 0) {
                    shop.laudCount();
                    shop.favourite();
                }

                //商户详情推荐位
                shop.recommend();

                //影院商户
                if (res.d.ShopType == 3) {
                    //$("#div_movie").show();
                    //appcinema.movieActivity();
                    //appcinema.cinemadetail();
                    //appcinema.NeedCard();
                }
            },
            showLoadingFun: function () {

            }
        });
    },
    commentList: function () {//评论列表
        var postData = {
            MallID: $mid,
            CommentType: 1,
            RID: _sid
        };
        invokeAPI($SiteDomain_API + "Comment/GetList", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.List.length > 0) {
                    $('#comment').show();

                    var strC = '';
                    for (var i = 0; i < res.d.List.length; i++) {
                        var obj = res.d.List[i];
                        var imgAvatar = user_global.getAvatar(obj.UserAvatar, 100, 100);
                        var strAvatar = '';
                        if (!util.isNullOrEmpty(imgAvatar)) {
                            strAvatar = '<span class="comm-per-Pic" style="background-image:url(' + imgAvatar + ')"></span>';
                        }
                        else {
                            strAvatar = '<span class="comm-per-Pic pic-default"></span>';
                        }
                        strC += '<div class="comment_box"><div class="headPortrait">' + strAvatar +
                            '</div><div class="comment_content"><div class="inner clearfixed">' +
                            '<span class="userName">' + obj.UserName + '</span> <span class="comment_time">' +
                            '<i class="Sicon-time"></i>' + util.dateSlotFromat(obj.CommentTime) + ' </span></div>' +
                            '<p class="comment_info font14">' + obj.Content + '</p>';
                        var strImg = obj.Photo;
                        if (!util.isNullOrEmpty(strImg)) {
                            strC += '<p class="uploadImg clearfixed">';
                            arrImg = strImg.split(',');
                            for (var j = 0; j < arrImg.length - 1; j++) {
                                strC += '<span><img src="' + util.formatImgUrl(arrImg[j], 140, 140, 1) + '" data-img="' + util.formatImgUrl(arrImg[j], 750, 750) + '" alt=""></span>';
                            }
                            strC += '</p>';
                        }
                        if (obj.IsReply) {
                            strC += '<div class="comment_reply_list"><h5>回复:</h5><p class="font14">' + obj.ReplyContent + '</p></div>';
                        }
                        strC += '</div></div>';
                        break;//仅显示最新一条
                    }
                    $('#thelistComment').html(strC);
                    function showPic(elm, type) {
                        type = type == undefined ? true : type;
                        $(elm).on('click', '[data-img]', function () {
                            $('body').css('overflow', 'hidden');
                            var img = type ? $(this).closest(elm).find('[data-img]') : $(this);
                            var idx = img.index(this);
                            var html = '<div class="swiper-container mcPicShow" style="position:fixed;left:0;top:0;z-index:999;height:100%;width:100%;background:#000;"><div class="swiper-wrapper">';

                            img.each(function () {
                                html += '<div class="swiper-slide"><div class="swiper-zoom-container"><img data-src="' + this.getAttribute('data-img') + '" class="swiper-lazy"><div class="swiper-lazy-preloader"></div></div></div>';
                            })
                            if (type && img.length > 1) { html += '</div><div class="swiper-pagination swiper-pagination-white" style="text-align:center !important;"></div></div>'; }
                            $('body').append(html);
                            // 初始化
                            var swiper = new Swiper('.mcPicShow', {
                                zoom: true,
                                lazyLoading: true,
                                pagination: '.swiper-pagination',
                                initialSlide: idx   // 初始化高亮索引
                            });
                        });
                        $(document).on('click', '.mcPicShow', function () {
                            $('body').css('overflow', 'auto');
                            $('.mcPicShow').remove();
                        });
                    }

                    showPic('.uploadImg');
                    //还有几条评论
                    if (res.d.Count > 1) {
                        $('.comment_qua').text("还有" + (res.d.Count - 1) + "条评论");
                    }
                }
                else {
                    $('#comment').hide();
                }
            }
        });
    },
    recommend: function () {
        var postData = {
            RefID: _sid,
            MallID: $mid,
            ModuleID: 1,    //1、 商户
            SubModuleID: 11 //11、商户详情
        };
        invokeAPI($SiteDomain_Content_API + "Recommend/GetRecommend", postData, {
            successCallback: function (res) {
                if (res.d != null) {
                    var html = new EJS({ text: $("#shopRecommend").html() }).render({ recommend: res.d });
                    $("#div_Recommend").append(html);
                    $("#div_Recommend").show();
                }
            }
        });
    },
    laudCount: function () {//是否点赞
        var postData = {
            RID: _sid,
            MID: $mid,
            Type: 1//1、商户
        };
        invokeAPI($SiteDomain_API + "shop/IsLaud", postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.IsLaud) {
                    $('#btnLaud').addClass('cur');
                }
                else {
                    $('#btnLaud').removeClass('cur');
                }

                if (res.d != null) {
                    var count = res.d.LaudCount;
                    if (count > 0 && count < 1000) {
                        $('#laudCount').html(count);
                    }
                    else if (count >= 1000) {
                        $('#laudCount').html("999+");
                    }
                }
            },
            errorCallback: function (res) {
                $('#btnLaud').removeClass('cur');
            }
        });
    },
    favourite: function () {//是否收藏
        var postData = {
            RID: _sid,
            MID: $mid,
            Type: 3
        };
        invokeAPI($SiteDomain_API + "shop/IsCollection", postData, {
            successCallback: function (res) {
                if (res.d) {//true 收藏
                    $('#btnFavourite').addClass('cur').find("span").html("已收藏");
                    isCancel = true;
                }
                else {//false 未收藏
                    $('#btnFavourite').removeClass('cur').find("span").html("收藏");
                    isCancel = false;
                }
            }
        });
    },
    share: function (url) {//分享

    },
    //promotionList: function () {//优惠活动、团购    （废弃）
    //    var postData = {
    //        MallID: $mid,
    //        ShopID: _sid,
    //        DataType: 0
    //    };
    //    invokeAPI($SiteDomain_API + "Promotion/GetShPromotionList", postData, {
    //        successCallback: function (res) {
    //            //展示优惠活动列表
    //            var proStr = '';// '<div class="imgtext_list">';
    //            var proList = res.d.PromotionModelList;
    //            var proTime = '';
    //            if (proList != null) {
    //                if (res.d.IsSmallType) {//显示类型（true：图文模式，false：大图模式）
    //                    $("#div_SmallPicture").show();
    //                    $("#div_BigPicture").hide();
    //                    var template = $("#SmallPictureTemplate").html();
    //                    var html = new EJS({ text: template }).render({ data: res.d.PromotionModelList });
    //                    $('#shopPromlistDiv').append(html);
    //                }
    //                else {
    //                    $("#div_SmallPicture").hide();
    //                    $("#div_BigPicture").show();
    //                    var template = $("#BigPictureTemplate").html();
    //                    var html = new EJS({ text: template }).render({ data: res.d.PromotionModelList });
    //                    $('#div_BigPicture').append(html);
    //                    //$('#proList').append(html);
    //                }
    //            }
    //            loading = false;//加载结束
    //        },
    //        //showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
    //        //hideLoadingFun: function () { $('#loadmsg').html(''); }
    //    }, 1);
    //},
    promotionList: function () {//优惠活动、团购
        var postData = {
            MallID: $mid,
            ID: _sid
        };
        invokeAPI($SiteDomain_API + "Shop/GetPG_ByShop", postData, {
            successCallback: function (res) {
                //优惠 Start
                if (res.d.PModelList && res.d.PModelList.length > 0) {
                    var promoTemplate = $("#promoTemplate").html();
                    var html = new EJS({ text: promoTemplate }).render({ promoList: res.d.PModelList });
                    $('#shop_Promotion').html(html);
                    $("#shop_Promotion").show();
                    $("#promotion_title").show();
                }
                //优惠 End
                //活动 Start
                if (res.d.AModelList && res.d.AModelList.length > 0) {
                    var tempActivity = doT.template($('#Activity').html())
                    var html = tempActivity(res.d.AModelList);
                    $('#shop_Activity').html(html);
                    $("#shop_Activity").show();
                    $("#promotion_title").show();
                }
                //活动 End
                //团购 Start
                if (res.d.GModelList && res.d.GModelList.length > 0) {
                    var tuanTemplate = $("#tuanTemplate").html();
                    var html = new EJS({ text: tuanTemplate }).render({ tuanList: res.d.GModelList });
                    $('#shop_Tuan').html(html);
                    $("#shop_Tuan").show();
                    $("#promotion_title").show();
                }
                //团购 End
            },
        }, 1);
    },
    detailHref: function (id) {
        return $SiteDomain + $mid + '/promotion/detail?id=' + id;
    },
    getStatus: function (status) {//活动、优惠状态 (1:进行中；2：即将开始；3：已结束)
        if (status == 1) {
            return '进行中';
        } else if (status == 2) {
            return '即将开始';
        } else if (status == 3) {
            return '已结束';
        }
    },
    //排号
    getLineList: function (sidList) {
        setTimeout(function () {
            var postData = {
                MallID: $mid,
                ShopIDList: sidList
            };
            invokeAPI($SiteDomain_Catering_API + "Restaurant/GetLineStatusBatch", postData, {
                successCallback: function (res) {
                    if (res.d.IsQueue) {//该商场是否支持排号
                        var list = res.d.ShopQueueStatusList;
                        if (list != null) {
                            for (var i = 0; i < list.length; i++) {
                                var str = '';
                                var status = list[i].ShopQueueStatus;
                                switch (status) {
                                    case 0://排号状态:正常可领号
                                        var seatList = list[i].SeatModelList;
                                        var waitNum = 0;
                                        for (var j = 0; j < seatList.length; j++) {
                                            waitNum += seatList[j].WaitNum;
                                        }
                                        if (list[i].IsVipQueue) {
                                            //是开启了VIP通道                                           
                                            str = '<div class="que_item font14">'+
                                                '<div class="q_tit dis_flex"><i class="Sicon-time"></i><div>' +
                                                '<div class="f_color666" data-href="' + $SiteDomain_Catering + $mid + '/food/lineup?sid=' + list[i].ShopID + '">' +
                                                '<cite class="fc_default">' + waitNum + list[i].QueueUnit + '</cite>正在排队</div>' +
                                                '<a class="fc_default vipenter" href="javascript:;" data-href="' + $SiteDomain_Catering + $mid + '/food/viplineup?sid=' + list[i].ShopID + '">使用VIP排号，进入专属通道</a>' +
                                                '</div><div data-href="' + $SiteDomain_Catering + $mid + '/food/lineup?sid=' + list[i].ShopID + '">' +
                                                '<button class="takeque font14 fr" id="lineUp">领号</button></div></div></div>';

                                        } else {
                                            //str = '<div class="que_item font14" id="line" data-href="' + $SiteDomain_Catering + $mid + '/food/lineup?sid=' + list[i].ShopID + '">' +
                                            //    '<span class="q_tit"><i class="Sicon-time"></i>排号</span>' +
                                            //    '<span class="q_num"><em>' + waitNum + list[i].QueueUnit + '</em>正在排队</span>' +
                                            //    '<button class="takeque font14 fr" id="lineUp">领号</button></div>';

                                            str = '<div class="que_item font14">' +
                                               '<div class="q_tit dis_flex"><i class="Sicon-time"></i><div>' +
                                               '<div class="f_color666" data-href="' + $SiteDomain_Catering + $mid + '/food/lineup?sid=' + list[i].ShopID + '">' +
                                               '<cite class="fc_default">' + waitNum + list[i].QueueUnit + '</cite>正在排队'+
                                               '<button class="takeque font14 fr" id="lineUp">领号</button></div>' +                                               
                                               '</div></div></div>';
                                        }
                                        break;
                                    case 1://排号状态:线下取号
                                        str = '<div class="que_item font14">' +
                                            '<span class="q_tit"><i class="Sicon-time"></i>需要现场取号~</span></div>';
                                        break;
                                    case 2://排号状态:不用排队
                                        str = '<div class="que_item font14">' +
                                            '<span class="q_tit"><i class="Sicon-time"></i>当前不需要排队~</span></div>';
                                        break;
                                    case 3://排号状态:商户休息中
                                        str = '<div class="que_item font14">' +
                                            '<span class="q_tit"><i class="Sicon-time"></i>休息中~</span></div>';
                                        break;
                                    case 4://排号状态:暂停取号
                                        str = '<div class="que_item font14">' +
                                            '<span class="q_tit"><i class="Sicon-time"></i>暂停取号~</span></div>';
                                        break;
                                    case 5://排号状态:设备未联网
                                        str = '<div class="que_item font14">' +
                                            '<span class="q_tit"><i class="Sicon-time"></i>暂停取号~</span></div>';
                                        break;
                                }
                                $('#divLine').html(str);
                            }
                        }
                    }
                },
                errorCallback: function () { },
                showLoadingFun: function () { },
            })

        }, 100)
    },
    //预定
    getBookIdleList: function (sid) {
        setTimeout(function () {
            var date = new Date();
            var postData = {
                MallID: $mid,
                ShopIDs: [sid],
                Date: date.getFullYear() + "" + ("0" + (date.getMonth() + 1)).slice(-2) + ("0" + date.getDate()).slice(-2)
            };
            invokeAPI($SiteDomain_Catering_API + "Restaurant/Idle", postData, {
                successCallback: function (res) {
                    var str = '<div class="que_item seatcolor" data-href="' + $SiteDomain_Catering + $mid + '/food/book?sid=' + sid + '">' +
				 '<span class="q_tit"><i class="Sicon-seat"></i>订座</span>' +
				 '<span class="q_num">今日剩余<em>' + res.d + '桌</em></span>' +
				 '<button class="takeque font14 fr">预订</button>' +
			     '</div>'
                    $('#divBookIdle').html(str);
                },
                errorCallback: function () { },
                showLoadingFun: function () { },
            })

        }, 100)
    },
    //点菜
    getOrderDishesStatusList: function (sid) {
    setTimeout(function () {
        var postData = {
            MallID: $mid,
            ShopIDs: [sid]
        };
        invokeAPI($SiteDomain_Catering_API + "Restaurant/GetOrderDishesBatch", postData, {
            successCallback: function (res) {
                var data = res.d;
                var list = data.StatusList;
                if (!data.IsOrderDishes || !list[0].IsOrderDishes)
                    return;

                var str = '<div class="que_item ordercolor" data-href="' + list[0].Url + '">' +
'<span class="q_tit"><i class="Sicon-seat"></i>点菜</span>' +
'<button class="takeque font14 fr">点菜</button>' +
'</div>'
                $('#divOrderDishes').html(str);
            },
            errorCallback: function () { },
            showLoadingFun: function () { },
        })

    }, 100)
}
}

//**************************************************商户详情 end

//**************************************************评论 begin
//评论
//$('#btnComment').attr('data-href', $mid + '/Comment/Add?rid=' + _sid);
$('#btnComment').click(function () {
    //if (util.isNullOrEmpty($token)) {
    if (util.isNullOrEmpty(global.getToken())) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    }
    else {
        app.gotoPage($SiteDomain + $mid + '/Comment/Add?rid=' + _sid);
    }
})
//点击查看更多
$('#btnCommentList').click(function () {
    $('#btnCommentList').attr('data-href', $SiteDomain + $mid + '/Comment/List?rid=' + _sid);
})
//**************************************************评论 end

// 电影商户相关的事件 Start
$(".finfor .item").each(function () {
    if (!$(this).find("div").hasClass("con")) {
        $(this).find(".arrowtb").hide();
    } else {
        $(this).find(".arrowtb").show();
    }
});

//电影tap点击事件
$(document).on("click", "#posterlist li", function () {
    var i = "", r, u = 0, t = 1, f, n;
    var idx = $(this).index();
    var d = Math.abs(idx - 2) * $(this).width();
    if (idx > 2) {
        $(this).closest(".swiper-wrapper").css({ 'transform': 'translate3d(' + '-' + d + 'px,' + 0 + 'px,' + 0 + 'px)' });
    } else {
        $(this).closest(".swiper-wrapper").css({ 'transform': 'translate3d(' + d + 'px,' + 0 + 'px,' + 0 + 'px)' });
    }
    $(this).siblings().removeClass("swiper-slide-active");
    $(this).addClass("swiper-slide-active");
    $(".swiper-slide").each(function () {
        $(this).hasClass("swiper-slide-active") && (u = $(this).find("#movieid").val(), i = $(this).find("#movename").val(), r = $(this).find("#version").val())
    });
    $(".tab_menu li").each(function () {
        $(this).hasClass("isChecked") && (t = $(this).index() + 1)
    });
    f = r.split(",");
    n = "";
    $.each(f, function (t, i) {
        i != "" && (n += '<strong class="cinema_score">' + i + "<\/strong>")
    });
    $(".cinema_title").html("<xm>" + i + "<\/xm>" + n);
    lib.showLoading();
    appcinema.movielist(u, t);
});

$(".tab_menu li").on("click", function () {
    if ($(this).hasClass("isChecked")) {
        return;
    }
    else {
        $(this).siblings().removeClass("isChecked");
        $(this).addClass("isChecked");
    }

    var movieid = 0;
    $(".swiper-slide").each(function () {
        if ($(this).hasClass("swiper-slide-active")) {
            movieid = $(this).find("#movieid").val();
        }
    })
    var time = $(this).index() + 1;
    var $target;
    appcinema.movielist(movieid, time);

});
$("#needCard").on("click", function () {
    $.Zebra_Dialog('', {
        'source': { 'inline': $('.customer_pop2').html() },
        'buttons': ['确认'],
        'custom_class': 'customer_alert',
        'show_close_button': false,
    });
});
$(".arrowtb").click(function () {
    $(this).parent().parent().find(".con").toggle();
    $(this).toggleClass("rotate");
});
Array.prototype.unique2 = function () {
    var n = {}, r = []; //n为hash表，r为临时数组
    for (var i = 0; i < this.length; i++) //遍历当前数组
    {
        if (!n[this[i]["id"]]) //如果hash表中没有当前项
        {
            n[this[i]["id"]] = true; //存入hash表
            r.push(this[i]); //把当前数组的当前项push到临时数组里面
        }
    }
    return r;
}
function chooseseat(url) {
    if (!util.isNullOrEmpty(url)) {
        app.gotoPage(url);
    }
}

var appcinema = {
    cinemadetail: function () {
        appcinema.posterlist();

    },
    //获取电影优惠信息
    movieActivity: function () {
        var postData = {
            MallID: $mid,
            ShopID: _sid
        };
        invokeAPI($SiteDomain_Movie_API + "Movie/GetMovieActivityInfo", postData, {
            successCallback: function (res) {
                var data = res.d;
                if (data && data.length > 0) {
                    $(".finfor").show();
                    for (var i = 0; i < data.length; i++) {
                        if (data[i].ActivityType == 1) {
                            $("#nuser").text(data[i].ActivityName);
                            //$("#ntime").text("活动时间" + data[i].ActivityStartTime + "—" + data[i].ActivityEndTime);
                            $("#ntime").text("活动时间：" + data[i].ActivityTimeDesc);
                            $("#nact").show();
                        }
                        else if (data[i].ActivityType == 2) {
                            $("#discount").text(data[i].ActivityName);
                            var danwei = data[i].DiscountType == 1 ? "单" : "张";
                            $("#total").text("剩余：" + data[i].DicountNumber + danwei);
                            $("#discounttime").text("活动时间：" + data[i].ActivityTimeDesc);
                            $("#udiscount .con").append("<p>前" + data[i].DiscountCount + danwei + "可享    剩余：" + data[i].DicountNumber + danwei + "</p>");
                            if (data[i].DiscountType == 1) {
                                $("#udiscount .con").append("<p>我本日可享受：" + data[i].UserDayDiscount + "/" + data[i].DayDiscount + "单</p>");
                                $("#udiscount .con").append("<p>我本月可享受：" + data[i].UserMonthDiscount + "/" + data[i].MonthDiscount + "单</p>");
                            } else {
                                $("#udiscount .con").append("<p>我本次可享受：" + data[i].DiscountNumber + "/" + data[i].SingleDiscountNumber + "张</p>");
                            }
                            $("#udiscount").show();
                        }

                    }
                }
            },
            errorCallback: function (res) {
                if (res.Code == 320) { app.gotoPage($LoginUrl); return false; }
            },
            showLoadingFun: function (res) { },
            hideLoadingFun: function (res) { }
        }, 1);
    },
    //获取排片计划（某天某电影）
    movielist: function (movieid, time) {
        var newTime = new Date(NowTime);
        switch (time) {
            case 1:
                break;
            case 2:
                newTime.setHours(NowTime.getHours() + 24);
                break;
            case 3:
                newTime.setHours(NowTime.getHours() + 48);
                break;
        }
        var postData = {
            mallID: $mid,
            shopId: _sid,
            cinemaID: CinemaID,
            filmId: movieid,
            dt: newTime
        }
        invokeAPI($SiteDomain_Movie_API + "Movie/GetMoviePlayList", postData, {
            successCallback: function (res) {
                var data = res.d;
                $(".tab_container").html("<div class=\"tab_content\" id=\"today\"></div><div class=\"tab_content\" id=\"tomorrow\"></div><div class=\"tab_content\" id=\"aftertomorrow\"></div>")
                $("#today").empty();
                $("#tomorrow").empty();
                $("#aftertomorrow").empty();
                if (data && data.length > 0) {
                    var shopname = $("#shopName").text();
                    var mn = $(".cinema_title xm").text();
                    var stdate = $(".isChecked").find("span").text();
                    var img = $(".swiper-slide-active #img").val();
                    var fid = $(".swiper-slide-active #movieid").val();
                    var tel = "";
                    if ($("#tel").attr("href") != undefined) {
                        tel = $("#tel").attr("href").replace("tel:", "");
                    }
                    data = data.reverse();
                    for (var i = 0; i < data.length; i++) {
                        var showDate = data[i].ShowDate + " " + data[i].FShowTime + ":00";
                        //var st = new Date(showDate);
                        var s1 = showDate.replace(/[-: ]/g, ',').split(',');
                        var st = new Date(s1[0], s1[1] - 1, s1[2], s1[3], s1[4], s1[5]);
                        var et = new Date(st);
                        et.setMinutes(et.getMinutes() + parseInt(data[i].Duration));
                        var iclass = 0;
                        var $list;
                        if (st.getHours() >= 6 && st.getHours() < 12) {
                            iclass = 1;
                            $list = $("#today");
                        }
                        else if (st.getHours() >= 12 && st.getHours() < 18) {
                            iclass = 2;
                            $list = $("#tomorrow");
                        }
                        else {
                            iclass = 3;
                            $list = $("#aftertomorrow");
                        }
                        var istr = "<i class=\"filmstate" + iclass + "\"></i>";
                        if (!($list.find(".filmstate" + iclass + "").length > 0)) {
                            $list.append(istr);
                        }
                        var url = "";
                        if (IsStateType == 2) {
                            url = $SiteDomain_Movie_WebSite + $mid + "/MovieV2/SelectSeat?sid=" + _sid + "&showId=" + data[i].ShowId + "&sn=" + encodeURIComponent(shopname) + "&mn=" + encodeURIComponent(mn) + "&l=" + data[i].Language + "&v=" + data[i].Dimensional + "&wk=" + st.getDay() + "&stdate=" + stdate + "&st=" + (("0" + st.getHours()).slice(-2) + ":" + ("0" + st.getMinutes()).slice(-2)) + "&img=" + encodeURIComponent(img) + "&sr=" + data[i].HallName + "&fid=" + fid + "&showtime=" + encodeURIComponent(showDate) + "&tel=" + tel + "&price=" + data[i].UserPrice + "&inrf=1";
                        }
                        var str = "<a class=\"item chooseseats\" onclick=\"chooseseat('" + url + "')\">" +
                           "<div class=\"tab_time\">" +
                               "<span class=\"start_time\">" + ("0" + st.getHours()).slice(-2) + ":" + ("0" + st.getMinutes()).slice(-2) + "</span>" +
                               "<span class=\"end_time\">" + ("0" + et.getHours()).slice(-2) + ":" + ("0" + et.getMinutes()).slice(-2)
                               + "散场</span>"
                           + "</div>"
                           + "<div class=\"tab_stage\">" +
                               "<span class=\"m_type font16\">" + data[i].Language + "/" + data[i].Dimensional + "</span>" +
                               "<span class=\"m_stage\">" + data[i].HallName + "</span>" +
                           "</div>" +
                           "<div class=\"tab_money\">" +
                               "<span class=\"price\">￥" + data[i].UserPrice + "</span>" +
                               "<span class=\"discount_price font18\">￥" + data[i].UserPrice + "</span>" +
                           "</div></a>";
                        $(".filmstate" + iclass + "").after(str);
                    }
                }
                else {
                    $(".tab_container").html("<p class=\"font14 norecord\">暂无数据</p>");
                }
            },
        }, 1);
    },
    //获取某日海报
    posterlist: function () {
        var postData = {
            cinemaID: CinemaID,
            mallID: $mid,
            shopId: _sid
        }
        invokeAPI($SiteDomain_Movie_API + "Movie/GetCinemaMoviePosterList", postData, {
            successCallback: function (res) {
                if (res.d) {
                    posterInit(res.d);
                }
                else {
                    $(".tab_container").html("<p class=\"font14 norecord\">暂无数据</p>");
                }
            },
        }, 1);
    },
    NeedCard: function () { //是否有卡等级限制
        if (IsNeedCard) {
            $("#needCard").show();
        }
    }
}

function posterInit(photolist) {
    if (photolist.length == 0) {
        lib.hideLoading();
        return;
    }
    $(".cinema_recommend").show();
    for (var i = 0; i < photolist.length; i++) {
        //var pimg = photolist[i]["picture"].replace("http://i1.mallcoo.cn", "").replace("https://i1.mallcoo.cn", "");
        //var posterimg = util.formatImgUrl(pimg, 140, 180, 1, 100, pimg.split(',')[1], 1);
        //var posterimg = photolist[i]["Picture"].replace("http:", "").replace("https:","");

        var posterimg = photolist[i]["Picture"];
        if (window.location.protocol == "https:") {
            //因为安卓微信中用"https"开头无法显示
            if (!$IsFromMp) {
                posterimg = posterimg.replace("http://", "https://");
            }
        }
        $("#posterlist").append("<li class=\"swiper-slide\"><img src=\"" + posterimg + "\" alt=\"\" /><input type=\"hidden\" id=\"movieid\" value=\"" + photolist[i]["FilmId"] + "\"/><input type=\"hidden\" id=\"movename\" value=\"" + photolist[i]["FilmName"] + "\"/><input type=\"hidden\" id=\"version\" value=\"" + photolist[i]["Dimensional"] + "\"/><input type=\"hidden\" id=\"img\" value=\"" + photolist[i]["Picture"] + "\"/></li>");

    }
    var movename = "";
    var version;
    var movieid = 0;
    var swiper = new Swiper('.swiper-container', {
        pagination: '.swiper-pagination',
        slidesPerView: 5,
        centeredSlides: true,
        paginationClickable: true,
        initialSlide: 2,
        onSlideChangeEnd: function (swiper) {
            var time = 1;
            $(".swiper-slide").each(function () {
                if ($(this).hasClass("swiper-slide-active")) {
                    movieid = $(this).find("#movieid").val();
                    movename = $(this).find("#movename").val();
                    version = $(this).find("#version").val();
                }
            })
            $(".tab_menu li").each(function () {
                if ($(this).hasClass("isChecked")) {
                    time = $(this).index() + 1;
                }
            })

            var versions = version.split(',');
            var versionStr = "";
            $.each(versions, function (index, item) {
                if (item != "") {
                    versionStr += "<strong class=\"cinema_score\">" + item + "</strong>";
                }
            });
            $(".cinema_title").html("<xm>" + movename + "</xm>" + versionStr);
            lib.showLoading();
            appcinema.movielist(movieid, time);
        }

    });

    $(".swiper-slide").each(function () {
        if ($(this).hasClass("swiper-slide-active")) {
            movieid = $(this).find("#movieid").val();
            movename = $(this).find("#movename").val();
            version = $(this).find("#version").val();
        }
    })
    var versions = version.split(',');
    var versionStr = "";
    $.each(versions, function (index, item) {
        if (item != "") {
            versionStr += "<strong class=\"cinema_score\">" + item + "</strong>";
        }
    });
    $(".cinema_title").html("<xm>" + movename + "</xm>" + versionStr);

    appcinema.movielist(movieid, 1);


}
// 电影商户相关的事件 End
