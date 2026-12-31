var Slideshow = (function () {
    //初始化系统功能组件
    var resIDList = [];
    //列表内容集合
    var MenuItemList = [];

    //首页菜单列表集合
    var PageItemList = [];

    //当前是否正在处理数据
    var isHandleing = false;

    //当前正在处理的集合 1：MenuItemList 2: PageItemList
    var type = 1;

    return {
        init: function () {
            console.log("Slideshow init");
            sysfunction();
        },
        
        getMenuItemList: getMenuItemList,
        getPageItemList: getPageItemList,
        setItemList: setItemList,

        addFuncItem: addFuncItem,
        editFuncItem: editFuncItem,
        confirmFuncItem: confirmFuncItem,
        delFuncItem: delFuncItem,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,
        reflashFuncItems: reflashFuncItems,
    }

    function getMenuItemList() {
        return MenuItemList;
    }

    function getPageItemList() {
        return PageItemList;
    }

    function setItemList(slideShowModelList, pageMenuModelList) {
        if (slideShowModelList && slideShowModelList != '') {
            MenuItemList = JSON.parse(slideShowModelList);
            type = 1;
            reflashFuncItems();
        }

        if (pageMenuModelList && pageMenuModelList != '') {
            PageItemList = JSON.parse(pageMenuModelList);
            type = 2;
            reflashFuncItems();
        }
    }

    //初始化“打开内容组件”
    function sysfunction() {
        $(".sysfunction").commonSysfunction({
            domain: Menu.siteUrl_MP,//MP后台的域名http://mp-t.mallcoo.cn
            mallID: $("#MallID").val(),//MallID
            isEdit: (opType == 2),//新增还是编辑
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: resIDList,//资源ID列表
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来

            }
        });
    }

    function setCurPageItem(item) {        
        switch (type) {
            case 1:
                MenuItemList.push(item);;
                break;
            case 2:
                PageItemList.push(item);;
                break;
            default:
                MenuItemList.push(item);;
                break;
        }
    }

    function getCurPageItem(index) {
        switch (type) {
            case 1:
                return MenuItemList[index];
                break;
            case 2:
                return PageItemList[index];
                break;
            default:
                return MenuItemList[index];
                break;
        }
    }
    //获取当前编辑组件中的ItemList
    function getCurItemList() {       
        switch (type) {
            case 1:
                return MenuItemList;
                break;
            case 2:
                return PageItemList;
                break;
            default:
                return MenuItemList;
                break;
        }
    }


    //根据类型设置添加选项
    function showFuncItemConfirm(item, editNum) {
        isHandleing = false;

        var action = !item ? "添加" : "编辑";

        switch (type) {
            case 1:
                ImgUploader.Create(1, $("#divItemPhoto"), "ItemPhoto", 2, 750, 196, 4, 750, 196);
                break;
            case 2:
                ImgUploader.Create(1, $("#divItemPhoto"), "ItemPhoto", 1, 80, 80, 4);
                break;
            default:
                ImgUploader.Create(1, $("#divItemPhoto"), "ItemPhoto", 2, 750, 196, 4, 750, 196);
                break;
        }
     

        $("#FuncItemName").closest("div").show();

        $("#labelFuncItemName").html("<span class='required'>*</span>名称：");
        $("#labelFuncItemPhoto").html("<span class='required'>*</span>图片：");

        var tips = "请上传 750PX*196PX，大小在 4M 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。";
        $("#divConfirm_FuncItem .spanPhotoTips").html(tips);

        //清空
        $("#itemNum").val("");
        $("#FuncItemName").val("");
        MpTools.setPhotoVal("ItemPhoto", "");
        MpTools.setPhotoVal("ItemTitlePhoto", "");
        //$("#hi_PhotoWidth").val(0);
        //$("#hi_PhotoHeight").val(0);

        if (!item) {//添加
            $("#divConfirm_FuncItem .sysfunction").emptyCommonSysfunction();
        }
        else {//编辑
            var _Photo = !item.Photo ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.Photo).replace("_50x50_1", "_75x19_3"));
            var _PhotoForName = !item.PhotoForName ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.PhotoForName).replace("_500x1_3", "_75x19_3"));
            //展现
            $("#itemNum").val(editNum);
            $("#FuncItemName").val(item.Name);
            MpTools.setPhotoVal("ItemPhoto", item.Photo);
            MpTools.setPhotoVal("ItemTitlePhoto", item.PhotoForName);
            //$("#hi_PhotoWidth").val(item.PhotoWidth);
            //$("#hi_PhotoHeight").val(item.PhotoHeight);

            $("#divConfirm_FuncItem .sysfunction").setCommonSysfunction(0, item.SysfunctionRes, item.SysfunctionResID);

        }

        $("#divConfirm_FuncItem .modal-title").text(action);
        $("#divConfirm_FuncItem").modal("show");

        isHandleing = false;
    }

    //添加列表项
    function addFuncItem(_type) {
        type = _type;
        if (_type==1 && getCurItemList().length >= 5) {
            App.showTips("最多可添加5项！");
            return;
        }
        //设备及检测
        showFuncItemConfirm();
    }
    function editFuncItem(num, _type) {
        type = _type;
        var itemList = getCurItemList();
        var index = num - 1;
        var item = itemList[index];

        showFuncItemConfirm(item, num);
    }
    //确认增加或修改列表项
    function confirmFuncItem() {
        if (isHandleing) {
            App.showTips("处理数据中，请稍等！");
            return;
        }
        isHandleing = true;


        var $obj = null;
        var sysfuncRes = $("#divConfirm_FuncItem .sysfunction").getSysfunctionResult();

        $obj = $("#divFuncItems_IndexMenu_"+type);

        if (util.isNullOrEmpty($("#FuncItemName").val())) {
            App.showTips("名称不能为空");
            isHandleing = false;
            return;
        }
        if (util.isNullOrEmpty($("#hi_ItemPhoto").val())) {
            App.showTips("请上传图片");
            isHandleing = false;
            return;
        }

        if (sysfuncRes.success == false) {//选了系统功能或自定义链接，但是又没选完时提示
            App.showTips(sysfuncRes.err);
            isHandleing = false;
            return;
        }

        if (sysfuncRes && sysfuncRes.success && sysfuncRes.CmsType == 2 && MpTools.isQQUrl(sysfuncRes.Url)) {
            var exMsg = "不支持qq.com域名！";
            App.showTips("无效的Url，" + exMsg + "请检查");
            isHandleing = false;
            return false;
        }

        var item = {};
        if ($("#itemNum").val() == "") {//添加
            setCurPageItem(item);
        }
        else {//编辑
            var index = $("#itemNum").val() - 1;
            item = getCurPageItem(index);            
        }

        item.Name = $("#FuncItemName").val().trim();

        item.Photo = $("#hi_ItemPhoto").val();
        var _Photo = !item.Photo ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.Photo).replace("_50x50_1", "_75x19_3"));
        //var photoWidth = $("#img_ItemPhoto").data("relwidth");
        //var photoHeight = $("#img_ItemPhoto").data("relheight");
        //$("#hi_PhotoWidth").val(photoWidth);
        //$("#hi_PhotoHeight").val(photoHeight);
        //item.PhotoWidth = photoWidth;
        //item.PhotoHeight = photoHeight;
        item.PhotoWidth = 75;
        item.PhotoHeight = 19;

        item.SysfunctionRes = sysfuncRes;
        item.ResDesc = sysfuncRes.ResDesc;
        var urlObj = $("#divConfirm_FuncItem .sysfunction").getSysfunctionByObj(sysfuncRes);
        if (sysfuncRes.CmsType == 0) {
            item.SysfunctionResID = 0;
        }
        item.Url = urlObj.Url || "";
        item.TarOption = urlObj.TarOption || "";

        //列表展现
        if ($("#itemNum").val() == "") {//添加
            reflashFuncItems();
        }
        else {//编辑
            var trIndex = $("#itemNum").val() - 1;
            var editTR = $obj.find("table tbody tr")[trIndex];
            $($(editTR).find("td:eq(3) img")).attr("src", _Photo);//图标
            $($(editTR).find("td:eq(1) .itemName-text")).text(item.Name);//名称
            //打开内容
            var contentx = item.ResDesc.length <= 16 ? item.ResDesc : (item.ResDesc.substring(0, 16) + "...");
            $($(editTR).find("td")[2]).text(contentx);
            $($(editTR).find("td")[2]).attr("title", item.ResDesc);//tooltip
        }
        $("#divConfirm_FuncItem").modal("hide");
    }

    //删除列表项
    function delFuncItem(obj, _type) {
        type = _type;
        var index = $($(obj).closest("tr").children()[0]).text() - 1;
        $(obj).closest("tr").remove();

        var itemList = getCurItemList();
        itemList.splice(index, 1);

        //刷新列表
        reflashFuncItems();
    }

    function moveFuncItem(updown, num) {
        var itemList, index;
        index = num - 1;
        itemList = getCurItemList(index);

        var isOK;
        if (updown == 1) {
            isOK = MpTools.moveUpItem(itemList, index);
        }
        else {
            isOK = MpTools.moveDownItem(itemList, index);
        }
        if (!isOK) {//第一行无法再上移
            return;
        }

        //刷新列表
        reflashFuncItems();
    }

    function moveUpFuncItem(num, _type) {
        type = _type;
        moveFuncItem(1, num);
    }

    function moveDownFuncItem(num, _type) {
        type = _type;
        moveFuncItem(2, num);
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems() {
        var $obj;
        var itemList = getCurItemList();

        $obj = $("#divFuncItems_IndexMenu_"+type);

        //展现列表项
        $obj.find("table tbody").empty();
        var num = 1;

        var template = $("#ejsFuncItemTR").html();
        $(itemList).each(function (index, item) {
            if (item.ResDesc == undefined) {
                item.ResDesc = "";
            }

            var html = new EJS({ text: template }).render({ data: item, num: num++,type:type });
            $obj.find("table tbody").append(html);
        });

        $obj.find("tr:eq(1) td:eq(4) a:eq(0)").attr("disabled", true);//第一行不允许上移
        $obj.find("tr:last td:eq(4) a:eq(1)").attr("disabled", true);//最后一行不允许下移
    }
})();