
var Edit = function () {

    var form = $('#form');
    var _Saving = false;

    //保存
    var doSave = function () {
        var formJson = form.serializeObject();
        //首页显示兑换码入口
        if (formJson.IsShowRedeemIndex) {
            formJson.IsShowRedeemIndex = true;
        }
        //首页显示兑换码入口
        if (formJson.IsShowRedeemConfirm) {
            formJson.IsShowRedeemConfirm = true;
        }
        //首页显示兑换码入口
        if (formJson.IsShowCardLevelOnPrivilege) {
            formJson.IsShowCardLevelOnPrivilege = true;
        }       
        //轮播图
        var menuItemList = Slideshow.getMenuItemList();

        //首页菜单栏
        var pageItemList = Slideshow.getPageItemList();
        
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { model: formJson, slideShowModelList: menuItemList,pageMenuModelList: pageItemList },
            url: "/api/vip/memberPlusConfig/DoSavePage",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        window.location.reload();
                    });
                } else {
                    App.showTips(res.err, 1500, function () {
                        _Saving = false;
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
                _Saving = false;
            }
        });
    }

    //处理表单
    var handleForm = function () {

        //photo init        
        ImgUploader.Create(1, $("#divPageBuyPhoto"), "PageBuyPhoto", 2, 750, 196, 4, 750, 196);
        //ImgUploader.Create(1, $("#divItemPhoto"), "ItemPhoto", 2, 750, 196, 4, 750, 196);
                
        if ($("#divPageBuyPhoto").data("photo")) {
            MpTools.setPhotoVal("PageBuyPhoto", $("#divPageBuyPhoto").data("photo"));
        }
        //if ($("#divItemPhoto").data("photo")) {
        //    MpTools.setPhotoVal("ItemPhoto", $("#divItemPhoto").data("photo"));
        //}

        $('#btnSave').click(function () {
            if (_Saving) {
                return;
            }
            _Saving = true;
            doSave();
        });

    }

    return {
        init: function () {
            handleForm();
        },
    };
}();