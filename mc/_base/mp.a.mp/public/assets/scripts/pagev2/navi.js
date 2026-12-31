//导航条（包括侧边栏）
function Navi(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var SampleCode = [
        {
            "City": "城市1",
            "Mall": [
                {
                    "MallName": "猫酷体验项目01",
                    "MallId": 1
                },
                {
                    "MallName": "猫酷体验项目02",
                    "MallId": 2
                }
            ]
        },
        {
            "City": "城市2",
            "Mall": [
                {
                    "MallName": "猫酷体验项目03",
                    "MallId": 3
                },
                {
                    "MallName": "猫酷体验项目04",
                    "MallId": 4
                }
            ]
        }
    ];
    var initEditor = function () {
        if (NaviInstance.editor == null) {
            var container = document.getElementById("SideBarContent");
            var options = {
                mode: 'code',
                disable_properties: 'true'
            };
            NaviInstance.editor = new JSONEditor(container, options);
        }
    };
    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    function getCurPageItem() {
        return Edit.getCurPageItem();
    }
    var reflashLeft = function () {
        Edit.reflashLeft();
    };

    var editPageItem = function () {
        isUpdateSysRes = false;

        var navi = this.Data;

        //清空原状态
        if ($("#HasSideBar").is(":checked")) {
            $("#HasSideBar").trigger("click")
        }
        $("#btnEditSideBar").hide();
        $("#divNaviLeftStyle [name=NaviLeftStyle][value=0]").trigger("click");
        $.uniform.update($("#divNaviLeftStyle [name=NaviLeftStyle]:checked").attr("checked", false));
        $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign]:checked").attr("checked", false));
        GoodPhoto.setPhotoValue($("#goodphoto_NaviLeftPhoto"), null);
        $("#NaviLeftText").val("");
        $("#divNaviRightStyle [name=NaviRightStyle][value=0]").trigger("click")
        $.uniform.update($("#divNaviRightStyle [name=NaviRightStyle]:checked").attr("checked", false));
        $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").attr("checked", false));
        GoodPhoto.setPhotoValue($("#goodphoto_NaviRightPhoto"), null);
        if (!(navi.NaviRightStyle >= 0 && navi.NaviRightStyle == 1)) {//有右侧功能且选了自定义功能时才设置值，否则清空
            $("#divSysfunc_NaviRightPhoto .sysfunction").emptyCommonSysfunction();
        }
        if ($("#IsNaviFloat").is(":checked")) {
            $("#IsNaviFloat").trigger("click")
        }
        //$("#SideBarContent").val(navi.SideBarContent);
        initEditor();
        NaviInstance.editor.set([]);
        if (navi.SideBar==3 && navi.SideBarContent != "" && navi.SideBarContent != null) {
            var initialJson = JSON.parse(navi.SideBarContent);
            NaviInstance.editor.set(initialJson);
        }
        
        //展现
        //有没有侧边栏,默认没有
        if (navi.HasSideBar == true) {
            $("#HasSideBar").trigger("click")
        }
        //左侧功能
        if (navi.NaviLeftStyle >= 0) {//有值
            $("#divNaviLeftStyle [name=NaviLeftStyle][value=" + navi.NaviLeftStyle + "]").trigger("click");
            $.uniform.update($("#divNaviLeftStyle [name=NaviLeftStyle][value=" + navi.NaviLeftStyle + "]").attr("checked", true));

            if (navi.NaviLeftStyle == 1) {
                if (navi.NaviLeftAlign) {
                    $("#divNaviLeftAlign [name=NaviLeftAlign][value=" + navi.NaviLeftAlign + "]").trigger("click");
                    $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=" + navi.NaviLeftAlign + "]").attr("checked", true));
                }
                GoodPhoto.setPhotoValue($("#goodphoto_NaviLeftPhoto"), { Photo: navi.NaviLeftPhoto });

                if (navi.NaviLeftText) {
                    $("#NaviLeftText").val(navi.NaviLeftText);
                }
            }
        }

        //右侧功能
        if (navi.NaviRightStyle >= 0) {//有值
            $("#divNaviRightStyle [name=NaviRightStyle][value=" + navi.NaviRightStyle + "]").trigger("click")
            $.uniform.update($("#divNaviRightStyle [name=NaviRightStyle][value=" + navi.NaviRightStyle + "]").attr("checked", true));
            if (navi.NaviRightStyle == 2 && navi.NaviRightCustomerButton > 0) {//常用功能
                $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton][value=" + navi.NaviRightCustomerButton + "]").attr("checked", true));
            }
            else if (navi.NaviRightStyle == 1) {//自定义功能 有图片
                GoodPhoto.setPhotoValue($("#goodphoto_NaviRightPhoto"), { Photo: navi.NaviRightPhoto });
                $("#divSysfunc_NaviRightPhoto .sysfunction").setCommonSysfunction(0, navi.SysfunctionRes, navi.SysfunctionResID);
            }
            else if (navi.SideBar == 4) {
                //navi.MallIDList 
            }
        }

        if (navi.IsNaviFloat == true) {
            $("#IsNaviFloat").trigger("click")
        }

        isUpdateSysRes = true;
    }

    var valid = function () {
        return valid_Navi(this.Data) && valid_SideBar(this.Data);
    }

    //验证-导航条(此处不包括验证侧边栏)
    var valid_Navi = function (pageItem) {
        var navi = pageItem;
        if (navi == null) {
            return true;
        }

        var tips = "";
        //左侧功能
        if (!navi.NaviLeftStyle && navi.NaviLeftStyle != 0) {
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
            var _PlatForm = $("#platForm").val();
            if (_PlatForm == 2 && sysfuncRes && sysfuncRes.success && sysfuncRes.CmsType == 2 && MpTools.isQQUrl(sysfuncRes.Url)) {
                var exMsg = "不支持qq.com域名！";
                tips = "导航自定义按钮：无效的Url，" + exMsg + "请检查";
            }
        }

        if (tips) {
            App.showTips(tips);
            Edit.editFunction(null, navi._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }

    //验证-侧边栏
    var valid_SideBar = function (pageItem) {
        var navi = pageItem;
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

    //初始化图片上传控件
    var handlePhoto = function () {
        //NaviLeftPhoto
        GoodPhoto.init($("#goodphoto_NaviLeftPhoto"), "NaviLeftPhoto", {
            whType: 3,
            width: 0,
            height: 50,
            mb: 0.8,
            sugWidth: 50,
            sugHeight: 50
        }, function (resJSON) {
            chgNaviLeftPhoto(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgNaviLeftPhoto("");
        }, null, "请上传高50PX的图片");

        //NaviRightPhoto
        GoodPhoto.init($("#goodphoto_NaviRightPhoto"), "NaviRightPhoto", {
            whType: 3,
            width: 0,
            height: 50,
            mb: 0.8,
            sugWidth: 50,
            sugHeight: 50
        }, function (resJSON) {
            chgNaviRightPhoto(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgNaviRightPhoto("");
        }, null, "请上传高50PX的图片");

        //SideBarTopPhoto
        GoodPhoto.init($("#goodphoto_SideBarTopPhoto"), "SideBarTopPhoto", {
            whType: 11,
            width: 280,
            height: 180,
            mb: 0.8
        }, function (resJSON) {
            $(".dd-LeftMenu .log_pic img").attr("src", GoodPhoto.getPhotoSrc($("#goodphoto_SideBarTopPhoto")));
            var navi = getCurPageItem();
            navi.tmpSideBarTopPhoto = App.img_folder + "/" + resJSON.filePath;
        }, function () {
            $(".dd-LeftMenu .log_pic img").attr("src", App.FullDefaultSrc);
            var navi = getCurPageItem();
            navi.tmpSideBarTopPhoto = "";
        });

        //SideBarOpenIcon
        GoodPhoto.init($("#goodphoto_SideBarOpenIcon"), "SideBarOpenIcon", {
            whType: 11,
            width: 54,
            height: 54,
            mb: 1,
            sugWidth: 48,
            sugHeight: 48
        });

        //SideBarCloseIcon
        GoodPhoto.init($("#goodphoto_SideBarCloseIcon"), "SideBarCloseIcon", {
            whType: 11,
            width: 54,
            height: 54,
            mb: 1,
            sugWidth: 48,
            sugHeight: 48
        });
    }

    var handle = function () {
        $("#btnSampleCode").click(function () {
            NaviInstance.editor.set(SampleCode);
        });
        //图片控件处理
        handlePhoto();
        //$("#divSideBar .s-tit").html("项目列表数据编辑");
        //事件绑定
        $("#btnEditSideBar").click(function () {
            Edit.setSideBarEditingState(true)
            Edit.showAreaByStep(100, 5);
            $(".posfix-top").hide();
        });

        //左侧功能
        $("#HasSideBar").change(function () {
            var hasSideBar = $("#HasSideBar").is(":checked");
            if (hasSideBar) {
                $("#btnEditSideBar").show();
            }
            else {
                $("#btnEditSideBar").hide();
            }
            if (hasSideBar && $("#divNaviLeftAlign [name=NaviLeftAlign]:checked").val() != 2) {
                //左侧 选中居中
                MpTools.selectRadio("NaviLeftAlign", 2, true);
            }
            $.uniform.update($("#divNaviLeftAlign [name=NaviLeftAlign][value=1]").attr("disabled", hasSideBar));

            if (getIsChangeCurData()) {
                var navi = getCurPageItem();
                navi.HasSideBar = hasSideBar;
                navi.SideBar = 1;
                navi.SideBarButtonStyle = 1;

                //开启侧边栏时用模板2中的侧边栏样式
                var templateNavi = Edit.getTemplateNavi(2);
                navi.SideBarButtonList = templateNavi.SideBarButtonList;
                navi.tmpSideBarButtonList = $.extend(true, [], navi.SideBarButtonList);//迭代克隆

                reflashLeft();
            }
        });

        $("#divNaviLeftStyle").change(function () {
            $("#graphicTemplate").hide();
            if ($("#divNaviLeftStyle [name=NaviLeftStyle]:checked").val() == 1) {
                $("#graphicTemplate").show();
            }

            if (getIsChangeCurData()) {
                var navi = getCurPageItem();
                navi.NaviLeftStyle = $("#divNaviLeftStyle [name=NaviLeftStyle]:checked").val();

                if (navi.HasSideBar && navi.NaviLeftStyle == 1) {//有侧边栏，选居中，居左变灰
                    navi.NaviLeftAlign = 2;
                }
                else {
                    navi.NaviLeftAlign = 1;
                    navi.NaviLeftPhoto = "";
                    navi.NaviLeftText = "";
                    GoodPhoto.setPhotoValue($("#goodphoto_NaviLeftPhoto"), { Photo: navi.NaviLeftPhoto });
                    $("#NaviLeftText").val("");
                }

                MpTools.selectRadio("NaviLeftAlign", navi.NaviLeftAlign);

                reflashLeft();
            }
        });

        $("#divNaviLeftAlign").change(function () {
            if (getIsChangeCurData()) {
                var navi = getCurPageItem();
                navi.NaviLeftAlign = $("#divNaviLeftAlign [name=NaviLeftAlign]:checked").val();

                reflashLeft();
            }
        });

        $("#NaviLeftText").keyup(function () {
            if (getIsChangeCurData()) {
                var navi = getCurPageItem();
                navi.NaviLeftText = $("#NaviLeftText").val();

                reflashLeft();
            }
        });

        //右侧功能
        $("#divNaviRightStyle").change(function () {
            $("#commonUseTemplate").hide();
            $("#customizeTemplate").hide();
            var navi = getCurPageItem();
            var naviRightStyle = $("#divNaviRightStyle [name=NaviRightStyle]:checked").val();
            if (naviRightStyle == 2) {//功能按钮
                $("#commonUseTemplate").show();
            }
            if (naviRightStyle == 1) {//图片自定义按钮
                $("#customizeTemplate").show();

            }
            var _PlatForm = $("#platForm").val();
            var _PageType = $("#pageType").val();
            //if (_PageType == 1 && _PlatForm == 11)
            //if (_PageType == 1)
                $("#customizeTemplate .mc-sysfunction-cmstype-miniprogram").show();

            if (getIsChangeCurData()) {

                navi.NaviRightStyle = naviRightStyle;

                if (navi.NaviRightStyle != 2) {
                    navi.NaviRightCustomerButton = 0;
                    $.uniform.update($("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").attr("checked", false));
                }
                else {//选中功能按钮时，自动选扫一扫
                    navi.NaviRightCustomerButton = 1;
                    MpTools.selectRadio("NaviRightCustomerButton", 1);
                }


                if (navi.NaviRightStyle != 1) {
                    navi.NaviRightPhoto = "";
                    MpTools.setPhotoVal("NaviRightPhoto", navi.NaviRightPhoto);

                    $("#divSysfunc_NaviRightPhoto .sysfunction").emptyCommonSysfunction();
                    navi.SysfunctionResID = 0;//清空系统功能
                }

                reflashLeft();
            }
        });

        $("#divNaviRightCustomerButton").change(function () {
            if (getIsChangeCurData()) {
                var navi = getCurPageItem();
                navi.NaviRightCustomerButton = $("#divNaviRightCustomerButton [name=NaviRightCustomerButton]:checked").val();

                reflashLeft();
            }
        });

        //导航悬浮
        $("#IsNaviFloat").change(function () {
            var navi = getCurPageItem();
            if (getIsChangeCurData()) {
                navi.IsNaviFloat = $("#IsNaviFloat").is(":checked");

                //如果是悬浮，开启导航悬浮效果
                reflashLeft();
            }

        });

        //侧边栏样式
        $("#divSideBar .radio-list").change(function () {
           
            var navi = getCurPageItem();
            var sideBar = $("#divSideBar [name=SideBar]:checked").val();
            navi.tmpSideBar = sideBar;
            $("#divSideBar  .style-tit").html("侧边栏内容编辑");
            if (sideBar == 2) {
                $("#divSideBar .row:gt(0)").show();
                $("#goodphoto_SideBarTopPhoto").closest(".row").hide();
                $("#SideBarContent").closest(".row").hide();
                $("#Style4SearchMallDiv").closest(".row").hide();
                $("#IsVertical").closest(".row").show();

                if (getIsChangeCurData()) {
                    //竖向导航
                    if (!$("#IsVertical").is(":checked")) {
                        $("#IsVertical").trigger("click");
                    }
                }
                showSideBarMenuIcon();

                //显示第二种侧边栏
                $(".dd-LeftMenu").hide();
                $(".dd-LeftMenu1").show();

                //清除顶部图片
                GoodPhoto.setPhotoValue($("#goodphoto_SideBarTopPhoto"), null);
            }
            else if (sideBar == 1) {
                $("#divSideBar .row:gt(0)").show();
                $("#goodphoto_SideBarTopPhoto").closest(".row").show();
                $("#IsVertical").closest(".row").hide();
                $("#SideBarContent").closest(".row").hide();
                $("#Style4SearchMallDiv").closest(".row").hide();
                if (getIsChangeCurData()) {
                    //竖向导航
                    if ($("#IsVertical").is(":checked")) {
                        $("#IsVertical").trigger("click");
                    }
                }
                showSideBarMenuIcon();

                //显示第一种侧边栏
                $(".dd-LeftMenu").show();
                $(".dd-LeftMenu1").hide();
            }
            else if (sideBar == 3) {

                //if ($("#IsVertical").is(":checked")) {
                //    $("#IsVertical").trigger("click");
                //}
                //$.uniform.update($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").attr("checked", false));
                //$("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon][value=0]").trigger("click");
                //$.uniform.update($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon][value=0]").attr("checked", true));

                //$("#divSideBar .style-tit").html("项目列表数据编辑");
                //$("#divSideBar .row:gt(0)").hide();
                //$("#SideBarContent").closest(".row").show();
                //$("#Style4SearchMallDiv").closest(".row").hide();


                $("#divSideBar .row:gt(0)").show();
                $("#goodphoto_SideBarTopPhoto").closest(".row").hide();
                $("#btnAddFuncItem_SideBar").closest(".row").hide();
                $("#divSideBarButtonStyle").closest(".row").hide();
                $("#IsVertical").closest(".row").hide();
                $("#Style4SearchMallDiv").closest(".row").hide();
                $("#SideBarContent").closest(".row").show();
                if (getIsChangeCurData()) {
                    //竖向导航
                    if ($("#IsVertical").is(":checked")) {
                        $("#IsVertical").trigger("click");
                    }
                }
                showSideBarMenuIcon();
                //显示第一种侧边栏
                $(".dd-LeftMenu").show();
                $(".dd-LeftMenu1").hide();

            }
            else if (sideBar == 4) {

                //if ($("#IsVertical").is(":checked")) {
                //    $("#IsVertical").trigger("click");
                //}
                //$.uniform.update($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").attr("checked", false));
                //$("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon][value=0]").trigger("click");
                //$.uniform.update($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon][value=0]").attr("checked", true));

                //// 新增样式
                //$("#divSideBar .style-tit").html("项目列表数据编辑");
                //$("#divSideBar .row:gt(0)").hide();
                //$("#SideBarContent").closest(".row").hide();
                //$("#Style4SearchMallDiv").closest(".row").show();


                $("#divSideBar .row:gt(0)").show();
                $("#goodphoto_SideBarTopPhoto").closest(".row").hide();
                $("#btnAddFuncItem_SideBar").closest(".row").hide();
                $("#divSideBarButtonStyle").closest(".row").hide();
                $("#IsVertical").closest(".row").hide();
                $("#SideBarContent").closest(".row").hide();
                $("#Style4SearchMallDiv").closest(".row").show();
                if (getIsChangeCurData()) {
                    //竖向导航
                    if ($("#IsVertical").is(":checked")) {
                        $("#IsVertical").trigger("click");
                    }
                }
                showSideBarMenuIcon();


                ///加载项目数据????????
                //if (navi.SideBar != "4") {
                doLoadSelMallDiv(navi.MallIDList);
                //}
            }
            $("#divSideBarTopStyle").closest(".row").hide();

            reflashLeft();
            $(".dd-LeftMenu .log_pic img").attr("src", GoodPhoto.getPhotoSrc($("#goodphoto_SideBarTopPhoto")));
        });

        //竖向导航
        $("#IsVertical").change(function () {
            showSideBarMenuIcon();
            reflashLeft();
        });

        //菜单图标
        $("#divIsCustomerSideBarMenuIcon").change(function () {
            showSideBarMenuIcon();

            reflashLeft();
            $(".dd-LeftMenu .log_pic img").attr("src", GoodPhoto.getPhotoSrc($("#goodphoto_SideBarTopPhoto")));
        });

        //顶部功能（暂时只有图片，没有用户头像/登录）
        $("#divSideBarTopStyle").change(function () {
            if ($("#divSideBarTopStyle [name=SideBarTopStyle]:checked").val() == 2) {
                $("#goodphoto_SideBarTopPhoto").closest(".row").show();
            }
            else {
                $("#goodphoto_SideBarTopPhoto").closest(".row").hide();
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

            reflashLeft();
            $(".dd-LeftMenu .log_pic img").attr("src", GoodPhoto.getPhotoSrc($("#goodphoto_SideBarTopPhoto")));
        });
        $("#contentHelpMsg").mouseover(function () {
            $("#tipsContentDiv").css("display", "block");
        }).mouseout(function () {
            $("#tipsContentDiv").css("display", "none");
        });
    }
        

    ///生成侧边栏选择项目Div
    var doLoadSelMallDiv=function(mallIdList) {
        var rqData = {
            mallID: Tools.GetParam("MallID"),
            id: $("#ID").val(),
            mallIdList: mallIdList
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/PageV2/MallShow",
            success: function (res) {
                $("#Style4SearchMallDiv").html(res);
            },
            error: function (res) {

            },
        });
    }

    ///// 加载展示选择项目
    ///// mallList 加载所有有效项目
    ///// selMallList 此模板已选择项目
    ///// 
    //var loadSelMallList = function (mallList, selMallList) {

    //}

    //设置导航左侧右侧黑图或白图,black:true|黑，false|白。
    var blackOrWhiteNaviImg = function (black, naviRightCustomerButton) {
        var img, src;
        //左上角侧边栏
        img = black ? "/a/mp/assets/img/picks/navigator-sidebar-corner2x.png" : "/a/mp/assets/img/picks/navigator-sidebar-corner-white.png";
        src = $(".posfix-top .indexTop-left img").attr("src", img);

        //右扫一扫
        if (naviRightCustomerButton == 1) {
            img = black ? "/a/mp/assets/img/picks/navigator-right-scan.png" : "/a/mp/assets/img/picks/navigator-right-scan-white.png";
            src = $(".posfix-top .indexTop-right img").attr("src", img);
        }
        //右个人中心
        if (naviRightCustomerButton == 2) {
            img = black ? "/a/mp/assets/img/picks/navigator-right-mine.png" : "/a/mp/assets/img/picks/navigator-right-mine-white.png";
            src = $(".posfix-top .indexTop-right img").attr("src", img);
        }
    }

    //编辑侧边栏
    var editSideBar = function () {
        Edit.setIsChangeCurData(false);
        $("#btnSideBarCancel").show();
        $("#btnSideBarConfirm").show();
        $("#divSideBar").show();

        var navi = this.Data;
        //清空原状态
        if ($("#IsVertical").is(":checked")) {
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
        //MpTools.setPhotoVal("SideBarOpenIcon", navi.SideBarOpenIcon);
        //MpTools.setPhotoVal("SideBarCloseIcon", navi.SideBarCloseIcon);

        GoodPhoto.setPhotoValue($("#goodphoto_SideBarOpenIcon"), { Photo: navi.SideBarOpenIcon });
        GoodPhoto.setPhotoValue($("#goodphoto_SideBarCloseIcon"), { Photo: navi.SideBarCloseIcon });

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

        //顶部图片
        GoodPhoto.setPhotoValue($("#goodphoto_SideBarTopPhoto"), { Photo: navi.SideBarTopPhoto });
        //// 给mallList赋值???
        //if (navi.SideBar==4 && navi.MallIDList != "" && navi.MallIDList != null) {
        //    var mallSelCheckArr = navi.MallIDList.split(',');
        //    $("#spSelectedMall").html(mallSelCheckArr.length);
        //    $("#hidSelMallCount").html(mallSelCheckArr.length);
        //    for (var i = 0; i < mallSelCheckArr.length; i++) {
        //        $(".SelectedCss" + mallSelCheckArr[i]).addClass("ShowMallLiMenuCheck");
        //    }
        //}

        //列表项
        Edit.reflashFuncItems();

        Edit.setIsChangeCurData(true);
    }

    //侧边栏确定按钮
    var confirmSideBar = function () {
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
        var isVertical = (sideBar == 2 && $("#IsVertical").is(":checked"));
        var isCustomerSideBarMenuIcon = $("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").val() == 1;
        var sideBarOpenIcon = GoodPhoto.getPhotoValue($("#goodphoto_SideBarOpenIcon"));
        var sideBarCloseIcon = GoodPhoto.getPhotoValue($("#goodphoto_SideBarCloseIcon"));
        var sideBarTopPhoto = GoodPhoto.getPhotoValue($("#goodphoto_SideBarTopPhoto"));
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

        var sideBarContent = "[]";
        var buttonStyle = $("#divSideBar [name=SideBar]:checked").val();
        if (parseInt(buttonStyle) == 3) {
            try {
                var editor_val = NaviInstance.editor.get();
                sideBarContent = JSON.stringify(editor_val);
            } catch (e) {
                App.showTips("内容格式不正确");
                return false;
            }
        } 
        //需要验证内容的格式
       
        if (parseInt(buttonStyle) == 3 && !isJsonstring(sideBarContent)) {
            App.showTips("内容格式不正确");
            return false;
        }



        //保存
        var navi = getCurPageItem();
        navi.SideBar = sideBar;
        navi.tmpSideBar = navi.SideBar;
        navi.IsVertical = isVertical;
        navi.IsCustomerSideBarMenuIcon = isCustomerSideBarMenuIcon;
        navi.SideBarOpenIcon = sideBarOpenIcon;
        navi.SideBarCloseIcon = sideBarCloseIcon;
        navi.SideBarTopStyle = $("#divSideBarTopStyle [name=SideBarTopStyle]:checked").val();
        navi.SideBarTopPhoto = sideBarTopPhoto;
        navi.SideBarButtonStyle = $("#divSideBarButtonStyle [name=SideBarButtonStyle]:checked").val();
        navi.SideBarButtonList = $.extend(true, [], navi.tmpSideBarButtonList);//迭代克隆
        navi.SideBarContent = sideBarContent;
        navi.MallIDList = Edit.GetSelectedMallList();
        navi.HasSideBar = $("#HasSideBar").is(":checked");
        //跳转
        Edit.setSideBarEditingState(false)
        Edit.showAreaByStep(2, 5);
    }
    var isJsonstring = function (str) {
        try {
            JSON.parse(str);
            return true
        } catch (err) {
            return false;
        }
    }
    //侧边栏取消按钮
    var cancelSideBar = function () {
        var navi = getCurPageItem();
        navi.tmpSideBarButtonList = $.extend(true, [], navi.SideBarButtonList);//迭代克隆
        navi.tmpSideBar = navi.SideBar;

        //跳转
        Edit.setSideBarEditingState(false)
        Edit.showAreaByStep(2, 5);
    }

    //显示默认图标
    var showSideBarMenuIcon = function () {
        $("#divSideBarMenuDefaultIcon").hide();
        $("#goodphoto_SideBarOpenIcon").closest(".row").hide();
        $("#goodphoto_SideBarCloseIcon").closest(".row").hide();

        var sideBar = $("#divSideBar [name=SideBar]:checked").val();
        var isVertical = $("#IsVertical").is(":checked");
        var isCustomer = ($("#divIsCustomerSideBarMenuIcon [name=IsCustomerSideBarMenuIcon]:checked").val() == 1);//true自定义,false默认
        if (isCustomer) {
            $("#goodphoto_SideBarOpenIcon").closest(".row").show();
            $("#lblOpenIcon").text("打开/关闭菜单：");
            if (sideBar == 2) {
                $("#lblOpenIcon").text("打开菜单：");
                $("#goodphoto_SideBarCloseIcon").closest(".row").show();
            }
        }
        else {//默认图标
            //清除自定义图片
            GoodPhoto.setPhotoValue($("#goodphoto_SideBarOpenIcon"), null);
            GoodPhoto.setPhotoValue($("#goodphoto_SideBarCloseIcon"), null);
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
            } else if (sideBar == 3 || sideBar == 4) {
                $("#divSideBarMenuDefaultIcon .defaulticon1").show();
                $("#divSideBarMenuDefaultIcon .defaulticon2").hide();
                $("#divSideBarMenuDefaultIcon .defaulticon2ex").hide();
            }
        }
    }

    //改左侧功能图片
    var chgNaviLeftPhoto = function (photo) {
        var navi = getCurPageItem();
        navi.NaviLeftPhoto = photo;

        reflashLeft();
    }

    //改右侧功能图片
    var chgNaviRightPhoto = function (photo) {
        var navi = getCurPageItem();
        navi.NaviRightPhoto = photo;

        reflashLeft();
    }

    //改右侧系统功能
    var chgNaviRightSysRes = function () {
        var navi = this.Data;
        navi.SysfunctionRes = $("#divSysfunc_NaviRightPhoto .sysfunction").getSysfunctionResult();
        var urlObj = $("#divSysfunc_NaviRightPhoto .sysfunction").getSysfunctionByObj(navi.SysfunctionRes);
        if (navi.SysfunctionRes.CmsType == 0) {
            navi.SysfunctionResID = 0;
        }
        navi.Url = urlObj.Url || "";
        navi.TarOption = urlObj.TarOption || "";
    }

    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;
    this.blackOrWhiteNaviImg = blackOrWhiteNaviImg;
    this.editSideBar = editSideBar;
    this.confirmSideBar = confirmSideBar;
    this.cancelSideBar = cancelSideBar;
    this.chgNaviRightSysRes = chgNaviRightSysRes;
}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    Navi.prototype = new Super();
})();

var NaviInstance = new Navi();
