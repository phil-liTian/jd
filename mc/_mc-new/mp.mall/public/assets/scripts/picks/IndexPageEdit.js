var Edit = function () {
    var form = $('#formInfo');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();
    var _PlatForm = $("#platForm").val()
    var _editAction = _PlatForm == 2 ? "AliIndexPageEdit" : "IndexPageEdit";
    var _canDoDefault = false;

    //实体
    var model = {};
    //当前生效配置
    var activeModel = null;

    //指示响应事件是否变更值，true变更，false不变更。用于左侧预览区域点击编辑时不回调修改数据
    var _IsChangeCurData = true;

    //模板默认数据
    var templateDefaultDataList = null;

    var _isPosting = false;//是否正在提交，防js重复提交
    var _needSave = true;//发布前是否要保存草稿
    var _pubID = 0;//将要发布的草稿ID

    var curStep = 0;//当前步骤：1|选择模权，2|导航（侧边栏），3|滚屏
    var curPageItemIndex = -1;//当前正在编辑的首页组件
    var curMenuIndex = -1;//当前正在编辑的首页菜单
    var isEditingSideBar = false;//是否正在编辑侧边栏
    var curBlockIndex = -1;//当前正在编辑的block序号
    var isEditingContentInList = false;//是否正在编辑动态列表中的一项

    var isUpdateSysRes = true;//是否刷新当前项的系统功能数据
    var canTransfer = false;

    /*排序相关*/
    var sortField = "";
    var sortDirection = "";


    var ejsEnum = {
        Navi: "EJSTemplate_Navi",
        NaviFloatBar: "EJSTemplate_NaviFloatBar",
        SideBar: "EJSTemplate_SideBar",
        FocusPhoto: "EJSTemplate_FocusPhoto",
        IndexMenu: "EJSTemplate_IndexMenu",
        Row: "EJSTemplate_Row",

        BottomMenu: "EJSTemplate_BottomMenu",
        RichText: "EJSTemplate_RichText",
        Custom: "EJSTemplate_Custom",
    };

    var PageAsseEnum = {
        Fp: 1,
        Menu: 2,
        Navi: 5,
        Row: 9,

        BottomMenu: 11,//固底菜单
        RichText: 12,
        Custom: 13,
    };


    return {
        init: function () {
            RowEdit.init();
            handleEdit();
            getList();
        },
        edit: edit,
        next: next,
        last: last,
        showAreaByStep:showAreaByStep,
        doEditDefaut: doEditDefaut,
        doEdit: doEdit,
        cancel: cancel,
        confirmCancel: confirmCancel,
        confirmPub: confirmPub,
        doPublish: doPublish,
        deleteSetting: deleteSetting,
        getList: getList,

        addFunction: addFunction,
        editFunction: editFunction,
        delFunction: delFunction,
        confirmDelFunction: confirmDelFunction,

        editFuncContent_Block:editFuncContent_Block,

        addFuncItem: addFuncItem,
        editFuncItem: editFuncItem,
        confirmFuncItem: confirmFuncItem,
        delFuncItem: delFuncItem,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,

        confirmSideBar: confirmSideBar,
        cancelSideBar: cancelSideBar,

        getCurNavigator: getCurNavigator,
        getCurFocusPhotos: getCurFocusPhotos,
        getCurIndexMenu: getCurIndexMenu,
        getCurRow: getCurRow,
        getCurBlock: getCurBlock,
        getCurBlockIndex: getCurBlockIndex,
        setCurBlockIndex: setCurBlockIndex,
        getSysfunctionResList: getSysfunctionResList,

        getActiveFocusPhotos: getActiveFocusPhotos,

        leftPreView: leftPreView,
        reflashLeftBlock: reflashLeftBlock,
        getModel: getModel,
        showResDlg: showResDlg,
        setFlagUpdateSysRes: setFlagUpdateSysRes,
        setTransferState: setTransferState,
        transferHtml: transferHtml,
        getSysResUrlByObj: getSysResUrlByObj,
    };
    function getModel() {
        return model;
    }

    function getCurPageItem() {
        return curPageItemIndex != 999 ? model.PageItemList[curPageItemIndex] : getCurBottomMenu();
    }
    function getCurNavigator() {
        var navi = model.PageItemList[0];
        if (navi && navi.PageAsse == PageAsseEnum.Navi) {
            if (navi.SideBar == 2 && navi.IsVertical == null) {
                navi.IsVertical = true;
            }
        }
        else {
            return null;
        }
        return navi;
    }
    function getCurFocusPhotos() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageAsse == PageAsseEnum.Fp ? pageItem : null;
    }
    function getCurIndexMenu() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageAsse == PageAsseEnum.Menu ? pageItem : null;
    }
    function getCurBottomMenu() {
        var pageItem = model.IndexPage.BottomMenu;
        return pageItem;
    }
    function getCurRow() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageAsse == PageAsseEnum.Row ? pageItem : null;
    }

    //处理标题模板“更多”编辑区域太窄问题
    function setCurRowTitleWidth() {
        //var tMore = $("#pageItemList .dd-row.cur .banner-title .tmpl-block:eq(1)");
        //if (tMore && tMore.width() < 60) {
        //    tMore.width(60);
        //}
    }
    //编辑通用行组件中的一图文
    function editFuncContent_Block(obj) {
        _IsChangeCurData = false;
        var pageItem = getCurRow();
        RowEdit.showEditArea(pageItem);

        _IsChangeCurData = true;
    }

    function setCurBlockIndex(index) {
        curBlockIndex = index;
    }
    function getCurBlockIndex() {
        return curBlockIndex;
    }
    function setFlagUpdateSysRes(flag) {
        isUpdateSysRes = flag;
    }

    function setTransferState(flag) {
        canTransfer = flag;
    }
    //当前编辑图文
    function getCurBlock() {
        var pageItem = getCurRow();
        return pageItem && pageItem.Blocks ? pageItem.Blocks[0] : null;
    }
    //获取当前编辑组件中的ItemList
    function getCurItemList() {
        var list;
        if (curStep == 5) {
            var navi = getCurNavigator();
            list = navi.tmpSideBarButtonList;
        }
        else if (curStep == 3) {
            var focusPhoto = getCurFocusPhotos();
            list = focusPhoto.PhotoInfoList;
        }
        else if (curStep == 4) {
            var indexMenu = getCurIndexMenu();
            list = indexMenu.MenuItemList;
        }
        else if (curStep == 11) {
            var bottomMenu = getCurBottomMenu();
            list = bottomMenu.ItemList;
        }

        return list;
    }

    //除滚屏及导航之外是否还有其他组件
    function hasExceptFp() {
        var flag = false;
        $(model.PageItemList).each(function (index, item) {
            if (item.PageAsse != PageAsseEnum.Navi && item.PageAsse != PageAsseEnum.Fp) {
                flag = true;
                return;
            }
        });
        return flag;
    }

    function checkHasNavi() {
        return model.PageItemList.length > 0 && model.PageItemList[0] && model.PageItemList[0].PageAsse == PageAsseEnum.Navi;
        return flag;
    }

    //是否存在滚屏组件
    function checkHasFocusPhotos() {
        var flag = false;
        $(model.PageItemList).each(function (index, item) {
            if (item.PageAsse == PageAsseEnum.Fp) {
                flag = true;
                return;
            }
        });
        return flag;
    }

    function getActiveNavigator() {
        var navi = activeModel.PageItemList[0];
        if (navi && navi.PageAsse == PageAsseEnum.Navi) {
            if (navi.SideBar == 2 && navi.IsVertical == null) {
                navi.IsVertical = true;
            }
        }
        else {
            return null;
        }
        return navi;
    }
    function getActiveFocusPhotos() {
        var pageItem = null;
        $(activeModel.PageItemList).each(function (index, item) {
            if (item.PageAsse == PageAsseEnum.Fp) {
                pageItem = item;
                return;
            }
        });
        return pageItem;
    }
    function getActiveIndexMenu() {
        var pageItem = null;
        $(activeModel.PageItemList).each(function (index, item) {
            if (item.PageAsse == PageAsseEnum.Menu) {
                pageItem = item;
                return;
            }
        });
        return pageItem;
    }

    //初始化数据处理
    function initData() {
        if (_ID > 0) {
            model = JSON.parse($("#DraftModel").val());
            var navi = model.PageItemList[0];
            if (navi) {
                navi.tmpSideBarButtonList = $.extend(true, [], navi.SideBarButtonList);//迭代克隆
            }

            $(model.PageItemList).each(function (index, item) {
                item._pageItemIndex = index;
            });
        }
        else {
            model = {
                IndexPage: {
                    MallID: _MallID,
                    PlatForm: _PlatForm,
                },
                PageItemList: []
            };

            var navi = {
                MallID: _MallID,
                PageAsse: PageAsseEnum.Navi,
                SideBarButtonList: [],
                tmpSideBarButtonList: [], //仅在取消时重新将SideBarButtonList赋值给tmpSideBarButtonList
                _pageItemIndex: 0,
            };
            model.PageItemList.push(navi);
        }

        activeModel = JSON.parse($("#ActiveModel").val());

        var templateDefaultDataListString = $("#TemplateDataListString").val();
        if (templateDefaultDataListString) {
            templateDefaultDataList = JSON.parse(templateDefaultDataListString);
        }
        else {
            console.warn("获取模板默认数据失败");
        }

        //清空hidden
        $("#ActiveModel").val("");
        $("#DraftModel").val("");
        $("#TemplateDataListString").val("");
    }

    function getDefaultPageItems(templateIndex) {
        //自定义首页
        if (templateIndex == 3) {
            model.PageItemList = [];
            return;
        }

        var pIndex = 0;
        var _pID = 0;

        //取得需要保留的原ID
        var naviID, fpIDList = [], menuIDList = [];
        if (model.PageItemList && model.PageItemList.length > 0) {
            naviID = model.PageItemList[0].ID;
            $(model.PageItemList).each(function (index, item) {
                if (item.PageAsse == PageAsseEnum.Fp) {
                    fpIDList.push(item.ID);
                }
                else if (item.PageAsse == PageAsseEnum.Menu) {
                    menuIDList.push(item.ID);
                }
            });
        }

        //新导航数据
        _pID = naviID;
        var newNavi = $.extend(true, {}, templateDefaultDataList[templateIndex].IndexNavigator);
        if (_pID) {
            newNavi.ID = _pID;
        }
        newNavi._pageItemIndex = pIndex;
        newNavi.tmpSideBarButtonList = $.extend(true, [], newNavi.SideBarButtonList);//迭代克隆

        //新滚屏数据
        var newFpList = $.extend(true, [], templateDefaultDataList[templateIndex].FocusPhotoList);
        $(newFpList).each(function (index, item) {
            pIndex++;
            if (index < fpIDList.length) {
                _pID = fpIDList[index];
                if (_pID) {
                    item.ID = _pID;
                }
            }
            item._pageItemIndex = pIndex;
        });

        //新首页菜单数据
        var newMenuResList = $.extend(true, [], templateDefaultDataList[templateIndex].DefResList);

        var newMenuList = $.extend(true, [], templateDefaultDataList[templateIndex].IndexMenuList);
        $(newMenuList).each(function (index, item) {
            pIndex++;
            if (index < menuIDList.length) {
                _pID = menuIDList[index];
                if (_pID) {
                    item.ID = _pID;
                }
            }
            item._pageItemIndex = pIndex;

            //按钮资源
            $(item.MenuItemList).each(function (subIndex, subItem) {
                subItem.SysfunctionRes = newMenuResList[subIndex];
                subItem.SysfunctionRes.success = true;
            });
        });

        //重置PageItemList
        model.PageItemList = [];
        model.PageItemList.push(newNavi);
        model.PageItemList = model.PageItemList.concat(newFpList);
        model.PageItemList = model.PageItemList.concat(newMenuList);
    }

    //只能增加滚屏、首页菜单、通用行组件
    function addPageItem(pageAsse, templeteID, tmplClass) {
        var pageItemList = model.PageItemList;
        var pageItem;
        switch (pageAsse) {
            case PageAsseEnum.Fp://滚屏
                pageItem = {
                    PageAsse: pageAsse,
                    MallID: _MallID,
                    FocusPhotoStyle: 1,
                    IsBow: false,
                    PhotoInfoList: []
                };
                var item1 = getNewFuncItemData("选项一");
                var item2 = getNewFuncItemData("选项二");
                var item3 = getNewFuncItemData("选项三");
                var item4 = getNewFuncItemData("选项四");
                pageItem.PhotoInfoList.push(item1);
                pageItem.PhotoInfoList.push(item2);
                pageItem.PhotoInfoList.push(item3);
                pageItem.PhotoInfoList.push(item4);
                break;

            case PageAsseEnum.Menu://首页菜单
                pageItem = $.extend(true, {}, templateDefaultDataList[model.IndexPage.PageTemplateStyle - 1].NewIndexMenu);
                break;

            case PageAsseEnum.Navi://首页菜单
                pageItem = $.extend(true, {}, templateDefaultDataList[0].IndexNavigator);
                break;

            case PageAsseEnum.BottomMenu://底部菜单
                pageItem = $.extend(true, {}, templateDefaultDataList[model.IndexPage.PageTemplateStyle - 1].NewBottomMenu);
                break;

            case PageAsseEnum.Row://通用行组件
                pageItem = RowEdit.addPageItem(templeteID, tmplClass);
                break;

            default:
                return null;
        }

        if (pageAsse == PageAsseEnum.Navi) {
            pageItem._pageItemIndex = 0;
            pageItemList.splice(0, 0, pageItem);
        }
        else if (pageAsse == PageAsseEnum.BottomMenu) {//底部
            pageItem._pageItemIndex = 999;
            model.IndexPage.BottomMenu = pageItem;
        }
        else {
            pageItem._pageItemIndex = pageItemList.length;
            pageItemList.push(pageItem);
        }
        return pageItem;
    }

    function removePageItem(pageItemIndex) {
        if (pageItemIndex == 999) {
            model.IndexPage.BottomMenu = null;
            return 999;
        }

        var pageAsse = model.PageItemList[pageItemIndex].PageAsse;
        model.PageItemList.splice(pageItemIndex, 1);
        //重置pageItemIndex
        $(model.PageItemList).each(function (index, item) {
            item._pageItemIndex = index;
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
            curPageItemIndex = $("#pageItemList li.cur").data("pindex");
        }
        console.log(curPageItemIndex);
    }

    //改组件margin
    function chgMarginTop(margin) {
        var pageItem = getCurPageItem();
        pageItem.MarginTop = margin;

        reflashLeft(curStep);
    }
    //改组件背景色
    function chgBgColor(color) {
        var pageItem = getCurPageItem();
        pageItem.BgColor = color;

        reflashLeft(curStep);
    }
    //改组件文字颜色
    function chgFontColor(color) {
        var pageItem = getCurPageItem();
        pageItem.FontColor = color;

        reflashLeft(curStep);
    }

    function handleEdit() {
        var swiper = new Swiper('.swiper-container', {
            pagination: '.swiper-pagination',
            paginationClickable: true
        });

        initData();

        if ($("#HasSetting").val() > 0) {//有数据
            $("#divList").show();
            $("#divLog").show();
        }
        else {
            $("#divFirst").show();
            _canDoDefault = true;
            $("#divLog").hide();
        }

        //显示已发布的内容
        if (_ID==0) {
            leftPreView(true);
        }
        $("#pageItemList .dd-pop").empty();

        $(".cancelbtn-inner").live("click", function () {
            cancelEditTmpl(true);
        });

        //配置按钮点击样式事件
        $(".cfg-btn-group li").click(function () {
            $(this).siblings().find("a").removeClass("active");
            $(this).find("a").not("a[disabled]").addClass("active");

        });

        //配置按钮mouseout事件
        $(".cfg-btn-group li").mouseout(function () {
            setTimeout(function () {
                $(".cfg-btn-group").find("a").removeClass("active");
            }, 600);
        });

        //滚动到功能按钮
        $("#pageItemList").scrollTop($("#pageItemList li.dd-card").height());

        //事件绑定
        $("#btnEditSideBar").click(function () {
            showAreaByStep(100);
            $(".posfix-top").hide();
        });

        $("#btnConfirm").click(function () {
            var id = $("#pubID").val();
            publish(id);
        });

        $("#PageSettingName").keyup(function () {
            if (validPageSettingName()) {
                model.IndexPage.PageSettingName = $("#PageSettingName").val();
            }
        });

        //首页模板
        $("#divTemplateStyle").change(function () {
            if (model.IndexPage.PageTemplateStyle > 0) {//已有时选另一个
                if (!confirm("修改模板样式将会覆盖当前的配置项，确定要更换吗？")) {//取消
                    $.uniform.update($("#divTemplateStyle [name=TemplateStyle]:checked").attr("checked", false));
                    $.uniform.update($("#divTemplateStyle [name=TemplateStyle][value="+model.IndexPage.PageTemplateStyle+"]").attr("checked", true));
                    return;
                }
            }

            //变更模板相关数据
            var newTemplateStyle = $("#divTemplateStyle [name=TemplateStyle]:checked").val();
            var templateIndex = (newTemplateStyle || 1) - 1;
            if (newTemplateStyle == 9) {//第三方首页
                templateIndex = 3;
            }
            if (_ID > 0) {
                model.IndexPage.PageTemplateStyle = newTemplateStyle;
            }
            else {
                model.IndexPage = $.extend(true, {}, templateDefaultDataList[templateIndex].IndexPage);
                model.IndexPage.PageSettingName = $("#PageSettingName").val();
            }

            getDefaultPageItems(templateIndex);

            //左侧图片预览
            leftPreView();
        });

        $("#Remark").keyup(function () {
            $("#WordCount").text($("#Remark").val().length + "/200");
        });

        $("#ThirdIndexUrl").keyup(function () {
            model.IndexPage.ThirdIndexUrl = $("#ThirdIndexUrl").val();
        });

        var clip = new ZeroClipboard($("#aCopy"));
        // 当触发copy事件时，设置用于复制的文本数据
        clip.on("copy", function (e) {
            e.clipboardData.setData("text/plain", $("#SysResUrl").text());
            //alert("复制成功");
        });

        //begin 导航条

        //左侧功能
        $("#HasSideBar").change(function () {
            if ($("#HasSideBar").is(":checked")) {
                $("#btnEditSideBar").show();
                if ($("#divNaviLeftAlign [name=NaviLeftAlign]:checked").val() != 2) {
                    //左侧 选中居中，居左置灰
                    $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign]:checked").attr("checked", false));
                    $("#divNaviLeftAlign [name=NaviLeftAlign][value=2]").trigger("click");
                    $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=2]").attr("checked", true));
                }
                $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=1]").attr("disabled",true));
            }
            else {
                $("#btnEditSideBar").hide();
                //左侧居左可用
                $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=1]").attr("disabled", false));
            }

            if (_IsChangeCurData) {
                var navi = getCurNavigator();
                navi.HasSideBar = $("#HasSideBar").is(":checked");
                navi.SideBar = 1;
                navi.SideBarButtonStyle = 1;

                //开启侧边栏时用模板2中的侧边栏样式
                navi.SideBarButtonList = $.extend(true, [], templateDefaultDataList[1].IndexNavigator.SideBarButtonList);//迭代克隆
                navi.tmpSideBarButtonList = $.extend(true, [], navi.SideBarButtonList);//迭代克隆

                reflashLeft(5);
            }
        });

        $("#divNaviLeftStyle").change(function () {
            if ($("#divNaviLeftStyle [name=NaviLeftStyle]:checked").val() == 1) {
                $("#divNaviLeftAlign").closest(".row").show();
                $("#img_NaviLeftPhoto").closest(".row").show();
                $("#NaviLeftText").closest(".row").show();
                $("#spanNaviLeftTips").closest(".row").show();
            }
            else {
                $("#divNaviLeftAlign").closest(".row").hide();
                $("#img_NaviLeftPhoto").closest(".row").hide();
                $("#NaviLeftText").closest(".row").hide();
                $("#spanNaviLeftTips").closest(".row").hide();
            }

            if (_IsChangeCurData) {
                var navi = getCurNavigator();
                navi.NaviLeftStyle = $("#divNaviLeftStyle [name=NaviLeftStyle]:checked").val();

                if (navi.HasSideBar && navi.NaviLeftStyle == 1) {//有侧边栏，选居中，居左变灰
                    navi.NaviLeftAlign = 2;
                    $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=2]").attr("checked", true));
                }
                else {
                    navi.NaviLeftPhoto = "";
                    navi.NaviLeftText = "";
                    MpTools.setPhotoVal("NaviLeftPhoto", navi.NaviLeftPhoto);
                    $("#NaviLeftText").val("");
                }


                reflashLeft(5);
            }
        });

        $("#divNaviLeftAlign").change(function () {
            if (_IsChangeCurData) {
                var navi = getCurNavigator();
                navi.NaviLeftAlign = $("#divNaviLeftAlign [name=NaviLeftAlign]:checked").val();

                reflashLeft(5);
            }
        });

        $("#NaviLeftText").keyup(function () {
            if (_IsChangeCurData) {
                var navi = getCurNavigator();
                navi.NaviLeftText = $("#NaviLeftText").val();

                reflashLeft(5);
            }
        });


        //右侧功能
        $("#divNaviRightStyle").change(function () {
            $("#divNaviRightCustomerButton").closest(".row").hide();
            $("#img_NaviRightPhoto").closest(".row").hide();
            $("#divSysfunc_NaviRightPhoto").closest(".row").hide();

            if ($("#divNaviRightStyle [name=NaviRightStyle]:checked").val() == 2) {//功能按钮
                $("#divNaviRightCustomerButton").closest(".row").show();
            }
            if ($("#divNaviRightStyle [name=NaviRightStyle]:checked").val() == 1) {//图片自定义按钮
                $("#img_NaviRightPhoto").closest(".row").show();
                $("#divSysfunc_NaviRightPhoto").closest(".row").show();
            }

            if (_IsChangeCurData) {
                var navi = getCurNavigator();
                navi.NaviRightStyle = $("#divNaviRightStyle [name=NaviRightStyle]:checked").val();

                if (navi.NaviRightStyle != 2) {
                    navi.NaviRightCustomerButton = 0;
                    $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").attr("checked", false));
                }
                else {//选中功能按钮时，自动选扫一扫
                    navi.NaviRightCustomerButton = 1;
                    $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").attr("checked", false));
                    $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton][value=1]").attr("checked", true));
                }


                if (navi.NaviRightStyle != 1) {
                    navi.NaviRightPhoto = "";
                    MpTools.setPhotoVal("NaviRightPhoto", navi.NaviRightPhoto);

                    $("#divSysfunc_NaviRightPhoto .sysfunction").emptyCommonSysfunction();
                    navi.SysfunctionResID = 0;//清空系统功能
                }

                reflashLeft(5);
            }
        });

        $("#divNaviRightCustomerButton").change(function () {
            if (_IsChangeCurData) {
                var navi = getCurNavigator();
                navi.NaviRightCustomerButton = $("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").val();

                reflashLeft(5);
            }
        });
        
        //导航悬浮
        $("#IsNaviFloat").change(function () {
            var navi = getCurNavigator();
            if (_IsChangeCurData) {
                navi.IsNaviFloat = $("#IsNaviFloat").is(":checked");

                //如果是悬浮，开启导航悬浮效果
                reflashLeft(5);
            }

        });

        //侧边栏
        //侧边栏样式
        $("#divSideBar .radio-list").change(function () {
            var navi = getCurNavigator();
            var sideBar = $("#divSideBar [name=SideBar]:checked").val();
            if (sideBar == 2) {
                $("#img_SideBarTopPhoto").closest(".row").hide();

                if (_IsChangeCurData) {
                    //竖向导航
                    $("#IsVertical").closest(".row").show();
                    if (!$("#IsVertical").is(":checked")) {
                        $("#IsVertical").trigger("click");
                    }
                }

                //显示第二种侧边栏
                $(".dd-LeftMenu").hide();
                $(".dd-LeftMenu1").show();

                //清除顶部图片
                MpTools.setPhotoVal("SideBarTopPhoto", "");
            }
            else if (sideBar==1) {
                $("#img_SideBarTopPhoto").closest(".row").show();

                if (_IsChangeCurData) {
                    //竖向导航
                    $("#IsVertical").closest(".row").hide();
                    if ($("#IsVertical").is(":checked")) {
                        $("#IsVertical").trigger("click");
                    }
                }

                //显示第一种侧边栏
                $(".dd-LeftMenu").show();
                $(".dd-LeftMenu1").hide();
            }

            showSideBarMenuIcon();

            reflashLeft(100);

            $(".dd-LeftMenu .log_pic img").attr("src", $("#img_SideBarTopPhoto").attr("src"));
        });

        //导航悬浮
        $("#IsVertical").change(function () {
            showSideBarMenuIcon();
            reflashLeft(100);
        });

        //显示默认图标
        function showSideBarMenuIcon() {
            $("#divSideBarMenuDefaultIcon").hide();
            $("#img_SideBarOpenIcon").closest(".row").hide();
            $("#img_SideBarCloseIcon").closest(".row").hide();

            var sideBar = $("#divSideBar [name=SideBar]:checked").val();
            var isVertical = $("#IsVertical").is(":checked");
            var isCustomer = ($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").val() == 1);//true自定义,false默认
            if (isCustomer) {
                $("#img_SideBarOpenIcon").closest(".row").show();
                $("#lblOpenIcon").text("打开/关闭菜单：");
                if (sideBar == 2) {
                    $("#lblOpenIcon").text("打开菜单：");
                    $("#img_SideBarCloseIcon").closest(".row").show();
                }
            }
            else {//默认图标
                //清除自定义图片
                MpTools.setPhotoVal("SideBarOpenIcon", "");
                MpTools.setPhotoVal("SideBarCloseIcon", "");
                $("#divSideBarMenuDefaultIcon").show();

                if (sideBar == 1) {
                    $("#divSideBarMenuDefaultIcon .defaulticon1").show();
                    $("#divSideBarMenuDefaultIcon .defaulticon2").hide();
                    $("#divSideBarMenuDefaultIcon .defaulticon2ex").hide();
                }
                else if (sideBar == 2) {
                    if (isVertical) {
                        $("#divSideBarMenuDefaultIcon .defaulticon2").show();
                        $("#divSideBarMenuDefaultIcon .defaulticon2ex").hide();
                    }
                    else {
                        $("#divSideBarMenuDefaultIcon .defaulticon2ex").show();
                        $("#divSideBarMenuDefaultIcon .defaulticon2").hide();
                    }
                    $("#divSideBarMenuDefaultIcon .defaulticon1").hide();
                }
            }
        }

        //菜单图标
        $("#divIsCustomerSideBarMenuIcon").change(function () {
            showSideBarMenuIcon();

            reflashLeft(100);
            $(".dd-LeftMenu .log_pic img").attr("src", $("#img_SideBarTopPhoto").attr("src"));
        });

        //顶部功能（暂时只有图片，没有用户头像/登录）
        $("#divSideBarTopStyle").change(function () {
            if ($("#divSideBarTopStyle [name=SideBarTopStyle]:checked").val()==2) {
                $("#img_SideBarTopPhoto").closest(".row").show();
            }
            else {
                $("#img_SideBarTopPhoto").closest(".row").hide();
            }
        });

        $("#divSideBarButtonStyle").change(function () {
            if ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").length > 0) {
                $("#btnAddFuncItem_SideBar").attr("disabled", false);
            }
            else {
                $("#btnAddFuncItem_SideBar").attr("disabled", true);
            }

            var isNameTitle = ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val() == 1);//true文字标题,false图片标题
            if (isNameTitle) {
                $("#divFuncItems_SideBar tbody .itemName-text").show();
                $("#divFuncItems_SideBar tbody .itemName-img").hide();
            }
            else {
                $("#divFuncItems_SideBar tbody .itemName-text").hide();
                $("#divFuncItems_SideBar tbody .itemName-img").show();
            }

            reflashLeft(100);
            $(".dd-LeftMenu .log_pic img").attr("src", $("#img_SideBarTopPhoto").attr("src"));
        });

        //end 导航条


        //begin 滚屏
        
        $("#divFocusPhotoStyle").change(function () {
            var focusPhoto = getCurFocusPhotos();
            var focusPhotoStyle = $("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").val();
            if (focusPhoto.FocusPhotoStyle && focusPhotoStyle && focusPhoto.FocusPhotoStyle != focusPhotoStyle && focusPhoto.PhotoInfoList && focusPhoto.PhotoInfoList.length>0) {
                //原来有样式的情况下更换样式，确认则更换样式需重要上传图片
                var confirmOK;
                if (focusPhotoStyle == 3) {//全屏
                    confirmOK = confirm("更换样式原图片尺寸不可用，需要重新上传图片，确认更换吗？\n选择此样式时导航栏底部将改为透明以显示此组件。")
                }
                else {
                    confirmOK = confirm("更换样式原图片尺寸不可用，需要重新上传图片，确认更换吗？");
                }

                if (confirmOK) {
                    //清空图片
                    $(focusPhoto.PhotoInfoList).each(function (index, item) {
                        item.Photo = "";
                    });
                    reflashFuncItems(3);
                }
                else {//取消操作
                    $.uniform.update($("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").attr("checked", false));
                    $.uniform.update($("#divFocusPhotoStyle [name=FocusPhotoStyle][value=" + focusPhoto.FocusPhotoStyle + "]").attr("checked", true));
                    return;
                }
            }
            if (focusPhotoStyle == 3) {//全屏
                $("#IsBow").closest(".row").hide();
                if ($("#IsBow").is(":checked")) {
                    $("#IsBow").trigger("click")
                }
            }
            else {
                $("#IsBow").closest(".row").show();
            }

            if (focusPhotoStyle && (focusPhotoStyle != 4 || focusPhotoStyle == 4 && $("#DisplayHeight").val().length>0)) {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", false);
            }
            else {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", true);
            }

            if (_IsChangeCurData) {
                focusPhoto.FocusPhotoStyle = focusPhotoStyle;
                if (focusPhoto.FocusPhotoStyle == 1) {
                    focusPhoto.DisplayHeight = 320;
                }
                else if (focusPhoto.FocusPhotoStyle == 2) {
                    focusPhoto.DisplayHeight = 440;
                }
                else if (focusPhoto.FocusPhotoStyle == 3) {
                    focusPhoto.DisplayHeight = 1250;
                }
            }

            if (focusPhotoStyle == 4) {//自定义高度
                $("#DisplayHeight").closest(".row").show();
                $("#DisplayHeight").val(focusPhoto.DisplayHeight);
            }
            else {
                $("#DisplayHeight").closest(".row").hide();
            }

            reflashLeft(3);

            //刷新导航
            reflashLeft(5, true);
        });

        $("#DisplayHeight").keyup(function () {
            if ($("#DisplayHeight").val().length > 0) {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", false);
            }
            else {
                $("#btnAddFuncItem_FocusPhoto").attr("disabled", true);
            }

            var focusPhoto = getCurFocusPhotos();
            focusPhoto.DisplayHeight = $("#DisplayHeight").val();
            reflashLeft(3);
        });

        $("#IsBow").change(function () {
            var focusPhoto = getCurFocusPhotos();
            focusPhoto.IsBow = $("#IsBow").is(":checked");
            reflashLeft(3);
        });
        //end 滚屏


        //begin 首页菜单
        //样式
        $("#divIndexMenuStyle").change(function () {
            var rowCount1, rowCount2;
            var indexMenu = getCurIndexMenu();
            if (_IsChangeCurData) {
                rowCount1 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
                indexMenu.IndexMenuStyle = $("#divIndexMenuStyle [name=IndexMenuStyle]:checked").val();
                rowCount2 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
            }



            reflashLeft(4);

            if (_IsChangeCurData && rowCount2 != rowCount1) {
                //设置背景图提示语
                setIndexMenuBgTips();
                if (indexMenu.HasBackgroundPhoto) {
                    $("#divConfirm_ReupoadPhoto").modal("show");
                }
            }
        });

        //背景图
        $("#HasBackgroundPhoto").change(function () {
            var indexMenu = getCurIndexMenu();
            var isChecked = $("#HasBackgroundPhoto").is(":checked");
            indexMenu.HasBackgroundPhoto = isChecked;
            indexMenu.FontColor = "";
            $.uniform.update($("#divFontColor [name=FontColorType]:checked").attr("checked", false));
            $.uniform.update($("#divFontColor [name=FontColorType][value=0]").attr("checked", true));
            if (isChecked) {
                $("#img_BackgroundPhoto").closest(".row").show();

                $("#divFontColor").closest(".row").show();
            }
            else {
                chgIndexMenuBgPhoto("");
                $("#img_BackgroundPhoto").closest(".row").hide();
                $("#img_BackgroundPhoto").attr("src", App.FullDefaultSrc);
                $("#hi_BackgroundPhoto").val('');

                chgIndexMenuFontColor("");
                $("#divFontColor").closest(".row").hide();
                $("#IndexMenuFontColor").closest(".row").hide();
                $('#IndexMenuFontColor').val("");
                $('.coner-color').css("background-color", $('#IndexMenuFontColor').val());
            }
            reflashLeft(4);
        });


        //字体颜色
        $('#IndexMenuFontColor').colorpicker({
            format: 'hex'
        });
        $('#IndexMenuFontColor').blur(function () {
            $('.coner-color').css("background-color", $(this).val());
            chgIndexMenuFontColor($(this).val());
        }).click(function () {
            $('.coner-color').css("background-color", $(this).val());
            chgIndexMenuFontColor($(this).val());
        });
        //字体颜色
        $("#divFontColor").change(function () {
            var type = $("#divFontColor [name=FontColorType]:checked").val();
            if (type == 1) {//自定义，默认颜色值为
                $('#IndexMenuFontColor').val("#333333");
                $('#IndexMenuFontColor').closest(".row").show();
            }
            else {
                $('#IndexMenuFontColor').val("");
                $('#IndexMenuFontColor').closest(".row").hide();
            }
            $('.coner-color').css("background-color", $('#IndexMenuFontColor').val());
            chgIndexMenuFontColor($('#IndexMenuFontColor').val());
        });
        //end 首页菜单

        //组件设置初始值颜色
        //$('#divItemCommon .colorpicker-component').attr('data-color', 'rgba(255,255,254,1)');
        $('#divItemCommon .colorpicker-component').colorpicker({
            format: 'rgba'
        });
        $('.colorinput').blur(function (e) {
            $(this).siblings('.coner-color').css("background-color", $(this).val());
        });
        $("#BgColor").change(function () {
            if (_IsChangeCurData) {
                chgBgColor($(this).val());
            }
        });
        $("#FontColor").change(function () {
            if (_IsChangeCurData) {
                chgFontColor($(this).val());
            }
        });
        $("#MarginTop").change(function () {
            if (_IsChangeCurData) {
                var val = $(this).val();
                if (!val) {
                    val = 0;
                }
                chgMarginTop(val);
            }
        });

        $(".make-switch").bootstrapSwitch();

        $("#DisplayHeight").inputmask("decimal", { digits: 0, allowMinus: false });


        var resIDList = [];
        var navi = getCurNavigator();
        if (navi && navi.SysfunctionResID) {
            resIDList.push(navi.SysfunctionResID);
        }


        //初始化图片上传控件
        handleUploadifive();


        //初始化系统功能组件
        $(".sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: _MallID,
            isEdit: _ID > 0,
            resList: [],
            resIDList: resIDList,
            supportKeyup: true,
            showNoOption: true,//显示“无”选项
            onChange: function () {
                if (isUpdateSysRes) {
                    if (curStep == 5 && !isEditingSideBar) {//导航条，且不是在编辑侧边栏
                        //右侧系统功能
                        var navi = getCurNavigator();
                        navi.SysfunctionRes = $("#divSysfunc_NaviRightPhoto .sysfunction").getSysfunctionResult();
                    }
                }

                if (curStep == 90) {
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

        
        if (_ID > 0) {
            var step = Tools.GetParam("step");
            var index = Tools.GetParam("itemIndex");
            var blockIndex = Tools.GetParam("blockIndex");
            edit(step, index, blockIndex, true);
        }
    }

    //初始化图片上传控件
    function handleUploadifive() {
        //-----begin 初始化图片上传控件-----

        //初始化图片上传控件
        $("#img_ItemPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_ItemPhoto", "上传", 56, 25, "div_QueueForUploadify_ItemPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (curStep == 5) {
                            if (pw > 54 || ph > 54) {
                                window.alert("请上传54PX*54PX以内的图片");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }
                        else if (curStep == 3) {
                            var height = getFocusPhotoHeight();
                            if (pw != 750 || ph != height) {
                                window.alert("请上传750PX*" + height + "PX的图片");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }
                        else if (curStep == 4) {
                            if (pw != 90 || ph != 90) {
                                window.alert("请上传90PX*90PX的图片");
                                return false;
                            }

                            imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                            $("#hi_PhotoWidth").val(pw);
                            $("#hi_PhotoHeight").val(ph);
                        }
                        else if (curStep == 11) {
                            if (pw != ph ) {
                                window.alert("请上传宽、高比例为 1:1的图片");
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
        $('#btn_RemoveItemPhoto').click(function () {
            MpTools.setPhotoVal("ItemPhoto", "");
            $("#hi_PhotoWidth").val(0);
            $("#hi_PhotoHeight").val(0);
        });

        //初始化图片上传控件--侧边栏图片标题
        $("#img_ItemTitlePhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_ItemTitlePhoto", "上传", 56, 25, "div_QueueForUploadify_ItemTitlePhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (ph != 54) {
                            window.alert("请上传高 54PX，大小在 800KB 以内的图片");
                            return false;
                        }
                        MpTools.setPhotoVal("ItemTitlePhoto", App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $('#btn_RemoveItemTitlePhoto').click(function () {
            MpTools.setPhotoVal("ItemTitlePhoto", '');
        });


        //初始化图片上传控件 NaviLeftPhoto
        MpTools.myUploadifive("NaviLeftPhoto", 1, 50, 3, "请上传高50PX的图片",
            function (resJSON) {
                chgNaviLeftPhoto(App.img_folder + "/" + resJSON.filePath);
            },
            function () {
                chgNaviLeftPhoto("");
            });

        //初始化图片上传控件 NaviRightPhoto
        MpTools.myUploadifive("NaviRightPhoto", 1, 50, 3, "请上传高50PX的图片",
            function (resJSON) {
                chgNaviRightPhoto(App.img_folder + "/" + resJSON.filePath);
            },
            function () {
                chgNaviRightPhoto("");
            });

        //初始化图片上传控件 SideBarTopPhoto
        MpTools.myUploadifive("SideBarTopPhoto", 280, 180, 11, "请上传最大尺寸280PX*180PX以内的图片",
            function (resJSON) {
                $(".dd-LeftMenu .log_pic img").attr("src", $("#img_SideBarTopPhoto").attr("src"));
            },
            function () {
                $(".dd-LeftMenu .log_pic img").attr("src", App.FullDefaultSrc);
            });


        //初始化图片上传控件 SideBarOpenIcon
        MpTools.myUploadifive("SideBarOpenIcon", 54, 54, 11, "请上传最大尺寸54PX*54PX以内的图片", function (resJSON) {
        }, null);

        //初始化图片上传控件 SideBarCloseIcon
        MpTools.myUploadifive("SideBarCloseIcon", 54, 54, 11, "请上传最大尺寸54PX*54PX以内的图片", function (resJSON) {
        }, null);

        //初始化图片上传控件 BackgroundPhoto
        $("#img_BackgroundPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_BackgroundPhoto", "上传", 56, 25, "div_QueueForUploadify_BackgroundPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    var imgSrc;
                    App.imgLoad(upUrl, function (pw, ph) {
                        var tPh = getIndexMenuBgHeight();
                        if (pw != 750 || ph != tPh) {
                            window.alert("请上传750PX" + tPh + "PX以内的图片");
                            return false;
                        }

                        imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath).replace("_50x50_1", "");

                        $("#img_BackgroundPhoto").attr("src", imgSrc);
                        $("#hi_BackgroundPhoto").val(App.img_folder + "/" + resJSON.filePath);

                        chgIndexMenuBgPhoto(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $('#btn_RemoveBackgroundPhoto').click(function () {
            $("#img_BackgroundPhoto").attr("src", App.FullDefaultSrc);
            $("#hi_BackgroundPhoto").val('');
            chgIndexMenuBgPhoto("");
        });

        //-----end 初始化图片上传控件-----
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

    function getTypeByIndex(pageItemIndex) {
        var type;
        if (pageItemIndex == 999) {//固底菜单
            return 11;
        }
        var pageItem = model.PageItemList[pageItemIndex];
        switch (pageItem.PageAsse) {
            case PageAsseEnum.Navi://导航条
                type = 5;
                break;

            case PageAsseEnum.Fp://滚屏
                type = 3;
                break;

            case PageAsseEnum.Menu://首页菜单
                type = 4;
                break;

            case PageAsseEnum.Row://通用行组件
                type = 9;
                break;

            default:
                break;
        }

        return type;
    }

    //计算首页菜单背景图高度
    function getIndexMenuBgHeight() {
        var height = 0;
        var indexMenu = getCurIndexMenu();
        if (indexMenu) {
            var rowCount = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
            height = rowCount > 0 ? 176 * rowCount : 176;
        }
        return height;
    }

    //设置首页菜单背景图上传提示语
    function setIndexMenuBgTips() {
        var bgHeight = getIndexMenuBgHeight();
        $("#spanBackgroundPhotoTips").html("请上传 750PX" + bgHeight + "PX，大小在 1M 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。");
    }

    //改首页菜单背景图图片
    function chgIndexMenuBgPhoto(photo) {
        var indexMenu = getCurIndexMenu();
        indexMenu.BackgroundPhoto = photo;

        reflashLeft(4);
    }

    //改首页菜单文字颜色
    function chgIndexMenuFontColor(photo) {
        var indexMenu = getCurIndexMenu();
        indexMenu.FontColor = photo;

        reflashLeft(4);
    }

    function showIndexMenuFontColor() {

    }

    //改左侧功能图片
    function chgNaviLeftPhoto(photo) {
        var navi = getCurNavigator();
        navi.NaviLeftPhoto = photo;

        reflashLeft(5);
    }

    //改右侧功能图片
    function chgNaviRightPhoto(photo) {
        var navi = getCurNavigator();
        navi.NaviRightPhoto = photo;

        reflashLeft(5);
    }


    //侧边栏确定按钮
    function confirmSideBar() {
        if ($("#divSideBar [name=SideBar]:checked").length == 0) {
            App.showTips("未选择侧边栏样式");
            return false;
        }
        if ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").length == 0) {
            App.showTips("未选择选项设置");
            return false;
        }

        if ($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").length == 0) {
            App.showTips("未选择选项设置");
            return false;
        }

        var sideBar = $("#divSideBar [name=SideBar]:checked").val();
        var isVertical = (sideBar==2 && $("#IsVertical").is(":checked"));
        var isCustomerSideBarMenuIcon = $("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").val() == 1;
        var sideBarOpenIcon = $("#hi_SideBarOpenIcon").val();
        var sideBarCloseIcon = $("#hi_SideBarCloseIcon").val();
        if (isCustomerSideBarMenuIcon == 1) {
            if (!sideBarOpenIcon) {
                App.showTips("未上传打开菜单图标");
                return false;
            }
            if (sideBar == 2 && !sideBarCloseIcon) {
                App.showTips("未上传关闭菜单图标");
                return false;
            }
        }

        //保存
        var navi = getCurNavigator();
        navi.SideBar = sideBar;
        navi.IsVertical = isVertical;
        navi.IsCustomerSideBarMenuIcon = isCustomerSideBarMenuIcon;
        navi.SideBarOpenIcon = sideBarOpenIcon;
        navi.SideBarCloseIcon = sideBarCloseIcon;
        navi.SideBarTopStyle = $("#divSideBarTopStyle [name=SideBarTopStyle]:checked").val();
        navi.SideBarTopPhoto = $("#hi_SideBarTopPhoto").val();
        navi.SideBarButtonStyle = $("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val();
        navi.SideBarButtonList = $.extend(true,[],navi.tmpSideBarButtonList);//迭代克隆

        //跳转
        isEditingSideBar = false;
        showAreaByStep(5);
    }

    function cancelSideBar() {
        var navi = getCurNavigator();
        navi.tmpSideBarButtonList = $.extend(true, [], navi.SideBarButtonList);//迭代克隆

        //跳转
        isEditingSideBar = false;
        showAreaByStep(5);
    }

    //添加功能组件
    function addFunction(type, templateID, tmplClass) {
        var pageItem, html;
        if (type == 3) {//滚屏
            //如果已经存在滚屏，则添加滚屏按钮不可点击
            if ($("#btnAddFunction").attr("disabled")) {
                return false;
            }

            pageItem = addPageItem(PageAsseEnum.Fp);
            html = getEJS(ejsEnum.FocusPhoto, pageItem);
        }
        else if (type == 4) {//首页菜单
            pageItem = addPageItem(PageAsseEnum.Menu);
            html = getEJS(ejsEnum.IndexMenu, pageItem);
        }
        else if (type == 5) {//导航
            if ($("#btnAddNavi").attr("disabled")) {
                return false;
            }

            pageItem = addPageItem(PageAsseEnum.Navi);
            html = getEJS(ejsEnum.Navi, pageItem);
        }
        else if (type == 9) {//行组件
            pageItem = addPageItem(PageAsseEnum.Row, templateID, tmplClass);
            html = getEJS(ejsEnum.Row, pageItem);

            $(html).find("saveCur-inner").remove();
        }
        else if (type == 11) {//固底菜单
            if ($("#btnAddBottomMenu").attr("disabled")) {
                return false;
            }

            var emptyBottom = '<li style="height:100px;" class="dd-bottommenu-ex"></li>';
            pageItem = addPageItem(PageAsseEnum.BottomMenu);
            html = getEJS(ejsEnum.BottomMenu, pageItem);
            html = emptyBottom + html;
        }
        else if (type == 12) {//富文本
            pageItem = addPageItem(PageAsseEnum.RichText);
            html = getEJS(ejsEnum.RichText, pageItem);
        }
        else if (type == 13) {//自定义
            pageItem = addPageItem(PageAsseEnum.Custom);
            html = getEJS(ejsEnum.Custom, pageItem);
        }
        else {
            return;
        }

        if (type == 5) {//会员信息
            $('#pageItemList .dd-card').after(html);
        }
        else if ($('#pageItemList .dd-bottommenu-ex').length == 0) {
            $('#pageItemList').append(html);
        }
        else {
            $('#pageItemList .dd-bottommenu-ex').before(html);
        }

        if (type == 5) {
            fixSort();
            fixPageSort();
        }

        editFunction(null, pageItem._pageItemIndex);
        reflashLeft(type);
        if (type == 9) {
            initAnimation();
        }

        showAreaByStep(type);

        //滚动到新加功能所在位置
        if (type == 5) {
            $("#cfg-module").scrollTop(0);
        } else {
            $("#cfg-module").scrollTop($("#pageItemList")[0].scrollHeight);
        }
    }

    //设置导航左侧右侧黑图或白图,black:true|黑，false|白。
    function blackOrWhiteNaviImg(black, naviRightCustomerButton) {
        var img, src;
        //左上角侧边栏
        img = black ? "/a/mp/assets/img/picks/navigator-sidebar-corner2x.png" : "/a/mp/assets/img/picks/navigator-sidebar-corner-white.png";
        src = $(".posfix-top .indexTop-left img").attr("src", img);

        //右扫一扫
        if (naviRightCustomerButton == 1) {
            img = black ? "/assets/img/picks/navigator-right-scan.png" : "/assets/img/picks/navigator-right-scan-white.png";
            src = $(".posfix-top .indexTop-right img").attr("src", img);
        }
        //右个人中心
        if (naviRightCustomerButton == 2) {
            img = black ? "/assets/img/picks/navigator-right-mine.png" : "/assets/img/picks/navigator-right-mine-white.png";
            src = $(".posfix-top .indexTop-right img").attr("src", img);
        }
    }

    //复制到悬浮
    function reflashFloatSideBar(isPublished) {
        //var navi = getCurNavigator();
        var navi = isPublished ? getActiveNavigator() : getCurNavigator();
        var focusPhoto = isPublished ? getActiveFocusPhotos() : getCurFocusPhotos();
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
        blackOrWhiteNaviImg(black, navi.NaviRightCustomerButton);
    }

    //右侧功能模块的添加编辑，控制预览区、编辑区（点击预览区项时编辑，添加删除组件时编辑，选择模块下一步时编辑）
    function editFunction(obj,pIndex) {
        var pageItemIndex = obj ? $(obj).closest("li").data('pindex') : pIndex;
        console.log(pageItemIndex);
        //设置当前编辑组件index
        curPageItemIndex = pageItemIndex;

        var type = getTypeByIndex(pageItemIndex);
        curStep = type;

        var obj = curStep != 11 ? $('#pageItemList li.dd-function:eq(' + pageItemIndex + ') .dd-pop a:first') : $('#pageItemList li.dd-bottommenu .dd-pop a:first');
        //选中效果
        if ($(obj).closest("li").hasClass("cur") == false) {
            $('#pageItemList li').removeClass("cur");
            $('#pageItemList li .dd-cur').hide();
            $(obj).closest("li").addClass("cur");
            $(obj).closest("li").find('.dd-cur').show();
        }
        if (type == 9) {
            console.log($(obj).closest("li").find(".tempItem").attr("class"));
        }

        //预览区
        showAreaByStep(type);

        if (type == 5) {//导航
            //编辑区
            editFuncContent_Navi();
        }
        else if (type == 3) {//滚屏
            editFuncContent_FocusPhoto();
        }
        else if (type == 4) {//首页菜单
            editFuncContent_IndexMenu();
        }
        else if (type == 9) {//行组件
            editFuncContent_Block(obj);

            setCurRowTitleWidth();
        }
        else if (type == 11) {//固底菜单
            editFuncContent_BottomMenu();
        }
        $("#display-con").scrollTop(0);//右侧内容编辑区域滚动到顶部
    }

    function confirmDelFunction(obj) {
        $('#divConfirm_DelFunction').modal('show');
        $("#btnDelFunction").unbind("click").bind("click", function () {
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
                curPageItemIndex = model.PageItemList.length - 1;
            }
            else if (curPageItemIndex > 0) {
                curPageItemIndex -= 1;
            }
            isCurChanged = true;
        }
        //删除前面组件时curPageItemIndex-1
        else if (pageItemIndex < curPageItemIndex) {
            curPageItemIndex -= 1;
        }

        $(obj).closest("li").remove();
        if (pageItemIndex == 999) {
            $("li.dd-bottommenu-ex").remove();
        }
        resetFunctionIndex();
        if (pageAsse == PageAsseEnum.Navi) {
            $("#btnAddNavi").attr("disabled", false);
        }
        if (pageAsse == PageAsseEnum.Fp) {
            $("#btnAddFunction").attr("disabled", false);
        }
        else if (pageAsse == 999) {
            $("#btnAddBottomMenu").attr("disabled", false);
        }

        if (model.PageItemList.length == 0) {
            curStep = -2;
            showAreaByStep(curStep);
            return;
        }

        //编辑
        if (isCurChanged) {
            editFunction(null, curPageItemIndex);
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
        $("#BgColor").val(pageItem.BgColor);
        $("#BgColor").siblings('.coner-color').css("background-color", $('#BgColor').val());
        $("#FontColor").val(pageItem.FontColor);
        $("#FontColor").siblings('.coner-color').css("background-color", $('#FontColor').val());
    }

    //编辑导航条
    function editFuncContent_Navi() {
        _IsChangeCurData = false;
        isUpdateSysRes = false;

        var navi = getCurNavigator();

        //清空原状态
        if ($("#HasSideBar").is(":checked")) {
            $("#HasSideBar").trigger("click")
        }
        $("#btnEditSideBar").hide();
        $("#divNaviLeftStyle [name=NaviLeftStyle][value=0]").trigger("click");
        $.uniform.update($("#divNaviLeftStyle [name=NaviLeftStyle]:checked").attr("checked", false));
        $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign]:checked").attr("checked", false));
        $("#img_NaviLeftPhoto").attr("src", App.FullDefaultSrc);
        $("#hi_NaviLeftPhoto").val("");
        $("#NaviLeftText").val("");
        $("#divNaviRightStyle [name=NaviRightStyle][value=0]").trigger("click")
        $.uniform.update($("#divNaviRightStyle [name=NaviRightStyle]:checked").attr("checked", false));
        $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").attr("checked", false));
        $("#img_NaviRightPhoto").attr("src", App.FullDefaultSrc);
        $("#hi_NaviRightPhoto").val("");
        $("#divSysfunc_NaviRightPhoto .sysfunction").emptyCommonSysfunction();
        if ($("#IsNaviFloat").is(":checked")) {
            $("#IsNaviFloat").trigger("click")
        }
        

        //展现
        //有没有侧边栏,默认没有
        if (navi.HasSideBar==true) {
            $("#HasSideBar").trigger("click")
        }
        //左侧功能
        if (navi.NaviLeftStyle>=0) {//有值
            $("#divNaviLeftStyle [name=NaviLeftStyle][value=" + navi.NaviLeftStyle + "]").trigger("click");
            $.uniform.update($("#divNaviLeftStyle [name=NaviLeftStyle][value=" + navi.NaviLeftStyle + "]").attr("checked", true));

            if (navi.NaviLeftStyle == 1) {
                if (navi.NaviLeftAlign) {
                    $("#divNaviLeftAlign [name=NaviLeftAlign][value=" + navi.NaviLeftAlign + "]").trigger("click");
                    $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=" + navi.NaviLeftAlign + "]").attr("checked", true));
                }
                MpTools.setPhotoVal("NaviLeftPhoto", navi.NaviLeftPhoto);

                if (navi.NaviLeftText) {
                    $("#NaviLeftText").val(navi.NaviLeftText);
                }
            }
        }



        //右侧功能
        if (navi.NaviRightStyle>=0) {//有值
            $("#divNaviRightStyle [name=NaviRightStyle][value=" + navi.NaviRightStyle + "]").trigger("click")
            $.uniform.update($("#divNaviRightStyle [name=NaviRightStyle][value=" + navi.NaviRightStyle + "]").attr("checked", true));
            if (navi.NaviRightStyle == 2 && navi.NaviRightCustomerButton > 0) {//功能按钮
                $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton][value=" + navi.NaviRightCustomerButton + "]").attr("checked", true));
            }
            else if (navi.NaviRightStyle == 1) {//图片
                MpTools.setPhotoVal("NaviRightPhoto", navi.NaviRightPhoto);

                $("#divSysfunc_NaviRightPhoto .sysfunction").setCommonSysfunction(0, navi.SysfunctionRes, navi.SysfunctionResID);
            }

        }

        if (navi.IsNaviFloat == true) {
            $("#IsNaviFloat").trigger("click")
        }

        _IsChangeCurData = true;
        isUpdateSysRes = true;
    }

    //编辑侧边栏
    function editFuncContent_SideBar() {
        _IsChangeCurData = false;
        var navi = getCurNavigator();
        //清空原状态
        if($("#IsVertical").is(":checked")){
            $("#IsVertical").trigger("click");
        }

        //展现
        $.uniform.update($("#divSideBar [name=SideBar]:checked").attr("checked", false));
        if (navi.SideBar) {
            $("#divSideBar [name=SideBar][value=" + navi.SideBar + "]").trigger("click");
            $.uniform.update($("#divSideBar [name=SideBar][value=" + navi.SideBar + "]").attr("checked", true));
        }
        //竖向导航
        if (navi.SideBar == 2) {
            $("#IsVertical").closest(".row").show();
        }
        else {
            $("#IsVertical").closest(".row").hide();
        }
        if (navi.IsVertical) {
            $("#IsVertical").trigger("click");
        }

        //打开关闭菜单图标
        $.uniform.update($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").attr("checked", false));
        var isCustomerMenuIcon = navi.IsCustomerSideBarMenuIcon ? 1 : 0;
        $("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon][value=" + isCustomerMenuIcon + "]").trigger("click");
        $.uniform.update($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon][value=" + isCustomerMenuIcon + "]").attr("checked", true));
        MpTools.setPhotoVal("SideBarOpenIcon", navi.SideBarOpenIcon);
        MpTools.setPhotoVal("SideBarCloseIcon", navi.SideBarCloseIcon);
        MpTools.setPhotoVal("SideBarTopPhoto", navi.SideBarTopPhoto);

        $.uniform.update($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").attr("checked", false));
        if (navi.SideBarButtonStyle) {
            $("#divSideBarButtonStyle [name=SideBarButtonStyle][value=" + navi.SideBarButtonStyle + "]").trigger("click");
            $.uniform.update($("#divSideBarButtonStyle [name=SideBarButtonStyle][value=" + navi.SideBarButtonStyle + "]").attr("checked", true));
        }

        if ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").length > 0) {
            $("#btnAddFuncItem_SideBar").attr("disabled", false);
        }
        else {
            $("#btnAddFuncItem_SideBar").attr("disabled", true);
        }
        //

        //列表项
        reflashFuncItems(5);

        _IsChangeCurData = true;
    }

    //编辑滚屏
    function editFuncContent_FocusPhoto() {
        _IsChangeCurData = false;
        var focusPhoto = getCurFocusPhotos();
        //清空原状态

        //展现---
        $.uniform.update($("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").attr("checked", false));
        if (focusPhoto.FocusPhotoStyle) {
            $("#divFocusPhotoStyle [name=FocusPhotoStyle][value=" + focusPhoto.FocusPhotoStyle + "]").trigger("click")
            $.uniform.update($("#divFocusPhotoStyle [name=FocusPhotoStyle][value=" + focusPhoto.FocusPhotoStyle + "]").attr("checked", true));
        }

        var isBow = focusPhoto.IsBow || false;
        if ($("#IsBow").is(":checked") != isBow) {
            $("#IsBow").trigger("click")
        }
        //列表项
        reflashFuncItems(3);

        //编辑图片的弹出框设置


        _IsChangeCurData = true;
    }

    //编辑首页菜单
    function editFuncContent_IndexMenu() {
        _IsChangeCurData = false;
        var indexMenu = getCurIndexMenu();

        //展现---
        $.uniform.update($("#divIndexMenuStyle [name=IndexMenuStyle]:checked").attr("checked", false));
        if (indexMenu.IndexMenuStyle) {
            $("#divIndexMenuStyle [name=IndexMenuStyle][value=" + indexMenu.IndexMenuStyle + "]").trigger("click")
            $.uniform.update($("#divIndexMenuStyle [name=IndexMenuStyle][value=" + indexMenu.IndexMenuStyle + "]").attr("checked", true));
        }

        $.uniform.update($("#HasBackgroundPhoto").attr("checked", indexMenu.HasBackgroundPhoto));
        $.uniform.update($("#divFontColor [name=FontColorType]:checked").attr("checked", false));
        $("#img_BackgroundPhoto").closest(".row").hide();
        $("#divFontColor").closest(".row").hide();
        $("#IndexMenuFontColor").closest(".row").hide();
        $('#IndexMenuFontColor').val("");
        $('.coner-color').css("background-color", $('#IndexMenuFontColor').val());

        if (indexMenu.HasBackgroundPhoto) {
            $("#img_BackgroundPhoto").closest(".row").show();
            $("#divFontColor").closest(".row").show();

            if (indexMenu.FontColor) {
                $.uniform.update($("#divFontColor [name=FontColorType][value=1]").attr("checked", true));

                $("#IndexMenuFontColor").closest(".row").show();
                $('#IndexMenuFontColor').val(indexMenu.FontColor);
                $('.coner-color').css("background-color", $('#IndexMenuFontColor').val());
            }
            else {
                $.uniform.update($("#divFontColor [name=FontColorType][value=0]").attr("checked", true));
            }
        }

        var backgroundPhotoSrc = indexMenu.BackgroundPhoto ? App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(indexMenu.BackgroundPhoto).replace("_50x50_1", "") : App.FullDefaultSrc;
        $("#img_BackgroundPhoto").attr("src", backgroundPhotoSrc);
        $("#hi_BackgroundPhoto").val(indexMenu.BackgroundPhoto);

        //设置背景图说明
        setIndexMenuBgTips();

        //列表项
        reflashFuncItems(4);

        _IsChangeCurData = true;
    }

    //编辑固底菜单
    function editFuncContent_BottomMenu() {
        _IsChangeCurData = false;
        var pageItem = getCurBottomMenu();

        //通用属性
        editItemCommon(pageItem);
        //列表项
        reflashFuncItems(11);

        _IsChangeCurData = true;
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

        curBlockIndex = -1;
    }

    //隐藏功能内容
    function hideFuncContent() {
        //全部隐藏
        $("#divFunctionStyle").hide();
        $(".funcTitle").hide();
        $("#Name").closest(".row").hide();
        $("#img_Photo").closest(".row").hide();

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
    function showFuncItemConfirm(type,item,editNum) {
        var focusPhotoStyle = $("#divFocusPhotoStyle [name=FocusPhotoStyle]:checked").val();
        if (type == 5) {//侧边栏
            var sideBarButtonStyle = $("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val();
            var tips = "请上传宽、高不超过 54PX，大小在 800KB 以内的图片。建议尺寸 48PX*48PX。<br>仅支持png/jpg/jpeg/gif格式。";

            $("#divConfirm_FuncItem .modal-title").text("添加选项");
            $("#labelFuncItemName").html("<span class='required'>*</span>选项标题：");
            $("#labelFuncItemPhoto").html("<span class='required'>*</span>图标：");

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
        else if (type == 3) {//滚屏
            $("#divConfirm_FuncItem .modal-title").text("添加滚屏：");
            $("#FuncItemName").closest("div").show();
            $("#divItemTitlePhoto").hide();

            $("#labelFuncItemName").html("<span class='required'>*</span>滚屏标题：");
            $("#labelFuncItemPhoto").html("<span class='required'>*</span>图片：");

            var tips = "请上传 750PX*{0}PX，大小在 1M 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。";
            var height = getFocusPhotoHeight();
            tips = tips.replace("{0}", height);
            var fp = getCurFocusPhotos();
            if (fp.FocusPhotoStyle == 3) {
                tips = "1." + tips + "<br>2.由于不同手机屏幕尺寸不同，全屏图片两端可能会被裁切10-140PX左右的像素，请不要在图片两端放重要内容。"
                + "<br><br><a href='/assets/img/picks/focusphoto-fullscreen-eg.png' download='示例.png'>示例下载</a>";
            }
            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }
        else if (type == 4) {//首页菜单
            $("#divConfirm_FuncItem .modal-title").text("添加功能按钮：");
            $("#FuncItemName").closest("div").show();
            $("#divItemTitlePhoto").hide();

            $("#labelFuncItemName").html("<span class='required'>*</span>按钮名称：");
            $("#labelFuncItemPhoto").html("<span class='required'>*</span>图片：");

            var tips = "请上传 90PX*90PX，大小在 500KB 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。";
            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }
        else if (type == 11) {//固底菜单
            //$("#formFuncItem .sysfunction .radio-inline:eq(0)").show();
            $("#divConfirm_FuncItem .modal-title").text("添加功能按钮：");
            $("#FuncItemName").closest("div").show();
            $("#divItemTitlePhoto").hide();

            $("#labelFuncItemName").html("按钮名称：");
            $("#labelFuncItemPhoto").html("图片：");

            var tips = "请上传宽、高比例为 1:1 ，建议尺寸40PX*40PX，大小在 4MB 以内的图片。<br>仅支持png/jpg/jpeg/gif格式。";
            $("#divConfirm_FuncItem .spanPhotoTips").html(tips);
        }

        //清空
        $("#itemNum").val("");
        $("#FuncItemName").val("");
        MpTools.setPhotoVal("ItemPhoto", "");
        MpTools.setPhotoVal("ItemTitlePhoto", "");
        $("#hi_PhotoWidth").val(0);
        $("#hi_PhotoHeight").val(0);

        if (!item) {//添加
            $("#divConfirm_FuncItem .sysfunction").emptyCommonSysfunction();

            $("#divConfirm_FuncItem").modal("show");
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

            $("#divConfirm_FuncItem .sysfunction").setCommonSysfunction(0, item.SysfunctionRes, item.SysfunctionResID);

            $("#divConfirm_FuncItem").modal("show");
        }


    }

    //添加列表项
    function addFuncItem(type) {
        if (type == 11 && getCurBottomMenu().ItemList.length>=5) {
            App.showTips("最多可添加5项！");
            return;
        }
        //设备及检测
        showFuncItemConfirm(type);
    }
    function editFuncItem(num) {
        var itemList = getCurItemList();
        var index = num - 1;
        var item = itemList[index];

        showFuncItemConfirm(curStep, item, num);
    }
    //确认增加或修改列表项
    function confirmFuncItem() {
        var $obj = null;
        var navi = getCurNavigator();
        var focusPhoto = getCurFocusPhotos();
        var indexMenu = getCurIndexMenu();
        var bottomMenu = getCurBottomMenu();
        var sysfuncRes = $("#divConfirm_FuncItem .sysfunction").getSysfunctionResult();
        var isNameTitle = true;//true文字标题,false图片标题

        if (curStep == 5) {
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
        else if (curStep == 3) {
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
        else if (curStep == 4) {
            $obj = $("#divFuncItems_IndexMenu");

            if ($("#FuncItemName").val().length == 0) {
                App.showTips("标题不能为空");
                return;
            }
            if ($("#hi_ItemPhoto").val().length == 0) {
                App.showTips("请上传图片");
                return;
            }

            if (sysfuncRes.success == false && sysfuncRes.CmsType > 0) {
                App.showTips(sysfuncRes.err);
                return;
            }
        }
        else if (curStep == 11) {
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
            if (curStep == 5) {
                navi.tmpSideBarButtonList.push(item);
            }
            else if (curStep == 3) {
                focusPhoto.PhotoInfoList.push(item);
            }
            else if (curStep == 4) {
                rowCount1 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
                indexMenu.MenuItemList.push(item);
                rowCount2 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
            }
            else if (curStep == 11) {
                bottomMenu.ItemList.push(item);
            }
        }
        else {//编辑
            var index = $("#itemNum").val() - 1;
            if (curStep == 5) {
                item = navi.tmpSideBarButtonList[index];
            }
            else if (curStep == 3) {
                item = focusPhoto.PhotoInfoList[index];
            }
            else if (curStep == 4) {
                item = indexMenu.MenuItemList[index];
            }
            else if (curStep == 11) {
                item = bottomMenu.ItemList[index];
            }
        }

        item.Name = $("#FuncItemName").val().trim();
        var _PhotoForName = null;
        if (!isNameTitle) {//图片标题
            item.PhotoForName = $("#hi_ItemTitlePhoto").val();
            _PhotoForName = $("#img_ItemTitlePhoto").attr("src");
        }
        item.Photo = $("#hi_ItemPhoto").val();
        var _Photo = !item.Photo ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.Photo).replace("_50x50_1", ""));
        item.PhotoWidth = $("#hi_PhotoWidth").val();
        item.PhotoHeight = $("#hi_PhotoHeight").val();
        
        item.SysfunctionRes = sysfuncRes;
        item.ResDesc = sysfuncRes.ResDesc;

        //列表展现
        if ($("#itemNum").val() == "") {//添加
            reflashFuncItems(curStep);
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

        if (curStep == 5) {//此处为侧边栏
            reflashLeft(100);

            $(".dd-LeftMenu .log_pic img").attr("src", $("#img_SideBarTopPhoto").attr("src"));
        }
        else if (curStep == 3 || curStep == 4 || curStep == 11) {
            reflashLeft(curStep);
        }

        $("#divConfirm_FuncItem").modal("hide");
        if (curStep == 4 && rowCount2 != rowCount1) {
            //设置背景图提示语
            setIndexMenuBgTips();
            if (indexMenu.HasBackgroundPhoto) {
                $("#divConfirm_ReupoadPhoto").modal("show");
            }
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
        var indexMenu,rowCount1, rowCount2;
        if (curStep == 4) {
            indexMenu = getCurIndexMenu();
            rowCount1 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
            itemList.splice(index, 1);
            rowCount2 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
        }
        else {
            itemList.splice(index, 1);
        }


        //刷新列表
        reflashFuncItems(curStep);
        if (curStep == 5) {
            reflashLeft(100);
        }
        else {
            reflashLeft(curStep);
        }

        if (curStep == 4 && rowCount2 != rowCount1 && rowCount2 > 0) {
            //设置背景图提示语
            setIndexMenuBgTips();
            if (indexMenu.HasBackgroundPhoto) {
                $("#divConfirm_ReupoadPhoto").modal("show");
            }
        }
    }

    function moveUpFuncItem(num) {
        var itemList, index;
        index = num - 1;
        itemList = getCurItemList();

        var isOK = MpTools.moveUpItem(itemList, index);
        if (!isOK) {//第一行无法再上移
            return;
        }

        //刷新列表
        reflashFuncItems(curStep);
        if (curStep == 5) {
            reflashLeft(100);
        }
        else {
            reflashLeft(curStep);
        }
    }

    function moveDownFuncItem(num) {
        var itemList, index;
        index = num - 1;
        itemList = getCurItemList();

        var isOK = MpTools.moveDownItem(itemList, index);
        if (!isOK) {//最后一行无法再下移
            return;
        }

        //刷新列表
        reflashFuncItems(curStep);
        if (curStep == 5) {
            reflashLeft(100);
        }
        else {
            reflashLeft(curStep);
        }
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems(type) {
        type = type || 3;
        var $obj;
        var itemList = getCurItemList();
        var isNameTitle = true;//true文字标题,false图片标题

        if (type == 5) {
            $obj = $("#divFuncItems_SideBar");
            isNameTitle = ($("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val() == 1);//true文字标题,false图片标题
        }
        else if(type==3){
            $obj = $("#divFuncItems_FocusPhoto");
        }
        else if (type == 4) {
            $obj = $("#divFuncItems_IndexMenu");
        }
        else if (type == 11) {
            $obj = $("#divFuncItems_BottomMenu");
        }

        //展现列表项
        $obj.find("table tbody").empty();
        var num = 1;

        var template = $("#funcItemTRTemplate").html();
        $(itemList).each(function (index, item) {
            if (item.ResDesc == undefined) {
                item.ResDesc = "";
            }

            var html = new EJS({ text: template }).render({ data: item, isNameTitle: isNameTitle, type: type, num: num++ });
            $obj.find("table tbody").append(html);
        });

        $obj.find("tr:eq(1) td:eq(4) a:eq(0)").attr("disabled", true);//第一行不允许上移
        $obj.find("tr:last td:eq(4) a:eq(1)").attr("disabled", true);//最后一行不允许下移
    }

    //begin 验证
    function validPageSettingName(checkSameName) {
        var validOK = $("#PageSettingName").val() ? true : false;
        showPageSettingNameValid(validOK);
        return validOK;
    }

    function showPageSettingNameValid(validOK, checkSameName) {
        var err = checkSameName ? "配置名称已存在，请修改名称" : "请输入配置名称";
        if (validOK) {
            $("#PageSettingName").closest('.form-group').removeClass('has-error');
            $("#PageSettingName").closest('.form-group').find(".help-block").hide();
        }
        else {
            $("#PageSettingName").closest('.form-group').addClass('has-error');
            $("#PageSettingName").closest('.form-group').find(".help-block").text(err);
            $("#PageSettingName").closest('.form-group').find(".help-block").show();
        }
    }

    //验证所有
    function validAll() {
        if (model.IndexPage.PageTemplateStyle == 9) {//第三方首页
            return valid_Template() && valid_ThirdIndexUrl();
        }
        else {
            return valid_Template() && valid_PateItemCount() && valid_Navigator() && valid_SideBar() && valid_FocusPhoto() && valid_IndexMenu() && RowEdit.valid_Row(model.PageItemList);
        }
    }
    function valid_PateItemCount() {
        if (model.PageItemList.length == 0) {
            App.showTips("页面组件不能为空，请添加组件");
            return false;
        }
        return true;
    }

    function valid_ThirdIndexUrl() {
        if (!Tools.isURL(model.IndexPage.ThirdIndexUrl)) {
            App.showTips("无效的首页链接，请重新输入");
            return false;
        }
        return true;
    }

    //验证-模板
    function valid_Template() {
        //配置名称
        if (!model.IndexPage.PageSettingName) {
            App.showTips("请输入配置名称");
            return false;
        }
        //选择模板
        if (!model.IndexPage.PageTemplateStyle) {
            App.showTips("请选择模板");
            return false;
        }

        return true;
    }

    //验证-导航条
    function valid_Navigator() {
        var navi = getCurNavigator();
        if (navi == null) {
            return true;
        }

        var tips = "";

        //左侧功能
        if (!navi.NaviLeftStyle && navi.NaviLeftStyle!=0) {
            tips = "请选择导航条左侧功能";
        }
        if (!tips && navi.NaviLeftStyle == 1) {//图文
            //对齐
            if (!navi.NaviLeftAlign) {
                tips = "请选择导航条左侧功能居左或居中";
            }
        }

        //右侧功能
        if (!tips && !navi.NaviRightStyle && navi.NaviRightStyle != 0) {
            tips = "请选择导航条右侧功能";
        }
        if (!tips && navi.NaviRightStyle == 2) {//自定义按钮
            //对齐
            if (!navi.NaviRightCustomerButton) {
                tips = "请选择导航条右侧功能的功能按钮";
            }
        }
        else if (!tips && navi.NaviRightStyle == 1) {//图片自定义按钮
            //图片自定义按钮
            if (!navi.NaviRightPhoto) {
                tips = "请上传导航条右侧功能自定义按钮的图片";
            }

            var sysfuncRes = navi.SysfunctionRes;
            if (sysfuncRes && sysfuncRes.success == false && sysfuncRes.CmsType > 0) {
                tips = "导航自定义按钮：" + sysfuncRes.err;
            }
            if (_PlatForm == 2 && sysfuncRes && sysfuncRes.success && sysfuncRes.CmsType == 2 && MpTools.isQQUrl(sysfuncRes.Url)) {
                var exMsg = "不支持qq.com域名！";
                tips = "导航自定义按钮：无效的Url，" + exMsg + "请检查";
            }
        }

        if (tips) {
            App.showTips(tips);
            editFunction(null, navi._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }
    //验证-侧边栏
    function valid_SideBar() {
        var navi = getCurNavigator();
        if (navi == null) {
            return true;
        }

        if (navi.HasSideBar) {
            //选择样式
            if (!navi.SideBar) {
                App.showTips("请选择侧边栏样式");
                return false;
            }
            //选择选项
            if (!navi.SideBarButtonStyle) {
                App.showTips("请选择侧边栏选项设置");
                return false;
            }
        }
        return true;
    }
    //验证-滚屏
    function valid_FocusPhoto() {
        var tips = "";
        var pageItem;
        var length = model.PageItemList.length;
        for (i = 0; i < length; i++) {
            if (model.PageItemList[i].PageAsse != PageAsseEnum.Fp) {
                continue;
            }
            pageItem = model.PageItemList[i];
            if(!pageItem){
                continue;
            }

            //样式
            if (!pageItem.FocusPhotoStyle) {
                tips = "请选择滚屏广告样式";
                break;
            }
            if (pageItem.FocusPhotoStyle == 4 && !pageItem.DisplayHeight) {
                //高度
                tips = "请填写自定义滚屏高度";
                break;
            }
            //列表项
            if (!pageItem.PhotoInfoList || pageItem.PhotoInfoList.length == 0) {
                tips = "请添加滚屏图片";
                break;
            }
        }

        if (tips) {
            App.showTips(tips);
            editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }
    //验证-首页菜单
    function valid_IndexMenu() {
        var tips = "";
        var pageItem;
        var length = model.PageItemList.length;
        for (i = 0; i < length; i++) {
            if (model.PageItemList[i].PageAsse != PageAsseEnum.Menu) {
                continue;
            }
            pageItem = model.PageItemList[i];
            if(!pageItem){
                continue;
            }

            //样式
            if (!pageItem.IndexMenuStyle) {
                tips = "请选择功能模块样式";
                break;
            }

            //列表项
            if (!pageItem.MenuItemList || pageItem.MenuItemList.length == 0) {
                tips = "功能模块的按钮不能为空，请添加按钮";
                break;
            }

            var isItemOK = true;
            $(pageItem.MenuItemList).each(function (index, item) {
                if (item.SysfunctionRes && !item.SysfunctionRes.success && item.SysfunctionRes.CmsType>0) {
                    tips = "功能模块第" + (index + 1) + "个按钮打开内容不能为空，请编辑打开内容";
                    isItemOK = false;
                    return false;
                }
            });
            if (!isItemOK) {
                break;
            }

            if (pageItem.HasBackgroundPhoto && !pageItem.BackgroundPhoto) {
                tips = "请上传按钮背景图片";
                break;
            }
        }

        if (tips) {
            App.showTips(tips);
            editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }

    //end 验证

    //编辑配置
    function edit(step, pIndex, blockIndex, goNext) {
        RowEdit.setEditState(true);

        if (step) {
            curStep = step;
        }
        else {
            curStep = 1;
        }
        if (pIndex) {
            curPageItemIndex = pIndex;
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
        _canDoDefault = false;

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
            else {//默认选样式1
                $("#divTemplateStyle [name=TemplateStyle][value=1]").trigger("click");
                $.uniform.update($("#divTemplateStyle [name=TemplateStyle][value=1]").attr("checked", true));
            }
        }


        if (curPageItemIndex >= 0) {
            var pageItem = model.PageItemList[curPageItemIndex];
            var aLink = curPageItemIndex != 999 ? $('#pageItemList li.dd-function:eq(' + curPageItemIndex + ') .dd-pop a:first') : $('#pageItemList li.dd-bottommenu .dd-pop a:first');
            aLink.trigger("click");

            if (blockIndex>=0) {
                $(".dd-row.cur .tmpl-block:eq(" + blockIndex + ")").click();
            }
        }
        else if (step == 90 || goNext) {
            next();
        }
    }

    //上一步
    function last() {
        curStep = 1;
        showAreaByStep(curStep);
    }

    //下一步
    function next() {
        var templateStyle = $("#divTemplateStyle [name=TemplateStyle]:checked").val();
        if (validPageSettingName()) {

            existsName(function () {
                if (templateStyle) {
                    if (templateStyle == 9) {//第三方首页
                        curStep = 90;
                        showAreaByStep(curStep);
                        $("#ThirdIndexUrl").val(model.IndexPage.ThirdIndexUrl);
                    }
                    else {
                        curStep = 5;
                        editFunction(null, 0);
                    }
                }
                else if (!templateStyle) {
                    App.showTips("请选择模板");
                }
            });
        }
    }

    function existsName(onNoExists) {
        $.ajax({
            type: "POST",
            data: "mallID=" + _MallID + "&ID=" + model.IndexPage.ID + "&name=" + model.IndexPage.PageSettingName + "&platForm=" + _PlatForm,
            url: "/Picks/ExistsIndexPageName",
            success: function (res) {
                if (res && res.success) {
                    showPageSettingNameValid(!res.data, true);

                    if (res.data == false) {
                        onNoExists();
                    }
                }
                else {
                    App.showTips('检查重名失败，请稍后重试！');
                }
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    function showEditCommon(type) {
        $("#divItemCommon").hide();
        if (type != 11) {
            return;
        }

        $("#divItemCommon").show();
        var row1 = $("#MarginTop").closest(".row");
        var row2 = $("#BgColor").closest(".row");
        var row3 = $("#FontColor").closest(".row");
        row1.hide();
        row2.hide();
        row3.hide();

        if (type == 11) {//固底菜单
            row2.show();
            row3.show();
        }

    }

    function showTools() {
        $("#btnAddNavi").attr("disabled", checkHasNavi() ? true : false);
        $("#btnAddFunction").attr("disabled", checkHasFocusPhotos());
        $("#btnAddBottomMenu").attr("disabled", model.IndexPage.BottomMenu ? true : false);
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

    function showEditArea(step) {
        if (step == 1) {//选择模板
            $("#divTemplate").show();
        }
        else if (step == 5) {//导航
            $("#divNavigator").show();
        }
        else if (step == 3) {//滚屏
            $("#divFocusPhoto").show();
        }
        else if (step == 4) {//首页菜单
            $("#divIndexMenu").show();
        }
        else if (step == 9) {//行组件
            $("#divRow").show();
        }
        else if (step == 11) {//固底菜单
            //编辑区域
            $("#divBottomMenu").show();
        }
        else if (step == 90) {
            $("#divThird").show();
            if ($(".pull-left").css("display") == 'none') {
                $(".editright").css({ paddingLeft: '5px', position: 'static' });
            }
        }
        else if (step == 100) {//侧边栏，编辑侧边栏时进入100，侧边栏点上一步进入5
            isEditingSideBar = true;
            $("#btnSideBarCancel").show();
            $("#btnSideBarConfirm").show();

            //编辑区域
            $("#divSideBar").show();
            editFuncContent_SideBar();

            var navi = getCurNavigator();
            $("#hi_SideBarTopPhoto").val(navi.SideBarTopPhoto);
        }
    }

    //控制展现的区域
    function showAreaByStep(step) {
        $("#btnSideBarCancel").hide();
        $("#btnSideBarConfirm").hide();

        $("#divTemplate").hide();
        $("#divSideBar").hide();
        $("#divFocusPhoto").hide();
        $("#divIndexMenu").hide();
        $("#divRow").hide();
        $("#divBottomMenu").hide();

        $(".pull-left").hide();
        $(".left-one").show();
        $(".right-one").show();
        $(".editright").css({ paddingLeft: '', position: '' });
        $("#divThird").hide();
        $("#divNavigator").hide();
        $("#pageItemList .dd-card").hide();
        $("#pageItemList .dd-indexTop").hide();
        $(".dd-indexSwp").hide();
        $(".dd-LeftMenu").hide();//第一种侧边栏
        $(".dd-LeftMenu1").hide();//第二种侧边栏
        cancelEditTmpl();
        
        //预览区
        if ($.inArray(step, [1, 90, 100]) < 0) {
            $(".pull-left").show();
            $("#pageItemList .dd-card").show();
            $("#pageItemList .dd-indexTop").show();
            $(".dd-indexSwp").show();
        }

        if (step == 90) {
            $(".pull-left").show();
            $(".left-one").hide();
            $(".right-one").hide();
            if ($(".pull-left").css("display") == 'none') {
                $(".editright").css({ paddingLeft: '5px', position: 'static' });
            }
        }
        else if (step == 100) {//侧边栏，编辑侧边栏时进入100，侧边栏点上一步进入5
            $(".pull-left").show();

            var navi = getCurNavigator();
            if (navi.SideBar == 2) {
                $(".dd-LeftMenu1").show();//显示第二种侧边栏
            }
            else {
                $(".dd-LeftMenu").show();//显示第一种侧边栏
            }
        }
        if (step == 5) {//导航
            initAnimation();
        }

        if (step!=1 && step != 90) {
            reflashLeft(step);
        }
        setLeftBottomHeight();
        showTools();

        showFormAction(step);

        showEditCommon(step);
        showEditArea(step);
    }

    //左侧图片预览
    function leftPreView(isPublished) {
        $(".right-one").show();
        $("#pageItemList .dd-item.dd-indexTop").remove();
        $("#pageItemList .dd-item.dd-indexSwp").remove();
        $("#pageItemList .dd-item.dd-LeftMenu").remove();
        $("#pageItemList .dd-item.dd-LeftMenu1").remove();
        $("#pageItemList .dd-item.dd-indexMenu").remove();
        $("#pageItemList .dd-item.dd-row").remove();
        $("#pageItemList .dd-bottommenu-ex").remove();
        $("#pageItemList .dd-item.dd-bottommenu").remove();
        $("#pageItemList .dd-item.dd-thirdIndex").hide();

        if (isPublished && activeModel.IndexPage && activeModel.IndexPage.PageTemplateStyle == 9) {
            $("#pageItemList .dd-item.dd-card").hide();
            $("#pageItemList .dd-item.dd-thirdIndex").show();
            return;
        }

        var pageItemList = isPublished ? activeModel.PageItemList : model.PageItemList;

        var html;
        $(pageItemList).each(function (index, item) {
            switch (item.PageAsse) {
                case PageAsseEnum.Navi://导航条
                    var navi = item;

                    html = getEJS(ejsEnum.Navi, navi, isPublished);
                    $('#pageItemList').append(html);

                    reflashFloatSideBar(isPublished);

                    html = getEJS(ejsEnum.NaviFloatBar, navi, isPublished);
                    $('.posfix-top .dd-item.dd-leftMenu2').html(html);
                    if (navi.SideBar == 2 && navi.IsVertical) {//悬浮样式且开启竖向导航时
                        $('.posfix-top .dd-item.dd-leftMenu2').show();
                    }
                    else {
                        $('.posfix-top .dd-item.dd-leftMenu2').hide();
                    }

                    //侧边栏
                    if (!isPublished) {
                        html = getEJS(ejsEnum.SideBar, navi);
                        $('#pageItemList').append(html);
                    }
                    break;

                case PageAsseEnum.Fp://滚屏
                    var fp = item;
                    html = getEJS(ejsEnum.FocusPhoto, fp, isPublished);
                    $('#pageItemList').append(html);
                    break;

                case PageAsseEnum.Menu://首页菜单
                    var indeMenu = item;
                    html = getEJS(ejsEnum.IndexMenu, indeMenu, isPublished);
                    $('#pageItemList').append(html);
                    break;

                case PageAsseEnum.Row://行组件
                    var row = item;
                    html = getEJS(ejsEnum.Row, row, isPublished);
                    $('#pageItemList').append(html);
                    $('#pageItemList .dd-row .tempItem').show();
                    break;

                default:
                    break;
            }
        });

        var indexPage = isPublished ? activeModel.IndexPage : model.IndexPage;
        var bottomMenu = indexPage ? indexPage.BottomMenu : null;
        if (bottomMenu) {
            var emptyBottom = '<li style="height:100px;" class="dd-bottommenu-ex"></li>';
            html = getEJS(ejsEnum.BottomMenu, bottomMenu);
            html = emptyBottom + html;
            $('#pageItemList').append(html);
            //$cur.html($(html).html());
        }

        if (isPublished) {
            initAnimation();
        }
    }

    function initAnimation() {
        RowEdit.initAnimation();
    }

    //获取EJS内容
    function getEJS(ejsID, data, isPublished) {
        isPublished = isPublished || false;
        var html;
        if (ejsID == ejsEnum.Row) {
            html = RowEdit.getEJS(data, isPublished);
        }
        else {
            var template = $("#" + ejsID).html();
            html = new EJS({ text: template }).render({ data: data, isPublished: isPublished });
        }
        return html;
    }

    function getDotID(pageAsse) {
        var dotID;
        switch (pageAsse) {
            case 9://row
                dotID = "#dotRow";
                break;

            case 1://fphoto
                dotID = "#dotFPhoto";
                break;

            case 2://menu
                dotID = "#dotMenu";
                break;

            case 5://navi
                dotID = "#dotNavi";
                break;

            case 12://Article
                dotID = "#dotArticle";
                return true;
                break;

            case 13://Custom
                break;

            case 101://userinfo
                dotID = "#dotUserInfo";
                break;

            case 102://usercard
                dotID = "#dotUserCard";
                break;

            case 103://user funcmodel
                dotID = "#dotUserFModule";
                break;

            default:
                break;
        }
        return dotID;
    }

    function getColClass(count, colNum) {
        var classCol = "col-3";
        if (colNum == 0) {
            if (count > 8 || count == 5) {
                classCol = "col-5";
            }
            else if (count > 6 || count == 4) {
                classCol = "col-4";
            }
            else {
                classCol = "col-3";
            }
        }
        else {
            classCol = "col-" + colNum;
        }
        return classCol;
    }

    function prepareCData(pageItem) {
        if (pageItem.PageAsse == 101) {
            pageItem._UserInfoBgPhotoUrl = pageItem.UserInfoBgPhoto ? App.getNewImageByType(pageItem.UserInfoBgPhoto, 750, 0, 3, 80) : "";
            pageItem._DisplayBtnCount = (buttonList[0].Display ? 1 : 0) + (buttonList[1].Display ? 1 : 0) + (buttonList[2].Display ? 1 : 0);
        }
        else if (pageItem.PageAsse == 103) {
            if (!pageItem.FuncItemList) {
                return;
            }
            if (pageItem.FunctionStyle == 3) {
                var classCol = getColClass(pageItem.FuncItemList.length, pageItem.ButtonNumPerRow);
                pageItem._ClassCol = classCol;
            }
            pageItem._IconURL = App.getNewImageByType(pageItem.IconURL, 92, 92, 80);

            for (var i in pageItem.FuncItemList) {
                var item = pageItem.FuncItemList[i];
                item._IconURL = App.getNewImageByType(item.IconURL, 92, 92, 80);
            }
        }
    }

    function getHtmlCodes(pageItemList, bottomMenu, isPublish, isEncode) {
        if (isPublish != 1) {
            return "";
        }

        //设置组件中的url
        pageres.setPageItemListUrl(_MallID, pageItemList);

        //全屏模式：页面除了一个滚屏没有其他组件，且滚屏又选了全屏样式时为true
        var isFull = pageItemList.length == 1 && pageItemList[0] && pageItemList[0].PageAsse == 1 && pageItemList[0].FocusPhotoStyle == 3 ? true : false;

        var codes = [];
        $(pageItemList).each(function (index, item) {
            var htmlCode;
            var dotData = item;
            var dotID = getDotID(item.PageAsse);

            prepareCData(item);
            if (item.PageAsse == 1) {
                item._IsFull = isFull;//临时属性
            }

            if (item.PageAsse == 9) {
                htmlCode = RowEdit.getHtmlCode(item);
            }
            else if (dotID && dotData) {
                var template = doT.template($(dotID).html());
                htmlCode = template(dotData);
            }

            htmlCode = htmlCode || "";//空也要占位
            htmlCode = isEncode ? encodeURIComponent(htmlCode) : htmlCode;
            codes.push(htmlCode);
        });

        //bottomMenu
        if (bottomMenu) {
            var template = doT.template($("#dotBottomMenu").html());
            var htmlCode = template(bottomMenu);
            htmlCode = htmlCode || "";//空也要占位
            htmlCode = isEncode ? encodeURIComponent(htmlCode) : htmlCode;
            codes.push(htmlCode);
        }
        return encodeURIComponent(JSON.stringify(codes));
    }
  
    function setLeftBottomHeight() {
        var hg = $(".fixed_b_menu").innerHeight();
        hg = hg < 50 ? 50 : hg;
        $(".dd-bottommenu-ex").css("height", hg + 20);
        $(".dd-bottommenu").css("height", hg);
    }

    function reflashLeft(type, notCur) {
        var $cur = $('#pageItemList li.cur');//记录选中项，重新刷新后恢复选中效果
        var liHtml = null;

        if (type == 5) {//导航
            if (notCur==true) {//刷新不在当前编辑的导航
                $cur = $("#pageItemList .dd-indexTop");
            }

            var navi = getCurNavigator();
            if (!navi) {
                return;
            }

            liHtml = getEJS(ejsEnum.Navi, navi);
            $cur.html($(liHtml).html());
            if ($(liHtml).hasClass("posAb-top")) {
                $cur.addClass("posAb-top");
            }
            else {
                $cur.removeClass("posAb-top");
            }

            var focusPhoto = getCurFocusPhotos();
            if (focusPhoto && focusPhoto.FocusPhotoStyle == 3) {//全屏
                $("#pageItemList .dd-indexTop").hide();
            }
            else {
                $("#pageItemList .dd-indexTop").show();
            }

            var naviFloatBarHtml = getEJS(ejsEnum.NaviFloatBar, navi);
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
        else if (type == 3) {//滚屏
            var fp = getCurFocusPhotos();
            liHtml = getEJS(ejsEnum.FocusPhoto, fp);
            $cur.html($(liHtml).html());

            reflashFloatSideBar();
        }
        else if (type == 4) {//首页菜单
            var indexMenu = getCurIndexMenu();
            liHtml = getEJS(ejsEnum.IndexMenu, indexMenu);
            $cur.html($(liHtml).html());

            reflashFloatSideBar();
        }
        else if (type == 9) {//行组件
            var tmplAct = getCurRow();
            liHtml = getEJS(ejsEnum.Row, tmplAct);
            $cur.html($(liHtml).html());
            $('#pageItemList .dd-row .tempItem').show();

            reflashFloatSideBar();
            initAnimation();
        }
        else if (type == 11) {//固底菜单
            var bottomMenu = getCurBottomMenu();
            liHtml = getEJS(ejsEnum.BottomMenu, bottomMenu);
            $cur.html($(liHtml).html());

            reflashFloatSideBar();

            setLeftBottomHeight();
        }
        else if (type == 100) {//侧边栏
            var navi = getCurNavigator();
            //注意：ejs模板中有两种侧边栏
            liHtml = getEJS(ejsEnum.SideBar, navi);
            var sideBar = $("#divSideBar [name=SideBar]:checked").val();
            $(liHtml).each(function (index, item) {
                if (sideBar == 2) {
                    if ($(item).hasClass("dd-LeftMenu1")) {
                        liHtml = $(item).html();
                        return false;
                    }
                }
                else if ($(item).hasClass("dd-LeftMenu")) {
                    liHtml = $(item).html();
                    return false;
                }
            });
            if (sideBar == 2) {
                $(".dd-LeftMenu1").html(liHtml);
            }
            else {
                $(".dd-LeftMenu").html(liHtml);
            }

            $(".posfix-top").hide();
            return;//无选中效果
        }
        else {
            return;
        }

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
        var tmplAct = getCurRow();
        liHtml = getEJS(ejsEnum.Row, tmplAct);
        $cur.html($(liHtml).html());
        $('#pageItemList .dd-row .tempItem').show();

        reflashFloatSideBar();

        $cur.addClass("cur");
        $cur.find('.dd-cur').show();

        initAnimation();

        setCurRowTitleWidth();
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

    //获取要提交的系统功能资源列表，列表中的资源对应次序为：导航条/侧边栏按钮列表/滚屏列表/首页菜单。不存在则在数组中存为null。
    function getSysfunctionResList(pageItemList) {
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
                    fpResList = fpResList.concat(buttonResList);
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

    function getSysfunctionResList_BottomMenu(itemList) {
        var resList = [];

        $(itemList).each(function (index, item) {
            var resItem = getResItem(item);
            resList.push(resItem);
        });

        return resList;
    }

    function showResDlg() {
        if ($("#divConfirm_SysRes [name=mc-sysfunction-cmstype3][value=1]:checked").length ==0) {
            $("#divConfirm_SysRes [name=mc-sysfunction-cmstype3][value=1]").trigger("click");
            $("#divConfirm_SysRes .mc-sysfunction-root .row:first").hide();
        }
        $('#divConfirm_SysRes').modal('show');
    }


    function myReload(isPublish, id, step, blockIndex) {
        if (isPublish == 1) {//保存并发布
            window.location.href = '/Picks/' + _editAction + '?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
        }
        else {//保存
            var itemIndex = curPageItemIndex >= 0 ? "&itemIndex=" + curPageItemIndex : "";
            var blockParam = blockIndex >= 0 ? "&blockIndex=" + blockIndex : "";
            window.location.href = '/Picks/' + _editAction + '/' + id + '?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID') + "&step=" + (step || 1) + itemIndex + blockParam;
        }
    }

    //使用默认配置
    function doEditDefaut(isPublish) {
        if (!_canDoDefault) {
            return;
        }
        _canDoDefault = false;

        var sucessMsg = isPublish == 1 ? "发布成功！" : "保存成功！";
        $.ajax({
            type: "POST",
            data: "mallID=" + _MallID + "&isPublish=" + isPublish + "&platForm=" + _PlatForm,
            url: "/Picks/IndexPageDoEditDefault",
            success: function (res) {
                if (!res || !res.success) {
                    _canDoDefault = true;
                }
                if (res) {
                    App.showTips(res.success ? "保存成功！" : res.err, 2000, function () {
                        myReload(isPublish, res.data);
                    });
                }
            },
            error: function (res) {
                _canDoDefault = true;
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    //提交编辑，isPublish=1时发布
    function doEdit(isPublish, isValidate) {
        if (_isPosting == true) {
            return;
        }
        else {
            _isPosting = true;
        }

        //验证
        if (!validAll()) {
            _isPosting = false;
            return;
        }

        isValidate = isValidate || 0;
        var sucessMsg = isPublish == 1 ? "发布成功！" : "保存成功！";
        var remark = $("#Remark").val();

        //页面组件处理
        var pageItemList = model.PageItemList;
        //资源列表
        var resList = getSysfunctionResList(pageItemList);
        var rowResList = RowEdit.getSysResList(pageItemList);//通用行组件资源
        var bottomResList = model.IndexPage.BottomMenu ? getSysfunctionResList_BottomMenu(model.IndexPage.BottomMenu.ItemList) : [];
        //var rowHtmlCodeListData = RowEdit.getRowHtmlCodes(pageItemList, isPublish, true);//获取htmlcode
        var htmlCodeListData = getHtmlCodes(pageItemList, model.BottomMenu, isPublish, true);

        $.ajax({
            type: "POST",
            data: "mallID=" + _MallID + "&indexPageData=" + encodeURIComponent(JSON.stringify(model.IndexPage))
                + "&strPageItemList=" + encodeURIComponent(JSON.stringify(pageItemList))
                + "&resListData=" + encodeURIComponent(JSON.stringify(resList))
                + "&rowResListData=" + encodeURIComponent(JSON.stringify(rowResList))
                //+ "&rowHtmlCodeListData=" + rowHtmlCodeListData
                + "&htmlCodeListData=" + htmlCodeListData
                + "&bottomResListData=" + encodeURIComponent(JSON.stringify(bottomResList))
                + "&isPublish=" + isPublish + "&remark=" + remark + "&isValidate=" + isValidate
            ,
            url: "/Picks/IndexPageDoEdit",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success) {
                        if (isValidate == 1) {
                            $('#divConfirm').modal('show');
                            $("#WordCount").text($("#Remark").val().length + "/200");
                        }
                        else {
                            App.showTips(res.success ? sucessMsg : res.err, 2000, function () {
                                if (res.success) {
                                    var blockIndex = $(".tmpl-block.current").length > 0 ? $(".tmpl-block.current").data("index") : -1;
                                    myReload(isPublish, res.data, curStep, blockIndex);
                                }
                            });
                        }
                    }
                    else {
                        App.showTips(res.err, 5000);
                    }
                }

                _isPosting = false;
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');

                _isPosting = false;
            }
        });
    }

    //发布前确认
    function confirmPub(id, needSave) {
        _needSave = needSave;

        _pubID = id;
        $("#pubID").val(id);
        $("#Remark").val("");

        if (_needSave) {//需要保存草稿的发布
            doEdit(1, 1);
        }
        else {//不保存，直接发布已有配置
            $('#divConfirm').modal('show');
            $("#WordCount").text($("#Remark").val().length + "/200");
        }
    }

    //取消
    function cancel() {
        $('#divConfirm_Cancel').modal('show');
    }
    //取消弹出框的确认
    function confirmCancel() {
        window.location.href = '/Picks/' + _editAction + '?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
    }
    
    //用于直接发布时生成htmlcode
    function getDraftModel(ID) {
        var modelString;
        $.ajax({
            type: "POST",
            async: false,
            data: "mallID=" + _MallID + "&ID=" + ID + "&platForm=" + _PlatForm,
            url: "/Picks/GetIndexPageDraftModel",
            success: function (res) {
                modelString = res.data;
            },
            err: function (res) { },
        });

        var aModel = modelString ? JSON.parse(modelString) : null;
        return aModel;
    }

    //用于数据迁移时刷模板图文htmlcode
    function getDraftModelList_Transfer(mallID) {
        mallID = mallID || 0;
        var listString;
        $.ajax({
            type: "POST",
            async: false,
            data: "mallID=" + mallID,
            url: "/Picks/GetIndexPageList_Transfer",
            success: function (res) {
                listString = res.data;
            },
            err: function (res) { },
        });

        var modelList = listString ? JSON.parse(listString) : null;
        return modelList;
    }

    //发布
    function doPublish(transferID,transferModel) {
        if (_needSave == true) {//需要保存草稿的发布
            doEdit(1);
            return;
        }
        else {//直接发布已有配置
            if (_isPosting == true) {
                return;
            }
            else {
                _isPosting = true;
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
            var rowHtmlCodeListData = RowEdit.getRowHtmlCodes(pageItemList, 1, true);
            var isTransferParam = transferID ? "&isTransfer=true" : "";
            var async = transferID ? false : true;

            $.ajax({
                type: "POST",
                async: async,
                data: "mallID=" + mallID + "&id=" + id + "&remark=" + remark + "&rowHtmlCodeListData=" + rowHtmlCodeListData + isTransferParam,
                url: "/Picks/IndexPageDoPublish",
                success: function (res) {
                    if (transferID) {
                        console.log(mallID + '--'+ transferID + '：success，' + (res ? res.err : ""));

                        _isPosting = false;
                        return;
                    }
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips(res.success ? sucessMsg : res.err, 2000, function () {
                                if (res.success) {
                                    myReload(1);
                                }
                            });
                        }
                        else {
                            App.showTips(res.err, 5000);
                        }
                    }

                    _isPosting = false;
                },
                error: function (res) {
                    if (transferID) {
                        console.log(transferID + '：操作失败，请稍后重试！');

                        _isPosting = false;
                        return;
                    }
                    App.showTips('操作失败，请稍后重试！');

                    _isPosting = false;
                }
            });
        }
    }

    function transferHtml(mallID) {
        console.log("begin transfer")
        if (!canTransfer) {
            console.log("over.")
            return;
        }

        var draftModelList = getDraftModelList_Transfer(mallID);
        console.log(draftModelList)
        if (!draftModelList || draftModelList.length == 0) {
            console.log("no one.")
            return;
        }

        var lasNeedSave = _needSave;
        _needSave = false;
        for (var i = 0; i < draftModelList.length; i++) {
            var model = draftModelList[i];
            doPublish(model.IndexPage.ID, model);
        }
        _needSave = lasNeedSave;
        console.log("finish.")
    }

    //删除
    function deleteSetting(id) {
        $('#divConfirm_Delete').modal('show');
        $("#btnConfirm_Delete").click(function () {
            doDelete(id);
        });
    }

    //删除
    function doDelete(id) {
        $.ajax({
            type: "POST",
            data: "id=" +id,
            url: "/Picks/IndexPageDoDelete",
            success: function (res) {
                App.showTips(res.success ? "删除成功！" : res.err);
                window.location.reload();
            },
            error: function (res) {
                App.showTips('删除失败，请重试!');
            }
        });

        $("#btnConfirm_Delete").unbind("click");
    }


    //获取分页列表
    function getList(pageIndex) {

        var pageContent = $('#divList .tableinner');
        App.blockUI(pageContent, false);

        var postData = {
            MallId: _MallID,
            platForm: _PlatForm,
            sf: sortField,
            sd: sortDirection,
            jsFunc: "Edit.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Picks/IndexPageListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList .tableinner').html(res);
                } else {
                    $('#divList .tableinner').html("暂无数据");
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }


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