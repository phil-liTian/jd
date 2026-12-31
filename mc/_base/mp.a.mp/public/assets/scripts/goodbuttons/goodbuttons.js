/***
* 好按钮列表
* 模型：actoin>>_buttons>>show(_buttons); edit(id)>>getButton by id>>modal(button)
* button的ID用于关联控件数据与源数据，从1开始:add时-1,新ID=_buttons.length; 根据控件上的ID在_buttons中查找
***/
var GoodButtons = function () {
    var templates = {
        main: null,
        item: null,
        modal: null
    };

    var templateUrls = {
        main: "/a/mp/assets/scripts/goodbuttons/goodbuttons_template.html",
        item: "/a/mp/assets/scripts/goodbuttons/goodbuttons_item_template.html",
        modal: "/a/mp/assets/scripts/goodbuttons/goodbuttons_modal_template.html",
    };
    
    var _buttons = [];
    var classEnum = {
        id: ".goodbuttons-id",
        title: ".goodbuttons-title",
        photo: ".goodbuttons-photo",
        resDesc: ".goodbuttons-resDesc",

        buttonOk: ".goodbuttons-button-ok",
        buttonAdd: ".goodbuttons-button-add",
        buttonEdit: ".goodbuttons-button-edit",
        buttonDel: ".goodbuttons-button-del",
        buttonUp: ".goodbuttons-button-up",
        buttonDown: ".goodbuttons-button-down",

    };

    var modalObj;
    var modalChildren;

    var loadTemplate = function (url) {
        var template;
        $.ajax({
            type: "GET",
            async: false,
            url: url,
            success: function (res) {
                template = res;
            },
            error: function (res) {
                console.warn('GoodButtons.init 操作失败，请稍后重试！');
            }
        });

        return template;
    }
    var loadTemplates = function (name) {
        var versionTail = "?v=" + Math.random();
        //已加载过模板，则不需再次加载
        if (!templates.main) {
            templates.main = loadTemplate(templateUrls.main + versionTail);
        }
        if (!templates.item) {
            templates.item = loadTemplate(templateUrls.item + versionTail);
        }
        if (!templates.modal) {
            templates.modal = loadTemplate(templateUrls.modal + versionTail);
        }
    }



    var getModalImgName = function (name) {
        return "goodbuttons-modal-" + name + "-photo";
    }

    var initModalObj = function (name) {
        //一个按钮列表对应一个modal
        $("body").append(templates.modal);

        var modalId = "goodbuttons-modal-" + name;
        $("#goodbuttons-modal-tmp").attr("id", modalId);
        modalObj = $("#" + modalId);

        modalChildren = {
            id: modalObj.find(classEnum.id),
            title: modalObj.find(classEnum.title),
            photo: modalObj.find(classEnum.photo),
            sysfunction: modalObj.find(".sysfunction"),
        };
    }

    var init = function (container, name, config) {
        loadTemplates(name);

        container.html(templates.main);

        initModalObj(name);
        var imgName = getModalImgName(name);
        GoodPhoto.init(modalChildren.photo, imgName, config.pattern)

        //handle event

        //add
        container.find(classEnum.buttonAdd).live("click", function () {
            modalChildren.id.val(-1);
            modalChildren.title.val("")
            modalChildren.sysfunction.emptyCommonSysfunction();
            GoodPhoto.setPhotoValue(modalChildren.photo, null);
            modalObj.modal("show");
        });

        //edit
        container.find(classEnum.buttonEdit).live("click", function () {
            var id = $(this).closest("tr").find(classEnum.id).text();
            var button = getButtonById(id);

            modalChildren.id.val(button.ID);
            modalChildren.title.val(button.Title)
            modalChildren.sysfunction.setCommonSysfunction(0, button.SysfunctionRes, button.SysfunctionResID);
            GoodPhoto.setPhotoValue(modalChildren.photo, button);
            modalObj.modal("show");
        });

        //del
        container.find(classEnum.buttonDel).live("click", function () {
            var id = $(this).closest("tr").find(classEnum.id).text();
            var index = getButtonIndex(id);
            if (config.delCallback) {
                config.delCallback(index);
            }

            _buttons.splice(index, 1);
            show(container);
        });

        //up
        container.find(classEnum.buttonUp).live("click", function () {
            var id = $(this).closest("tr").find(classEnum.id).text();
            var index = getButtonIndex(id);
            var isOK = GoodButtonUtil.moveUpItem(_buttons, index);
            if (isOK) {
                if (config.upCallback) {
                    config.upCallback(index);
                }
                show(container);
            }
        });

        //down
        container.find(classEnum.buttonDown).live("click", function () {
            var id = $(this).closest("tr").find(classEnum.id).text();
            var index = getButtonIndex(id);
            var isOK = GoodButtonUtil.moveDownItem(_buttons, index);
            if (isOK) {
                if (config.downCallback) {
                    config.downCallback(index);
                }
                show(container);
            }
        });

        //edit ok
        modalObj.find(classEnum.buttonOk).live("click", function () {
            //get data
            var sysfunctionRes = modalChildren.sysfunction.getSysfunctionResult();
            var photoValExt = GoodPhoto.getPhotoValueExt(modalChildren.photo)
            var button = {
                ID: modalChildren.id.val(),
                Title: modalChildren.title.val(),
                Photo: photoValExt.Photo,
                PhotoWidth: photoValExt.PhotoWidth,
                PhotoHeight: photoValExt.PhotoHeight,
                SysfunctionRes: sysfunctionRes,
                SysfunctionResID: sysfunctionRes.ID,
                ResDesc: sysfunctionRes.ResDesc
            };

            //valid
            if (config.validCallback) {
                var err = config.validCallback(button);
                if (err) {
                    App.showTips(err);
                    return;
                }
            }

            var isEdit = (button.ID >= 0);
            if (!isEdit) {//添加
                button.ID = _buttons.length + 1;
            }
            config.updateCallback(button, isEdit);

            if (isEdit) {
                setButton(button);
            }
            else {
                addButton(button);
            }
            show(container);

            modalObj.modal("hide");
        });

    };

    var setButtons = function (container,buttons) {
        _buttons = buttons;
        if (!_buttons) {
            _buttons = [];
        }
        for(var i in _buttons){
            _buttons[i].Index = i;
        }

        show(container);
    };
    var getButtons = function (container) {
        return _buttons;
    };
    var getButtonById = function (id) {
        for (var i in _buttons) {
            if (_buttons[i].ID == id) {
                return _buttons[i];
            }
        }
        return null;
    }
    var getButtonIndex = function (id) {
        var index = -1;
        for (var i in _buttons) {
            if (_buttons[i].ID == id) {
                index = i;
                break;
            }
        }
        return index;
    }
    var addButton = function (button) {
        _buttons.push(button);
    }
    var setButton = function (button) {
        var index = getButtonIndex(button.ID);
        if (index < 0) {
            return;
        }

        _buttons.splice(index, 1, button);
    }

    //显示列表
    var show = function (container) {
        container.find("table tbody").empty();

        $(_buttons).each(function (index, button) {
            if (button.ResDesc == undefined) {
                button.ResDesc = "";
            }

            var div = $("<div></div>");
            div.html(templates.item);
            var tr = div.find("tr");

            showTRow(tr, button);
            var html = div.html();
            container.find("table tbody").append(html);
        });

        container.find("tr:eq(1) " + classEnum.buttonUp).attr("disabled", true);//第一行不允许上移
        container.find("tr:last " + classEnum.buttonDown).attr("disabled", true);//最后一行不允许下移
    }

    var showTRow = function ($tr, button) {
        var contentx = button.ResDesc.length <= 16 ? button.ResDesc : (button.ResDesc.substring(0, 16) + "...");
        var photoSrc = GoodPhoto.getPhotoSrcByVal(button.Photo)
        $tr.find(classEnum.id).text(button.ID);
        $tr.find(classEnum.title).text(button.Title);//标题
        $tr.find(classEnum.photo).attr("src", photoSrc);//图片
        $tr.find(classEnum.resDesc).text(contentx);
        $tr.find(classEnum.resDesc).attr("title", button.ResDesc);//tooltip
    }


    return {
        init: init,
        setButtons: setButtons,
        getButtons: getButtons,
        show: show,

    };
}();

var GoodButtonUtil = {
    //在列表中上移
    moveUpItem: function (list, itemIndex) {
        return this.moveItem(list, itemIndex, -1);
    },
    //在列表中下移
    moveDownItem: function (list, itemIndex) {
        return this.moveItem(list, itemIndex, 1);
    },

    //在列表中上下移动选项，pos|1:下移，-1:上移
    moveItem: function (list, itemIndex, pos) {
        itemIndex = parseInt(itemIndex);
        var itemIndex2 = itemIndex + pos;
        if (itemIndex2 < 0 || itemIndex2 >= list.length) {
            return false;
        }

        var item1 = list[itemIndex];
        var item2 = list[itemIndex + pos];

        //交换
        list[itemIndex] = item2;
        list[itemIndex + pos] = item1;

        return true;
    },
};
