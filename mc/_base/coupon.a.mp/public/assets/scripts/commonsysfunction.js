(function() {
    var r = 0, s = [], h = !1, c = {}, v;
    window.curCommonSysfunction = null;
    window.mc_sysfunction_template = null;
    var t = null
      , n = null
      , u = {
        MallGrouponCategory: 22,
        MallGrouponDetail: 23,
        ProductDetail: 184
    }
      , e = function(t, i) {
        i = i || 0;
        this.index = i;
        this.element = $(t);
        this.sysfunctionResID = null;
        n == null ? n = $(".mc-sysfunction-modal") : this.element.find(".mc-sysfunction-modal").remove();
        this.element_cmstype = this.element.find(".radio-inline [name=mc-sysfunction-cmstype]");
        this.element_cmstype.attr("name", "mc-sysfunction-cmstype" + i);
        this.element_funtionurl = this.element.find(".mc-sysfunction-funtionurl");
        this.element_first = this.element.find(".mc-sysfunction-first");
        this.element_second = this.element.find(".mc-sysfunction-second");
        this.element_category = this.element.find(".mc-sysfunction-category");
        this.element_detail = this.element.find(".mc-sysfunction-detail");
        this.element_miniprogram_appid = this.element.find(".mc-sysfunction-miniprogram-appid");
        this.element_miniprogram_path = this.element.find(".mc-sysfunction-miniprogram-path");
        this.element_miniprogram_extradata = this.element.find(".mc-sysfunction-miniprogram-extradata");
        this.element_cmstype.on({
            click: $.proxy(this.changeCmsType, this)
        });
        this.element_funtionurl.on({
            blur: $.proxy(this.changeUrl, this)
        });
        this.element_miniprogram_appid.on({
            blur: $.proxy(this.changeMiniprogramAppid, this)
        });
        this.element_miniprogram_path.on({
            blur: $.proxy(this.changeMiniprogramPath, this)
        });
        this.element_miniprogram_extradata.on({
            blur: $.proxy(this.changeMiniprogramExtradata, this)
        });
        if (h) {
            this.element_funtionurl.on({
                keyup: $.proxy(this.changeUrl, this)
            });
            this.element_miniprogram_appid.on({
                keyup: $.proxy(this.changeMiniprogramAppid, this)
            });
            this.element_miniprogram_path.on({
                keyup: $.proxy(this.changeMiniprogramPath, this)
            });
            this.element_miniprogram_extradata.on({
                keyup: $.proxy(this.changeMiniprogramExtradata, this)
            })
        }
        this.element_first.on({
            change: $.proxy(this.changeFirst, this)
        });
        this.element_second.on({
            change: $.proxy(this.changeSecond, this)
        });
        this.element_category.on({
            change: $.proxy(this.changeCategory, this)
        });
        this.element_detail.on({
            click: $.proxy(this.clickDetail, this)
        });
        this.onCustomerChange = null
    };
    e.prototype = {
        constructor: e,
        changeCmsType: function(n) {
            var t = $(n.target).val()
              , i = this.element.find(".row:eq(1)")
              , r = this.element.find(".row:eq(2)")
              , u = this.element.find(".row:eq(3)");
            r.hide();
            i.hide();
            u.hide();
            t == 1 ? (this.element_first.val(""),
            this.element_first.trigger("change"),
            r.show()) : t == 2 ? i.show() : t == 3 && u.show();
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        changeUrl: function() {
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        changeMiniprogramAppid: function() {
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        changeMiniprogramPath: function() {
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        changeMiniprogramExtradata: function() {
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        changeFirst: function() {
            var t;
            if (this.element_second.closest("div").hide(),
            this.element_category.closest("div").hide(),
            this.element_detail.closest("div").hide(),
            t = this.element_first.find("option:selected").data("optiontype"),
            t != 1) {
                this.element_second.empty();
                this.element_category.empty();
                this.element_detail.empty();
                typeof this.onCustomerChange == "function" && this.onCustomerChange();
                return
            }
            var i = '<option value="">请选择<\/option>'
              , r = this.element_first.val()
              , n = "";
            r != "" && $(s).each(function(t, u) {
                u.MSysfunction == r && $(u.ChildrenList).each(function(t, r) {
                    n = "";
                    r.OptionType == 3 && (n = 'data-jsevent="' + r.JsEvent + '"');
                    i += '<option value="' + r.MSysfunction + '" data-optiontype="' + r.OptionType + '" " ' + n + ">" + r.Name + "<\/option>"
                })
            });
            this.element_second.closest("div").show();
            this.element_second.empty();
            this.element_second.html(i);
            typeof this.onCustomerChange == "function" && this.onCustomerChange();
            this.element_second.trigger("change")
        },
        changeSecond: function() {
            var n = this.element_second.find("option:selected").data("optiontype")
              , t = this.element_second.val();
            this.element_category.closest("div").hide();
            this.element_detail.closest("div").hide();
            n == 4 ? (this.element_category.closest("div").show(),
            this.loadCategory(r, t)) : n == 6 && (this.element_detail.html('<option value="">请选择<\/option>'),
            this.element_detail.closest("div").show());
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        changeCategory: function() {
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        clickDetail: function() {
            var r = n.find(".mc-sysfunction-searchtype").val(), t = this.element_second.val(), i;
            $("#FuncItemName").focus();
            t == r ? t != 231 && t != "231" ? n.modal("show") : (n.find(".mc-sysfunction-keyword").val(""),
            n.find(".mc-sysfunction-list").empty(),
            i = this.element_second.find("option:selected").text(),
            n.find(".mc-sysfunction-searchtype").val(this.element_second.val()),
            n.find(".modal-title").text(i),
            n.modal("show")) : (n.find(".mc-sysfunction-keyword").val(""),
            n.find(".mc-sysfunction-list").empty(),
            i = this.element_second.find("option:selected").text(),
            n.find(".mc-sysfunction-searchtype").val(this.element_second.val()),
            n.find(".modal-title").text(i),
            n.modal("show"));
            curCommonSysfunction = this;
            (t == "231" || t != r) && l(null, this.element_detail.val(), !0);
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        searchData: function(n, i, f) {
            var c = $(".mc-sysfunction-list"), e, o, s, h, l;
            App.blockUI(c, !1);
            e = "";
            o = "";
            $(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") > -1 && this.element_second.val() == u.ProductDetail && (e = $(".mc-sysfunction-shoId").data("select2").val(),
            o = $(".mc-sysfunction-channelId").data("select2").val(),
            e = e == "全部" ? "" : e,
            o = o == "全部" ? "" : o);
            s = {
                mallId: r,
                type: this.element_second.val(),
                keyword: $(".mc-sysfunction-keyword").val(),
                categoryId: $(".mc-sysfunction-categoryId").val(),
                dataType: $(".mc-sysfunction-type").val(),
                jsFunc: "mc_sysfunction_searchData",
                shopId: e,
                channelId: o,
                pageIndex: n == null ? 1 : n,
                pageSize: App.PageSize
            };
            h = this;
            s.type == "231" ? ($(".tuanClass").css("display", "none"),
            $(".shopClass").css("display", "none"),
            $(".wechatClass").css("display", "inline-block"),
            $(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") > -1 && (e = $(".mc-sysfunction-shoId").data("select2").val(),
            e = e == "全部" ? "" : e,
            e == null ? "" : e),
            f && $(".mc-sysfunction-wechatId").val(i),
            l = {
                mallId: r,
                pageIndex: n == null ? 1 : n,
                pageSize: App.PageSize,
                id: f == null ? $(".mc-sysfunction-wechatId").val() : i,
                kfAttribute: $(".mc-sysfunction-kfAttribute").val(),
                kfType: $(".mc-sysfunction-kfType").val(),
                scene: $(".mc-sysfunction-scene").val(),
                shopId: e,
                shopName: "",
                kfName: $(".mc-sysfunction-keyword").val()
            },
            $.ajax({
                type: "POST",
                xhrFields: {
                    withCredentials: !0
                },
                url: t + "api/enterprisewx/corpKf/moduleList",
                dataType: "json",
                data: JSON.stringify(l),
                headers: {
                    "Content-Type": "application/json",
                    Cookie: "mp_session=" + v("mp_session")
                },
                success: function(n) {
                    n.m == 1 && (s.WechatTotalCount = n.d.data.totalCount,
                    s.WechatCustomes = n.d.data.data,
                    h.searcList(s, h, c))
                },
                error: function() {
                    App.unblockUI(c);
                    App.showTips("查询企微客服失败，请重试！")
                }
            })) : h.searcList(s, h, c)
        },
        searcList: function(n, i, f) {
            n.type == u.MallGrouponDetail ? ($(".shopClass").css("display", "none"),
            $(".wechatClass").css("display", "none"),
            $(".tuanClass").css("display", "inline-block")) : n.type == u.ProductDetail ? ($(".tuanClass").css("display", "none"),
            $(".wechatClass").css("display", "none"),
            $(".shopClass").css("display", "inline-block")) : n.type == "231" ? ($(".tuanClass").css("display", "none"),
            $(".shopClass").css("display", "none"),
            $(".wechatClass").css("display", "inline-block")) : ($(".tuanClass").css("display", "none"),
            $(".shopClass").css("display", "none"),
            $(".wechatClass").css("display", "none"));
            $.ajax({
                type: "POST",
                xhrFields: {
                    withCredentials: !0
                },
                data: n,
                url: t + "Sysfunction/SysfunctionListView",
                success: function(t) {
                    App.unblockUI(f);
                    n.type == "231" ? $(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") == -1 && i.shopSelect(r, $(".mc-sysfunction-shoId"), n.shopId) : n.type == u.MallGrouponDetail ? i.tuanCategorySelect(r, u.MallGrouponCategory, $(".mc-sysfunction-categoryId"), n.categoryId) : n.type == u.ProductDetail && $(".mc-sysfunction-shoId").length > 0 && $(".mc-sysfunction-shoId").html().indexOf("select2") == -1 && (i.shopSelect(r, $(".mc-sysfunction-shoId"), n.shopId),
                    i.channelSelect($(".mc-sysfunction-channelId"), n.channelId));
                    t != null && t != "" ? f.html(t) : f.html("暂无数据")
                },
                error: function() {
                    App.unblockUI(f);
                    App.showTips("操作失败，请重试！")
                }
            })
        },
        tuanCategorySelect: function(n, i, r, u) {
            var f = {}, e;
            f.mallID = n;
            f.mSysfunction = i;
            e = this;
            $.ajax({
                type: "POST",
                "async": !1,
                xhrFields: {
                    withCredentials: !0
                },
                data: f,
                url: t + "Sysfunction/GetSysfuncCategoryList/",
                success: function(n) {
                    n.success ? (e.showSearchCategory(n.data, r),
                    r.val(u)) : App.showTips("获取分类列表失败")
                },
                error: function(n) {
                    App.showTips("网络异常，获取分类列表失败；" + n.responseText)
                }
            })
        },
        showSearchCategory: function(n, t) {
            var i = "<option>请选择<\/option>"
              , r = "";
            $(n).each(function(n, t) {
                t.Level == 1 && (i += '<option class="optiongroup" value="' + t.ID + '">' + t.Name + "<\/option>",
                i += r,
                r = "",
                isDisabled = !1)
            });
            t.html(i)
        },
        shopSelect: function(n, i, r) {
            var u = {
                mallId: n
            }
              , f = this;
            $.ajax({
                type: "POST",
                "async": !1,
                xhrFields: {
                    withCredentials: !0
                },
                data: u,
                url: t + "Sysfunction/GetShopListByMallID/",
                success: function(n) {
                    if (n.success) {
                        var t = [];
                        $(n.data).each(function(n, i) {
                            t.push({
                                ID: i.ID,
                                Name: "[" + i.ID + "]" + i.ShopName
                            })
                        });
                        f.showSelect2(t, i);
                        i.val(r)
                    } else
                        App.showTips("获取商户列表失败")
                },
                error: function(n) {
                    App.showTips("网络异常，获取商户列表失败；" + n.responseText)
                }
            })
        },
        channelSelect: function(n, i) {
            var r = this;
            $.ajax({
                type: "POST",
                "async": !1,
                xhrFields: {
                    withCredentials: !0
                },
                data: {},
                url: t + "Sysfunction/GetChannelListByMallID/",
                success: function(t) {
                    t.success ? (r.showSelect2(t.data, n),
                    n.val(i)) : App.showTips("获取商品库列表失败")
                },
                error: function(n) {
                    App.showTips("网络异常，获取商品库列表失败；" + n.responseText)
                }
            })
        },
        showSelect2: function(n, t) {
            var i = "<option>全部<\/option>"
              , r = "";
            $(n).each(function(n, t) {
                i += '<option class="optiongroup" value="' + t.ID + '">' + t.Name + "<\/option>";
                i += r;
                r = ""
            });
            t.html(i);
            t.select2({
                placeholder: "全部"
            })
        },
        choose: function(t, i) {
            i = decodeURIComponent(i);
            var r = '<option value="' + t + '">' + i + "<\/option>";
            n.modal("hide");
            this.element_detail.html(r);
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        chooseEx: function(n) {
            n && f(n.ID, n.Title, n.Pic, n.Url, n.StartTime, n.EndTime, n.Content)
        },
        loadCategory: function(n, i) {
            var r = {}, u;
            r.mallID = n;
            r.mSysfunction = i;
            u = this;
            $.ajax({
                type: "POST",
                "async": !1,
                xhrFields: {
                    withCredentials: !0
                },
                data: r,
                url: t + "Sysfunction/GetSysfuncCategoryList/",
                success: function(n) {
                    if (n.success)
                        c = n.data,
                        u.showCategory(c);
                    else
                        App.showTips("获取分类列表失败")
                },
                error: function(n) {
                    App.showTips("网络异常，获取分类列表失败；" + n.responseText)
                }
            })
        },
        showCategory: function(n) {
            var r = this.element_category
              , t = "<option><\/option>"
              , u = !1
              , i = "";
            $(n).each(function(r, f) {
                f.Level == 1 && ($(n).each(function(n, t) {
                    t.ParentID == f.ID && (i += '<option class="optionchild" value="' + t.ID + '" data-parentID="' + f.ID + '" >' + t.Name + "<\/option>")
                }),
                t += u ? '<option class="optiongroup" disabled value="' + f.ID + '">' + f.Name + "<\/option>" : '<option class="optiongroup" value="' + f.ID + '">' + f.Name + "<\/option>",
                t += i,
                i = "",
                u = !1)
            });
            r.html(t);
            r.select2({
                placeholder: "选择一个分类"
            })
        },
        getResult: function(n) {
            var i;
            n = n || 0;
            var u = "未选择系统功能！"
              , t = {
                success: !1,
                err: "",
                ID: this.sysfunctionResID || 0,
                MallID: r,
                CmsType: this.element_cmstype.parent().find(":checked").val(),
                Url: null,
                OptionType: -1,
                OptionLevel1: this.element_first.val(),
                OptionLevel2: this.element_second.val(),
                TypeLevel1: this.element_first.find("option:selected").data("optiontype"),
                TypeLevel2: this.element_second.find("option:selected").data("optiontype"),
                CategoryID: null,
                SubCategoryID: null,
                RefID: null,
                RefName: null,
                JsEvent: null,
                ResDesc: ""
            };
            if (t.CmsType || (t.CmsType = null),
            this.element_first.closest("div").is(":hidden") && (t.OptionLevel1 = null,
            t.TypeLevel1 = null),
            this.element_second.closest("div").is(":hidden") && (t.OptionLevel2 = null,
            t.TypeLevel2 = null),
            t.TypeLevel2 == 4) {
                if (i = this.element_category.find("option:selected"),
                !i)
                    return t.err = "请选择系统功能的分类！",
                    t;
                i.hasClass("optiongroup") ? t.CategoryID = i.val() : (t.CategoryID = i.data("parentid"),
                t.SubCategoryID = i.val())
            } else
                t.TypeLevel2 == 6 && (t.RefID = this.element_detail.find("option:selected").val(),
                t.RefName = this.element_detail.find("option:selected").text());
            if (!t.CmsType || $.inArray(parseInt(t.CmsType), [1, 2, 3]) < 0)
                return t.err = u,
                t;
            if (t.CmsType == 2)
                return t.Url = this.element_funtionurl.val().replace(/\s/g, ""),
                Tools.isURL(t.Url) ? (t.OptionType = 0,
                t.ResDesc = t.Url,
                t.success = !0) : t.err = "无效的URL！",
                t;
            if (t.CmsType == 3) {
                if (!this.element_miniprogram_appid.val())
                    return t.err = "无效的小程序appid！",
                    t;
                var f = this.element_miniprogram_appid.val()
                  , e = this.element_miniprogram_path.val()
                  , o = this.element_miniprogram_extradata.val();
                return t.Miniprogram = {
                    AppID: f,
                    Path: e,
                    ExtraData: o
                },
                t.ResDesc = "小程序跳转",
                t.success = !0,
                t
            }
            return t.OptionLevel1 ? t.TypeLevel1 == 2 || t.TypeLevel1 == 3 ? (t.OptionType = t.TypeLevel1,
            t.ResDesc = this.element_first.find("option:selected").text(),
            t.success = !0) : t.OptionLevel2 ? t.TypeLevel2 == 2 || t.TypeLevel2 == 3 ? (t.OptionType = t.TypeLevel2,
            t.TypeLevel2 == 3 && (t.JsEvent = this.element_second.find("option:selected").data("jsevent")),
            t.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text(),
            t.success = !0) : t.CategoryID ? (t.OptionType = t.SubCategoryID ? 5 : 4,
            t.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text() + ">" + this.element_category.find("option:selected").text(),
            t.success = !0) : t.RefID ? (t.OptionType = 6,
            t.ResDesc = this.element_first.find("option:selected").text() + ">" + this.element_second.find("option:selected").text() + ">" + this.element_detail.find("option:selected").text(),
            t.success = !0) : t.err = u : t.err = u : t.err = u,
            t
        },
        setValue: function(n) {
            var t, i;
            return !n || !n.CmsType || n.CmsType == 0 ? (this.resetState(),
            !1) : (this.sysfunctionResID = n.ID,
            n.CmsType == 1 ? (this.element_funtionurl.val(""),
            $(this.element_cmstype[1]).trigger("click"),
            this.element_first.val(n.OptionLevel1),
            this.element_first.trigger("change"),
            this.element_second.val(n.OptionLevel2),
            this.element_second.trigger("change"),
            t = this.element_category,
            n.OptionType == 4 ? t.data("select2").val([n.CategoryID]) : n.OptionType == 5 ? t.data("select2").val([n.SubCategoryID]) : n.OptionType == 6 && (i = '<option value="' + n.RefID + '">' + n.RefName + "<\/option>",
            $(".mc-sysfunction-detail").html(i))) : n.CmsType == 2 ? (this.element_funtionurl.val(n.Url),
            $(this.element_cmstype[2]).trigger("click")) : n.CmsType == 3 && (this.element_miniprogram_appid.val(n.Miniprogram.AppID),
            this.element_miniprogram_path.val(n.Miniprogram.Path),
            this.element_miniprogram_extradata.val(n.Miniprogram.ExtraData),
            $(this.element_cmstype[3]).trigger("click")),
            !0)
        },
        resetState: function() {
            $(this.element_cmstype[0]).attr("checked", !0);
            $(this.element_cmstype[1]).attr("checked", !1);
            $(this.element_cmstype[2]).attr("checked", !1);
            this.element_funtionurl.val("");
            this.element_miniprogram_appid.val("");
            this.element_miniprogram_path.val("");
            this.element_miniprogram_extradata.val("");
            var n = this.element.find(".row:eq(1)")
              , t = this.element.find(".row:eq(2)")
              , i = this.element.find(".row:eq(3)");
            t.hide();
            n.hide();
            i.hide();
            this.doCustomerChangeFunction()
        },
        doCustomerChangeFunction: function() {
            typeof this.onCustomerChange == "function" && this.onCustomerChange()
        },
        getFinalURL: function() {
            var n = null;
            return $.ajax({
                type: "Post",
                "async": !1,
                xhrFields: {
                    withCredentials: !0
                },
                url: t + "sysfunction/GetSysfunctionUrl?mallID=" + r + "&resID=" + this.sysfunctionResID,
                success: function(t) {
                    n = t.success ? {
                        success: !0,
                        err: "",
                        data: t.data
                    } : {
                        success: !1,
                        err: t.err
                    }
                },
                error: function() {
                    n = {
                        success: !1,
                        err: "加载数据失败!"
                    }
                }
            }),
            n
        }
    };
    $.fn.commonSysfunction = function(n) {
        t = n.domain;
        console.log("进入：" + n.domain);
        r = n.mallID;
        h = n.supportKeyup;
        window.choose = f;
        window.chooseEx = a;
        window.mc_sysfunction_searchData = l;
        n.isEdit = n.isEdit || !1;
        n.isEdit == !0 && (n.resList && n.resList.length > 0 || n.resIDList && n.resIDList.length > 0 && (n.resList = o(n.resIDList)));
        commonSysfunctionEx(this, n)
    }
    ;
    commonSysfunctionEx = function(n, t) {
        return n.each(function(n) {
            var i = $(this)
              , r = i.data("commonsysfunction");
            y(t.mallID, function() {
                if (!r) {
                    i.append(mc_sysfunction_template);
                    i.find(".mc-sysfunction-hdoptionList").remove();
                    t.showNoOption && $(".radio-inline [name=mc-sysfunction-cmstype][value=0]").closest(".radio-inline").show();
                    t.showMiniOption && $(".radio-inline [name=mc-sysfunction-cmstype][value=3]").closest(".radio-inline").show();
                    var u = new e(i[0],n);
                    i.data("commonsysfunction", r = u);
                    t.isEdit == !0 && t.resList && u.setValue(t.resList[n]);
                    u.onCustomerChange = t.onChange
                }
            })
        })
    }
    ;
    $.fn.setAllCommonSysfunction = function(n) {
        var i = []
          , t = null;
        return n && n.length > 0 && (t = o(n),
        t && this.each(function(n) {
            var r = $(this).data("commonsysfunction")
              , u = r.setValue(t[n]);
            u || (i.push(n),
            console.error("系统功能设置失败，index=" + n))
        })),
        i
    }
    ;
    $.fn.setCommonSysfunction = function(n, t, i) {
        var f, r, u, e;
        if (n = n || 0,
        f = $(this[n]),
        r = f.data("commonsysfunction"),
        r) {
            if (!t && !i)
                return r.resetState(),
                !0;
            if (t)
                return r.setValue(t);
            if (i && (u = o([i]),
            u && u.length > 0))
                return r.setValue(u[0])
        }
        return (t || i > 0) && console.error("系统功能设置失败，index=" + n),
        !1
    }
    ;
    $.fn.emptyCommonSysfunction = function(n) {
        return this.setCommonSysfunction(n)
    }
    ;
    $.fn.getSysfunctionResult = function(n) {
        var t, i;
        return (n = n || 0,
        t = $(this[n]),
        !t) ? {
            success: !1,
            err: "index参数有误"
        } : (i = t.data("commonsysfunction"),
        !i) ? {
            success: !1,
            err: "index参数有误"
        } : i.getResult()
    }
    ;
    $.fn.getSysfunctionFinalURL = function(n) {
        var t, i;
        return (n = n || 0,
        t = $(this[n]),
        !t) ? {
            success: !1,
            err: "index参数有误"
        } : (i = t.data("commonsysfunction"),
        !i) ? {
            success: !1,
            err: "index参数有误"
        } : i.getFinalURL(n)
    }
    ;
    $.fn.getSysfunctionUrlByObj = function(n, i) {
        var r = "";
        return n.success ? ($.ajax({
            type: "POST",
            "async": !1,
            xhrFields: {
                withCredentials: !0
            },
            data: n,
            url: t + "Sysfunction/GetSysfunctionUrlByObj",
            success: function(n) {
                n && n.success && n.data && (r = (i && n.data.Url.indexOf("http") != 0 ? "https:" : "") + n.data.Url)
            },
            error: function() {
                console.warn("getSysResUrlByObj 操作失败，请稍后重试！")
            }
        }),
        r) : r
    }
    ;
    $.fn.getSysfunctionByObj = function(n) {
        var i = {
            Url: "",
            TarOption: ""
        };
        return n.success ? ($.ajax({
            type: "POST",
            "async": !1,
            xhrFields: {
                withCredentials: !0
            },
            data: n,
            url: t + "Sysfunction/GetSysfunctionUrlByObj",
            success: function(n) {
                n && n.success && n.data && (i = n.data)
            },
            error: function() {
                console.warn("getSysResUrlByObj 操作失败，请稍后重试！")
            }
        }),
        i) : i
    }
    ;
    $.fn.updateSysfunctionRes = function(n) {
        var r, u, i, e;
        alert("保存系统功能组件");
        var r = this
          , f = []
          , o = this.length;
        if (n = n || -1,
        n >= 0) {
            if (r = $(this[n]),
            !r)
                return {
                    success: !1,
                    err: "index参数有误"
                };
            if (u = r.data("commonsysfunction"),
            !u)
                return {
                    success: !1,
                    err: "index参数有误"
                };
            if (i = u.getResult(n),
            i.success == !0)
                f.push(i);
            else
                return {
                    success: !1,
                    err: i.err
                }
        } else
            for (n = 0; n < o; n++) {
                if (r = $(this[n]),
                !r)
                    return {
                        success: !1,
                        err: "index参数有误"
                    };
                if (u = r.data("commonsysfunction"),
                !u)
                    return {
                        success: !1,
                        err: "index参数有误"
                    };
                if (i = u.getResult(n),
                i.success == !0)
                    f.push(i);
                else
                    return {
                        success: !1,
                        err: i.err
                    }
            }
        return f.length > 0 ? (e = {
            success: !1
        },
        $.ajax({
            type: "POST",
            xhrFields: {
                withCredentials: !0
            },
            "async": !1,
            data: {
                updateList: f
            },
            url: t + "sysfunction/UpdateSysfunctionRes",
            success: function(n) {
                e = {
                    success: !0,
                    err: "",
                    data: n.Data
                }
            },
            error: function(n) {
                e = {
                    success: !1,
                    err: n.err
                }
            }
        }),
        e) : {
            success: !1,
            err: "没有找到要保存的系统功能"
        }
    }
    ;
    var l = function(n, t, i) {
        curCommonSysfunction.searchData(n, t, i)
    }
      , f = function(n, t, i, r, u, f, e) {
        var o = n;
        o && o.ID ? a(o) : curCommonSysfunction.choose(n, t, i, r, u, f, e)
    }
      , a = function(n) {
        f(n.ID, n.Title, n.Pic, n.Url, n.StartTime, n.EndTime, n.Content)
    }
      , y = function(n, i) {
        if (mc_sysfunction_template != null) {
            typeof i == "function" && i();
            return
        }
        $.ajax({
            type: "Get",
            xhrFields: {
                withCredentials: !0
            },
            "async": !1,
            url: t + "sysfunction/commonsysfunction?mallid=" + n,
            success: function(n) {
                mc_sysfunction_template = n;
                s = JSON.parse($(mc_sysfunction_template).find(".mc-sysfunction-hdoptionList").val());
                $(mc_sysfunction_template).find(".mc-sysfunction-hdoptionList").val("");
                typeof i == "function" && i()
            },
            error: function() {
                App.showTips("加载数据失败!")
            }
        })
    }
      , o = function(n) {
        if (!n)
            return null;
        var i = null;
        return $.ajax({
            type: "POST",
            xhrFields: {
                withCredentials: !0
            },
            "async": !1,
            data: {
                resIDList: n
            },
            url: t + "sysfunction/GetSysfunctionResList",
            success: function(n) {
                i = n.data
            },
            error: function() {}
        }),
        i
    }
      , p = function(n, t, i) {
        i || (i = 0);
        initQyKfWxUtil(n, t, i, function(n, t) {
            f(n, decodeURIComponent(t))
        })
    }
      , i = {
        qyIframe: null,
        init: function(n) {
            $("#" + n.iframeId).modal("show");
            var t = $("#" + n.iframeId).find("iframe")[0];
            $(t).attr("src") ? (i.qyIframe = t.contentWindow,
            i.postMsg(i.qyIframe, "4-open", n.data)) : ($(t).attr("src", n.iframeUrl),
            $("#" + n.confirmBtnId).click(function() {
                i.postMsg(i.qyIframe, "4-confirm")
            }),
            i.getMsg("4-close", function(t) {
                n.confirm(t);
                $("#" + n.iframeId).modal("hide")
            }));
            $(t).off("load").on("load", function() {
                i.qyIframe = t.contentWindow;
                i.postMsg(i.qyIframe, "4-open", n.data)
            })
        },
        postMsg: function(n, t, i) {
            n.postMessage({
                type: "mp-wecom-" + t + "-message",
                data: i ? i : {}
            }, "*")
        },
        getMsg: function(n, t) {
            window.addEventListener("message", function(i) {
                var r = i.data.type
                  , u = i.data.data;
                r == "mp-wecom-" + n + "-message" && t && t(u)
            })
        }
    };
    return initQyKfWxUtil = function(n, r, u, f) {
        i.init({
            iframeId: "qyKfID",
            iframeUrl: t + "a/commpage/wecom/selectservice?mallID=" + n,
            confirmBtnId: "btnConfirm",
            data: {
                id: u
            },
            confirm: function(n) {
                f(n.id, decodeURIComponent(n.name))
            }
        })
    }
    ,
    v = function(n) {
        var u = "", r, t, i;
        if (document.cookie && document.cookie != "")
            for (r = document.cookie.split(";"),
            t = 0; t < r.length; t++)
                if (i = r[t],
                i.substring(0, n.length + 2).trim() == n.trim() + "=") {
                    u = i.substring(n.length + 2, i.length);
                    break
                }
        return u
    }
    ,
    {}
}
)()
