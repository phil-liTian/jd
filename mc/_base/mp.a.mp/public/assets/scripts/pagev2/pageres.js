
PageRes = {
    getSysResItemList: function (pageItem) {
        var resItemList = [];
        switch (pageItem.PageAsse) {
            case 1:
                resItemList = pageItem.PhotoInfoList;
                break;

            case 2:
                resItemList = pageItem.MenuItemList;
                break;

            case 5:
                resItemList.push(pageItem);
                if (pageItem.SideBarButtonList) {
                    resItemList = resItemList.concat(pageItem.SideBarButtonList);
                }
                break;

            case 9://通用行
                if (!pageItem.Blocks) {
                    break;
                }
                $(pageItem.Blocks).each(function (bIndex, bItem) {
                    if (!bItem.Contents) {
                        return true;
                    }
                    //resItemList = resItemList.concat(bItem.Contents);
                    // 对象转json  引用类型转
                    var _bItemContents = JSON.stringify(bItem.Contents);
                    var _jsonContents = $.parseJSON(_bItemContents);
                    //如果选择的是这些图片模板标题不展示
                    if ($.inArray(pageItem.TemplateID, [107, 112, 105, 101, 125, 116, 109, 126, 119, 120, 121]) > -1) {
                        // 如果是选择的这些图片模板 则去掉Html标题字段

                        if (_jsonContents.length > 0) {
                            for (var i = 0; i < _jsonContents.length; i++) {
                                _jsonContents[i].Title = '';
                            }
                        }
                    }
                    resItemList = resItemList.concat(_jsonContents);
                })
                break;

            default:
                break;
        }
        if (resItemList && resItemList.length > 0 && !resItemList[0]) {
            return [];
        }
        return resItemList;
    },

    //获取url
    GetSysfunctionUrlList: function (mallID, resIDs) {
        var list;
        $.ajax({
            type: "POST",
            async: false,
            contentType: "application/json",
            data: JSON.stringify( { mallID: mallID, resIDList: resIDs }),
            url: "/api/mp/Sysfunction/GetSysfunctionUrlList",
            success: function (res) {
                list = res.d;
            },
            err: function (res) { },
        });

        return list;
    },

    //从列表中根据ID取Url
    getSysResUrlByID: function (array, resID) {
        var res;
        $(array).each(function (index, item) {
            if (item.SysfunctionResID == resID) {
                res = item;
                return;
            }
        });
        return res;
    },

    setPageItemListUrl: function (mallID, pageItemList) {
        var $this = this;
        var sysResIDList = [];
        var resItemList = [];
        var navis = [];
        $(pageItemList).each(function (index, item) {
            var aItems = $this.getSysResItemList(item);
            resItemList = resItemList.concat(aItems);
        });

        //获取有sysfunctionResID的项
        $(resItemList).each(function (index, item) {
            if (item.SysfunctionResID > 0) {
                sysResIDList.push(item.SysfunctionResID);
            }
        });
        if (sysResIDList.length == 0) {
            return;
        }
        //获取sysResID对应的url
        var urlList = $this.GetSysfunctionUrlList(mallID, sysResIDList);

        //设置pageItem的Url
        $(resItemList).each(function (index, item) {
            if (item.SysfunctionResID > 0) {
                //设置
                var urlObj = $this.getSysResUrlByID(urlList, item.SysfunctionResID);
                if (urlObj) {
                    item.Url = item.Url || item.url || urlObj.Url || urlObj.url ;
                    item.TarOption = item.TarOption || item.tarOption || urlObj.TarOption || urlObj.tarOption || "";
                    //去掉shop/detail带_st_type的情况
                    if (item.TarOption == 52 && item.Url.indexOf("shop/detail") >= 0 && item.Url.indexOf("&_st_type") >= 0) {
                        var stIndex = item.Url.indexOf("&_st_type");
                        item.Url = item.Url.substring(0, stIndex);
                    }
                }
            }
        });
    },

    setPageItemUrl: function (mallID, resItemList) {
        var $this = this;
        var sysResIDList = [];
        //获取有sysfunctionResID的项
        $(resItemList).each(function (index, item) {
            if (item.SysfunctionResID > 0) {
                sysResIDList.push(item.SysfunctionResID);
            }
        });

        if (sysResIDList.length == 0) {
            return;
        }
        //获取sysResID对应的url
        var urlList = $this.GetSysfunctionUrlList(mallID, sysResIDList);

        //设置pageItem的Url
        $(resItemList).each(function (index, item) {
            if (item.SysfunctionResID > 0) {
                //设置
                var urlObj = $this.getSysResUrlByID(urlList, item.SysfunctionResID);
                if (urlObj) {
                    item.Url = item.Url || item.url || urlObj.Url || urlObj.url;
                    item.TarOption = item.TarOption || item.tarOption || urlObj.TarOption || urlObj.tarOption || "";
                }
            }
        });
    },
}