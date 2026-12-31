function VipInterests(pageItem) {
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

    var editPageItem = function () {
        var pageItem = this.Data;
        var titleColor = pageItem.TitleColer;
        var nameColor = pageItem.NameColor;
        var descColor = pageItem.DescColor;
        var splitLineColor = pageItem.SplitLineColor;
        //$('#divVipInterests .colorpicker-component,#divVipInterests .fontcolor').colorpicker({
        //    format: 'rgba'
        //});

        if (titleColor == "" || titleColor == null) {
            titleColor = "#000000";
        }
        if (nameColor == "" || nameColor == null) {
            nameColor = "#333333";
        }
        if (descColor == "" || descColor == null) {
            descColor = "#999999";
        }
        if (splitLineColor == "" || splitLineColor == null) {
            splitLineColor = "#F5F5F5";
        }

        pageItem.TitleColer = titleColor;
        pageItem.NameColor = nameColor;
        pageItem.DescColor = descColor;
        pageItem.SplitLineColor = splitLineColor;

        MpTools.selectRadio("MemberCardStyle", pageItem.MemberCardStyle);
        MpTools.selectRadioV2("ShowCountByLine", pageItem.ShowCountByLine, "divShowCountByLine");
        MpTools.selectRadioV2("Showeffect", pageItem.Showeffect, "divShoweffect");
        if (pageItem.Showeffect == 2) {
            $("#divVipInterests #divRevealRows").show();
        } else {
            $("#divVipInterests #divRevealRows").hide();
        }
        $("#divVipInterests #RevealRows").val(pageItem.RevealRows);
        MpTools.selectRadioV2("TitleStyle", pageItem.TitleStyle,"divTitleStyle");
        $("#divVipInterests #MarginTop").val(pageItem.MarginTop);
        //权益标题文案颜色
        if (pageItem.TitleColer == null || pageItem.TitleColer == "" || pageItem.TitleColer == "rgba(0,0,0,1)") {
            pageItem.TitleColer = "";
        }
        $("#divVipInterests #TitleColer").val(pageItem.TitleColer);
        $("#divVipInterests [name='TitleColer']").siblings('.coner-color').css("background-color", pageItem.TitleColer);
        // 权益名称颜色
        if (pageItem.NameColor == null || pageItem.NameColor == "" || pageItem.NameColor == "rgba(0,0,0,1)") {
            pageItem.NameColor = "";
        }
        $("#divVipInterests #NameColor").val(pageItem.NameColor);
        $("#divVipInterests [name='NameColor']").siblings('.coner-color').css("background-color", pageItem.NameColor);
        // 权益描述颜色
        if (pageItem.DescColor == null || pageItem.DescColor == "" || pageItem.DescColor == "rgba(0,0,0,1)") {
            pageItem.DescColor = "";
        }
        $("#divVipInterests #DescColor").val(pageItem.DescColor);
        $("#divVipInterests [name='DescColor']").siblings('.coner-color').css("background-color", pageItem.DescColor);
        // 分割线颜色
        if (pageItem.SplitLineColor == null || pageItem.SplitLineColor == "" || pageItem.SplitLineColor == "rgba(0,0,0,1)") {
            pageItem.SplitLineColor = "";
        }
        $("#divVipInterests #SplitLineColor").val(pageItem.SplitLineColor);
        $("#divVipInterests [name='SplitLineColor']").siblings('.coner-color').css("background-color", pageItem.SplitLineColor);
        // 图片
        if (pageItem.TitleImg == null || pageItem.TitleImg == "") {
            //pageItem.TitleImg = "sp_mall/6d/va/3e/3b-e197-42d1-a47b-daa9f845e1ae.png";
            pageItem.TitleImg = "";
        }
        var $img = $("#divVipMember #img_TitleImg");
        $img.closest(".row").find(".tmpl-titleimg-photo").val(pageItem.TitleImg);
        var photoSrc = (pageItem.TitleImg != null && pageItem.TitleImg != "") ? MpTools.getImgFullSrc(pageItem.TitleImg) : App.FullDefaultSrc;
        $("#divVipInterests").find("#img_TitleImg").attr("src", photoSrc);
        $("#divVipInterests .photo-display").show();

        if (pageItem.MemberCardStyle == 1) {
            // 样式1
            //$(".dd-divinterests").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempvipInterests2.jpg");
            $("#divShowCountByLine").show();
            $("#divShoweffect").show();
        } else {
            // 样式2
            //$(".dd-divinterests").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempvipInterests1.jpg");
            $("#divShowCountByLine").hide();
            $("#divShoweffect").hide();
            $("#divRevealRows").hide();
        }
        // 权益标题文案
        if (pageItem.TitleStyle == 1) {
            // 跟随系统 
            $("#divTitleColer").show();
            $("#spTitleStyle").removeClass("showInterestsTitleStyle");
            if (pageItem.MemberCardStyle == 2) {
                $("#divDescColor").show();
                $("#divSplitLineColor").show();
            } else {
                $("#divDescColor").hide();
                $("#divSplitLineColor").hide();
            }
            $("#divTitleImg").hide();
        } else {
            // 上传图片
            $("#divTitleColer").hide();
            $("#spTitleStyle").addClass("showInterestsTitleStyle");
            if (pageItem.MemberCardStyle == 2) {
                $("#divDescColor").show();
                $("#divSplitLineColor").show();
            } else {

                $("#divDescColor").hide();
                $("#divSplitLineColor").hide();
            }
            $("#divTitleImg").show();
        }


    };
    // 取值
    var valid = function () {
        var pageItem = this.Data;
        if (pageItem.ChoiseStyle == 0 || pageItem.ChoiseStyle == 1) {
            // 选择了样式1  图片必填
            if (pageItem.InterestsImg == "") {
                App.showTips("请上传权益标题图片");
                Edit.editFunction(null, pageItem._pageItemIndex);
                return false;
            }

        }

        return true;
    };
    // 值变更 
    var buttonValueChange = function () {
        // 选择样式变更
        $("#divVipInterests [name='MemberCardStyle']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.MemberCardStyle = $("#divVipInterests [name='MemberCardStyle']:checked").val();
            if (curPageItem.MemberCardStyle == 2) {
                //$(".dd-divinterests").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempvipInterests1.jpg");
                
                $("#divShoweffect").hide();
                $("#divRevealRows").hide();
                $("#divShowCountByLine").hide();
                $("#divDescColor").show();
                if (curPageItem.TitleStyle == 2) {
                    $("#divTitleColer").hide();
                } else {
                    $("#divTitleColer").show();
                }
                $("#divSplitLineColor").show();
            } else {
                //$(".dd-divinterests").find("img").attr("src", Menu.$SiteDomain_MP + "assets/img/picks/tempvipInterests2.jpg");
                $("#divShowCountByLine").show();
                $("#divDescColor").hide();
                $("#divShoweffect").show();
                if (curPageItem.Showeffect == 2) {                    
                    $("#divRevealRows").show();
                }
                if (curPageItem.TitleStyle == 2) {
                    $("#divTitleColer").hide();
                } else {
                    $("#divTitleColer").show();
                }
                $("#divSplitLineColor").hide();
            }
            renderLeftTemp()
        });
        // 每行展示数量
        $("#divVipInterests [name='ShowCountByLine']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.ShowCountByLine = $("#divVipInterests [name='ShowCountByLine']:checked").val();
            renderLeftTemp()
        });
        // 展示样式
        $("#divVipInterests [name='Showeffect']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.Showeffect = $("#divVipInterests [name='Showeffect']:checked").val();
            if (curPageItem.Showeffect == 2) {
                $("#divVipInterests #RevealRows").val(2);
                $("#divVipInterests #divRevealRows").show();
            } else {
                $("#divVipInterests #divRevealRows").hide();
            }
            renderLeftTemp()
        });
        // 展示行数
        $("#divVipInterests [name='RevealRows']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.RevealRows = $("#divVipInterests #RevealRows").val();
            renderLeftTemp()
        });
        //上边距
        $("#divVipInterests #MarginTop").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.MarginTop = $("#divVipInterests #MarginTop").val() == "" ? 0 : $("#divVipInterests #MarginTop").val();
            renderLeftTemp()
        });
        // 标题标题文案
        $("#divVipInterests [name='TitleStyle']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.TitleStyle = $("#divVipInterests [name='TitleStyle']:checked").val();
            if (curPageItem.TitleStyle == 2) {

                curPageItem.TitleColer = "";
                curPageItem.NameColor = "#FFD6AB";
                curPageItem.DescColor = "#999999";
                curPageItem.SplitLineColor = "#F5F5F5";
                $("#divVipInterests #TitleColer").val(curPageItem.TitleColer);
                $("#divVipInterests [name='TitleColer']").siblings('.coner-color').css("background-color", curPageItem.TitleColer);
                $("#divVipInterests #NameColor").val(curPageItem.NameColor);
                $("#divVipInterests [name='NameColor']").siblings('.coner-color').css("background-color", curPageItem.NameColor);
                $("#divVipInterests #DescColor").val(curPageItem.DescColor);
                $("#divVipInterests [name='DescColor']").siblings('.coner-color').css("background-color", curPageItem.DescColor);
                $("#divVipInterests #SplitLineColor").val(curPageItem.SplitLineColor);
                $("#divVipInterests [name='SplitLineColor']").siblings('.coner-color').css("background-color", curPageItem.SplitLineColor);

                $("#divTitleColer").hide();
                $("#spTitleStyle").addClass("showInterestsTitleStyle");
                $("#divDescColor").hide();
                $("#divSplitLineColor").hide();
                $("#divTitleImg").show();
            } else {
                curPageItem.TitleColer = "#000000";
                curPageItem.NameColor = "#333333";
                curPageItem.DescColor = "#999999";
                curPageItem.SplitLineColor = "#F5F5F5";
                $("#divVipInterests #TitleColer").val(curPageItem.TitleColer);
                $("#divVipInterests [name='TitleColer']").siblings('.coner-color').css("background-color", curPageItem.TitleColer);
                $("#divVipInterests #NameColor").val(curPageItem.NameColor);
                $("#divVipInterests [name='NameColor']").siblings('.coner-color').css("background-color", curPageItem.NameColor);
                $("#divVipInterests #DescColor").val(curPageItem.DescColor);
                $("#divVipInterests [name='DescColor']").siblings('.coner-color').css("background-color", curPageItem.DescColor);
                $("#divVipInterests #SplitLineColor").val(curPageItem.SplitLineColor);
                $("#divVipInterests [name='SplitLineColor']").siblings('.coner-color').css("background-color", curPageItem.SplitLineColor);

                $("#divTitleColer").show();
                $("#spTitleStyle").removeClass("showInterestsTitleStyle");
                $("#divDescColor").show();
                $("#divSplitLineColor").show();
                $("#divTitleImg").hide();
                // 图片置为默认或者空
                //curPageItem.TitleImg = "";// "sp_mall/6d/va/3e/3b-e197-42d1-a47b-daa9f845e1ae.png";
                var $img = $("#divVipMember #img_TitleImg");
                $img.closest(".row").find(".tmpl-titleimg-photo").val(curPageItem.TitleImg);
                var photoSrc = (curPageItem.TitleImg != null && curPageItem.TitleImg != "") ? MpTools.getImgFullSrc(curPageItem.TitleImg) : App.FullDefaultSrc;
                $("#divVipInterests").find("#img_TitleImg").attr("src", photoSrc);
                $("#divVipInterests .photo-display").show();
            }
          
            if (curPageItem.MemberCardStyle == 2) {
                $("#divDescColor").show();
                $("#divSplitLineColor").show();
            } else {
                $("#divDescColor").hide();
                $("#divSplitLineColor").hide();
            }
renderLeftTemp()
        });
        // 权益标题文案颜色
        $("#divVipInterests [name='TitleColer']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.TitleColer = $("#divVipInterests [name='TitleColer']").val();
            $("#divVipInterests [name='TitleColer']").siblings('.coner-color').css("background-color", curPageItem.TitleColer);
            renderLeftTemp()
        });
        // 权益名称文案颜色
        $("#divVipInterests [name='NameColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.NameColor = $("#divVipInterests [name='NameColor']").val();
            $("#divVipInterests [name='NameColor']").siblings('.coner-color').css("background-color", curPageItem.NameColor);
            renderLeftTemp()
        });
        // 权益描述文案颜色
        $("#divVipInterests [name='DescColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.DescColor = $("#divVipInterests [name='DescColor']").val();
            $("#divVipInterests [name='DescColor']").siblings('.coner-color').css("background-color", curPageItem.DescColor);
            renderLeftTemp()
        });
        // 分割线颜色
        $("#divVipInterests [name='SplitLineColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.SplitLineColor = $("#divVipInterests [name='SplitLineColor']").val();
            $("#divVipInterests [name='SplitLineColor']").siblings('.coner-color').css("background-color", curPageItem.SplitLineColor);
            renderLeftTemp()
        });
    };

    var renderLeftTemp = function() {
        var curPageItem = getCurPageItem();
        if (curPageItem.MemberCardStyle == 1 || curPageItem.MemberCardStyle == 0) {
            $('#VipInterestsView #VipInterestsView_MemberCardStyle1').css('display', 'flex')
            $('#VipInterestsView #VipInterestsView_MemberCardStyle2').hide()
            $('#VipInterestsView #VipInterestsView_titleIcon1').attr('src', '/assets/img/tcon1.png?v=1')
            $('#VipInterestsView #VipInterestsView_titleIcon2').attr('src', '/assets/img/tcon2.png?v=1')
            var linenum = curPageItem.RevealRows
            var lines = curPageItem.ShowCountByLine
            var _w = Math.floor(100/lines * 100)/100 + '%'
            var _listitem = ''
            for(var i = 0; i < linenum*lines; i++) {
                _listitem += '<div class="pm-m-item" style="width: '+_w+'">'
                + '<div class="l">'
                + '<div class="l-img"><img class="_img" src="/assets/img/picks/vipinsp.png?v=1" /></div>'
                + '</div>'
                + '<div class="r">'
                + '<div class="r-c">'
                    + '<div class="r-t" style="color: ' + curPageItem.NameColor +'">优惠券</div>'
                +  '</div>'
                    + '</div>'
                    + '</div>'
            }
            $('#VipInterestsView #VipInterestsView_MemberCardStyle1').html(_listitem)
        } else {
            $('#VipInterestsView #VipInterestsView_MemberCardStyle2').css('display', 'block')
            $('#VipInterestsView #VipInterestsView_MemberCardStyle1').hide()
            $('#VipInterestsView #VipInterestsView_titleIcon1').attr('src', 'https://i1-t.mallcoo.cn/sp_mall/7a55m0c4-a9df-4656-adda-c5b5b17e4d10.png')
            $('#VipInterestsView #VipInterestsView_titleIcon2').attr('src', 'https://i1-t.mallcoo.cn/sp_mall/7a55m0c4-a9df-4656-adda-c5b5b17e4d10.png')
            var linenum = curPageItem.RevealRows
            var _listitem = ''
            for(var i = 0; i < linenum; i++) {
                _listitem += '<div class="pm-m-item">'
                + '<div class="l">'
                + '<div class="l-img"><img class="_img" src="/assets/img/picks/vipinsp.png?v=1" /></div>'
                + '</div>'
                + '<div class="r">'
                + '<div class="r-c">'
                    + '<div class="r-t" style="color: ' + curPageItem.NameColor+'">优惠券</div>'
                    + '<div class="r-b" style="color: ' + curPageItem.DescColor +'">每月提供一张1小时免费停车券</div>'
                +  '</div>'
                    + '</div>'
                    + '</div>'
            }
            $('#VipInterestsView #VipInterestsView_MemberCardStyle2').html(_listitem)
        }
        if (curPageItem.TitleStyle == 1) {
            $('#VipInterestsView #VipInterestsView_TitleStyle1').show()
            $('#VipInterestsView #VipInterestsView_TitleStyle2').hide()
        } else {
            $('#VipInterestsView #VipInterestsView_TitleStyle2').show()
            $('#VipInterestsView #VipInterestsView_TitleStyle1').hide()
        }
        $('#VipInterestsView #VipInterestsView_TitleColer').css('color', curPageItem.TitleColer)
        $('#VipInterestsView_MemberCardStyle2 .pm-m-item').siblings().css('border-bottom-color', curPageItem.SplitLineColor)
        
    }

    // 初始化加载
    var handle = function () {
        // 权益记录图片
        MpTools.myUploadifive2("TitleImg", function (resJSON) {            
            var $img = $("#img_TitleImg");
            var val = $img.closest(".row").find(".tmpl-titleimg-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.TitleImg = val;
        });

        $('#divVipInterests .colorpicker-component').colorpicker();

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
    VipInterests.prototype = new Super();
})();

var VipInterestsInstance = new VipInterests();