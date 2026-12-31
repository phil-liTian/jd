//商品分类 新增/编辑

(function () {
    //初始化系统功能组件
    var resIDList = [];
    //列表内容集合
    var MenuItemList = [];


    //初始化上传图片控件
    function uploadInit() {
        var folder = "mc";
        App.uploadifive("PhotoForTopUploadify", "上传", 56, 25, "divQueueForUploadifya", folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + "/" + folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != photoWidth || ph != photoHeight) {
                            window.alert("图片宽度必须是" + photoWidth + "高度" + photoHeight);
                            return false;
                        }
                        if (resJSON.fileSize > 1024 * 1024) {
                            window.alert("图片大小必须小于1M");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + folder + "/" + App.getNewImage(folder + "/" + resJSON.filePath, 640, 1);
                        $("#imgPhotoForTop").attr("src", src);
                        $("#PhotoForTop").val(folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //删除图片
        $(document).delegate("#PhotoDelete", "click", function () {
            $("#imgPhotoForTop").attr("src", "");
            $("#PhotoForTop").val("");
        });
    }

    //保存 按钮点击
    function btnSave() {
        $('#btnSave').click(function () {
            var model = $("#form1").ToMVCData();

            //跳转链接控件处理
            var sysfuncRes = null;
            if (cType == 1 || (cType == 2 && model.IsSupportJumpOtherUrl.toLowerCase() == "true")) {
                sysfuncRes = $(".sysfunction").getSysfunctionResult();
                //TODO：因为 控件JS中有bug，所以需要额外加上“sysfuncRes.CmsType > 0”
                if (sysfuncRes.CmsType > 0 && sysfuncRes.success == false) {//选了系统功能或自定义链接，但是又没选完时提示
                    App.showTips(sysfuncRes.err);
                    return;
                }
            }
            if ($("#OpenDeliveryChannel").length > 0) {
                model.OpenDeliveryChannel = $('#OpenDeliveryChannel').bootstrapSwitch('state');
            }
            var pageContent = $('#divShow');
            App.blockUI(pageContent, false);

            var url = "/CustomerCategory/AddOrUpdate";
            if (productSource == 4) {   //公共商品库
                url = "/CustomerCategory/AddOrUpdatePCL";
            }
            if (isGroup) {
                url = "/PCL/CustomerCategory/AddOrUpdateGroup?mgroupId="+groupId;
            }
            $.ajax({
                type: "post",
                url: urlChange(url),
                data: { model: model, sysfunctionRes: sysfuncRes },
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (typeof result == "object") {
                        if (result.AlertMessage) {
                            App.showTips(result.AlertMessage, 2500);
                        }
                        else {
                            App.showTips("保存成功", 2500);
                        }
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                }
            });
        });
    }

    //初始化 跳转链接 控件
    function sysfunctionInit() {
        $(".sysfunction").commonSysfunction({
            domain: Menu.siteUrl_MP,//MP后台的域名http://mp-t.mallcoo.cn
            mallID: Menu.mallID,//MallID
            isEdit: $("#ID").val() > 0,//新增还是编辑
            showNoOption: true,////显示“无”选项
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: resIDList,//资源ID列表
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来

            }
        });

        //新增/修改 默认选中
        var sysID = 0;
        if (typeof (sysfunctionData) != "undefined" && sysfunctionData) {
            sysID = sysfunctionData.ID;
        }
        $(".sysfunction").setCommonSysfunction(0, sysfunctionData, sysID);
    }

    //绑定 （二级分类的 增/编 独有相关操作）
    function childInit() {
        $("#div_IsSupportJumpOtherUrl").show();
        sysfunctionShow();

        //支持跳转其他链接 开关切换事件
        $('#ckbIsSupportJumpOtherUrl').on('switchChange.bootstrapSwitch', function (event, state) {
            $("#IsSupportJumpOtherUrl").val($("#ckbIsSupportJumpOtherUrl").is(':checked'));
            sysfunctionShow();
        });
    }
    function sysfunctionShow() {
        if ($("#ckbIsSupportJumpOtherUrl").is(':checked')) {
            $("#div_Sysfunction").show();
        } else {
            $("#div_Sysfunction").hide();
        }
    }

    //绑定 （一级分类的 增/编 独有相关操作）
    function parentInit() {
        $("#div_Sysfunction").show();
    }

    //初始化
    function init() {
        //初始化上传图片控件
        uploadInit();

        //初始化 跳转链接 控件
        sysfunctionInit();

        //区分 一二级分类 的 独有初始化操作
        if (cType == 1) {
            //一级分类 初始化操作
            parentInit();
        }
        else if (cType == 2) {
            //二级分类 初始化操作
            childInit();
        }

        //绑定保存按钮点击事件
        btnSave();

        if ($("#OpenDeliveryChannel").length > 0) {
            $(document).delegate("#OpenDeliveryChannel", "switchChange.bootstrapSwitch", function () {
                if ($(this).is(':checked')) {
                    $("#DeliveryChannel_Div").show();
                }
                else {
                    $("#DeliveryChannel_Div").hide();
                }
            });
        }
    }

    var ccUpdate = {
        init: init,
    }
    window.ccUpdate = ccUpdate;
})();