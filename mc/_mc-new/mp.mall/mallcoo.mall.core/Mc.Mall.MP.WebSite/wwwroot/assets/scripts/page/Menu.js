//首页菜单(叫VMemnu是因为全局系统菜单已定义Menu对象)
function VMenu(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类

    var _pageAsse;

    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    function getCurPageItem() {
        return Edit.getCurPageItem();
    }
    var reflashLeft = function () {
        Edit.reflashLeft();
    }

    var editPageItem = function () {
        var indexMenu = this.Data || getCurPageItem();

        //展现---
        $.uniform.update($("#divIndexMenuStyle [name=IndexMenuStyle]:checked").attr("checked", false));
        if (indexMenu.IndexMenuStyle) {
            $("#divIndexMenuStyle [name=IndexMenuStyle][value=" + indexMenu.IndexMenuStyle + "]").trigger("click")
            $.uniform.update($("#divIndexMenuStyle [name=IndexMenuStyle][value=" + indexMenu.IndexMenuStyle + "]").attr("checked", true));
        }

        $.uniform.update($("#HasBackgroundPhoto").attr("checked", indexMenu.HasBackgroundPhoto));
        $.uniform.update($("#divFontColor [name=FontColorType]:checked").attr("checked", false));
        $("#goodphoto_MenuBackgroundPhoto").closest(".row").hide();
        $("#divFontColor").closest(".row").hide();
        $("#IndexMenuFontColor").closest(".row").hide();
        $('#IndexMenuFontColor').val("");
        $('.coner-color').css("background-color", $('#IndexMenuFontColor').val());

        GoodPhoto.setPhotoValue($("#goodphoto_MenuTopPhoto"), indexMenu);

        if (indexMenu.HasBackgroundPhoto) {
            $("#goodphoto_MenuBackgroundPhoto").closest(".row").show();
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

        GoodPhoto.setPhotoValue($("#goodphoto_MenuBackgroundPhoto"), {Photo:indexMenu.BgPhoto});

        //设置背景图说明
        setMenuBgTips(indexMenu, true);
        
        //列表项
        Edit.reflashFuncItems();

        showUcMenuAreaEx(indexMenu);//注意在reflashFuncItems之后
    }

    //验证
    var valid = function () {
        var tips = "";
        var pageItem = this.Data;

        //样式
        if (!pageItem.IndexMenuStyle) {
            tips = "请选择功能模块样式";
        }
        //列表项
        if (!pageItem.MenuItemList || pageItem.MenuItemList.length == 0) {
            tips = "功能模块的按钮不能为空，请添加按钮";
        }

        if (pageItem.PageType != 2) {
            if (pageItem.HasBackgroundPhoto && !pageItem.BgPhoto) {
                tips = "请上传按钮背景图片";
            }
        }

        if (tips) {
            App.showTips(tips);
            Edit.editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }

    var handle = function () {
        //初始化图片上传
        if (Edit.getPageType() == 2) {
            var pattern = {
                whType: 2,
                width: 80,
                height: 80,
                mb: 4,
            };
            GoodPhoto.init($("#goodphoto_MenuTopPhoto"), "MenuTopPhoto", pattern, function (resJSON) {
                chgUcMenuTopIcon(App.img_folder + "/" + resJSON.filePath);
            }, function () {
                chgUcMenuTopIcon("");
            });
        }

        //样式
        $("#divIndexMenuStyle").change(function () {
            var rowCount1, rowCount2;
            var pageType = Edit.getPageType();
            var indexMenu = getCurPageItem();
            var val = $("#divIndexMenuStyle [name=IndexMenuStyle]:checked").val();
            if (pageType == 1) {
                if (getIsChangeCurData()) {
                    rowCount1 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
                    indexMenu.IndexMenuStyle = val;
                    rowCount2 = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
                }

                if (getIsChangeCurData() && rowCount2 != rowCount1) {
                    //设置背景图提示语
                    setMenuBgTips(indexMenu);
                }
            }
            else if (pageType == 2) {
                if (getIsChangeCurData()) {
                    chgUcMenuStyle(indexMenu, val);
                }
            }

            reflashLeft();
        });

        //有否背景图
        $("#HasBackgroundPhoto").change(function () {
            var indexMenu = getCurPageItem();
            var isChecked = $("#HasBackgroundPhoto").is(":checked");
            indexMenu.HasBackgroundPhoto = isChecked;
            indexMenu.FontColor = "";
            $.uniform.update($("#divFontColor [name=FontColorType]:checked").attr("checked", false));
            $.uniform.update($("#divFontColor [name=FontColorType][value=0]").attr("checked", true));
            if (isChecked) {
                $("#goodphoto_MenuBackgroundPhoto").closest(".row").show();

                $("#divFontColor").closest(".row").show();
            }
            else {
                chgMenuBgPhoto("");
                $("#goodphoto_MenuBackgroundPhoto").closest(".row").hide();
                GoodPhoto.setPhotoValue($("#goodphoto_MenuBackgroundPhoto"), null);

                chgMenuFontColor("");
                $("#divFontColor").closest(".row").hide();
                $("#IndexMenuFontColor").closest(".row").hide();
                $('#IndexMenuFontColor').val("");
                $('.coner-color').css("background-color", $('#IndexMenuFontColor').val());
            }
            reflashLeft();
        });

        //背景图
        if (Edit.getPageType() == 1) {
            GoodPhoto.init($("#goodphoto_MenuBackgroundPhoto"), "MenuBackgroundPhoto", {
                whType: 1,
                width: 750,
                height: 176,
                mb: 1
            }, function (resJSON) {
                chgMenuBgPhoto(App.img_folder + "/" + resJSON.filePath);
            }, function () {
                chgMenuBgPhoto("");
            });
        }

        //字体颜色
        $('#IndexMenuFontColor').colorpicker({
            format: 'hex'
        });
        $('#IndexMenuFontColor').blur(function () {
            $('.coner-color').css("background-color", $(this).val());
            chgMenuFontColor($(this).val());
        }).click(function () {
            $('.coner-color').css("background-color", $(this).val());
            chgMenuFontColor($(this).val());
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
            chgMenuFontColor($('#IndexMenuFontColor').val());
        });

        $("#ButtonNumPerRow").change(function () {
            if (getIsChangeCurData()) {
                chgButtonNumPerRow($(this).val());
            }
        });

        $("#TopMenuName").keyup(function () {
            if (getIsChangeCurData()) {
                chgTopMenuName($(this).val().trim());
            }
        });


    }

    var showUcMenuAreaEx = function (pageItem) {
        var pageType = Edit.getPageType();
        if (pageType != 2) {
            return;
        }
        var mStyle = pageItem.IndexMenuStyle;
        if (mStyle == 103) {
            $("#ButtonNumPerRow").closest(".row").show();
        }
        else {
            $("#ButtonNumPerRow").closest(".row").hide();
        }
        $("#TopMenuName").val(pageItem.Name);
        $("#ButtonNumPerRow").val(mStyle == 103 ? pageItem.ButtonNumPerRow : 0);

        if (mStyle == 102) {
            $("#goodphoto_MenuTopPhoto").closest(".row").show();
        }
        else {
            $("#goodphoto_MenuTopPhoto").closest(".row").hide();
        }

        //图标列
        var $col = $($("#divFuncItems_IndexMenu th")[1]);
        var $tds = $("#divFuncItems_IndexMenu tbody tr").find("td:eq(1)");
        if (mStyle == 102) {
            $col.hide();
            $tds.hide();
            $("#img_ItemPhoto").closest(".row").hide();
        }
        else {
            $col.show();
            $tds.show();
            $("#img_ItemPhoto").closest(".row").show();
        }
    }

    //计算首页菜单背景图高度
    var getMenuBgHeight = function (pageItem) {
        var height = 0;
        var indexMenu = pageItem;
        if (indexMenu) {
            var rowCount = Math.ceil(indexMenu.MenuItemList.length / indexMenu.IndexMenuStyle);
            height = rowCount > 0 ? 176 * rowCount : 176;
        }
        return height;
    }

    //设置首页菜单背景图上传提示语
    var setMenuBgTips = function (pageItem, noReuploadModel) {
        var bgHeight = getMenuBgHeight(pageItem);
        GoodPhoto.setPattern($("#goodphoto_MenuBackgroundPhoto"), {
            whType: 1,
            width: 750,
            height: bgHeight,
            mb: 1
        }, true);

        if (!noReuploadModel && pageItem.HasBackgroundPhoto) {
            $("#divConfirm_ReupoadPhoto").modal("show");
        }
    }

    //改首页菜单背景图图片
    var chgMenuBgPhoto = function (photo) {
        var indexMenu = getCurPageItem();
        indexMenu.BgPhoto = photo;

        reflashLeft();
    }


    //变更功能-样式
    var chgUcMenuStyle = function (pageItem, val) {
        pageItem.IndexMenuStyle = val;

        reflashLeft();
        editPageItem();
    }

    //修改首页菜单文字颜色
    var chgMenuFontColor = function (photo) {
        var pageItem = getCurPageItem();
        pageItem.FontColor = photo;

        reflashLeft();
    }

    //修改每行按钮个数
    var chgButtonNumPerRow = function (val) {
        var pageItem = getCurPageItem();
        pageItem.ButtonNumPerRow = val;
        reflashLeft();
    }

    var chgTopMenuName = function (val) {
        var pageItem = getCurPageItem();
        pageItem.Name = val;
        reflashLeft();
    }

    var chgUcMenuTopIcon = function (val) {
        var pageItem = getCurPageItem();
        pageItem.Photo = val;
        reflashLeft();
    }

    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

    this.chgMenuBgPhoto = chgMenuBgPhoto;
    this.setMenuBgTips = setMenuBgTips;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    VMenu.prototype = new Super();
})();

var VMenuInstance = new VMenu();
