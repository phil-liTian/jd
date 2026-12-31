/***
* Edit for Page
* 关于pageItemExt：是BasePageItem的子类，将各页面组件的方法按组件类型进行封装，。
* 首次进入页面时批量初始化，添加新组件时单个初始化，pageItemExt.Data指向pageItem，将pageItemExt放到数组进行管理，根据pageItemExt.Data._pageItemIndex定位。
* 组成：取数，编辑，显示，保存
***/
var Edit = function () {
    var form = $('#formInfo');

    var _MallID = $("#MallID").val();
    var _ID = parseInt($("#ID").val()) || 0;
    var _PlatForm = $("#platForm").val();
    var _PageType = $("#pageType").val();
    var _editAction = $("#editAction").val();
    var _CodeIDs = JSON.parse($("#CodeIDs").val());
    var _EjsIDs = JSON.parse($("#EjsIDs").val());
    var ejsPageItem = "ejsPageItem";
    var ejsID_SideBar = "ejsSideBar";
    var ejsID_NaviFloatBar = "ejsNaviFloatBar";

    var DraftBuoyId = 0;

    //实体
    var model = {};
    var pageItemExtList = [];
    //当前生效配置
    var onlineModel = null;
    var pageItemExtList_online = [];

    var _pubID = 0;//将要发布的草稿ID

    //各种状态
    var State = {
        isChangeCurData: false, //指示响应事件是否变更值，true变更，false不变更。用于左侧预览区域点击编辑时不回调修改数据
        canDoDefault: false, //是否可以使用默认配置
        isPosting: false, //是否正在提交，防js重复提交
        needSave: true, //发布前是否要保存草稿

        curStep: 0, //当前步骤：1|选择模权，2|编辑, 90|自定义首页，100|侧边栏编辑
        curPageAsse: 0, //当前组件类型
        curPageItemIndex: -1, //当前正在编辑的首页组件
        isEditingSideBar: false, //是否正在编辑侧边栏
        curBlockIndex: -1, //当前正在编辑的block序号
        isUpdateSysRes: true,//是否刷新当前项的系统功能数据
    };

    /* 功能模块不同类型展示不一样的数据 主要用于功能 */
    var FunctionModularMenu = {
        OperateModular: 0, // 0 功能模块(首页);1 功能模块(个人中心)
        FunctionModularHtml: ""
    }


    /*排序相关*/
    var sortField = "";
    var sortDirection = "";

    //组件类型
    var PageAsseEnum = {
        Fp: 1,
        Menu: 2,
        Navi: 5,
        Row: 9,

        BottomMenu: 11,
        Article: 12,
        Custom: 13,
        Empty: 14,
        Activity: 15,
        Discount: 16,
        Integral: 17,
        LongGraph: 18,
        Member: 19,
        DyLongGraph: 20,
        GoodsFlow: 21,
        UserInfo: 101,
        UserCard: 102,
        UserCardPlus: 103,
        ECommerce: 108,
        TuanSeckill: 109,
        Merchant: 110,
        Seckill: 111,
        GeneralSeckill: 112,
        ShopGoods: 113,
        Buoy: 114,
        AlipayMember: 115,
        VipMember: 116,
        VipBottomMenu: 117,
        VipInterests: 118,
        WaChatAdvert: 119,
        MedalTask: 120,
    };

    //全局设置
    var GlobalSetting = {
        handle: function () {
            $("#btnGlobalConfig").click(function () {

                var gConfig = GlobalSetting.getGlobalSetting();
                $("#GlobalBgColor").val(gConfig.BgColor);
                $("#GlobalBgColor").siblings('.coner-color').css("background-color", $('#GlobalBgColor').val());
                GoodPhoto.setPhotoValue($("#goodphoto_GlobalBgPhoto"), { Photo: gConfig.BgPhoto });
                var page = model.IndexPage;
                if ((page.PlatForm != 1 && page.PlatForm != 2) || page.PageType == 2) {
                    $("#formGConfig .tmpl-sub-iscollect").closest(".row").show();
                    if (!Edit.getIsChangeCurData() || gConfig.IsCollect) {
                        if (!$("#formGConfig .tmpl-sub-iscollect").is(":checked")) {
                            $("#formGConfig .tmpl-sub-iscollect").trigger("click");
                        }
                    }
                } else {
                    $("#formGConfig .tmpl-sub-iscollect").closest(".row").hide();
                }
                if (!Edit.getIsChangeCurData() || gConfig.IsGrayTheme) {
                    if (!$("#formGConfig .tmpl-sub-isgraytheme").is(":checked")) {
                        $("#formGConfig .tmpl-sub-isgraytheme").trigger("click");
                    }
                }
                if (!Edit.getIsChangeCurData() || gConfig.IsTurnOnHomeBtn !=1) {
                    if (!$("#formGConfig .tmpl-sub-isturnonhomebtn").is(":checked")) {
                        $("#formGConfig .tmpl-sub-isturnonhomebtn").trigger("click");
                    }
                }
                $("#divConfirm_GConfig").modal("show");
            });

        },

        getGlobalSetting: function () {
            if (!model.IndexPage.GlobalSetting) {
                model.IndexPage.GlobalSetting = {
                    BgColor: "",
                    BgPhoto: ""
                }
            }
            return model.IndexPage.GlobalSetting;
        },

        confirmGConfig: function () {
            var obj = GlobalSetting.getGlobalSetting();
            obj.BgColor = $("#GlobalBgColor").val();
            obj.IsCollect = $("#formGConfig .tmpl-sub-iscollect").is(":checked");
            obj.IsGrayTheme = $("#formGConfig .tmpl-sub-isgraytheme").is(":checked");
            obj.IsTurnOnHomeBtn = $("#formGConfig .tmpl-sub-isturnonhomebtn").is(":checked") ? 0 : 1;
            obj.BgPhoto = GoodPhoto.getPhotoValue($("#goodphoto_GlobalBgPhoto"), "GlobalBgPhoto");
            $("#divConfirm_GConfig").modal("hide");
            GlobalSetting.setGlobalSetting();
        },
        setGlobalSetting: function () {
            var obj = GlobalSetting.getGlobalSetting();
            $(".iphone .ibody").css("background-color", obj.BgColor);
            var bgImg = "";
            if (!(obj.BgPhoto == null || obj.BgPhoto == "")) {
                bgImg = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(obj.BgPhoto).replace("_50x50_1", "");
            }
            $(".iphone .ibody").css("background-image", "url(" + bgImg + ")");
        },
        setGlobalSettingOnline: function () {
            var obj = false;// onlineModel.IndexPage.GlobalSetting;
            if (!obj) {
                obj = {
                    BgColor: "",
                    BgPhoto: ""
                }
            }

            $(".iphone .ibody").css("background-color", obj.BgColor);
            var bgImg = "";
            if (obj.BgPhoto) {
                bgImg = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(obj.BgPhoto).replace("_50x50_1", "");
            }
            $(".iphone .ibody").css("background-image", "url(" + bgImg + ")");
        }
    };

    //组件通用设置
    var ItemCommon = {
        //改组件margin
        chgMarginTop: function (margin) {
            var pageItem = getCurPageItem();
            pageItem.MarginTop = margin;

            reflashLeft();
        },

        chgMarginLeft: function (margin) {
            var pageItem = getCurPageItem();
            pageItem.MarginLeft = margin;
            pageItem.MarginRight = margin;

            reflashLeft();
        },

        //改组件背景色
        chgBgColor: function (color) {
            var pageItem = getCurPageItem();
            pageItem.BgColor = color;

            reflashLeft();
        },

        //改组件文字颜色
        chgFontColor: function (color) {
            var pageItem = getCurPageItem();
            pageItem.FontColor = color;

            reflashLeft();
        },

        handle: function () {
            $('.colorinput').blur(function (e) {
                $(this).siblings('.coner-color').css("background-color", $(this).val());
            });
            $(".margin-top").inputmask("decimal", { digits: 0, allowMinus: false, max: 100 });

            $("#BgColor").change(function () {
                if (State.isChangeCurData) {
                    ItemCommon.chgBgColor($(this).val());
                }
            });
            $("#FontColor").change(function () {
                if (State.isChangeCurData) {
                    ItemCommon.chgFontColor($(this).val());
                }
            });
            $("#MarginTop").change(function () {
                if (State.isChangeCurData) {
                    var val = $(this).val();
                    if (!val) {
                        val = 0;
                    }
                    ItemCommon.chgMarginTop(val);
                }
            });
            $("#MarginLeft").change(function () {
                if (State.isChangeCurData) {
                    var val = $(this).val();
                    val = val || 0;
                    ItemCommon.chgMarginLeft(val);
                }
            });
        },

    };

    //模板数据
    var TemplateData = {
        //模板数据
        _NewDataDict: null,
        _TemplateDataList: {},
        getDefaultModel: function () {
            var modelJson;
            $.ajax({
                type: "POST",
                async: false,
                data: "mallID=" + _MallID,//+ "&platForm=" + _PlatForm + "&pageType=" + _PageType,
                url: "/PageV2/GetPageDataDefault",
                success: function (res) {
                    modelJson = res.data;
                },
                err: function (res) { },
            });
            if (!modelJson || !modelJson.VPage) {
                return null;
            }
            var aModel = modelJson.VPage;
            var resList = modelJson.ResList;
            aModel.IndexPage = aModel.Page;
            aModel.PageItemList = aModel.ExItemList;
            for (var i in aModel.PageItemList) {
                var pageItem = aModel.PageItemList[i];
                if (pageItem.PageAsse == 2) {
                    TemplateData.setTemplateMenuRes(pageItem, resList);
                }
            }
            TemplateData.setTemplateMenuUrl(aModel.PageItemList);

            return aModel;
        },

        initNewDataDict: function () {
            var val = $("#NewDataListJson").val();
            if (val) {
                arr = JSON.parse(val);
                TemplateData._NewDataDict = MpTools.getDict(arr, "PageAsse", function (key, item) {
                    return key + "x";//同一新组件有多个，当前只有菜单有两个
                });
            }
        },

        getTemplatePage: function (templateStyle) {
            
            var retObject = $.extend(true, {}, TemplateData._TemplateDataList[templateStyle].VPage.Page);
            if (retObject.BottomMenu) {
                retObject.BottomMenu._pageItemIndex = 999;
            }else if (retObject.VipBottomMenu) {
                retObject.VipBottomMenu._pageItemIndex = 9999;
            }
            return retObject;
        },

        getTemplatePageItems: function (templateStyle) {
            //自定义首页
            //if (templateStyle == 9 || templateStyle == 109) {
            //    model.PageItemList = [];
            //    return;
            //}
            //if (templateStyle == 9) {
            //    model.PageItemList = [{ PlatForm: 11, PageType: 1}];
            //} else {

            //}
            ;
            model.PageItemList = $.extend(true, [], TemplateData._TemplateDataList[templateStyle].VPage.ExItemList);

            var resList = $.extend(true, [], TemplateData._TemplateDataList[templateStyle].ResList);

            for (var i in model.PageItemList) {
                pageItem = model.PageItemList[i];
                pageItem._pageItemIndex = i;
                if (pageItem.PageAsse == 11) { // 固底菜单
                    pageItem._pageItemIndex = 999;
                }
                if (pageItem.PageAsse == 117) { // 付费会员固底菜单
                    pageItem._pageItemIndex = 9999;
                }

                if (pageItem.PageAsse == 5) {
                    pageItem.tmpSideBarButtonList = $.extend(true, [], pageItem.SideBarButtonList);//迭代克隆
                    pageItem.tmpSideBar = pageItem.SideBar;
                    pageItem.tmpSideBarTopPhoto = pageItem.SideBarTopPhoto;
                }

                if (pageItem.PageAsse == 2 && pageItem.MenuItemList) {
                    //设置资源
                    TemplateData.setTemplateMenuRes(pageItem, resList);
                }
            }
            
            initPageItemExts(model.PageItemList, model.IndexPage.BottomMenu);
        },

        getTemplateNavi: function (templateStyle) {
            templateStyle = templateStyle || 1;
            var data = TemplateData._TemplateDataList[templateStyle].VPage.ExItemList[0];
            return $.extend(true, {}, data);//迭代克隆以便直接引用
        },

        getTemplateUserInfo: function (templateStyle) {
            var userInfo = TemplateData._TemplateDataList[templateStyle].VPage.ExItemList[0];
            return userInfo;
        },

        setTemplateMenuRes: function (pageItem, resList) {
            var resIndex = 0;
            for (var m1 in pageItem.MenuItemList) {
                if (resIndex >= resList.length) {
                    break;
                }
                var item = pageItem.MenuItemList[m1];
                var aRes = resList[resIndex];
                if (aRes) {
                    aRes.success = true;
                }
                item.SysfunctionRes = aRes;
                resIndex++;
            }
            if (resIndex > 0) {
                resList.splice(0, resIndex);
            }
        },

        setTemplateMenuUrl: function (pageItemList) {
            if (!pageItemList) {
                return;
            }

            for (var i in pageItemList) {
                var pageItem = pageItemList[i];
                if (!pageItem || pageItem.PageAsse != 2 || !pageItem.MenuItemList) {
                    continue;
                }
                for (var j in pageItem.MenuItemList) {
                    var menuItem = pageItem.MenuItemList[j];
                    if (menuItem && !menuItem.Url && menuItem.SysfunctionRes) {
                        var urlObj = $("#divConfirm_FuncItem .sysfunction").getSysfunctionByObj(menuItem.SysfunctionRes);
                        menuItem.Url = urlObj.Url || "";
                        menuItem.TarOption = urlObj.TarOption || "";
                    }
                }
            }
        },

        init: function () {
            TemplateData.initNewDataDict();
            var templateDataJson = $("#TemplateDataJson").val();
            if (templateDataJson) {
                var pageType = parseInt($("#pageType").val());
                var list = JSON.parse(templateDataJson);
                for (var i in list) {
                    var key = list[i].VPage.Page.PageTemplateStyle;
                    for (var j = 0; j < list[i].VPage.ExItemList.length; j++) {
                        list[i].VPage.ExItemList[j].PageType = pageType;
                    }
                    TemplateData._TemplateDataList[key] = list[i];
                }
            }
            else {
                console.warn("获取模板默认数据失败");
            }

            $("#NewDataListJson").val("");
            $("#TemplateDataJson").val("");
        }

    };

    function getModel() {
        return model;
    }
    function getpageItemExtList() {
        return pageItemExtList;
    }
    function getPageType() {
        return _PageType;
    }

    function getOnePageItem(pageItemList, pageAsse) {
        var pageItem = null;
        for (var i in pageItemList) {
            var item = pageItemList[i];
            if (item.PageAsse == pageAsse) {
                pageItem = item;
                break;
            }
        }
        return pageItem;
    }
    function getNavi(isOnline) {
        //var tModel = isOnline ? onlineModel : model;
        var tModel = model;
        var pageItem = getOnePageItem(tModel.PageItemList, PageAsseEnum.Navi);
        if (pageItem && pageItem.SideBar == 2 && pageItem.IsVertical == null) {
            pageItem.IsVertical = true;
        }
        return pageItem;
    }
    function getFPhoto(isOnline) {
        //var tModel = isOnline ? onlineModel : model;
        var tModel = model;
        return getOnePageItem(tModel.PageItemList, PageAsseEnum.Fp);
    }
    function getBottomMenu(isOnline) {
        //var tModel = isOnline ? onlineModel : model;
        var tModel = model;
        if (!tModel || !tModel.IndexPage) {
            return null;
        }
        return tModel.IndexPage.BottomMenu;
    }

    function getVipBottomMenu() {
        var tModel = model;
        if (!tModel || !tModel.IndexPage) {
            return null;
        }
        var vipMemEn = model.PageItemList.find(x => x.PageAsse == 117);
        if (vipMemEn != null) {
            return vipMemEn;
        }
        return null;
    }

    function getCurPageItem() {
        if (State.curPageItemIndex == 999) {
            return getBottomMenu();
        } else if (State.curPageItemIndex == 9999) {
            return getVipBottomMenu();
        } else {
            return model.PageItemList[State.curPageItemIndex];
        }
    }
    function getCurPageItemExt() {
        ;
        for (var i in pageItemExtList) {
            var pageItemExt = pageItemExtList[i];
            if (pageItemExt.Data && pageItemExt.Data._pageItemIndex == State.curPageItemIndex) {
                return pageItemExt;
            }
        }
        return null;
    }
    function initPageItemExts(pageItemList, bottomMenu, isOnline) {
        var extList = isOnline ? pageItemExtList_online : pageItemExtList;
        extList.splice(0, extList.length);//清空
        for (var i in pageItemList) {
            var pageItem = pageItemList[i];
            var pageItemExt = getFactoryPageItemExt(pageItem);
            extList.push(pageItemExt);
        }

        if (bottomMenu) {
            var bottomMenuExt = getFactoryPageItemExt(bottomMenu);
            extList.push(bottomMenuExt);
        }
    }
    function addPageItemExt(pageItemExt) {
        pageItemExtList.push(pageItemExt);
    }
    function removePageItemExt(pageItemIndex) {
        
        var index = -1;
        for (var i in pageItemExtList) {
            var pageItemExt = pageItemExtList[i];
            if (pageItemExt.Data && pageItemExt.Data._pageItemIndex == pageItemIndex) {
                index = i;
                break;
            }
        }

        if (index >= 0) {
            pageItemExtList.splice(index, 1);
        }

    }

    function getFactoryPageItemExt(pageItem) {
        var pageItemExt;
        switch (pageItem.PageAsse) {
            case PageAsseEnum.Navi:
                pageItemExt = new Navi(pageItem);
                break;

            case PageAsseEnum.Fp:
                pageItemExt = new FPhoto(pageItem);
                break;

            case PageAsseEnum.Menu:
                pageItemExt = new VMenu(pageItem);
                break;

            case PageAsseEnum.Row:
            case PageAsseEnum.LongGraph:
                pageItemExt = new Row(pageItem);
                break;
            case PageAsseEnum.BottomMenu:
                pageItemExt = new BottomMenu(pageItem);
                break;

            case PageAsseEnum.Article:
                pageItemExt = new Article(pageItem);
                break;

            case PageAsseEnum.Custom:
                pageItemExt = new Custom(pageItem);
                break;

            case PageAsseEnum.Empty:
                pageItemExt = new EmptyPageItem(pageItem);
                break;


            case PageAsseEnum.UserInfo:
                pageItemExt = new UserInfo(pageItem);
                break;

            case PageAsseEnum.UserCard:
                pageItemExt = new UserCard(pageItem);
                break;

            case PageAsseEnum.UserCardPlus:
                pageItemExt = new UserCardPlus(pageItem);
                break;

            case PageAsseEnum.ECommerce:
                pageItemExt = new ECommerce(pageItem);
                break;

            case PageAsseEnum.TuanSeckill:
                pageItemExt = new TuanSeckill(pageItem);
                break;

            case PageAsseEnum.Seckill:
                pageItemExt = new Seckill(pageItem);
                break;

            case PageAsseEnum.GeneralSeckill:
                pageItemExt = new GeneralSeckill(pageItem);
                break;

            case PageAsseEnum.ShopGoods:
                pageItemExt = new ShopGoods(pageItem);
                break;

            case PageAsseEnum.Buoy:
                pageItemExt = new Buoy(pageItem);
                break;

            case PageAsseEnum.AlipayMember:
                pageItemExt = new AlipayMember(pageItem);
                break;

            case PageAsseEnum.Merchant:
                pageItemExt = new Merchant(pageItem);
                break;

            case PageAsseEnum.VipMember:
                pageItemExt = new VipMember(pageItem);
                break;

            case PageAsseEnum.VipBottomMenu:
                pageItemExt = new VipBottomMenu(pageItem);
                break;

            case PageAsseEnum.VipInterests:
                pageItemExt = new VipInterests(pageItem);
                break;

            case PageAsseEnum.WaChatAdvert:
                pageItemExt = new WeChatAdvertisement(pageItem);
                break;

            case PageAsseEnum.MedalTask:
                pageItemExt = new MedalTask(pageItem);
                break;

            case PageAsseEnum.Activity:
            case PageAsseEnum.Discount:
            case PageAsseEnum.Integral:
            case PageAsseEnum.Member:
            case PageAsseEnum.DyLongGraph:
            case PageAsseEnum.GoodsFlow:
                pageItemExt = new Flow(pageItem);
                break;

            default:
                break;
        }
        return pageItemExt;
    }

    //获取当前编辑组件中的ItemList
    function getCurItemList() {
        var list;
        var pageItem = getCurPageItem();
        if (State.curPageAsse == 5) {
            list = pageItem.tmpSideBarButtonList;
        }
        else if (State.curPageAsse == 1) {
            list = pageItem.PhotoInfoList;
        }
        else if (State.curPageAsse == 2) {
            list = pageItem.MenuItemList;
        }
        else if (State.curPageAsse == 11) {
            list = pageItem.ItemList;
        }
        return list;
    }

    function setCurBlockIndex(index) {
        State.curBlockIndex = index;
    }
    function getCurBlockIndex() {
        return State.curBlockIndex;
    }
    function setFlagUpdateSysRes(flag) {
        State.isUpdateSysRes = flag;
    }

    function getPageAsse(pageItemIndex) {
        if (pageItemIndex == 999) {//固底菜单
            return 11;
        }
        if (pageItemIndex == 9999) { // 付费会员固底
            return 117;
        }
        var pageItem = model.PageItemList[pageItemIndex];
        return pageItem.PageAsse;
    }

    function getPageItem(pageItemIndex) {
        if (pageItemIndex == 999) {//固底菜单
            return 11;
        }
        if (pageItemIndex == 9999) { // 付费会员固底
            return 117;
        }
        var vipItem = model.PageItemList[pageItemIndex];
        if (vipItem.PageAsse == 117) {
            pageItemIndex = pageItemIndex + 1;
            //return model.PageItemList[pageItemIndex];
        }
        return model.PageItemList[pageItemIndex];
    }

    function checkHasPageAsse(pageAsse) {
        var flag = false;

        $(model.PageItemList).each(function (index, item) {
            // console.log(item.TmplClass)
            if (item.PageAsse == pageAsse) {
                flag = true;
                return;
            }
        });
        return flag;
    }

    //初始化数据处理
    function initData() {
        if (_ID > 0) {
            model = JSON.parse($("#DraftModel").val());
            model.PageItemList = model.ExItemList;
            model.IndexPage = model.Page;
            $("#AppId").val(model.Page.AppId);
            if (!model.IndexPage.GlobalSetting) {
                model.IndexPage.GlobalSetting = {};
            }
            var navi = model.PageItemList[0];
            if (navi) {
                navi.tmpSideBarButtonList = $.extend(true, [], navi.SideBarButtonList);//迭代克隆
                navi.tmpSideBar = navi.SideBar;
                navi.tmpSideBarTopPhoto = navi.SideBarTopPhoto;
            }
            
            $(model.PageItemList).each(function (index, item) {
                item._pageItemIndex = index;
            });
            if (model.IndexPage.BottomMenu) {
                model.IndexPage.BottomMenu._pageItemIndex = 999;
            }
            var vipMemEn = model.PageItemList.find(x => x.PageAsse == 117);
            if (vipMemEn != null)
            {
                vipMemEn._pageItemIndex = 9999;
            }
            ;
        }
        else {
            model = {
                IndexPage: {
                    MallID: _MallID,
                    PlatForm: _PlatForm,
                    PageType: _PageType,
                    GlobalSetting: {},
                },
                PageItemList: []
            };

            var navi = {
                MallID: _MallID,
                PageAsse: PageAsseEnum.Navi,
                SideBarButtonList: [],
                tmpSideBarButtonList: [], //仅在取消时重新将SideBarButtonList赋值给tmpSideBarButtonList
                _pageItemIndex: 0,
                NaviLeftStyle: 1,
                NaviLeftAlign: 1,
                NaviRightStyle: 2,
                NaviRightCustomerButton: 1
            };
            if (_PageType == 1) {
                model.PageItemList.push(navi);
            }

            //线上数据 暂时注释
            //onlineModel = JSON.parse($("#OnlineModel").val());
            //onlineModel.PageItemList = onlineModel.ExItemList;
            //onlineModel.IndexPage = onlineModel.Page;
            //var onlineBottomMenu = onlineModel.IndexPage ? onlineModel.IndexPage.BottomMenu : null;
            //initPageItemExts(onlineModel.PageItemList, onlineBottomMenu);
        }
        initPageItemExts(model.PageItemList, model.IndexPage.BottomMenu);

        //清空hidden
        $("#OnlineModel").val("");
        $("#DraftModel").val("");
    }

    function getIsChangeCurData() {
        return State.isChangeCurData;
    }
    function setIsChangeCurData(flag) {
        return State.isChangeCurData = flag;
    }
    //设置侧边栏是否编辑中 true|editing,false|not editing
    function setSideBarEditingState(flag) {
        State.isEditingSideBar = flag;
    }

    //添加组件
    function addPageItem(pageAsse, templeteID, tmplClass, operateModular) {
        var pageItemList = model.PageItemList;
        var pageItem;

        if (pageAsse == 5) {
            pageItem = TemplateData.getTemplateNavi(1);
        }
        else if (pageAsse == 9 || pageAsse == 18) {
            pageItem = RowInstance.addPageItem(templeteID, tmplClass);
        }
        else {
            
            var key = pageAsse + (pageAsse == 2 && _PageType == 2 && pageAsse == 2 ? "x" : ""); //个人中心菜单不一样
            //个人中心功能模块
            if ((Edit.FunctionModularMenu.OperateModular == 1 || operateModular == 1) && pageAsse == 2) {
                key = "2x";
            }
            pageItem = $.extend(true, {}, TemplateData._NewDataDict[key]);
            var paseAsses = [15, 16, 17, 19, 20, 21];
            if (paseAsses.indexOf(pageAsse) > -1) {
                FlowInstance.addPageItem(pageItem);
            }
            if (pageAsse == 12) {
                pageItem.Content = "";
            }
        }

        //_pageItemIndex
        if (pageAsse == 5) {
            pageItem._pageItemIndex = 0;
            pageItemList.splice(0, 0, pageItem);
            fixSort();
        }
        //else if (pageAsse == 101 ) {
        //    pageItem._pageItemIndex = 0;
        //    pageItemList.splice(0, 0, pageItem);
        //    fixSort();
        //}
        else if (pageAsse == 11) {//底部
            pageItem._pageItemIndex = 999;
            model.IndexPage.BottomMenu = pageItem;
        }
        else if (pageAsse == 117) {//付费会员底部
            pageItem._pageItemIndex = 9999;
            model.PageItemList.push(pageItem);
        }
        else {
            if (pageAsse == 2) {
                if (Edit.FunctionModularMenu.OperateModular == 1 || operateModular == 1) {
                    pageItem.IndexMenuType = 1;
                } else {
                    pageItem.PageType
                    pageItem.IndexMenuType = 0;
                }
            }
            
            pageItem._pageItemIndex = pageItemList.length;
            pageItemList.push(pageItem);

            var vipBottomEn = {};
            //var _vipMemindex = pageItemList.findIndex(x => x.PageAsse == 117);
            //if (_vipMemindex > -1) {
            //   // pageItemList(vipBottomEn);
            //    vipBottomEn = pageItemList.splice(_vipMemindex, 1);
            //    pageItemList.push(vipBottomEn);
            //}
        }

        if (pageAsse == 103) {//付费会员
            model.IndexPage.UserCardPlus = pageItem;
        }
        if (pageAsse == 108) {//电商推广
            model.IndexPage.ECommerce = pageItem;
        }
        if (pageAsse == 109) {//团购秒杀
            model.IndexPage.TuanSeckill = pageItem;
        }
        if (pageAsse == 110) {//商户列表
            model.IndexPage.Merchant = pageItem;
        }
        if (pageAsse == 111) {//秒杀
            model.IndexPage.Seckill = pageItem;
        }
        if (pageAsse == 112) {//秒杀
            model.IndexPage.GeneralSeckill = pageItem;
        }
        if (pageAsse == 113) {//商品2.0
            model.IndexPage.ShopGoods = pageItem;
        }
        if (pageAsse == 114) {//浮标
            model.IndexPage.Buoy = pageItem;
        }
        if (pageAsse == 115) {//小程序会员卡
            model.IndexPage.AlipayMember = pageItem;
        }
        if (pageAsse == 116) {//付费会员会员卡
            model.IndexPage.VipMember = pageItem;
        }
        if (pageAsse == 117) {//付费会员底栏
            model.IndexPage.VipBottomMenu = pageItem;
        }
        if (pageAsse == 118) {//付费会员权益
            model.IndexPage.VipInterests = pageItem;
        }
        if (pageAsse == 119) {//付费会员权益
            model.IndexPage.WeChatAdvert = pageItem;
        }
        if (pageAsse == 120) {//勋章任务
            model.IndexPage.MedalTask = pageItem;
        }
        if (pageAsse == 14) {//辅助空白
            pageItem.Height = 10;
            pageItem.BgColor = "#F4F4F4"
        }

        var pageItemExt = getFactoryPageItemExt(pageItem);
        addPageItemExt(pageItemExt);
        return pageItem;
    }
    function removePageItem(pageItemIndex) {

        if (pageItemIndex == 999) {
            model.IndexPage.BottomMenu = null;
            return 999;
        } else if (pageItemIndex == 9999) {
            var vipMemindex = model.PageItemList.findIndex(x => x.PageAsse == 117);
            if (vipMemindex > -1) {
                //model.PageItemList[vipMemindex]
                model.PageItemList.splice(vipMemindex, 1);
            }
            return 9999;
        }


        var pageAsse = model.PageItemList[pageItemIndex].PageAsse;

        model.PageItemList.splice(pageItemIndex, 1);
        removePageItemExt(pageItemIndex);
        //重置pageItemIndex
        $(model.PageItemList).each(function (index, item) {
            item._pageItemIndex = index;
        });
        $(model.PageItemList).each(function (index, item) {
            if (item.PageAsse == 117) {
                item._pageItemIndex = 9999;
            }
        });
        return pageAsse;
    }

    function fixSort() {
        for (var i in model.PageItemList) {
            model.PageItemList[i]._pageItemIndex = i;
        }
    }
    function fixPageSort() {
        var $sortList = $("#pageItemList li.dd-sort");
        var fixIndex = $("#pageItemList li.dd-indexTop").length;
        $sortList.each(function (index, item) {
            $(item).data("pindex", index + fixIndex);
        });
    }
    //根据pageItemIndex重新排序
    function reSort() {
        //将页面组件data-pindex排序映射到PageItemList
        var fixIndex = $("#pageItemList li.dd-indexTop").length;//导航不参与排序
        var $sortList = $("#pageItemList li.dd-sort");
        $sortList.each(function (index, item) {
            var orgPIndex = $(item).data("pindex");//pageItem原序号
            var pageItem = model.PageItemList[orgPIndex];
            console.log(pageItem._pageItemIndex);
            pageItem._pageItemIndex = index + fixIndex;//pageItem新序号
            console.log(pageItem._pageItemIndex);

            $(item).data("pindex", index + fixIndex);//修正页面组件data-pindex
        });
        //根据_pageItemIndex进行数据排序
        model.PageItemList.sort(function (a, b) { return a._pageItemIndex - b._pageItemIndex });

        //修正当前编辑序号
        if ($("#pageItemList li.cur").length) {
            State.curPageItemIndex = $("#pageItemList li.cur").data("pindex");
        }
        console.log(State.curPageItemIndex);
    }

    function handleEdit() {
        $(".cancelbtn-inner").live("click", function () {
            cancelEditTmpl(true);
        });

        //工具栏按钮点击样式处理
        $(".cfg-btn-group li").click(function () {
            $(this).siblings().find("a").removeClass("active");
            $(this).find("a").not("a[disabled]").addClass("active");

        });

        //工具栏按钮mouseout事件
        $(".cfg-btn-group li").mouseout(function () {
            setTimeout(function () {
                $(".cfg-btn-group").find("a").removeClass("active");
            }, 600);
        });

        $("#PageSettingName").keyup(function () {
            if (validator.validPageSettingName()) {
                model.IndexPage.PageSettingName = $("#PageSettingName").val();
            }
        });

        $("#CopyPageSettingName").keyup(function () {
            var validOK = $("#CopyPageSettingName").val().trim() ? true : false;
            validator.showPageSettingNameValid($("#CopyPageSettingName"), validOK);
        });

        $("#divTemplateStyle").change(function () {
            //if (model.IndexPage.PageTemplateStyle > 0) {//已有时选另一个
            //    if (!confirm("修改模板样式将会覆盖当前的配置项，确定要更换吗？")) {//取消
            //        MpTools.selectRadio("TemplateStyle", model.IndexPage.PageTemplateStyle);
            //        return;
            //    }
            //}
            //变更模板相关数据
            var newTemplateStyle = $("#divTemplateStyle [name=TemplateStyle]:checked").val();

            if (_ID > 0) {
                model.IndexPage.PageTemplateStyle = newTemplateStyle;
            }
            else {
                model.IndexPage = TemplateData.getTemplatePage(newTemplateStyle);
                model.IndexPage.PageSettingName = $("#PageSettingName").val();
            }

            GlobalSetting.setGlobalSetting();

            TemplateData.getTemplatePageItems(newTemplateStyle);

            TemplateData.setTemplateMenuUrl(model.PageItemList);

            //左侧图片预览
            leftPreView();
        });

        $("#ThirdIndexUrl").keyup(function () {
            model.IndexPage.ThirdIndexUrl = $("#ThirdIndexUrl").val().trim();
        });
        $("#Remark").keyup(function () {
            $("#WordCount").text($("#Remark").val().length + "/200");
        });

        GlobalSetting.handle();


        ItemCommon.handle();

        //图片上传
        handleUploadifive();

        //初始化系统功能组件
        $(".sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: _MallID,
            isEdit: _ID > 0,
            resList: [],
            resIDList: [],
            supportKeyup: true,
            showNoOption: true,//显示“无”选项
            onChange: function () {
                if (State.isChangeCurData && State.isUpdateSysRes && State.curPageAsse == 5 && !State.isEditingSideBar) {//导航条，且不是在编辑侧边栏
                    //右侧系统功能
                    var naviExt = getCurPageItemExt();
                    naviExt.chgNaviRightSysRes();
                }

                if (State.curStep == 90) {
                    var thirdSysRes = $("#divConfirm_SysRes .sysfunction").getSysfunctionResult();
                    if (thirdSysRes.success) {
                        $("#ThirdSysResDesc").text(thirdSysRes.ResDesc);
                    }
                    else {
                        $("#ThirdSysResDesc").text("");
                    }
                    getSysResUrlByObj_Third(thirdSysRes, true);
                }
            }
        });

        //$(".make-switch").bootstrapSwitch();
        $("#DisplayHeight").inputmask("decimal", { digits: 0, allowMinus: false });

        var clip = new ZeroClipboard($("#aCopy"));
        // 当触发copy事件时，设置用于复制的文本数据
        clip.on("copy", function (e) {
            e.clipboardData.setData("text/plain", $("#SysResUrl").text());
        });

        var editor = $('#txtArticle').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Hr,Table',
            width: '720px',
            height: '380px',
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        try {
            editor.settings.blur = function () {
                var val = $("#txtArticle").xheditor().getSource();
                chgArticle(val);
            };
        }
        catch (ex) { console.warn(ex) };

        var swiper = new Swiper('.swiper-container', {
            pagination: '.swiper-pagination',
            paginationClickable: true
        });

        //组件设置初始值颜色
        $('#divItemCommon .colorpicker-component,#formGConfig .colorpicker-component,.colorinput').colorpicker({
            format: 'rgba'
        });
        var page = model.IndexPage;
        if (page.PageType == 3)
            $("#defaultConfig").hide();

    }

    function initEdit() {

        //if ($("#HasSetting").val() > 0) {//有数据
        //    $(".right-one").show();
        //    $("#divList").show();
        //    $("#divLog").show();
        //}
        //else {
        //    $(".right-one").hide();
        //    $("#divFirst").show();
        //    State.canDoDefault = true;
        //    $("#divLog").hide();
        //}

        $(".right-one").hide();
        $("#divFirst").show();
        State.canDoDefault = true;
        $("#divLog").hide();

        //显示已发布的内容
        if (!_ID) {
            leftPreView(true);
        }
        $("#pageItemList .dd-pop").empty();
        //滚动到功能按钮
        $("#pageItemList").scrollTop($("#pageItemList li.dd-card").height());

        if (_ID > 0) {
            var step = 2;
            var index = Tools.GetParam("itemIndex");
            var blockIndex = Tools.GetParam("blockIndex");
            edit(step, index, blockIndex, true);
        }
        else {
            $("#divList .btn-sm").hide();
            //GlobalSetting.setGlobalSettingOnline();
            edit();
        }

    }

    function getLoginTemplate() {
        var page = {

            PageSettingName: "",
            PageTemplateStyle: 1,
            PageType: 1,
            PlatForm: 11,
            PublishState: 0,
            Status: 1,
            ThirdIndexUrl: null,
            UpdateTime: "2019-12-23 11:51:04",
            Updator: null,
            UpdatorID: 0,
            UserCard: null,
            UserCardPlus: null,
            UserInfo: null,

        }
    }

    //按钮图标（首页菜单、侧边栏、固底菜单）展示尺寸都很小，且会随页面一起加载，统一限制 100KB
    var ItemPhotoMaxSizeKB = 100;
    //侧边栏“图片标题”：高 54PX 的横图，限制 200KB
    var ItemTitlePhotoMaxSizeKB = 200;

    //给 uploadifive 实例设置大小限制（单位KB，0 表示不限制）
    //uploadifive 内部按字节比较，且是在文件加入队列时就校验，超出限制不会发起上传，只回调 onError
    //这里直接改实例配置，不依赖 CDN 上 App.uploadifive 是否支持透传 options
    function applyUploadifiveSizeLimit(fileID, kb, getLimitKB) {
        var uploadifive = $("#" + fileID).data("uploadifive");
        if (!uploadifive || !uploadifive.settings) {
            return;
        }
        uploadifive.settings.fileSizeLimit = kb > 0 ? kb * 1024 : 0;
        uploadifive.settings.onError = function (errorType, file) {
            if (errorType == "FILE_SIZE_LIMIT_EXCEEDED") {
                var sizeKB = file && file.size ? Math.ceil(file.size / 1024) : 0;
                window.alert("图片大小约 " + sizeKB + "KB，超出 " + getLimitKB() + "KB 限制，请压缩后再上传。");
            }
            else {
                window.alert("上传失败，请重试。");
            }
        };
    }

    //按钮图标：首页菜单、侧边栏、固底菜单限制 100KB，其它类型不限制
    function setItemPhotoSizeLimit(kb) {
        applyUploadifiveSizeLimit("up_ItemPhoto", kb, function () {
            return ItemPhotoMaxSizeKB;
        });
    }

    //初始化图片上传控件
    function handleUploadifive() {
        //全局设置
        var pattern_GlobalBgPhoto = {
            whType: 2,
            width: 750,
            height: 0,
            mb: 4,
            sugWidth: 750,
            sugHeight: 1334
        };
        GoodPhoto.init($("#goodphoto_GlobalBgPhoto"), "GlobalBgPhoto", pattern_GlobalBgPhoto);

        //初始化图片上传控件
        $("#img_ItemPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_ItemPhoto", "上传", 56, 25, "div_QueueForUploadify_ItemPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (State.curPageAsse == 5) {
                            if (pw > 54 || ph > 54) {
                                window.alert("图片尺寸须在 54PX*54PX 以内，当前图片为 " + pw + "PX*" + ph + "PX，请调整后重新上传。");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }
                        else if (State.curPageAsse == 1) {
                            var height = getFocusPhotoHeight();
                            if (pw != 750 || ph != height) {
                                window.alert("图片尺寸须为 750PX*" + height + "PX，当前图片为 " + pw + "PX*" + ph + "PX，请调整后重新上传。");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }
                        else if (State.curPageAsse == 2) {
                            if (pw != 90 || ph != 90) {
                                window.alert("图片尺寸须为 90PX*90PX，当前图片为 " + pw + "PX*" + ph + "PX，请调整后重新上传。");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }
                        else if (State.curPageAsse == 11) {
                            if (pw != ph) {
                                window.alert("图片宽、高比例须为 1:1，当前图片为 " + pw + "PX*" + ph + "PX，请调整后重新上传。");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }

                        MpTools.setPhotoVal("ItemPhoto", App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //默认不限制，打开具体类型按钮的弹窗时再按类型设置大小
        setItemPhotoSizeLimit(0);
        $('#btn_RemoveItemPhoto').click(function () {
            MpTools.setPhotoVal("ItemPhoto", "");
            $("#hi_PhotoWidth").val(0);
            $("#hi_PhotoHeight").val(0);
        });

        //侧边栏图片标题
        $("#img_ItemTitlePhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_ItemTitlePhoto", "上传", 56, 25, "div_QueueForUploadify_ItemTitlePhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (ph != 54) {
                            window.alert("图片高度须为 54PX，当前图片为 " + pw + "PX*" + ph + "PX，请调整后重新上传。");
                            return false;
                        }
                        MpTools.setPhotoVal("ItemTitlePhoto", App.img_folder + "/" + resJSON.filePath);
                        $("#hi_ItemTitlePhoto").attr("data-relwidth", pw);
                        $("#hi_ItemTitlePhoto").attr("data-relheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        //侧边栏图片标题限制 200KB
        applyUploadifiveSizeLimit("up_ItemTitlePhoto", ItemTitlePhotoMaxSizeKB, function () {
            return ItemTitlePhotoMaxSizeKB;
        });
        $('#btn_RemoveItemTitlePhoto').click(function () {
            MpTools.setPhotoVal("ItemTitlePhoto", '');
            $("#hi_ItemTitlePhoto").attr("data-relwidth", 0);
            $("#hi_ItemTitlePhoto").attr("data-relheight", 0);
        });

    }

    function handleSort() {
        $("#pageItemList").sortable({
            items: ".dd-sort",
            axis: 'y',
            placeholder: "drag_placeholder",
            forcePlaceholderSize: true,
            dropOnEmpty: 0,
            stop: function () {
                console.log("sort changed");
                reSort();
            },
        });
        $("#pageItemList").sortable("enable");//启动整体拖拽
    }

    function getSysResUrlByObj_Third(sysRes, autoHeader) {
        if (!sysRes.success) {
            $("#SysResUrl").text("");
            return;
        }

        $.ajax({
            type: "POST",
            data: sysRes,
            url: "/Sysfunction/GetSysfunctionUrlByObj",
            success: function (res) {
                if (res && res.success && res.data) {
                    var resUrl = (autoHeader && res.data.Url.indexOf("http") != 0 ? "https:" : "") + res.data.Url;
                    $("#SysResUrl").text(resUrl);
                }
                else {
                    $("#SysResUrl").text("");
                }
            },
            error: function (res) {
                $("#SysResUrl").text("");
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    function getSysResUrlByObj(sysRes, autoHeader) {
        var resUrl = "";
        if (!sysRes.success) {
            return resUrl;
        }

        $.ajax({
            type: "POST",
            async: false,
            data: sysRes,
            url: "/Sysfunction/GetSysfunctionUrlByObj",
            success: function (res) {
                if (res && res.success && res.data) {
                    resUrl = (autoHeader && res.data.Url.indexOf("http") != 0 ? "https:" : "") + res.data.Url;
                }
            },
            error: function (res) {
                console.warn('getSysResUrlByObj 操作失败，请稍后重试！');
            }
        });
        return resUrl;
    }

    function chgArticle(val) {
        var pageItem = getCurPageItem();
        pageItem.Content = val;
        reflashLeft();
    }


    //添加功能组件
    function addFunction(pageAsse, templateID, tmplClass, modularIndex) {
        ;
        //初始设置为0
        Edit.FunctionModularMenu.OperateModular = 0;
        //新增 个人中心首页
        if (pageAsse == 2 && modularIndex == 1) {
            Edit.FunctionModularMenu.OperateModular = 1;
        }
        var pageItem, html;
        if (pageAsse == 1 && $("#btnAddFunction").attr("disabled")) {
            return false;
        }
        if (pageAsse == 5 && $("#btnAddNavi").attr("disabled")) {
            return false;
        }
        if (pageAsse == 11 && $("#btnAddBottomMenu").attr("disabled")) {
            return false;
        }
        if (pageAsse == 101 && $("#btnAddUserInfo").attr("disabled")) {
            return false;
        }
        if (pageAsse == 102 && $("#btnAddUserCard").attr("disabled")) {
            return false;
        }
        if (pageAsse == 103 && $("#btnAddUserCardPlus").attr("disabled")) {
            return false;
        }
        if (pageAsse == 108 && $("#btnAddECommerce").attr("disabled")) {
            return false;
        }
        //if (pageAsse == 109 && $("#btnAddTuanSeckill").attr("disabled")) {
        //    return false;
        //}
        //if (pageAsse == 110 && $("#btnAddMerchantList").attr("disabled")) {
        //    return false;
        //}
        if (pageAsse == 14 && $("#btnAddEmptyPageItem").attr("disabled")) {
            return false;
        }
        if (pageAsse == 15 && $("#btnAddActivity").attr("disabled")) {
            return false;
        }
        if (pageAsse == 16 && $("#btnAddDiscount").attr("disabled")) {
            return false;
        }
        if (pageAsse == 17 && $("#btnAddIntegral").attr("disabled")) {
            return false;
        }
        if (pageAsse == 18 && $("#btnAddLongGraph").attr("disabled")) {
            return false;
        }
        if (pageAsse == 19 && $("#btnAddMember").attr("disabled")) {
            return false;
        }
        if (pageAsse == 20 && ($("#btnAddDyLongGraph").attr("disabled") || $("#btnAddGoods").attr("disabled"))) {
            return false;
        }
        if (pageAsse == 21 && ($("#btnAddGoods").attr("disabled") || $("#btnAddDyLongGraph").attr("disabled"))) {
            return false;
        }
        if (pageAsse == 108 && $("#btnAddECommerce").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 109 && $("#btnAddTuanSeckill").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 110 && $("#btnAddMerchantList").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 111 && $("#btnAddSeckill").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 112 && $("#btnAddGeneralSeckill").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 114 && $("#btnAddBuoy").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 115 && $("#btnAddAlipayCard").attr("disabled") ) {
            return false;
        }
        if (pageAsse == 116 && $("#btnAddVipCardMember").attr("disabled")) {
            return false;
        }
        if (pageAsse == 117 && $("#btnAddVipBottomMenu").attr("disabled")) {
            return false;
        }
        if (pageAsse == 118 && $("#btnAddVipInterests").attr("disabled")) {
            return false;
        }
        if (pageAsse == 119 && $("#btnAddWechatAd").attr("disabled")) {
            return false;
        }
        if (pageAsse == 120 && $("#btnAddMedal").attr("disabled")) {
            return false;
        }
        ;
        pageItem = addPageItem(pageAsse, templateID, tmplClass, Edit.FunctionModularMenu.OperateModular);
        html = getEJS(pageItem, null, Edit.FunctionModularMenu.OperateModular);
        if (pageAsse == 9 || pageAsse == 18) {//行组件
            //if (_PlatForm == 11 && _PageType == 1) {//小程序首页配置
            //if ( _PageType == 1) {//小程序首页配置
                $(" .mc-sysfunction-cmstype-miniprogram").show();
            //}

            $(html).find("saveCur-inner").remove();
        }
        else if (pageAsse == 11 || pageAsse == 117) {//固底菜单
            var emptyBottom = '<li style="height:100px;" class="dd-bottommenu-ex"></li>';
            html = emptyBottom + html;
        }


        //if (pageAsse == 5 || (_PageType == 2 && pageAsse == 101)) {
        //if (pageAsse == 5 ||  pageAsse == 101) {
        if (pageAsse == 5) {
            $('#pageItemList .dd-card').after(html);
        }
        else if ($('#pageItemList .dd-bottommenu-ex').length == 0) {
            $('#pageItemList').append(html);
        }
        else {
            $('#pageItemList .dd-bottommenu-ex').before(html);
        }

        if (pageAsse == 5) {
            fixSort();
            fixPageSort();
        }

        editFunction(null, pageItem._pageItemIndex, modularIndex, null, true);
        reflashLeft();
        if (pageAsse == 9 || pageAsse == 18) {
            initAnimation();
        }

        showAreaByStep(State.curStep, pageAsse);

        //滚动到新加功能所在位置
        if (pageAsse == 5) {
            $("#cfg-module").scrollTop(0);
        } else {
            $("#cfg-module").scrollTop($("#pageItemList")[0].scrollHeight);
        }
    }

    //复制到悬浮
    function reflashFloatSideBar(isPublished) {
     
        var navi = getNavi(isPublished);
        var focusPhoto = getFPhoto(isPublished);
        if (!navi) {
            return;
        }

        $(".posfix-top .dd-indexTop").remove();
        $(".posfix-top").append($("#pageItemList .dd-indexTop").clone());

        $("#pageItemList .dd-indexTop").show();//导航后期的展现处理：只要有导航悬浮都透明，无悬浮效果才显示#pageItemList .dd-indexTop
        $(".posfix-top").hide();
        $(".posfix-top .dd-indexTop").hide();
        $(".posfix-top .dd-indexTop").removeClass("posAb-top");


        //全屏时，有悬浮，导航悬浮透明
        if (focusPhoto && focusPhoto.FocusPhotoStyle == 3) {
            $("#pageItemList .dd-indexTop").hide();//透明

            $(".posfix-top").show();
            $(".posfix-top .dd-indexTop").show();
            $(".posfix-top .dd-indexTop").addClass("posAb-top");
        }
        else if (navi.SideBar == 2 && !navi.IsNaviFloat) {//非全屏且悬浮侧边栏、且没开启导航悬浮时，有悬浮，导航不悬浮
            $(".posfix-top").show();
            $(".posfix-top .dd-indexTop").hide();
        }
        else if (navi.IsNaviFloat) {//开启导航悬浮时，有悬浮，导航悬浮透明
            $("#pageItemList .dd-indexTop").hide();//透明

            $(".posfix-top").show();
            $(".posfix-top .dd-indexTop").show();
            $(".posfix-top .dd-indexTop").addClass("posAb-top");
        }

        if ($("#pageItemList .dd-indexTop").hasClass("cur")) {
            $(".posfix-top .dd-indexTop").addClass("cur");
        }
        else {
            $(".posfix-top .dd-indexTop").removeClass("cur");
        }

        var black = !$(".posfix-top .dd-indexTop").hasClass("posAb-top");
        NaviInstance.blackOrWhiteNaviImg(black, navi.NaviRightCustomerButton);
    }

    //右侧功能模块的添加编辑，控制预览区、编辑区（点击预览区项时编辑，添加删除组件时编辑，选择模块下一步时编辑）
    function editFunction(obj, pIndex, modularIndex, ddIndex, isNewAdd) {
        var pageItemIndex = obj ? $(obj).closest("li").data('pindex') : pIndex;
        if (ddIndex != 1) {
            //设置当前编辑组件index
            State.curPageItemIndex = pageItemIndex;
            //var pageAsse = getPageAsse(pageItemIndex);
        } else {
            pageItemIndex = State.curPageItemIndex;
        }
        //var pageItem = getPageItem(pageItemIndex);
        var pageItem = 0;
        if (pageItemIndex == 999) {//固底菜单
            pageItem = 11;
        } else if (pageItemIndex == 9999) { // 付费会员固底
            pageItem = 117;
        } else {
            var vipItem = model.PageItemList[pageItemIndex];
            if (vipItem && vipItem.PageAsse == 117) {
                pageItemIndex = pageItemIndex + 1;
                //return model.PageItemList[pageItemIndex];
            }
            pageItem = model.PageItemList[pageItemIndex];
            State.curPageItemIndex = pageItemIndex;
        }
        //增加 默认值
        if ( !pageItem ) return

        var pageAsse = pageItem == 11 ? 11 : (pageItem == 117 ? 117 : pageItem.PageAsse);
        $("#spPageAsse21").hide();
        $("#spPageAsse22").hide();
        if (pageAsse == 2 && $.inArray(pageItem.IndexMenuStyle, [5, 4, 3]) > -1) {
            $("#spPageAsse21").show();
        }
        if (pageAsse == 2 && $.inArray(pageItem.IndexMenuStyle, [101, 102, 103]) > -1) {
            $("#spPageAsse22").html("列表导航<span style='color: red;'>（H5端不可与“图文导航/小程序组件”同时使用）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 101) {
            $("#spPageAsse22").html("会员信息<span style='color: red;'>（H5端不可与“图文导航/小程序组件”同时使用，建议在个人中心页使用）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 102) {
            $("#spPageAsse22").html("会员卡<span style='color: red;'>（H5端不可与“图文导航/小程序组件”同时使用）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 103) {
            $("#spPageAsse22").html("付费会员卡<span style='color: red;'>（H5端不可与“图文导航/小程序组件”同时使用）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 108) {
            $("#spPageAsse22").html("电商推广组件<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 109) {
            $("#spPageAsse22").html("团购组件<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 110) {
            $("#spPageAsse22").html("商户列表组件<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 111) {
            $("#spPageAsse22").html("限时秒杀<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 112) {
            $("#spPageAsse22").html("普通秒杀<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 113) {
            $("#spPageAsse22").html("商品配置2.0<span style='color:grey;'>建议该组件放再最后一个</span><span style='color: red;'>（仅在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 114) {
            $("#spPageAsse22").html("浮标<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 115) {
            $("#spPageAsse22").html("小程序卡<span style='color: red;'>（仅支持在小程序端展示）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 116) {
            $("#spPageAsse22").html("付费会员卡片模板配置<span style='color: red;'>（若未开通付费会员功能，请勿使用改组件）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 117) {
            $("#spPageAsse22").html("付费会员底栏模板配置<span style='color: red;'>（若未开通付费会员功能，请勿使用改组件）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 118) {
            $("#spPageAsse22").html("付费会员权益配置<span style='color: red;'>（若未开通付费会员功能，请勿使用改组件）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 119) {
            $("#spPageAsse22").html("微信流量主<span style='color: red;'>（仅支持微信小程序）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 120) {
            $("#spPageAsse22").html("勋章任务<span style='color: red;'>（仅支持微信小程序）</span>");
            $("#spPageAsse22").show();
        }
        if (pageAsse == 19) {
            $("#spPageAsse22").html("会员卡片<span style='color: red;'>（仅支持在小程序端展示，建议在非个人中心页面使用）</span>");
            $("#spPageAsse22").show();
        }

        
        //初始设置为0默认
        Edit.FunctionModularMenu.OperateModular = 0;
        if (pageAsse == 2 && (modularIndex == 1 || pageItem.IndexMenuStyle == "101" || pageItem.IndexMenuStyle == "102" || pageItem.IndexMenuStyle == "103")) {
            Edit.FunctionModularMenu.OperateModular = 1;
            modularIndex = 1;
        }

        State.curPageAsse = pageAsse;
         // 找是否有
        var _pageItemIndex = pageItemIndex;
        if (isNewAdd) {
            var vipBottonEn = model.PageItemList.find(x => x.PageAsse == 117);
            if (vipBottonEn != null) {
                _pageItemIndex = _pageItemIndex - 1;
            }
        }
        //var obj = (State.curPageAsse != 11 && State.curPageAsse != 117) ? $('#pageItemList li.dd-function:eq(' + _pageItemIndex + ') .dd-pop a:first') : $('#pageItemList li.dd-bottommenu .dd-pop a:first');
        var obj = $('#pageItemList li.dd-function:eq(' + _pageItemIndex + ') .dd-pop a:first');
        if (State.curPageAsse == 11 || State.curPageAsse == 117) {            
            obj = $('#pageItemList li .dd-bottommenu .dd-pop a:first');
        }
        //选中效果
        if ($(obj).closest("li").hasClass("cur") == false) {
            $('#pageItemList li').removeClass("cur");
            $('#pageItemList li .dd-cur').hide();
            $(obj).closest("li").addClass("cur");
            $(obj).closest("li").find('.dd-cur').show();
        }
        if (pageAsse == 9 || pageAsse == 18) {
            console.log($(obj).closest("li").find(".tempItem").attr("class"));
        }

        //预览区
        showAreaByStep(State.curStep, pageAsse, Edit.FunctionModularMenu.OperateModular);

        var pageItemExt = getCurPageItemExt();
        State.isChangeCurData = false;

        //通用属性
        if ($.inArray(pageAsse, [1, 5, 9, 18]) < 0) {
            editItemCommon(pageItemExt.Data);
        }
        //if (pageAsse == 2) {
        //    pageItemExt.init();
        //}
        pageItemExt.editPageItem();
        State.isChangeCurData = true;

        $("#display-con").scrollTop(0);//右侧内容编辑区域滚动到顶部

    }

    function confirmDelFunction(obj) {
        $('#divConfirm_DelFunction').modal('show');
        $("#btnDelFunction").unbind("click").bind("click", function () {
            //$("#IsNaviFloat").click()
            delFunction(obj);
        });
        event.stopPropagation();
    }

    function delFunction(obj) {
        
        var pageItemIndex = $(obj).closest("li").data('pindex');
        //数据处理
        var pageAsse = removePageItem(pageItemIndex);

        var isCurChanged = false;
        //删除当前编辑组件时，选中上一组件
        if ($(obj).closest("li").hasClass("cur")) {
            if (pageItemIndex == 999) {
                State.curPageItemIndex = model.PageItemList.length - 1;
            }
            else if (pageItemIndex == 9999)
            {
                State.curPageItemIndex = 0;
            }
            else if (State.curPageItemIndex > 0) {
                State.curPageItemIndex -= 1;
            }
            isCurChanged = true;
        }
        //删除前面组件时State.curPageItemIndex-1
        else if (pageItemIndex < State.curPageItemIndex) {
            State.curPageItemIndex -= 1;
        }
        if (pageAsse == 114) {
            isCurChanged = true;
            State.curPageItemIndex = 0;
        }

        $(obj).closest("li").remove();
        if (pageItemIndex == 999 || pageItemIndex == 9999) {
            $("li.dd-bottommenu-ex").remove();
        }
        resetFunctionIndex();
        if (pageAsse == PageAsseEnum.Navi) {
            $("#btnAddNavi").attr("disabled", false);
        }
        else if (pageAsse == PageAsseEnum.Fp) {
            $("#btnAddFunction").attr("disabled", false);
        }
        else if (pageAsse == 101) {
            $("#btnAddUserInfo").attr("disabled", false);
        }
        else if (pageAsse == 102) {
            $("#btnAddUserCard").attr("disabled", false);
        }
        else if (pageAsse == 103) {
            $("#btnAddUserCardPlus").attr("disabled", false);
        }
        else if (pageAsse == 108) {
            $("#btnAddECommerce").attr("disabled", false);
        }
        else if (pageAsse == 109) {
            $("#btnAddTuanSeckill").attr("disabled", false);
        }
        else if (pageAsse == 110) {
            $("#btnAddMerchantList").attr("disabled", false);
        }
        else if (pageAsse == 111) {
            $("#btnAddSeckill").attr("disabled", false);
        }
        else if (pageAsse == 112) {
            $("#btnAddGeneralSeckill").attr("disabled", false);
        }
        else if (pageAsse == 113) {
            $("#btnAddShopGoods").attr("disabled", false);
        }
        else if (pageAsse == 114) {
            $("#btnAddBuoy").attr("disabled", false);
        }
        else if (pageAsse == 115) {
            $("#btnAddAlipayCard").attr("disabled", false);
        }
        else if (pageAsse == 116) {
            $("#btnAddVipCardMember").attr("disabled", false);
        }
        else if (pageAsse == 117 || pageAsse == 9999) {
            $("#btnAddVipBottomMenu").attr("disabled", false);
        }
        else if (pageAsse == 118) {
            $("#btnAddVipInterests").attr("disabled", false);
        }
        else if (pageAsse == 119) {
            $("#btnAddWechatAd").attr("disabled", false);
        }
        else if (pageAsse == 120) {
            $("#btnAddMedal").attr("disabled", false);
        }
        else if (pageAsse == 999) {
            $("#btnAddBottomMenu").attr("disabled", false);
        } else if (pageAsse == 15) {
            $("#btnAddActivity").attr("disabled", false);
        } else if (pageAsse == 16) {
            $("#btnAddDiscount").attr("disabled", false);
        } else if (pageAsse == 17) {
            $("#btnAddIntegral").attr("disabled", false);
        } else if (pageAsse == 18) {
            $("#btnAddLongGraph").attr("disabled", false);
        } else if (pageAsse == 19) {
            $("#btnAddMember").attr("disabled", false);
        } else if (pageAsse == 20 || pageAsse == 21) {
            $("#btnAddDyLongGraph").attr("disabled", false);
            $("#btnAddGoods").attr("disabled", false);
        }
        //else if (pageAsse == 21) {
        //    $("#btnAddGoods").attr("disabled", false);
        //}
        showTools();
        if (model.PageItemList.length == 0) {
            State.curPageAsse = -2;
            showAreaByStep(State.curStep, State.curPageAsse);
            return;
        }

        //编辑
        if (isCurChanged) {
            editFunction(null, State.curPageItemIndex);
        }
    }

    //重置页面组件序号，piindex与数据pageItemIndex一致，删除或移动时调用
    function resetFunctionIndex() {
        $("#pageItemList li.dd-function:not(.dd-bottommenu)").each(function (index, item) {
            $(item).data("pindex", index);
        });
    }
    //添加页面组件时html添加index
    function addFunctionIndex(pageItemIndex) {
        var item = $('#pageItemList li.dd-function:eq(' + pageItemIndex + ')');
        item.data("pindex", index);
    }

    function editItemCommon(pageItem) {
        $("#MarginTop").val(pageItem.MarginTop);
        $("#MarginLeft").val(pageItem.MarginLeft);
        $("#BgColor").val(pageItem.BgColor);
        $("#BgColor").siblings('.coner-color').css("background-color", $('#BgColor').val());
        $("#FontColor").val(pageItem.FontColor);
        $("#FontColor").siblings('.coner-color').css("background-color", $('#FontColor').val());
    }

    function beginEditTmpl(pageItemIndex) {
        $('#pageItemList li.dd-function:eq(' + pageItemIndex + ') .cancel-inner').show();//显示取消按钮
        $('#pageItemList li.dd-function:eq(' + pageItemIndex + ') .dd-pop').hide();
        $('#pageItemList li.dd-function:eq(' + pageItemIndex + ') .dd-cur').hide();
        $('#pageItemList li.dd-function:eq(' + pageItemIndex + ') .dd-pop').addClass("disabled");
    }
    function cancelEditTmpl(bRemoveCur) {
        $("#divRow").hide();
        if (bRemoveCur) {
            $('#pageItemList li.dd-function.dd-row').removeClass("cur");
        }
        $('#pageItemList li.dd-function.dd-row .dd-pop').removeClass("disabled");
        $('#pageItemList li.dd-function.dd-row .cancel-inner').hide();
        $('#pageItemList li.dd-function.dd-row .tmpl-block.current').removeClass("current");
        $('#pageItemList li.dd-function.dd-row .tmpl-block .editMask').remove();

        State.curBlockIndex = -1;
    }

    //隐藏功能内容
    function hideFuncContent() {
        //全部隐藏
        $("#divFunctionStyle").hide();
        $(".funcTitle").hide();
        $("#Name").closest(".row").hide();
        $("#goodphoto_MenuTopPhoto").closest(".row").hide();

        $("#CmsType").closest(".row").hide();
        $("#SysFunc").closest(".row").hide();
        $("#FuntionURL").closest(".row").hide();
        $("#divFuncItems_FocusPhoto").closest(".row").hide();
    }

    function getFocusPhotoHeight() {
        var height = null;
        var focusPhotoStyle = $("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").val();
        if (focusPhotoStyle == 1) {
            height = 320;
        }
        else if (focusPhotoStyle == 2) {
            height = 440;
        }
        else if (focusPhotoStyle == 3) {
            height = 1250;//iphone6是667*2=1334 减去微信头部得到1250
        }
        else if (focusPhotoStyle == 4) {
            height = $("#DisplayHeight").val();
        }
        return height;
    }

    //根据类型设置添加选项
    function showFuncItemConfirm(pageAsse, item, editNum) {
        var action = !item ? "添加" : "编辑";
        var mTitle;
        setItemPhotoSizeLimit(0);//默认不限制，仅按钮图标（首页菜单、侧边栏、固底菜单）限制大小
        $("#divConfirm_FuncItem .mc-sysfunction-cmstype-miniprogram").hide();//小程序选项
        if (pageAsse == 5) {//侧边栏
            //if (_PlatForm == 11 && _PageType == 1) {//小程序首页配置
            //if (_PageType == 1) {//小程序首页配置
                $("#divConfirm_FuncItem .mc-sysfunction-cmstype-miniprogram").show();//小程序选项
            //}
            var sideBarButtonStyle = $("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val();
            //图标展示尺寸小，且会随页面一起加载，限制 100KB
            setItemPhotoSizeLimit(ItemPhotoMaxSizeKB);
            var tips = "请上传宽、高不超过 54PX，大小在 " + ItemPhotoMaxSizeKB + "KB 以内的图片。建议尺寸 48PX*48PX。<br>仅支持png/jpg/jpeg/gif格式。图片过大会导致页面加载缓慢，请先压缩后再上传。";

            mTitle = action + "选项";
            $("#labelFuncItemName").html("<span class='required'>*</span>选项标题：");
            $("#labelFuncItemPhoto").html("图标：");

            if (sideBarButtonStyle == 1) {
                $("#FuncItemName").closest("div").show();
                $("#divItemTitlePhoto").hide();
            }
            else if (sideBarButtonStyle == 2) {
                $("#FuncItemName").closest("div").hide();
                $("#divItemTitlePhoto").show();
            }


            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }
        else if (pageAsse == 1) {//滚屏
            //if (_PlatForm == 11 && _PageType == 1) {//小程序首页配置
            //if (_PageType == 1) {//小程序首页配置
                $("#divConfirm_FuncItem .mc-sysfunction-cmstype-miniprogram").show();//小程序选项
            //}
            mTitle = action + "滚屏";
            $("#FuncItemName").closest("div").show();
            $("#divItemTitlePhoto").hide();

            $("#labelFuncItemName").html("<span class='required'>*</span>滚屏标题：");
            $("#labelFuncItemPhoto").html("<span class='required'>*</span>图片：");

            var tips = "请上传 750PX*{0}PX，大小在 1M 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。";
            var height = getFocusPhotoHeight();
            tips = tips.replace("{0}", height);
            var fp = getCurPageItem();
            if (fp.FocusPhotoStyle == 3) {
                tips = "1." + tips + "<br>2.由于不同手机屏幕尺寸不同，全屏图片两端可能会被裁切10-140PX左右的像素，请不要在图片两端放重要内容。"
                    + "<br><a href='/assets/img/picks/focusphoto-fullscreen-eg.png' download='示例.png'>示例下载</a>";
            }
            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }
        else if (pageAsse == 2) {//首页菜单
            //if (_PlatForm == 11 && _PageType == 1) {//小程序首页配置
            //if (_PageType == 1) {//小程序首页配置
                $("#divConfirm_FuncItem .mc-sysfunction-cmstype-miniprogram").show();//小程序选项
            //}
            mTitle = action + "按钮";
            $("#FuncItemName").closest("div").show();
            $("#divItemTitlePhoto").hide();

            $("#labelFuncItemName").html("<span class='required'>*</span>按钮名称：");
            $("#labelFuncItemPhoto").html("<span class='required'>*</span>图片：");

            //首页按钮图标会随首页一起加载，图片过大会拖慢首页加载速度，因此限制 100KB
            setItemPhotoSizeLimit(ItemPhotoMaxSizeKB);
            var tips = "请上传 90PX*90PX，大小在 " + ItemPhotoMaxSizeKB + "KB 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。图片过大会导致首页加载缓慢，请先压缩后再上传。";
            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }
        else if (pageAsse == 11) {//固底菜单
            mTitle = action + "按钮";
            //if (_PlatForm == 11 && _PageType == 1) {//小程序首页配置
            //if (_PageType == 1) {//小程序首页配置
                $("#formFuncItem .mc-sysfunction-cmstype-miniprogram").show();//小程序选项
            //}
            $("#FuncItemName").closest("div").show();
            $("#divItemTitlePhoto").hide();

            $("#labelFuncItemName").html("按钮名称：");
            $("#labelFuncItemPhoto").html("图片：");

            //图标展示尺寸小，且会随页面一起加载，限制 100KB
            setItemPhotoSizeLimit(ItemPhotoMaxSizeKB);
            var tips = "请上传宽、高比例为 1:1 ，建议尺寸40PX*40PX，大小在 " + ItemPhotoMaxSizeKB + "KB 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。图片过大会导致页面加载缓慢，请先压缩后再上传。";
            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }

        //清空
        $("#itemNum").val("");
        $("#FuncItemName").val("");
        MpTools.setPhotoVal("ItemPhoto", "");
        $("#hi_PhotoWidth").val(0);
        $("#hi_PhotoHeight").val(0);
        MpTools.setPhotoVal("ItemTitlePhoto", "");
        $("#hi_ItemTitlePhoto").attr("data-relwidth", 0);
        $("#hi_ItemTitlePhoto").attr("data-relheight", 0);
        $(".mc-sysfunction-miniprogram .mc-sysfunction-miniprogram-appid").val("");
        $(".mc-sysfunction-miniprogram .mc-sysfunction-miniprogram-path").val("");
        $(".mc-sysfunction-miniprogram .mc-sysfunction-miniprogram-extradata").val("");


        if (!item) {//添加
            $("#divConfirm_FuncItem .sysfunction").emptyCommonSysfunction();
        }
        else {//编辑
            var _Photo = !item.Photo ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.Photo).replace("_50x50_1", ""));
            var _PhotoForName = !item.PhotoForName ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.PhotoForName).replace("_50x50_1", ""));
            //展现
            $("#itemNum").val(editNum);
            $("#FuncItemName").val(item.Name);
            MpTools.setPhotoVal("ItemPhoto", item.Photo);
            MpTools.setPhotoVal("ItemTitlePhoto", item.PhotoForName);
            $("#hi_PhotoWidth").val(item.PhotoWidth);
            $("#hi_PhotoHeight").val(item.PhotoHeight);
            $("#hi_ItemTitlePhoto").attr("data-relwidth", item.PhotoForNameWidth);
            $("#hi_ItemTitlePhoto").attr("data-relheight", item.PhotoForNameHeight);

            $("#divConfirm_FuncItem .sysfunction").setCommonSysfunction(0, item.SysfunctionRes, item.SysfunctionResID);

        }

        $("#divConfirm_FuncItem .modal-title").text(mTitle);
        $("#divConfirm_FuncItem").modal("show");
    }

    //添加列表项
    function addFuncItem(pageAsse) {
        if (pageAsse == 11 && getCurPageItem().ItemList.length >= 5) {
            App.showTips("最多可添加5项！");
            return;
        }
        //设备及检测
        showFuncItemConfirm(pageAsse);
    }
    function editFuncItem(num) {
        var itemList = getCurItemList();
        var index = num - 1;
        var item = itemList[index];

        showFuncItemConfirm(State.curPageAsse, item, num);
    }
    //确认增加或修改列表项
    function confirmFuncItem() {
        var $obj = null;
        var pageItem = getCurPageItem();
        var sysfuncRes = $("#divConfirm_FuncItem .sysfunction").getSysfunctionResult();
        var isNameTitle = true;//true文字标题,false图片标题

        if (State.curPageAsse == 5) {
            $obj = $("#divFuncItems_SideBar");

            if (sysfuncRes.success == false && sysfuncRes.CmsType > 0) {
                App.showTips(sysfuncRes.err);
                return;
            }

            if ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val() == 1) {//文字标题
                if ($("#FuncItemName").val().length == 0) {
                    App.showTips("标题不能为空");
                    return;
                }
            }
            else if ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val() == 2) {//图片标题
                if ($("#hi_ItemTitlePhoto").val().length == 0) {
                    App.showTips("标题不能为空");
                    return;
                }
                isNameTitle = false;
            }
        }
        else if (State.curPageAsse == 1) {
            $obj = $("#divFuncItems_FocusPhoto");

            if ($("#FuncItemName").val().length == 0) {
                App.showTips("标题不能为空");
                return;
            }
            if ($("#hi_ItemPhoto").val().length == 0) {
                App.showTips("请上传图片");
                return;
            }

            if (sysfuncRes.success == false && sysfuncRes.CmsType > 0) {//选了系统功能或自定义链接，但是又没选完时提示
                App.showTips(sysfuncRes.err);
                return;
            }
        }
        else if (State.curPageAsse == 2) {
            $obj = $("#divFuncItems_IndexMenu");

            if ($("#FuncItemName").val().length == 0) {
                App.showTips("标题不能为空");
                return;
            }
            if (pageItem && pageItem.IndexMenuStyle != 102 && $("#hi_ItemPhoto").val().length == 0) {
                App.showTips("请上传图片");
                return;
            }

            if (sysfuncRes.success == false && sysfuncRes.CmsType > 0) {
                App.showTips(sysfuncRes.err);
                return;
            }
        }
        else if (State.curPageAsse == 11) {
            $obj = $("#divFuncItems_BottomMenu");

            if ($("#FuncItemName").val().length == 0 && $("#hi_ItemPhoto").val().length == 0) {
                App.showTips("按钮名称或上传图片，两者必填其一");
                return;
            }

            if (sysfuncRes.success == false && sysfuncRes.CmsType > 0) {
                App.showTips(sysfuncRes.err);
                return;
            }
        }

        if (_PlatForm == 2 && sysfuncRes && sysfuncRes.success && sysfuncRes.CmsType == 2 && MpTools.isQQUrl(sysfuncRes.Url)) {
            var exMsg = "不支持qq.com域名！";
            App.showTips("无效的Url，" + exMsg + "请检查");
            return false;
        }


        var item = {};
        var rowCount1, rowCount2;
        if ($("#itemNum").val() == "") {//添加
            if (State.curPageAsse == 5) {
                pageItem.tmpSideBarButtonList.push(item);
            }
            else if (State.curPageAsse == 1) {
                pageItem.PhotoInfoList.push(item);
            }
            else if (State.curPageAsse == 2) {
                rowCount1 = Math.ceil(pageItem.MenuItemList.length / pageItem.IndexMenuStyle);
                pageItem.MenuItemList.push(item);
                rowCount2 = Math.ceil(pageItem.MenuItemList.length / pageItem.IndexMenuStyle);
            }
            else if (State.curPageAsse == 11) {
                pageItem.ItemList.push(item);
            }
        }
        else {//编辑
            var index = $("#itemNum").val() - 1;
            if (State.curPageAsse == 5) {
                item = pageItem.tmpSideBarButtonList[index];
            }
            else if (State.curPageAsse == 1) {
                item = pageItem.PhotoInfoList[index];
            }
            else if (State.curPageAsse == 2) {
                item = pageItem.MenuItemList[index];
            }
            else if (State.curPageAsse == 11) {
                item = pageItem.ItemList[index];
            }
        }

        item.Name = $("#FuncItemName").val().trim();
        var _PhotoForName = null;
        if (!isNameTitle) {//图片标题
            item.PhotoForName = $("#hi_ItemTitlePhoto").val();
            item.PhotoForNameWidth = $("#hi_ItemTitlePhoto").attr("data-relwidth");
            item.PhotoForNameHeight = $("#hi_ItemTitlePhoto").attr("data-relheight");
            _PhotoForName = $("#img_ItemTitlePhoto").attr("src");
        }
        item.Photo = $("#hi_ItemPhoto").val();
        var _Photo = !item.Photo ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.Photo).replace("_50x50_1", ""));
        item.PhotoWidth = $("#hi_PhotoWidth").val();
        item.PhotoHeight = $("#hi_PhotoHeight").val();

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
            $($(editTR).find("td:eq(1) img")).attr("src", _Photo);//图标
            if (isNameTitle) {
                $($(editTR).find("td:eq(2) .itemName-text")).text(item.Name);//名称
            }
            else {//图片标题
                $($(editTR).find("td:eq(2) .itemName-img")).attr("src", _PhotoForName);
            }
            //打开内容
            var contentx = item.ResDesc.length <= 16 ? item.ResDesc : (item.ResDesc.substring(0, 16) + "...");
            $($(editTR).find("td")[3]).text(contentx);
            $($(editTR).find("td")[3]).attr("title", item.ResDesc);//tooltip

        }

        if (State.curPageAsse == 5) {//此处为侧边栏
            reflashLeft();

            var sideBarTopPhotoSrc = GoodPhoto.getPhotoValue($("goodphto_SideBarTopPhoto"));
            $(".dd-LeftMenu .log_pic img").attr("src", sideBarTopPhotoSrc);
        }
        else if (State.curPageAsse == 1 || State.curPageAsse == 2 || State.curPageAsse == 11) {
            reflashLeft();
        }

        $("#divConfirm_FuncItem").modal("hide");
        if (State.curPageAsse == 2 && rowCount2 != rowCount1) {
            //设置背景图提示语
            VMenuInstance.setMenuBgTips(pageItem);
        }
    }

    function getNewFuncItemData(name) {
        var item = {};
        item.Name = name;
        item.Photo = "";
        return item;
    }

    //删除列表项
    function delFuncItem(obj) {
        var index = $($(obj).closest("tr").children()[0]).text() - 1;
        $(obj).closest("tr").remove();

        var itemList = getCurItemList();
        itemList.splice(index, 1);

        //刷新列表
        reflashFuncItems();
        reflashLeft();

        if (State.curPageAsse == 2) {
            var indexMenu = getCurPageItem();
            var length = indexMenu.MenuItemList.length;
            var rowCount1 = Math.ceil(length + 1 / indexMenu.IndexMenuStyle);
            var rowCount2 = Math.ceil(length / indexMenu.IndexMenuStyle);

            if (rowCount2 > 0 && rowCount2 != rowCount1) {
                //设置背景图提示语
                VMenuInstance.setMenuBgTips(indexMenu);
            }
        }
    }

    function moveFuncItem(updown, num) {

        var itemList, index;
        index = num - 1;
        itemList = getCurItemList();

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
        reflashLeft();
    }

    function moveUpFuncItem(num) {
        moveFuncItem(1, num);
    }

    function moveDownFuncItem(num) {
        moveFuncItem(2, num);
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems(pageAsse) {
        pageAsse = pageAsse || State.curPageAsse;
        var $obj;
        var itemList = getCurItemList();
        var isNameTitle = true;//true文字标题,false图片标题

        if (pageAsse == 5) {
            $obj = $("#divFuncItems_SideBar");
            isNameTitle = ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val() == 1);//true文字标题,false图片标题
        }
        else if (pageAsse == 1) {
            $obj = $("#divFuncItems_FocusPhoto");
        }
        else if (pageAsse == 2) {
            $obj = $("#divFuncItems_IndexMenu");
        }
        else if (pageAsse == 11) {
            $obj = $("#divFuncItems_BottomMenu");
        }

        //展现列表项
        $obj.find("table tbody").empty();
        var num = 1;

        var template = $("#ejsFuncItemTR").html();
        $(itemList).each(function (index, item) {
            if (item.ResDesc == undefined) {
                item.ResDesc = "";
            }

            var html = new EJS({ text: template }).render({ data: item, isNameTitle: isNameTitle, type: pageAsse, num: num++ });
            $obj.find("table tbody").append(html);
        });

        $obj.find("tr:eq(1) td:eq(4) a:eq(0)").attr("disabled", true);//第一行不允许上移
        $obj.find("tr:last td:eq(4) a:eq(1)").attr("disabled", true);//最后一行不允许下移
    }

    //验证
    var validator = {
        //验证配置重名
        validPageSettingName: function (checkSameName) {
            var validOK = $("#PageSettingName").val().trim() ? true : false;
            validator.showPageSettingNameValid($("#PageSettingName"), validOK);
            return validOK;
        },

        showPageSettingNameValid: function ($SettingName, validOK, checkSameName) {
            var err = checkSameName ? "页面标题已存在，请修改名称" : "请输入页面标题";
            var _page_id = $("#ID").val();
            if (_page_id != "" && _page_id != "0")
                err = checkSameName ? "" : "请输入页面标题";
            if (validOK) {
                $SettingName.closest('.form-group').removeClass('has-error');
                $SettingName.closest('.form-group').find(".help-block").hide();
                $("#showSpanPageNameErr").html(err);
                $("#showSpanPageNameErr").hide();
            }
            else {
                $SettingName.closest('.form-group').addClass('has-error');
                $SettingName.closest('.form-group').find(".help-block").text(err);
                $SettingName.closest('.form-group').find(".help-block").show();
                $("#showSpanPageNameErr").html(err);
                $("#showSpanPageNameErr").show();
            }
        },

        //验证所有
        validAll: function () {
            
            //if ($.inArray(model.IndexPage.PageTemplateStyle, [9, 109]) >= 0) {//第三方首页
            if ($.inArray(model.IndexPage.PageTemplateStyle, [109]) >= 0) {//第三方首页
                return validator.valid_Template() && this.valid_ThirdIndexUrl();
            }

            var flag = validator.valid_Template() && this.valid_PateItemCount();
            if (!flag) {
                return flag;
            }
            if (model.IndexPage.PageType == 3) {
                return flag;
            }
            for (var i in pageItemExtList) {
                var pageItemExt = pageItemExtList[i];
                if (!pageItemExt.valid()) {
                    flag = false;
                    break;
                }
            }
            return flag;
        },

        valid_PateItemCount: function () {
            if (model.PageItemList.length == 0) {
                App.showTips("页面组件不能为空，请添加组件");
                return false;
            }
            return true;
        },

        valid_ThirdIndexUrl: function () {
            if (!model.IndexPage.ThirdIndexUrl || !Tools.isURL(model.IndexPage.ThirdIndexUrl)) {
                App.showTips("无效的首页链接，请重新输入");
                return false;
            }
            return true;
        },

        //验证-模板
        valid_Template: function () {
            //配置名称
            if (!model.IndexPage.PageSettingName) {
                App.showTips("请输入配置名称");
                return false;
            }
            //选择模板 微信小程序登陆 配置不需要选择配置
            if (!model.IndexPage.PageTemplateStyle && model.IndexPage.PageType != 3) {
                App.showTips("请选择模板");
                return false;
            }

            return true;
        },
    };


    //编辑配置
    function edit(step, pIndex, blockIndex, goNext) {
        State.isChangeCurData = true;

        GlobalSetting.setGlobalSetting();

        if (step) {
            State.curStep = step;
        }
        else {
            State.curStep = 1;
        }
        if (pIndex) {
            State.curPageItemIndex = pIndex;
        }

        $('.pull-left').on("mouseover mouseout", ".dd-item", function (event) {
            if (event.type == "mouseover") {
                $(this).find('.dd-pop:not(.disabled)').show();
            } else if (event.type == "mouseout") {
                $(this).find('.dd-pop:not(.disabled)').hide();
            }
        });

        $("#divLog").hide();
        $("#divList").hide();
        $("#divFirst").hide();
        State.canDoDefault = false;

        $("#leftTitle span").text("配置预览");
        $("#divComTools").show();
        $("#cfg-module").removeClass("noscroll");
        $("#divTemplate").hide();
        $(".pull-left").hide();

        $("#btnLast").hide();
        $("#btnSave").hide();
        $("#btnPub").hide();
        $("#btnSave").closest(".form-actions").show();

        if (_ID == 0) {
            $("#divTemplate").show();
        }
        //左侧图片预览
        leftPreView();

        handleSort();

        if (model.IndexPage) {
            $("#PageSettingName").val(model.IndexPage.PageSettingName);
            $.uniform.update($("#divTemplateStyle [name=TemplateStyle]:checked").attr("checked", false));
            if (model.IndexPage.PageTemplateStyle) {
                $.uniform.update($("#divTemplateStyle [name=TemplateStyle][value=" + model.IndexPage.PageTemplateStyle + "]").attr("checked", true));
            }
            else {//默认选第1个样式
                $("#divTemplateStyle [name=TemplateStyle]:first").trigger("click");
                $.uniform.update($("#divTemplateStyle [name=TemplateStyle]:first").attr("checked", true));
            }
        }

        if (State.curPageItemIndex >= 0) {
            if (State.curPageItemIndex != 999) {
                var pageItem = model.PageItemList[State.curPageItemIndex];
                if (!pageItem && model.PageItemList.length > 0) {
                    State.curPageItemIndex = 0;
                    pageItem = model.PageItemList[State.curPageItemIndex];
                }
                State.curPageAsse = pageItem.PageAsse;
            }
            else {
                State.curPageAsse = 11;
            }
            var aLink = State.curPageItemIndex != 999 ? $('#pageItemList li.dd-function:eq(' + State.curPageItemIndex + ') .dd-pop a:first') : $('#pageItemList li.dd-bottommenu .dd-pop a:first');
            aLink.trigger("click");

            if (blockIndex >= 0) {
                $(".dd-row.cur .tmpl-block:eq(" + blockIndex + ")").click();
            }
        }
        else if (step == 90 || goNext) { //90|自定义首页
            next();
        }
    }

    //上一步
    function last() {
        State.curStep = 1;
        showAreaByStep(State.curStep);
    }

    //下一步
    function next() {
        var templateStyle = model.IndexPage.PageTemplateStyle || $("#divTemplateStyle [name=TemplateStyle]:checked").val();
        if (validator.validPageSettingName()) {
            existsName(model.IndexPage.ID, model.IndexPage.PageSettingName, $("#PageSettingName"), function () {
                model.IndexPage.AppId = $("#AppId").val();
                if (templateStyle || model.IndexPage.PageType == 3) {
                    //if (templateStyle == 9 || templateStyle == 109) {//第三方首页
                    //    State.curStep = 90;
                    //    showAreaByStep(State.curStep);
                    //    $("#ThirdIndexUrl").val(model.IndexPage.ThirdIndexUrl);
                    //}
                    //else {
                    State.curStep = 2;
                    State.curPageAsse = 5;
                    if (model.IndexPage.PageType == 3 && (!model.IndexPage.ID || model.IndexPage.ID == 0)) {
                        Edit.addFunction(9, 107, "temp7");
                    }
                    editFunction(null, 0);
                    $(".preloginbtn").remove();
                    if (model.IndexPage.PageType == 3 && $(".preloginbtn").length == 0) {
                        var html = '<li class="dd-item dd-card preloginbtn"> <img class="dd-handle" src="/assets/img/picks/page_login2.png" /> </li>';
                        $('#pageItemList').append(html);
                    }

                    var page = model.IndexPage;
                    var gConfig = GlobalSetting.getGlobalSetting();
                    if ((page.PlatForm != 1 && page.PlatForm != 2) || page.PageType == 2) {
                        /*
                        if ((!page.ID || page.ID == 0)) {

                            gConfig.IsCollect = true;
                            if (!$("#formGConfig .tmpl-sub-iscollect").is(":checked")) {
                                $("#formGConfig .tmpl-sub-iscollect").trigger("click");
                            }
                        } else {
                            if (gConfig.IsCollect == !$("#formGConfig .tmpl-sub-iscollect").is(":checked")) {
                                $("#formGConfig .tmpl-sub-iscollect").trigger("click");
                            }
                        }*/
                        if (gConfig.IsCollect == !$("#formGConfig .tmpl-sub-iscollect").is(":checked")) {
                            $("#formGConfig .tmpl-sub-iscollect").trigger("click");
                        }
                    }

                    if (gConfig.IsGrayTheme == !$("#formGConfig .tmpl-sub-isgraytheme").is(":checked")) {
                        $("#formGConfig .tmpl-sub-isgraytheme").trigger("click");
                    }
                    //}
                }
                else if (!templateStyle) {
                    App.showTips("请选择模板");
                }
            });
        }

    }

    function existsName(id, settingName, $SettingName, onNoExists, onFinal) {
        var postData = {
            mallID: _MallID,
            pageID: !id ? 0 : id,
            name: settingName,
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/ExistsPageSettingNames",
            success: function (res) {
                if (res && res.success) {
                    validator.showPageSettingNameValid($SettingName, !res.data, true);

                    if (res.data == false || id) {
                        onNoExists();
                    }
                    else if (onFinal) {
                        onFinal();
                    }
                }
                else {
                    App.showTips('检查重名失败，请稍后重试！');
                    if (onFinal) {
                        onFinal();
                    }
                }
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
                if (onFinal) {
                    onFinal();
                }
            }
        });
    }

    //检查配置名称在指定平台中是否已存在，不检查指定id的配置名称
    function existsNames(id, settingName, platForms, pageType) {
        var postData = {
            mallID: _MallID,
            pageID: id,
            name: settingName,
        };
        var flag = false;
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: "/PageV2/ExistsPageSettingNames",
            success: function (res) {
                flag = res.data;
            },
            error: function (res) {
            }
        });
        return flag;
    }

    function showEditCommon(pageAsse, operateModular) {
        
        $("#divItemCommon").show();
        if ($.inArray(pageAsse, [5, 1, 9, 13, 15, 16, 17, 18, 20, 21, 103, 108, 109, 110,111,112,113,114,115,116,117,118,119,120]) >= 0 || pageAsse == 2 && _PageType == 1 && operateModular != 1 || pageAsse == 5 && State.isEditingSideBar) {
            $("#divItemCommon").hide();
        }

        var row1 = $("#MarginTop").closest(".row");
        var row4 = $("#MarginLeft").closest(".row");
        var row2 = $("#BgColor").closest(".row");
        var row3 = $("#FontColor").closest(".row");
        var row5 = $("#MainFontColor").closest(".row");
        var row6 = $("#AssistFontColor").closest(".row");

        row1.hide();
        row4.hide();
        row2.hide();
        row3.hide();
        row5.hide();
        row6.hide();
        if (pageAsse == 11) {//固底菜单
            row2.show();
            row3.show();
        }
        else if (pageAsse == 12) {//富文本
            row1.show();
            row2.show();
            row4.show();
        }
        else if (pageAsse == 14) {
            row2.show();
        } else if (pageAsse == 15) {
            $("#flowTitle").html("活动模板配置<span style='margin-left:20px;margin-top:-4px;color:red;'>（仅支持在小程序端展示）</span>");
            $("#exhibitNum").siblings("span").html("请输入1~50数字");
        } else if (pageAsse == 16) {
            $("#flowTitle").html("优惠模板配置<span style='margin-left:20px;margin-top:-4px;color:red;'>（仅支持在小程序端展示）</span>");
            $("#exhibitNum").siblings("span").html("请输入1~50数字");
        } else if (pageAsse == 17) {
            $("#flowTitle").html("积分模板配置<span style='margin-left:20px;margin-top:-4px;color:red;'>（仅支持在小程序端展示）</span>");
            $("#exhibitNum").siblings("span").html("请输入1~50数字");
        } else if (pageAsse == 20) {
            $("#flowTitle").html("瀑布流模板配置 <span style='font-size:10px;color:#999;'>建议该组件放在最后一个</span><span style='margin-left:20px;margin-top:-4px;color:red;'>（仅支持在小程序端展示）</span>");
            $("#exhibitNum").siblings("span").html("请输入1~50数字");
        } else if (pageAsse == 21) {
            $("#flowTitle").html("商品配置<span style='margin-left:20px;margin-top:-4px;color:red;'>（仅支持在小程序端展示,支付宝小程序暂不支持）</span>");
            $("#exhibitNum").siblings("span").html("请输入1~50数字,0代表不限制数量");
        }
        if (pageAsse == 101) {//会员信息无上边距
            row1.show();
            row3.show();
            //row5.show();
            //row6.show();
        }
        else if (pageAsse == 102 || pageAsse == 2 && (_PageType == 2 || operateModular == 1)) {
            row1.show();
            row2.show();
            row3.show();
        }
    }

    function showTools() {
        $("#btnAddFunction").attr("disabled", checkHasPageAsse(1));
        $("#btnAddNavi").attr("disabled", checkHasPageAsse(5) ? true : false);
        $("#btnAddUserInfo").attr("disabled", checkHasPageAsse(101));
        $("#btnAddUserCard").attr("disabled", checkHasPageAsse(102));
        $("#btnAddUserCardPlus").attr("disabled", checkHasPageAsse(103));
        $("#btnAddECommerce").attr("disabled", checkHasPageAsse(108));
        $("#btnAddTuanSeckill").attr("disabled", checkHasPageAsse(109));
        $("#btnAddMerchantList").attr("disabled", checkHasPageAsse(110));
        $("#btnAddSeckill").attr("disabled", checkHasPageAsse(111));
        $("#btnAddGeneralSeckill").attr("disabled", checkHasPageAsse(112));
        //$("#btnAddShopGoods").attr("disabled", checkHasPageAsse(113));
        $("#btnAddBuoy").attr("disabled", checkHasPageAsse(114));
        $("#btnAddAlipayCard").attr("disabled", checkHasPageAsse(115));
        $("#btnAddVipCardMember").attr("disabled", checkHasPageAsse(116));
        $("#btnAddVipInterests").attr("disabled", checkHasPageAsse(118));
        $("#btnAddWechatAd").attr("disabled", checkHasPageAsse(119));
        $("#btnAddMedal").attr("disabled", checkHasPageAsse(120));
        $("#btnAddVipBottomMenu").attr("disabled", (model.IndexPage.BottomMenu || checkHasPageAsse(117)) ? true : false);
        $("#btnAddBottomMenu").attr("disabled", (model.IndexPage.BottomMenu || checkHasPageAsse(117)) ? true : false);
        $("#btnAddActivity").attr("disabled", checkHasPageAsse(15));
        $("#btnAddDiscount").attr("disabled", checkHasPageAsse(16));
        $("#btnAddIntegral").attr("disabled", checkHasPageAsse(17));

        $("#btnAddMember").attr("disabled", checkHasPageAsse(19))
        $("#btnAddLongGraph").attr("disabled", checkHasPageAsse(18));
        $("#btnAddDyLongGraph").attr("disabled", checkHasPageAsse(20));
        $("#btnAddDyLongGraph").attr("disabled", checkHasPageAsse(20) || checkHasPageAsse(21));
        $("#btnAddGoods").attr("disabled", checkHasPageAsse(21) || checkHasPageAsse(20));
       
    }

    function showFormAction(step) {
        $("#btnLast").hide();
        $("#btnNext").hide();
        $("#btnCancel").show();
        $("#btnSave").show();
        $("#btnPub").show();

        if (step == 1)//选择模板
        {
            $("#btnNext").show();
            $("#btnSave").hide();
            $("#btnPub").hide();
        }
        else if (step == 100)//侧边栏
        {
            $("#btnCancel").hide();
            $("#btnSave").hide();
            $("#btnPub").hide();
        }
    }

    //显示编辑区域
    function showEditArea(step, pageAsse, operateModular) {
        $("#divTemplate").hide();
        $(".pageitem-editarea").hide();

        if (step == 1) {//选择模板
            $("#divTemplate").show();
        }
        else if (step == 90) {
            $("#divThird").show();
            $("#divItemCommon").hide();
            if ($(".pull-left").css("display") == 'none') {
                $(".editright").css({ paddingLeft: '5px', position: 'static' });
            }
        }
        else if (step == 100) {//侧边栏，编辑侧边栏时进入100，侧边栏点取消进入2
            var naviExt = getCurPageItemExt();
            naviExt.editSideBar();
        }

        if (step != 2) {
            return;
        }
        $("#btnGlobalConfig").show();

        switch (pageAsse) {
            case 5://导航
                $("#divNavigator").show();
                break;
            case 1://滚屏
                $("#divFocusPhoto").show();
                break;
            case 2://首页菜单               
                if (operateModular == 1) {
                    //
                    $("#divIndexMenu .divIndexPageMenu1").hide()
                    //$("#divIndexPageMenu1").hide();
                    $("#indexPageMenuPageType1Div").hide();
                    //$("#divIndexPageMenu2").show();
                    $("#divIndexMenu .divIndexPageMenu2").show()
                    $("#indexPageType2Div").show();
                    $("#divIndexMenu").show();
                } else {
                    //$("#divIndexPageMenu1").show();
                    $("#divIndexMenu .divIndexPageMenu1").show()
                    $("#indexPageMenuPageType1Div").show();
                    //$("#divIndexPageMenu2").hide();
                    $("#divIndexMenu .divIndexPageMenu2").hide()
                    $("#indexPageType2Div").hide();
                    $("#divIndexMenu").show();
                }
                break;
            case 9://行组件
            case 18:
                $("#divRow").show();
                break;
            case 11://固底菜单
                $("#divBottomMenu").show();
                break;
            case 12:
                $("#divArticle").show();
                break;
            case 13:
                $("#divCustom").show();
                break;
            case 14:
                $("#divEmpty").show();
                break;
            case 15:
                $("#divFlow #div_shop_waterfall").hide();
                $("#divFlow").show();
                break;
            case 16:
                $("#divFlow #div_shop_waterfall").hide();
                $("#divFlow").show();
                break;
            case 17:
                $("#divFlow #div_shop_waterfall").hide();
                $("#divFlow").show();
                break;
            case 19:
                $("#divMember").show();
                break;
            case 20:
                $("#divFlow #div_shop_waterfall").hide();
                $("#divFlow").show();
                break;
            case 21:
                $("#divFlow #div_shop_waterfall").show();
                $("#divFlow").show();
                break;
            case 101:
                $("#divUserInfo").show();
                break;
            case 102:
                $("#divUserCard").show();
                break;
            case 103:
                $("#divUserCardPlus").show();
                break;
            case 108:
                $("#divECommerce").show();
                break;
            case 109:
                $("#divTuanSeckill").show();
                break;
            case 110:
                $("#divMerchant").show();
                break;
            case 111:
                $("#divSeckill").show();
                break;
            case 112:
                $("#divGeneralSeckill").show();
                break;
            case 113:
                $("#divShopGoods").show();
                break;
            case 114:
                $("#divBuoy").show();
                break;
            case 115:
                $("#divAlipayMember").show();
                break;
            case 116:
                $("#divVipMember").show();
                break;
            case 117:
                $("#divVipBottomMenu").show();
                break;
            case 118:
                $("#divVipInterests").show();
                break;
            case 119:
                $("#divWechatAd").show();
                break;
            case 120:
                $("#divMedia").show();
                break;

            default:
                break;
        }

    }

    //控制展现的区域
    function showAreaByStep(step, pageAsse, operateModular) {
        $("#btnSideBarCancel").hide();
        $("#btnSideBarConfirm").hide();

        $(".pull-left").hide();
        $(".left-one").show();
        $(".right-one").show();
        $(".editright").css({ paddingLeft: '', position: '' });
        $("#pageItemList .dd-card").hide();
        $("#pageItemList .dd-indexTop").hide();
        $(".dd-indexSwp").hide();
        $(".dd-LeftMenu").hide();//第一种侧边栏
        $(".dd-LeftMenu1").hide();//第二种侧边栏
        $(".dd-LeftMenu3").hide();//侧边栏样式3
        $(".dd-LeftMenu4").hide();//侧边栏样式4

        //预览区
        if (step != 1) {
            $(".pull-left").show();
        }
        //自定义首页
        if (step == 90) {
            $(".left-one").hide();
            $(".right-one").hide();
            if ($(".pull-left").css("display") == 'none') {
                $(".editright").css({ paddingLeft: '5px', position: 'static' });
            }
        }

        if (step == 2) {
            $("#pageItemList .dd-item:not(.dd-LeftMenu):not(.dd-LeftMenu1):not(.dd-LeftMenu3):not(.dd-LeftMenu4):not(.dd-thirdIndex)").show();

            if (pageAsse == -2) {
                return;
            }
        }

        if (step == 2 && pageAsse == 5) {//导航
            initAnimation();
        }
        //else if (_PageType == 2) {
        else if (operateModular == 1 || _PageType == 2 || Edit.FunctionModularMenu.OperateModular == 1) {
            operateModular = 1;
            initAnimation();
        }
        if (step == 2 ) {
            initAnimation();
        }
        if (step == 2 || step == 100) {
            reflashLeft();
        }
        
        showTools();
        showFormAction(step);
        showEditCommon(pageAsse, operateModular);
        showEditArea(step, pageAsse, operateModular);

    }

    //左侧图片预览
    function leftPreView(isPublished) {
        $("#pageItemList .dd-item.dd-thirdIndex").hide();
        $("#pageItemList .dd-item.dd-indexTop").remove();
        $("#pageItemList .dd-item.dd-indexSwp").remove();
        $("#pageItemList .dd-item.dd-LeftMenu").remove();
        $("#pageItemList .dd-item.dd-LeftMenu1").remove();
        $("#pageItemList .dd-item.dd-LeftMenu3").remove();
        $("#pageItemList .dd-item.dd-LeftMenu4").remove();
        $("#pageItemList .dd-item.dd-indexMenu").remove();
        $("#pageItemList .dd-item.dd-ucmenu").remove();
        $("#pageItemList .dd-item.dd-row").remove();
        $("#pageItemList .dd-bottommenu-ex").remove();
        $("#pageItemList .dd-item.dd-bottommenu").remove();
        $("#pageItemList .dd-item.dd-article").remove();
        $("#pageItemList .dd-item.dd-custom").remove();
        $("#pageItemList .dd-item.dd-empty").remove();
        $("#pageItemList .dd-item.dd-userinfo").remove();
        $("#pageItemList .dd-item.dd-usercard").remove();
        $("#pageItemList .dd-item.dd-usercardplus").remove();

        $("#pageItemList .dd-item.dd-ecommerce").remove();
        $("#pageItemList .dd-item.dd-tuanseckil").remove();
        $("#pageItemList .dd-item.dd-seckill").remove();
        $("#pageItemList .dd-item.dd-merchant").remove();

        $("#pageItemList .dd-item.dd-vipbottommenu").remove();
        $("#pageItemList .dd-item.dd-divinterests").remove();
        $("#pageItemList .dd-item.dd-divmember").remove();

        //if (isPublished && onlineModel.IndexPage && $.inArray(onlineModel.IndexPage.PageTemplateStyle, [9, 109]) >= 0) {
        //    $("#pageItemList .dd-item.dd-card").hide();

        //    $(".dd-item.dd-thirdIndex .custom-img").hide();
        //    $(".dd-item.dd-thirdIndex .uc-custom-img").hide();
        //    if (onlineModel.IndexPage.PageTemplateStyle == 9) {
        //        $(".dd-item.dd-thirdIndex .custom-img").show();
        //    }
        //    else {
        //        $(".dd-item.dd-thirdIndex .uc-custom-img").show();
        //    }
        //    $("#pageItemList .dd-item.dd-thirdIndex").show();
        //    return;
        //}

        //var pageItemList = isPublished ? onlineModel.PageItemList : model.PageItemList;
        var pageItemList = model.PageItemList;

        var html;
        $(pageItemList).each(function (index, item) {
            if (item.PageType == 2 && $.inArray(item.IndexMenuStyle, [101, 102, 103, 104]) > 0) {
                _PageType = 2;
            }
            ;
            if (item.PageAsse != 117) {
                if ($.inArray(item.IndexMenuStyle, [101, 102, 103, 104]) >= 0) {
                    html = getEJS(item, isPublished, 1);
                } else {
                    html = getEJS(item, isPublished);
                }

                _PageType = 1;
                $('#pageItemList').append(html);
            }
            switch (item.PageAsse) {
                case PageAsseEnum.Navi://导航条
                    var navi = item;
                    reflashFloatSideBar(isPublished);
                    html = getEJSByID(ejsID_NaviFloatBar, navi, isPublished);
                    $('.posfix-top .dd-item.dd-leftMenu2').html(html);
                    if (navi.SideBar == 2 && navi.IsVertical) {//悬浮样式且开启竖向导航时
                        $('.posfix-top .dd-item.dd-leftMenu2').show();
                    }
                    else {
                        $('.posfix-top .dd-item.dd-leftMenu2').hide();
                    }

                    //侧边栏
                    if (!isPublished) {
                        html = getEJSByID(ejsID_SideBar, navi);
                        $('#pageItemList').append(html);
                    }
                    break;

                case PageAsseEnum.Row://行组件
                    $('#pageItemList .dd-row .tempItem').show();
                    break;

                case 12:
                    //if (!isPublished) {
                    //    setLeftArticleHeight($("#pageItemList li:last"));
                    //}
                    break;
                case 114:
                    if (item.BuoyMenuItem != null) {
                        var buoy_photo_Src = item.BuoyMenuItem ? MpTools.getImgFullSrc(item.BuoyMenuItem.Photo) : App.FullDefaultSrc;
                        $(".dd-buoy #img_buoy").attr("src", buoy_photo_Src);
                    } else {
                        $(".dd-buoy #img_buoy").attr("src", App.FullDefaultSrc);
                    }
                    break;                  

                default:
                    break;
            }
        });

        var bottomMenu = getBottomMenu(isPublished);
        if (bottomMenu) {
            var emptyBottom = '<li style="height:100px;" class="dd-bottommenu-ex"></li>';
            html = getEJS(bottomMenu);
            html = emptyBottom + html;
            $('#pageItemList').append(html);
            if (!isPublished) {
                setLeftBottomHeight();
            }
        }

        var vipBottomMenu = getVipBottomMenu(isPublished);
        if (vipBottomMenu)
        {
            var emptyBottom = '<li style="height:100px;" class="dd-bottommenu-ex"></li>';
            html = getEJS(vipBottomMenu);
            html = emptyBottom + html;
            $('#pageItemList').append(html);
            if (!isPublished) {
                setLeftBottomHeight();
            }
        }

        $(".preloginbtn").remove();

        if (model.IndexPage.PageType == 3 && (pageItemList == null || pageItemList.length == 0)) {
            $(".wxloginhead").hide();
        }
        if (pageItemList && pageItemList.length != 0 && model.IndexPage.PageType == 3 && $(".preloginbtn").length == 0) {
            var html = '<li class="dd-item dd-card preloginbtn"> <img class="dd-handle" src="/assets/img/picks/page_login2.png" /> </li>';
            $('#pageItemList').append(html);
        }
        if (isPublished) {
            initAnimation();
        }
    }

    function initAnimation() {
        RowInstance.initAnimation();
    }

    //获取EJS内容
    function getEJS(data, isPublished, operateModular) {
        return PageBuild.getEjs(_MallID, _PageType, data, isPublished, _CodeIDs, _EjsIDs, operateModular);
    }
    function getEJSByID(ejsID, data, isPublished) {
        var template = $("#" + ejsID).html();
        var html = new EJS({ text: template }).render({ data: data, isPublished: isPublished });
        return html;
    }

    function getCenterUrl(mallID) {
        return $("#UcSiteDomain").val() + mallID + "/center";
    }

    function setLeftBottomHeight() {
        var hg = $(".fixed_b_menu").innerHeight();
        hg = hg < 50 ? 50 : hg;
        $(".dd-bottommenu-ex").css("height", hg + 20);
        $(".dd-bottommenu").css("height", hg);
    }
    function setLeftArticleHeight($cur) {
        $cur.css("height", "");
        if ($cur.height() < 20) {
            $cur.height(50);
        }
    }

    function reflashLeft(pageAsse, notCur, operateModular) {
        pageAsse = pageAsse || State.curPageAsse;

        var $cur = $('#pageItemList li.cur');//记录选中项，重新刷新后恢复选中效果
        var liHtml = null;
        var pageItem = getCurPageItemExt().Data;
        //侧边栏
        if (pageAsse == 5 && State.isEditingSideBar) {
            $("#pageItemList li.dd-item").hide();

            var navi = pageItem;
            if (navi.tmpSideBar == 1) {
                if ($(".dd-LeftMenu").length == 0) {
                    $("#pageItemList").append('<li class="dd-item dd-LeftMenu"></li>');
                }
                $(".dd-LeftMenu").show();//显示第一种侧边栏
            }
            else if (navi.tmpSideBar == 2) {
                if ($(".dd-LeftMenu1").length == 0) {
                    $("#pageItemList").append('<li class="dd-item dd-LeftMenu1"></li>');
                }
                $(".dd-LeftMenu1").show();//显示第二种侧边栏
            }
            else if (navi.tmpSideBar == 3) {
                if ($(".dd-LeftMenu3").length == 0) {
                    $("#pageItemList").append('<li class="dd-item dd-LeftMenu3"></li>');
                }
                $(".dd-LeftMenu3").show();
            }
            else if (navi.tmpSideBar == 4) {
                if ($(".dd-LeftMenu4").length == 0) {
                    $("#pageItemList").append('<li class="dd-item dd-LeftMenu4"></li>');
                }
                $(".dd-LeftMenu4").show();
            }

            //注意：ejs模板中有两种侧边栏
            liHtml = getEJSByID(ejsID_SideBar, navi);
            var sideBar = $("#divSideBar [name=SideBar]:checked").val();
            $(liHtml).each(function (index, item) {
                if (sideBar == 1) {
                    if ($(item).hasClass("dd-LeftMenu")) {
                        liHtml = $(item).html();
                        return false;
                    }
                }
                else if (sideBar == 2) {
                    if ($(item).hasClass("dd-LeftMenu1")) {
                        liHtml = $(item).html();
                        return false;
                    }
                }
                else if (sideBar == 3) {
                    if ($(item).hasClass("dd-LeftMenu3")) {
                        liHtml = $(item).html();
                        return false;
                    }
                }
                else if (sideBar == 4) {
                    if ($(item).hasClass("dd-LeftMenu4")) {
                        liHtml = $(item).html();
                        return false;
                    }
                }

            });
            if (sideBar == 1) {
                $(".dd-LeftMenu").html(liHtml);
            }
            else if (sideBar == 2) {
                $(".dd-LeftMenu1").html(liHtml);
            }
            else if (sideBar == 3) {
                $(".dd-LeftMenu3").html(liHtml);
            }
            else if (sideBar == 4) {
                $(".dd-LeftMenu4").html(liHtml);
            }


            $(".posfix-top").hide();

            return;//无选中效果
        }

        if (pageAsse == 5) {//导航
            if (notCur == true) {//刷新不在当前编辑的导航
                $cur = $("#pageItemList .dd-indexTop");
            }

            var navi = pageItem;
            if (!navi) {
                return;
            }
            ;;;
            liHtml = getEJS(navi);
            if (!$($cur[0]).hasClass("dd-bottommenu"))
                $cur.html($(liHtml).html());
            if ($(liHtml).hasClass("posAb-top")) {
                $cur.addClass("posAb-top");
            }
            else {
                $cur.removeClass("posAb-top");
            }

            $("#pageItemList .dd-indexTop").show();

            var naviFloatBarHtml = getEJSByID(ejsID_NaviFloatBar, navi);
            $('.posfix-top .dd-item.dd-leftMenu2').html(naviFloatBarHtml);
            if (navi.HasSideBar && (navi.SideBar == 1 || navi.SideBar == 2 && !navi.IsVertical)) {
                $("#pageItemList .indexTop-left").show();
            }
            else {
                $("#pageItemList .indexTop-left").hide();
            }
            if (navi.SideBar == 2 && navi.IsVertical) {//悬浮样式且开启竖向导航时
                $('.posfix-top .dd-item.dd-leftMenu2').show();
            }
            else {
                $('.posfix-top .dd-item.dd-leftMenu2').hide();
            }

            reflashFloatSideBar();
        }
        else {
            if (pageAsse == 2 && (Edit.FunctionModularMenu.OperateModular == 1 || operateModular == 1)) {
                operateModular = 1
            }

            liHtml = getEJS(pageItem, operateModular);
            if (!$($cur[0]).hasClass("dd-bottommenu") && pageItem.PageAsse !== 113)
                $cur.html($(liHtml).html());
            reflashFloatSideBar();
            if (pageItem.PageType == 2) {
                _PageType = 2;
            }
            //if (pageAsse == 2 && _PageType == 2) {
            if (pageAsse == 2 && Edit.FunctionModularMenu.OperateModular == 1) {
                var colClass = PageBuild.getColClass(pageItem.MenuItemList.length, pageItem.ButtonNumPerRow);
                $cur.removeClass("col-1").removeClass("col-2").removeClass("col-3").removeClass("col-4").removeClass("col-5").addClass(colClass);
            }
            _PageType = 1;
            if (pageAsse == 9 || pageAsse == 18) {
                $('#pageItemList .dd-row .tempItem').show();
                initAnimation();
            }
            else if (pageAsse == 11 || pageAsse == 117) {//固底菜单
                setLeftBottomHeight();
            }
            else if (pageAsse == 12) {
                setLeftArticleHeight($cur);
            }
        }

        var marginTop = parseInt(pageItem.MarginTop) || 0;
        $cur.css("margin-top", marginTop);

        if (!notCur) {
            //恢复选中效果
            $cur.addClass("cur");
            $cur.find('.dd-cur').show();
        }


    }

    function reflashLeftBlock() {
        var $cur = $('#pageItemList li.cur');//记录选中项，重新刷新后恢复选中效果
        var liHtml = null;

        var blockIndex = $cur.find(".tmpl-block.current").data("index");//记录选中项，重新刷新后恢复选中效果
        
        var pageItem = getCurPageItem();
        liHtml = getEJS(pageItem);
        $cur.html($(liHtml).html());
        $('#pageItemList .dd-row .tempItem').show();

        reflashFloatSideBar();

        $cur.addClass("cur");
        $cur.find('.dd-cur').show();

        initAnimation();
        if (model.IndexPage.PageType == 3) {
            $("#divRow .s-tit").html("上传图片");
            if ($(".dd-pop a").length > 1) {
                $(".dd-pop a:last").remove();
                $(".dd-pop a").removeClass("btn");
                $(".dd-pop a").html("");
            }
        }
    }

    //提取资源。包括选择“无”选项
    function getResItem(item) {
        var resItem = item && item.SysfunctionRes && (item.SysfunctionRes.success == true || item.SysfunctionRes.ID > 0 && item.SysfunctionRes.CmsType == 0) ? item.SysfunctionRes : null;
        return resItem;
    }
    function getResItem_Navi(item) {
        if (!item) {
            return null;
        }
        var sysRes = item.SysfunctionRes;
        var resItem = sysRes && (sysRes.success == true || sysRes.ID > 0 && sysRes.CmsType == 0) ? sysRes : null;
        return resItem;
    }

    //从按钮列表中取得资源列表
    function getButtonResList(buttonList) {
        var resList = [];
        $(buttonList).each(function (index, item) {
            var resItem = getResItem(item);
            resList.push(resItem);
        });
        return resList;
    }

    //获取要提交的系统功能资源列表，列表中的资源对应次序为：导航条/侧边栏按钮列表/滚屏列表或首页菜单。不存在则在数组中存为null。（以前限定滚屏在前，但后来滚屏次序可变了）
    function getSysResList(pageItemList) {
        var resList = [];
        var naviResList = [], fpResList = [], menuResList = [];
        var buttonResList = [];

        $(pageItemList).each(function (index, item) {
            switch (item.PageAsse) {
                case PageAsseEnum.Navi://导航条
                    //导航条
                    var naviResItem = getResItem_Navi(item);
                    naviResList.push(naviResItem);

                    //侧边栏按钮列表
                    if (item && item.HasSideBar) {
                        buttonResList = getButtonResList(item.SideBarButtonList);
                        naviResList = naviResList.concat(buttonResList);
                    }
                    break;

                case PageAsseEnum.Fp://滚屏
                    buttonResList = getButtonResList(item.PhotoInfoList);
                    //fpResList = fpResList.concat(buttonResList);
                    menuResList = menuResList.concat(buttonResList);
                    break;

                case PageAsseEnum.Menu://首页菜单
                    buttonResList = getButtonResList(item.MenuItemList);
                    menuResList = menuResList.concat(buttonResList);
                    break;

                default:
                    break;
            }
        });

        resList = resList.concat(naviResList, fpResList, menuResList);
        return resList;
    }

    function getSysResList_BottomMenu(itemList) {
        var resList = [];

        $(itemList).each(function (index, item) {
            var resItem = getResItem(item);
            resList.push(resItem);
        });

        return resList;
    }

    function showResDlg() {
        if ($("#divConfirm_SysRes [name=mc-sysfunction-cmstype2][value=1]:checked").length == 0) {
            $("#divConfirm_SysRes [name=mc-sysfunction-cmstype2][value=1]").trigger("click");
            $("#divConfirm_SysRes .mc-sysfunction-root .row:first").hide();
        }
        $('#divConfirm_SysRes').modal('show');
    }


    function myReload(isPublish, id, step, blockIndex) {
        console.log("_editAction");
        if (isPublish == 1) {//保存并发布
            window.location.href = '/PageV2/' + _editAction + '?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
        }
        else {//保存
            var itemIndex = State.curPageItemIndex >= 0 ? "&itemIndex=" + State.curPageItemIndex : "";
            var blockParam = blockIndex >= 0 ? "&blockIndex=" + blockIndex : "";
            window.location.href = '/PageV2/' + _editAction + '/' + id + '?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID') + "&step=" + (step || 1) + itemIndex + blockParam;
        }
    }

    //使用默认配置
    function doEditDefaut(isPublish) {
        if (!State.canDoDefault) {
            return;
        }

        model = TemplateData.getDefaultModel();
        model.IndexPage.GlobalSetting.IsCollect = true;
        doEdit(1);
    }

    // 清空确认发布的数据信息
    var clearPublishTips = function () {
        $("#hidPublishPageID").val(0);
        $("#hidPublishPageType").val(0);
        $("#spPublishPageName").html("");
        $("input:checkbox[name='PublishBandingApply']").each(function (i) {
            if ($(this).is(":checked")) { $(this).click(); }
        });
    };

    // 保存并发布保存后确认发布提示
    var publishClick = function (pageId) {
        
        clearPublishTips();
        var postData = {
            pageId: pageId
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/GetPageSettingResult",
            success: function (res) {
                $("#hidPublishPageID").val(res.data.PageID);
                $("#hidPublishPageType").val(res.data.PageType);
                $("#selApplyToPlatForm").val(res.data.PageType);
                $("#pageBanding_Publish_Div").show();
                $("#divcustomerShow").hide();
                if (res.data.PageType == 0) {
                    // 表示未选择发布页面
                    $("#publish_tips_div").hide();
                    $("#pageType_Publish").show();
                    // 首次未选择时默认选择H5与小程序默认
                    if (res.data.PageType == 5) {
                        $("#divcustomerShow").show();
                    }
                } else {
                    $("#publish_tips_div").show();
                    $("#pageType_Publish").hide();
                }
                $("#spPublishTip").show();
                var typeName = "";
                if (res.data.PageType == 1) {
                    typeName = "首页";
                } else if (res.data.PageType == 2) {
                    typeName = "个人中心";
                } else if (res.data.PageType == 5) {
                    $("#spPublishTip").hide();
                    $("#pageBanding_Publish_Div").hide();
                    typeName = "电商";
                    $("#tips_div").html("电商已默认关联了应用，发布时无需绑定<br>注：电商有固定发布的页面");

                } else if (res.data.PageType == 6) {
                    $("#spPublishTip").hide();
                    $("#pageBanding_Publish_Div").hide();
                    typeName = "付费会员";
                    $("#tips_div").html("付费会员已默认关联了应用，发布时无需绑定<br>注：付费会员有固定发布的页面");
                } else if (res.data.PageType == 7) {
                    $("#spPublishTip").hide();
                    $("#pageBanding_Publish_Div").hide();
                    typeName = "会员权益";
                    $("#tips_div").html("会员权益已默认关联了应用，发布时无需绑定<br>注：会员权益有固定发布的页面");
                }
                $("#spPublishPageType").html(typeName);
                $("#spPublishPageName").html(res.data.PageName);
                // 赋值需要绑定的应用
                $("input:checkbox[name='PublishBandingApply']").each(function (i) {
                    if (res.data.PageType == 0)
                    {
                        //首次默认选择H5与微信小程序(后台默认)
                        if ($(this).val() == "11|" || $(this).val() == "1|") {
                            $(this).click();
                        }
                    }
                    if (res.data.ApplyKeyList != null && res.data.ApplyKeyList.length > 0) {
                        if ($.inArray($(this).val(), res.data.ApplyKeyList) > -1) {
                            $(this).click();
                        }
                        if (res.data.PageType == 5 || res.data.PageType == 6 || res.data.PageType == 7) {
                            $(this).attr("disabled", true);
                        }
                    }

                    if (res.data.PageType == 5 || res.data.PageType == 6 || res.data.PageType == 7) {
                        $(this).attr("disabled", true);
                    }
                });
                $("#div_Draft_Processing").modal('hide');
                $("#divConfirm").modal('show');
            },
            error: function (res) {
                $('#modal_tip_body').html("发布确认，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    };

    //获取发布页面的数据
    var getIndexPageData = function (pid) {
        var pageContent = $('form');
        App.blockUI(pageContent, false);
        var modelString;
        $.ajax({
            type: "POST",
            async: false,
            data: "mallID=" + $("#MallID").val() + "&ID=" + pid,
            url: "/PageV2/GetPageDraftData",
            success: function (res) {
                App.unblockUI(pageContent);
                modelString = res.data;
            },
            err: function (res) { App.unblockUI(pageContent);},
        });

        var vPage = modelString ? JSON.parse(modelString) : null;
        if (!vPage) {
            return null;
        }
        var aModel = vPage;
        aModel.IndexPage = aModel.Page;
        aModel.PageItemList = aModel.ExItemList;

        return aModel;
    };

    // 确认发布
    var applyPublish = function () {
        $("#btnPublishSure").attr("disabled", true);

        if (Number($("#selApplyToPlatForm").val()) == 0) {
            $("#btnPublishSure").attr("disabled", false);
            App.showTips("请选择发布的页面！");
            return;
        }
        if (Number($("#selApplyToPlatForm").val()) == 4) {
            $("#btnPublishSure").attr("disabled", false);
            App.showTips("自定义页面不需要发布！");
            return;
        }

        // 获取选中的发布应用
        var applyBinding = [];
        $("#divConfirm input:checkbox[name='PublishBandingApply']").each(function (i) {
            if ($(this).is(":checked")) { applyBinding.push($(this).val()); }
        });

        if (applyBinding.length < 1) {
            if ($("#hidPublishPageType").val() != "5" && $("#selApplyToPlatForm").val() != "5" && $("#hidPublishPageType").val() != "6" && $("#selApplyToPlatForm").val() != "6" && $("#hidPublishPageType").val() != "7" && $("#selApplyToPlatForm").val() != "7") {
                $("#btnPublishSure").attr("disabled", false);
                App.showTips("请选择发布的应用！");
                return;
            }
        }
        var pageContent = $('#divPublishBandingApply');
        App.blockUI(pageContent, false);
        var pageId = $("#hidPublishPageID").val();
        var aModel = getIndexPageData(pageId);
        var mallID = $("#MallID").val();
        var pageItemList = aModel ? aModel.PageItemList : [];
        var bottomMenu = aModel && aModel.IndexPage ? aModel.IndexPage.BottomMenu : null;
        var ucCenterUrl = getCenterUrl(mallID);
        var htmlListData = PageBuild.buildPageItemHtmls(Number($("#selApplyToPlatForm").val()), mallID, pageItemList, bottomMenu, 1, true, ucCenterUrl, JSON.parse($("#CodeIDs").val()));
        var postData = {
            MallID: mallID,
            PageID: pageId,
            HtmlListData: htmlListData,
            PublishApplication: applyBinding,
            PageType: $("#selApplyToPlatForm").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/PageV2/PageDoPublish",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res) {
                    if (res.success) {
                        $("#btnPublishSure").attr("disabled", false);
                        clearPublishTips();
                        App.showTips("发布成功", 2000);
                        $("#divConfirm").modal('hide')
                        window.location.href = "/PageV2/PageList?mallId=" + $("#MallID").val() + "&groupID=7";
                    }
                    else {
                        $("#btnPublishSure").attr("disabled", false);
                        App.showTips(res.mess, 5000);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $("#btnPublishSure").attr("disabled", false);
            }
        });
    };

    //提交编辑，isPublish=1时发布
    function doEdit(isPublish, isValidate) {
        
        if (State.isPosting == true) {
            $("#div_Draft_Processing").modal('hide');
            return;
        }
        else {
            State.isPosting = true;
        }
        //验证
        if (!validator.validAll()) {
            State.isPosting = false;
            $("#div_Draft_Processing").modal('hide');
            return;
        }
        
        isValidate = isValidate || 0;
        var sucessMsg = isPublish == 1 ? "发布成功！" : "保存成功！";
        var remark = $("#Remark").val();
        //页面组件处理
        if (model.PageItemList.length > 0) {
            model.PageItemList.forEach(function (item) {
                item.Html = "";
            })
        }
        
        var pageItemList = model.PageItemList;
        var pageItemList1 = model.PageItemList;
        
        //资源列表
        var resList = getSysResList(pageItemList);
        var rowResList = RowInstance.getSysResList(pageItemList);
        var bottomResList = model.IndexPage.BottomMenu ? getSysResList_BottomMenu(model.IndexPage.BottomMenu.ItemList) : [];
        var userInfoResList = UserInfoInstance.getSysResList(pageItemList);
        var bottomMenu = model.IndexPage.BottomMenu;
        var ucCenterUrl = getCenterUrl(_MallID);
        var htmlListData = PageBuild.buildPageItemHtmls(_PageType, _MallID, pageItemList1, bottomMenu, isPublish, true, ucCenterUrl, _CodeIDs);
        // 获取浮标选择的系统功能
        var buoySysFunStr = {};
        if ($("#divBuoy .sysfunction").length > 0) {
            buoySysFunStr = $("#divBuoy .sysfunction").getSysfunctionResult();
        }

        var pageContent = $('form');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: "mallID=" + _MallID + "&pageData=" + encodeURIComponent(JSON.stringify(model.IndexPage))
                + "&strPageItemList=" + encodeURIComponent(JSON.stringify(pageItemList))
                + "&resListData=" + encodeURIComponent(JSON.stringify(resList))
                + "&rowResListData=" + encodeURIComponent(JSON.stringify(rowResList))
                + "&bottomResListData=" + encodeURIComponent(JSON.stringify(bottomResList))
                + "&userInfoResListData=" + encodeURIComponent(JSON.stringify(userInfoResList))
                + "&htmlListData=" + htmlListData
                + "&isPublish=" + isPublish + "&remark=" + remark + "&isValidate=" + isValidate
                + "&page_Id="+$("#ID").val()
                + "&appId=" + (model.IndexPage.AppId || "")
                + "&buoysysfun=" + encodeURIComponent(JSON.stringify(buoySysFunStr))
                + "&draftBuoyId=" + Edit.DraftBuoyId,
            url: "/PageV2/PageDoEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.success) {
                        if (isValidate == 1) {
                            //clearPublishTips();
                            $("#hidPublishPageID").val(res.data);
                            $("#ID").val(res.data);
                            publishClick(res.data);

                            //$('#divConfirm').modal('show');

                        }
                        else {
                            App.showTips(res.success ? sucessMsg : res.err, 2000, function () {
                                if (res.success) {
                                    window.location.href = "/PageV2/PageList?mallId=" + $("#MallID").val() + "&groupID=7";
                                }
                            });
                        }
                    }
                    else {
                        $("#div_Draft_Processing").modal('hide');
                        App.showTips(res.err, 5000);
                    }
                }

                State.isPosting = false;
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
                App.unblockUI(pageContent);
                State.isPosting = false;
            }
        });
    }

    //发布前确认
    function confirmPub(id, needSave, name) {
        
        $("#div_Draft_Processing").modal('show');
        State.needSave = needSave;

        _pubID = id;
        $("#pubID").val(id);
        $("#Remark").val("");

        if (State.needSave) {//需要保存草稿的发布，此处仅做检查，不包括发布
            doEdit(1, 1);
        }
        else {//不保存，直接发布已有配置
            $("#PubPageSettingName").val(name);
            $('#PubPageSettingName').closest('.row').show();
            $('#divSyncPubPlatForms').closest('.row').show();
            $('#divConfirm').modal('show');
            $("#WordCount").text($("#Remark").val().length + "/200");
        }
    }

    //开始取消编辑
    function cancelEdit() {
        $('#divConfirm_CancelEdit').modal('show');
    }
    //取消编辑的确认
    function confirmCancelEdit() {
        window.location.href = '/PageV2/PageList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
    }

    //用于直接发布时生成htmlcode
    function getDraftModel(ID) {
        var modelString; var pageContent = $('form');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: "mallID=" + _MallID + "&ID=" + ID + "&platForm=" + _PlatForm,
            url: "/PageV2/GetPageDraftData",
            success: function (res) {
                App.unblockUI(pageContent);
                modelString = res.data;
            },
            err: function (res) { App.unblockUI(pageContent);},
        });

        var vPage = modelString ? JSON.parse(modelString) : null;
        if (!vPage) {
            return null;
        }
        var aModel = vPage;
        aModel.IndexPage = aModel.Page;
        aModel.PageItemList = aModel.ExItemList;

        return aModel;
    }

    //发布
    function doPublish(transferID, transferModel) {
        //有同步功能的情况
        var syncPlatForms = [];//要同步的平台，不包括本平台
        var settingName = null;
        if ($("#divSyncPubPlatForms").is(":visible")) {
            settingName = $("#PubPageSettingName").val().trim();
            //检查名称必填
            var validOK = settingName ? true : false;
            validator.showPageSettingNameValid($("#PubPageSettingName"), validOK);
            if (!validOK) {
                return;
            }

            //要同步的平台
            $("#divSyncPubPlatForms [name=SyncPubPlatForms]:checked").each(function (a, b, c) {
                var val = $(this).val();
                if (val) {
                    syncPlatForms.push(val);
                }
            });
            //检查重名
            var platForms = syncPlatForms.concat(_PlatForm);
            var isExists = existsNames(_pubID, settingName, platForms, _PageType);
            validOK = !isExists;
            validator.showPageSettingNameValid($("#PubPageSettingName"), validOK, true);
            if (!validOK) {
                return;
            }
        }


        if (State.needSave == true) {//需要保存草稿的发布
            doEdit(1);
            return;
        }
        else {//直接发布已有配置
            if (State.isPosting == true) {
                return;
            }
            else {
                State.isPosting = true;
            }

            var sucessMsg = "发布成功！";
            var id = _pubID;
            if (transferID) {//用于数据迁移生成htmlcode
                id = transferID;
            }
            var remark = $("#Remark").val();
            var mallID = _MallID;

            //row html code
            var aModel;
            if (!transferID) {
                aModel = getDraftModel(id);
            }
            else {
                aModel = transferModel;
                mallID = aModel.IndexPage.MallID;
                console.log(aModel);
            }
            var pageItemList = aModel ? aModel.PageItemList : [];
            var bottomMenu = aModel && aModel.IndexPage ? aModel.IndexPage.BottomMenu : null;
            var ucCenterUrl = getCenterUrl(mallID);

            var htmlListData = PageBuild.buildPageItemHtmls(_PageType, mallID, pageItemList, bottomMenu, 1, true, ucCenterUrl, _CodeIDs);
            var isTransferParam = transferID ? "&isTransfer=true" : "";
            var bAsync = transferID ? false : true;

            var postData = {
                mallID: mallID,
                id: id,
                remark: remark,
                htmlListData: htmlListData,
                syncPlatForms: syncPlatForms,
                syncName: settingName,
                appId: aModel ? aModel.IndexPage.AppId : ""
            };
            if (transferID) {
                postData.isTransfer = true;
            }
            var pageContent = $('form');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                async: bAsync,
                //data: "mallID=" + mallID + "&id=" + id + "&remark=" + remark + "&htmlListData=" + htmlListData + isTransferParam + "&syncPlatForms=" + syncPlatForms + "&syncName=" + settingName,
                data: postData,
                url: "/PageV2/PageDoPublish",
                success: function (res) {
                    if (transferID) {
                        console.log(mallID + '--' + transferID + '：success，' + (res ? res.err : ""));

                        State.isPosting = false;
                        App.unblockUI(pageContent);
                        return;
                    }
                    if (res) {
                        if (res.success) {
                            App.showTips(res.success ? sucessMsg : res.err, 2000, function () {
                                if (res.success) {
                                    App.unblockUI(pageContent);
                                    myReload(1);
                                }
                            });
                        }
                        else {
                            App.unblockUI(pageContent);
                            App.showTips(res.err, 5000);
                        }
                    }

                    State.isPosting = false;
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    if (transferID) {
                        console.log(transferID + '：操作失败，请稍后重试！');

                        State.isPosting = false;
                        return;
                    }
                    App.showTips('操作失败，请稍后重试！');

                    State.isPosting = false;
                }
            });
        }
    }

    //删除
    function deleteSetting(id) {
        $('#divConfirm_Delete').modal('show');
        $("#btnConfirm_Delete").click(function () {
            doDelete(id);
        });
    }


    // 加载可选择商场列表
    function LoadCanSelMallList() {
        var rqData = {
            mallID: Tools.GetParam("MallID"),
            id: $("#ID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PageV2/MallShow",
            success: function (res) {
                if (res.success == 1) {
                    var html = '<div class="form-group"><label class="control-label col-md-2" >商场选择：</label ><div class="col-md-10" style="margin-top: 8px;"><a>已选择了' +
                        '<span id="spSelectedMall">' + res.data1.length + '</span>个商场</a><input type="hidden" id="hidSelMallCount" value="' + res.data1.length + '" /></div></div>';
                    for (var i = 0; i < res.data.length; i++) {
                        html += '<div class="form-group"><div class="col-md-11" style="margin-left:10%;"><div class="mallItem"><div class="malllist" style="float: left;padding: 5px 15px;width:98%;">'

                    }

                }
            },
            error: function (res) {

            },
        });
    }

    // 显示或隐藏城市下的商场
    function SpanClick(obj) {
        if ($(obj).hasClass("HideMallCitySpan")) {
            $(obj).removeClass("HideMallCitySpan");
        } else {
            $(obj).addClass("HideMallCitySpan");
        }
    }
    // 选中或取消选中商场
    function ClickMallItem(obj) {
        var selMallCount = Number($("#hidSelMallCount").val());
        if ($(obj).hasClass("ShowMallLiMenuCheck")) {
            $(obj).removeClass("ShowMallLiMenuCheck");
            $("#hidSelMallCount").val(selMallCount - 1);
            $("#spSelectedMall").html(selMallCount - 1);
        } else {
            $(obj).addClass("ShowMallLiMenuCheck");
            $("#hidSelMallCount").val(selMallCount + 1);
            $("#spSelectedMall").html(selMallCount + 1);
        }
        var citySelectMallCount = $(obj).parent().find('.ShowMallLiMenuCheck').length;
        var cityTotalContaintMallCount = $(obj).parents('.Choise-Mall-Item').find('#hidCity_All_MallCount').val();
        if (citySelectMallCount == cityTotalContaintMallCount) {
            if (!$(obj).parents('.Choise-Mall-Item').find('.cityMall').is(":checked")) {
                $(obj).parents('.Choise-Mall-Item').find('.cityMall').attr("checked", true);
            }
        } else {
            if ($(obj).parents('.Choise-Mall-Item').find('.cityMall').is(":checked")) {
                $(obj).parents('.Choise-Mall-Item').find('.cityMall').attr("checked", false);
            }
        }
        // 获取所有选择的项目
        var selectMall = GetSelectedMallList();
        if (selectMall.length == Number($("#hidMallCount").val())) {
            if (!$("#chk_All_Mall").is(":checked")) {
                $("#chk_All_Mall").attr("checked", true);
            }
        } else {
            if ($("#chk_All_Mall").is(":checked")) {
                $("#chk_All_Mall").attr("checked", false);
            }
        }

    }

    // 城市下所有商场全选
    function CityMallSelectAll(obj) {
        var selMallCount = Number($("#hidSelMallCount").val());

        if ($(obj).is(":checked")) {
            if ($(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').length != $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length) {
                // 增加的个数等于当前城市下所有的减去选中的个数
                var plusCount = $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').length - $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length;
                $("#hidSelMallCount").val(selMallCount + plusCount);
                $("#spSelectedMall").html(selMallCount + plusCount);
                $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').addClass('ShowMallLiMenuCheck');
            }
        } else {
            // 全不选
            $("#hidSelMallCount").val(selMallCount - $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length);
            $("#spSelectedMall").html(selMallCount - $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length);
            $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').removeClass('ShowMallLiMenuCheck');
        }
        // 获取所有选择的项目
        var selectMall = GetSelectedMallList();
        if (selectMall.length == Number($("#hidMallCount").val())) {
            if (!$("#chk_All_Mall").is(":checked")) {
                $("#chk_All_Mall").attr("checked", true);
            }
        } else {
            if ($("#chk_All_Mall").is(":checked")) {
                $("#chk_All_Mall").attr("checked", false);
            }
        }
    }
    // 选择所有商场
    function MallSelectAll(obj) {
        //var selMallCount = Number($("#hidSelMallCount").val());

        if ($(obj).is(":checked")) {
            /*if ($('.ShowMallLiMenu').length != $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length) {
                // 增加的个数等于当前城市下所有的减去选中的个数
                var plusCount = $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').length - $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length;
                $("#hidSelMallCount").val(selMallCount + plusCount);
                $("#spSelectedMall").html(selMallCount + plusCount);
                $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').addClass('ShowMallLiMenuCheck');
            }*/
            if ($(".cityMall").length > 0) {
                for (var i = 0; i < $(".cityMall").length; i++) {
                    if (!$($(".cityMall")[i]).is(":checked")) {
                        $($(".cityMall")[i]).click();
                    }
                }
            }
            $("#hidSelMallCount").val($(".ShowMallLiMenu").length);
            $("#spSelectedMall").html($(".ShowMallLiMenu").length);
            $(".ShowMallLiMenu").addClass('ShowMallLiMenuCheck');
        } else {
            // 全不选
          /*  $("#hidSelMallCount").val(selMallCount - $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length);
            $("#spSelectedMall").html(selMallCount - $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenuCheck').length);
            $(obj).parents(".Choise-Mall-Item").find('.ShowMallLiMenu').removeClass('ShowMallLiMenuCheck');*/
            if ($(".cityMall").length > 0) {
                for (var i = 0; i < $(".cityMall").length; i++) {
                    if ($($(".cityMall")[i]).is(":checked")) {
                        $($(".cityMall")[i]).click();
                    }
                }
            }
            $("#hidSelMallCount").val(0);
            $("#spSelectedMall").html(0);
            $(".ShowMallLiMenu").removeClass('ShowMallLiMenuCheck');
        }
    }

    // 获取选中的商场的值
    function GetSelectedMallList() {
        var selectedMallIDList = [];
        var selectedMallDiv = $("#Style4SearchMallDiv").find('.ShowMallLiMenuCheck');
        for (var i = 0; i < selectedMallDiv.length; i++) {
            //if (selectedMallIDList == "") {
            //    selectedMallIDList = $.trim(selectedMallDiv.eq(i).attr("data-value"));
            //} else {
            //    selectedMallIDList = selectedMallIDList + "," + $.trim(selectedMallDiv.eq(i).attr("data-value"));
            //}
            selectedMallIDList.push($.trim(selectedMallDiv.eq(i).attr("data-value")));
        }
        return selectedMallIDList;
    }
    var menuItemClick = function (obj) {
        if ($(obj).hasClass("ShowTemplateItemSpan")) {
            $(obj).addClass("HideTemplateItemSpan");
            $(obj).removeClass("ShowTemplateItemSpan");
        } else if ($(obj).hasClass("HideTemplateItemSpan")) {
            $(obj).addClass("ShowTemplateItemSpan");
            $(obj).removeClass("HideTemplateItemSpan");
        }
    }

    var choiseTemplateDiv = function (tempId) {
        switch (tempId) {
            case 1:
                $("#applet_Index_Div").show();
                $("#H5_Index_Div").hide();
                $("#userCenter_Div").hide();
                $("#shoppingMall_Div").hide();
                $("#vipMember_Div").hide();
                /*$("#memberEquity_Div").hide();*/
                break;
            case 2:
                $("#applet_Index_Div").hide();
                $("#H5_Index_Div").show();
                $("#userCenter_Div").hide();
                $("#shoppingMall_Div").hide();
                $("#vipMember_Div").hide();
                /*$("#memberEquity_Div").hide();*/
                break;
            case 3:
                $("#applet_Index_Div").hide();
                $("#H5_Index_Div").hide();
                $("#userCenter_Div").show();
                $("#shoppingMall_Div").hide();
                $("#vipMember_Div").hide();
                /*$("#memberEquity_Div").hide();*/
                break;
            case 4:
                $("#applet_Index_Div").hide();
                $("#H5_Index_Div").hide();
                $("#userCenter_Div").hide();
                $("#shoppingMall_Div").show();
                $("#vipMember_Div").hide();
                /*$("#memberEquity_Div").hide();*/
                break;
            case 5:
                $("#applet_Index_Div").hide();
                $("#H5_Index_Div").hide();
                $("#userCenter_Div").hide();
                $("#shoppingMall_Div").hide();
                $("#vipMember_Div").show();
                /*$("#memberEquity_Div").hide();*/
                break;
           /* case 6:
                $("#applet_Index_Div").hide();
                $("#H5_Index_Div").hide();
                $("#userCenter_Div").hide();
                $("#shoppingMall_Div").hide();
                $("#vipMember_Div").hide();
                $("#memberEquity_Div").show();
                break;*/
            default:
                $("#applet_Index_Div").show();
                $("#H5_Index_Div").hide();
                $("#userCenter_Div").hide();
                $("#shoppingMall_Div").hide();
                $("#vipMember_Div").hide();
                $("#memberEquity_Div").hide();
                break;
        }
    }

    /* 发布的页面变更时 */
    var publishPagePlatFormChange = function () {
        $("#selApplyToPlatForm").change(function () {
            $("input:checkbox[name='PublishBandingApply']").each(function (i) {
                if ($(this).is(":checked")) { $(this).click(); }
                if ($("#selApplyToPlatForm").val() == "2" && $(this).val() == "11|") {
                    $(this).parent().parent().parent().hide();
                } else {
                    $(this).parent().parent().parent().show();
                }
                if ($("#selApplyToPlatForm").val() == "4" || $("#selApplyToPlatForm").val() == "5" || $("#selApplyToPlatForm").val() == "6" || $("#selApplyToPlatForm").val() == "7") {
                    $(this).attr("disabled", true);
                } else {
                    $(this).attr("disabled", false);
                }

                if ($("#hidPublishPageType").val() == "0") {
                    //首次默认选择H5与微信小程序(后台默认)
                    if ($("#selApplyToPlatForm").val() == "1") {
                        if ($(this).val() == "11|" || $(this).val() == "1|") {
                            $(this).click();
                        }
                    } else if ($("#selApplyToPlatForm").val() == "2"){
                        if ($(this).val() == "1|") {
                            $(this).click();
                        }
                    }
                }

            });
            if ($("#selApplyToPlatForm").val() == "4" || $("#selApplyToPlatForm").val() == "5" || $("#selApplyToPlatForm").val() == "6" || $("#selApplyToPlatForm").val() == "7") {
                $("#tips_div").html("自定义页面无需绑定应用，且不用发布，保存即可");
                if ($("#selApplyToPlatForm").val() == "5") {
                    $("#tips_div").html("电商已默认关联了应用，发布时无需绑定<br>注：电商有固定发布的页面");
                }
                if ($("#selApplyToPlatForm").val() == "6") {
                    $("#tips_div").html("付费会员已默认关联了应用，发布时无需绑定<br>注：有固定发布的页面");
                }
                if ($("#selApplyToPlatForm").val() == "7") {
                    $("#tips_div").html("会员权益已默认关联了应用，发布时无需绑定<br>注：会员权益有固定发布的页面");
                }
                $("#divcustomerShow").show();
            } else {
                $("#divcustomerShow").hide();
            }
        });
    };
    /** 展示分类变更时 */
    var categoryChange = function () {
        $("#div_GoodsCategory #sel_CategoryType").live("change", function () {
            var categoryValue = $("#div_GoodsCategory #sel_CategoryType").val();
            $("#sel_CategoryName").show();
            if (categoryValue == "1") {
                // 精选分类
                getShoppingMallCategorys();
                $("#sel_CategoryName").show();
            }
            else if (categoryValue == "2") {
                // 精选商品
                getShoppingMallClassify();
                $("#sel_CategoryName").show();
            } else if (categoryValue == "5") {
                // 团购列表
                $("#sel_CategoryName").hide();
                $("#sel_CategoryName").val("0");

            } else if (categoryValue == "6") {
                // 团购分类
                getTuanClassify();
                $("#sel_CategoryName").show();
            }
        });

        var categoryValue = $("#div_GoodsCategory #sel_CategoryType").val();
        if (categoryValue == "1") {
            // 精选分类
            getShoppingMallCategorys();
            $("#sel_CategoryName").show();
        }
        else if (categoryValue == "2") {
            // 精选商品
            getShoppingMallClassify();
            $("#sel_CategoryName").show();
        }
        else if (categoryValue == "5") {
            // 团购列表
            $("#sel_CategoryName").hide();
            $("#sel_CategoryName").val("0");
        }
        else if (categoryValue == "6") {
            // 团购分类
            getTuanClassify();
            $("#sel_CategoryName").show();
        }
    }

    // 获取精选商品分类
    var getShoppingMallClassify = function (id) {
        $("#sel_CategoryName").show();
        $.ajax({
            type: "post",
            url: "/PageV2/GetShoppingMallClassify",
            data: { mallID: mallid },
            dataType: "json",
            success: function (res) {
                var html = "";
                if (res.code) {
                    res.data.forEach(function (item, index) {
                        if (item.ID == id) {
                            html += '<option value="' + item.ID + '" selected>' + item.Name + '</option>';
                        } else {
                            html += '<option value="' + item.ID + '" >' + item.Name + '</option>';
                        }
                    })
                }
                $("#div_GoodsCategory #sel_CategoryName").html(html);
            },
            error: function () {

            }
        })
    };

    // 获取精选分类
    var getShoppingMallCategorys = function (id) {
        $("#sel_CategoryName").show();
        $.ajax({
            type: "post",
            url: "/PageV2/GetShoppingMallCategorys",
            data: { mallID: mallid },
            dataType: "json",
            success: function (res) {
                var html = "";
                if (res.code) {
                    res.data.forEach(function (item, index) {
                        if (item.ID == id) {
                            html += '<option value="' + item.ID + '" selected>' + item.Name + '</option>';
                        } else {
                            html += '<option value="' + item.ID + '" >' + item.Name + '</option>';
                        }
                    })
                }
                $("#div_GoodsCategory #sel_CategoryName").html(html);
            },
            error: function () {

            }
        })
    };
    // 获取团购分类
    var getTuanClassify = function (id) {
        $("#sel_CategoryName").show();
        $.ajax({
            type: "post",
            url: "/PageV2/GetTuanClassify",
            data: { mallID: mallid },
            dataType: "json",
            success: function (res) {
                var html = "";
                if (res.code) {
                    res.data.forEach(function (item, index) {
                        if (item.ID == id) {
                            html += '<option value="' + item.ID + '" selected>' + item.Name + '</option>';
                        } else {
                            html += '<option value="' + item.ID + '" >' + item.Name + '</option>';
                        }
                    })
                }
                $("#div_GoodsCategory #sel_CategoryName").html(html);
            },
            error: function () {

            }
        })
    };
    
    return {
        init: function (cb) {
            PageBuild.init(_ImgKoubei, _ImgLoading);
            //页面组件初始化
            NaviInstance.init();//导航条        
            FPhotoInstance.init();
            VMenuInstance.init();
            CustomInstance.init();
            RowInstance.init();

            BottomMenuInstance.init();
            ArticleInstance.init();
            CustomInstance.init();
            EmptyPageItemInstance.init();
            FlowInstance.init();


            UserInfoInstance.init();
            TuanSeckillInstance.init();
            ShopGoodsInstance.init();
            AlipayMemberInstance.init();
            BuoyInstance.init();
            UserCardInstance.init();
            UserCardPlusInstance.init();
            VipMemberInstance.init();
            VipBottomMenuInstance.init();
            VipInterestsInstance.init();
            WeChatAdInstance.init();

            TemplateData.init();
            initData();
            handleEdit();
            initEdit();

            // 保存并发布时确认发布
            $("#btnPublishSure").click(function () {
                applyPublish();
            });
            publishPagePlatFormChange();

            categoryChange();
        },
        menuItemClick: menuItemClick,
        edit: edit,
        SpanClick: SpanClick,
        ClickMallItem: ClickMallItem,
        CityMallSelectAll: CityMallSelectAll,
        MallSelectAll: MallSelectAll,
        GetSelectedMallList: GetSelectedMallList,
        getShoppingMallCategorys: getShoppingMallCategorys,
        getShoppingMallClassify: getShoppingMallClassify,
        getTuanClassify: getTuanClassify,
        next: next,
        last: last,
        showAreaByStep: showAreaByStep,
        doEditDefaut: doEditDefaut,
        doEdit: doEdit,
        cancelEdit: cancelEdit,
        confirmCancelEdit: confirmCancelEdit,
        //beginCopy: beginCopy,
        //doCopy: doCopy,
        confirmPub: confirmPub,
        doPublish: doPublish,
        categoryChange: categoryChange,
        deleteSetting: deleteSetting,
        confirmGConfig: GlobalSetting.confirmGConfig,

        addFunction: addFunction,
        editFunction: editFunction,
        delFunction: delFunction,
        confirmDelFunction: confirmDelFunction,

        addFuncItem: addFuncItem,
        editFuncItem: editFuncItem,
        confirmFuncItem: confirmFuncItem,
        delFuncItem: delFuncItem,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,

        getCurPageItem: getCurPageItem,
        getCurBlockIndex: getCurBlockIndex,
        setCurBlockIndex: setCurBlockIndex,
        getSysResList: getSysResList,

        leftPreView: leftPreView,
        reflashLeft: reflashLeft,
        reflashLeftBlock: reflashLeftBlock,
        getModel: getModel,
        showResDlg: showResDlg,
        setFlagUpdateSysRes: setFlagUpdateSysRes,
        getSysResUrlByObj: getSysResUrlByObj,

        reflashFuncItems: reflashFuncItems,
        getTemplateNavi: TemplateData.getTemplateNavi,
        getTemplateUserInfo: TemplateData.getTemplateUserInfo,
        setSideBarEditingState: setSideBarEditingState,
        getPageType: getPageType,
        getIsChangeCurData: getIsChangeCurData,
        setIsChangeCurData: setIsChangeCurData,
        getpageItemExtList: getpageItemExtList,
        getCurPageItemExt: getCurPageItemExt,
        state: State,
        FunctionModularMenu: FunctionModularMenu,
        choiseTemplateDiv: choiseTemplateDiv,
        DraftBuoyId: DraftBuoyId
    };
}();


//鼠标拖动代替滚动条
(function drag_Scroll() {

    var _y0 = 0;
    var _y1 = 0;

    //获取鼠标y坐标
    function getY(e) {
        e = e || window.event;
        return e.pageY || e.clientY + document.querySelector(".dragscroll").scrollTop;
    }

    //鼠标事件绑定             
    $(".dragscroll").bind("mousedown mouseup", function (e) {
        if (e.type == "mousedown") {
            _y0 = getY(e);
        } else {
            _y1 = getY(e);
        }
    });

    //判断点击手势，计算移动距离
    var hammerTest = new Hammer(document.querySelector(".dragscroll"));
    hammerTest.on('swipe swipeup swipedown', function (ev) {
        var _top = $(this).scrollTop();
        var y = Math.abs(_y1 - _y0);
        if (ev.type == 'swipeup') {
            $(this).animate({ 'scrollTop': _top + y }, 350);
        } else if (ev.type == 'swipedown') {
            $(this).animate({ 'scrollTop': _top - y }, 350);
        } else {
            return;
        }
    })
})();
