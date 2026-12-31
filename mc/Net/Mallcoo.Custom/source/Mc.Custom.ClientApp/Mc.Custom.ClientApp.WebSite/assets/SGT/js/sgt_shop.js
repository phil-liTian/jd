
var pageIndex = 1, pageSize = 12;
var over = false; //所有数据
var loading = false; //加载状态
var deviceLandscape = document.body.clientWidth > $DeviceLandscapeWidth ? true : false;

var page = {
    floorid: null,
    categoryid: 0,
    sgtShop:2,
    init: function (type) {
        var _this = this;
        _this.sgtShop = type;
        
        if ( deviceLandscape ) {//横屏
           pageSize = 4
        } else {
           pageSize = 5;
        }


        $(".searchbox input").click(function () {
            $(".mask").show();
            $(".pop_keypanel").show();
            $("#searchShopKey").val("");
            $(".pop_keypanel .cancel").click(function () {
                $(".pop_keypanel").hide();
                $(".mask").hide();
                $("#searchShopKey").val("");
                _this.getList(_this.sgtShop);
            })
        })

        $('#numbers a').click(function () {
            var key = $("#searchShopKey").val();
            key = key + $(this).text();
            $("#searchShopKey").val(key);

            over = false;
            pageIndex = 1;
            _this.getList(_this.sgtShop);

            $(".pop_keypanel").hide();
            $(".mask").hide();
        })

        //划过块遮罩
        $(document).delegate('.shoplist .item a', 'mouseenter', function () {
            var wh = $(this).outerWidth();
            var ht=$(this).outerHeight();
            $(this).find(".hovermask").show().css({ width: wh, minHeight: ht });
        });
        $(document).delegate('.shoplist .item a', 'mouseleave', function () {
            $(this).find(".hovermask").hide();
        });

        $('#alphabet a').click(function () {
            var key = $("#searchShopKey").val();
            key = key + $(this).text();
            $("#searchShopKey").val(key);

            over = false;
            pageIndex = 1;
            _this.getList(_this.sgtShop);

            $(".pop_keypanel").hide();
            $(".mask").hide();
        })

        $('#pageNumber a').click(function () {
            if (loading) {
                return false;
            }
            if ($(this).data('val') == -1 && pageIndex > 1) {
                over = false;
                pageIndex--;
            } else if ($(this).data('val') == 1) {
                if (over) {
                    return false;
                }
                if(pageIndex == $('#pageNum').data('val')){
                    return false;
                }
                pageIndex++;
            } else {
                $("#searchShopKey").val("");
                page.floorid = null;
                page.categoryid = 0;
                $("#allCategory").addClass('cur').siblings('a').removeClass('cur');
                over = false;
                pageIndex = 1;
            }
            _this.getList(_this.sgtShop);
        })

        $('#leftFloor').delegate('a', 'click', function () {
            console.log('leftFloor = ' + $(this).text());
            if ($(this).hasClass('cur')) return;
            $(this).addClass('cur').siblings('a').removeClass('cur');
            _this.floorid = $(this).data('val');
            pageIndex = 1;
            over = false; //所有数据
            _this.getList(_this.sgtShop);
            page.translatelist($('#leftFloor'),54,4);
        })

        $('#leftMenu').delegate('a', 'click', function () {
            if ($(this).hasClass('cur')) return;
            $(this).addClass('cur').siblings('a').removeClass('cur');
            _this.categoryid = $(this).data('val');
            if(_this.categoryid == 0){
                $('#searchShopKey').val("");
            }
            pageIndex = 1;
            over = false; //所有数据
            _this.getList(_this.sgtShop);
            page.translatelist($('#leftMenu'),50,3);
        })
        
        //点击排号弹框
        $(document).delegate('#numicon', 'click', function () {
            $(".mask").show();
            $(".codepop").show();
            $(".codetxt").text('扫一扫立即手机排号');

            var sid = $(this).data('sid');
            var url = "https://www.baidu.com/?sid=" + sid;
            var qrurl = $SiteDomain_Home_WebSite + $mid + "/service/CreateQrCode?code=" + encodeURIComponent(url) + "&w=209&h=209";
            $('#qrcode').attr('src', qrurl);

            $(".codepop .cancel").click(function () {
                $(".codepop").hide();
                $(".mask").hide();
            })
        });
        $(document).delegate('#hereicon', 'click', function () {
            //$(".mask").show();
            //$(".codepop").show();
            //$(".codetxt").text('扫一扫立即手机导航');
            var sid = $(this).data('sid');
            var fid = $(this).data('fid');
            if(util.isNullOrEmpty(fid)){
                fid = "";
            }
            var url = $SiteDomain + $mid + "/SGT/Floor?shopid=" + sid + "&fid=" + fid;
            //var qrurl = $SiteDomain_Home_WebSite + $mid + "/service/CreateQrCode?code=" + encodeURIComponent(url) + "&w=209&h=209";
            //$('#qrcode').attr('src', qrurl);

            app.gotoPage(url);

            //$(".codepop .cancel").click(function () {
            //    $(".codepop").hide();
            //    $(".mask").hide();
            //})
        });
        $(document).delegate('#goDetail', 'click', function () {
            $(".mask").show();
            $(".codepop").show();
            $(".codetxt").text('扫一扫到详情');
            var sid = $(this).data('sid');
            var fid = $(this).data('fid');
            if (util.isNullOrEmpty(fid)) {
                fid = "";
            }
            var url = "https://m.mallcoo.cn/a/home/" + $mid + "/shop/detail?id=" + sid;
            var qrurl = $SiteDomain_Home_WebSite + $mid + "/service/CreateQrCode?code=" + encodeURIComponent(url) + "&w=209&h=209";
            $('#qrcode').attr('src', qrurl); 
            $(".codepop .cancel").click(function () {
                $(".codepop").hide();
                $(".mask").hide();
            })
        })
    },
    caculateHeight: function ($_obj, mb, n) {
        var _h = $_obj.find('a').outerHeight() + mb;
        var h = _h * n - mb;
        $_obj.css({ 'height': h + 'px', 'overflow': 'hidden' });
    },
    translatelist:function($_obj,mb,n) {
        var $this = $_obj.find('.cur');
        var len = $_obj.find('a').length;
        var blockH = $this.outerHeight() + mb;
        var currentIdx = $this.index();
        var lastTop = blockH * n;
        var transY;

        if (currentIdx == 0 || currentIdx == len - 1) return;

        if ($this.position().top == 0) {
            transY = - (currentIdx - 1) * blockH;
        } else if ($this.position().top == lastTop) {
            transY = - (currentIdx + 1 - n) * blockH;
        }

        $_obj.find('.inner').css({ '-webkit-transform': 'translate3D(0,' + transY + 'px,0)', 'transform': 'translate3D(0,' + transY + 'px,0)', '-webkit-transition': 'all .3s', 'transition': 'all .3s' })
    },
    getList: function (type) {
        var _this = this;
        if(type == 2){
            _this.getShopList();
        }else if(type == 3){
            _this.getCateShopList();
        }
    },
    getMallFloor: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_API + 'SGT/GetFloor', postData, {
            successCallback: function (res) {
                if (res.d) {
                    var str = doT.template($('#left_floor').html())(res.d);
                    $('#leftFloor').html(str);
                    //page.caculateHeight($('#leftFloor'), 54, 5);
                 
                }

            },
            errorCallback: function (err) {

            }
        });
    },
    getMallCategory: function () {
        var _this = this;
        var postData = {
            MallID: $mid
        }
        invokeAPI($SiteDomain_API + 'SGT/GetMallCategoryList', postData, {
            successCallback: function (res) {
                if (res.d) {
                    console.log(res.d);
                    var str = doT.template($('#left_menu').html())(res.d);
                    $('#leftMenu').html(str);
                    page.caculateHeight($('#leftMenu'),50,4);
                }
            },
            errorCallback: function (err) {

            }
        });
    },
    getMallCateCategory: function () {
        var _this = this;
        var postData = {
            MallID: $mid,
            IsFoodCategory: true
        }
        invokeAPI($SiteDomain_Catering_API + 'Restaurant/GetListMallCategory', postData, {
            successCallback: function (res) {
                if (res.d) {
                    console.log(res.d);
                    var str = doT.template($('#left_menu').html())(res.d.List);
                    $('#leftMenu').html(str);
                    page.caculateHeight($('#leftMenu'), 50, 4);
                }

            },
            errorCallback: function (err) {

            }
        });
    },
    getShopList: function () {
        var _this = this;
        if (over || loading) {
            return false;
        }

        // 加载中
        loading = true;
        var postData = {
            MallID: $mid,
            CategoryID: _this.categoryid,
            FloorID: _this.floorid,
            Key: $("#searchShopKey").val().toLowerCase(),
            pageIndex: pageIndex,
            pageSize: pageSize,
        }
        //invokeAPI($SiteDomain_Home_API + 'shop/GetList', postData, {
        invokeAPI($SiteDomain_API + 'SGT/GetMallShopList', postData, {
            successCallback: function (res) {
                $(".nodata").hide();

                if (res.d) {
                    $('#pageNum').text(pageIndex + '/' + res.d.PageCount);
                    $('#pageNum').attr('data-val', res.d.PageCount);


                    if (res.d.PageCount <= 1) {
                        $(".fixedpagebtns").hide();
                        $("#pageNum").hide();
                    } else {
                        $(".fixedpagebtns").show();
                        $("#pageNum").show();
                    }
                    $("#upPage").removeAttr('disabled');
                    $("#nextPage").removeAttr('disabled');
                    if(pageIndex == 1){
                        $("#upPage").attr('disabled', 'disabled');
                    } else if(pageIndex == res.d.PageCount) {
                        $("#nextPage").attr('disabled', 'disabled');
                    }


                    // 加载结束
                    loading = false;

                    var Data = res.d;
                    // 最后一页
                    if (Data != null && Data.ShopList != null) {
                        if (Data.ShopList.length < pageSize) {
                            over = true;
                            if (pageIndex != 1 && Data.ShopList.length == 0) {
                                //$("#loadmsg").show();
                                return;
                            }
                        }
                    } else {
                        over = true;
                        $(".nodata").show();
                        return;
                    }
                    var liststr = '';
                    if (Data != null && Data.ShopList != null && Data.ShopList.length > 0) {
                        var listhtml = doT.template($('#shop_list').html());
                        liststr = listhtml(Data.ShopList);
                    } else {
                        $(".nodata").show();
                    }
                    $('#shopList').html(liststr);

                }
            },
            errorCallback: function (err) {
                // 加载结束
                loading = false;
                $(".nodata").show();
                $(".fixedpagebtns").hide();
                $("#pageNum").hide();
                //$('.searlist').html("");
            }
        });
    },
    getCateShopList: function () {
        var _this = this;
        if (over || loading) {
            return false;
        }

        // 加载中
        loading = true;
        var postData = {
            MallID: $mid,
            SubCategoryID: _this.categoryid,
            FloorID: _this.floorid,
            Key: $("#searchShopKey").val().toLowerCase(),
            pageIndex: pageIndex,
            pageSize: pageSize,
        }
        invokeAPI($SiteDomain_API + 'SGT/GetMallCateShopList', postData, {
            successCallback: function (res) {
                $(".nodata").hide();
                if (res.d) {
                    $('#pageNum').text(pageIndex + '/' + res.d.PageCount);
                    $('#pageNum').attr('data-val', res.d.PageCount);

                    if (res.d.PageCount <= 1) {
                        $(".fixedpagebtns").hide();
                        $("#pageNum").hide();
                    } else {
                        $(".fixedpagebtns").show();
                        $("#pageNum").show();
                    }
                    $("#upPage").removeAttr('disabled');
                    $("#nextPage").removeAttr('disabled');
                    if (pageIndex == 1) {
                        $("#upPage").attr('disabled', 'disabled');
                    } else if (pageIndex == res.d.PageCount) {
                        $("#nextPage").attr('disabled', 'disabled');
                    }
                    // 加载结束
                    loading = false;

                    var Data = res.d;
                    // 最后一页
                    if (Data != null && Data.ShopList != null) {
                        if (Data.ShopList.length < pageSize) {
                            over = true;
                            if (pageIndex != 1 && Data.ShopList.length == 0) {
                                //$("#loadmsg").show();
                                return;
                            }
                        }
                    } else {
                        over = true;
                        $(".nodata").show();
                        return;
                    }
                    var liststr = '';
                    if (Data != null && Data.ShopList != null && Data.ShopList.length > 0) {
                        var listhtml = doT.template($('#shop_list').html());
                        liststr = listhtml(Data.ShopList);
                    } else {
                        $(".nodata").show();
                    }
                    $('#shopList').html(liststr);

                }
            },
            errorCallback: function (err) {
                // 加载结束
                loading = false;
                $(".nodata").show();
                $(".fixedpagebtns").hide();
                $("#pageNum").hide();
                //$('.searlist').html("");
            }
        });
    },
    gotoMenuPage: function (url) {
        app.gotoPage(url);
    }
}