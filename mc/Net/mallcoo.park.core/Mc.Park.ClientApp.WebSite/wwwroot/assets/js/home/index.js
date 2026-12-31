var platenum = "";
var pagejs = function () {
    var config = null;
    var first = true;
    var isShowCardBind = false; //true:开启引导绑车，false：没有开启
    var isBindCar = false;//true:绑定车辆，false：没有绑定车辆
    var carListData = [];//已绑定车辆对象数组
    var parkidlist = [];
    var parknamelist = {};
    var hasFee = false;
    //如果在APP中已经打开过一次的话，就不要再打开了，就在当前页跳转
    var isNewPage = true;//为了兼容APP中跳转设置的参数，目前只有首页用到 

    var switchPark = function (pid) {
        try {
            lib.showLoading();
            var postData = {
                pid: pid
            };
            $.ajax({
                type: "POST",
                url: CreateWholeUrl("/home/SwitchPark"),
                data: postData,
                dataType: "json",
                success: function (res) {
                    lib.hideLoading();
                    if (res.success) {
                        if (res.uid == 0) {
                            $(".logged").show();
                            $(".carconfig").hide();
                            $("#btnLogin").show();
                        } else {
                            $(".logged").hide();
                            $(".carconfig").show();
                            $("#btnLogin").hide();
                        }
                        config = JSON.parse(res.config);
                        var carlist = JSON.parse(res.carlist);
                        var parkdata = JSON.parse(res.parkdata);
                        isShowCardBind = ((parkdata != null && parkdata.IsShowCarBindGuide != "" && parkdata.IsShowCarBindGuide != null) ? parkdata.IsShowCarBindGuide : false);
                        //console.log(carlist);
                        if (carlist != null && carlist.m == 1 && carlist.d != null && carlist.d.length > 0) {
                            //显示控件
                            $(".logged").hide();
                            $(".carconfig").show();
                            $("#btnLogin").hide();

                            var html = '';
                            var list = carlist.d;
                            carListData = list;
                            //if (config != null && config.d != null) {
                            //如果不支持免密时，前面的标志全部都是亮的。
                            //如果支持免密，只显示进场的车辆
                            if (config.d.AuthChannels != null && config.d.AuthChannels.length > 0 && config.d.IsSupportNoPwdPay) {
                                for (var i = 0; i < list.length; i++) {
                                    if (list[i].CarStatus == 1) {//只显示进场的车辆
                                        html += '<div class="item item1 dis_flex js-list" data-id="' + list[i].PlateNo + '">';
                                        html += '<div class="box_flex">';
                                        html += '<span class="mark marr10"><i class="Sicon-payfee"></i></span>';
                                        html += '<label class="font18">' + list[i].PlateNo + '</label>';
                                        //是否显示车位号
                                        if (showParkLocation(parkdata)) {
                                            html += '<div class="f_color999 font14 carportnum" style="display:none">车位号：<div class="car_position"> <span class="gotoCarSpace" data-goto="' + parkdata.CarLocationUrl + '" data-plateno=""><em class="f-blue"></em><svg class="icon icon-ass"><use xlink:href="#icon-ass"></use></svg></span></div></div>';
                                        }
                                        html += '</div>';
                                        html += '<div class="arbox">';
                                        html += '<i class="arrow-R"></i>';
                                        html += '</div>';
                                        html += '</div>';
                                    }
                                }
                            }
                            else {
                                //不支持则显示所有的
                                for (var i = 0; i < list.length; i++) {
                                    html += '<div class="item item1 dis_flex js-list" data-id="' + list[i].PlateNo + '">';
                                    html += '<div class="box_flex">';
                                    html += '<span class="mark marr10"><i class="Sicon-payfee"></i></span>';
                                    html += '<label class="font18">' + list[i].PlateNo + '</label>';
                                    //是否显示车位号--因为不支持免密，所以不需要显示
                                    if (showParkLocation(parkdata)) {
                                        html += '<div class="f_color999 font14 carportnum" style="display:none">车位号：<div class="car_position"> <span class="gotoCarSpace" data-goto="' + parkdata.CarLocationUrl + '" data-plateno=""><em class="f-blue"></em><svg class="icon icon-ass"><use xlink:href="#icon-ass"></use></svg></span></div></div>';
                                    }
                                    html += '</div>';
                                    html += '<div class="arbox">';
                                    html += '<i class="arrow-R"></i>';
                                    html += '</div>';
                                    html += '</div>';
                                }
                            }
                            if (html != "") {
                                $(".js-other").show();
                            }
                            $("#carlist").html(html);
                            //支付方式描述说明
                            if (config.d.AuthChannels != null && config.d.IsSupportNoPwdPay) {
                                var authdesc = "";
                                var prefix = '<p class="f_color999 mart10 font14">开启';
                                var suffix = '无感停车车辆可直接开车出场，已绑定车辆将优先抵扣商场会员权益</p>'
                                //$.each(config.d.AuthChannels, function (i, v) {
                                //    if (v == 1) {
                                //        authdesc += '<p class="f_color999 mart10 font14">开启 <img src="' + $SiteDomain + '/assets/images/alipayicon.png" width="18px"> 支付宝无感停车车辆可直接开车出场，已绑定车辆将优先抵扣商场会员权益</p>';
                                //    }
                                //    else if (v == 2) {
                                //        authdesc += '<p class="f_color999 mart10 font14">开启 <img src="' + $SiteDomain + '/assets/images/weixinico.png" width="18px"> 微信无感停车车辆可直接开车出场，已绑定车辆将优先抵扣商场会员权益</p>';
                                //    }
                                //    else if (v == 4) {
                                //        authdesc += '<p class="f_color999 mart10 font14">开启<span class="bgIcon" style="background: url(' + $SiteDomain + '/assets/images/icon-bank.png) no-repeat 0 0;  background-size: 100% auto;background-position: 0 -82px;"></span>招行无感停车车辆可直接开车出场，已绑定车辆将优先抵扣商场会员权益</p>';
                                //    } 
                                //})
                                $.each(config.d.AuthChannels, function (i, v) {
                                    if (v == 1) {
                                        authdesc += '<img style="margin:0 3px;" src="' + $SiteDomain + '/assets/images/alipayicon.png" width="18px">';
                                    }
                                    else if (v == 2 || v == 7) {
                                        authdesc += '<img style="margin:0 3px;" src="' + $SiteDomain + '/assets/images/weixinico.png" width="18px">';
                                    }
                                    else if (v == 4) {
                                        authdesc += '<span class="bgIcon" style="background: url(' + $SiteDomain + '/assets/images/icon-bank.png) no-repeat 0 0;  background-size: 100% auto;background-position: 0 -82px;"></span>';
                                    }
                                    else if (v == 6) {
                                        authdesc += '<span class="bgIcon" style="background: url(' + $SiteDomain + '/assets/images/jdpay.png) no-repeat 0 0;  background-size:auto 100%;"></span>';
                                    }
                                })
                                if (authdesc != '') {
                                    authdesc = prefix + authdesc + suffix;
                                }
                                $(".carconfig").append(authdesc);
                            }

                            getCarLocation(parkdata, pid, list);

                            GaPageInit("Bind Vehicle plate payment", "绑定车辆缴费");//ga插码
                        } else {
                            //没有绑定车牌时，显示键盘
                            $(".logged").show();
                            $(".carconfig").hide();
                            $(".js-other").hide();

                            GaPageInit("Unbounded Vehicle plate payment", "未绑定车辆缴费");//ga插码
                        }
                        //历史车牌;
                        var data = JSON.parse(res.data);
                        if (data != null && data.m == 1 && data.d != null && data.d.PlateNoList != null && data.d.PlateNoList.length > 0) {
                            var html = '';
                            var list = data.d.PlateNoList;
                            for (var i = 0; i < list.length; i++) {
                                if (i < 3) {
                                    html += '<span class="plateNos">' + list[i] + '</span>';
                                } else {
                                    break;
                                }
                            }
                            html += '<span class="del"><i class="Sicon-recycle"></i></span>';
                            $(".phistory").html(html);
                        }
                        else {
                            $(".phistory").empty();
                        }
                        //车牌头
                        //logo
                        if (data != null && data.d != null && data.d.DefaultProvince != null && data.d.DefaultProvince != "") {
                            $("#plate-input div:first").text(data.d.DefaultProvince);
                            $.form.checkFirst(data.d.DefaultProvince)
                        }
                        if (parkdata != null && parkdata.ParkIndexLogo != "" && parkdata.ParkIndexLogo != null) {
                            readimg();
                            //窗口变化时实时读取上传图片的宽度大小
                            $(window).resize(function () {
                                readimg();
                            })
                            function readimg() {
                                var img = new Image();
                                img.src = parkdata.ParkIndexLogo.indexOf("http:") > -1 ? parkdata.ParkIndexLogo : util.formatImgUrl(parkdata.ParkIndexLogo, 750, 240, 3, 80, "_raw");
                                img.onload = function () {
                                    var imgscale = (img.height) / (img.width);
                                    var wh = $("body").width();
                                    var ht = wh * imgscale;
                                    var $IndexLogo = $("#ParkIndexLogo");
                                    $IndexLogo.css({ background: "url('" + img.src + "') no-repeat 0 0", backgroundSize: "100% auto", height: ht });
                                    if (parkdata.ParkIndexLogoHref != "" && parkdata.ParkIndexLogoHref != null) {
                                        $IndexLogo.attr("data-goto", (parkdata.ParkIndexLogoHref.indexOf("http:") > -1 || parkdata.ParkIndexLogoHref.indexOf("https:") > -1) ? parkdata.ParkIndexLogoHref : "https://" + parkdata.ParkIndexLogoHref);
                                    }
                                }
                            }
                        }
                        else {
                            readimg();
                            //窗口变化时实时读取上传图片的宽度大小
                            $(window).resize(function () {
                                readimg();
                            })
                            function readimg() {
                                var img = new Image();
                                img.src = $SiteDomain + "assets/images/logo_default.png";
                                img.onload = function () {
                                    var imgscale = (img.height) / (img.width);
                                    var wh = $("body").width();
                                    var ht = wh * imgscale;
                                    var $IndexLogo = $("#ParkIndexLogo");
                                    $IndexLogo.css({ background: "url('" + img.src + "') no-repeat 0 0", backgroundSize: "100% auto", height: ht });
                                    if (parkdata.ParkIndexLogoHref != "" && parkdata.ParkIndexLogoHref != null) {
                                        $IndexLogo.attr("data-goto", (parkdata.ParkIndexLogoHref.indexOf("http:") > -1 || parkdata.ParkIndexLogoHref.indexOf("https:") > -1) ? parkdata.ParkIndexLogoHref : "https://" + parkdata.ParkIndexLogoHref);
                                    }
                                }
                            }
                            //$("#ParkIndexLogo").attr("style", "");
                        }
                        //if (res.logo == "" || res.logo == null || res.logo == "http://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg") {
                        //    $("#ParkIndexLogo").attr("style", "");
                        //}
                        //else {
                        //    $("#ParkIndexLogo").css({ background: "url('" + res.logo + "') no-repeat center", height: "170px", backgroundSize: "100% auto" });
                        //}
                    }
                    else {
                        //没有绑定车牌时，显示键盘
                        $(".logged").show();
                        $(".carconfig").hide();
                        $(".js-other").hide();
                    }

                    if (first) {
                        if ($(".carconfig").css("display") != "none" && $("#carlist .item").length == 0) {
                            $(".js-other").click();
                        }
                        first = false;
                    }
                },
                error: function (e) {

                }
            });
        } catch (e) {
        }
    }

    var postLocation = function (postData, plateNo) {
        invokeAPI($SiteDomain_API + "Park/GetCarLocationNotCheck", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null && res.d.length > 0) {

                    var data = res.d[0];
                    if (data.SpaceNo != null && data.SpaceNo != "") {
                        $(".js-list[data-id=" + plateNo + "]").find(".carportnum em").text(toNullTrim(data.FloorName) + " " + toNullTrim(data.Area) + " " + toNullTrim(data.SpaceNo));
                        $(".js-list[data-id=" + plateNo + "]").find(".carportnum span").attr("data-plateno", plateNo);
                        $(".js-list[data-id=" + plateNo + "]").find(".carportnum").show();
                        $(".js-list[data-id=" + plateNo + "]").find(".carportnum span").attr("data-MapAreaID", data.MapAreaID);
                        $(".js-list[data-id=" + plateNo + "]").find(".carportnum span").attr("data-FloorID", data.FloorID);
                    }
                }
            },
            errorCallback: function (res) {
            }
        }, 1);
    }
    //获取车位号
    var getCarLocation = function (parkdata, pid, carList) {
        //var spaceNos = [];
        if (showParkLocation(parkdata)) {
            //console.log(carList);
            if (carList != null) {
                for (var i = 0; i < carList.length; i++) {

                    var postData = {
                        MallID: $mid,
                        ParkID: pid,
                        PlateNo: carList[i].PlateNo,
                        pageIndex: 1,
                        pageSize: 5
                    };
                    postLocation(postData, carList[i].PlateNo);
                }
            }
        }
    }

    //判断指定车牌plateNO是否绑定
    var isBindCarNo = function (listArray, plateNo) {
        var isBind = false;
        var arrayList = listArray || [];
        for (var i = 0; i < arrayList.length; i++) {
            if (arrayList[i] != "" && arrayList[i].PlateNo == plateNo) {
                isBind = true;
                break;
            }
        }
        return isBind;
    }

    function Pop_Open(className) {
        var name = className || "";
        if (name == "") { return; }
        $(".mask").show();
        $("." + name).show();
    }

    function dialogFix() {
        $(".ZebraDialog").addClass("ZebraDialog_normal");
        $(".ZebraDialog_Title").addClass("ZebraDialog_Title_normal");
        $(".conbox .con").addClass("con_normal");
    }

    function CallTel(str, title, tel) {
        ui_ctrl.mcConfirm(str, title, function () {
            var telList = tel;
            if (telList.indexOf(',') !== -1) {
                telList = telList.split(',')[0];
            }
            if ($IsFromApp) {
                appNative.device.phoneCall(telList);
            } else {
                window.location.href = 'tel:' + telList;
            }
            CallTel(str, title, tel);
        }, "拨打客服电话");
        $(".ZebraDialog_Button_1").remove();
        $(".ZebraDialog_ButtonsOuter").addClass("ZebraDialog_ButtonsOuter_normal");
        $(".ZebraDialog_Button_0").addClass("max95");
        dialogFix();
    }

    function InterfaceStatus(parkid) {
        var postDataI = {
            MallID: $mid,
            parkid: parkid
        };
        invokeAPI($SiteDomain_API + "Park/GetInterfaceStatus", postDataI, {
            successCallback: function (res) {
                console.log(res);
                if (res != null && res.d != null && res.d.isNormal) {
                    return;
                }
                var title = "暂无法提供停车缴费服务";
                var str = "请至停车场现场缴费，或咨询商场服务台。<br/><div style='color:#999;font-size:14px;margin-top:15px;'>(停车场缴费接口异常)</div>";
                if (res != null && res.d != null && res.d.parkTel != null && res.d.parkTel != "") {
                    CallTel(str, title, res.d.parkTel);
                } else {
                    ui_ctrl.mcConfirm(str, title);
                    $(".ZebraDialog_Button_1,.ZebraDialog_Button_0").hide();
                    dialogFix();
                }

            },
            errorCallback: function (res) {

            }
        }, 1);
    }

    var handle = function (parklist) {

        //专门给10570定制跳转
        if ($mid == 10570) {
            //var url = CreateWholeUrl("/find/findcar?pid=" + $(".pselectval").attr("data-id"));
            //newGoToPage(url, true);
            var url = "https://park.mixcapp.com/a/park/10033";
            location.href = url;
            return;
        }
        //初始化查费按钮
        $("#paybtn").show();
        $("#paybtn_dis").hide();

        if (!$IsLogin) {
            $(".logged").show();
            $(".carconfig").hide();
        } else {
            $(".logged").hide();
            $(".carconfig").show();
            $("#btnLogin").hide();
        }

        //缴费说明
        $(document).on("click", ".js-desc", function (e) {
            e.stopPropagation();
            var url = CreateWholeUrl("/home/FeeDetails?pid=" + $(".pselectval").attr("data-id"));
            newGoToPage(url, true);
        });

        //为其他车辆缴费
        $(document).on("click", ".js-other", function () {
            //显示其他键盘
            $(".logged").fadeIn(500);
            $(".carconfig").hide();
        });

        if (parklist != null && parklist.m == 1 && parklist.d != null && parklist.d.length > 1) {
            var html = '';
            var list = parklist.d;
            for (var i = 0; i < list.length; i++) {
                html += '<option value="' + list[i].ID + '">' + list[i].ParkName + '</option>';
                parkidlist.push(list[i].ID);
                parknamelist[list[i].ID] = (list[i].ParkName);
            }
            $("#pselect").html(html);

            //选择停车场
            $('#pselect').mobiscroll().select({
                headerText: '停车场选择',
                theme: 'ios',
                display: 'bottom',
                lang: "zh",
                onSet: function () {
                    var text = $(".pname input").val();
                    $(".pselectval").text(text);
                    $("#pselect option").each(function (index, obj) {
                        if ($(obj).html() == text) {
                            $(".pselectval").attr("data-id", $(obj).val());
                        }
                    });

                    //switchPark($(".pselectval").attr("data-id"));

                    var url = CreateWholeUrl("/home/index?pid=" + $(".pselectval").attr("data-id"));
                    newGoToPage(url);


                    //加载按钮
                    //parkDetail();
                    //menu.parkDetail($(".pselectval").attr("data-id"), 6);
                }
            });
        } else {
            if (parklist != null && parklist.m == 1 && parklist.d != null && parklist.d.length == 1) {
                var list = parklist.d;
                for (var i = 0; i < list.length; i++) {
                    parkidlist.push(list[i].ID);
                }
            }
            $("#pselect").empty();
            $(".pselectval").addClass("noafter");//去掉小箭头
        }

        InterfaceStatus($(".pselectval").attr("data-id"));

        //切换到该车场上
        switchPark($(".pselectval").attr("data-id"));

        //清空车牌号
        $(document).on("click", ".phistory .del", function () {
            $(".phistory").empty();
            var postData = {
                MallID: $mid,
                ParkID: $(".pselectval").attr("data-id"),
                OpenId: util.getCookie("_openId"),
            };
            invokeAPI($SiteDomain_API + "ParkFee/DelCommonPlateList", postData, {
                successCallback: function (res) {
                    if (res != null && res.d != null) {

                    }
                },
                errorCallback: function (res) {

                }
            }, 1);
        });

        $(document).on("click", ".wrap", function () {
            platenum = "";
            var isDisabled = false;
            $(".weui-flex__item").each(function (index, obj) {
                platenum += $(obj).html();
                if ($(obj).html() == "" && index < 7) {
                    isDisabled = true;
                }
            });
            if (isDisabled) {
                $("#paybtn").addClass("disabled");
                return;
            }
            if (platenum.length == 7 || platenum.length == 8) {
                $("#paybtn").removeClass("disabled");
            } else {
                $("#paybtn").addClass("disabled");
            }
            if ($mid == 10570) {
                $("#paybtn").addClass("disabled");
            }
        });
        //登录
        $("#btnLogin").click(function () {
            if ($mid <= 10000) {
                if (_type == 1 || _type == 2) {
                    appNative.user.login(window.location.href);
                } else {
                    newGoToPage(getLoginParam("车场首页"));
                }
            }
            else {
                newGoToPage(getLoginParam("车场首页"));
            }
        });

        $(document).on("click", ".phistory .plateNos", function () {
            var txt = $(this).html().replace(" ", "");
            setCarParkPlateNo(txt);
        });

        $(document).on("click", ".js-list", function (e) {
            var $item = $(this);
            //lib.showLoading();

            //var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + $(".pselectval").attr("data-id") + "&plate=" + $item.attr("data-id") + "&barcode=");
            //newGoToPage(url);
            GoToFee($(".pselectval").attr("data-id"), $item.attr("data-id"));
        });

        //查缴停车费
        $(document).on("click", "#paybtn", function () {
            if ($mid == 10570) {
                return;
            }
            var $this = $(this)
            if ($.trim($.form.plate) == "" || $this.hasClass("disabled")) {
                return;
            }

            var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + $(".pselectval").attr("data-id") + "&plate=" + platenum + "&barcode=");

            var bindurl = CreateWholeUrl("/BindCar/BindCarManage?pid=" + $(".pselectval").attr("data-id"));

            var bindcarurl = CreateWholeUrl("/BindCar/AddBindCar?plate=" + platenum);

            //if (!$IsLogin) {
            //    //newGoToPage(url);
            //    //以前是直接跳转，现在是轮询查费后再跳转到相应的车场
            //    GoToFee($(".pselectval").attr("data-id"), platenum);
            //}
            //else {
            console.log(config);
            if (isShowCardBind && (!$IsLogin || !(carListData.length > 0 && isBindCarNo(carListData, platenum))) && (config != null && config.d != null)) {
                //是否开启无感停车 && $.inArray(2, config.d.AuthChannels) > -1
                if (config.d.IsSupportNoPwdPay) {
                    //var txt = "";
                    //$.each(config.d.AuthChannels, function (i, v) {
                    //    if (v == 1) {
                    //        txt = "<li>权益抵扣后剩余金额再通过支付宝代扣</li>";
                    //    }
                    //    else if (v == 2) {
                    //        txt = "<li>权益抵扣后剩余金额再通过微信代扣</li>";
                    //    }
                    //});

                    //var str = "<div class='wgtcpop'><img src='" + $SiteDomain + "assets/images/wgtcpic_1130.png' width='50%' class='pic'/>" +
                    //    "<ul class='list mart20'><li>开启无感停车，车辆开至闸机处自动缴费快速出场</li>" +
                    //    "<li>无感停车优先使用商场权益 抵扣停费，让您得优惠</li>" +
                    //    txt +
                    //    "</ul></div>";

                    var str = "<div class='wgtcpop'>" +
                        "<ul class='list'><li><span>畅享优惠：</span><span class='val'>优先使用商场停车优惠</span></li>" +
                        "<li><span>极速离场：</span><span class='val'>自动结算 出场无停留</span></li>" +
                        "<li><span>安全支付：</span><span class='val icon'>微信支付保障安全</span></li>" +
                        "</ul></div>";
                    var title = "<div class='wgtcpop'><img src='" + $SiteDomain + "assets/images/wgtcpic_1130.png' width='100%' class='pic'/>";

                    ui_ctrl.mcConfirm(str, title, function () { newGoToPage(bindcarurl, true); }, "立即开启", function () {
                        //以前是直接跳转，现在是轮询查费后再跳转到相应的车场
                        GoToFee($(".pselectval").attr("data-id"), platenum);

                    }, "继续缴费");
                    //$(".alertBoxPop .ZebraDialog_Title").attr("style", "display:none!important;" + ($(".alertBoxPop .ZebraDialog_Title").attr("style") || ""));
                }
                else {
                    //以前是直接跳转，现在是轮询查费后再跳转到相应的车场
                    GoToFee($(".pselectval").attr("data-id"), platenum);

                }
            } else {
                //以前是直接跳转，现在是轮询查费后再跳转到相应的车场
                GoToFee($(".pselectval").attr("data-id"), platenum);

            }
            //}
        });

        $(document).on("click", ".gotoCarSpace", function () {
            var url = $(this).data("goto");
            //zh_test
            //url = "http://www.baidu.com?plateNo={0}";
            if (url != null && url != "") {
                //lib.showLoading(); 
                url = url.replace("{0}", $(this).data("plateno"))
                newGoToPage(url, true);
            } else {
                //修改默认情况
                //var url = "http://map.m.mallcoo.cn/10025/shop/p0#parkfn=findcar&maid=" + $(this).data("MapAreaID") + "&fid=" + $(this).data("FloorID") + "&plateNo=" + encodeURIComponent($(this).data("plateno")) + "";
                //newGoToPage(url, true);
            }
            return false;
        });

        $(document).on("click", "#ParkIndexLogo", function (e) {
            e.stopPropagation();
            var url = $(this).data("goto");
            if (url != null && url != "") {
                window.location.replace(url);
            }
            return false;
        });

        $(document).on("click", "#giveup", function (e) {
            $(".mask").hide();
            $(".p_searpop2").hide();
        });

        $(document).on("click", "#cancel", function (e) {
            var $item = $("#cancel");
            if ($item.hasClass("disabled")) {
                return false;
            }
            $item.addClass("disabled");
            clearInterval(Interval);
            var hasFeeChangeInterval = setInterval(function () {
                if (!isSeach) {
                    clearInterval(hasFeeChangeInterval);
                    hasFee = false;
                    delayParkID = "";
                    firstID = "";
                    curParkID = "";
                    isSeach = false;
                    parkCount = 0;
                    curCount = 1;
                    Interval = null
                    $(".mask").hide();
                    $(".p_searpop1").hide();
                    $item.removeClass("disabled");
                }
            }, 100);
        });

        $(document).on("click", "#retry", function (e) {
            var url = CreateWholeUrl("/home/index?pid=" + $(".pselectval").attr("data-id"));
            newGoToPage(url);
        });

        //加载按钮
        //parkDetail();
        menu.parkDetail($(".pselectval").attr("data-id"), 6);
    }


    //var editBtn = function (res) {
    //    $("#homeMenu").empty();
    //    var btnName = "";
    //    var btnUrl = "";
    //    var btnIcon = "";
    //    var ParkBtnList = res.d.ParkingButtonList;
    //    if (ParkBtnList.length > 0) {
    //        var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
    //        if (btnurldata != null && btnurldata.length > 0) {
    //            console.log(btnurldata);
    //            for (var i = 0; i < ParkBtnList.length; i++) {
    //                if (ParkBtnList[i].IsUsed) {
    //                    btnUrl = ParkBtnList[i].ButtonUrl;
    //                    btnName = ParkBtnList[i].ButtonShowName;
    //                    var imgUrl = util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw');
    //                    var highUrl = "";
    //                    console.log(imgUrl, ParkBtnList[i].ParkingButtonType, i);
    //                    //替换默认图标
    //                    switch (imgUrl) {
    //                        case "http://i1.mallcoo.cn//mc/52tau209-c28f-44c9-9685-13d7e94ad73b_50x50_3_0_0.png"://车辆管理
    //                            highUrl = "http://i1.mallcoo.cn/mc/52z6ead1-d950-402a-afd5-df9a9d4d5a6d_50x50_0_0_0.png";
    //                            imgUrl = "http://i1.mallcoo.cn//mc/5cz1h12d-5035-46a6-bccd-678d34ba3ee9_500x1_3_0_0.png";
    //                            break;
    //                        case "http://i1.mallcoo.cn//mc/59q8x6e4-2d57-4b57-aa8f-2695c3ed900d_50x50_3_0_0.png"://缴费
    //                            highUrl = "http://i1.mallcoo.cn/mc/59z2e810-8e7f-4f9c-85e0-b97ee60c891d_50x50_0_0_0.png";
    //                            imgUrl = "http://i1.mallcoo.cn//mc/5fz1ha40-57ad-40d9-86ab-f922d5fb029b_500x1_3_0_0.png";
    //                            break;
    //                        //case "http://i1.mallcoo.cn/mc/52tau209-c28f-44c9-9685-13d7e94ad73b_50x50_0_0_0.png"://自定义链接，自定义链接没有默认图片
    //                        //    imgUrl = "http://i1.mallcoo.cn/mc/51zae834-74dc-4d68-be80-4529683e790a_50x50_0_0_0.png";
    //                        //    break;
    //                        case "http://i1.mallcoo.cn/mc/5aq8x08d-b559-4060-b6a2-8b472d49c865_50x50_0_0_0.png"://寻车
    //                            highUrl = "http://i1.mallcoo.cn//mc/52zfed82-3a87-45c8-ba8c-28cf62e580a9_80x80_3_0_0.png";
    //                            imgUrl = "http://i1.mallcoo.cn//mc/5dzdh7b3-44ea-4888-b734-93890e01918e_500x1_3_0_0.png";
    //                            break;
    //                        case "http://i1.mallcoo.cn//mc/58q6x641-bac2-495b-b418-1d004b980637_50x50_3_0_0.png"://记车位
    //                            highUrl = "http://i1.mallcoo.cn//mc/58z9e5f3-4479-41f2-b0a3-a235bfd9c459_80x80_3_0_0.png";
    //                            imgUrl = "http://i1.mallcoo.cn//mc/57z2hb08-9a09-45ab-be5b-17cc3d29c258_500x1_3_0_0.png";
    //                            break;
    //                        default:
    //                            //当作缴费记录
    //                            imgUrl = "http://i1.mallcoo.cn//mc/5bz3h33a-f257-4adf-bc68-4b4f4443039f_500x1_3_0_0.png";
    //                            highUrl = "http://i1.mallcoo.cn//mc/52z6h6a5-e111-4b05-8ff8-069c5680ff67_500x1_3_0_0.png";
    //                            break;
    //                    }
    //                    //btnIcon = '<i style="background-image:url(' + imgUrl + ');"></i>'

    //                    var imgUrlCurrent = ParkBtnList[i].ParkingButtonType == 1 ? highUrl : imgUrl;
    //                    var css = ParkBtnList[i].ParkingButtonType == 1 ? "cur" : "";
    //                    var html = '<li class="footer_href ' + css + '" data-href="' + btnUrl + '">';
    //                    html += '<svg class="icon icon-picon' + (i + 1) + '"><use xmlns:xlink="http://www.w3.org/1999/xlink" xlink:href="#icon-picon' + (i + 1) + '"></use></svg>';
    //                    html += '<i style="display:none;background-image:url(' + imgUrlCurrent + ');"></i>';
    //                    html += '<p class="tit">' + btnName + '</p>';
    //                    html += '</li>';
    //                    //$(".clearfixed").append('<li class="footer_href" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
    //                    $("#homeMenu").append(html);
    //                }
    //            }
    //        }
    //    }
    //}
    //var editBtn = function (res) {
    //    $("#homeMenu").empty();
    //    var btnName = "";
    //    var btnUrl = "";
    //    var btnIcon = "";
    //    var ParkBtnList = res.d.ParkingButtonList;
    //    if (ParkBtnList.length > 0) {
    //        var btnurldata = ParkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
    //        if (btnurldata != null && btnurldata.length > 0) {
    //            for (var i = 0; i < ParkBtnList.length; i++) {
    //                btnUrl = ParkBtnList[i].ButtonUrl;
    //                btnName = ParkBtnList[i].ButtonShowName;
    //                console.log("ParkingButtonType=" + ParkBtnList[i].ParkingButtonType + "   icon=" + ParkBtnList[i].ButtonIcon);
    //                var defIcon = buttonFunctionArray[ParkBtnList[i].ParkingButtonType];
    //                if (defIcon == ParkBtnList[i].ButtonIcon) {
    //                    btnIcon = '<svg class="icon icon-picon' + ParkBtnList[i].ParkingButtonType + '"><use xlink:href="#icon-picon' + ParkBtnList[i].ParkingButtonType + '"></use></svg>';
    //                }
    //                else {
    //                    btnIcon = '<svg class="icon icon-picon' + ParkBtnList[i].ParkingButtonType + '"><use xlink:href="#icon-picon' + ParkBtnList[i].ParkingButtonType + '"></use></svg>';
    //                    btnIcon = '<i style="background-image:url(' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>';
    //                }

    //                //btnIcon = '<i style="background-image:url(' + util.formatImgUrl(ParkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>'

    //                if (ParkBtnList[i].IsUsed) {
    //                    $("#homeMenu").append('<li class="footer_href' + (i == 0 ? " cur" : "") + '" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
    //                }
    //            }
    //        }
    //    }
    //}
    //var parkDetail = function () {
    //    var postData = {
    //        ParkID: $(".pselectval").attr("data-id")
    //    };

    //    invokeAPI($SiteDomain_API + "Park/ParkDetail", postData, {
    //        successCallback: function (res) {
    //            if (res != null && res.d != null) {
    //                editBtn(res);
    //            }
    //        },
    //        errorCallback: function (res) {

    //        }
    //    }, 1);
    //}

    var showParkLocation = function (data) {
        //zh_test
        //return true;
        return (data != null && data.IsShowParkLocation);
    }

    ////按钮type 对应默认icon
    //var buttonFunctionArray = [];
    //buttonFunctionArray["0"] = "mc/59/q8/x6/e4-2d57-4b57-aa8f-2695c3ed900d.png";
    //buttonFunctionArray["2"] = "mc/5a/q8/x0/8d-b559-4060-b6a2-8b472d49c865.png";
    //buttonFunctionArray["1"] = "mc/58/q6/x6/41-bac2-495b-b418-1d004b980637.png";
    //buttonFunctionArray["4"] = "mc/52/ta/u2/09-c28f-44c9-9685-13d7e94ad73b.png";
    //buttonFunctionArray["3"] = "mc/35/ca/b8/7c-dd16-4cca-8890-1d3f12ccd7f8.jpg";
    //buttonFunctionArray["5"] = "";
    //buttonFunctionArray["6"] = "";

    return {
        init: function (parklist) {
            try {
                getLightUID(addUuidInfo);
                // CheckMCOpenID();
            } catch (e) {
            }
            handle(parklist);
            //Pop_Open("p_searpop2");
        }
    }

    function ChangeDom(curParkName, curCount, Count) {
        $(".js_pop_parkName").html("正在查询：" + curParkName);
        $(".js_park_nowcount").html(curCount);
        $(".js_park_count").html(Count);
        var per = curCount * 100 / Count;
        $(".js_park_per").css({ width: per + "%" });
    }

    function parkVisit(curpid, plate) {
        var curParkName = parknamelist[curpid] || "";
        if (curParkName != "") {
            ChangeDom(curParkName, curCount, parkCount);
        }
        if ($(".p_searpop1").css("display") == "none") {
            Pop_Open("p_searpop1");
        }
        GetParkFee(curpid, plate);

    }
    var delayParkID = "";
    var firstID = "";
    var firstMessage = "";
    var curParkID = "";
    var isSeach = false;
    var parkCount = 0;
    var curCount = 1;
    var Interval = null
    function GoToFee(curpid, plate) {
        parkCount = (parkidlist == null ? 1 : parkidlist.length);//无车场列表或者只有一个车场时候直接跳转
        curCount = 1;
        curParkID = 0;
        firstID = curpid;
        //platenum = plate;
        if (parkCount == 1) {
            $("#paybtn").hide();
            $("#paybtn_dis").show();
            var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + curpid + "&plate=" + plate + "&barcode=");
            newGoToPage(url, isNewPage);
            setTimeout(function () {
                $("#paybtn").show();
                $("#paybtn_dis").hide();
            }, 500);
            return;
        }
        else {
            parkVisit(firstID, plate);//首次
            Interval = setInterval(function () {
                if (!hasFee && !isSeach) {
                    if (firstID == parkidlist[curParkID]) {
                        curParkID++;
                    }
                    if (curCount > parkCount) {
                        clearInterval(Interval);
                        if (delayParkID != undefined && delayParkID != "") {//有超时的park时候
                            var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + delayParkID + "&plate=" + plate + "&barcode=");
                            newGoToPage(url, isNewPage);
                            return true;
                        }
                        var curParkName = parknamelist[firstID] || "";
                        hasFee = false;
                        delayParkID = "";
                        firstID = "";
                        curParkID = "";
                        isSeach = false;
                        parkCount = 0;
                        curCount = 1;
                        Interval = null
                        $(".mask").hide();
                        $(".p_searpop1").hide();
                        $("#cancel").removeClass("disabled");
                        var msg = (firstMessage == "" ? "查询结果：未查询到该车牌的停车信息" : firstMessage);
                        if (msg.indexOf("查询结果：") == -1) {
                            msg = "查询结果：" + msg;
                        }
                        var url = CreateWholeUrl("/Error/Error?pid=" + firstID + "&msg=") + curParkName + msg;
                        newGoToPage(url);
                        return
                    }
                    parkVisit(parkidlist[curParkID], plate);
                }
                if (hasFee) {
                    clearInterval(Interval);
                    var nowParkID = (curCount == 2 ? firstID : parkidlist[curParkID - 1]);
                    $(".mask").hide();
                    $(".p_searpop1").hide();
                    $("#cancel").removeClass("disabled");
                    hasFee = false;
                    delayParkID = "";
                    firstID = "";
                    curParkID = "";
                    isSeach = false;
                    parkCount = 0;
                    curCount = 1;
                    Interval = null
                    var url = CreateWholeUrl("/ParkFee/FeeDetails?pid=" + nowParkID + "&plate=" + encodeURIComponent(plate) + "&barcode=");
                    newGoToPage(url, true);
                    return;
                }
            }, 100);
        }
    }

    //根据优惠金额查询费用
    function GetParkFee(parkid, plate) {
        isSeach = true;
        var postData = {
            MallID: $mid,
            ParkID: parkid,
            UID: 0,
            PlateNo: plate != null ? decodeURIComponent(plate) : "",
            Barcode: "",
            FreeMinutes: 0,
            FreeAmount: 0
        };


        invokeAPI($SiteDomain_API + "ParkFee/GetParkFeeV3", postData, {
            timeout: 5000,//5秒超时
            successCallback: function (res) {
                console.log("返回结果")
                hasFee = true;
                delayParkID = "";
                isSeach = false;
                if (parkid != firstID) {
                    curParkID++;
                }
                curCount++;
            },
            errorCallback: function (res) {
                console.log(res);
                if (curCount == 1) {
                    var content = decodeURIComponent(res.e || "");
                    var temp = content.replace(/<\/?.+?>/g, "");
                    var message = temp.replace(/ /g, "");
                    firstMessage = message;
                }
                if (res.statusText == 'timeout') {
                    if (delayParkID != undefined && delayParkID != "") {
                        delayParkID = parkid;
                    }
                }
                //车场特殊错误弹窗处理
                if (res.m == 1157) {
                    //没查到结果
                    hasFee = false;
                }

                if (res.m == 1129) {
                    //有未付的订单
                    hasFee = true;
                }

                isSeach = false;
                if (parkid != firstID) {
                    curParkID++;
                }
                curCount++;
                //hasFee = false;
                //查询无反映
                //Pop_Open("p_searpop2");
            },
            showLoadingFun: function () {
                lib.showLoading();
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            },
            async: true
        }, 1);
    }

}();
function toNullTrim(v) {
    return v == null ? "" : v;
}
