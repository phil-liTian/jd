//电商团购秒杀组件
function ShopGoods(pageItem) {
    BasePageItem.call(this, pageItem);//BasePageItem为基类
    var getCurPageItem = function () {
        return Edit.getCurPageItem();
    }
    var updateShopModel = (obj, flag = false) => {
        let curPageItem = getCurPageItem();
        if(curPageItem && PageModel && PageModel['shopmodel_'+curPageItem._pageItemIndex]) {
            PageModel['shopmodel_'+curPageItem._pageItemIndex].updateComp(obj, flag)
        }
    };
    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    var reflashLeft = function () {
        return Edit.reflashLeft();
    }
    var editPageItem = function () {
        var pageItem = this.Data;
        if (pageItem.ProductDataSource != 1) {
            pageItem.ProductDataSource = 2;
        }
        var goodsColor = pageItem.GoodsPriceColor;
        $('#divShopGoods .colorpicker-component,#divShopGoods .fontcolor').colorpicker({
            format: 'rgba'
        });
        pageItem.GoodsPriceColor = goodsColor;
        //编辑时
        if (pageItem.Attributes == null || pageItem.Attributes.length == 0) {
            pageItem.Attributes = [{"Name": "margin-top", "Value": "1px" }];
        }
        setSelectValue("selMargin-Top", pageItem.Attributes[0].Value, 1);
        MpTools.selectRadio("HasTitle", pageItem.IsShowTitle == true ? 1 : 0);
        if (pageItem.IsShowTitle) {
            $("#divTitleStyle").show();
            $("#divIsOpenMore").show();
        } else {
            $("#divTitleStyle").hide();
            $("#divIsOpenMore").hide();
        }
        MpTools.selectRadio("TitleStyle", pageItem.TitleStyle);
        if (pageItem.TitleStyle == 1) {
            $("#divIsOpenMore").show();
        } else {
            $("#divIsOpenMore").hide();
        }
        // 设置标题更多
        //if (pageItem.IsOpenMore) {
        //    if (!$("#divShopGoods #IsOpenMore").is(":checked")) {
        //        $("#divShopGoods #IsOpenMore").trigger("click");
        //    }
        //} else {
        //    if ($("#divShopGoods #IsOpenMore").is(":checked")) {
        //        $("#divShopGoods #IsOpenMore").trigger("click");
        //    }
        //}

        setSwitchBtnValue("IsOpenMore", pageItem.IsOpenMore);
        MpTools.selectRadio("StyleChoise", pageItem.StyleChoise);
        MpTools.selectRadio("ShowEffect", pageItem.ShowEffect);
        $("#divShowLineCount").show();
        if (pageItem.ShowEffect == 1) {
            $("#divShowLineCount").hide();
            pageItem.ShowLineCount = 0;
        }
        setSelectValue("ShowLineCount", pageItem.ShowLineCount, 1);
        $("#divShopGoods #ShowGoodsCount").val(pageItem.ShowGoodsCount);

        //数据来源 ProductDataSource
        setSelectValue("selProductDataSource", pageItem.ProductDataSource, 1);
        // 如果数据来源是电商(2)那么需隐藏团购的选项，如果数据来源是团购(1)则需隐藏电商商品的特定选项
        if (pageItem.ProductDataSource == 1) {
            //团购
            pageItem.IsShowDiscountTab = false; //优惠标签
            pageItem.IsShowButton = false; //按钮
            pageItem.ButtonImg = ""; //按钮图片

            $("#divGoodsDiscountTab").hide();
            $("#divGoodsButton").hide();
            $("#divGoodsButtonPhoto").hide();

            $("#divIsShowCountDown").show();

            //分类处理            
            $("#div_GoodsCategory .showContent option[value='1']").remove();
            $("#div_GoodsCategory .showContent option[value='2']").remove();
            $("#div_GoodsCategory .showContent option[value='5']").remove();
            $("#div_GoodsCategory .showContent option[value='6']").remove();
            if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='5']").length < 1) {
                $("#sel_CategoryType").append('<option value="5">团购列表</option>');
            }
            if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='6']").length < 1) {
                $("#sel_CategoryType").append('<option value="6">团购分类</option>');
            }

        } else {
            // 电商
            pageItem.IsShowCountDown = false; //是否展示倒计时
            pageItem.IsShowButton = true; //按钮

            $("#divGoodsDiscountTab").show();
            $("#divGoodsButton").show();
            $("#divGoodsButtonPhoto").show();

            $("#divIsShowCountDown").hide();

            $("#div_GoodsCategory .showContent option[value='1']").remove();
            $("#div_GoodsCategory .showContent option[value='2']").remove();
            $("#div_GoodsCategory .showContent option[value='5']").remove();
            $("#div_GoodsCategory .showContent option[value='6']").remove();
            if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='1']").length < 1) {
                $("#sel_CategoryType").append('<option value="1">精选分类</option>');
            }
            if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='2']").length < 1) {
                $("#sel_CategoryType").append('<option value="2">精选商品</option>');
            }
        }

        setSwitchBtnValue("GoodsName", pageItem.IsShowGoodsName);
        setSwitchBtnValue("GoodsPrice", pageItem.IsShowGoodsPrice);
        if (pageItem.GoodsPriceColor == null || pageItem.GoodsPriceColor == "" || pageItem.GoodsPriceColor == "rgba(0,0,0,1)") {
            pageItem.GoodsPriceColor = "rgba(239,17,17,1)";
        }
        $("#divShopGoods #GoodsPriceColor").val(pageItem.GoodsPriceColor);
        $("#divShopGoods [name='GoodsPriceColor']").siblings('.coner-color').css("background-color", pageItem.GoodsPriceColor);

        setSwitchBtnValue("GoodsScribingPrice", pageItem.IsShowScribingPrice);
        setSwitchBtnValue("GoodsDiscountTab", pageItem.IsShowDiscountTab);
        setSwitchBtnValue("IsShowCountDown", pageItem.IsShowCountDown);
        setSwitchBtnValue("GoodsButton", pageItem.IsShowButton);
        // 设置图片
        if (pageItem.ButtonImg == null || pageItem.ButtonImg == "") {
            pageItem.ButtonImg = "sp_mall/6d/va/3e/3b-e197-42d1-a47b-daa9f845e1ae.png";
        }
        var $img = $("#divShopGoods #img_TmplGoodsButtonPhoto");
        $img.closest(".row").find(".tmpl-buoy-photo").val(pageItem.ButtonImg);
        var photoSrc = (pageItem.ButtonImg != null && pageItem.ButtonImg!="") ? MpTools.getImgFullSrc(pageItem.ButtonImg) : App.FullDefaultSrc;
        $("#divShopGoods").find("#img_TmplGoodsButtonPhoto").attr("src", photoSrc);
        $("#divShopGoods .photo-display").show();

        updateShopModel(pageItem)
        loadCategoryList(null);

        //$('#divItemCommon .colorpicker-component,#formGConfig .colorpicker-component,.colorinput').colorpicker({
        //    format: 'rgba'
        //});
    }
    // 设置值 type【1、ID；2、Name】
    var setSelectValue = function (key, value, type=1) {
        var id = "#divShopGoods ";
        if (type == 1) {
            id = id + "#" + key;
        } else if (type == 2) {
            id = id + "[name=" + key + "]"
        } else {
            alert("设置类型错误");
        }
        $(id).val(value);
    };
    // 设置Switch按钮的值
    var setSwitchBtnValue = function (namekey, value) {
        var id = "#divShopGoods [name=" + namekey + "]";
        if (value) {
            if (!$(id).is(":checked")) {
                $(id).trigger("click");
            }
        } else {
            if ($(id).is(":checked")) {
                $(id).trigger("click");
            }
        }
    }

    var valid = function () {
        var pageItem = this.Data;
        // 按钮图片必填
        if (pageItem.IsShowButton && (pageItem.ButtonImg == "" || pageItem.ButtonImg == null)) {
            App.showTips("请上传按钮图片");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }
        // 如果显示标题是否 或者 是的情况下只选择一个标题 那么显示内容有且仅有一条
        if (pageItem.GoodsCategoryItems == null || pageItem.GoodsCategoryItems.length < 1) {
            App.showTips("请新增【显示内容】数据");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }
        if (!pageItem.IsShowTitle && pageItem.GoodsCategoryItems.length>1) {
            App.showTips("不显示标题时,【显示内容】请配置1条数据");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }
        if (pageItem.IsShowTitle && pageItem.TitleStyle==1 && pageItem.GoodsCategoryItems.length > 1) {
            App.showTips("【标题样式】选择了一个标题，【显示内容】请配置1条数据");
            Edit.editFunction(null, pageItem._pageItemIndex);
            return false;
        }
        return true;
    }
    
    // 控件值变更
    var buttonValueChange = function () {
        // 上边距变更
        $("#divShopGoods #selMargin-Top").live("change", function () {
            var curPageItem = getCurPageItem();
            if (curPageItem.Attributes == null || curPageItem.Attributes.length == 0) {
                curPageItem.Attributes = [{ "margin-top": "0px" }];
            }
            curPageItem.Attributes[0].Name = "margin-top";
            curPageItem.Attributes[0].Value = $("#divShopGoods #selMargin-Top").val();
            setSelectValue("selMargin-Top", curPageItem.Attributes[0].Value, 1);
            updateShopModel({Attributes: curPageItem.Attributes})
        });
        //标题显示变更
        $("#divShopGoods [name='HasTitle']").live("change", function () {
            var curPageItem = getCurPageItem();
            var isHasTitle = $("#divShopGoods [name='HasTitle']:checked").val();
            if (isHasTitle == "1") {
                curPageItem.IsShowTitle = true;
                // 显示标题时标题样式默认选择一个标题，标题右侧更多按钮打开
                MpTools.selectRadio("TitleStyle", "1");
                if (!$("#IsOpenMore").is(":checked")) {
                    $("#IsOpenMore").trigger("click");
                }
                $("#divIsOpenMore").show();
                $("#divTitleStyle").show();
                curPageItem.TitleStyle = 1;
                curPageItem.IsOpenMore = 1;
                $("#divShopGoods #spShowCategory").html("【一个标题】请配置1条数据");
                updateShopModel({TitleStyle: 1, IsShowTitle: true, IsOpenMore: true})
            } else {
                curPageItem.IsShowTitle = false;
                // 不显示标题时标题样式默认不选择并且隐藏选项，标题右侧更多按钮关闭并且隐藏选项
                $("#divShopGoods #spShowCategory").html("不显示标题,请配置1条数据");
                MpTools.selectRadio("TitleStyle", "0");
                if ($("#IsOpenMore").is(":checked")) {
                    $("#IsOpenMore").trigger("click");
                }
                $("#divIsOpenMore").hide();
                $("#divTitleStyle").hide();
                curPageItem.TitleStyle = 0;
                curPageItem.IsOpenMore = 0;
                updateShopModel({TitleStyle: 1, IsShowTitle: false, IsOpenMore: false})
            }
            $("#divShopGoods #spShowCategory").html();
            $("#divShopGoods #spShowCategory").show();
        });
        // 标题样式变更
        $("#divShopGoods [name='TitleStyle']").live("change", function () {
            // 如果选择的时一个标题更多则展示，如果选择多个标题 更多则不展示            
            var curPageItem = getCurPageItem();
            curPageItem.TitleStyle = $("#divShopGoods [name='TitleStyle']:checked").val();

            if (Number(curPageItem.TitleStyle) == 2) {
                if ($("#IsOpenMore").is(":checked")) {
                    $("#IsOpenMore").trigger("click");
                }
                $("#divIsOpenMore").hide();
                $("#divShopGoods #spShowCategory").html("【多标题切换】可配置多条数据");
                updateShopModel({TitleStyle: 2, IsOpenMore: false})
            } else {
                if (!$("#IsOpenMore").is(":checked")) {
                    $("#IsOpenMore").trigger("click");
                }
                $("#divShopGoods #spShowCategory").html("【一个标题】仅配置1条数据");
                $("#divIsOpenMore").show();
                updateShopModel({TitleStyle: 1, IsOpenMore: true})
            }
        });
        // 标题右侧更多
        $("#divShopGoods [name='IsOpenMore']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsOpenMore = $("#divShopGoods [name='IsOpenMore']").is(":checked");
            updateShopModel({IsOpenMore: curPageItem.IsOpenMore})
        });
        // 样式选择变更
        $("#divShopGoods [name='StyleChoise']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.StyleChoise = $("#divShopGoods [name='StyleChoise']:checked").val();
            updateShopModel({StyleChoise: curPageItem.StyleChoise})
        });
        // 展示效果变更
        $("#divShopGoods [name='ShowEffect']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.ShowEffect = $("#divShopGoods [name='ShowEffect']:checked").val();
            if (curPageItem.ShowEffect == 1) {
                $("#divShowLineCount").hide();
                curPageItem.ShowLineCount = 0;
                setSelectValue("ShowLineCount", curPageItem.ShowLineCount, 1);
            } else {
                curPageItem.ShowLineCount = 2;
                setSelectValue("ShowLineCount", curPageItem.ShowLineCount, 1);
                $("#divShowLineCount").show();
            }
            updateShopModel({ShowEffect: curPageItem.ShowEffect, ShowLineCount: curPageItem.ShowLineCount})
        });
        // 展示行数变更
        $("#divShopGoods [name='ShowLineCount']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.ShowLineCount = $("#divShopGoods [name='ShowLineCount']").val();
            updateShopModel({ShowLineCount: curPageItem.ShowLineCount})
        });
        // 展示商品个数变更
        $("#divShopGoods [name='ShowGoodsCount']").live("change", function () {
            var goodsCount = $("#divShopGoods [name='ShowGoodsCount']").val();
            if (goodsCount == "") {
                alert("商品个数不能为空");
                return;
            }
            if (Number(goodsCount) > 12) {
                $("#divShopGoods [name='ShowGoodsCount']").val(12);
                alert("商品个数不能大于12个");
                return;
            }
            var curPageItem = getCurPageItem();
            curPageItem.ShowGoodsCount = $("#divShopGoods [name='ShowGoodsCount']").val();
            updateShopModel({ShowGoodsCount: curPageItem.ShowGoodsCount})
        });
        // 数据来源
        $("#divShopGoods [name='ProductDataSource']").live("change", function () {
            var curPageItem = getCurPageItem();
            clearContentCategory();// 先清空显示内容
            curPageItem.ProductDataSource = $(this).val();
            if (curPageItem.ProductDataSource == 1) {
                // 团购
                curPageItem.IsShowCountDown = true; //是否展示倒计时
                setSwitchBtnValue("IsShowCountDown", curPageItem.IsShowCountDown);

                curPageItem.IsShowDiscountTab = false; //优惠标签
                curPageItem.IsShowButton = false; //按钮
                curPageItem.ButtonImg = ""; //按钮图片
                $("#divGoodsDiscountTab").hide();
                $("#divGoodsButton").hide();
                $("#divGoodsButtonPhoto").hide();

                $("#divIsShowCountDown").show();

                //分类处理
                $("#div_GoodsCategory .showContent option[value='1']").remove();
                $("#div_GoodsCategory .showContent option[value='2']").remove();
                if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='5']").length < 1) {
                    $("#sel_CategoryType").append('<option value="5">团购列表</option>');
                }
                if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='6']").length < 1) {
                    $("#sel_CategoryType").append('<option value="6">团购分类</option>');
                }
                $("#sel_CategoryType").val(5);
                console.log(curPageItem.ProductDataSource, '1')
                updateShopModel({
                    ProductDataSource: 1,
                    IsShowCountDown: curPageItem.IsShowCountDown,
                    IsShowDiscountTab: false,
                    IsShowButton: false,
                    ButtonImg: '',
                    GoodsCategoryItems: []
                })
            } else {
                // 电商
                curPageItem.IsShowCountDown = false; //是否展示倒计时
                setSwitchBtnValue("IsShowCountDown", curPageItem.IsShowCountDown);
                curPageItem.IsShowDiscountTab = true; //优惠标签
                setSwitchBtnValue("GoodsDiscountTab", curPageItem.IsShowDiscountTab);

                curPageItem.IsShowButton = true; //按钮
                setSwitchBtnValue("GoodsButton", curPageItem.IsShowButton);

                if (curPageItem.ButtonImg == null || curPageItem.ButtonImg == "") {
                    curPageItem.ButtonImg = "sp_mall/6d/va/3e/3b-e197-42d1-a47b-daa9f845e1ae.png";
                }
                var $img = $("#divShopGoods #img_TmplGoodsButtonPhoto");
                $img.closest(".row").find(".tmpl-buoy-photo").val(curPageItem.ButtonImg);
                var photoSrc = (curPageItem.ButtonImg != null && curPageItem.ButtonImg != "") ? MpTools.getImgFullSrc(curPageItem.ButtonImg) : App.FullDefaultSrc;
                $("#divShopGoods").find("#img_TmplGoodsButtonPhoto").attr("src", photoSrc);
                $("#divShopGoods .photo-display").show();

                $("#divGoodsDiscountTab").show();
                $("#divGoodsButton").show();
                $("#divGoodsButtonPhoto").show();

                $("#divIsShowCountDown").hide();

                //分类处理
                $("#div_GoodsCategory .showContent option[value='5']").remove();
                $("#div_GoodsCategory .showContent option[value='6']").remove();
                if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='1']").length < 1) {
                    $("#sel_CategoryType").append('<option value="1">精选分类</option>');
                }
                if ($("#div_GoodsCategory").children(".row").find(".showContent option[value='2']").length < 1) {
                    $("#sel_CategoryType").append('<option value="2">精选商品</option>');
                }

                $("#sel_CategoryType").val(1);
                console.log(curPageItem.ProductDataSource, '2')
                updateShopModel({
                    ProductDataSource: 2,
                    IsShowDiscountTab: curPageItem.IsShowDiscountTab,
                    IsShowCountDown: curPageItem.IsShowCountDown,
                    IsShowDiscountTab: true,
                    IsShowButton: true,
                    ButtonImg: curPageItem.ButtonImg,
                    GoodsCategoryItems: []
                })
            }

            Edit.categoryChange();
        });
        // 商品名称
        $("#divShopGoods [name='GoodsName']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsShowGoodsName = $("#divShopGoods [name='GoodsName']").is(":checked");
            updateShopModel({IsShowGoodsName: curPageItem.IsShowGoodsName})
        });
        // 商品售价
        $("#divShopGoods [name='GoodsPrice']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsShowGoodsPrice = $("#divShopGoods [name='GoodsPrice']").is(":checked");
            updateShopModel({IsShowGoodsPrice: curPageItem.IsShowGoodsPrice})
        });
        // 商品售价颜色变更
        $("#divShopGoods [name='GoodsPriceColor']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.GoodsPriceColor = $("#divShopGoods [name='GoodsPriceColor']").val();
            $("#divShopGoods [name='GoodsPriceColor']").siblings('.coner-color').css("background-color", curPageItem.GoodsPriceColor);
            updateShopModel({GoodsPriceColor: curPageItem.GoodsPriceColor})
        });
        // 商品划线价
        $("#divShopGoods [name='GoodsScribingPrice']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsShowScribingPrice = $("#divShopGoods [name='GoodsScribingPrice']").is(":checked");
            updateShopModel({IsShowScribingPrice: curPageItem.IsShowScribingPrice})
        });
        // 商品划线价
        $("#divShopGoods [name='IsShowCountDown']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsShowCountDown = $("#divShopGoods [name='IsShowCountDown']").is(":checked");
            updateShopModel({IsShowCountDown: curPageItem.IsShowCountDown})
        });
        // 优惠标签
        $("#divShopGoods [name='GoodsDiscountTab']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsShowDiscountTab = $("#divShopGoods [name='GoodsDiscountTab']").is(":checked");
            updateShopModel({IsShowDiscountTab: curPageItem.IsShowDiscountTab})
        });
        // 按钮展示状态变更
        $("#divShopGoods [name='GoodsButton']").live("change", function () {
            var curPageItem = getCurPageItem();
            curPageItem.IsShowButton = $("#divShopGoods [name='GoodsButton']").is(":checked");
            if (curPageItem.IsShowButton) {
                $("#divGoodsButtonPhoto").show();
            } else {
                curPageItem.ButtonImg = "";
                $("#divGoodsButtonPhoto").hide();
            }
            updateShopModel({IsShowButton: curPageItem.IsShowButton})
        });
        // 分类类型变更
        $("#div_GoodsCategory #sel_CategoryType").live("change", function () {
            
        });
    }

    // 保存分类
    var saveCategoryClick = function (index) {
        var showCategoryName = $("#div_GoodsCategory #txt_ShowCategoryName").val();
        var categoryType = $("#div_GoodsCategory #sel_CategoryType").val();
        var categoryValue = $("#div_GoodsCategory #sel_CategoryName").val();
        var categoryName = $("#sel_CategoryName option:selected").text();
        if (categoryType != "5") { //团购列表时不需要二级分类
            if (categoryValue == "" || categoryValue == null) {
                App.showTips('请选择分类值');
                return;
            }
        } else {
            categoryValue = "0";
            categoryName = "团购列表";
        }
        var curPageItem = getCurPageItem();
        var categoryItem = {};
        if (index != undefined) {
            curPageItem.GoodsCategoryItems[index - 1].ShowCategoryName = showCategoryName;
            curPageItem.GoodsCategoryItems[index - 1].CategoryType = categoryType;
            curPageItem.GoodsCategoryItems[index - 1].CategoryID = categoryValue;
            curPageItem.GoodsCategoryItems[index - 1].CategoryName = categoryName;
        } else {
            categoryItem.ShowCategoryName = showCategoryName;
            categoryItem.CategoryType = categoryType;
            categoryItem.CategoryID = categoryValue;
            categoryItem.CategoryName = categoryName;
            if (curPageItem.GoodsCategoryItems == null || curPageItem.GoodsCategoryItems == undefined || curPageItem.GoodsCategoryItems.length < 1) {
                curPageItem.GoodsCategoryItems = [];
                categoryItem.Rank = 1;
                curPageItem.GoodsCategoryItems.push(categoryItem);
            } else {
                categoryItem.Rank = Number(curPageItem.GoodsCategoryItems[curPageItem.GoodsCategoryItems.length - 1].Rank) + 1;
                curPageItem.GoodsCategoryItems.push(categoryItem);
            }
        }
        loadCategoryList(curPageItem.GoodsCategoryItems);

        clearCategory();
    }

    // 加载显示内容列表
    var loadCategoryList = function (GoodsCategoryItems, flag = true) {
        var curPageItem = getCurPageItem();
        if (curPageItem.GoodsCategoryItems != null && curPageItem.GoodsCategoryItems != undefined) {
            var html = '';
            var template = $("#temp_Goods_Category").html();
            var num = 1;
            curPageItem.GoodsCategoryItems.forEach(function (item, index) {
                var _ejsHtml = new EJS({ text: template }).render({ data: item, num: num++ });
                html += _ejsHtml;
            });
            $("#divShopGoods #divGoodsCategoryItems tbody").html(html);
            $("#div_GoodsCategory").modal('hide');
        }
        updateShopModel({GoodsCategoryItems: GoodsCategoryItems || curPageItem.GoodsCategoryItems}, flag)
    }

    // 删除分类
    var delCategory = function (obj) {
        var curPageItem = getCurPageItem();
        var index = $($(obj).closest("tr").children()[0]).text() - 1;
        $(obj).closest("tr").remove();

        curPageItem.GoodsCategoryItems.splice(index, 1);

        loadCategoryList(curPageItem.GoodsCategoryItems);
    }
    // 清空分类数据
    var clearContentCategory = function () {
        var curPageItem = getCurPageItem();
        curPageItem.GoodsCategoryItems=[];

        loadCategoryList(curPageItem.GoodsCategoryItems, false);
    }

    // 清空数据
    var clearCategory = function () {
        $("#txt_ShowCategoryName").val("");
        if ($("#selProductDataSource").val() == "1") {
            $("#sel_CategoryName").hide();
            $("#sel_CategoryType").val(5);
        } else {
            $("#sel_CategoryType").val(1);
        }
        Edit.categoryChange();
        $("#hidCategoryIndex").val("");
    }

    // 编辑分类
    var editCategory = function (index) {
        $("#hidCategoryIndex").val(index);
        var curPageItem = getCurPageItem();
        var categoryItem = curPageItem.GoodsCategoryItems[index - 1];
        $("#txt_ShowCategoryName").val(categoryItem.ShowCategoryName);

        $("#sel_CategoryName").show();
        if (categoryItem.CategoryType == 1) {
            // 精选分类
            Edit.getShoppingMallCategorys(categoryItem.CategoryID);
        }
        else if (categoryItem.CategoryType == 2) {
            // 精选商品
            Edit.getShoppingMallClassify(categoryItem.CategoryID);
        } else if (categoryItem.CategoryType == 5) {
            $("#sel_CategoryName").hide();

        } else if (categoryItem.CategoryType == 6) {
            Edit.getTuanClassify(categoryItem.CategoryID);
        }

        $("#sel_CategoryType").val(categoryItem.CategoryType);
        $("#sel_CategoryName").val(categoryItem.CategoryID);

        $("#div_GoodsCategory").modal('show');
        curPageItem.GoodsCategoryItems[index - 1] = categoryItem
        updateShopModel({GoodsCategoryItems: curPageItem.GoodsCategoryItems}, true)
    }

    var handle = function () {        
        // 图片初始化
        MpTools.myUploadifive2("TmplGoodsButtonPhoto", function (resJSON) {
            var $img = $("#img_TmplGoodsButtonPhoto");
            var val = $img.closest(".row").find(".tmpl-buoy-photo").val();
            var curPageItem = getCurPageItem();            
            curPageItem.ButtonImg= val;
            updateShopModel({ButtonImg: val})
        });
        buttonValueChange();
        $("#btnAddCategory").click(function () {
            // 打开前 清空弹出框数据
            clearCategory();
            $("#div_GoodsCategory").modal('show');
        });
        $("#btnGoodsCategoryCancel").click(function () {
            $("#div_GoodsCategory").modal('hide');
            clearCategory();
        });
        $("#btnGoodsCategorySure").click(function () {
            // 保存数据 GoodsCategoryItems
            var categoryIndex = $("#hidCategoryIndex").val();
            if (categoryIndex != "") {
                saveCategoryClick(Number(categoryIndex));
            } else {
                saveCategoryClick();
            }
        });
    }

    var init = function () {
        handle();
    }

    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;
    this.delCategory = delCategory;
    this.clearCategory = clearCategory;
    this.editCategory = editCategory;

}

(function () {
    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    ShopGoods.prototype = new Super();
})();

var ShopGoodsInstance = new ShopGoods();