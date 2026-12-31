//小程序会员卡组件
function AlipayMember(pageItem) {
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
        var userCardColor = pageItem.UserCardColor;
        if (pageItem.SupportApplyList == null || pageItem.SupportApplyList.length < 1) {
            pageItem.SupportApplyList = []; // 默认支付宝
        }
        $('#divAlipayMember .colorpicker-component,#divAlipayMember .fontcolor').colorpicker({
            format: 'rgba'
        });
        //编辑时       
        // 支持支付宝   此处只有支付宝 所以不用判断
        //var isSupportAlipay = true;

        //MpTools.selectRadio("SupportApply", isSupportAlipay == true ? 1 : 0);
        // 设置支持的应用
        if (pageItem.SupportApplyList != null && pageItem.SupportApplyList.length > 0) {
            var tempSupportApplyList = pageItem.SupportApplyList;
            $("#divAlipayMember input[type='checkbox'][name='SupportApply']").each(function () {
                if (tempSupportApplyList.indexOf($(this).val()) > -1) {
                    if (!$(this).is(":checked")) {
                        $(this).trigger("click");
                    }
                } else {
                    if ($(this).is(":checked")) {
                        $(this).trigger("click");
                    }
                }
            });
        }

         // 设置会员卡图片
        var $img = $("#divAlipayMember #img_TmplUserCardAvatar");
        $img.closest(".row").find(".tmpl-buoy-photo").val(pageItem.UserCardAvatar);
        if (pageItem.UserCardAvatar == null || pageItem.UserCardAvatar == "") {
            pageItem.UserCardAvatar = "sp_mall/62/x4/v0/8f-e716-476b-8fc0-b94c5ee41c23.png";
        }
        var photoSrc = (pageItem.UserCardAvatar != null && pageItem.UserCardAvatar != "") ? MpTools.getImgFullSrc(pageItem.UserCardAvatar) : App.FullDefaultSrc;
        $("#divAlipayMember").find("#img_TmplUserCardAvatar").attr("src", photoSrc);
        $("#divAlipayMember .photo-display").show();
        // 会员卡名称
        $("#divAlipayMember #UserCardName").val(pageItem.UserCardName);
        // 展示效果
        if (pageItem.DisplayEffect == 0)
            pageItem.DisplayEffect = 1;
        MpTools.selectRadio("DisplayEffect", pageItem.DisplayEffect);
        if (userCardColor == null || userCardColor == "" ) {
            pageItem.UserCardColor = "rgba(250,144,39,1)";
            $("#divAlipayMember #UserCardColor").val(pageItem.UserCardColor);
            $("#divAlipayMember [name='UserCardColor']").siblings('.coner-color').css("background-color", pageItem.UserCardColor);
        } else {
            pageItem.UserCardColor=userCardColor;
        }
        if (pageItem.DisplayEffect == 1) { // 颜色
            $("#divUserCardBgImg").hide();
            $("#divUserCardColor").show();
            pageItem.UserCardBgImg = "sp_mall/6d/xf/v2/02-9eb2-44ae-b140-e237f3e14b4b.png";
            // 卡片颜色 
            if (pageItem.UserCardColor == null || pageItem.UserCardColor == "") {
                pageItem.UserCardColor = "rgba(250,144,39,1)";
            }
            $("#divAlipayMember #UserCardColor").val(pageItem.UserCardColor);
            $("#divAlipayMember [name='UserCardColor']").siblings('.coner-color').css("background-color", pageItem.UserCardColor);
                       
            var photoSrc = (pageItem.UserCardBgImg != null && pageItem.UserCardBgImg != "") ? MpTools.getImgFullSrc(pageItem.UserCardBgImg) : App.FullDefaultSrc;
            $("#divAlipayMember").find("#img_TmplUserCardBgImg").attr("src", photoSrc);
            $("#divAlipayMember .photo-display").show();  

        } else if (pageItem.DisplayEffect == 2) { //图片
            $("#divUserCardColor").hide();
            $("#divUserCardBgImg").show();
            pageItem.UserCardColor = "rgba(250,144,39,1)";
            // 背景图片
            var $img = $("#divAlipayMember #img_TmplUserCardBgImg");
            $img.closest(".row").find(".tmpl-buoy-photo").val(pageItem.UserCardBgImg);
           //https://i1.mallcoo.cn/sp_mall/6dxfv202-9eb2-44ae-b140-e237f3e14b4b.png

            var photoSrc = (pageItem.UserCardBgImg != null && pageItem.UserCardBgImg != "") ? MpTools.getImgFullSrc(pageItem.UserCardBgImg) : App.FullDefaultSrc;
            $("#divAlipayMember").find("#img_TmplUserCardBgImg").attr("src", photoSrc);
            $("#divAlipayMember .photo-display").show();
        }
    }

    var valid = function () {
        var pageItem = this.Data;
        // 按钮图片必填
        if (pageItem.UserCardAvatar == "" || pageItem.UserCardAvatar == null) {
            App.showTips("请上传会员卡头像");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }
        // 会员卡名称必填
        if (pageItem.UserCardName == null || pageItem.UserCardName.replace(/\s/g, "") == "") {
            App.showTips("请填写会员卡名称");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }
        pageItem.UserCardColor = $("#divAlipayMember [name='UserCardColor']").val();

        if (pageItem.SupportApplyList == null || pageItem.SupportApplyList.length < 1) {
            App.showTips("小程序卡片支持的应用不能为空");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }

        return true;
    }

    // 控件值变更
    var buttonValueChange = function () {
        $("#divAlipayMember [name='SupportApply']").live("change", function () {
            var pageItem = getCurPageItem();
            var supportApplylist = [];
            $("#divAlipayMember input[type='checkbox'][name='SupportApply']").each(function () {
                if ($(this).is(":checked")) {
                    supportApplylist.push(Number($(this).val()));
                }
            });
            pageItem.SupportApplyList = supportApplylist;
            //if (supportApplylist.length < 1) {
            //    alert("小程序卡片支持的应用不能为空");
            //    return;
            //}
        });
        // 会员卡名称变更
        $("#divAlipayMember [name='UserCardName']").live("change", function () {
            var curPageItem = getCurPageItem();
            var userCardName = $("#divAlipayMember [name='UserCardName']").val().replace(/\s/g, "");
            curPageItem.UserCardName = userCardName;
            //if (userCardName == "") {
            //    alert("会员卡名称不能为空");
            //    return;
            //}
        });
        // 会员图片删除 
        $("#divAlipayMember #btn_RemoveTmplUserCardAvatar").live("click", function () {
            
            var curPageItem = getCurPageItem();
            if ($("#divAlipayMember [name='hi_TmplUserCardAvatar']").val() == "") {
                curPageItem.UserCardAvatar = "sp_mall/62/x4/v0/8f-e716-476b-8fc0-b94c5ee41c23.png";
            } else {
                curPageItem.UserCardAvatar = $("#divAlipayMember [name='hi_TmplUserCardAvatar']").val();
            }
        });

        // 展示效果变更
        $("#divAlipayMember [name='DisplayEffect']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.DisplayEffect = $("#divAlipayMember [name='DisplayEffect']:checked").val();
            if (curPageItem.DisplayEffect == 1) {
                $("#divUserCardColor").show();
                $("#divUserCardBgImg").hide();  
                if (curPageItem.UserCardColor == null || curPageItem.UserCardColor == "" || curPageItem.UserCardColor == "rgba(0,0,0,1)") {
                    curPageItem.UserCardColor = "rgba(250,144,39,1)";                    
                }
                $("#divAlipayMember #UserCardColor").val(curPageItem.UserCardColor);
                $("#divAlipayMember [name='UserCardColor']").siblings('.coner-color').css("background-color", curPageItem.UserCardColor);
                curPageItem.UserCardBgImg = "sp_mall/6d/xf/v2/02-9eb2-44ae-b140-e237f3e14b4b.png";
                var photoSrc = (curPageItem.UserCardBgImg != null && curPageItem.UserCardBgImg != "") ? MpTools.getImgFullSrc(curPageItem.UserCardBgImg) : App.FullDefaultSrc;
                $("#divAlipayMember").find("#img_TmplUserCardBgImg").attr("src", photoSrc);
                $("#divAlipayMember .photo-display").show();                
            } else {
                $("#divUserCardColor").hide();
                $("#divUserCardBgImg").show();
                curPageItem.UserCardColor = "rgba(250,144,39,1)";               
                $("#divAlipayMember #UserCardColor").val(curPageItem.UserCardColor);
                $("#divAlipayMember [name='UserCardColor']").siblings('.coner-color').css("background-color", curPageItem.UserCardColor);

                if (curPageItem.UserCardBgImg == "") {
                    curPageItem.UserCardBgImg = "sp_mall/6d/xf/v2/02-9eb2-44ae-b140-e237f3e14b4b.png";
                    var photoSrc = (curPageItem.UserCardBgImg != null && curPageItem.UserCardBgImg != "") ? MpTools.getImgFullSrc(curPageItem.UserCardBgImg) : App.FullDefaultSrc;
                    $("#divAlipayMember").find("#img_TmplUserCardBgImg").attr("src", photoSrc);
                    $("#divAlipayMember .photo-display").show();  
                }
            }
        });
        // 颜色变更
        $("#divAlipayMember [name='UserCardColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.UserCardColor = $("#divAlipayMember [name='UserCardColor']").val();
            $("#divAlipayMember [name='UserCardColor']").siblings('.coner-color').css("background-color", curPageItem.UserCardColor);
        });
        // 背景图片变更 
        $("#divAlipayMember #btn_RemoveTmplUserCardBgImg").live("click", function () {
            
            var curPageItem = getCurPageItem();
            if ($("#divAlipayMember [name='hi_TmplUserCardBgImg']").val() == "") {
                curPageItem.UserCardBgImg = "sp_mall/6d/xf/v2/02-9eb2-44ae-b140-e237f3e14b4b.png";
            } else {
                curPageItem.UserCardBgImg = $("#divAlipayMember [name='hi_TmplUserCardBgImg']").val();
            }
        });
    }
    
    var handle = function () {
        // 图片初始化 会员卡头像
        MpTools.myUploadifive2("TmplUserCardAvatar", function (resJSON) {
            var $img = $("#img_TmplUserCardAvatar");
            var val = $img.closest(".row").find(".tmpl-buoy-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.UserCardAvatar = val;
        });
        // 图片初始化 背景
        MpTools.myUploadifive2("TmplUserCardBgImg", function (resJSON) {
            var $img = $("#img_TmplUserCardBgImg");
            var val = $img.closest(".row").find(".tmpl-buoy-photo").val();
            var curPageItem = getCurPageItem();
            curPageItem.UserCardBgImg = val;
        });
        buttonValueChange();
       
    }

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
    AlipayMember.prototype = new Super();
})();

var AlipayMemberInstance = new AlipayMember();