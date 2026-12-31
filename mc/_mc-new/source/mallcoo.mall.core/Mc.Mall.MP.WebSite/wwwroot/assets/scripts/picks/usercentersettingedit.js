var Edit = function () {
    var form = $('#formInfo');
    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();
    //实体
    var model = {};
    //当前生效配置
    var activeModel = {};
    //模板数据
    var templateModel = [];
    var _isPosting = false;//是否正在提交，防js重复提交

    var isEdit = false;//是否编辑中
    //指示响应事件是否变更值，true变更，false不变更。用于左侧预览区域点击编辑时不回调修改数据
    var _IsChangeCurData = true;
    var isUpdateSysRes = true;//是否刷新当前项的系统功能数据
    var isEditingTopFunction = false;

    /*排序相关*/
    var sortField = "";
    var sortDirection = "";

    var curPageItemIndex = -1;//当前正在编辑的首页组件

    return {
        init: function () {
            RowEdit.init();

            handleEdit();
            handleGlobalConfig();
            handleItemCommon();
            getList();
        },
        edit: edit,
        last: last,
        next: next,
        returnToList:returnToList,
        doEditDefaut: doEditDefaut,
        doEdit: doEdit,
        publish: publish,
        cancel: cancel,
        confirmPub: confirmPub,

        confirmGConfig:confirmGConfig,

        getCurPageItem: getCurPageItem,
        getCurFunction: getCurFunction,
        getCurRow: getCurRow,
        getCurBlock:getCurBlock,
        addFunction: addFunction,
        editFunction: editFunction,
        delFunction: delFunction,

        chgFunctionStyle: chgFunctionStyle,
        getColClass: getColClass,
        reflashLeftBlock:reflashLeftBlock,

        addFuncItem: addFuncItem,
        editFuncItem: editFuncItem,
        confirmFuncItem: confirmFuncItem,
        cancelFuncItem: cancelFuncItem,
        confirmDelFunction:confirmDelFunction,
        delFuncItem: delFuncItem,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,

        getList: getList,
        deleteSetting: deleteSetting,
        getModel:getModel,
    };

    function getModel() {
        return model;
    }
    function getGlobalSetting() {
        return model.UcSetting.GlobalSetting;
    }
    function getCurPageItem() {
        return model.PageItemList[curPageItemIndex];
    }
    function getCurUserInfo() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageItemType == 1 ? pageItem : null;
    }
    function getCurUserCard() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageItemType == 2 ? pageItem : null;
    }
    function getCurFunction() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageItemType == 3 ? pageItem : null;
    }
    function getCurRow() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageItemType == 9 ? pageItem : null;
    }
    function getCurBlock() {
        var pageItem = getCurRow();
        return pageItem && pageItem.Blocks ? pageItem.Blocks[0] : null;
    }
    function getCurArticle() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageItemType == 12 ? pageItem : null;
    }
    function getCurCustom() {
        var pageItem = model.PageItemList[curPageItemIndex];
        return pageItem && pageItem.PageItemType == 13 ? pageItem : null;
    }

    //编辑通用行组件中的一图文
    function editFuncContent_Block(obj) {
        _IsChangeCurData = false;
        var pageItem = getCurRow();
        RowEdit.showEditArea(pageItem);

        _IsChangeCurData = true;
    }

    //处理标题模板“更多”编辑区域太窄问题
    function setCurRowTitleWidth() {
        //处理标题模板“更多”编辑区域太窄问题
        var tMore = $("#pageItemList .dd-row.cur .banner-title .tmpl-block:eq(1)");
        if (tMore && tMore.width() < 60) {
            tMore.width(60);
        }
    }

    function reflashLeftBlock() {
        reflashLeft(9);
    }

    //是否存在指定类型页面组件
    function checkHasPageItem(type) {
        var flag = false;
        $(model.PageItemList).each(function (index, item) {
            if (item.PageItemType == type) {
                flag = true;
                return;
            }
        });
        return flag;
    }

    //初始化数据处理
    function initModelData() {
        //当前生效数据
        activeModel = JSON.parse($("#ActiveModel").val());
        if (activeModel.PageItemList) {
            $(activeModel.PageItemList).each(function (index, item) {
                item._pageItemIndex = index;
                if (!item.PageItemType && item.PageAsse == 9) {
                    item.PageItemType = 9;
                }
            });
        }

        //模块数据
        var templateModelString = $("#TemplateModel").val();
        if (templateModelString) {
            templateModel = JSON.parse(templateModelString);
        }

        //草稿数据
        if (_ID > 0) {
            model = JSON.parse($("#DraftModel").val());

            $(model.PageItemList).each(function (index, item) {
                item._pageItemIndex = index;
                if (!item.PageItemType && item.PageAsse == 9) {
                    item.PageItemType = 9;
                }
            });
        }
        else {
            model = {
                UcSetting: {
                    MallID: _MallID,
                    ID:0,
                },
                PageItemList: []
            };

            getDefaultPageItems(0);
        }


        //清空hidden
        $("#ActiveModel").val("");
        $("#DraftModel").val("");
        $("#TemplateModel").val("");
    }

    function getDefaultPageItems(templateIndex) {
        var tempUc = templateModel[templateIndex].UcSetting;
        model.UcSetting.TemplateStyle = tempUc.TemplateStyle;
        model.UcSetting.GlobalSetting = tempUc.GlobalSetting;

        var pIndex = 0;
        var funcModuleIndex = 0;
        var funcModuleCount = tempUc.FunctionList ? tempUc.FunctionList.length : 0;
        model.PageItemList = [];
        //新资源数据
        var newResList = $.extend(true, [], templateModel[templateIndex].DefResList);
        var resIndex = 0;
        $(tempUc.PageItemList).each(function (index, item) {
            var newPageItem;// = $.extend(true, {}, item);

            switch (item.PageItemType) {
                case 1://会员信息
                    newPageItem = $.extend(true, {}, tempUc.UserInfo);
                    newPageItem._pageItemIndex = pIndex;
                    model.PageItemList.push(newPageItem);
                    pIndex++;
                    break;

                case 2://会员卡
                    newPageItem = $.extend(true, {}, tempUc.UserCard);
                    newPageItem._pageItemIndex = pIndex;
                    model.PageItemList.push(newPageItem);
                    pIndex++;
                    break;

                case 3://功能模块
                    if (funcModuleIndex < funcModuleCount) {
                        newPageItem = $.extend(true, {}, tempUc.FunctionList[funcModuleIndex]);
                        newPageItem._pageItemIndex = pIndex;
                        model.PageItemList.push(newPageItem);
                        //按钮资源
                        $(newPageItem.FuncItemList).each(function (subIndex, subItem) {
                            subItem.SysfunctionRes = newResList[resIndex];
                            subItem.SysfunctionRes.success = true;
                            resIndex++;
                        });
                        pIndex++;
                        funcModuleIndex++;
                    }
                    break;
                default:            
                    break;
            }
        });
    }

    function getDefaultUserInfoBgPhoto(templateIndex) {
        var tempUc = templateModel[templateIndex].UcSetting;
        return tempUc.UserInfo.UserInfoBgPhoto;
    }

    function initAnimation() {
        RowEdit.initAnimation();
    }

    //增加会员卡、功能模块
    function addPageItem(type, templeteID, tmplClass) {
        var pageItemList = model.PageItemList;
        var pageItem;
        var newUcSetting = templateModel[model.UcSetting.TemplateStyle - 1].NewUcSetting;
        switch (type) {
            case 1://会员信息
                pageItem = $.extend(true, {}, newUcSetting.UserInfo);
                break;
            case 2://会员卡
                pageItem = $.extend(true, {}, newUcSetting.UserCard);
                break;

            case 3://功能模块
                pageItem = $.extend(true, {}, newUcSetting.FunctionList[0]);
                break;

            case 9://通用行组件
                pageItem = RowEdit.addPageItem(templeteID, tmplClass);
                if (pageItem) {//补充uc的PageItemType
                    pageItem.PageItemType = 9;
                }
                break;

            case 12://富文本
                pageItem = $.extend(true, {}, newUcSetting.ArticleList[0]);
                pageItem.Content = "";
                break;
            case 13://自定义
                pageItem = $.extend(true, {}, newUcSetting.CustomList[0]);
                break;

            default:
                return null;
        }

        if (type == 1) {
            pageItem._pageItemIndex = 0;
            pageItemList.splice(0, 0, pageItem);
        }
        else {
            pageItem._pageItemIndex = pageItemList.length;
            pageItemList.push(pageItem);
        }
        return pageItem;
    }

    function fixSort() {
        for (var i in model.PageItemList) {
            model.PageItemList[i]._pageItemIndex = i;
        }
    }
    function fixPageSort() {
        var $sortList = $("#pageItemList li.dd-sort");
        var fixIndex = $("#pageItemList li.dd-userinfo").length;
        $sortList.each(function (index, item) {
            $(item).data("pindex", index + fixIndex);
        });
    }

    function removePageItem(pageItemIndex) {
        var pageItemType = model.PageItemList[pageItemIndex].PageItemType;
        model.PageItemList.splice(pageItemIndex, 1);
        //重置pageItemIndex
        $(model.PageItemList).each(function (index, item) {
            item._pageItemIndex = index;
        });

        return pageItemType;
    }

    //1|会员信息，2|会员卡，3|功能模块
    function getTypeByIndex(pageItemIndex) {
        var type;
        var pageItem = model.PageItemList[pageItemIndex];
        return pageItem.PageItemType;
    }
    /*拖拽排序*/
    function handleSort() {
        $("#pageItemList").sortable({
            items: ".dd-sort",
            axis: 'y',
            placeholder: "drag_placeholder",
            forcePlaceholderSize: true,
            dropOnEmpty: 0,
            stop: function () {
                reSort();
            },
        });
        $("#pageItemList").sortable("enable");//启动整体拖拽
    }


    //根据pageItemIndex重新排序（拖拽时）
    function reSort() {
        //将页面组件data-pindex排序映射到PageItemList，会员信息不参与排序
        var $sortList = $("#pageItemList li.dd-sort");
        var fixIndex = $("#pageItemList li.dd-userinfo").length;
        $sortList.each(function (index, item) {
            var orgPIndex = $(item).data("pindex");//pageItem原序号
            var pageItem = model.PageItemList[orgPIndex];
            pageItem._pageItemIndex = index + fixIndex;//pageItem新序号

            $(item).data("pindex", index + fixIndex);//修正会员信息不参与排序，从1（只有1或0没有）开始
        });

        //根据_pageItemIndex进行数据排序
        model.PageItemList.sort(function (a, b) { return a._pageItemIndex - b._pageItemIndex });

        //修正当前编辑序号
        if ($("#pageItemList li.cur").length) {
            curPageItemIndex = $("#pageItemList li.cur").data("pindex");
        }
    }

    function handleGlobalConfig() {

    }

    function handleItemCommon() {
        $(".margin-top").inputmask("decimal", { digits: 0, allowMinus: false, max: 100 });
    }

    function handleEdit() {
        initModelData();

        $("#btnGlobalConfig").click(function () {
            var gConfig = getGlobalSetting();
            $("#GlobalBgColor").val(gConfig.BgColor);
            $("#GlobalBgColor").siblings('.coner-color').css("background-color", $('#GlobalBgColor').val());
            MpTools.setPhotoVal("GlobalBgPhoto", gConfig.BgPhoto);

            $("#divConfirm_GConfig").modal("show");
        });

        $("#btnAddUserInfo").click(function () {
            if ($(this).attr("disabled") == "disabled") {
                return;
            }
            addFunction(1);
        });
        $("#btnAddUserCard").click(function () {
            if ($(this).attr("disabled") == "disabled") {
                return;
            }
            addFunction(2);
        });
        $("#btnAddFunction").click(function () {
            if ($(this).attr("disabled") == "disabled") {
                return;
            }
            addFunction(3);
        });
        $("#btnArticle").click(function () {
            addFunction(12);
        });
        $("#btnAddCustom").click(function () {
            addFunction(13);
        });

        if ($("#Count").val() > 0) {//有数据
            $("#divList").show();
            $("#divLog").show();
        }
        else {
            $("#divFirst").show();
            $("#divLog").hide();
        }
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

        //显示已发布的内容
        leftPreView(true);
        $("#pageItemList .dd-pop").empty();


        //事件绑定
        $("#btnConfirm").click(function () {
            var id = $("#pubID").val();
            publish(id);
        });

        $("#Name").keyup(function () {
            chgFunctionName();
        });
        $("#SysFunc").change(function () {
            chgFunctionSysfunc();
        });

        $("#Remark").keyup(function () {
            $("#WordCount").text($("#Remark").val().length + "/200");
        });

        //选择模板
        $("#divTemplateStyle").change(function () {
            if (model.UcSetting.TemplateStyle > 0) {//已有时选另一个
                if (!confirm("切换模板将会用模板配置覆盖掉您已编辑的配置内容，确定要切换此模板吗？")) {//取消
                    MpTools.selectRadio("TemplateStyle", model.UcSetting.TemplateStyle);
                    return;
                }
            }

            //变更模板相关数据
            var templateIndex = ($("#divTemplateStyle [name=TemplateStyle]:checked").val() || 1) - 1;
            getDefaultPageItems(templateIndex);

            ////左侧图片预览
            leftPreView();
        });


        //会员信息
        $("#divUserInfoStyle").change(function () {
            var userInfoStyle = $("#divUserInfoStyle [name=UserInfoStyle]:checked").val();
            //图片提示语
            var height = userInfoStyle == 1 ? 444 : 580;
            var tips = MpTools.getUploadPhotoTips(1, 750, height, 4);
            $("#spanUserInfoBgPhotoTips").html(tips);

            if (_IsChangeCurData) {
                var userInfo = getCurUserInfo();
                userInfo.UserInfoStyle = userInfoStyle;
                var templateIndex = userInfoStyle == 1 ? 0 : 1;//样式1模板1，样式2模板2
                userInfo.UserInfoBgPhoto = getDefaultUserInfoBgPhoto(templateIndex);

                //左侧图片预览
                reflashLeft(1);

                MpTools.setPhotoVal("UserInfoBgPhoto", userInfo.UserInfoBgPhoto);
            }

        });

        //会员信息背景图类型
        $("#HasCardBg").change(function () {
            var hasCardBg = $("#HasCardBg").is(":checked");
            if (hasCardBg) {
                $("#divUserInfoBgType2").show();
            }
            else {
                $("#divUserInfoBgType2").hide();
            }

            if (_IsChangeCurData) {
                var userInfo = getCurUserInfo();
                userInfo.HasCardBg = hasCardBg;

                reflashLeft(1);
            }
        });

        //显示还是隐藏
        $(".userinfo-display-btn").live("click", function () {
            var index = $(this).closest("tr").find("td:first").text() - 1;
            var userInfo = getCurUserInfo();
            userInfo.ButtonList[index].Display = !userInfo.ButtonList[index].Display;

            showEditArea_UserInfoButtonList(userInfo);

            reflashLeft(1);
        });

        //会员卡
        $("#divUserCardStyle").change(function () {
            var userCardStyle = $("#divUserCardStyle [name=UserCardStyle]:checked").val();

            if (_IsChangeCurData) {
                var userCard = getCurUserCard();
                userCard.UserCardStyle = userCardStyle;

                //左侧图片预览
                reflashLeft(2);
            }
        });

        //组件设置初始值颜色
        //$('.colorpicker-component').attr('data-color', 'rgba(255,255,254,1)');

        //字体颜色
        $('#divItemCommon .colorpicker-component,#formGConfig .colorpicker-component,.colorinput').colorpicker({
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
                val = val || 0;
                chgMarginTop(val);
            }
        });
        $("#MarginLeft").change(function () {
            if (_IsChangeCurData) {
                var val = $(this).val();
                val = val || 0;
                chgMarginLeft(val);
            }
        });

        //初始化图片上传控件
        handleUploadify();

        var tips = MpTools.getUploadPhotoTips(1, 80, 80, 4);
        $("#spanTips_Photo").html(tips);

        $("#SettingName").keyup(function () {
            if (validName()) {
                model.UcSetting.SettingName = $("#SettingName").val();
            }
        });

        if (_ID > 0) {
            var index = Tools.GetParam("pIndex");
            edit(index,true);
        }

        $(".sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,//MP后台的域名http://mp-t.mallcoo.cn
            mallID: _MallID,
            isEdit: _ID > 0,//新增还是编辑
            resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
            resIDList: [],//资源ID列表
            showNoOption: true,//显示“无”选项
            onChange: function () {//操作控件时，将当前控件的操作结果记录下来
            }
        });

        $(".make-switch").bootstrapSwitch();

        $("#CustomID").change(function () {
            if (_IsChangeCurData) {
                chgCustom($(this).val());
            }
        });
        $("#ButtonNumPerRow").change(function () {
            if (_IsChangeCurData) {
                chgButtonNumPerRow($(this).val());
            }
        });

        var editor = $('#txtArticle').xheditor({
            tools: 'Blocktag,FontSize,Bold,Italic,Underline,FontColor,BackColor,Removeformat,Align,List,Indent,Outdent,Source,Link,Unlink,Img,Hr,Table',
            width: '720px',
            height: '380px',
            loadCSS: "http://res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!http://res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
        editor.settings.blur = function () {
            var val = $("#txtArticle").xheditor().getSource();
            chgArticle(val);
        }

    }

    //初始化图片上传控件
    function handleUploadify() {
        //初始化图片上传控件
        $("#img_Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_Photo", "上传", 56, 25, "div_QueueForUploadify_Photo", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 80 || ph != 80) {
                            var tips = MpTools.getUploadPhotoTips(1, 80, 80, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        MpTools.setPhotoVal("Photo", App.img_folder + "/" + resJSON.filePath);
                        chgFunctionIcon();
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $('#btn_RemovePhoto').click(function () {
            MpTools.setPhotoVal("Photo", "");

            chgFunctionIcon();
        });


        //初始化图片上传控件
        MpTools.myUploadifive2("ItemPhoto");

        //初始化背景图片上传控件
        $("#img_UserInfoBgPhoto").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive("up_UserInfoBgPhoto", "上传", 56, 25, "div_QueueForUploadify_UserInfoBgPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        var userInfo = getCurUserInfo();
                        var width, height;
                        width = 750;
                        if (userInfo.UserInfoStyle == 2) {
                            height = 580;
                        }
                        else if (userInfo.UserInfoStyle == 1) {
                            height = 444;
                        }
                        tips = MpTools.getUploadPhotoTips(1, width, height, 4, true);
                        if (pw != width || ph != height) {
                            window.alert(tips);
                            return false;
                        }

                        MpTools.setPhotoVal("UserInfoBgPhoto", App.img_folder + "/" + resJSON.filePath);
                        chgUserInfoBgPhoto(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
        $('#btn_RemoveUserInfoBgPhoto').click(function () {
            MpTools.setPhotoVal("UserInfoBgPhoto", "");
            chgUserInfoBgPhoto("");
        });


        //全局设置
        var global_spanTips = MpTools.getUploadPhotoTips(2, 750, 0, 4);
        var global_errTips = MpTools.getUploadPhotoTips(2, 750, 0, 4, true);
        $("#spanTips_GlobalBgPhoto").html(global_spanTips);
        MpTools.myUploadifive("GlobalBgPhoto",750,0,2,global_errTips);

    }

    function confirmGConfig() {
        var obj = getGlobalSetting();
        obj.BgColor = $("#GlobalBgColor").val();
        obj.BgPhoto = $("#hi_GlobalBgPhoto").val();
        $("#divConfirm_GConfig").modal("hide");
    }


    //添加页面组件
    function addFunction(type, templateID, tmplClass) {
        var pageItem, html;
        pageItem = addPageItem(type, templateID, tmplClass);
        html = getEJS(type, pageItem);

        if (type == 1) {//会员信息
            $('#pageItemList').prepend(html);
        }
        else {
            $('#pageItemList').append(html);
        }
        fixSort();
        fixPageSort();

        editFunction(null, pageItem._pageItemIndex);
        reflashLeft(type);
        if (type == 9) {
            initAnimation();
        }

        //滚动到新加功能所在位置
        var scrollHeight = type == 1 ? 0 : $("#pageItemList")[0].scrollHeight;
        $("#cfg-module").scrollTop(scrollHeight);
    }


    //右侧功能模块的添加编辑
    function editFunction(obj, pIndex, ff) {
        _IsChangeCurData = false;

        var pageItemIndex = obj ? $(obj).closest("li").data('pindex') : pIndex;
        //设置当前编辑组件index
        curPageItemIndex = pageItemIndex;

        var type = getTypeByIndex(pageItemIndex);
        curStep = type;
        var obj = $('#pageItemList li.dd-item:eq(' + pageItemIndex + ') .dd-pop a:first');

        //选中效果
        if ($(obj).closest("li").hasClass("cur") == false) {
            $('#pageItemList li').removeClass("cur");
            $('#pageItemList li .dd-cur').hide();
            $(obj).closest("li").addClass("cur");
            $(obj).closest("li").find('.dd-cur').show();
        }



        //编辑区
        if (type == 1) {//会员信息
            editFuncContent_UserInfo();
        }
        else if (type == 2) {//会员卡
            editFuncContent_UserCard();
        }
        else if (type == 3) {//功能模块
            editFuncContent_Function();
        }
        else if (type == 9) {//行组件
            editFuncContent_Block(obj);

            setCurRowTitleWidth();
        }
        else if (type == 12) {//富文本
            editFuncContent_Article();
        }
        else if (type == 13) {//自定义
            editFuncContent_Custom();
        }

        showEditArea(type);

        $("#display-con").scrollTop(0);//右侧内容编辑区域滚动到顶部

        _IsChangeCurData = true;
    }


    //删除功能模块提示框
    function confirmDelFunction(obj, thePIndex) {
        if (model.PageItemList.length <= 1) {
            App.showTips("至少要有一个组件");
            return false;
        }
        var $li = obj.closest('li');
        $('#divConfirm_DelFunction').modal('show');
        $("#btnDelFunction").unbind("click").bind("click", function () {
            delFunction($li, thePIndex);
        });
        event.stopPropagation();
    }

    //删除功能模块
    function delFunction(obj, thePIndex) {
        var $li = $(obj).length>0 ? $(obj): $("#pageItemList li.dd-item:eq(" + thePIndex + ")");
        var pageItemIndex = $li.data('pindex');
        //数据处理
        var type = removePageItem(pageItemIndex);

        var isCurChanged = false;
        //删除当前编辑组件时，选中上一组件，没有上一个则选择第一个
        if ($li.hasClass("cur")) {
            if (curPageItemIndex > 0) {
                curPageItemIndex -= 1;
            }
            isCurChanged = true;
        }
        //删除前面组件时curPageItemIndex-1
        else if (pageItemIndex < curPageItemIndex) {
            curPageItemIndex -= 1;
        }

        //编辑
        $li.remove();
        resetFunctionIndex();
        if (isCurChanged) {
            editFunction(null, curPageItemIndex);
        }
        //删除会员信息，则显示添加会员信息按钮
        if (type == 1) {
            $("#btnAddUserInfo").attr("disabled", false);
        }
        //删除会员卡，则显示添加会员卡按钮
        if (type == 2) {
            $("#btnAddUserCard").attr("disabled", false);
        }

    }

    //重置页面组件序号，piindex与数据pageItemIndex一致，删除或移动时调用
    function resetFunctionIndex() {
        $("#pageItemList li.dd-item").each(function (index, item) {
            $(item).data("pindex", index);
        });
    }

    //变更功能-样式
    function chgFunctionStyle(val) {
        if ($('#pageItemList li.dd-function.cur').length > 0) {
            var curFunction = getCurFunction();
            curFunction.FunctionStyle = val;

            reflashLeft(3);

            editFuncContent_Function();
        }
    }

    //改组件margin
    function chgMarginTop(margin) {
        var pageItem = getCurPageItem();
        pageItem.MarginTop = margin;

        reflashLeft(pageItem.PageItemType);
    }
    function chgMarginLeft(margin) {
        var pageItem = getCurPageItem();
        pageItem.MarginLeft = margin;
        pageItem.MarginRight = margin;

        reflashLeft(pageItem.PageItemType);
    }

    //改组件背景色
    function chgBgColor(color) {
        var pageItem = getCurPageItem();
        pageItem.BgColor = color;

        reflashLeft(pageItem.PageItemType);
    }
    //改组件文字颜色
    function chgFontColor(color) {
        var pageItem = getCurPageItem();
        pageItem.FontColor = color;

        reflashLeft(pageItem.PageItemType);
    }

    //改会员信息背景图片
    function chgUserInfoBgPhoto(photo) {
        var userInfo = getCurUserInfo();
        userInfo.UserInfoBgPhoto = photo;

        reflashLeft(1);
    }
    function chgArticle(val) {
        var pageItem = getCurArticle();
        pageItem.Content = val;
        reflashLeft(12);
    }
    function chgCustom(val) {
        var pageItem = getCurCustom();
        pageItem.ID = parseInt(val);
    }
    function chgButtonNumPerRow(val) {
        var pageItem = getCurFunction();
        pageItem.ButtonNumPerRow = val;
        reflashLeft(3);
    }


    //展现会员信息导航列表
    function showEditArea_UserInfoButtonList(userInfo) {
        $("#divUserInfoButtonList tbody").empty();

        var trTmpl = "<tr><td>{0}</td><td>{1}</td><td>{2}</td></tr>";
        var opTmpl = '<a href="javascript:void(0);" class="btn default btn-xs purple userinfo-display-btn"><i class="icon-edit"></i>显示</a>';
        var btnNames = ["收藏店铺","新消息","签到"];
        $(userInfo.ButtonList).each(function (index, item) {
            var op = item.Display ? opTmpl : opTmpl.replace("显示", "隐藏");

            var tr = trTmpl.replace("{0}", index + 1);//编号
            tr = tr.replace("{1}", btnNames[index]);//标题
            tr = tr.replace("{2}", op);//操作
            $("#divUserInfoButtonList tbody").append(tr);
        });
    }

    function editItemCommon(pageItem) {
        $("#MarginTop").val(pageItem.MarginTop);
        $("#MarginLeft").val(pageItem.MarginLeft);
        $("#BgColor").val(pageItem.BgColor);
        $("#BgColor").siblings('.coner-color').css("background-color", $('#BgColor').val());
        $("#FontColor").val(pageItem.FontColor);
        $("#FontColor").siblings('.coner-color').css("background-color", $('#FontColor').val());
    }

    //编辑会员信息
    function editFuncContent_UserInfo() {
        var userInfo = getCurUserInfo();

        //通用属性
        editItemCommon(userInfo);
        if (userInfo.UserInfoStyle) {
            MpTools.selectRadio("UserInfoStyle", userInfo.UserInfoStyle, true);
        }
        if (userInfo.HasCardBg != $("#HasCardBg").is(":checked")) {
            $("#HasCardBg").trigger("click")
        }
        MpTools.setPhotoVal("UserInfoBgPhoto", userInfo.UserInfoBgPhoto);

        //会员信息导航列表
        showEditArea_UserInfoButtonList(userInfo);
    }

    //编辑会员卡
    function editFuncContent_UserCard() {
        var userCard = getCurUserCard();

        //通用属性
        editItemCommon(userCard);

        if (userCard.UserCardStyle) {
            MpTools.selectRadio("UserCardStyle", userCard.UserCardStyle, true);
        }
    }
    //编辑富文本
    function editFuncContent_Article() {
        var pageItem = getCurArticle();
        var pageIndex = pageItem._pageItemIndex;
        //通用属性
        editItemCommon(pageItem);
        $("#txtArticle").xheditor().setSource(pageItem.Content);
    }
    //编辑自定义
    function editFuncContent_Custom() {
        var pageItem = getCurCustom();
        $("#CustomID").val(pageItem.ID);
    }

    //编辑功能内容 新增/编辑/变更样式
    function editFuncContent_Function() {
        isUpdateSysRes = false;
        isEditingTopFunction = true;

        var curFunction = getCurFunction();
        //通用属性
        editItemCommon(curFunction);

        var style = curFunction.FunctionStyle;
        if (style != 1 && style != 2 && style != 3) {
            return;
        }

        //清空原状态
        if ($("#divEdit [name=FunctionStyle]:checked").length > 0) {
            $.uniform.update($("#divEdit [name=FunctionStyle]:checked").attr("checked", false));
        }
        $("#Name").closest(".row").hide();
        $("#img_Photo").closest(".row").hide();
        $("#img_Photo").attr("src",App.FullDefaultSrc);
        $("#hi_Photo").val("");

        //展现
        $("#divFunctionStyle").show();
        $.uniform.update($($("#divEdit [name=FunctionStyle]")[style-1]).attr("checked", true));//样式
        $(".funcTitle").show();//标题
        $("#Name").val(curFunction.Name);

        if (curFunction.IconURL && curFunction._IconSrc == undefined) {
            curFunction._IconSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(curFunction.IconURL, 97, 97);
        }
        MpTools.setPhotoVal("Photo", curFunction.IconURL);

        $("#ButtonNumPerRow").val(style == 3 ? curFunction.ButtonNumPerRow : 0);

        $(".required.nameTitle").show();
        $("#divFuncItems").closest(".row").show();//列表
        $($("#divFuncItems th")[2]).show()//图标列
        $("#img_ItemPhoto").closest(".row").show();//弹出框 显示图标控制
        $("#ButtonNumPerRow").closest(".row").hide();
        if (style == 1) {
            ;//只有列表项需要显示
            $("#Name").closest(".row").show();
            $(".required.nameTitle").hide();
        }
        else if(style== 2){
            $("#Name").closest(".row").show();
            $("#img_Photo").closest(".row").show();

            $($("#divFuncItems th")[2]).hide()//图标列
            $("#img_ItemPhoto").closest(".row").hide();//弹出框 显示图标控制
        }
        else if(style==3){
            $("#Name").closest(".row").show();
            $("#ButtonNumPerRow").closest(".row").show();
            $("#img_Photo").closest(".row").hide();
        }

        //展现列表项
        reflashFuncItems();

        isUpdateSysRes = true;
    }

    function showEditArea(type) {
        $(".pull-left").show();

        $("#btnGlobalConfig").show();
        $("#divComTools").show();

        $("#divTemplate").hide();
        $("#divUserInfo").hide();
        $("#divUserCard").hide();
        $("#divEdit").hide();
        $("#divRow").hide();
        $("#divArticle").hide();
        $("#divCustomer").hide();

        $("#btnNext").hide();
        $("#btnCancel").show();
        //$("#btnLast").show();
        $("#btnSave").show();
        $("#btnPub").show();

        if (!type) {//编辑基本配置
            $(".pull-left").hide();
            $("#divTemplate").show();
            $("#cfg-module").removeClass("noscroll");
            $("#btnNext").show();
            $("#btnLast").hide();
            $("#btnSave").hide();
            $("#btnPub").hide();
        }
        else if (type == 1) {
            $("#divUserInfo").show();
        }
        else if (type == 2) {
            $("#divUserCard").show();
        }
        else if (type == 3) {
            $("#divEdit").show();
        }
        else if (type == 9) {//行组件
            //编辑区域
            initAnimation();
            $("#divRow").show();
        }
        else if (type == 12) {//article
            $("#divArticle").show();
        }
        else if (type == 13) {//customer
            $("#divItemCommon").hide();
            $("#divCustomer").show();
        }

        if (type != 13) {
            showEditCommon(type);
        }

        //只允许一个会员信息
        var hasUserInfo = checkHasPageItem(1);
        $("#btnAddUserInfo").attr("disabled", hasUserInfo);
        //只允许一个会员卡
        var hasUserCard = checkHasPageItem(2);
        $("#btnAddUserCard").attr("disabled", hasUserCard);
    }
    function showEditCommon(type) {
        $("#divItemCommon").show();
        if (type == 9) {
            $("#divItemCommon").hide();
        }
        var row1 = $("#MarginTop").closest(".row");
        var row4 = $("#MarginLeft").closest(".row");
        var row2 = $("#BgColor").closest(".row");
        var row3 = $("#FontColor").closest(".row");
        row1.hide();
        row4.hide();
        row2.hide();
        row3.hide();

        if (type == 1) {//会员信息无上边距
            row2.show();
            row3.show();
        }
        else if (type == 2 || type == 3) {
            row1.show();
            row2.show();
            row3.show();
        }
        else if (type == 12) {//富文本
            row1.show();
            row2.show();
            row4.show();
        }
    }

    //隐藏功能内容
    function hideFuncContent() {
        //全部隐藏
        $("#divFunctionStyle").hide();
        $(".funcTitle").hide();
        $("#Name").closest(".row").hide();
        $("#img_Photo").closest(".row").hide();

        $("#CmsType").closest(".row").hide();
        $("#divFuncItems").closest(".row").hide();
    }

    //变更功能-按钮名称
    function chgFunctionName() {
        var curFunction = getCurFunction();
        curFunction.Name = $("#Name").val().trim();

        reflashLeft(3);
    }
    //变更功能-图标
    function chgFunctionIcon() {
        var curFunction = getCurFunction();
        curFunction.IconURL = $("#hi_Photo").val();
        curFunction._IconSrc = $("#img_Photo").attr("src");

        reflashLeft(3);
    }

    function setFuncItemTips(functionStyle) {
        var tips, errTips;
        var whtype, width, height;
        if (functionStyle == 1) {
            whtype = 1;
            width = 50;
            height = 50;

        }
        else if (functionStyle == 3) {
            whtype = 20;
            width = 1;
            height = 1;

        }
        tips = MpTools.getUploadPhotoTips(whtype, width, height, 4);
        errTips = MpTools.getUploadPhotoTips(whtype, width, height, 4, true);
        $("#spanTips_ItemPhoto").html(tips);
        $("#img_ItemPhoto").attr("data-whtype", whtype).attr("data-width", width).attr("data-height", height);
        $("#img_ItemPhoto").attr("data-errtips", errTips);
    }

    //添加列表项
    function addFuncItem() {
        isEditingTopFunction = false;

        var curFunction = getCurFunction();
        var itemCount = $("#divFuncItems table tbody tr").length;
        setFuncItemTips(curFunction.FunctionStyle);

        $("#itemNum").val("");
        $("#FuncItemName").val("");
        $("#img_ItemPhoto").attr("src", App.FullDefaultSrc);
        $("#hi_ItemPhoto").val("");

        $("#divConfirm_FuncItem .sysfunction").emptyCommonSysfunction();
        $("#divConfirm_FuncItem").modal("show");
    }
    function editFuncItem(num) {
        isEditingTopFunction = false;

        var index = num - 1;
        var curFunction = getCurFunction();
        var item = curFunction.FuncItemList[index];

        //清空
        $("#FuncItemName").val("");
        $("#img_ItemPhoto").attr("src", App.FullDefaultSrc);
        $("#hi_ItemPhoto").val("");

        setFuncItemTips(curFunction.FunctionStyle);

        //展现
        $("#itemNum").val(num);
        $("#FuncItemName").val(item.Name);
        MpTools.setPhotoVal("ItemPhoto", item.IconURL);

        $("#divConfirm_FuncItem .sysfunction").setCommonSysfunction(0, item.SysfunctionRes, item.SysfunctionResID);

        $("#divConfirm_FuncItem").modal("show");
    }
    //确认增加或修改列表项
    function confirmFuncItem() {
        var curFunction = getCurFunction();

        if ($('#pageItemList li.dd-function.cur').length == 0) {
            return;
        }

        if (curFunction.FunctionStyle == 2 && $("#FuncItemName").val().length == 0) {
            alert("按钮名称不能为空");
            return;
        }
        if (curFunction.FunctionStyle != 2 && $("#FuncItemName").val().length == 0 && !$("#hi_ItemPhoto").val()) {
            alert("按钮名称或上传图片，两者必填其一");
            return;
        }

        //删除“无数据”行
        if ($("#divFuncItems table tbody tr.nodata").length > 0) {
            $("#divFuncItems table tbody tr.nodata").remove();
        }

        var sysfuncRes = $("#divConfirm_FuncItem .sysfunction").getSysfunctionResult();
        if (sysfuncRes.success == false && sysfuncRes.CmsType>0) {
            App.showTips(sysfuncRes.err);
            return;
        }

        var item = {};
        if ($("#itemNum").val() == "") {//添加
            curFunction.FuncItemList.push(item);
        }
        else {//编辑
            var index = $("#itemNum").val() - 1;
            item = curFunction.FuncItemList[index];
        } 
        item.FunctionStyle = curFunction.FunctionStyle;
        item.Name = $("#FuncItemName").val().trim();
        item.IconURL = $("#hi_ItemPhoto").val();
        item.IconWidth = $("#img_ItemPhoto").attr("data-relwidth");
        item.IconHeight = $("#img_ItemPhoto").attr("data-relheight");
        item.SysfunctionRes = sysfuncRes;
        item.ResDesc = sysfuncRes.ResDesc;

        //列表展现
        if ($("#itemNum").val() == "") {//添加
            var num = curFunction.FuncItemList.length;
            var template = $("#funcItemTRTemplate").html();
            var html = new EJS({ text: template }).render({ data: item, isHideIcon: curFunction.FunctionStyle == 2, num: num });
            $("#divFuncItems table tbody").append(html);

            reflashFuncItems();
        }
        else {//编辑
            var _IconSrc = !item.IconURL ? App.FullDefaultSrc : (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(item.IconURL).replace("_50x50_1", ""));

            var trIndex = $("#itemNum").val() - 1;
            var editTR = $("#divFuncItems table tbody tr")[trIndex];
            $($(editTR).find("td")[1]).text(item.Name);//名称
            $($(editTR).find("td:eq(2) img")).attr("src", _IconSrc);//图标
            //打开内容
            var _ResDesc = item.ResDesc.length <= 16 ? item.ResDesc : (item.ResDesc.substring(0, 16) + "...");
            $($(editTR).find("td")[3]).text(_ResDesc);
            $($(editTR).find("td")[3]).attr("title", item.ResDesc);//tooltip

            reflashLeft(3);
        }

        $("#divConfirm_FuncItem").modal("hide");

        isEditingTopFunction = true;
    }

    function cancelFuncItem() {
        isEditingTopFunction = true;
    }

    function getNewFuncItemData(name) {
        var item = {};
        item.Name = name;
        item.IconURL = "";
        item._IconSrc = App.FullDefaultSrc;
        return item;
    }

    //删除列表项
    function delFuncItem(obj) {
        var curFunction = getCurFunction();
        $(obj).closest("tr").remove();

        var index = $($(obj).closest("tr").children()[0]).text() - 1;
        curFunction.FuncItemList.splice(index, 1);

        reNumFuncItem();
        reflashFuncItems();
    }

    //重新给列表项编号，用于删除项时
    function reNumFuncItem() {
        var curFunction = getCurFunction();

        $("#divFuncItems table tbody tr").each(function (index, item) {
            curFunction.FuncItemList[index]._Num = index+1;
        });
    }

    function moveUpFuncItem(num) {
        var index = num - 1;
        if (index <= 0) {
            return;//第一行无法再上移
        }
        var curFunction = getCurFunction();
        var aboveItem = curFunction.FuncItemList[index-1];//上一行
        var item = curFunction.FuncItemList[index];
        var aboveNum = aboveItem._Num;
        aboveItem._Num = item._Num;
        item._Num = aboveNum;
        curFunction.FuncItemList[index] = aboveItem;
        curFunction.FuncItemList[index - 1] = item;

        reflashFuncItems();
    }

    function moveDownFuncItem(num) {
        var curFunction = getCurFunction();
        if (num >= curFunction.FuncItemList.length) {
            return;//最后一行无法再下移
        }
        var index = num - 1;

        var item = curFunction.FuncItemList[index];
        var nextItem = curFunction.FuncItemList[index + 1];//下一行
        var curNum = item._Num;
        item._Num = nextItem._Num;
        nextItem._Num = curNum;
        curFunction.FuncItemList[index + 1] = item;
        curFunction.FuncItemList[index] = nextItem;

        reflashFuncItems();
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems() {
        var curFunction = getCurFunction();
        //展现列表项
        $("#divFuncItems table tbody").empty();
        var num = 1;
        if (curFunction.FuncItemList != null && curFunction.FuncItemList.length > 0) {
            var template = $("#funcItemTRTemplate").html();

            $(curFunction.FuncItemList).each(function (index, item) {
                var html = new EJS({ text: template }).render({ data: item, isHideIcon: curFunction.FunctionStyle == 2, num: num++ });
                $("#divFuncItems table tbody").append(html);
            });

            $("#divFuncItems tr:eq(1) td:eq(4) a:eq(0)").attr("disabled", true);//第一行不允许上移
            $("#divFuncItems tr:last td:eq(4) a:eq(1)").attr("disabled", true);//最后一行不允许下移
        }

        //刷新左侧预览
        reflashLeft(3);
    }


    //上一步
    function last() {
        showEditArea();
    }

    //下一步
    function next() {
        var templateStyle = $("#divTemplateStyle [name=TemplateStyle]:checked").val();
        if (validName()) {

            existsName(function () {
                if (templateStyle) {
                    editFunction(null, 0,true);
                }
                else if (!templateStyle) {
                    App.showTips("请选择模板");
                }
            });
        }
    }

    //返回到列表页
    function returnToList() {
        window.location.href = '/Picks/UserCenterSettingEdit?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
    }

    function existsName(onNoExists) {
        $.ajax({
            type: "POST",
            data: "mallID=" + _MallID + "&ID=" + model.UcSetting.ID + "&name=" + model.UcSetting.SettingName,
            url: "/Picks/ExistsUCSettingName",
            success: function (res) {
                if (res && res.success) {
                    showNameValid(!res.data, true);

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

    //进入更换配置
    function edit(pIndex,goNext) {
        isEdit = true;
        RowEdit.setEditState(true);

        if (pIndex) {
            curPageItemIndex = pIndex;
        }

        $("#ID").val(model.ID);
        $("#SettingName").val(model.UcSetting.SettingName);

        $('.dd-list').on("mouseover mouseout", ".dd-item", function (event) {
            if (event.type == "mouseover") {
                $(this).find('.dd-pop').show();
            } else if (event.type == "mouseout") {
                $(this).find('.dd-pop').hide();
            }
        });

        $("#divLog").hide();
        $("#divList").hide();
        $("#divFirst").hide();

        $("#leftTitle").text("配置预览");
        $("#divTemplate").show();
        $("#cfg-module").removeClass("noscroll");
        $(".pull-left").hide();

        $("#btnLast").hide();
        $("#btnSave").hide();
        $("#btnPub").hide();
        $("#btnSave").closest(".form-actions").show();
        //$("#btnPreview").show();

        //左侧图片预览
        leftPreView();
        handleSort();

        //基本配置
        if (model.UcSetting) {
            $("#SettingName").val(model.UcSetting.SettingName);
            if (model.UcSetting.TemplateStyle) {
                MpTools.selectRadio("TemplateStyle", model.UcSetting.TemplateStyle)
            }
        }

        if (goNext) {
            editFunction(null, 0, true);
        }
        initAnimation();
    }


    //左侧图片预览
    function leftPreView(isPublished) {
        var pageItemList = isPublished ? activeModel.PageItemList : model.PageItemList;

        var html;
        $("#pageItemList").empty();
        $(pageItemList).each(function (index, item) {
            html = getEJS(item.PageItemType, item, isPublished);
            $('#pageItemList').append(html);
        });

        if (isPublished) {
            initAnimation();
        }
    }

    function getEJSID(type) {
        var ejsID;
        switch (type) {
            case 1:
                ejsID = "userInfoTemplate";
                break;
            case 2:
                ejsID = "userCardTemplate";
                break;
            case 3:
                ejsID = "functionTemplate";
                break;

            case 12:
                ejsID = "EJSTemplate_Article";
                break;
            case 13:
                ejsID = "EJSTemplate_Custom";
                break;
            default:
                break;
        }
        return ejsID;
    }
    //获取EJS内容
    function getEJS(type, data, isPublished) {
        isPublished = isPublished || false;
        var html;
        if (type == 9) {
            html = RowEdit.getEJS(data, isPublished);
        }
        else {
            var ejsID = getEJSID(type);
            var template = $("#" + ejsID).html();
            html = new EJS({ text: template }).render({ data: data, isPublished: isPublished });
        }
        return html;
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

    function reflashLeft(type, notCur) {
        var $cur = $('#pageItemList li.cur');//记录选中项，重新刷新后恢复选中效果

        var pageItem;
        if (type == 1) {//会员信息
            pageItem = getCurUserInfo();
        }
        else if (type == 2) {//会员卡
            pageItem = getCurUserCard();
        }
        else if (type == 3) {//功能模块
            pageItem = getCurFunction();
        }
        else if (type == 9) {
            pageItem = getCurRow();
        }
        else if (type == 12) {//富文本
            pageItem = getCurArticle();
        }
        else if (type == 13) {//自定义
            pageItem = getCurCustom();
        }
        else {
            return;
        }

        var liHtml = getEJS(type, pageItem);
        $cur.html($(liHtml).html());
        if (type == 9) {
            initAnimation();
        }
        if (type == 2 || type == 3 || type ==12) {
            var marginTop = pageItem.MarginTop && parseInt(pageItem.MarginTop) ? parseInt(pageItem.MarginTop) : 0;
            $cur.css("margin-top", marginTop);

            if (type == 3) {
                var colClass = getColClass(pageItem.FuncItemList.length, pageItem.ButtonNumPerRow);
                $cur.removeClass("col-1").removeClass("col-2").removeClass("col-3").removeClass("col-4").removeClass("col-5").addClass(colClass);
            }
            if (type == 12) {
                $cur.css("height", "");
                if ($cur.height() < 20) {
                    $cur.height(50);
                }
            }
        }

        if (!notCur) {
            //恢复选中效果
            if (!$cur.hasClass("cur")) {
                $cur.addClass("cur");
            }
            $cur.find('.dd-cur').show();
        }
    }


    //从按钮列表中取得资源列表
    function getButtonResList(buttonList) {
        var resList = [];
        $(buttonList).each(function (index, item) {
            var resItem = item && item.SysfunctionRes && (item.SysfunctionRes.success == true || item.SysfunctionRes.ID>0 && item.SysfunctionRes.CmsType == 0) ? item.SysfunctionRes : null;
            resList.push(resItem);
        });
        return resList;
    }

    //获取要提交的系统功能资源列表，列表中的资源对应次序为：导航条/侧边栏按钮列表/滚屏列表。不存在则在数组中存为null。
    function getSysfunctionResList(pageItemList) {
        var resList = [];
        var buttonResList = [];

        $(pageItemList).each(function (index, item) {
            switch (item.PageItemType) {
                case 3://
                    buttonResList = getButtonResList(item.FuncItemList);
                    resList = resList.concat(buttonResList);
                    break;

                default:
                    break;
            }
        });

        return resList;
    }

    //使用默认配色
    function doEditDefaut(isPublish, id) {
        var sucessMsg = isPublish == 1 ? "发布成功！" : "保存成功！";
        $.ajax({
            type: "POST",
            data: "mallID=" + _MallID + "&isPublish=" + isPublish + "&ID=" + id,
            url: "/Picks/UserCenterSettingDoEditDefault",
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, 2000, function () {
                    location.reload();
                });
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    function encodeArticles(tmpPageItemList) {
        for (i in tmpPageItemList) {
            if (tmpPageItemList[i].PageItemType != 12) {//非富文本
                continue;
            }
            pageItem = tmpPageItemList[i];
            pageItem.Content = encodeURIComponent(pageItem.Content);
        }
    }

    //提交编辑，isPublish=1时发布
    function doEdit(isPublish, isValidate) {
        if (_isPosting == true) {
            return;
        }

        _isPosting = true;
        if (!isEdit) {//列表状态下的发布
            publish($("#pubID").val());
            _isPosting = false;
            return;
        }

        //验证
        if (!validAll()) {
            _isPosting = false;
            return;
        }

        isValidate = isValidate || 0;
        var sucessMsg = isPublish == 1 ? "发布成功！" : "保存成功！";
        var formJson = form.serializeObject();
        if (formJson.FunctionStyle == "") {
            App.showTips("操作失败，未选择皮肤！");
        }
        var remark = $("#Remark").val();

        //页面组件处理
        var pageItemList = $.extend(true, [], model.PageItemList);
        encodeArticles(pageItemList);

        //资源列表
        var resList = getSysfunctionResList(pageItemList);
        var rowResList = RowEdit.getSysResList(pageItemList);//通用行组件资源
        var rowHtmlCodeListData = RowEdit.getRowHtmlCodes(pageItemList, isPublish, true);//获取htmlcode

        var postData = "ucSetting=" + encodeURIComponent(JSON.stringify(model.UcSetting))
            + "&strPageItemList=" + encodeURIComponent(JSON.stringify(pageItemList))
            + "&resListData=" + encodeURIComponent(JSON.stringify(resList))
            + "&rowResListData=" + encodeURIComponent(JSON.stringify(rowResList))
            + "&rowHtmlCodeListData=" + rowHtmlCodeListData
            + "&isPublish=" + isPublish + "&remark=" + remark + "&isValidate=" + isValidate;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Picks/UserCenterSettingDoEdit",
            success: function (res) {
                if (res.success) {
                    if (isValidate == 1) {
                        $('#divConfirm').modal('show');
                        $("#WordCount").text($("#Remark").val().length + "/200");
                    }
                    else {
                        App.showTips(res.success ? sucessMsg : res.err, 2000, function () {
                            if (res.success) {
                                if (isPublish) {
                                    window.location.href = '/Picks/UserCenterSettingEdit?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                                }
                                else {
                                    location.reload();
                                }
                            }
                        });
                    }
                }
                else {
                    App.showTips(res.err, 5000);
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
    function confirmPub(id) {
        if (!id) {
            id = $("#ID").val();
        }
        $("#pubID").val(id);
        $("#Remark").val("");

        if (isEdit) {//编辑状态
            doEdit(1, 1);
        }
        else {
            $('#divConfirm').modal('show');
            $("#WordCount").text($("#Remark").val().length + "/200");
        }
    }

    //提交发布
    function publish(id) {
        var remark = $("#Remark").val();
        var rowHtmlCodeListData = RowEdit.getRowHtmlCodes(pageItemList, 1, true);

        $.ajax({
            type: "POST",
            data: "ID=" + id + "&remark=" + remark + "&rowHtmlCodeListData=" + rowHtmlCodeListData,
            url: "/Picks/UserCenterSettingDoPublish",
            success: function (res) {
                App.showTips(res.success ? "发布成功！" : res.err, 2000, function () {
                    location.reload();
                });
            },
            error: function (res) {
                App.showTips('操作失败，请稍后重试！');
            }
        });
    }

    //取消
    function cancel() {
        $('#divConfirm_Cancel').modal('show');
    }


    //删除
    function deleteSetting(id) {
        $("#btnConfirm_Delete").unbind('click').bind('click',function () {
            doDelete(id);
        });

        $('#divConfirm_Delete').modal('show');
    }

    //删除
    function doDelete(id) {
        $.ajax({
            type: "POST",
            data: "id=" + id,
            url: "/Picks/UserCenterSettingDoDelete",
            success: function (res) {
                App.showTips(res.success ? "删除成功！" : res.err);
                getList();
            },
            error: function (res) {
                App.showTips('删除失败，请重试!');
            }
        });
    }


    //获取分页列表
    function getList(pageIndex) {
        var pageContent = $('#divTable');
        App.blockUI(pageContent, false);

        var postData = {
            MallId: _MallID,
            sf: sortField,
            sd: sortDirection,
            jsFunc: "Edit.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Picks/UserCenterSettingListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                $('#divTable').html(res ? res : "暂无数据");
                fixedTableColumn();
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    }

    //-----验证 BEGIN-----
    function validName(checkSameName) {
        var validOK = $("#SettingName").val() ? true : false;
        showNameValid(validOK);
        return validOK;
    }
    function showNameValid(validOK, checkSameName) {
        var err = checkSameName ? "配置名称已存在，请修改名称" : "请输入配置名称";
        if (validOK) {
            $("#SettingName").closest('.form-group').removeClass('has-error');
            $("#SettingName").closest('.form-group').find(".help-block").hide();
        }
        else {
            $("#SettingName").closest('.form-group').addClass('has-error');
            $("#SettingName").closest('.form-group').find(".help-block").text(err);
            $("#SettingName").closest('.form-group').find(".help-block").show();
        }
    }

    //验证所有
    function validAll() {
        return valid_Template() && valid_UserInfo() && valid_UserCard() && valid_Function() && valid_Article() && valid_Custom() && RowEdit.valid_Row(model.PageItemList);
    }
    //验证-模板
    function valid_Template() {
        //配置名称
        if (!model.UcSetting.SettingName) {
            App.showTips("请输入配置名称");
            return false;
        }
        return true;
    }
    //验证-会员信息
    function valid_UserInfo() {
        var length = model.PageItemList.length;
        var pageItem;
        for (i = 0; i < length; i++) {
            if (model.PageItemList[i].PageItemType != 1) {//非会员信息
                continue;
            }
            pageItem = model.PageItemList[i];

            if (pageItem && pageItem.UserInfoStyle == 2 && pageItem.BgType==1) {//样式2背景图
                if (!pageItem.UserInfoBgPhoto) {
                    App.showTips("请上传会员信息背景图片");
                    Edit.editFunction(null, pageItem._pageItemIndex);
                    return false;
                }
            }
        }

        return true;
    }

    //验证-会员卡
    function valid_UserCard() {
        return true;
    }

    //验证-功能模块
    function valid_Function() {
        var length = model.PageItemList.length;
        var pageItem;
        for (i = 0; i < length; i++) {
            if (model.PageItemList[i].PageItemType != 3) {//非功能模块
                continue;
            }
            pageItem = model.PageItemList[i];

            //列表项
            if (!pageItem.FuncItemList || pageItem.FuncItemList.length == 0) {
                App.showTips("按钮不能为空，请添加按钮");
                Edit.editFunction(null, pageItem._pageItemIndex);
                return false;
            }
        }

        return true;
    }

    function valid_Article() {
        var length = model.PageItemList.length;
        var pageItem;
        for (i = 0; i < length; i++) {
            if (model.PageItemList[i].PageItemType != 12) {
                continue;
            }
            pageItem = model.PageItemList[i];

            //列表项
            if (!pageItem.Content) {
                App.showTips("请填写富文本内容！");
                Edit.editFunction(null, pageItem._pageItemIndex);
                return false;
            }
        }

        return true;
    }
    function valid_Custom() {
        var length = model.PageItemList.length;
        var pageItem;
        for (i = 0; i < length; i++) {
            if (model.PageItemList[i].PageItemType != 13) {
                continue;
            }
            pageItem = model.PageItemList[i];

            //列表项
            if (!pageItem.ID) {
                App.showTips("请选择自定义组件！");
                Edit.editFunction(null, pageItem._pageItemIndex);
                return false;
            }
            if ($("#CustomID option[value=" + pageItem.ID + "]").length == 0) {
                App.showTips("请选择自定义组件！");
                Edit.editFunction(null, pageItem._pageItemIndex);
                return false;
            }
        }

        return true;
    }
    //-----验证 END-----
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
    $(".dragscroll").bind("mousedown mouseup",function (e) {
        if(e.type=="mousedown"){
            _y0 = getY(e);
        }else{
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
