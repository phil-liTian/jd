function VipMember(pageItem) {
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
    // 编辑 divVipMember
    var editPageItem = function () {
        var pageItem = this.Data;
        var titleColor = pageItem.TitleColor;
        var memberFontColor = pageItem.MemberFontColor;
        var fontColor = pageItem.FontColor;
        var priceColor = pageItem.PriceColor;
        var btnBgColor = pageItem.BtnBgColor;
        var btnFontColor = pageItem.BtnFontColor;
        // 待配置

        //$('#divVipMember .colorpicker-component,#divVipMember .fontcolor').colorpicker({
        //    format: 'rgba'
        //});
        if (titleColor == "" || titleColor == null) {
            titleColor = "1";
        }
        if (fontColor == "" || fontColor == null) {
            fontColor = "#E3C092";
        }
        if (priceColor == "" || priceColor == null) {
            priceColor = "#E3C092";
        }
        if (btnBgColor == "" || btnBgColor == null) {
            btnBgColor = "#FDDFBD";
        }
        if (btnFontColor == "" || btnFontColor == null) {
            btnFontColor = "#000000";
        }
        pageItem.TitleColor = titleColor;
        pageItem.MemberFontColor = memberFontColor;
        pageItem.FontColor = fontColor;
        pageItem.PriceColor = priceColor;
        pageItem.BtnBgColor = btnBgColor;
        pageItem.BtnFontColor = btnFontColor;
        // 选择样式
        if (pageItem.ChoiseStyle == 0 || pageItem.ChoiseStyle == 1) {
            pageItem.ChoiseStyle = 1;
            if (pageItem.TitleColorStyle == 0) {
                pageItem.TitleColorStyle = 1;
            }
            // 选择样式1
            // 权益记录图片
            if (pageItem.InterestsImg == null || pageItem.InterestsImg == "") {
                pageItem.InterestsImg = "sp_mall/7a/51/h7/0b-7ca0-4a8d-ac81-88a6086b23ed.png";
            }
            var $img = $("#divVipMember #img_InterestsImg");
            $img.closest(".row").find(".tmpl-buoy-photo").val(pageItem.InterestsImg);
            var photoSrc = (pageItem.InterestsImg != null && pageItem.InterestsImg != "") ? MpTools.getImgFullSrc(pageItem.InterestsImg) : App.FullDefaultSrc;
            $("#divVipMember").find("#img_InterestsImg").attr("src", photoSrc);
            $("#divVipMember .photo-display").show();
            $("#divMemberFontColor").hide();
            //$(".dd-divmember").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipmemberstyle1.jpg");
            $("#divInterestsImg").show();
        } else {
            if (pageItem.TitleColorStyle == 0) {
                pageItem.TitleColorStyle = 2;
            }
            // 会员信息文字颜色
            if (pageItem.MemberFontColor == null || pageItem.MemberFontColor == "" || pageItem.MemberFontColor == "rgba(0,0,0,1)") {
                pageItem.MemberFontColor = "";
            }
            $("#divVipMember #MemberFontColor").val(pageItem.MemberFontColor);
            $("#divVipMember [name='MemberFontColor']").siblings('.coner-color').css("background-color", pageItem.MemberFontColor);

            // 选择样式2
            $("#divMemberFontColor").show();
            $("#divInterestsImg").hide();

            //$(".dd-divmember").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipmemberstyle2.jpg");
        }
        MpTools.selectRadio("ChoiseStyle", pageItem.ChoiseStyle);
        MpTools.selectRadio("TitleColorStyle", pageItem.TitleColorStyle);
        // 标题颜色
        if (pageItem.TitleColor == null || pageItem.TitleColor == "") {
            pageItem.TitleColor = "";
        }
        $("#divVipMember #TitleColor").val(pageItem.TitleColor);
        $("#divVipMember [name='TitleColor']").siblings('.coner-color').css("background-color", pageItem.TitleColor);

        // 卡片基础文字颜色
        if (pageItem.FontColor == null || pageItem.FontColor == "" || pageItem.FontColor == "rgba(0,0,0,1)") {
            pageItem.FontColor = "";
        }
        $("#divVipMember #FontColor").val(pageItem.FontColor);
        $("#divVipMember [name='FontColor']").siblings('.coner-color').css("background-color", pageItem.FontColor);
        // 卡片基础价格颜色
        if (pageItem.PriceColor == null || pageItem.PriceColor == "" || pageItem.PriceColor == "rgba(0,0,0,1)") {
            pageItem.PriceColor = "";
        }
        $("#divVipMember #PriceColor").val(pageItem.PriceColor);
        $("#divVipMember [name='PriceColor']").siblings('.coner-color').css("background-color", pageItem.PriceColor);
        // 按钮背景颜色
        if (pageItem.BtnBgColor == null || pageItem.BtnBgColor == "" || pageItem.BtnBgColor == "rgba(0,0,0,1)") {
            pageItem.BtnBgColor = "";
        }
        $("#divVipMember #BtnBgColor").val(pageItem.BtnBgColor);
        $("#divVipMember [name='BtnBgColor']").siblings('.coner-color').css("background-color", pageItem.BtnBgColor);
        // 按钮文字颜色
        if (pageItem.BtnFontColor == null || pageItem.BtnFontColor == "" || pageItem.BtnFontColor == "rgba(0,0,0,1)") {
            pageItem.BtnFontColor = "";
        }
        $("#divVipMember #BtnFontColor").val(pageItem.BtnFontColor);
        $("#divVipMember [name='BtnFontColor']").siblings('.coner-color').css("background-color", pageItem.BtnFontColor);
        renderLeftTemp()
    };
    // 取值
    var valid = function () {
        var pageItem = this.Data;
        if (pageItem.ChoiseStyle == 0 || pageItem.ChoiseStyle == 1) {
            // 选择了样式1  图片必填
            if (pageItem.InterestsImg == "") {
                App.showTips("请上传权益记录角标图片");
                Edit.editFunction(null, pageItem._pageItemIndex);
                return false;
            }

        }

        return true;
    };

    var setSelectValue = function (key, value, type = 1) {
        var id = "#divVipMember ";
        if (type == 1) {
            id = id + "#" + key;
        } else if (type == 2) {
            id = id + "[name=" + key + "]"
        } else {
            alert("设置类型错误");
        }
        $(id).val(value);
    };
    // 值变更 
    var buttonValueChange = function () {        
        // 选择样式变更
        $("#divVipMember [name='ChoiseStyle']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.ChoiseStyle = $("#divVipMember [name='ChoiseStyle']:checked").val();
            if (curPageItem.ChoiseStyle == 2) {
                curPageItem.TitleColorStyle = 2;
                $("#divMemberFontColor").show();
                $("#divInterestsImg").hide();
                curPageItem.TitleColor = "#E3C092";
                curPageItem.MemberFontColor = "#E3C092";
                curPageItem.FontColor = "#E3C092";
                curPageItem.PriceColor = "#FFFFFF";
                curPageItem.BtnBgColor = "#A48EE6 ";
                curPageItem.BtnFontColor = "#FFFFFF";

                $("#divVipMember #TitleColor").val(curPageItem.TitleColor);
                $("#divVipMember [name='TitleColor']").siblings('.coner-color').css("background-color", curPageItem.TitleColor);
                $("#divVipMember #MemberFontColor").val(curPageItem.MemberFontColor);
                $("#divVipMember [name='MemberFontColor']").siblings('.coner-color').css("background-color", curPageItem.MemberFontColor);
                $("#divVipMember #FontColor").val(curPageItem.FontColor);
                $("#divVipMember [name='FontColor']").siblings('.coner-color').css("background-color", curPageItem.FontColor);
                $("#divVipMember #PriceColor").val(curPageItem.PriceColor);
                $("#divVipMember [name='PriceColor']").siblings('.coner-color').css("background-color", curPageItem.PriceColor);
                $("#divVipMember #BtnBgColor").val(curPageItem.BtnBgColor);
                $("#divVipMember [name='BtnBgColor']").siblings('.coner-color').css("background-color", curPageItem.BtnBgColor);
                $("#divVipMember #BtnFontColor").val(curPageItem.BtnFontColor);
                $("#divVipMember [name='BtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.BtnFontColor);
                                
                //$("#divVipMember #imgChoiseStyle").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipcardstyle2.jpg");
                //$(".dd-divmember").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipmemberstyle2.jpg");
            } else {
                curPageItem.TitleColorStyle = 1;
                curPageItem.TitleColor = "#000000";
                curPageItem.FontColor = "#E3C092";
                curPageItem.PriceColor = "#E3C092";
                curPageItem.BtnBgColor = "#FDDFBD";
                curPageItem.BtnFontColor = "#000000";
                curPageItem.MemberFontColor = "";
                $("#divVipMember #TitleColor").val(curPageItem.TitleColor);
                $("#divVipMember [name='TitleColor']").siblings('.coner-color').css("background-color", curPageItem.TitleColor);
                $("#divVipMember #MemberFontColor").val(curPageItem.MemberFontColor);
                $("#divVipMember [name='MemberFontColor']").siblings('.coner-color').css("background-color", curPageItem.MemberFontColor);
                $("#divVipMember #FontColor").val(curPageItem.FontColor);
                $("#divVipMember [name='FontColor']").siblings('.coner-color').css("background-color", curPageItem.FontColor);
                $("#divVipMember #PriceColor").val(curPageItem.PriceColor);
                $("#divVipMember [name='PriceColor']").siblings('.coner-color').css("background-color", curPageItem.PriceColor);
                $("#divVipMember #BtnBgColor").val(curPageItem.BtnBgColor);
                $("#divVipMember [name='BtnBgColor']").siblings('.coner-color').css("background-color", curPageItem.BtnBgColor);
                $("#divVipMember #BtnFontColor").val(curPageItem.BtnFontColor);
                $("#divVipMember [name='BtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.BtnFontColor);


                $("#divMemberFontColor").hide();
                //$(".dd-divmember").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipmemberstyle1.jpg");
                //$("#divVipMember #imgChoiseStyle").attr("src", Menu.$SiteDomain_MP +"assets/img/picks/vipcardstyle1.jpg");
                $("#divInterestsImg").show();
            }

            MpTools.selectRadio("TitleColorStyle", curPageItem.TitleColorStyle);
            renderLeftTemp()
        });
        // 标题颜色
        $("#divVipMember [name='TitleColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.TitleColor = $("#divVipMember [name='TitleColor']").val();
            $("#divVipMember [name='TitleColor']").siblings('.coner-color').css("background-color", curPageItem.TitleColor);
            renderLeftTemp()
        });
        // 标题颜色样式
        $("#divVipMember [name='TitleColorStyle']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.TitleColorStyle = $("#divVipMember [name='TitleColorStyle']:checked").val();
            renderLeftTemp()
        });
        // 会员信息文字颜色
        $("#divVipMember [name='MemberFontColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.MemberFontColor = $("#divVipMember [name='MemberFontColor']").val();
            $("#divVipMember [name='MemberFontColor']").siblings('.coner-color').css("background-color", curPageItem.MemberFontColor);
            renderLeftTemp()
        });
        // 卡片基础文字颜色
        $("#divVipMember [name='FontColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.FontColor = $("#divVipMember [name='FontColor']").val();
            $("#divVipMember [name='FontColor']").siblings('.coner-color').css("background-color", curPageItem.FontColor);
            renderLeftTemp()
        });
        // 卡片基础价格颜色
        $("#divVipMember [name='PriceColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.PriceColor = $("#divVipMember [name='PriceColor']").val();
            $("#divVipMember [name='PriceColor']").siblings('.coner-color').css("background-color", curPageItem.PriceColor);
            renderLeftTemp()
        });
        // 按钮背景颜色
        $("#divVipMember [name='BtnBgColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.BtnBgColor = $("#divVipMember [name='BtnBgColor']").val();
            $("#divVipMember [name='BtnBgColor']").siblings('.coner-color').css("background-color", curPageItem.BtnBgColor);
            renderLeftTemp()
        });
        // 按钮文字颜色
        $("#divVipMember [name='BtnFontColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.BtnFontColor = $("#divVipMember [name='BtnFontColor']").val();
            $("#divVipMember [name='BtnFontColor']").siblings('.coner-color').css("background-color", curPageItem.BtnFontColor);
            renderLeftTemp()
        });
        // 权益记录图片
        $("#divVipMember #hi_InterestsImg").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.InterestsImg = $("#divVipMember #hi_InterestsImg").val();          
            renderLeftTemp()  
        });
        $("#divVipMember #spSeenPic1").live("click", function () {
            $("#divVipMemberShowImg #imgShowImg").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipcardstyle1.jpg");
            $("#divVipMemberShowImg").modal('show');
            renderLeftTemp()
        });
        $("#divVipMember #spSeenPic2").live("click", function () {         
            $("#divVipMemberShowImg #imgShowImg").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/vipcardstyle2.jpg");
            $("#divVipMemberShowImg").modal('show');
            renderLeftTemp()
        });
    };
    var renderLeftTemp = function() {
        var curPageItem = getCurPageItem();
        if (curPageItem.ChoiseStyle == 1 || curPageItem.ChoiseStyle == 0) {
            $('#VipMemberView #VipMemberView_ChoiseStyle1').show()
            $('#VipMemberView #VipMemberView_ChoiseStyle2').hide()
            if (curPageItem.InterestsImg != null && curPageItem.InterestsImg != "") {
                var photoSrc = (curPageItem.InterestsImg != null && curPageItem.InterestsImg != "") ? MpTools.getImgFullSrc(curPageItem.InterestsImg) : '';
                $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_RCon').attr('src', photoSrc)
                $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_RCon').show()
            } else {
                $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_RCon').attr('src', '')
                $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_RCon').hide()
            }
            $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_Card').css('color', curPageItem.FontColor)
            
            $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_MemberFontColor').css('color', curPageItem.FontColor)
            $('#VipMemberView_ChoiseStyle1_cblColor').css('color', curPageItem.FontColor )
            $('#VipMemberView_ChoiseStyle1_MemberFontColor_con').css('border-left-color', curPageItem.FontColor)
            $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_PriceColor').css('color', curPageItem.PriceColor)
            $('#VipMemberView_ChoiseStyle1 #VipMemberView_ChoiseStyle1_BtnColor').css({'color': curPageItem.BtnFontColor, 'background-color': curPageItem.BtnBgColor})
        } else {
            $('#VipMemberView #VipMemberView_ChoiseStyle1').hide()
            $('#VipMemberView #VipMemberView_ChoiseStyle2').show()
            $('#VipMemberView_ChoiseStyle2 #VipMemberView_ChoiseStyle2_Card').css('color', curPageItem.FontColor)
            $('#VipMemberView_ChoiseStyle2 #VipMemberView_ChoiseStyle2_MemberFontColor_con').css('border-left-color', curPageItem.FontColor)
            $('#VipMemberView_ChoiseStyle2 #VipMemberView_ChoiseStyle2_MemberFontColor').css('color', curPageItem.MemberFontColor)
            $('#VipMemberView_ChoiseStyle2 #VipMemberView_ChoiseStyle2_PriceColor').css('color', curPageItem.PriceColor)
            $('#VipMemberView_ChoiseStyle2 #VipMemberView_ChoiseStyle2_BtnColor').css({'color': curPageItem.BtnFontColor, 'background-color': curPageItem.BtnBgColor})
        }
        $('#VipMemberView #VipMemberView_TitleColor').css('color', curPageItem.TitleColorStyle == 1 ? '#000000' : '#ffffff')
    }
    // 初始化加载
    var handle = function () {
        // 权益记录图片
        MpTools.myUploadifive2("InterestsImg", function (resJSON) {
            var $img = $("#img_InterestsImg");
            var val = $img.closest(".row").find(".tmpl-buoy-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.InterestsImg = val;
            renderLeftTemp()
        });

        $('#divVipMember .colorpicker-component').colorpicker();

        buttonValueChange();

    };
    // 初始化
    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;


}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    VipMember.prototype = new Super();
})();

var VipMemberInstance = new VipMember();