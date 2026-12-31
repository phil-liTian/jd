function VipBottomMenu(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var getCurPageItem = function () {
        return Edit.getCurPageItem();
    }
    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    var reflashLeft = function () {
        return Edit.reflashLeft();
    }
    // 编辑 divVipBottomMenu
    var editPageItem = function () {
        var pageItem = this.Data;
        var leftBtnBGColor = pageItem.LeftBtnBGColor;
        var leftBtnFontColor = pageItem.LeftBtnFontColor;
        var btnBGColor = pageItem.BtnBGColor;
        var btnFontColor = pageItem.BtnFontColor;
        var bottomColor = pageItem.BottomColor;
        //$('#divVipBottomMenu .colorpicker-component,#divVipBottomMenu .fontcolor').colorpicker({
        //    format: 'rgba'
        //});
        //if (leftBtnBGColor == "") {
        //    leftBtnBGColor=
        //}


        pageItem.LeftBtnBGColor = leftBtnBGColor;
        pageItem.LeftBtnFontColor = leftBtnFontColor;
        pageItem.BtnBGColor = btnBGColor;
        pageItem.BtnFontColor = btnFontColor;
        pageItem.BottomColor = bottomColor;
        // (右)按钮背景色
        if (pageItem.BtnBGColor == null || pageItem.BtnBGColor == "" || pageItem.BtnBGColor == "rgba(0,0,0,1)") {
            pageItem.BtnBGColor = "";
        }
        $("#divVipBottomMenu #BtnBGColor").val(pageItem.BtnBGColor);
        $("#divVipBottomMenu [name='BtnBGColor']").siblings('.coner-color').css("background-color", pageItem.BtnBGColor);
        //（右）按钮文字颜色
        if (pageItem.BtnFontColor == null || pageItem.BtnFontColor == "" || pageItem.BtnFontColor == "rgba(0,0,0,1)") {
            pageItem.BtnFontColor = "";
        }
        $("#divVipBottomMenu #BtnFontColor").val(pageItem.BtnFontColor);
        $("#divVipBottomMenu [name='BtnFontColor']").siblings('.coner-color').css("background-color", pageItem.BtnFontColor);
        // 底色
        if (pageItem.BottomColor == null || pageItem.BottomColor == "" || pageItem.BottomColor == "rgba(0,0,0,1)") {
            pageItem.BottomColor = "";
        }
        $("#divVipBottomMenu #BottomColor").val(pageItem.BottomColor);
        $("#divVipBottomMenu [name='BottomColor']").siblings('.coner-color').css("background-color", pageItem.BottomColor);

        if (pageItem.CardStyle == 0 || pageItem.CardStyle == 1) {
            pageItem.CardStyle = 1;
            // 左按钮背景色
            if (pageItem.LeftBtnBGColor == null || pageItem.LeftBtnBGColor == "" || pageItem.LeftBtnBGColor == "rgba(0,0,0,1)") {
                pageItem.LeftBtnBGColor = "";
            }
            $("#divVipBottomMenu #LeftBtnBGColor").val(pageItem.LeftBtnBGColor);
            $("#divVipBottomMenu [name='LeftBtnBGColor']").siblings('.coner-color').css("background-color", pageItem.LeftBtnBGColor);
            //左按钮文字颜色
            if (pageItem.LeftBtnFontColor == null || pageItem.LeftBtnFontColor == "" || pageItem.LeftBtnFontColor == "rgba(0,0,0,1)") {
                pageItem.LeftBtnFontColor = "";
            }
            $("#divVipBottomMenu #LeftBtnFontColor").val(pageItem.LeftBtnFontColor);
            $("#divVipBottomMenu [name='LeftBtnFontColor']").siblings('.coner-color').css("background-color", pageItem.LeftBtnFontColor);
            // 兑换按钮图片
            if (pageItem.ExchangeBtnImg == null || pageItem.ExchangeBtnImg == "") {
                pageItem.ExchangeBtnImg = "";
            }
            var $img = $("#divVipBottomMenu #img_ExchangeBtnImg");
            $img.closest(".row").find(".tmpl-exchange-photo").val(pageItem.ExchangeBtnImg);
            var photoSrc = (pageItem.ExchangeBtnImg != null && pageItem.ExchangeBtnImg != "") ? MpTools.getImgFullSrc(pageItem.ExchangeBtnImg) : App.FullDefaultSrc;
            $("#divVipBottomMenu").find("#img_ExchangeBtnImg").attr("src", photoSrc);

            //$(".dd-vipbottommenu").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempcardbottom1.png");

            $("#divVipBottomMenu .photo-display").show();

            $(".spleftbtncolor").show();
        } else {

            //$(".dd-vipbottommenu").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempcardbottom2.jpg");
            pageItem.LeftBtnFontColor = "";
            pageItem.LeftBtnFontColor = "";
            $(".cardmemberstyle1").hide();

            $(".spleftbtncolor").hide();
        }
        MpTools.selectRadio("CardStyle", pageItem.CardStyle);

        // 分享按钮图片
        if (pageItem.ShareBtnImg == null || pageItem.ShareBtnImg == "") {
            // 默认图片
            pageItem.ShareBtnImg = "";
        }
        var $img = $("#divVipBottomMenu #img_ShareBtnImg");
        $img.closest(".row").find(".tmpl-sharebtn-photo").val(pageItem.ShareBtnImg);
        var photoSrc = (pageItem.ShareBtnImg != null && pageItem.ShareBtnImg != "") ? MpTools.getImgFullSrc(pageItem.ShareBtnImg) : App.FullDefaultSrc;
        $("#divVipBottomMenu").find("#img_ShareBtnImg").attr("src", photoSrc);
        $("#divVipBottomMenu .photo-display").show();

        // 分享海报图片
        if (pageItem.ShareImg == null || pageItem.ShareImg == "") {
            // 默认图片
            pageItem.ShareImg = "";
        }
        var $img = $("#divVipBottomMenu #img_ShareImg");
        $img.closest(".row").find(".tmpl-shareimg-photo").val(pageItem.ShareImg);
        var photoSrc = (pageItem.ShareImg != null && pageItem.ShareImg != "") ? MpTools.getImgFullSrc(pageItem.ShareImg) : App.FullDefaultSrc;
        $("#divVipBottomMenu").find("#img_ShareImg").attr("src", photoSrc);
        $("#divVipBottomMenu .photo-display").show();
        // 分享内容
        $("#divVipBottomMenu #ShareContent").val(pageItem.ShareContent);
    };
    // 必填项
    var valid = function () {
        var pageItem = this.Data;
        //if (pageItem.ShareBtnImg == "") {
        //    App.showTips("请上传分享按钮图片");
        //    Edit.editFunction(null, pageItem._pageItemIndex);
        //    return false;
        //}
        //if (pageItem.CardStyle == 1) {
        //    //卡样1
        //    if (pageItem.ExchangeBtnImg == "") {
        //        App.showTips("请上传兑换按钮图片");
        //        Edit.editFunction(null, pageItem._pageItemIndex);
        //        return false;
        //    }
        //} else {
        //    //卡样2
        //}
        //if (pageItem.ShareImg == "") {
        //    App.showTips("请上传分享海报图片");
        //    Edit.editFunction(null, pageItem._pageItemIndex);
        //    return false;
        //}
        return true;
    };
    // 值变更
    var buttonValueChange = function () {
        // 卡样式选择变更
        $("#divVipBottomMenu [name='CardStyle']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.CardStyle = $("#divVipBottomMenu [name='CardStyle']:checked").val();
            if (curPageItem.CardStyle == 2) {
                curPageItem.LeftBtnBGColor = "";
                curPageItem.LeftBtnFontColor = "";
                //curPageItem.ExchangeBtnImg = "";
                curPageItem.BtnBGColor = "#625686";
                curPageItem.BtnFontColor = "#E3C092";
                curPageItem.BottomColor = "#202020";
                $("#divVipBottomMenu #LeftBtnBGColor").val(curPageItem.LeftBtnBGColor);
                $("#divVipBottomMenu [name='LeftBtnBGColor']").siblings('.coner-color').css("background-color", curPageItem.LeftBtnBGColor);
                $("#divVipBottomMenu #LeftBtnFontColor").val(curPageItem.LeftBtnFontColor);
                $("#divVipBottomMenu [name='LeftBtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.LeftBtnFontColor);
                $("#divVipBottomMenu #BtnBGColor").val(curPageItem.BtnBGColor);
                $("#divVipBottomMenu [name='BtnBGColor']").siblings('.coner-color').css("background-color", curPageItem.BtnBGColor);
                $("#divVipBottomMenu #BtnFontColor").val(curPageItem.BtnFontColor);
                $("#divVipBottomMenu [name='BtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.BtnFontColor);
                $("#divVipBottomMenu #BottomColor").val(curPageItem.BottomColor);
                $("#divVipBottomMenu [name='BottomColor']").siblings('.coner-color').css("background-color", curPageItem.BottomColor);

                $(".cardmemberstyle1").hide();
                $(".spleftbtncolor").hide();

            } else {
                curPageItem.LeftBtnBGColor = "#242225";
                curPageItem.LeftBtnFontColor = "#E3C092";
                curPageItem.BtnBGColor = "#FFC798";
                curPageItem.BtnFontColor = "#000000";
                curPageItem.BottomColor = "#FFFFFF";
                $("#divVipBottomMenu #LeftBtnBGColor").val(curPageItem.LeftBtnBGColor);
                $("#divVipBottomMenu [name='LeftBtnBGColor']").siblings('.coner-color').css("background-color", curPageItem.LeftBtnBGColor);
                $("#divVipBottomMenu #LeftBtnFontColor").val(curPageItem.LeftBtnFontColor);
                $("#divVipBottomMenu [name='LeftBtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.LeftBtnFontColor);
                $("#divVipBottomMenu #BtnBGColor").val(curPageItem.BtnBGColor);
                $("#divVipBottomMenu [name='BtnBGColor']").siblings('.coner-color').css("background-color", curPageItem.BtnBGColor);
                $("#divVipBottomMenu #BtnFontColor").val(curPageItem.BtnFontColor);
                $("#divVipBottomMenu [name='BtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.BtnFontColor);
                $("#divVipBottomMenu #BottomColor").val(curPageItem.BottomColor);
                $("#divVipBottomMenu [name='BottomColor']").siblings('.coner-color').css("background-color", curPageItem.BottomColor);


                //$(".dd-vipbottommenu").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempcardbottom1.png");

                $(".cardmemberstyle1").show();
                $(".spleftbtncolor").show();

            }
            renderLeftTemp()
        });
        // 左按钮颜色
        $("#divVipBottomMenu [name='LeftBtnBGColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.LeftBtnBGColor = $("#divVipBottomMenu [name='LeftBtnBGColor']").val();
            $("#divVipBottomMenu [name='LeftBtnBGColor']").siblings('.coner-color').css("background-color", curPageItem.LeftBtnBGColor);
            renderLeftTemp()
        });
        // 左按钮文字颜色
        $("#divVipBottomMenu [name='LeftBtnFontColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.LeftBtnFontColor = $("#divVipBottomMenu [name='LeftBtnFontColor']").val();
            $("#divVipBottomMenu [name='LeftBtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.LeftBtnFontColor);
            renderLeftTemp()
        });
        // （右）按钮颜色
        $("#divVipBottomMenu [name='BtnBGColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.BtnBGColor = $("#divVipBottomMenu [name='BtnBGColor']").val();
            $("#divVipBottomMenu [name='BtnBGColor']").siblings('.coner-color').css("background-color", curPageItem.BtnBGColor);
            renderLeftTemp()
        });
        // （右）按钮文字颜色
        $("#divVipBottomMenu [name='BtnFontColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.BtnFontColor = $("#divVipBottomMenu [name='BtnFontColor']").val();
            $("#divVipBottomMenu [name='BtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.BtnFontColor);
            renderLeftTemp()
        });
        // 底色
        $("#divVipBottomMenu [name='BottomColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.BottomColor = $("#divVipBottomMenu [name='BottomColor']").val();
            $("#divVipBottomMenu [name='BottomColor']").siblings('.coner-color').css("background-color", curPageItem.BottomColor);
            renderLeftTemp()
        });
        // 分享内容
        $("#divVipBottomMenu #ShareContent").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.ShareContent = $("#divVipBottomMenu #ShareContent").val();
            renderLeftTemp()
        });
    };

    var renderLeftTemp = function() {
        var curPageItem = getCurPageItem();
        if (curPageItem.CardStyle == 2) {
            $("#VipBottomMenuView").css({"background": curPageItem.BottomColor});
            if (curPageItem.ShareBtnImg) {
                $("#VipBottomMenuView_CardStyle2 #VipBottomMenuView_ShareBtnImg_box").css('display', 'flex');
            } else {
                $("#VipBottomMenuView_CardStyle2 #VipBottomMenuView_ShareBtnImg_box").hide()
            }
            var photoSrc = (curPageItem.ShareBtnImg != null && curPageItem.ShareBtnImg != "") ? MpTools.getImgFullSrc(curPageItem.ShareBtnImg) : App.FullDefaultSrc;
            $("#VipBottomMenuView_CardStyle2 #VipBottomMenuView_ShareBtnImg").attr("src", photoSrc);
            $("#VipBottomMenuView_CardStyle2 #VipBottomMenuView_BtnBGColor").css({"background": curPageItem.BtnBGColor, "color": curPageItem.BtnFontColor});
            $("#VipBottomMenuView_CardStyle2").css('display', 'flex');
            $("#VipBottomMenuView_CardStyle1").hide();
        } else {
            $("#VipBottomMenuView").css({"background": curPageItem.BottomColor});

            if (curPageItem.ShareBtnImg) {
                $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_ShareBtnImg_box").css('display', 'flex');
            } else {
                $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_ShareBtnImg_box").hide()
            }
            if (curPageItem.ExchangeBtnImg) {
                $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_ExchangeBtnImg_box").css('display', 'flex');
            } else {
                $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_ExchangeBtnImg_box").hide()
            }
            if (curPageItem.ShareBtnImg && curPageItem.ExchangeBtnImg) {
                $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_line").show()
            } else {
                $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_line").hide()
            }
            var photoSrc = (curPageItem.ShareBtnImg != null && curPageItem.ShareBtnImg != "") ? MpTools.getImgFullSrc(curPageItem.ShareBtnImg) : App.FullDefaultSrc;
            $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_ShareBtnImg").attr("src", photoSrc);
            var ephotoSrc = (curPageItem.ExchangeBtnImg != null && curPageItem.ExchangeBtnImg != "") ? MpTools.getImgFullSrc(curPageItem.ExchangeBtnImg) : App.FullDefaultSrc;
            $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_ExchangeBtnImg").attr("src", ephotoSrc);

            $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_BtnBGColor").css({"background": curPageItem.BtnBGColor, "color": curPageItem.BtnFontColor});
            $("#VipBottomMenuView_CardStyle1 #VipBottomMenuView_LeftBtnBGColor").css({"border-top-color": curPageItem.LeftBtnBGColor, "color": curPageItem.LeftBtnFontColor});
            $("#VipBottomMenuView_CardStyle1").css('display', 'flex');
            $("#VipBottomMenuView_CardStyle2").hide();
        }
    }

    // 初始化加载
    var handle = function () {
        // 分享按钮图片
        MpTools.myUploadifive2("ShareBtnImg", function (resJSON) {
            var $img = $("#img_ShareBtnImg");
            var val = $img.closest(".row").find(".tmpl-sharebtn-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.ShareBtnImg = val;
            renderLeftTemp()
        });
        // 兑换按钮图片
        MpTools.myUploadifive2("ExchangeBtnImg", function (resJSON) {
            var $img = $("#img_ExchangeBtnImg");
            var val = $img.closest(".row").find(".tmpl-exchange-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.ExchangeBtnImg = val;
            renderLeftTemp()
        });
        // 分享海报图片
        MpTools.myUploadifive2("ShareImg", function (resJSON) {
            var $img = $("#img_ShareImg");
            var val = $img.closest(".row").find(".tmpl-shareimg-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.ShareImg = val;
            renderLeftTemp()
        });

        $('#divVipBottomMenu .colorpicker-component').colorpicker();

        buttonValueChange();


        $("#divVipBottomMenu #spShareImg").live("click", function () {
            $("#divVipBottomShowImg").modal('show');
        });
        //去开启
        $("#divVipBottomMenu .bottomGoToVip").live("click", function () {
            //跳转
            var url = "https://vip.mp" + Menu.currentDomainFlag + ".mallcoo.cn/MemberPlusConfig/Edit?mallID=" + Menu.mallID + "&groupID=5";
            window.open(url);
        });
    };
    // 初始化
    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;
};

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    VipBottomMenu.prototype = new Super();
})();

var VipBottomMenuInstance = new VipBottomMenu();