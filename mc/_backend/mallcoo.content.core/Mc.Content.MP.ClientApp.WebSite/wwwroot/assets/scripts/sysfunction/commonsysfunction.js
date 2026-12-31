//统一系统功能组件
//使用场景一：同一页面有多个对象关联系统功能组件，可动态增减，任一时刻仅显示当前激活对象的系统功能，共用一个系统功能组件的展现，但是系统功能组件数据各自独立。
//使用场景二：同一页面有多个对象关系系统功能组件，可动态增减，多个系统功能同时展现，各自独立。

(function () {
    var _mallID = 0;
    var _optionList = [];
    //临时分类集合
    var CategoryList = {};

    window.curCommonSysfunction = null;//当前正在操作的系统功能组件（一个页面可能有一个或多个系统功能组件，但只有一个当前正在操作的）
    window.mc_sysfunction_template = null;//html模板数据
    var mc_sysfunction_domainurl = null;
    var mc_sysfunction_modal = null;

    // CommonSysfunction object，index从0开始
    var CommonSysfunction = function (element, index) {
        index = index || 0;
        this.index = index;
        this.element = $(element);
        this.sysfunctionResID = null;//系统功能资源ID，未保存过的为null，可以通过>0来判断是否存在

        if (mc_sysfunction_modal == null) {
            mc_sysfunction_modal = $('.mc-sysfunction-modal');
        }
        else {//仅需要一个全局modal
            this.element.find('.mc-sysfunction-modal').remove();
        }
        this.element_cmstype = this.element.find('.radio-inline [name=mc-sysfunction-cmstype]');
        this.element_cmstype.attr("name", "mc-sysfunction-cmstype" + index);//增加序号
        this.element_funtionurl = this.element.find(".mc-sysfunction-funtionurl");//自定义链接
        this.element_first = this.element.find(".mc-sysfunction-first");
        this.element_second = this.element.find(".mc-sysfunction-second");
        this.element_category = this.element.find(".mc-sysfunction-category");
        this.element_detail = this.element.find(".mc-sysfunction-detail");

        //bind event
        this.element_cmstype.on({ 'click': $.proxy(this.changeCmsType, this) });
        this.element_funtionurl.on({ 'blur': $.proxy(this.changeUrl, this) });
        this.element_first.on({ 'change': $.proxy(this.changeFirst, this) });
        this.element_second.on({ 'change': $.proxy(this.changeSecond, this) });
        this.element_category.on({ 'change': $.proxy(this.changeCategory, this) });
        this.element_detail.on({ 'click': $.proxy(this.clickDetail, this) });

        //自定义变更事件
        this.onCustomerChange = null;
    };

    CommonSysfunction.prototype = {
        constructor: CommonSysfunction,

        //变更功能-打开内容类型
        changeCmsType: function (e) {
            var cmsType = $(e.target).val();
            var rowUrl = this.element.find(".row:eq(1)");
            var rowSysfunc = this.element.find(".row:eq(2)");

            rowSysfunc.hide();
            rowUrl.hide();
            if (cmsType == 1) {
                this.element_first.val("");
                this.element_first.trigger("change");
                rowSysfunc.show();
            }
            else if (cmsType == 2) {
                rowUrl.show();
            }

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        changeUrl: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        changeFirst: function (e) {
            this.element_second.closest("div").hide();
            this.element_category.closest("div").hide();
            this.element_detail.closest("div").hide();

            var optiontype = this.element_first.find("option:selected").data("optiontype");
            if (optiontype != 1) {//SysFuncOptionType.Label 只有标签类型才显示第二级选项
                this.element_second.empty();
                this.element_category.empty();
                this.element_detail.empty();

                if (typeof (this.onCustomerChange) == "function") {
                    this.onCustomerChange();
                }
                return;
            }

            var html = '<option value="">请选择</option>';
            var val = this.element_first.val();
            var jsevent = "";
            if (val != "") {
                $(_optionList).each(function (index, item) {
                    if (item.MSysfunction == val) {
                        $(item.ChildrenList).each(function (subIndex, subItem) {
                            jsevent = "";
                            if (subItem.OptionType == 3) {//jsevent
                                jsevent = 'data-jsevent="' + subItem.JsEvent + '"';
                            }
                            html += '<option value="' + subItem.MSysfunction + '" data-optiontype="' + subItem.OptionType + '" " ' + jsevent + '>' + subItem.Name + '</option>';
                        });
                    }
                });
            }

            this.element_second.closest("div").show();
            this.element_second.empty();
            this.element_second.html(html);

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }

            this.element_second.trigger("change");
        },

        changeSecond: function (e) {
            var optiontype = this.element_second.find("option:selected").data("optiontype");
            var val = this.element_second.val();

            this.element_category.closest("div").hide();
            this.element_detail.closest("div").hide();
            if (optiontype == 4) {//分类，对应枚举SysFuncOptionType.Category
                this.element_category.closest("div").show();
                this.loadCategory(_mallID, val);
            }
            else if (optiontype == 6) {//详情Detail
                this.element_detail.html('<option value="">请选择</option>');
                this.element_detail.closest("div").show();
            }
            else {
            }

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        changeCategory: function (e) {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //点击详情下拉列表
        clickDetail: function (e) {
            var lastSearchType = mc_sysfunction_modal.find(".mc-sysfunction-searchtype").val();
            var searchType = this.element_second.val();

            if (searchType == lastSearchType) {
                mc_sysfunction_modal.modal('show');
            }
            else {
                //清空上次的详情列表
                mc_sysfunction_modal.find('.mc-sysfunction-list').empty();

                var title = this.element_second.find("option:selected").text();
                mc_sysfunction_modal.find(".mc-sysfunction-searchtype").val(this.element_second.val());
                mc_sysfunction_modal.find('.modal-title').text(title);
                mc_sysfunction_modal.modal('show');
            }
            curCommonSysfunction = this;

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //搜索详情列表
        searchData: function (pageIndex) {

            var pageContent = $('.mc-sysfunction-list');
            App.blockUI(pageContent, false);

            var postData = {
                mallId: _mallID,
                type: this.element_second.val(),
                keyword: $(".mc-sysfunction-keyword").val(),
                jsFunc: "mc_sysfunction_searchData",
                pageIndex: (pageIndex == null) ? 1 : pageIndex,
                pageSize: App.PageSize
            };

            $.ajax({
                type: "POST",
                xhrFields: { withCredentials: true },
                data: postData,
                url: mc_sysfunction_domainurl + "Sysfunction/SysfunctionListView",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        pageContent.html(res);
                    } else {
                        pageContent.html("暂无数据");
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        },

        //选择详情，如活动详情等
        choose: function (id, title, pic, url, startTime, endTime, content) {
            content = decodeURIComponent(content);
            content = content.replace(new RegExp(/(\+)/g), ' ');
            content = decodeURI(content);

            var html = "<option value=\"" + id + "\">" + title + "</option>";
            mc_sysfunction_modal.modal('hide');
            this.element_detail.html(html);

            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //加载分类
        loadCategory: function (mallID, sysfunction) {
            var PostData = {};
            PostData.mallID = mallID;
            PostData.mSysfunction = sysfunction;
            var that = this;
            $.ajax({
                type: "POST",
                async: false,
                xhrFields: { withCredentials: true },
                data: PostData,
                url: mc_sysfunction_domainurl + "Sysfunction/GetSysfuncCategoryList/",//"/Promotion/GetPromotionCategoryList/",//
                success: function (res) {
                    //判断是否获取成功
                    if (res.success) {
                        var html = "<option></option>";
                        //取得活动分类数据
                        CategoryList = res.data;
                        that.showCategory(CategoryList);
                    } else {
                        App.showTips("获取分类列表失败");
                    }
                },
                error: function (res) {
                    App.showTips("网络异常，获取分类列表失败；" + res.responseText);
                }
            });
        },

        //根据数据展现分类
        showCategory: function (categoryList) {
            var $ddl = this.element_category;
            var html = "<option></option>";
            //是否禁用一级分类
            var isDisabled = false;
            var option = "";
            //循环组装数据
            $(categoryList).each(function (index, item) {
                //先取得一级分类
                if (item.Level == 1) {

                    //循环遍历集合判断一级分类下是否存在二级分类
                    $(categoryList).each(function (index1, item1) {
                        if (item1.ParentID == item.ID) {
                            //isDisabled = true;
                            option += "<option class=\"optionchild\" value=\"" + item1.ID + "\" data-parentID=\"" + item.ID + "\" >" + item1.Name + "</option>";
                        }
                    });

                    //判断是否禁用一级分类
                    if (isDisabled) {
                        html += "<option class=\"optiongroup\" disabled value=\"" + item.ID + "\">" + item.Name + "</option>";
                    } else {
                        html += "<option class=\"optiongroup\" value=\"" + item.ID + "\">" + item.Name + "</option>";
                    }

                    html += option;
                    option = "";
                    isDisabled = false;
                }
            });
            $ddl.html(html);
            $ddl.select2({
                placeholder: "选择一个分类"//需要一个<option></option>才会起效
                //allowClear: true
            });
        },

        //获取选择结果
        getResult: function (index) {
            index = index || 0;

            var _msg0 = "未选择打开内容！";
            var _msg = "未选择系统功能！";

            //获取数据
            var result = {
                success: false,
                err: "",
                ID: this.sysfunctionResID || 0,
                MallID: _mallID,
                CmsType: this.element_cmstype.parent().find(":checked").val(),
                Url: null,
                OptionType: null,
                OptionLevel1: this.element_first.val(),
                OptionLevel2: this.element_second.val(),
                TypeLevel1: this.element_first.find("option:selected").data("optiontype"),
                TypeLevel2: this.element_second.find("option:selected").data("optiontype"),
                CategoryID: null,
                SubCategoryID: null,
                RefID: null,
                RefName: null,
                JsEvent: null,
                ResDesc: "",//文本结果，如：活动>活动分类>某分类
            };
            if (!result.CmsType) {
                result.CmsType = null;
            }

            if (this.element_first.closest("div").is(":hidden")) {
                result.OptionLevel1 = null;
                result.TypeLevel1 = null;
            }
            if (this.element_second.closest("div").is(":hidden")) {
                result.OptionLevel2 = null;
                result.TypeLevel2 = null;
            }

            if (result.TypeLevel2 == 4) {//分类
                var $cate = this.element_category.find("option:selected");
                if (!$cate) {
                    result.err = "请选择系统功能的分类！";
                    return result;
                }

                if ($cate.hasClass("optiongroup")) {//一级分类
                    result.CategoryID = $cate.val();
                }
                else {//二级分类
                    result.CategoryID = $cate.data("parentid");
                    result.SubCategoryID = $cate.val();
                }
            }
            else if (result.TypeLevel2 == 6) {//详情Detail
                result.RefID = this.element_detail.find("option:selected").val();
                result.RefName = this.element_detail.find("option:selected").text();
            }




            //没选择CmsType
            if (!result.CmsType || (result.CmsType != 1 && result.CmsType != 2)) {
                result.err = _msg;
                return result;
            }

            //选择了自定义链接
            if (result.CmsType == 2) {
                result.Url = this.element_funtionurl.val();

                if (Tools.isURL(result.Url)) {
                    result.OptionType = 0;
                    result.ResDesc = result.Url;
                    result.success = true;
                }
                else {
                    result.OptionType = 0;
                    result.ResDesc = result.Url;
                    result.success = true;
                }
                return result;
            }


            //选择了系统功能的各个情况
            if (!result.OptionLevel1) {//未选一级
                result.err = _msg;
            }
            else {//选了一级
                if (result.TypeLevel1 == 2 || result.TypeLevel1 == 3) {//仅第一选项时，url或jsevent
                    result.OptionType = result.TypeLevel1;
                    result.ResDesc = this.element_first.find("option:selected").text();
                    result.success = true;
                }
                else {//二级
                    if (!result.OptionLevel2) {//未选二级
                        result.err = _msg;
                    }
                    else {//选了二级
                        if (result.TypeLevel2 == 2 || result.TypeLevel2 == 3) {//第二选项为url或jsevent时
                            result.OptionType = result.TypeLevel2;
                            if (result.TypeLevel2 == 3) {
                                result.JsEvent = this.element_second.find("option:selected").data("jsevent");
                            }
                            result.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text();
                            result.success = true;
                        }
                        else if (result.CategoryID) {//选了具体分类（选了二级时，一级也肯定有值的）
                            if (!result.SubCategoryID) {
                                result.OptionType = 4;//一级分类
                            }
                            else {
                                result.OptionType = 5;//二级分类
                            }
                            result.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text() + ">"
                                + this.element_category.find("option:selected").text();
                            result.success = true;
                        }
                        else if (result.RefID) {//选了具体详情
                            result.OptionType = 6;
                            result.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text() + ">"
                                + this.element_detail.find("option:selected").text();
                            result.success = true;
                        }
                        else {
                            result.err = _msg;
                        }
                    }
                }
            }

            return result;
        },

        //给组件赋值，一般在编辑时用于初始化赋值
        setValue: function (initData) {
            if (!initData || !initData.CmsType) {
                this.resetState();
                return false;
            }
            this.sysfunctionResID = initData.ID;

            if (initData.CmsType == 2) {
                this.element_funtionurl.val(initData.Url);
                $(this.element_cmstype[1]).trigger("click");
            }
            else if (initData.CmsType == 1) {
                this.element_funtionurl.val("");
                $(this.element_cmstype[0]).trigger("click");
                this.element_first.val(initData.OptionLevel1);
                this.element_first.trigger("change");

                this.element_second.val(initData.OptionLevel2);
                this.element_second.trigger("change");

                var $ddl = this.element_category;//select2好像要基于id，试过基于class重新select2失效
                if (initData.OptionType == 4) {//一级分类
                    $ddl.data('select2').val([initData.CategoryID]);
                }
                else if (initData.OptionType == 5) {//二级分类
                    $ddl.data('select2').val([initData.SubCategoryID]);
                }
                else if (initData.OptionType == 6) {//详情
                    var html = "<option value=\"" + initData.RefID + "\">" + initData.RefName + "</option>";
                    $(".mc-sysfunction-detail").html(html);
                }
            }
            return true;
        },

        //重置组件为没有任何选择的状态
        resetState: function () {
            $(this.element_cmstype[0]).attr("checked", false);
            $(this.element_cmstype[1]).attr("checked", false);
            //this.changeCmsType(this);
            var rowUrl = this.element.find(".row:eq(1)");
            var rowSysfunc = this.element.find(".row:eq(2)");
            rowSysfunc.hide();
            rowUrl.hide();

            this.doCustomerChangeFunction();
        },

        doCustomerChangeFunction: function () {
            if (typeof (this.onCustomerChange) == "function") {
                this.onCustomerChange();
            }
        },

        //获取结果
        getFinalURL: function (index) {
            var myRes = null;
            $.ajax({
                type: "Post",
                async: false,
                xhrFields: { withCredentials: true },
                //data:postData,
                url: mc_sysfunction_domainurl + "sysfunction/GetSysfunctionUrl?mallID=" + _mallID + "&resID=" + this.sysfunctionResID,
                success: function (res) {
                    if (res.success) {
                        //App.showTips('URL：' + res.data, 5000);
                        myRes = { success: true, err: '', data: res.data };
                    }
                    else {
                        //App.showTips(res.err);
                        myRes = { success: false, err: res.err };
                    }
                },
                error: function (res) {
                    myRes = { success: false, err: '加载数据失败!' };
                    //App.showTips('加载数据失败!');
                }
            });

            return myRes;
        },



    };

    //初始化
    //$.fn.commonSysfunction = function (sysfunctionDomain, mallID, isEdit, sysfunctionResIDList, changeFunction) {
    //option = {domain:"",mallID:10002,isEdit:false,resList:[],resIDList:[],change:function(){}}//有resList时优先采用，没有resList时采用resIDList
    $.fn.commonSysfunction = function (option) {
        mc_sysfunction_domainurl = option.domain;
        _mallID = option.mallID;
        window.choose = choose;//选择详情
        window.mc_sysfunction_searchData = mc_sysfunction_searchData;//按关键字查找详情

        $(".mc-sysfunction-searchdetail").live("click", function () {
            mc_sysfunction_searchData();
        });
        option.isEdit = option.isEdit || false;
        if (option.isEdit == true) {
            if (option.resList && option.resList.length > 0) {//有resList时优先采用
                ;
            }
            else if (option.resIDList && option.resIDList.length > 0) {//没有resList时采用resIDList
                option.resList = getSysfunctionResList(option.resIDList);
            }
        }
        commonSysfunctionEx(this, option);
    };

    //初始化
    commonSysfunctionEx = function (e, option) {

        return e.each(function (index) {
            var $this = $(this);
            var data = $this.data('commonsysfunction');

            getSysfunctionTemplate(option.mallID, function () {
                if (!data) {
                    $this.append(mc_sysfunction_template);
                    $this.find(".mc-sysfunction-hdoptionList").remove();
                    var commonSysfunction = new CommonSysfunction($this[0], index);
                    $this.data('commonsysfunction', (data = commonSysfunction));

                    if (option.isEdit == true && option.resList) {
                        commonSysfunction.setValue(option.resList[index]);
                    }

                    commonSysfunction.onCustomerChange = option.onChange;
                }
            });
        });
    };

    //给所有系统功能组件设置值
    $.fn.setAllCommonSysfunction = function (sysfunctionResIDList) {
        var errIndexList = [];

        var resList = null;
        if (sysfunctionResIDList && sysfunctionResIDList.length > 0) {
            var resList = getSysfunctionResList(sysfunctionResIDList);
            if (resList) {
                this.each(function (index) {
                    var commonSysfunction = $(this).data("commonsysfunction");
                    var isOk = commonSysfunction.setValue(resList[index]);
                    if (!isOk) {
                        errIndexList.push(index);
                        console.error("系统功能设置失败，index=" + index);
                    }
                });
            }
        }

        return errIndexList;
    };

    //给单个系统功能组件设置值，如果sysfunctionRes有值则优先，否则使用sysfunctionResID
    $.fn.setCommonSysfunction = function (index, sysfunctionRes, sysfunctionResID) {
        index = index || 0;
        var $this = $(this[index]);
        var commonSysfunction = $this.data("commonsysfunction");

        if (commonSysfunction) {
            if (!sysfunctionRes && !sysfunctionResID) {//清空所有选择
                commonSysfunction.resetState();
                return true;
            }
            if (sysfunctionRes) {
                var isOk = commonSysfunction.setValue(sysfunctionRes);
                return isOk;
            }
            else if (sysfunctionResID) {
                var resList = getSysfunctionResList([sysfunctionResID]);
                if (resList && resList.length > 0) {
                    var isOk = commonSysfunction.setValue(resList[0]);
                    return isOk;
                }
            }
        }

        if (sysfunctionRes || sysfunctionResID > 0) {
            console.error("系统功能设置失败，index=" + index);
        }
        return false;
    };

    //清空所有选择
    $.fn.emptyCommonSysfunction = function (index) {
        return this.setCommonSysfunction(index);
    }

    //获取选择结果，当同一页面有多个系统功能组件时，传入参数index以确定第几个系统功能组件，从0开始，不传入则默认为0
    $.fn.getSysfunctionResult = function (index) {
        index = index || 0;

        var $this = $(this[index]);
        if (!$this) {
            return { success: false, err: "index参数有误" };
        }
        var commonSysfunction = $this.data("commonsysfunction");
        if (!commonSysfunction) {
            return { success: false, err: "index参数有误" };
        }

        return commonSysfunction.getResult();
    };


    //解释系统功能url，当同一页面有多个系统功能组件时，传入参数index以确定第几个系统功能组件，从0开始，不传入则默认为0
    $.fn.getSysfunctionFinalURL = function (index) {
        index = index || 0;

        var $this = $(this[index]);
        if (!$this) {
            return { success: false, err: "index参数有误" };
        }
        var commonSysfunction = $this.data("commonsysfunction");
        if (!commonSysfunction) {
            return { success: false, err: "index参数有误" };
        }

        return commonSysfunction.getFinalURL(index);
    }

    //保存系统功能组件，返回系统功能组件ID列表，修改时返回原有ID
    $.fn.updateSysfunctionRes = function (index) {
        var $this = this;
        var resultList = [];
        var length = this.length;

        index = index || -1;
        if (index >= 0) {
            var $this = $(this[index]);
            if (!$this) {
                return { success: false, err: "index参数有误" };
            }
            var commonSysfunction = $this.data("commonsysfunction");
            if (!commonSysfunction) {
                return { success: false, err: "index参数有误" };
            }

            var result = commonSysfunction.getResult(index);
            if (result.success == true) {
                resultList.push(result);
            }
            else {
                return { success: false, err: result.err };
            }
        }
        else {//不传入index，默认保存所有
            index = 0;
            for (; index < length; index++) {
                var $this = $(this[index]);
                if (!$this) {
                    return { success: false, err: "index参数有误" };
                }
                var commonSysfunction = $this.data("commonsysfunction");
                if (!commonSysfunction) {
                    return { success: false, err: "index参数有误" };
                }

                var result = commonSysfunction.getResult(index);
                if (result.success == true) {
                    resultList.push(result);
                }
                else {
                    return { success: false, err: result.err };
                }
            }
        }

        if (resultList.length > 0) {//保存到库
            var resEnd = { success: false };
            $.ajax({
                type: "POST",
                xhrFields: { withCredentials: true },
                //crossDomain: true,
                async: false,
                data: { updateList: resultList },
                url: mc_sysfunction_domainurl + "sysfunction/UpdateSysfunctionRes",
                success: function (res) {
                    resEnd = { success: true, err: "", data: res.Data };
                },
                error: function (res) {
                    resEnd = { success: false, err: res.err };
                }
            });
            return resEnd;
        }
        else {
            return { success: false, err: "没有找到要保存的系统功能" };
        }
    }

    //搜索详情列表
    var mc_sysfunction_searchData = function (pageIndex) {
        curCommonSysfunction.searchData(pageIndex);
    }

    //选择详情，如活动详情等
    var choose = function (id, title, pic, url, startTime, endTime, content) {
        curCommonSysfunction.choose(id, title, pic, url, startTime, endTime, content)
    };


    var getSysfunctionTemplate = function (mallID, func) {
        if (mc_sysfunction_template != null) {
            if (typeof (func) == "function") {
                func();
            }
            return;
        }

        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: mc_sysfunction_domainurl + "sysfunction/commonsysfunction?mallid=" + mallID,
            success: function (res) {
                mc_sysfunction_template = res;
                _optionList = JSON.parse($(mc_sysfunction_template).find(".mc-sysfunction-hdoptionList").val());
                $(mc_sysfunction_template).find(".mc-sysfunction-hdoptionList").val("");//清空传值hidden

                if (typeof (func) == "function") {
                    func();
                }
            },
            error: function (res) {
                App.showTips('加载数据失败!');
            }
        });
    }

    //根据ID获取资源列表
    var getSysfunctionResList = function (sysfunctionResIDList) {
        if (!sysfunctionResIDList) {
            return null;
        }

        var list = null;
        $.ajax({
            type: "POST",
            xhrFields: { withCredentials: true },
            async: false,
            //crossDomain: true,
            data: { resIDList: sysfunctionResIDList },
            url: mc_sysfunction_domainurl + "sysfunction/GetSysfunctionResList",
            success: function (res) {
                list = res.data;
            },
            error: function (res) {
            }
        });
        return list;
    };

    return {
    };
})();
