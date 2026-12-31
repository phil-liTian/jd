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

        if (pageItem.AdvertisingChannel == undefined || pageItem.AdvertisingChannel == null) {
            pageItem.AdvertisingChannel = 0;
        }
        if (pageItem.WechatAdType == undefined || pageItem.WechatAdType == null) {
            pageItem.WechatAdType = 0;
        }

        $.uniform.update($("#divWechatAd [name=AdvertisingChannel]:checked").attr("checked", false));
        $("#divWechatAd [name=AdvertisingChannel][value=" + pageItem.AdvertisingChannel + "]").trigger("click");
        $.uniform.update($("#divWechatAd [name=AdvertisingChannel][value=" + pageItem.AdvertisingChannel + "]").attr("checked", true));

        $.uniform.update($("#divWechatAd [name=WechatAdType]:checked").attr("checked", false));
        $("#divWechatAd [name=WechatAdType][value=" + pageItem.WechatAdType + "]").trigger("click");
        $.uniform.update($("#divWechatAd [name=WechatAdType][value=" + pageItem.WechatAdType + "]").attr("checked", true));

        if ($("#hidCheckAdvertiseStatus").val() == "0") {
            $('#divWechatAd input[name="AdvertisingChannel"][value="1"]').prop('disabled', true);
        }

        $("#divWechatAd #WeChatID").val(pageItem.WeChatID);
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
            if (pageItem.AdvertisingChannel == "1") {
                if ($("#hidCheckAdvertiseStatus").val() == "0") {
                    App.showTips("尚未启用本渠道");
                    Edit.editFunction(null, pageItem._pageItemIndex);
                    return false;
                }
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
        }
        if (pageItem.AdvertisingChannel == null || pageItem.AdvertisingChannel == "") {
            pageItem.AdvertisingChannel = 0;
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
        //广告渠道
        $("#divWechatAd input[type='radio'][name='AdvertisingChannel']").change(function () {
            var curPageItem = getCurPageItem();
            var channelValue = $("#divWechatAd input[type='radio'][name='AdvertisingChannel']:checked").val();
            if (channelValue == "1") {
                $("#divWechatAd #lblWechatAdType0").html("Banner视频广告");
                $("#divWechatAd #lblWechatAdType1").html("插屏广告");
                $("#divWechatAd #lblWechatAdID").html("广告code");
            } else {
                $("#divWechatAd #lblWechatAdType0").html("原生模板广告");
                $("#divWechatAd #lblWechatAdType1").html("banner广告");
                $("#divWechatAd #lblWechatAdID").html("微信广告id");
            }
            curPageItem.AdvertisingChannel = channelValue;
        });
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