//电商浮标组件
function Buoy(pageItem) {
    //var currentPageItem=
    var isBuoyUpdateSysRes = false;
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
        // 获取当前选择项
        var pageItem = this.Data;
        isBuoyUpdateSysRes = true;
        if (pageItem.BuoyMenuItem == undefined || pageItem.BuoyMenuItem == null || pageItem.BuoyMenuItem.Photo == null || pageItem.BuoyMenuItem.Photo == "") {
            //  
            pageItem.BuoyMenuItem = {};
            pageItem.BuoyMenuItem.Photo = "sp_mall/66/vf/3e/ac-7019-48d2-9b9f-2d452a229b1d.png";
        }
        if (pageItem.BuoyMenuItem != null)
        {
            // 给赋值
            var currentItem = $("#divBuoy");
            var photoSrc = pageItem.BuoyMenuItem ? MpTools.getImgFullSrc(pageItem.BuoyMenuItem.Photo) : App.FullDefaultSrc;            
            currentItem.find("#img_TmplBuoyPhoto").attr("src", photoSrc);
            $(".dd-buoy img").attr("src", photoSrc);
            $("#img_TmplBuoyPhoto").parent("div").show();
            currentItem.find("#hi_TmplBuoyPhoto").val(pageItem.BuoyMenuItem.Photo);


            // 设置打开内容
            currentItem.find(".sysfunction").setCommonSysfunction(0, null, pageItem.BuoyMenuItem.SysfunctionResID);
            $(".dd-buoy #img_buoy").attr("src", photoSrc);

        }
        Edit.DraftBuoyId = pageItem.BuoyMenuItem.SysfunctionResID;

    }

    var valid = function () {

        return true;
    }
    // 初始化系统功能
    var handleSysfunction = function () {
        var _MallID = $("#MallID").val();
        var _ID = $("#ID").val();
        // 加载打开内容
        $("#divBuoy .sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: _MallID,
            isEdit: _ID > 0,
            resList: [],
            resIDList: [],
            supportKeyup: true,
            showMiniOption: true,// 显示小程序
            buoyItem:true,
            showNoOption: true,//显示“无”选项
            onChange: function () {
                var curPageItem = getCurPageItem();
                var sysfuncRes = $("#divBuoy .sysfunction").getSysfunctionResult();
                if (sysfuncRes.success) {
                    if (curPageItem.BuoyMenuItem == null) {
                        curPageItem.BuoyMenuItem = {};
                    }
                    curPageItem.BuoyMenuItem.PhotoWidth = 50;
                    curPageItem.BuoyMenuItem.PhotoHeight = 50;
                    curPageItem.BuoyMenuItem.Url = $("#divBuoy .sysfunction").getSysfunctionUrlByObj(sysfuncRes);
                    if (sysfuncRes.CmsType != 1) {
                        curPageItem.BuoyMenuItem.PhotoWidth = 0;
                    }
                    if (sysfuncRes.CmsType == 0) {
                        curPageItem.BuoyMenuItem.SysfunctionResID = 0;
                        curPageItem.BuoyMenuItem.Url = "";
                        Edit.DraftBuoyId = 0;
                    }
                } else {
                    Edit.DraftBuoyId = 0;
                }
            }
        });
    }

    var handle = function () {
        
        // 图片初始化
        MpTools.myUploadifive2("TmplBuoyPhoto", function (resJSON) {
            var $img = $("#img_TmplBuoyPhoto");
            var val = $img.closest(".row").find(".tmpl-buoy-photo").val()
            var curPageItem = getCurPageItem();
            if (curPageItem.BuoyMenuItem == null) {
                curPageItem.BuoyMenuItem = {};
            }
            curPageItem.BuoyMenuItem.Photo = val;
            curPageItem.BuoyMenuItem.Width = $img.attr("data-relwidth");
            curPageItem.BuoyMenuItem.Height = $img.attr("data-relheight");

            var imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 50, 50);
            
            $(".dd-buoy #img_buoy").attr("src", imgSrc);

        });
        // 删除图片
        $("#btn_RemoveTmplBuoyPhoto").click(function(){
            $(".dd-buoy #img_buoy").attr("src", App.FullDefaultSrc);
        });
        handleSysfunction(); 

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
    Buoy.prototype = new Super();
})();

var BuoyInstance = new Buoy();