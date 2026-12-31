//图文模板
function Row(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var curContentIndex = -2;//当前正在编辑的content序号（固定列表和静态列表逻辑不一样），-1|新增，-2|非新增编辑。

    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }

    var _MallID = $("#MallID").val();
    var _ID = $("#ID").val();
    var _PlatForm = $("#platForm").val()
    var _PageType = $("#pageType").val();
    var _CodeIDs = JSON.parse($("#CodeIDs").val());
    //模板图文的模板列表
    var appTempleteList = null;//仅在RowInstance
    var _EjsPageItem = "ejsPageItem";
    //IsDyList 当存在列表时，1为动态列表，0为固定列表
    var getIsDyList = function () {
        return $("#IsDyList").val() == "1";
    };
    var setIsDyList = function (val) {
        $("#IsDyList").val(val);
    };

    //字典：根据配置属性找到相关标签ID或class
    var dict_AttrToEditItem = {
        //整体属性（class）
        "margin-top": ".tmpl-margin-top",
        "margin-left": ".tmpl-margin-left",
        "margin-between": ".tmpl-margin-between",
        "background-color": ".tmpl-background-color",
        //block内容配置项属性(class)
        "font-size": ".tmpl-font-size",
        "color": ".tmpl-color",
        "text-align": ".tmpl-text-align",
        "sub-border": ".tmpl-sub-border",
        "sub-border-radius": ".tmpl-sub-border-radius",

        //block内容配置项
        1: ".tmpl-title",//标题
        2: ".tmpl-subtitle",//副标题
        3: ".tmpl-remark",//备注
        4: ".tmpl-photo",//图片
        5: ".tmpl-sysfunction",//Url
        11: "#Tmpl_StartTime",//时间区间
        12: "#Tmpl_CountDownTime",//倒计时
    };

    function getCurRow() {
        return Edit.getCurPageItem();
    }
    //当前编辑图文
    function getCurBlock() {
        var pageItem = getCurRow();
        return pageItem && pageItem.Blocks ? pageItem.Blocks[0] : null;
    }

    function initData() {
        var appTempleteListString = $("#AppTempleteList").val();
        if (appTempleteListString) {
            RowInstance.appTempleteList = JSON.parse(appTempleteListString);
        }
        $("#AppTempleteList").val("");
    }
    //根据模板ID获取模板
    function getAppTempleteByID(tmplID) {
        var appTemplete = null;
        $(RowInstance.appTempleteList).each(function (index, item) {
            if (item.ID == tmplID) {
                appTemplete = item;
                return;
            }
        });
        ///只有小程序首页
        //if (_PageType == 1 && _PlatForm == 11) {
        //if (_PageType == 1 ) {
            if (noBetween.indexOf(tmplID) == -1) {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "margin-between")) {
                    appTemplete.RowConfig.Attributes.push({
                        Name: "margin-between", Value: "10px"
                    });
                }
                if (IsRepeat(appTemplete.RowConfig.Attributes, "margin-between")) {
                    for (var i = 0; i < appTemplete.RowConfig.Attributes.length; i++) {
                        var attr = appTemplete.RowConfig.Attributes[i];
                        if (attr.Name == "margin-between") {
                            attr.Value = "10px";
                        }
                    }
                }
            } else {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "margin-between")) {
                    appTemplete.RowConfig.Attributes.push({
                        Name: "margin-between", Value: "0px"
                    });
                } else {
                    for (var i = 0; i < appTemplete.RowConfig.Attributes.length; i++) {
                        var attr = appTemplete.RowConfig.Attributes[i];
                        if (attr.Name == "margin-between") {
                            attr.Value = "0px";
                        }
                    }
                }
            }
            if (noSilde.indexOf(tmplID) == -1) {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "padding-left")) {
                    appTemplete.RowConfig.Attributes.push({ Name: "padding-left", Value: "16px" });
                    appTemplete.RowConfig.Attributes.push({ Name: "padding-right", Value: "16px" });
                }

            } else {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "padding-left")) {
                    appTemplete.RowConfig.Attributes.push({ Name: "padding-left", Value: "11px" });
                    appTemplete.RowConfig.Attributes.push({ Name: "padding-right", Value: "11px" });
                } else {
                    for (var i = 0; i < appTemplete.RowConfig.Attributes.length; i++) {
                        var attr = appTemplete.RowConfig.Attributes[i];
                        if (tmplID == 122) {
                            if (attr.Name == "padding-left") {
                                attr.Value = "0px";
                            }
                            else if (attr.Name == "padding-right") {
                                attr.Value = "0px";
                            }
                        } else {
                            if (attr.Name == "padding-left") {
                                attr.Value = "11px";
                            }
                            else if (attr.Name == "padding-right") {
                                attr.Value = "11px";
                            }
                        }
                    }
                }
            }
            if (noBorderR.indexOf(tmplID) == -1) {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "sub-border-radius")) {
                    appTemplete.RowConfig.Attributes.push({
                        Name: "sub-border-radius", Value: "12px"
                    });
                }
            } else {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "sub-border-radius")) {
                    appTemplete.RowConfig.Attributes.push({
                        Name: "sub-border-radius", Value: "0px"
                    });
                } else {
                    for (var i = 0; i < appTemplete.RowConfig.Attributes.length; i++) {
                        var attr = appTemplete.RowConfig.Attributes[i];
                        if (attr.Name == "sub-border-radius") {
                            attr.Value = "0px";
                        }
                    }
                }
            }
            if (noBorder.indexOf(tmplID) == -1) {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "sub-border")) {
                    appTemplete.RowConfig.Attributes.push({ Name: "sub-border", Value: "1px solid #f2f2f2" });
                }
            } else {
                if (!IsRepeat(appTemplete.RowConfig.Attributes, "sub-border")) {
                    appTemplete.RowConfig.Attributes.push({ Name: "sub-border", Value: "0px" });
                } else {
                    for (var i = 0; i < appTemplete.RowConfig.Attributes.length; i++) {
                        var attr = appTemplete.RowConfig.Attributes[i];
                        if (attr.Name == "sub-border") {
                            attr.Value = "0px";
                        }
                    }
                }
            }
        //}

        // TempHeight 获取默认  高度
        switch (appTemplete.ID) {
            case 107: //单图模板
                appTemplete.TempHeight = 300;
                break;
            case 112:// 双图模板
                appTemplete.TempHeight = 200;
                break;
            case 105:// 三图模板1
                appTemplete.TempHeight = 150;
                break;
            //case 101:// 三图模板2
            //    appTemplete.TempHeight = 440;
            //    break;
            //case 125:// 三图模板3
            //    appTemplete.TempHeight = 440;
            //    break;
            case 116:// 四图模板1
                appTemplete.TempHeight = 230;
                break;
            case 109:// 四图模板2
                appTemplete.TempHeight = 570;
                break;
            default:
                break;

        }

        return appTemplete;
    }

    function IsRepeat(arry, name) {
        for (var i = 0; i < arry.length; i++) {
            if (arry[i].Name == name) {
                return true;
            }
        }
        return false;
    }


    function initBlockIndex($html) {
        var blockList = $html.find(".tmpl-block");
        blockList.each(function (index, item) {
            $(item).attr("data-index", index);
        });

        var cancelBtn = '<div class="cancel-inner" style="display:none;"><button class="btn btn-white cancelbtn-inner" type="button" style="width:100%;">取消</button></div>';
        $html.append(cancelBtn);

        return $html[0];
    }

    function isDynamicBlock(blockType) {
        return blockType == 11 || blockType == 12;
    }

    //获取非列表的交互方式：0|无图文，1|单图文，11|标题1两图文，12|标题2两图文加倒计时
    function getUIType(tmpl) {
        if (tmpl.TmplClass == "temp_title1") {//标题1
            return 11;
        }
        if (tmpl.TmplClass == "temp_title2") {//标题2
            return 12;
        }
        if ($.inArray(tmpl.TmplClass, ["temp7", "temp8", "temp22", "temp24", "temp25", "temp15"]) >= 0) {//图文滚动
            return 1;
        }
        return 0;
    }

    //增加通用行组件
    function addPageItem(templeteID, tmplClass) {
        var pageItem;
        
        var tmpl = getAppTempleteByID(templeteID);
        var pageAsse = 9;
        if (templeteID == 129) {///瀑布流模板
            pageAsse = 18;
        }

        pageItem = {
            PageAsse: pageAsse,
            MallID: _MallID,
            TemplateID: templeteID,
            TmplClass: tmplClass,
            Attributes: tmpl && tmpl.RowConfig && tmpl.RowConfig.Attributes ? $.extend(true, [], tmpl.RowConfig.Attributes) : [],
            Blocks: tmpl && tmpl.RowConfig && tmpl.RowConfig.Blocks ? $.extend(true, [], tmpl.RowConfig.Blocks) : [],
            TempHeight: tmpl.TempHeight
        };

        // 是否给出默认高度
        
        

        var imgDisplayArr = [];
        var displayWidth, displayHeight;
        //初始化Contents
        $(pageItem.Blocks).each(function (index, item) {
            if (!item.Contents) {
                item.Contents = [];

            }
            //C端显示宽高
            var isDy = isDynamicBlock(item.BlockType);
            if (!isDy) {
                displayWidth = 0;
                displayHeight = 0;
                $(item.Variables).each(function (subIndex, subItem) {
                    if (subItem.VarType == 4) {
                        displayWidth = subItem.ImgConstraint.DisplayWidth;
                        displayHeight = subItem.ImgConstraint.DisplayHeight;
                        return;
                    }
                });
                var content = {
                    DisplayWidth: displayWidth,
                    DisplayHeight: displayHeight
                };
                item.Contents = [content];
            }
        });
        if (templeteID == 123) {///添加倒计时模板title默认数据
            pageItem.Blocks[0].Contents[0].Title = "距离结束还剩{day}";
            for (var i = 0; i < pageItem.Blocks[0].Variables.length; i++) {
                if (pageItem.Blocks[0].Variables[i].VarType == 1) {
                    for (var j = 0; j < pageItem.Blocks[0].Variables[i].Attributes.length; j++) {
                        if (pageItem.Blocks[0].Variables[i].Attributes[j]["Name"] == "font-size") {
                            pageItem.Blocks[0].Variables[i].Attributes[j]["Value"] = "14px";
                        } else if (pageItem.Blocks[0].Variables[i].Attributes[j]["Name"] == "color") {
                            pageItem.Blocks[0].Variables[i].Attributes[j]["Value"] = "#444444";
                        }
                    }
                    //pageItem.Blocks[0].Variables[i].Attributes.push({ "Name": "font-size", "Value": "14px" });
                    //pageItem.Blocks[0].Variables[i].Attributes.push({ "Name": "color", "Value": "#444444" });
                    break;
                }

            }
        }
        return pageItem;
    }

    function getCurContentIndex() {
        return curContentIndex;
    }

    //从列表中根据Name取Value
    function getValueByName(array, name) {
        var res;
        $(array).each(function (index, item) {
            if (item.Name == name) {
                res = item.Value;
                return;
            }
        });
        return res;
    }

    //从Variables列表中根据VarType取Attrs
    function getAttrsByName(array, varType) {
        var res;
        $(array).each(function (index, item) {
            if (item.VarType == varType) {
                res = item.Attributes;
                return;
            }
        });
        return res;
    }

    function getVariByType(array, varType) {
        var res;
        $(array).each(function (index, item) {
            if (item.VarType == varType) {
                res = item;
                return;
            }
        });
        return res;
    }

    //block是否有图
    function hasBlockPhoto(templateID, blockIndex) {
        var flag = false;
        var tmpl = getAppTempleteByID(templateID);
        if (!tmpl || !tmpl.RowConfig || !tmpl.RowConfig.Blocks || !tmpl.RowConfig.Blocks[blockIndex]) {
            return flag;
        }

        var blockCfg = tmpl.RowConfig.Blocks[blockIndex];
        var flag = existsVarType(blockCfg.Variables, 4);

        return flag;
    }

    function existsVarType(array, varType) {
        var bExists = false;
        $(array).each(function (index, item) {
            if (item.VarType == varType) {
                bExists = true;
                return;
            }
        });
        return bExists;
    }

    function showEdit_RowConfig($top, rowConfigAttrs, rowAttrs) {
        //行整体配置属性
        $(rowConfigAttrs).each(function (index, item) {
            var selector = dict_AttrToEditItem[item.Name];
            $top.find(selector).closest(".row").show();

            //设置属性值
            var value = getValueByName(rowAttrs, item.Name);
            if (value == undefined || value == null) {
                value = "";
            }
            if (item.Name == "padding-left") {
                selector = dict_AttrToEditItem["margin-left"];
                $top.find(selector).val(value.replace("px", ""));
            } else if (item.Name == "background-color") {
                $top.find(selector).siblings('.coner-color').css("background-color", value ? value : "");
                $top.find(selector).val(value);
            } else if (item.Name == "sub-border-radius" || item.Name == "sub-border") {
                if ((value != "") == (!$top.find(selector).is(":checked"))) {
                    $top.find(selector).trigger("click");
                }
            } else
                $top.find(selector).val(value);
        });

        //暂时隐掉
        //所有图文模板都支持左右边距
        $top.find(".tmpl-margin-left").closest(".row").hide();
        //设置属性值
        //var value = getValueByName(rowAttrs, "margin-left");
        //if (value == undefined || value == null) {
        //    value = "";
        //}
        //$top.find(".tmpl-margin-left").val(value.replace("px", ""));

        $top.find("#IsFillet").closest(".row").hide();
        //$top.find(".tmpl-margin-between").closest(".row").hide();
        
        $top.find("#IsStroke").closest(".row").hide();
        $top.find("#TempHeight").closest(".row").hide();

    }

    //90PX*90PX 及以下的图片（图标类），统一限制 100KB
    //这类图片会随页面一起加载，模板里配置的 Size（如 4MB）太大，会导致首页加载缓慢
    var SmallPhotoMaxSizeKB = 100;
    var SmallPhotoMaxPX = 90;

    //取图片的设计尺寸：优先取宽、高约束，都为 0 时退到建议尺寸
    function getPhotoDesignMaxPX(pw, ph, sugw, sugh) {
        var maxPX = Math.max(parseInt(pw, 10) || 0, parseInt(ph, 10) || 0);
        if (maxPX <= 0) {
            maxPX = Math.max(parseInt(sugw, 10) || 0, parseInt(sugh, 10) || 0);
        }
        return maxPX;
    }

    //90PX 及以下的图片返回 100（KB），否则返回 0（不额外限制）
    function getSmallPhotoMaxSizeKB(pw, ph, sugw, sugh) {
        var maxPX = getPhotoDesignMaxPX(pw, ph, sugw, sugh);
        return maxPX > 0 && maxPX <= SmallPhotoMaxPX ? SmallPhotoMaxSizeKB : 0;
    }

    //给 uploadifive 实例设置大小限制（单位KB，0 表示不限制）
    //uploadifive 内部按字节比较，且在文件加入队列时就校验，超出限制不会发起上传，只回调 onError
    function applyPhotoSizeLimit(imgName, kb) {
        var uploadifive = $("#up_" + imgName).data("uploadifive");
        if (!uploadifive || !uploadifive.settings) {
            return;
        }
        uploadifive.settings.fileSizeLimit = kb > 0 ? kb * 1024 : 0;
        uploadifive.settings.onError = function () {
            if (arguments[0] == "FILE_SIZE_LIMIT_EXCEEDED") {
                var file = arguments[1];
                var sizeKB = file && file.size ? Math.ceil(file.size / 1024) : 0;
                window.alert("图片大小约 " + sizeKB + "KB，超出 " + kb + "KB 限制，请压缩后再上传。");
            }
            else if (arguments[3] != null) {
                window.alert('上传错误请重试，代码：' + arguments[3].info);
            }
        };
    }

    //显示编辑内容
    function showEdit_OneContent($top, imgName, blockConfig, block, content, nameNum,fixtempid,tempHeight) {
        
        var imgID = "#img_" + imgName;
        var $spanTips = $("#spanTips_" + imgName);
        nameNum = nameNum || "";//用于将多个block生成编辑控件，平铺在一起同时编辑
        $(blockConfig.Variables).each(function (index, item) {
            //内容项
            var selector = dict_AttrToEditItem[item.VarType] + nameNum;
            $top.find(selector).closest(".row").show();
            var imgCst = item.ImgConstraint;
           
            //设置内容项值
            switch (item.VarType) {
                case 1://标题
                    $top.find(selector).val(content.Title ? content.Title : "");
                    break;

                case 2://副标题
                    $top.find(selector).val(content.SubTitle ? content.SubTitle : "");
                    break;

                case 3://备注
                    $top.find(selector).val(content.Remark ? content.Remark : "");
                    break;

                case 4://图片
                    
                   
                    var photo = content.Photo || "";
                    var photoSrc = photo ? MpTools.getImgFullSrc(photo) : App.FullDefaultSrc;
                    var relw = content.Width || 0;
                    var relh = content.Height || 0;
                    var __tempHeight = tempHeight || 0;

                    var ph =  imgCst.Height;

                    var whType = imgCst.WhType;

                    //if ([107, 112, 105, 101, 125, 116, 109].indexOf(fixtempid) > -1)
                    if ([107, 112, 105,116, 109].indexOf(fixtempid) > -1)
                    {
                        whType = 1; // 固定高度
                        ph = __tempHeight;
                        console.log("进入了" + index);
                    }
                    
                    var pw = imgCst.Width;
                    var sugw = imgCst.SugWidth;
                    var sugh = imgCst.SugHeight;
                    var dpw = imgCst.DisplayWidth;
                    var dph = imgCst.DisplayHeight;
                    var sz = imgCst.Size;
                    
                    if ([101,125,109].indexOf(fixtempid) > -1) {
                        sugw = imgCst.Width;
                    }
                    if ([107, 112, 105, 101, 125, 116, 109].indexOf(fixtempid) > -1) {
                        whType = 50;//限高，宽1500以内；
                        pw = 1500;
                        sugh = ph;
                        sz = 5;

                    }

                    //90PX*90PX 及以下的图片统一限制 100KB（模板里的 Size 可能配得很大，这里以尺寸为准）
                    var smallMaxKB = getSmallPhotoMaxSizeKB(pw, ph, sugw, sugh);
                    if (smallMaxKB > 0) {
                        sz = smallMaxKB / 1000;
                    }
                    //同步到上传控件，超出大小在选文件时就拦截，不会发起上传
                    applyPhotoSizeLimit(imgName, smallMaxKB);

                    var tips = imgCst.Remark || MpTools.getUploadPhotoTips(whType, pw, ph, sz, true, sugw, sugh);

                    

                    var currentRow = getCurRow();
                    ;
                    if (currentRow.PageAsse == 18) {
                        $top.find("#imageToolVal").val(photo);
                        $top.find("#displayImage").attr("src", photoSrc);
                        $top.find("#imageToolVal").attr("data-relwidth", relw);
                        $top.find("#imageToolVal").attr("data-relheight", relh);
                        $top.find("#imageToolVal").attr("data-displaywidth", dpw);
                        $top.find("#imageToolVal").attr("data-displayheight", dpw);
                    } else {
                        $top.find(selector).val(photo);
                        $top.find(imgID).attr("src", photoSrc)
                            .attr("data-whtype", whType)
                            .attr("data-relwidth", relw)
                            .attr("data-relheight", relh)
                            .attr("data-width", pw)
                            .attr("data-height", ph)
                            .attr("data-displaywidth", dpw)
                            .attr("data-displayheight", dph)
                            .attr("data-size", sz)
                            .attr("data-errtips", tips);

                        if (photoSrc != App.FullDefaultSrc) {
                            $top.find(imgID).parent(".photo-display").show();
                            $top.find(imgID).parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();
                        }
                        else {
                            $top.find(imgID).parent(".photo-display").hide();
                            $top.find(imgID).parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();
                        }

                        tips = imgCst.Remark || MpTools.getUploadPhotoTips(whType, pw, ph, sz, false, sugw, sugh);
                        $spanTips.html(tips);
                    }

                    break;

                case 5://链接
                    $top.find(selector).setCommonSysfunction(0, content.SysfunctionRes, content.SysfunctionResID);
                    break;

                case 11://时间区间
                    var startTimes = content.StartTime ? content.StartTime.split(" ") : "";
                    var endTimes = content.EndTime ? content.EndTime.split(" ") : "";
                    $top.find("#Tmpl_StartTime").val(startTimes[0] ? startTimes[0] : "");

                    $top.find("#Tmpl_EndTime").val(endTimes[0] ? endTimes[0] : "");
                    break;

                case 12://倒计时
                    var cdTimes = content.CountDownTime ? content.CountDownTime.split(" ") : "";
                    $top.find(selector).val(cdTimes[0] ? cdTimes[0] : "");
                    $top.find("#Tmpl_CountDownTime_HH").val(cdTimes[1] ? cdTimes[1] : "");
                    break;

                default:
                    break;
            }

            //内容项属性
            $(item.Attributes).each(function (subIndex, subItem) {
                
                var subSelector = dict_AttrToEditItem[subItem.Name];
                $top.find(selector).closest(".row").find(subSelector).closest(".tmpl-attr").show();

                //设置属性值
                var attrs = getAttrsByName(block.Variables, item.VarType);
                var value = getValueByName(attrs, subItem.Name);
                $top.find(selector).closest(".row").find(subSelector).val(value ? value : "");

                if (subItem.Name == "color") {
                    $top.find(selector).closest(".row").find(subSelector).siblings('.coner-color').find("i").css("background-color", value ? value : "");
                }
            });
        });
    }

    function showEdit_TextFloat(tmplClass, isTextFloat) {
        if (tmplClass == "temp20" || tmplClass == "temp22") {
            isTextFloat = isTextFloat || false;
            $("#IsTextFloat").closest(".row").show();
            if (isTextFloat != $("#IsTextFloat").is(":checked")) {
                $("#IsTextFloat").trigger("click");
            }
        }
    }

    function setSlideDirection(tmpl, block) {
        if (tmpl.TmplClass == "temp5" && tmpl.ID == 126) {
            var val = block.Animation.Direction || 1;
            MpTools.selectRadio("SlideDirection", val);
        }
    }

    //显示列表项编辑区域
    function showEdit_ListItemContent(indexInList, isNew) {
        
        Edit.setIsChangeCurData(false);
        //if (_PageType == 1 && _PlatForm == 11) {//小程序首页配置
        //if (_PageType == 1 ) {//小程序首页配置
            $("#formFuncItem_Tmpl .mc-sysfunction-cmstype-miniprogram").show();
        //}
        isUpdateSysRes = false;
        var pageItem = getCurRow();
        var tmpl = getAppTempleteByID(pageItem.TemplateID);
        var blockConfig, block, content;

        if (getIsDyList()) {//动态列表
            console.log("asdfasdf33");
            console.log("TempID:"+pageItem.TemplateID+"动态")
            $("#btnAddFuncItem_Tmpl").show();
            blockConfig = tmpl.RowConfig.Blocks[tmpl.RowConfig.Blocks.length - 1];//列表在最后的block
            block = isNew ? {} : pageItem.Blocks[pageItem.Blocks.length - 1];
            content = isNew ? {} : block.Contents[indexInList];
        }
        else {//固定列表
            console.log("asdfasdf44");
            console.log("TempID:" + pageItem.TemplateID + "固定")
            $("#btnAddFuncItem_Tmpl").hide();
            blockConfig = tmpl.RowConfig.Blocks[indexInList];
            block = pageItem.Blocks[indexInList];
            content = block.Contents[0];
        }

        var $top = $("#formFuncItem_Tmpl .form-body");
        $top.children(".row").hide();//隐所有行

        $top.find(".tmpl-attr").hide();//隐所有属性
        var imgName = "TmplPhoto_List";
        //asdfasdf
        var imgHeight = 0;
        if ((pageItem.TempHeight || "") == "") {
            switch (pageItem.TemplateID) {
                case 107: //单图模板
                    pageItem.TempHeight = 300;
                    break;
                case 112:// 双图模板
                    pageItem.TempHeight = 200;
                    break;
                case 105:// 三图模板1
                    pageItem.TempHeight = 150;
                    break;
                //case 101:// 三图模板2
                //    pageItem.TempHeight = 440;
                //    break;
                //case 125:// 三图模板3
                //    pageItem.TempHeight = 440;
                //    break;
                case 116:// 四图模板1
                    pageItem.TempHeight = 230;
                    break;
                case 109:// 四图模板2
                    pageItem.TempHeight = 570;
                    break;
                default:
                    break;
            }
        }

        switch (pageItem.TemplateID) {
            case 107: //单图模板
                imgHeight = pageItem.TempHeight;
                break;
            case 112:// 双图模板
                imgHeight = pageItem.TempHeight;
                break;
            case 105:// 三图模板1
                imgHeight = pageItem.TempHeight;
                break;
            //case 101:// 三图模板2
            //    if (indexInList == 0) {
            //        imgHeight = pageItem.TempHeight;
            //    } else {
            //        imgHeight = Math.floor(pageItem.TempHeight / 2);
            //    }
            //    break;
            //case 125:// 三图模板3
            //    if (indexInList == 1) {
            //        imgHeight = pageItem.TempHeight;
            //    } else {
            //        imgHeight = Math.floor(pageItem.TempHeight / 2);
            //    }
            //    break;
            case 116:// 四图模板1
                imgHeight = pageItem.TempHeight;
                break;
            case 109:// 四图模板2
                if (indexInList == 0 || indexInList == 2) {
                    imgHeight = Math.floor((pageItem.TempHeight * 2) / 3);
                } else {
                    imgHeight = Math.floor(pageItem.TempHeight / 3);
                }
                break;
            default:
                break;
        }

        
        showEdit_OneContent($top, imgName, blockConfig, block, content, "", pageItem.TemplateID, imgHeight);
        if ($.inArray(3, tmpl.TypeList) >= 0 && tmpl.RowListType == 13) {
            setTextMaxLength($top, 50);
        }
        isUpdateSysRes = true;
        Edit.setIsChangeCurData(true);

        if (pageItem.PageAsse == 18) {
            $("#formFuncItem_Tmpl #imageTool").closest(".row").show();
            $("#formFuncItem_Tmpl #uploadifive-up_TmplPhoto_List").closest(".row").hide();
        }
    }

    function showEdit_List(tmpl) {
        
        //列表
        if (tmpl.RowListType <= 0) {
            return;
        }

        var isDyList = getIsDyList();
        if (isDyList) {//动态列表
            $("#btnAddFuncItem_Tmpl").show();
        }
        else {
            $("#btnAddFuncItem_Tmpl").hide();
        }

        var hasPhoto = $.inArray(tmpl.RowListType, [11, 13, 21, 23]) >= 0;
        var hasTitle = $.inArray(tmpl.RowListType, [11, 12, 22]) >= 0;
        if (!hasTitle) {
            hasTitle = $.inArray(tmpl.ID, [126, 119, 120, 121]) >= 0;
        }
        $("#divFuncItems_Tmpl th:eq(1)").css("display", hasPhoto ? "" : "none");
        $("#divFuncItems_Tmpl th:eq(2)").css("display", hasTitle ? "" : "none");
        $("#divFuncItems_Tmpl th:eq(4)").css("display", isDyList ? "" : "none");

        reflashFuncItems();
        $("#divFuncItems_Tmpl").closest(".row").show();

        if (tmpl.TmplClass == "temp5" && tmpl.ID == 126) {
            $("#divSlideDirection").closest(".row").show();
        }
        else {
            $("#divSlideDirection").closest(".row").hide();
        }
    }

    var noAll = [122, 123]; //小程序下图文模板无图片分割、左右边距、圆角、描边的模板Id
    var noSilde = [122, 108, 118]; //小程序下图文模板无左右边距的模板Id
    var noBetween = [122, 123, 107, 108, 127, 128, 114, 118, 126]; //小程序下图文模板无图片分割的模板Id
    var noBorderR = [122, 123];///无圆角
    var noBorder = [122, 123];//无描边
    //var hasTempHeight = [107, 112, 105, 101, 125, 116, 109];// 有自定义图片高度
    var hasTempHeight = [107, 112, 105, 116, 109];// 有自定义图片高度
    function editPageItem(curpageitem) {
        isUpdateSysRes = false;
        var pageItem = (curpageitem || null) == null ? this.Data : curpageitem;
        var tmpl = getAppTempleteByID(pageItem.TemplateID);
        var isDyList = $.inArray(tmpl.RowListType, [21, 22, 23]) >= 0 ? 1 : 0;
        setIsDyList(isDyList);

        var $top = $("#divRow");
        $top.children(".row").hide();//隐所有行
        $top.find(".tmpl-attr").hide();//隐所有属性
        //$top.find("#btnReset").closest(".row").show();//显示重置按钮

        //行整体配置属性
        showEdit_RowConfig($top, tmpl.RowConfig.Attributes, pageItem.Attributes);
        if (pageItem.TemplateID == 123) {
            $top.find(".tmpl-aligning").closest(".row").show();
            $top.find(".tmpl-title").next().show();
        } else {
            $top.find(".tmpl-aligning").closest(".row").hide();
            $top.find(".tmpl-title").next().hide();
        }
        if (pageItem.TemplateID == 123) {
            $top.find(".tmpl-margin-left").closest(".row").show();
        }
       
        //if (_PageType == 1 && noAll.indexOf(pageItem.TemplateID) == -1) {
        //if ((_PageType == 1 && _PlatForm == 11)) {
        //if ((_PageType == 1 )) {
            if (noSilde.indexOf(pageItem.TemplateID) == -1)
                $top.find(".tmpl-margin-left").closest(".row").show();
            if (noBetween.indexOf(pageItem.TemplateID) == -1) {
                $top.find(".tmpl-margin-between").closest(".row").show();
            } else {
                $top.find(".tmpl-margin-between").closest(".row").hide();
            }
            //if (pageItem.TemplateID == 129 || pageItem.TemplateID == 114 || pageItem.TemplateID == 115 || pageItem.TemplateID == 108 || pageItem.TemplateID == 127 || pageItem.TemplateID == 128 || pageItem.TemplateID == 118) {
            //    $top.find(".tmpl-background-color").closest(".row").show();
            //} else {
            //    $top.find(".tmpl-background-color").closest(".row").hide();

            //}
            if (noBorderR.indexOf(pageItem.TemplateID) == -1) {
                $top.find("#IsFillet").closest(".row").show();
            } else {
                $top.find("#IsFillet").closest(".row").hide();
            }
            if (noBorder.indexOf(pageItem.TemplateID) == -1) {
                $top.find("#IsStroke").closest(".row").show();
            } else {
                $top.find("#IsStroke").closest(".row").hide();
        }
        if (hasTempHeight.indexOf(pageItem.TemplateID) == -1) {
            $top.find("#TempHeight").closest(".row").hide();
        } else {
            $top.find("#TempHeight").val(pageItem.TempHeight);
            $top.find("#TempHeight").closest(".row").show();
        }

        //}

        //内容
        var uiType = getUIType(tmpl);
        var blockConfig, block, content, left;

        //asdfasdf
        
        if ((pageItem.TempHeight || "") == "") {
            switch (pageItem.TemplateID) {
                case 107: //单图模板
                    pageItem.TempHeight = 300;
                    break;
                case 112:// 双图模板
                    pageItem.TempHeight = 200;
                    break;
                case 105:// 三图模板1
                    pageItem.TempHeight = 150;
                    break;
                //case 101:// 三图模板2
                //    pageItem.TempHeight = 440;
                //    break;
                //case 125:// 三图模板3
                //    pageItem.TempHeight = 440;
                //    break;
                case 116:// 四图模板1
                    pageItem.TempHeight = 230;
                    break;
                case 109:// 四图模板2
                    pageItem.TempHeight = 570;
                    break;
                default:
                    break;
            }
        }

        //单图文、标题1、标题2的block1
        if ($.inArray(uiType, [1, 11, 12]) >= 0) {
            blockConfig = tmpl.RowConfig.Blocks[0];
            block = pageItem.Blocks[0];
            content = block.Contents[0];
            var imgName = "TmplPhoto";
            showEdit_OneContent($top, imgName, blockConfig, block, content, "", pageItem.TemplateID, pageItem.TempHeight);
        }
        //标题1、标题2的block2
        if ($.inArray(uiType, [11, 12]) >= 0) {
            blockConfig = tmpl.RowConfig.Blocks[1];
            block = pageItem.Blocks[1];
            content = block.Contents[0];
            var imgName = "TmplPhoto2";
            showEdit_OneContent($top, imgName, blockConfig, block, content, 2, pageItem.TemplateID, pageItem.TempHeight);

            left = true;
        }

        setleftLabel(left)
        setDemoPhoto(tmpl.TmplClass);
        if ($.inArray(3, tmpl.TypeList) >= 0 && tmpl.RowListType == 0) {
            setTextMaxLength($top, 50);
        }

        //文本悬浮
        showEdit_TextFloat(tmpl.TmplClass, pageItem.IsTextFloat)
        //轮播模式（左右/上下）
        setSlideDirection(tmpl, pageItem.Blocks[0]);
        //列表
        showEdit_List(tmpl);
        isUpdateSysRes = true;
        //if (_PageType == 1 && _PlatForm == 11) {//小程序首页配置
        //if (_PageType == 1) {//小程序首页配置
            $(" .mc-sysfunction-cmstype-miniprogram").show();
        //}
        if (!pageItem.AlignType) {
            pageItem.AlignType = 1;
        }
        $(".tmpl-aligning").val(pageItem.AlignType);

        if (_PageType == 3) {///微信小程序登陆 
            updateWholeAttr("margin-top", "0px");
            reflashLeftBlock();
            $("#divRow .tmpl-margin-top").closest(".row").hide();
            $("#divRow .tmpl-goods-show").closest(".row").hide();
            $("#divRow .tmpl-goods-showtype").closest(".row").hide();
            $("#divRow div[data-vartype=5]").hide();
            $("#divRow hr:last").hide();
        } 
    }

    function setTextMaxLength($top, length) {
        $top.find(".tmpl-title").attr("maxlength", 50).attr("placeholder", "50个字以内");
        $top.find(".tmpl-subtitle").attr("maxlength", 50).attr("placeholder", "50个字以内");
    }

    function selTmpl() {
        $("#divConfirm_SelTmpl").modal("show");
    }

    function handleUploadifive() {       
        //TmplPhoto
        MpTools.myUploadifive2("TmplPhoto", function (resJSON) {
          
            var $img = $("#img_TmplPhoto");

            var val = $img.closest(".row").find(".tmpl-photo").val()
            var curBlock = getCurBlock();
            curBlock.Contents[0].Photo = val;
            curBlock.Contents[0].Width = $img.attr("data-relwidth");
            curBlock.Contents[0].Height = $img.attr("data-relheight");

            reflashLeftBlock();
        },
            function () {
                var curBlock = getCurBlock();
                curBlock.Contents[0].Photo = "";
                curBlock.Contents[0].Width = 0;
                curBlock.Contents[0].Height = 0;
                reflashLeftBlock();
            });

        //TmplPhoto2（标题模板）
        MpTools.myUploadifive2("TmplPhoto2", function (resJSON) {
            
            var $img = $("#img_TmplPhoto2");

            var val = $img.closest(".row").find(".tmpl-photo2").val()
            var curBlock = getCurRow().Blocks[1];
            curBlock.Contents[0].Photo = val;
            curBlock.Contents[0].Width = $img.attr("data-relwidth");
            curBlock.Contents[0].Height = $img.attr("data-relheight");

            reflashLeftBlock();
        },
            function () {
                var curBlock = getCurRow().Blocks[1];
                curBlock.Contents[0].Photo = "";
                curBlock.Contents[0].Width = 0;
                curBlock.Contents[0].Height = 0;
                reflashLeftBlock();
            });

        //初始化图片上传控件 TmplPhoto_List
        MpTools.myUploadifive2("TmplPhoto_List", function (resJSON) {
        },
            function () {
            });
    }

    //初始化系统功能组件
    function handleSysfunction() {
        //用于图文第一个系统功能组件和列表编辑项的系统功能组件
        $(".tmpl-sysfunction").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: _MallID,
            isEdit: _ID > 0,
            resList: [],
            resIDList: [],
            supportKeyup: true,
            showNoOption: true,//显示“无”选项
            onChange: function () {
                if (isUpdateSysRes && $("#divConfirm_FuncItem_Tmpl").is(":hidden")) {
                    var block = getCurBlock();
                    var sysfuncRes = $(".tmpl-sysfunction").getSysfunctionResult();
                    block.Contents[0].SysfunctionRes = sysfuncRes;
                    block.Contents[0].Url = $(".tmpl-sysfunction").getSysfunctionUrlByObj(sysfuncRes);
                    if (sysfuncRes.CmsType == 0) {
                        block.Contents[0].SysfunctionResID = 0;
                    }
                }
            }
        });

        //用于标题模板block2
        $(".tmpl-sysfunction2").commonSysfunction({
            domain: App.currentDomainUrl,
            mallID: _MallID,
            isEdit: _ID > 0,
            resList: [],
            resIDList: [],
            supportKeyup: true,
            showNoOption: true,//显示“无”选项
            onChange: function () {
                if (isUpdateSysRes) {
                    var block = getCurRow().Blocks[1];
                    var sysfuncRes = $(".tmpl-sysfunction2").getSysfunctionResult();
                    block.Contents[0].SysfunctionRes = sysfuncRes;
                    block.Contents[0].Url = $(".tmpl-sysfunction").getSysfunctionUrlByObj(sysfuncRes);
                    if (sysfuncRes.CmsType == 0) {
                        block.Contents[0].SysfunctionResID = 0;
                    }
                }
            }
        });
    }

    function handleEdit() {
        //选择模板分类
        $(".imgmenu li").live("click", function () {
            $(this).addClass("active").siblings().removeClass("active");

            //显示该分类的模板
            var type = $(this).data("type");
            if (!type) {//全部
                $(".imglist li").show();
            }
            else {
                var typeList;
                $(".imglist li").each(function (index, item) {
                    typeList = $(item).data("type").split(",");
                    if ($.inArray(type, typeList) >= 0) {
                        $(item).show();
                    }
                    else {
                        $(item).hide();
                    }
                });

            }
        });
        //选择模板
        $(".imglist li").live("click", function () {
            $(this).addClass("active").siblings().removeClass("active");
        });
        //选中模板
        $("#divConfirm_SelTmpl .btnOK").click(function () {
            var templateID = $(".imglist li.active").data("templateid");
            var tmplClass = $(".imglist li.active").data("tmplclass");
            Edit.addFunction(9, templateID, tmplClass);
            $("#divConfirm_SelTmpl").modal("hide");
        });

        //mouseover事件:not(.disabled)
        var editMask = $("<div class=\"editMask\">点击编辑</div>");
        $(".cur .tmpl-block").live("mouseover", function () {
            var top = $(this).offset().top;
            $(editMask).appendTo($(this));
            $(".editMask").css({ "line-height": parseFloat($(this).height()) + "px" })
        });

        $(".cur .tmpl-block").live("mouseleave", function () {
            $(this).find(".editMask").remove();
        });
        $(".tmpl-aligning").live("change", function () {
            var curPage = getCurRow();
            curPage.AlignType = $(".tmpl-aligning").val();
            reflashLeftBlock();
        })

        handleSliderText();
        handleUploadifive();
        handleSysfunction();
    }

    //获取内容编辑区域数据 0表示原本 1表示获取图片小工具的弹出层数据
    function getContentAreaData() {
        
        var content = {};
        var pageItem = getCurRow();

        var $modal = $("#divConfirm_FuncItem_Tmpl");
        var hasTitle = $modal.find(".tmpl-title").closest(".row").is(":visible");
        var hasSubTitle = $modal.find(".tmpl-subtitle").closest(".row").is(":visible");
        var hasRemark = $modal.find(".tmpl-remark").closest(".row").is(":visible");
        var hasPhoto = $modal.find(".tmpl-photo").closest(".row").is(":visible");
        var hasSysRes = $("#divConfirm_FuncItem_Tmpl .tmpl-sysfunction").closest(".row").is(":visible");

        //内容项
        content.Title = hasTitle ? $modal.find(".tmpl-title").val() : "";
        content.SubTitle = hasSubTitle ? $modal.find(".tmpl-subtitle").val() : "";
        content.Remark = hasRemark ? $modal.find(".tmpl-remark").val() : "";
        if (pageItem.PageAsse == 18) {
            content.Photo = $modal.find("#imageToolVal").val();
            content.Width = $modal.find("#imageToolVal").attr("data-relwidth");
            content.Height = $modal.find("#imageToolVal").attr("data-relheight");
            content.DisplayWidth = $modal.find("#imageToolVal").attr("data-displaywidth");
            content.DisplayHeight = $modal.find("#imageToolVal").attr("data-displayheight");
        } else {
            content.Photo = hasPhoto ? $modal.find(".tmpl-photo").val() : "";
            content.Width = hasPhoto ? $modal.find("#img_TmplPhoto_List").attr("data-relwidth") : 0;
            content.Height = hasPhoto ? $modal.find("#img_TmplPhoto_List").attr("data-relheight") : 0;
            content.DisplayWidth = hasPhoto ? $modal.find("#img_TmplPhoto_List").attr("data-displaywidth") : 0;
            content.DisplayHeight = hasPhoto ? $modal.find("#img_TmplPhoto_List").attr("data-displayheight") : 0;
        }
        content.SysfunctionRes = hasSysRes ? $("#divConfirm_FuncItem_Tmpl .tmpl-sysfunction").getSysfunctionResult() : null;
        content.Url = hasSysRes ? $("#divConfirm_FuncItem_Tmpl .tmpl-sysfunction").getSysfunctionUrlByObj(content.SysfunctionRes) : "";
        content.ResDesc = hasSysRes ? content.SysfunctionRes.ResDesc : "";

        if ($modal.find("#Tmpl_StartTime").closest(".row").is(":visible")) {
            content.StartTime = $modal.find("#Tmpl_StartTime").val();
        }
        if ($modal.find("#Tmpl_EndTime").closest(".row").is(":visible")) {
            content.EndTime = $modal.find("#Tmpl_EndTime").val();
        }
        if ($modal.find("#Tmpl_CountDownTime").closest(".row").is(":visible")) {
            var cTime = $modal.find("#Tmpl_CountDownTime").val() + " " + MpTools.inputmaskHMS($modal.find("#Tmpl_CountDownTime_HH").val());
            content.CountDownTime = cTime.trim();
        }


        return content;
    }

    //清空数据
    function clearCurBlockData() {
        var block = getCurBlock();
        if (!block || !block.Contents) {
            return;
        }

        //内容项
        for (var i in block.Contents) {
            var content = block.Contents[i];
            if (!content) {
                continue;
            }

            content.Title = "";
            content.SubTitle = "";
            content.Remark = "";
            content.StartTime = null;
            content.EndTime = null;
            content.CountDownTime = null;
            content.SysfunctionRes = null;
            content.SysfunctionResID = 0;
            content.Url = "";
        }

        if (block.BlockType == 12) {
            block.Contents.splice(0, block.Contents.length);
        }

        //属性值
        $(block.Variables).each(function (index, item) {
            $(item.Attributes).each(function (attrIndex, attrItem) {
                attrItem.Value = "";
            });
        });
    }

    //标题模板block2编辑
    function initEditArea_Title2() {
        var title2Row = cloneTextItem("右侧文字：", "tmpl-title2", 1);//右文
        var photo2Row = clonePhotoRow("右图：", 2);//右图
        var sysfunc2Row = cloneSysfuncRow("打开内容：", 2);//打开内容

        $("#btnAddFuncItem_Tmpl").closest(".row").before(title2Row);
        $("#btnAddFuncItem_Tmpl").closest(".row").before(photo2Row);
        $("#btnAddFuncItem_Tmpl").closest(".row").before(sysfunc2Row);
    }

    //左侧标签文字
    function setleftLabel(left) {
        var photoText = left ? "左图：" : "图片：";
        $("#divRow .tmpl-photo").closest(".row").find("label.control-label").text(photoText);
    }

    function setDemoPhoto(tmplClass) {
        var val;
        if (tmplClass == "temp_title1") {
            val = "/assets/img/picks/demo-content-title1.png";
        }
        else if (tmplClass == "temp_title2") {
            val = "/assets/img/picks/demo-content-title3.png";
        }
        else if (tmplClass == "temp15") {
            val = "/assets/img/picks/demo-content-temp15.png";
        }
        else {
            $("#divRow .demo-photo").closest(".row").hide();
            return;
        }
        $("#divRow .demo-photo").closest(".row").show();
        $("#divRow .demo-photo").attr("src", val);
    }

    function initFontSize($obj) {
        //字体大小
        $obj.empty();
        var option = '<option value=""></option>';
        $obj.append(option)
        for (var i = 12; i <= 24; i++) {
            option = '<option value="' + i + 'px">' + i + '</option>';
            $obj.append(option)
        }
    }

    function initEditArea() {
        initFontSize($("select.tmpl-font-size"));

        //从标题row复制出副标题、备注        
        var subTitleRow = cloneTextItem("副标题：", "tmpl-subtitle", 2);//副标题
        var remarkRow = cloneTextItem("备注：", "tmpl-remark", 3);//备注
        var timeRegionRow = cloneTextItem("活动时间：", "tmpl-region");//活动时间
        $(".tmpl-title").closest(".row").after(subTitleRow);//副标题在标题之后
        $("#Tmpl_StartTime").closest(".row").after(remarkRow);//备注在活动时间之后
        $("#Tmpl_StartTime").closest(".form-group").append(timeRegionRow.find(".tmpl-attr"));//给活动时间添加属性标签

        //动态列表弹出框html
        var editArea = $("#divRow").children(".row").clone();
        editArea.splice(0, 3);//不需要边距
        changeListPhotoID(editArea);//修改上传图片控件ID
        $("#formFuncItem_Tmpl .form-body").append(editArea);

        $("#formFuncItem_Tmpl #IsTextFloat").closest(".row").detach();
        $("#formFuncItem_Tmpl #divFuncItems_Tmpl").closest(".row").detach();
        $("#formFuncItem_Tmpl #divSlideDirection").closest(".row").detach();
        $("#formFuncItem_Tmpl #btnReset").closest(".row").detach();
        $("#formFuncItem_Tmpl #Tmpl_StartTime").closest(".col-md-10").css("margin-left", -35);
        $("#formFuncItem_Tmpl #Tmpl_StartTime").closest(".col-md-10").removeClass("col-md-10").addClass("col-md-12");


        //补充标题模板右图文
        initEditArea_Title2();

        //初始化字体颜色
        $('#divRow .colorpicker-component.whole-background').colorpicker({
            format: 'rgba'
        });
        $('#divRow .colorpicker-component:not(.whole-background)').colorpicker({
            format: 'hex'
        });
        $('#divConfirm_FuncItem_Tmpl .colorpicker-component').colorpicker({
            format: 'hex'
        });
        $('.tmpl-color').live("keyup", function () {
            if (!$(this).val()) {
                $(this).siblings('.coner-color').find("i").css("background-color", "");
            }
        });

        //初始化【日期控件】
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });
        //初始化时分秒
        Inputmask("hh:mm:ss").mask($(".inputmask"));

        /*----- begin整体属性 -----*/
        $("#divRow .tmpl-margin-top").live("change", function () {
            if (getIsChangeCurData()) {
                var name = "margin-top";
                updateWholeAttr(name, $(this).val());
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-margin-left").live("change", function () {
            if (getIsChangeCurData()) {
                updateWholeAttr("padding-left", $(this).val() + "px");
                updateWholeAttr("padding-right", $(this).val() + "px");
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-sub-border-radius").live("change", function () {
            if (getIsChangeCurData()) {
                if ($("#divRow .tmpl-sub-border-radius").is(":checked")) {
                    updateWholeAttr("sub-border-radius", "12px");
                } else {
                    updateWholeAttr("sub-border-radius", "");
                }
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-sub-border").live("change", function () {
            if (getIsChangeCurData()) {
                if ($("#divRow .tmpl-sub-border").is(":checked")) {
                    updateWholeAttr("sub-border", "1px solid #f2f2f2");
                } else {
                    updateWholeAttr("sub-border", "");
                }
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-margin-between").live("change", function () {
            if (getIsChangeCurData()) {
                var name = "margin-between";
                updateWholeAttr(name, $(this).val());
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-background-color").live("change", function () {
            if (getIsChangeCurData()) {
                var name = "background-color";
                updateWholeAttr(name, $(this).val());
                reflashLeftBlock();
            }
        });
        /*----- end整体属性 -----*/

        /*----- being内容项 -----*/
        $("#divRow #IsTextFloat").live("change", function () {
            if (getIsChangeCurData()) {
                var val = $("#IsTextFloat").is(":checked");
                var curRow = getCurRow();
                curRow.IsTextFloat = val;

                reflashLeftBlock();
            }
        });

        //轮播模式
        $("#divSlideDirection").live("change", function () {
            if (getIsChangeCurData()) {
                var val = $(this).find("[name=SlideDirection]:checked").val();
                var curBlock = getCurBlock();
                curBlock.Animation.Direction = val;

                reflashLeftBlock();
            }
        });
        //图片
        $("#divRow .tmpl-photo").live("change", function () {
            if (getIsChangeCurData()) {
                var val = $(this).val();
                var curBlock = getCurBlock();
                curBlock.Contents[0].Photo = val;

                reflashLeftBlock();
            }
        });
        //打开内容（系统功能赋值处理在初始化事件中处理）

        //标题
        $("#divRow .tmpl-title").live("keyup", function () {
            if (getIsChangeCurData()) {
                var val = $(this).val();
                var curBlock = getCurBlock();
                curBlock.Contents[0].Title = val;
                reflashLeftBlock();
            }
        });
        //副标题
        $("#divRow .tmpl-subtitle").live("keyup", function () {
            if (getIsChangeCurData()) {
                var val = $(this).val();
                var curBlock = getCurBlock();
                curBlock.Contents[0].SubTitle = val;
                reflashLeftBlock();
            }
        });
        //备注
        $("#divRow .tmpl-remark").live("keyup", function () {
            if (getIsChangeCurData()) {
                var val = $(this).val();
                var curBlock = getCurBlock();
                curBlock.Contents[0].Remark = val;
                reflashLeftBlock();
            }
        });
        //活动时间
        $("#divRow #Tmpl_StartTime,#divRow #Tmpl_StartTime_HH").live("change", function () {
            if (getIsChangeCurData()) {
                var val = $("#divRow #Tmpl_StartTime").val();// + " " + MpTools.inputmaskHMS($("#divRow #Tmpl_StartTime_HH").val());
                var curBlock = getCurBlock();
                curBlock.Contents[0].StartTime = val;
                reflashLeftBlock();
            }
        });
        $("#divRow #Tmpl_EndTime,#divRow #Tmpl_EndTime_HH").live("change", function () {
            if (getIsChangeCurData()) {
                var val = $("#divRow #Tmpl_EndTime").val();// + " " + MpTools.inputmaskHMS($("#divRow #Tmpl_EndTime_HH").val());
                var curBlock = getCurBlock();
                curBlock.Contents[0].EndTime = val;
                reflashLeftBlock();
            }
        });
        //倒计时结束时间
        $("#divRow #Tmpl_CountDownTime,#divRow #Tmpl_CountDownTime_HH").live("change", function () {
            if (getIsChangeCurData()) {
                var val = $("#divRow #Tmpl_CountDownTime").val() + " " + MpTools.inputmaskHMS($("#divRow #Tmpl_CountDownTime_HH").val());
                val = val.trim();
                var curBlock = getCurBlock();
                curBlock.Contents[0].CountDownTime = val;
                reflashLeftBlock();
            }
        });
        //标题2
        $("#divRow .tmpl-title2").live("keyup", function () {
            if (getIsChangeCurData()) {
                var val = $(this).val();
                var curBlock = getCurRow().Blocks[1];
                curBlock.Contents[0].Title = val;
                reflashLeftBlock();
            }
        });
        /*----- end内容项 -----*/

        /*----- begin内容项属性 -----*/
        $("#divRow .tmpl-font-size").live("change", function () {
            if (getIsChangeCurData()) {
                var varType = $(this).closest(".row").data("vartype");
                var name = "font-size";
                var blockIndex = $(this).closest(".row").find(".tmpl-title2").length >= 1 ? 1 : 0;
                var curBlock = getCurRow().Blocks[blockIndex];

                updateBlockAttr(curBlock, varType, name, $(this).val());
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-color").live("change", function () {
            if (getIsChangeCurData()) {
                console.log("color");
                var varType = $(this).closest(".row").data("vartype");
                var name = "color";
                var blockIndex = $(this).closest(".row").find(".tmpl-title2").length >= 1 ? 1 : 0;
                var curBlock = getCurRow().Blocks[blockIndex];

                updateBlockAttr(curBlock, varType, name, $(this).val());
                reflashLeftBlock();
            }
        });
        $("#divRow .tmpl-text-align").live("change", function () {
            if (getIsChangeCurData()) {
                var varType = $(this).closest(".row").data("vartype");
                var name = "text-align";
                var curBlock = getCurBlock();

                updateBlockAttr(curBlock, varType, name, $(this).val());
                reflashLeftBlock();
            }
        });
        /*----- end内容项属性 -----*/


        //重置按钮
        $("#btnReset").live("click", function () {
            clearCurBlockData();
            $(".dd-row.cur .tmpl-block.current").click();
            reflashLeftBlock();
        });

        //添加动态内容
        $("#btnAddFuncItem_Tmpl").live("click", function () {
            addFuncItem();
        });

    }

    //从标题row复制出副标题、备注
    function cloneTextItem(lblText, txtClass, varType) {
        var cloneRow = $("#divRow .tmpl-title").closest(".row").clone();
        cloneRow.find(".tmpl-lable").text(lblText);
        cloneRow.find(".tmpl-title").removeClass("tmpl-title").addClass(txtClass);
        if (varType) {
            cloneRow.attr("data-vartype", varType);
        }
        if (varType == 3) {
            cloneRow.find(".tmpl-text-align").closest(".tmpl-attr").detach();
        }
        return cloneRow;
    }

    function clonePhotoRow(lblText, num) {
        var cloneRow = $("#img_TmplPhoto").closest(".row").clone();
        cloneRow.find("label.control-label").text(lblText);
        cloneRow.find("#img_TmplPhoto").attr("id", "img_TmplPhoto" + num);
        cloneRow.find("#up_TmplPhoto").attr("id", "up_TmplPhoto" + num);
        cloneRow.find("#btn_RemoveTmplPhoto").attr("id", "btn_RemoveTmplPhoto" + num);
        cloneRow.find("#hi_TmplPhoto").attr("id", "hi_TmplPhoto" + num).attr("name", "hi_TmplPhoto" + num).removeClass("tmpl-photo").addClass("tmpl-photo" + num);
        cloneRow.find("#div_QueueForUploadify_TmplPhoto").attr("id", "div_QueueForUploadify_TmplPhoto" + num);
        cloneRow.find("#spanTips_TmplPhoto").attr("id", "spanTips_TmplPhoto" + num);
        return cloneRow;
    }

    function cloneSysfuncRow(lblText, num) {
        var cloneRow = $(".tmpl-sysfunction:eq(0)").closest(".row").clone();
        cloneRow.find("label.control-label").text(lblText);
        cloneRow.find(".tmpl-sysfunction").removeClass("tmpl-sysfunction").addClass("tmpl-sysfunction" + num);
        return cloneRow;
    }

    //更新整体属性
    function updateWholeAttr(name, value) {
        var pageItem = getCurRow();
        var updated;
        $(pageItem.Attributes).each(function (index, item) {
            if (item.Name == name) {
                item.Value = value;
                updated = true;
                return;
            }
        });

        if (!updated && name) {
            if (!pageItem.Attributes) {
                pageItem.Attributes = [];
            }
            pageItem.Attributes.push({ Name: name, Value: value });
        }
    }

    //更新内容项属性
    function updateBlockAttr(curBlock, varType, name, value) {

        var flag = 0;
        var tItem;
        $(curBlock.Variables).each(function (index, item) {
            if (item.VarType == varType) {
                flag = 1;
                tItem = item;
                //内容项下的属性列表
                $(item.Attributes).each(function (attrIndex, attrItem) {
                    if (attrItem.Name == name) {
                        attrItem.Value = value;
                        flag = 2;
                        return;
                    }
                });
                return;
            }
        });

        //首次配置属性时
        if (flag != 2 && varType && name && value) {
            var attr = { Name: name, Value: value };

            if (!curBlock.Variables) {
                curBlock.Variables = [];
            }
            if (flag == 0) {
                curBlock.Variables.push({ VarType: varType, Attributes: [attr] });
            }
            else if (flag == 1 && tItem) {
                if (!tItem.Attributes) {
                    tItem.Attributes = [];
                }
                tItem.Attributes.push(attr);
            }
        }
    }

    function setBlockVariData(block) {
        var $modal = $("#divConfirm_FuncItem_Tmpl");

        var hasTitle = $modal.find(".tmpl-title").closest(".row").is(":visible");
        var hasSubTitle = $modal.find(".tmpl-subtitle").closest(".row").is(":visible");
        var hasRemark = $modal.find(".tmpl-remark").closest(".row").is(":visible");
        var hasPhoto = true; //$modal.find(".tmpl-photo").closest(".row").is(":visible");
        var hasSysRes = $("#divConfirm_FuncItem_Tmpl .tmpl-sysfunction").closest(".row").is(":visible");

        //属性
        var varTypes = [];
        if (hasTitle) {
            varTypes.push(1);
        }
        if (hasSubTitle) {
            varTypes.push(2);
        }
        if (hasRemark) {
            varTypes.push(3);
        }
        if (hasPhoto) {
            varTypes.push(4);
        }
        if (hasSysRes) {
            varTypes.push(5);
        }

        for (var i = 0; i < varTypes.length; i++) {
            var varType = varTypes[i];
            if (varTypes == 4 || varTypes == 5) {
                continue;
            }
            var variData = getContentVariData($modal, varType);
            if (variData) {
                var aVari = getVariByType(block.Variables, varType);
                if (aVari) {
                    aVari.Attributes = variData.Attributes;
                }
                else {
                    if (!block.Variables) {
                        block.Variables = [];
                    }
                    block.Variables.push(variData);
                }
            }
        }
    }

    function getContentVariData($modal, varType) {
        var variData = { VarType: varType };
        variData.Attributes = getContentAttrsData($modal, varType) || [];
        return variData;
    }

    function getContentAttrsData($modal, varType) {
        var attrsData = [];
        var $attrs = $modal.find(".row[data-vartype=" + varType + "]:visible .tmpl-attr:visible");
        if ($attrs.length == 0) {
            return null;
        }

        $attrs.each(function (index, item) {
            var $fontsize = $(item).find(".tmpl-font-size");
            if ($fontsize.length > 0) {
                attrsData.push({ Name: "font-size", Value: $fontsize.val() });
                return true;
            }

            var $color = $(item).find(".tmpl-color");
            if ($color.length > 0) {
                attrsData.push({ Name: "color", Value: $color.val() });
                return true;
            }

            var $textalign = $(item).find(".tmpl-text-align");
            if ($textalign.length > 0) {
                attrsData.push({ Name: "text-align", Value: $textalign.val() });
                return true;
            }
        });
        return attrsData;
    }

    //修改列表动态内容上传图片控件ID
    function changeListPhotoID($obj) {
        var idList = ["img_TmplPhoto", "up_TmplPhoto", "btn_RemoveTmplPhoto", "hi_TmplPhoto", "div_QueueForUploadify_TmplPhoto", "spanTips_TmplPhoto"];
        $(idList).each(function (index, item) {
            $obj.find('#' + item).attr("id", item + "_List");
        });
    }

    //获取当前编辑组件中的动态ItemList
    function getCurDyItemList() {
        var list;
        var row = getCurRow();
        var curBlock = row.Blocks[row.Blocks.length - 1];
        if (curBlock) {
            list = curBlock.Contents;
        }
        return list;
    }

    //获取当前编辑组件中的固定ItemList
    function getCurStItemList() {
        var list = [];
        var row = getCurRow();
        for (var i = 0; i < row.Blocks.length; i++) {
            var block = row.Blocks[i];
            list.push(block.Contents[0]);
        }
        return list;
    }


    //添加列表项
    function addFuncItem() {
        // 添加列表
        
        curContentIndex = -1;
        $("#divConfirm_FuncItem_Tmpl #imageToolVal").val("");
        $("#divConfirm_FuncItem_Tmpl #displayImage").attr("src", "");
        showEdit_ListItemContent(curContentIndex, true);
        $("#itemNum_Tmpl").val("");

        $("#divConfirm_FuncItem_Tmpl").modal("show");
    }
    function editFuncItem(num) {
        // 编辑列表
        curContentIndex = num - 1;
        showEdit_ListItemContent(curContentIndex);
        $("#itemNum_Tmpl").val(num);
        $("#divConfirm_FuncItem_Tmpl").modal("show");
    }
    //确认增加或修改列表项
    function confirmFuncItem() {
        var content = getContentAreaData(1);
        var isDyList = getIsDyList();

        //title
        //var $modal = $("#divConfirm_FuncItem_Tmpl");
        //if ($modal.find(".tmpl-title").closest(".row").is(":visible") && !content.Title) {
        //    App.showTips("请输入标题");
        //    return false;
        //} 107, 112, 105, 101, 125, 116, 109
        var pageItem = getCurRow();
        if ($.inArray(pageItem.TemplateID, [107, 112, 105, 101, 125, 116, 109, 126, 119, 120, 121]) < 0) {
            //title 如果是图片模板则不需要必填标题
            var $modal = $("#divConfirm_FuncItem_Tmpl");
            if ($modal.find(".tmpl-title").closest(".row").is(":visible") && !content.Title) {
                App.showTips("请输入标题");
                return false;
            }
        }

        if (content.SysfunctionRes && !content.SysfunctionRes.success && content.SysfunctionRes.CmsType > 0) {//选了系统功能或自定义链接，但是又没选完时提示
            App.showTips(content.SysfunctionRes.err);
            return false;
        }
        if (_PlatForm == 2 && content.SysfunctionRes && content.SysfunctionRes.success && content.SysfunctionRes.CmsType == 2 && MpTools.isQQUrl(content.SysfunctionRes.Url)) {
            var exMsg = "不支持qq.com域名！";
            App.showTips("无效的URL，" + exMsg + "请检查");
            return false;
        }
        var row = getCurRow();
        if (row.PageAsse == 18 && !$("#divConfirm_FuncItem_Tmpl #imageToolVal").val()) {
            App.showTips("请添加图片");
            return false;
        }

        var block;
        var isEdit = $("#itemNum_Tmpl").val() > 0;//true为编辑，false添加
        var index = $("#itemNum_Tmpl").val() - 1;
        if (isDyList) {//动态列表
            block = row.Blocks[row.Blocks.length - 1];
            if (isEdit) {
                block.Contents[index] = content;
            }
            else {
                block.Contents.push(content);
            }
        }
        else {//固定列表只有编辑
            block = row.Blocks[index];
            block.Contents[0] = content;
        }

        //设置属性数据
        setBlockVariData(block);

        curContentIndex = -2;

        reflashFuncItems();
        $("#divConfirm_FuncItem_Tmpl").modal("hide");

    }
    //删除列表项
    function delFuncItem(obj) {
        var index = $($(obj).closest("tr").children()[0]).text() - 1;
        $(obj).closest("tr").remove();

        var itemList = getCurDyItemList();
        itemList.splice(index, 1);

        //刷新列表
        reflashFuncItems();

    }

    //删除列表项
    function tryDelFuncItem(obj) {
        $('#divConfirm_DelContent').modal('show');
        $("#btnDelContent").unbind("click").bind("click", function () {
            delFuncItem(obj);
        });
    }

    function moveUpFuncItem(num) {
        var itemList, index;
        index = num - 1;
        itemList = getCurDyItemList();

        var isOK = MpTools.moveUpItem(itemList, index);
        if (!isOK) {//第一行无法再上移
            return;
        }

        //刷新列表
        reflashFuncItems();
    }

    function moveDownFuncItem(num) {
        var itemList, index;
        index = num - 1;
        itemList = getCurDyItemList();

        var isOK = MpTools.moveDownItem(itemList, index);
        if (!isOK) {//最后一行无法再下移
            return;
        }

        //刷新列表
        reflashFuncItems();
    }

    //移动、删除时重新展现列表项
    function reflashFuncItems() {
        var $obj = $("#divFuncItems_Tmpl");
        var isDyList = getIsDyList();
        var itemList = isDyList ? getCurDyItemList() : getCurStItemList();

        //展现列表项
        $obj.find("table tbody").empty();
        var num = 1;

        var template = $("#funcItemTRTemplate_DyList").html();
        var hasPhoto = $("#divFuncItems_Tmpl th:eq(1)").css("display") != "none";
        var hasTitle = $("#divFuncItems_Tmpl th:eq(2)").css("display") != "none";
        var hasMove = $("#divFuncItems_Tmpl th:eq(4)").css("display") != "none";
        $(itemList).each(function (index, item) {
            if (item.ResDesc == undefined) {
                item.ResDesc = "";
            }
            var html = new EJS({ text: template }).render({ data: item, num: num++ });
            var $html = $(html);
            if (!hasPhoto) {
                $html.find("td:eq(1)").css("display", "none");
            }
            if (!hasTitle) {
                $html.find("td:eq(2)").css("display", "none");
            }
            if (!hasMove) {
                $html.find("td:eq(4)").css("display", "none");
            }
            $obj.find("table tbody").append($html);
        });

        $obj.find("tr:eq(1) td:eq(4) a:eq(0)").attr("disabled", true);//第一行不允许上移
        $obj.find("tr:last td:eq(4) a:eq(1)").attr("disabled", true);//最后一行不允许下移
        if (!isDyList) {//固定列表时不能添加、移动、删除
            $(".item-btn-del").hide();
        }
        reflashLeftBlock();
    }

    function reflashLeftBlock() {
        Edit.reflashLeftBlock();
    }


    //提取资源。包括选择“无”选项
    function getResItem(item) {
        var resItem = item && item.SysfunctionRes && (item.SysfunctionRes.success == true || item.SysfunctionRes.ID > 0 && item.SysfunctionRes.CmsType == 0) ? item.SysfunctionRes : null;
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
    //获取通用行组件要提交的系统功能资源列表。不存在则在数组中存为null。
    function getSysResList(pageItemList) {
        var resList = [];
        var buttonResList = [];

        $(pageItemList).each(function (index, item) {
            switch (item.PageAsse) {
                case 9://通用行
                    if (!item.Blocks) {
                        return true;
                    }

                    $(item.Blocks).each(function (blockIndex, block) {
                        if (!block.Contents) {
                            return true;
                        }
                        buttonResList = getButtonResList(block.Contents);
                        resList = resList.concat(buttonResList);
                    });

                    break;

                default:
                    break;
            }
        });

        return resList;
    }

    //验证-Row
    function valid(pageItemList) {
        var tmplClass;
        var pageItem = this.Data;
        if (pageItem.PageAsse != 9 || !pageItem.Blocks) {
            return true;
        }
        var tmpl = getAppTempleteByID(pageItem.TemplateID);
        tmplClass = tmpl.TmplClass;
        var pIndex = parseInt(pageItem._pageItemIndex);

        for (var bi in pageItem.Blocks) {
            var block = pageItem.Blocks[bi];
            if (!block || !block.Contents) {
                continue;
            }
            var preTips = "第" + (pIndex + 1) + "个组件为" + tmpl.Name;
            var aTips = valid_DynamicImgCount(tmpl, block.Contents, preTips);
            if (aTips) {
                App.showTips(aTips);
                Edit.editFunction(null, pIndex);
                return false;
            }

            var subTips;
            for (var ci in block.Contents) {
                var content = block.Contents[ci];
                if (!content) {
                    continue;
                }
                //图片（非标题模板的,图片标题的图片为必填项）
                if (!content.Photo && (tmplClass.indexOf("temp_title") < 0 || tmplClass == "temp_title3")) {
                    var hasPhotoCfg = hasBlockPhoto(pageItem.TemplateID, bi);
                    if (hasPhotoCfg) {
                        subTips = preTips + "，请上传图片";
                        break;
                    }
                }

                //url
                var sysRes = content.SysfunctionRes;
                if (sysRes && !sysRes.success && sysRes.CmsType > 0) {
                    var exMsg = sysRes.CmsType == 2 ? "无效的URL！" : "";
                    subTips = preTips + "的打开内容输入有误，" + exMsg + "请检查";
                    break;
                }

                if (_PlatForm == 2 && sysRes && sysRes.success && sysRes.CmsType == 2 && MpTools.isQQUrl(sysRes.Url)) {
                    var exMsg = "不支持qq.com域名！";
                    subTips = preTips + "的打开内容输入有误，" + exMsg + "请检查";
                    break;
                }

                //倒计时模板时间必填
                if (tmplClass == "temp_title2" && bi == 0 && !content.CountDownTime) {
                    subTips = preTips + "，请填写倒计结束时间";
                    break;
                }

                //活动时间
                if (tmplClass == "temp22") {
                    if (content.StartTime && !content.EndTime) {
                        subTips = preTips + "，请填写活动结束时间";
                        break;
                    }
                    else if (!content.StartTime && content.EndTime) {
                        subTips = preTips + "，请填写活动开始时间";
                        break;
                    }
                }
            }

            if (subTips) {
                App.showTips(subTips);
                Edit.editFunction(null, pIndex);
                return false;
            }
        }

        return true;
    }

    function valid_DynamicImgCount(tmpl, contents, preTips) {
        var tmplClass = tmpl.TmplClass;
        var tmplID = tmpl.ID;
        var templateName = tmpl.Name;
        if (tmplClass != "temp5") {
            return "";
        }
        var c = contents.length;
        var minC = 0;
        if (tmplID == 126) {
            minC = 1;
        }
        else if (tmplID == 119) {
            minC = 3;
        }
        else if (tmplID == 120) {
            minC = 4;
        }
        else if (tmplID == 121) {
            minC = 6;
        }

        var flag = c >= minC;
        var tips = "";
        if (!flag) {
            tips = preTips + "，请至少上传" + minC + "张图片";
        }
        return tips;
    }

    function handleSliderText() {
        //notRun为true时无动画
        $.fn.sliderText = function (opts, stop) {
            var defaults = {
                len: 1,
                speed: 1000
            }
            opts = $.extend({}, defaults, opts);
            var $ul = $('.clearfix', this),
                $li = $('.thumb', this),

                li_len = $li.length,
                li_h = $li.height(),
                //remainder = li_len % opts.len, //不能整除多出的li
                item_len = Math.ceil(li_len / opts.len),
                slider_h = li_h * opts.len; //单次滚动高度

            //$ul.wrap('<div class="slider_wrap tmpl-block"></div>');
            var $ul_duplicate = $ul.clone();
            $('.slider_wrap').append($ul_duplicate);
            $('.slider_wrap').closest(".tempItem").addClass("tmpl-slidertext");//标注已经初始化

            function animate(n) {
                $('.slider_wrap .clearfix').eq(0).animate({ 'margin-top': -slider_h * n }, opts.speed, function () {
                    if (n >= item_len) {
                        $('.slider_wrap .clearfix').eq(0).css({ 'margin-top': 0 });
                        $('.slider_wrap .clearfix').eq(1).after($('.slider_wrap .clearfix').eq(0));
                        n = 0;
                    }
                    animate(++n)
                })
            }
            if (!stop) {
                animate(0)
            }
        }
    }

    function initAnimation() {
        initSliderText();
        initSwiper();
    }
    function initSliderText() {
        $('.temp15:not(.tmpl-slidertext)').sliderText({ speed: 3000 }, true);
    }
    function initSwiper() {
        initOneSwiper(1);//单图
        initOneSwiper(1, "vertical");//单图
        initOneSwiper(3);//三图
        initOneSwiper(4);//四图
        initOneSwiper(6);//六图
    }
    function initOneSwiper(slideCount, direction) {
        direction = direction || "horizontal";
        var drtClass = direction == "vertical" ? "tmpl-slide-vert" : "tmpl-slide-horz";
        //temp5多图滚动
        new Swiper(".temp5 .swiper-container.tmpl-slide" + slideCount + ":not(.swiper-container-horizontal)." + drtClass, {
            pagination: ".temp5 .swiper-pagination",
            slidesPerView: slideCount,
            paginationClickable: true,
            autoplay: 3000,
            loop: true,  //手动循环
            autoplayDisableOnInteraction: false,
            direction: direction,
        });
    }

    

    function init() {
        initData();
        initEditArea();
        handleEdit();

        //$("#divRow").find("#TempHeight").change(function () {            
        //    var curPageItem = Edit.getCurPageItem();
        //    curPageItem.TempHeight = Number($(this).val());            
        //    // 然后更改
        //    editPageItem(curPageItem);
        //});
        $("#divRow").find("#TempHeight").keyup(function () {
            var curPageItem = Edit.getCurPageItem();
            curPageItem.TempHeight = Number($(this).val());
            if (curPageItem.TempHeight == 0) {
                switch (curPageItem.TemplateID) {
                    case 107: //单图模板
                        $(this).val(300);
                        curPageItem.TempHeight = 300;
                        break;
                    case 112:// 双图模板
                        $(this).val(200);
                        curPageItem.TempHeight = 200;
                        break;
                    case 105:// 三图模板1
                        $(this).val(150);
                        curPageItem.TempHeight = 150;
                        break;
                    //case 101:// 三图模板2
                    //    $(this).val(440);
                    //    curPageItem.TempHeight = 440;
                    //    break;
                    //case 125:// 三图模板3
                    //    $(this).val(440);
                    //    curPageItem.TempHeight = 440;
                    //    break;
                    case 116:// 四图模板1
                        $(this).val(230);
                        curPageItem.TempHeight = 230;
                        break;
                    case 109:// 四图模板2
                        $(this).val(570);
                        curPageItem.TempHeight = 570;
                        break;
                    default:
                        break;
                }
            }
            // 然后更改
            editPageItem(curPageItem);
        });

    }
    function getImageProgramResult(res) {
        console.log(res.type);
        var f = App.img_folder;
        if (res.type == "success") {
            var imgPath = f + "/" + res.data.filePath;
            $("#divConfirm_FuncItem_Tmpl #imageToolVal").val(imgPath);
            $("#divConfirm_FuncItem_Tmpl #imageToolVal").attr("data-relwidth", res.width);
            $("#divConfirm_FuncItem_Tmpl #imageToolVal").attr("data-relheight", res.height);
            $("#divConfirm_FuncItem_Tmpl #imageToolVal").attr("data-displaywidth", res.width);
            $("#divConfirm_FuncItem_Tmpl #imageToolVal").attr("data-displayheight", res.height);
            $("#divConfirm_FuncItem_Tmpl #displayImage").attr("src", MpTools.getImgFullSrc(imgPath));
            $("#divConfirm_FuncImageTool_Tmpl").modal("hide");
        } else if (res.type == "cancel") {
            $("#divConfirm_FuncImageTool_Tmpl").modal("hide");
        }

    }

    function openImageTool() {
        $("#divConfirm_FuncImageTool_Tmpl").modal("show");
    }

    /**** public ****/
    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;

    this.addPageItem = addPageItem;
    this.getAppTempleteByID = getAppTempleteByID;
    this.selTmpl = selTmpl;
    this.isDynamicBlock = isDynamicBlock;
    this.hasBlockPhoto = hasBlockPhoto;
    this.getCurContentIndex = getCurContentIndex;
    this.getSysResList = getSysResList;
    this.initAnimation = initAnimation;
    this.initBlockIndex = initBlockIndex;

    //动态列表处理
    this.addFuncItem = addFuncItem;
    this.editFuncItem = editFuncItem;
    this.confirmFuncItem = confirmFuncItem;
    this.delFuncItem = delFuncItem;
    this.tryDelFuncItem = tryDelFuncItem;
    this.moveUpFuncItem = moveUpFuncItem;
    this.moveDownFuncItem = moveDownFuncItem;
    this.existsVarType = existsVarType;
    this.getImageProgramResult = getImageProgramResult;
    this.openImageTool = openImageTool;
    window.getImageProgramResult = getImageProgramResult;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    Row.prototype = new Super();
})();

var RowInstance = new Row();