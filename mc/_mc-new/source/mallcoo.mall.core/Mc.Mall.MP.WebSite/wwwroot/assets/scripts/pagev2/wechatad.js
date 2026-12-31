function WeChatAdvertisement(pageItem) {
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
        if (pageItem.WeChatID == null) {
            pageItem.WeChatID = "";
        }
        if (pageItem.WechatAdType == undefined || pageItem.WechatAdType == null) {
            pageItem.WechatAdType = 0;
        }
        $("#divWechatAd #WeChatID").val(pageItem.WeChatID);

        $.uniform.update($("#divWechatAd [name=WechatAdType]:checked").attr("checked", false));
        $("#divWechatAd [name=WechatAdType][value=" + pageItem.WechatAdType + "]").trigger("click");
        $.uniform.update($("#divWechatAd [name=WechatAdType][value=" + pageItem.WechatAdType + "]").attr("checked", true));

    };
    // 取值
    var valid = function () {
        var isEffect = true;
        var pageItem = this.Data;
        if (pageItem.WeChatID == null || pageItem.WeChatID == "") {
            App.showTips("请填写微信广告id");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        } else {
            var postWechatData = { code: "32" }
            $.ajax({
                async: false,
                type: "POST",
                url: Menu.$SiteDomain_MP + "api/home/basicData/getList/byCode",
                dataType: 'json',
                data: JSON.stringify(postWechatData),
                headers: {
                    'Content-Type': 'application/json'
                },
                success: function (res) {
                    if (res.m == 1 && res.d != null && res.d.data != null && res.d.data.length > 0) {
                        var wechatEn = res.d.data.find(item => { return item.name == pageItem.WeChatID; });
                        if (wechatEn != null) {
                            return true;
                        }
                    }
                    App.showTips("微信广告Id无效");
                    Edit.editFunction(null, pageItem._pageItemIndex);
                    isEffect = false;
                    return false;
                },
                error: function (res) {
                    App.showTips("获取微信广告失败");
                    Edit.editFunction(null, pageItem._pageItemIndex);
                    isEffect = false;
                    return false;
                }
            });
        }
        if (pageItem.WechatAdType == null || pageItem.WechatAdType == "") {
           /* App.showTips("请选择微信类型");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;*/
            pageItem.WechatAdType = 0;
        }

        return isEffect;
    };

    // 值变更 
    var buttonValueChange = function () {
        //微信广告ID
        $("#divWechatAd #WeChatID").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.WeChatID = $("#divWechatAd #WeChatID").val();
        });
        //微信广告类型
        $("#divWechatAd input[type='radio'][name='WechatAdType']").change(function () {
            var curPageItem = getCurPageItem();
            curPageItem.WechatAdType = $("#divWechatAd input[type='radio'][name='WechatAdType']:checked").val();
        });
    };
    // 初始化加载
    var handle = function () {
       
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
    WeChatAdvertisement.prototype = new Super();
})();

var WeChatAdInstance = new WeChatAdvertisement();