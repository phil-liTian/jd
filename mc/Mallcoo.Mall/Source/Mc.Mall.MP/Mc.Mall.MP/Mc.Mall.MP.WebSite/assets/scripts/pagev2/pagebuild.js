
//获取template+data 生成html
PageBuild = {
    //初始化url
    _StaticUrls: {},
    init: function (imgKoubei, imgLoading) {
        this._StaticUrls.ImgKoubei = imgKoubei;
        this._StaticUrls.ImgLoading = imgLoading;
    },

    //获取row组件所需数据。inMP在MP后台的预览有做些特殊处理
    getRowCData: function (row, tmplClass, isFull, inMP) {
       
        var $this = this;
        var res = {};
        res.ID = row.ID || 0;
        res.TemplateID = row.TemplateID;
        res.TmplClass = tmplClass;
        res.IsFull = isFull;
        res.inMP = inMP;
        res.textFloatClass = row.IsTextFloat ? "tempmask" : "";
        res.Blocks = [];
        res.TempHeight = 0;
        res.TitleBlocks = [];//标题block列表
        res.DyBlocks = [];
        res.AlignType = row.AlignType;
        res.VDyBlocks = [];
        res.VDyTitleBlocks = [];
        var mpUrlMark = inMP ? "#" : "";//防止后台点击链接跳转或异常

        //row css style
        res.ClassEx = this.getClassEx(row.Attributes);
        res.WholeStyle = this.getWholeStyle(row.Attributes);//整体样式
        res.SubStyle = this.getSubStyle(row.Attributes);

        var noImgSrc = App ? (row.TemplateID == 123 ? App.FullDefaultSrc.replace("500x1_3", "40x40_1") : App.FullDefaultSrc) : "//res.mallcoo.net/img/noimage1.png";
        var _BlockType_Title = 2;
        
        var blocks = res.Blocks;
        var tempheight = res.TempHeight;
        var titleBlocks = res.TitleBlocks;
        var dyBlocks = res.DyBlocks;
        var vDyBlocks = res.VDyBlocks;
        var vDyTitleBlocks = res.VDyTitleBlocks;
        var imgType = (row.TemplateID != 5 && row.TemplateID != 7 && row.TemplateID != 14) ? 1 : 3;
        if (row.TempHeight == 0) {
            // TempHeight 获取默认  高度
            switch (row.TemplateID) {
                case 107: //单图模板
                    row.TempHeight = 300;
                    break;
                case 112:// 双图模板
                    row.TempHeight = 200;
                    break;
                case 105:// 三图模板1
                    row.TempHeight = 150;
                    break;
                //case 101:// 三图模板2
                //    row.TempHeight = 440;
                //    break;
                //case 125:// 三图模板3
                //    row.TempHeight = 440;
                //    break;
                case 116:// 四图模板1
                    row.TempHeight = 230;
                    break;
                case 109:// 四图模板2
                    row.TempHeight = 570;
                    break;
                default:
                    break;
            }
        }
        tempheight = row.TempHeight;

        for (var m = 0; m < row.Blocks.length; m++) {
            var block = row.Blocks[m];
            var blockEx = $.extend(true, {}, block);

            switch (blockEx.BlockType) {
                case 1:
                    blocks.push(blockEx);
                    break;
                case 2:
                    titleBlocks.push(blockEx);
                    break;
                case 11:
                    dyBlocks.push(blockEx);
                    break;
                case 12:
                    vDyBlocks.push(blockEx);
                    break;
                case 13:
                    vDyTitleBlocks.push(blockEx);
                    break;
                default:
                    break;
            }

            for (var ci = 0; ci < blockEx.Contents.length; ci++) {
                var content = blockEx.Contents[ci];
                content.Url = content.Url ? mpUrlMark + content.Url : "";
                content.photoSrc = content.Photo ? util.formatImgUrl(content.Photo, content.Width, content.Height, imgType, 80, "_raw") : (inMP ? noImgSrc : "");
                content.TimeRegion = content.StartTime && content.EndTime ? content.StartTime.substring(0, 10) + "～" + content.EndTime.substring(0, 10) : "";
               
                var width = content.Photo && content.Width ? content.Width : content.DisplayWidth;
                var height = content.Photo && content.Height ? content.Height : content.DisplayHeight;
                content._Width = width;
                content._Height = height;
                content.divStyle = !height ? "" : ("padding-top:" + height / (width ? width : height) * 100 + "%;");
                if (tmplClass == "temp24" || tmplClass == "temp25") {
                    if (width > 0) {
                        content.divStyle += "width:" + width / 2 + "px;";
                    }
                    if (height > 0) {
                        content.divStyle += "height:" + height / 2 + "px;";
                    }
                }
            }

            //动态列表为空时后台展现处理
            if (inMP && (blockEx.BlockType == 11 || blockEx.BlockType == 12) && blockEx.Contents.length == 0) {
                var emContent = this.getDyEmptyContent(blockEx.Variables, noImgSrc);
                blockEx.Contents.push(emContent);
                if (row.TemplateID == 120 || row.TemplateID == 121) {
                    blockEx.Contents.push(emContent);
                }
            }

            //block css style
            blockEx.Styles = {
                Title: "",
                SubTitle: "",
                Remark: "",
                TimeRegion: "",
                CountDown: "",
            };
            $(blockEx.Variables).each(function (index, item) {
                var style = $this.getAttrStyle(item.Attributes);
                if (blockEx.BlockType == _BlockType_Title && style.indexOf("color:;") >= 0 && m==0) {//标题默认颜色
                    style = style.replace("color:;", "color:#f37474;");
                }
                switch (item.VarType) {
                    case 1://标题
                        blockEx.Styles.Title = style;
                        break;
                    case 2://副标题
                        blockEx.Styles.SubTitle = style;
                        break;
                    case 3://备注
                        var i0 = style.indexOf("color:");
                        if (i0 >= 0) {
                            var i1 = style.indexOf(";", i0 + 6);
                            if (i1 >= 0) {
                                style = style.substring(0, i1) + " !important" + style.substring(i1);
                            }
                        }
                        blockEx.Styles.Remark = style;
                        break;
                    case 11://活动开始结束时间
                        blockEx.Styles.TimeRegion = style;
                        break;
                    case 13://倒计时
                        blockEx.Styles.CountDown = style;
                        break;

                    default:
                        break;
                }
            });

        }

        this.setDyInfo(dyBlocks, inMP);

        return res;
    },

    //行整体样式
    getWholeStyle: function (attrs) {
        var style = "";
        if (!attrs) {
            return style;
        }
        $(attrs).each(function (index, item) {
            //if (item.Name == "margin-top") {
                style += item.Name + ":" + item.Value + ";";
            //}
        });

        return style;
    },
    //行子样式
    getSubStyle: function(attrs) {
        var style = "";
        if (!attrs) {
            return style;
        }
        $(attrs).each(function (index, item) {
            if (item.Name.indexOf("sub") >= 0) {
                if (item.Name == "sub-border-radius" && item.Value.indexOf("!important")<0) {
                    style += item.Name.replace("sub-", "") + ":" + item.Value + "!important;";
                } else {
                    style += item.Name.replace("sub-", "") + ":" + item.Value + ";";
                }
               
            }
        });
        return style;
    },
    //根据属性值生成css style
    getAttrStyle: function (attrs) {
        var style = "";

        $(attrs).each(function (index, item) {
            style += item.Name + ":" + item.Value + ";";
        });

        return style;
    },

    getClassEx: function (attrs) {
        var classEx = "";
        if (!attrs) {
            return classEx;
        }
        $(attrs).each(function (index, item) {
            if (item.Name == "margin-between") {
                if(item.Value=="1px"){
                    classEx = "imgstyle1";
                }
                else if (item.Value == "10px") {
                    classEx = "imgstyle2";
                }
                return true;
            }
        });

        return classEx;
    },

    getDyEmptyContent: function (vars, noImgSrc) {
        var content = { photoSrc: noImgSrc, Url: "" };
        $(vars).each(function (index, item) {
            if (item.VarType == 4 && item.ImgConstraint) {
                content.DisplayWidth = item.ImgConstraint.DisplayWidth;
                content.DisplayHeight = item.ImgConstraint.DisplayHeight;
                var width = content.DisplayWidth;
                var height = content.DisplayHeight;
                content.divStyle = !height ? "" : ("padding-top:" + height / (width ? width : height) * 100 + "%;");
                return;
            }
        });
        return content;
    },

    //设置动态内容的信息
    setDyInfo: function (dyBlocks, inMP) {
        if(!dyBlocks || dyBlocks.length==0){
            return;
        }
        for (var m = 0; m < dyBlocks.length; m++) {
            var block = dyBlocks[m];
            block._SlideCount = block.Animation ? block.Animation.SlideCount : 0;

            var isVert = block.Animation && block.Animation.Direction == 2 ? true : false;
            block._DirectionClass = isVert ? "tmpl-slide-vert" : "tmpl-slide-horz";
            //上下滚动图片最高值
            var vertMaxHeight = 0;
            if (isVert) {
                for (var ci = 0; ci < block.Contents.length; ci++) {
                    var content = block.Contents[ci] ? block.Contents[ci] : {};
                    var hg = content._Height || content.DisplayHeight;
                    if (hg > vertMaxHeight) {
                        vertMaxHeight = hg;
                    }
                }
            }
            if (inMP && vertMaxHeight > 0) {//后台预览宽为320
                vertMaxHeight = vertMaxHeight * 640 / 750;
            }
            if (inMP) {
                block._HeightStyle = isVert && vertMaxHeight > 0 ? "height:" + vertMaxHeight / 2 + "px;" : "";
            }
            else {
                block._HeightStyle = isVert && vertMaxHeight > 0 ? "height:" + vertMaxHeight / 2 * 2 / 75 + "rem;" : "";//*2/75是将px转换为rem
            }

        }
    },


    //获取组件模板
    getPageItemTemplate: function (codeIDs, pageAsse, pageType) {
        var key = pageAsse + (pageType == 2 && pageAsse == 2 ? "_" + pageType : "");
        var dotID = '#' + codeIDs[key];
        return $(dotID).html();
    },

    //准备数据
    getPageItemCData: function (mallID, pageType, pageItem, ucCenterUrl) {
        pageItem.MallID = mallID;
        if (pageItem.PageAsse == 5) {//navi
            pageItem._CenterUrl = ucCenterUrl;
        }
        else if (pageItem.PageAsse == 101) {//userInfo
            var buttonList = pageItem.ButtonList;
            pageItem._UserInfoBgPhotoUrl = pageItem.UserInfoBgPhoto ? util.formatImgUrl(pageItem.UserInfoBgPhoto, 750, 0, 3, 80) : "";
            if (!buttonList || buttonList.length < 3) {
                pageItem._DisplayBtnCount = 0;
            }
            else {
                pageItem._DisplayBtnCount = (buttonList[0].Display ? 1 : 0) + (buttonList[1].Display ? 1 : 0) + (buttonList[2].Display ? 1 : 0);
            }

            var buttonListExt = pageItem.ButtonListExt;
            if (buttonListExt) {
                $(buttonListExt).each(function (i, item) {
                    item.PhotoFullSrc = item.Photo ? MpTools.getImgFullSrc(item.Photo) : "";

                });
            }
        }
        else if (pageItem.PageAsse == 102) {//userCard
            pageItem._ImgKoubei = this._StaticUrls.ImgKoubei;
            pageItem._ImgLoading = this._StaticUrls.ImgLoading;
        }
        else if (pageType == 2 && pageItem.PageAsse == 2 || pageItem.PageAsse == 103) {//uc menu
            var itemList = pageItem.MenuItemList;
            if (!itemList) {
                return;
            }
            if (pageItem.IndexMenuStyle == 103) {
                var classCol = this.getColClass(itemList.length, pageItem.ButtonNumPerRow, pageType);
                pageItem._ClassCol = classCol;
            }
            pageItem._PhotoSrc = util.formatImgUrl(pageItem.Photo, 92, 92, 3, 80, "_raw");

            for (var i in itemList) {
                var menuItem = itemList[i];
                menuItem._PhotoSrc = util.formatImgUrl(menuItem.Photo, 92, 92, 3, 80, "_raw");
            }
        }
    },

    //生成各组件html
    buildPageItemHtmls: function (pageType, mallID, pageItemList, bottomMenu, isPublish, isEncode, ucCenterUrl, codeIDs) {
        var $this = this;
        if (isPublish != 1) {
            return "";
        }

        //设置组件中的url
        PageRes.setPageItemListUrl(mallID, pageItemList);

        //全屏模式：页面只有一个组件且是滚屏，或者只有两个组件一个滚屏一个导航，且滚屏又选了全屏样式时为true
        var navi,fp;
        if (pageItemList.length == 1 && pageItemList[0] && pageItemList[0].PageAsse == 1) {
            fp = pageItemList[0];
        }
        else if (pageItemList.length == 2 && pageItemList[0] && pageItemList[0].PageAsse == 5 && pageItemList[1] && pageItemList[1].PageAsse == 1) {
            navi = pageItemList[0];
            fp = pageItemList[1];
        }

        if (fp) {
            fp._IsFull = fp.FocusPhotoStyle == 3;
            if (navi) {
                navi._IsFull = fp._IsFull;
            }
        }

        var codes = [];
        $(pageItemList).each(function (index, item) {
            var htmlCode = $this.buildPageItemHtml(mallID, pageType, item, isEncode, ucCenterUrl, codeIDs);
            codes.push(htmlCode);
        });

        //bottomMenu
        if (bottomMenu) {
            if (bottomMenu.ItemList) {
                PageRes.setPageItemUrl(mallID, bottomMenu.ItemList);
            }
            var htmlCode = $this.buildPageItemHtml(mallID, pageType, bottomMenu, isEncode, ucCenterUrl, codeIDs);
            codes.push(htmlCode);
        }
        return encodeURIComponent(JSON.stringify(codes));
    },

    //生成单组件html
    buildPageItemHtml: function (mallID, pageType, pageItem, isEncode, ucCenterUrl, codeIDs, inMP) {
        var htmlCode;
       
        var htmlTmpl = this.getPageItemTemplate(codeIDs, pageItem.PageAsse, pageType);
        var dotData = pageItem;
        if (pageItem.PageAsse == 9 || pageItem.PageAsse == 18) {
            dotData = this.getRowCData(pageItem, pageItem.TmplClass, false, inMP);
        }
        else {
            this.getPageItemCData(mallID, pageType, pageItem, ucCenterUrl);
        }

        if (htmlTmpl && dotData) {
            var template = doT.template(htmlTmpl);
            htmlCode = template(dotData);
        }

        htmlCode = htmlCode || "";//空也要占位
        htmlCode = isEncode ? encodeURIComponent(htmlCode) : htmlCode;
        return htmlCode;
    },

    getColClass: function (count, colNum, pageType) {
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

        if (pageType == 2) {
            classCol = classCol.replace("col", "col-md");
        }
        return classCol;
    },

    //获取EJS内容（目前仅用于后台预览）
    getEjs: function (mallID, pageType, pageItem, isPublished, codeIDs, ejsIDs,operateModular) {
        isPublished = isPublished || false; 
        var key = pageItem.PageAsse + (pageType == 2 && pageItem.PageAsse == 2 ? "_" + pageType : "");
        if ((Edit.FunctionModularMenu.OperateModular == 1 || operateModular==1) && pageItem.PageAsse == 2)
        {
            key = "2_2";
        }
        var ejsID = "#" + ejsIDs[key];
        var template = $(ejsID).html();

        var html = "", htmlCode = "";
        if (pageItem.PageAsse == 9 || pageItem.PageAsse == 18) {
            htmlCode = this.buildPageItemHtml(mallID, pageType, pageItem, false, null, codeIDs, true);
            html = new EJS({ text: template }).render({ data: pageItem, isPublished: isPublished, htmlCode: htmlCode });
            html = RowInstance.initBlockIndex($(html));
        }
        else if (pageItem.PageAsse == 14) {
            htmlCode = this.buildPageItemHtml(mallID, pageType, pageItem, false, null, codeIDs, true);
            html = new EJS({ text: template }).render({ data: pageItem, isPublished: isPublished, htmlCode: htmlCode });
        }
         else {
            html = new EJS({ text: template }).render({ data: pageItem, isPublished: isPublished, htmlCode: htmlCode });
        }

        return html;
    },

};