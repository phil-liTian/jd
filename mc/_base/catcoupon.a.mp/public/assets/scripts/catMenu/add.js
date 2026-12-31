;
//初始化页面事件
var initEvent = function () {
    $('#btnRemoveIcon').click(function () {
        $("#imgIcon").attr('src', '');
        $("#IconUrl").val('');
    });
    //提交
    $("#btnSubmitExp").click(function () {

        if (!$("#menuShowName").val()) {
            alert("必须输入显示名称");
            return false;
        }

        if (!$("#IconUrl").val()) {
            alert("必须上传图标");
            return false;
        }

        //if (!$("#menuUrl").val()) {
        //    alert("必须输入Url");
        //    return false;
        //}
        
        //if (!$("#permissionSite").val() && !$("#permissionName").val() && !$("#serviceMarketId").val()) {
        //    alert("必须输入权限站点或者服务市场Id");
        //    return false;
        //}

        var channels = [];
        $('input[name="menuchannel"]:checked').each(function () {
            channels.push($(this).val());//向数组中添加元素  
        });
        if (channels.length == 0) {
            alert("请选择渠道");
            return false;
        }

        if ($("#selmenugroup").val() == "0") {
            alert("请选择分组");
            return false;
        }


        var systemType = $("#selSystemType").val();
        var miniParams = {
            AppId:systemType == "4" ? $("#miniAppId").val() : "",
            Path:systemType == "4" ? $("#miniPath").val() : "",
            ExtraData:systemType == "4" ? $("#miniExtraData").val() : "",
        };

        var isH5Channel = isSelectChannel(channels, 1);
        var isMiniAppChannel = isSelectChannel(channels, 2);
        var postData = {
            ID: $("#hidID").val(),
            MenuShowName: $("#menuShowName").val(),
            MenuType: $("#selMenuType").val(),
            SystemType: $("#selSystemType").val(),
            Icon: $("#IconUrl").val(),
            MenuUrl : $("#menuUrl").val(),
            PermissionSite: $("#permissionSite").val(),
            PermissionName: $("#permissionName").val(),
            PmsProductId: $("#pmsProductId").val(),
            CmsUserType: $("#selCmsUserType").val(),
            MenuGroupId: $("#selmenugroup").val(),
            Desc: $("#desc").val(),
            Weight: $("#weight").val(),
            IsH5Channel: isH5Channel,
            IsMiniAppChannel: isMiniAppChannel,
            MiniParams: miniParams
        };

        var pageContent = $('#configtable');
        var url = "/api/catcoupon/CatMenu/AddMenu";
        if ($("#hidID").val()) {
            url = "/api/catcoupon/CatMenu/UpdateMenu";
        }
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType : "application/json; charset=UTF-8",
            url: url,
            success: function (res) {
                console.log(res);
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        location.href = Menu.sitePath + "/CatMenu/List.html?searchGroupId=" + Add.searchGroupId;
                    });
                  
                } else {
                    alert("保存失败");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    });

    //系统类型跳转
    $('#selSystemType').change(function () {
        var systemType = $("#selSystemType").val();
        if ((systemType == "4")) {
            $(".miniparams").show();
        }
        else
        {
            $(".miniparams").hide();
        }
    });
}

var isSelectChannel = function (selectedChannels, channelValue) {
    if (selectedChannels.length == 0) return false;
    var channel = selectedChannels.filter(c => c == channelValue);
    var isChannel = false;
    if (channel && channel.length > 0) {
        isChannel = true;
    }
    return isChannel;
}

//获取小程序的信息
var getMenu = function (menuId, callback) {
    var postData = {
        id: menuId
    };
    var pageContent = $('#configtable');
    App.blockUI(pageContent, false);
    $.ajax({
        type: "POST",
        data: postData,
        url: "/api/catcoupon/CatMenu/GetMenu",
        success: function (res) {
            console.log(res);
            App.unblockUI(pageContent);
            if (!res.success) {
                App.showTips("加载数据失败，请稍后再试！");
                return false;
            }
            //填充页面的基本数据
            return callback(res.data);
        },
        error: function (res) {
            App.unblockUI(pageContent);
        }
    });
}

//加载上传图片信息360*360
var handleUploadifySmallImage = function () {
    imgUpload("IconUploadify", "上传", "divQueueForUploadifyIcon", "imgIcon", "IconUrl", 80,80);
}

var initAddEvent = function (menuId) {
    //填充数据
    getMenu(menuId, function (menu) {
        if (!menu) {
            return false;
        }
        $("#menuShowName").val(menu.MenuShowName);
        $("#IconUrl").val(menu.Icon);
        $("#menuUrl").val(menu.MenuUrl);
        $("#permissionSite").val(menu.PermissionSite);
        $("#permissionName").val(menu.PermissionName);
        $("#pmsProductId").val(menu.PmsProductId);
        $("#selCmsUserType").val(menu.CmsUserType);
        $("#selmenugroup").val(menu.MenuGroupId);
        $("#selMenuType").val(menu.MenuType);
        $("#selSystemType").val(menu.SystemType);
        $("#imgIcon").attr("src", Menu.GetImageUrl(menu.Icon, 40, 40));
        $("#desc").val(menu.Desc);
        $("#weight").val(menu.Weight);


        var miniParams = menu.MiniParams;
        if (menu.SystemType == "4") {
            $(".miniparams").show();
            $("#miniAppId").val(miniParams.AppId);
            $("#miniPath").val(miniParams.Path);
            $("#miniExtraData").val(miniParams.ExtraData);
        }
        else {

            $(".miniparams").hide();
        }

        //修改时候默认都是选中，数据库里数据没选中才去点击变成未选中,变通方式进行checkbox选中
        var checks = $('input[name="menuchannel"]');
        if (!menu.IsH5Channel) {
            $(checks[0]).trigger('click');
        }
        if (!menu.IsMiniAppChannel) {
            $(checks[1]).trigger('click');
        }
    });
}

var imgUpload = function (controlId, text, queueName, imgid, hiddenUrl, width, height) {
    App.uploadifive(controlId, text, 56, 25, queueName, App.img_folder, App.UpLoadType.File, function () {
        if (arguments[3] != null && arguments[2] != null) {
            var resJSON = eval('(' + arguments[3] + ')');
            if (resJSON.err == '') {
                var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                App.imgLoad(upUrl, function (pw, ph) {
                    if (pw != width && ph != height) {
                        ShowError('图片尺寸不符!');
                        return;
                    }
                    $("#" + imgid).attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#" + hiddenUrl).val(App.img_folder + "/" + resJSON.filePath);
                    $('#papayIcon').attr("photowidth", pw).attr("photoheight", ph);
                });
            }
            else {
                window.alert(resJSON.err);
            }
        }
    });
}

var selectedH5 = function () {
    //默认全部选中，点击以下miniapp后变成不选中，变通方式实现，默认选中H5
    var checks = $('input[name="menuchannel"]');
     $(checks[1]).trigger('click');
};

var Add = {
    menuId: 0,
    searchGroupId:0,
    //初始化页面
    init: function (menuId, searchGroupId) {
        this.menuId = menuId;
        this.searchGroupId = searchGroupId;
        handleUploadifySmallImage();
        if (menuId > 0) {//修改时候
            $("#hidID").val(menuId);
            initAddEvent(menuId);
        }
        else {//新增时候
            selectedH5();
        }
        initEvent();
    }
};