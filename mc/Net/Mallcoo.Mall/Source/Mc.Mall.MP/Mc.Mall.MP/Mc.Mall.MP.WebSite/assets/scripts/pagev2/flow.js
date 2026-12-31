//富文本组件
function Flow(pageItem) {
    var moreDefaultPhoto = "sp_mall/61/f9/0a/43-b8bb-4732-81a3-2543b926b9e4.png";///查看更多默认图片
    var moreDefaultPhoto_Goods = "sp_mall/60/if/c5/eb-4b34-4422-bb82-89629cc69932_750x96_3_0_0.png";
    var disconntDefaultPhoto = "sp_mall/63/f3/19/78-43b6-407c-9612-435e197ba8a1.png";///优惠默认头图
    var integralDefaultPhoto = "sp_mall/6f/f5/11/3e-fe0a-4613-8633-9d46839ee039.png";///积分默认头图
    var activityDefaultPhoto = "sp_mall/61/f2/11/3e-84fe-420d-aa70-3ae247324278.png";///活动默认头图
    BasePageItem.call(this, pageItem);//BasePageItem为基类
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
    function getCurPageItem() {
        return Edit.getCurPageItem();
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
    var dict_AttrToEditItem = {
        //整体属性（class）
        "margin-top": ".tmpl-margin-top",
        "margin-left": ".tmpl-margin-left",
        "margin-between": ".tmpl-margin-between",
        "sub-border": ".tmpl-sub-border",
        "sub-border-radius": ".tmpl-sub-border-radius",
    };

    function addPageItem(pageItem) {
        if (pageItem.PageAsse == 15) {
            pageItem.TitlePhoto = activityDefaultPhoto;
        }
        else if (pageItem.PageAsse == 16) {
            pageItem.TitlePhoto = disconntDefaultPhoto;
        } else if (pageItem.PageAsse == 17) {
            pageItem.TitlePhoto = integralDefaultPhoto;
        }
        if (pageItem.PageAsse == 15 || pageItem.PageAsse == 16 || pageItem.PageAsse == 17) {
            pageItem.BtnPhoto = moreDefaultPhoto;
        }
        if (pageItem.PageAsse == 21) {
            pageItem.TitlePhoto = "";
            pageItem.BtnPhoto = "";
        }
        pageItem.Attributes.push({
            Name: "margin-top", Value: "0px"
        })
    }
    var editPageItem = function () {
        var pageItem = this.Data;
         if (pageItem.PageAsse == 20) {
            //$("#divFlow .tmpl-margin-left").closest(".row").show();
            //$("#divFlow .tmpl-margin-between").closest(".row").show();
            //$("#divFlow #IsFillet").closest(".row").show();
            //$("#divFlow #IsStroke").closest(".row").show();
            $("#divFlow #activity_TitlePhoto").closest(".row").hide();
            $("#divFlow #activity_BtnPhoto").closest(".row").hide();
            $("#divFlow #exhibitNum").closest(".row").hide();
             $("#divFlow .tmpl-content-category").closest(".row").show();
             $("#divFlow .tmpl-goods-show").closest(".row").hide();
             $("#divFlow .tmpl-goods-showtype").closest(".row").hide();
             $("#divFlow .tmpl-goods-source").closest(".row").hide();
         } else if (pageItem.PageAsse == 19) {
            $("#divFlow #activity_TitlePhoto").closest(".row").hide();
            $("#divFlow #activity_BtnPhoto").closest(".row").hide();
            $("#divFlow #exhibitNum").closest(".row").hide();
             $("#divFlow .tmpl-content-category").closest(".row").hide();
             $("#divFlow .tmpl-goods-show").closest(".row").hide();
             $("#divFlow .tmpl-goods-showtype").closest(".row").hide();
             $("#divFlow .tmpl-goods-source").closest(".row").hide();
             if (pageItem.IsOpenDefray) {
                 if (!$("#divMember #IsOpenDefray").is(":checked")) {
                     $("#divMember #IsOpenDefray").trigger("click");
                 }
                 $("#divMember #divIsOpenDefray").show();
                 if (pageItem.SupportApplyList != null && pageItem.SupportApplyList.length > 0) {
                     var tempSupportApplyList = pageItem.SupportApplyList;
                     $("#divMember input[type='checkbox'][name='SupportApply']").each(function () {
                         
                         if (tempSupportApplyList.indexOf($(this).val()) > -1) {
                             if (!$(this).is(":checked")) {
                                 $(this).trigger("click");
                             }
                         } else {
                             if ($(this).is(":checked")) {
                                 $(this).trigger("click");
                             }
                         }  
                     });
                     if (tempSupportApplyList.indexOf(2) > -1) {
                         $("#divMember #divAlipayMallID").show();
                         $("#divMember [name='AlipayMallID']").val(pageItem.AlipayMallID);
                     } else {
                         $("#divMember #divAlipayMallID").hide();
                         $("#divMember [name='AlipayMallID']").val("");
                     }
                 } else {
                     $("#divMember input[type='checkbox'][name='SupportApply']").each(function () {
                         if ($(this).is(":checked")) {
                             $(this).trigger("click");
                         }
                     });
                 }
             } else {
                 if ($("#divMember #IsOpenDefray").is(":checked")) {
                     $("#divMember #IsOpenDefray").trigger("click");
                 }
                 $("#divMember #divIsOpenDefray").hide();
                 $("#divMember #divAlipayMallID").hide();
                 $("#divMember [name='AlipayMallID']").val("");
             }

        } else {
            //$("#divFlow .tmpl-margin-between").closest(".row").hide();
            //$("#divFlow .tmpl-margin-left").closest(".row").hide();
            //$("#divFlow #IsFillet").closest(".row").hide();
            //$("#divFlow #IsStroke").closest(".row").hide();

            $("#divFlow #exhibitNum").closest(".row").show();
            $("#divFlow #activity_TitlePhoto").closest(".row").show();
            $("#divFlow #activity_BtnPhoto").closest(".row").show();
             $("#divFlow .tmpl-content-category").closest(".row").hide();
             $("#divFlow .tmpl-goods-show").closest(".row").hide();
             $("#divFlow .tmpl-goods-showtype").closest(".row").hide();
             $("#divFlow .tmpl-goods-source").closest(".row").hide();
             if (pageItem.PageAsse == 21) {
                 $("#divFlow #activity_TitlePhoto").closest(".row").hide();
                 $("#divFlow #activity_BtnPhoto").closest(".row").hide();
                 $("#divFlow #exhibitNum").closest(".row").hide();
                 $("#divFlow .hr_row").hide();
                 // 给下拉框赋值
                 $("#divFlow .tmpl-goods-show").val(pageItem.ProductDisplayStyle);
                 $("#divFlow .tmpl-goods-show").closest(".row").show();
                 $("#divFlow .tmpl-goods-source").closest(".row").show();

                 // 给下拉框赋值
                 var obj = $("#divFlow").children(".row").find(".tmpl-goods-showtype");
                 if (pageItem.ProductDataSource == 1) {
                     //团购
                     $("#divFlow .tmpl-goods-showtype option[value='1']").remove();
                     $("#divFlow .tmpl-goods-showtype option[value='2']").remove();
                     $("#divFlow .tmpl-goods-showtype option[value='3']").remove();

                     if ($("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='5']").length < 1) {
                         $(obj).append('<option value="5" selected>团购列表</option>');
                         //pageItem.ProductShowType = 5;
                     }
                     if ($("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='6']").length < 1) {
                         $(obj).append('<option value="6">团购分类</option>');
                     }

                 } else {
                     pageItem.ProductDataSource = 2;
                     //电商
                     $("#divFlow .tmpl-goods-showtype option[value='5']").remove();
                     $("#divFlow .tmpl-goods-showtype option[value='6']").remove();

                     if ($("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='2']").length < 1) {
                         $(obj).append('<option value="2" selected>精选分类</option>');
                     }
                     if ($("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='1']").length < 1) {
                         $(obj).append('<option value="1">一级分类</option>');
                     }
                     if ($("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='3']").length < 1) {
                         $(obj).append('<option value="3">精选商品</option>');
                     }
                 }

                 $("#divFlow .tmpl-goods-source").val(pageItem.ProductDataSource);
                 $("#divFlow .tmpl-goods-source").closest(".row").show();
                 
                 //if (pageItem.ProductDisplayStyle != 2) {
                 //    // 如果不是一行两个 则删除展示内容的精选商品
                 //    $("#divFlow .tmpl-goods-showtype option[value='3']").remove();
                 //} else {
                 //    if ($("#divFlow .tmpl-goods-showtype option[value='3']").length < 1) {
                 //        $("#divFlow .tmpl-goods-showtype").append('<option value="3">精选商品</option>');
                 //    }
                 //}
                
                 $("#divFlow .tmpl-goods-showtype").val(pageItem.ProductShowType);

                 $("#shoppingMallClassifyDiv").hide();
                 if (pageItem.ProductShowType == 2) {
                     GetShoppingMallCategorys(pageItem.ShoppingChoiseClassify, pageItem);
                     $("#shoppingMallClassifyDiv .shoppingMallClassify").val(pageItem.ShoppingChoiseClassify);
                     $("#shoppingMallClassifyDiv").show();
                 }
                 else if (pageItem.ProductShowType == 3) {
                     GetShoppingMallClassify(pageItem.ShoppingChoiseClassify, pageItem);
                     $("#shoppingMallClassifyDiv .shoppingMallClassify").val(pageItem.ShoppingChoiseClassify);
                     $("#shoppingMallClassifyDiv").show();
                 }
                 else if (pageItem.ProductShowType == 6)
                 {
                     GetTuanClassify(pageItem.ShoppingChoiseClassify, pageItem);
                     $("#shoppingMallClassifyDiv .shoppingMallClassify").val(pageItem.ShoppingChoiseClassify);
                     $("#shoppingMallClassifyDiv").show();
                 }
                 else {
                     $("#shoppingMallClassifyDiv .shoppingMallClassify").val("0");
                 }

                 $("#divFlow .tmpl-goods-showtype").closest(".row").show();
             }
            //if (tips == "" && (pageItem.BtnPhoto == "" || pageItem.BtnPhoto == null)) {
            //    pageItem.BtnPhoto = moreDefaultPhoto;///这是默认值
            //}
            GoodPhoto.setPhotoValue($("#activity_BtnPhoto"), { Photo: pageItem.BtnPhoto });
            //if (tips == "" && (pageItem.TitlePhoto == "" || pageItem.TitlePhoto == null)) {
            //    if (pageItem.PageAsse == 15) {
            //        pageItem.TitlePhoto = activityDefaultPhoto;

            //    }
            //    else if (pageItem.PageAsse == 16) {
            //        pageItem.TitlePhoto = disconntDefaultPhoto;
            //    } else if (pageItem.PageAsse == 17) {
            //        pageItem.TitlePhoto = integralDefaultPhoto;
            //    }
            //}
            if (!pageItem.ExhibitNum) {
                if (pageItem.PageAsse != 20 && pageItem.PageAsse != 19) {
                    switch (pageItem.PageAsse) {
                        case 15:
                            pageItem.ExhibitNum = 2;
                            break;
                        case 16:
                            pageItem.ExhibitNum = 3;
                            break;
                        case 17:
                            pageItem.ExhibitNum = 4;
                            break;
                        case 21:
                            pageItem.ExhibitNum = 10;
                            break;
                        default:
                    }
                }
            }
            $("#divFlow #exhibitNum").val(pageItem.ExhibitNum);
        }
        //编辑赋值
        //$("#divFlow .tmpl-margin-top").val(pageItem.MarginTop);
        GoodPhoto.setPhotoValue($("#activity_TitlePhoto"), { Photo: pageItem.TitlePhoto });
        var $top = $("#divFlow");
        var rowAttrs = pageItem.Attributes;
        if (pageItem.PageAsse == 20)
            getCategory(0);
        $(rowAttrs).each(function (index, item) {
            var selector = dict_AttrToEditItem[item.Name];
            $top.find(selector).closest(".row").show();

            //设置属性值
            var value = getValueByName(rowAttrs, item.Name);
            if (value == undefined || value == null) {
                value = "";
            }
            //if (item.Name == "margin-between") {
            //    selector = dict_AttrToEditItem["margin-between"];
            //    $top.find(selector).val(value.replace("px", ""));
            //}
            //if (item.Name == "padding-left") {
            //    selector = dict_AttrToEditItem["margin-left"];
            //    $top.find(selector).val(value.replace("px", ""));
            //} else if (item.Name == "sub-border-radius" || item.Name == "sub-border") {
            //    if ((value != "") == (!$top.find(selector).is(":checked"))) {
            //        $top.find(selector).trigger("click");
            //    }
            //}
            //else
            $top.find(selector).val(value);
        });

    }
    var reflashLeft = function () {
        Edit.reflashLeft();
    };
    var tips = "";
    var valid = function () {
        //验证
        tips = "";
        var pageItem = this.Data;
        //if (!pageItem.TitlePhoto && pageItem.PageAsse != 19 && pageItem.PageAsse != 20) {
        //    tips = "请选择标题图片";
        //}
        //if (!pageItem.BtnPhoto && pageItem.PageAsse != 19 && pageItem.PageAsse != 20) {
        //    tips = "请选择查看更多图片";
        //}
        if (pageItem.PageAsse == 20) {
            if (pageItem.CategoryID == 0 || pageItem.CategoryID == "0") {
                tips = "请选择瀑布流内容列表";
            }
            else if (pageItem.SubCategoryID == 0 || pageItem.SubCategoryID == "0") {
                tips = "请选择瀑布流内容列表";
            }
        } else if (pageItem.PageAsse != 19 && pageItem.PageAsse != 21) {
            var num = pageItem.ExhibitNum;
            if (!num) {
                tips = "请填写展示数量";
            } else if (parseInt(num) < 1 || parseInt(num) > 50) {
                tips = "请填写1~50的展示数量";
            }
        } else if (pageItem.PageAsse == 21) {
            //var num = pageItem.ExhibitNum;
            //if (!num && num!=0) {
            //    tips = "请填写展示数量";
            //} else if (parseInt(num) < 0 || parseInt(num) > 50) {
            //    tips = "请填写1~50的展示数量";
            //}
        } else if (pageItem.PageAsse == 19 && pageItem.IsOpenDefray) {
            var supportApplylist = [];
            //pageItem.SupportApplyList = supportApplylist;
            $("#divMember input[type='checkbox'][name='SupportApply']").each(function () {
                if ($(this).is(":checked")) {
                    supportApplylist.push(Number($(this).val()));
                }
            });
            if (pageItem.SupportApplyList == null || pageItem.SupportApplyList.length < 1) {
                tips = "请选择支持的应用";
            }
            //else {
            //    if (pageItem.SupportApplyList.indexOf(2) > -1 && $("#divMember [name='AlipayMallID']").val() == "") {
            //        tips = "请填写支付宝MallID";
            //    }
            //}
        }
        if (tips) {
            App.showTips(tips);
            Edit.editFunction(null, pageItem._pageItemIndex);
        }

        var flag = !tips;
        return flag;
    }
    var chgNaviLeftPhoto = function (photo) {
        var activity = getCurPageItem();
        activity.TitlePhoto = photo;

        reflashLeft();
    }
    var chgNaviLeftBtnPhoto = function (photo) {

        var activity = getCurPageItem();
        activity.BtnPhoto = photo;

        reflashLeft();
    }
    function getCategory(pID, type = 0) {
        $.ajax({
            type: "get",
            url: "/PageV2/GetContentCategory",
            data: { parentId: pID, mallID: Tools.GetParam("mallID") },
            dataType: "json",
            success: function (res) {
                var $top = $("#divFlow .tmpl-content-category");
                if (type != 0) {
                    var $top = $("#divFlow .tmpl-content-subcategory");
                }
                $top.empty();
                $top.prepend("<option value='0'>请选择</option>")
                if (type != 0 && pID == 0) {
                    return;
                }
                for (var i = 0; i < res.length; i++) {
                    $top.append("<option value='" + res[i].ID + "'>" + res[i].Title + "</option>");
                }
                var pageItem = getCurPageItem();
                if (pageItem == null) {
                    return;
                }
                if (type == 0) {
                    $top.val(pageItem.CategoryID);
                    if (pageItem.CategoryID != "0" && pageItem.CategoryID != 0) {
                        getCategory(pageItem.CategoryID, 1);
                    }
                } else {
                    $top.val(pageItem.SubCategoryID);
                }


            },
            error: function () {

            }
        })
    }
    function GetShoppingMallCategorys(id,pageItem) {
        $.ajax({
            type: "post",
            url: "/PageV2/GetShoppingMallCategorys",
            data: { mallID: mallid },
            dataType: "json",
            success: function (res) {
                var html = "";
                if (res.code) {
                    var isSearched = false;
                    res.data.forEach(function (item, index) {
                        if (index == 0) {
                            html += '<option value="">全部</option>';
                        }
                        if (item.ID == id) {
                            isSearched = true;
                            html += '<option value="' + item.ID + '" selected>' + item.Name + '</option>';
                        } else {
                            html += '<option value="' + item.ID + '" >' + item.Name + '</option>';
                        }
                    });
                    if (!isSearched && pageItem != undefined) {
                        pageItem.ShoppingChoiseClassify = "";
                    }
                }
                $("#selShoppingChoiseClassify").html(html);
            },
            error: function () {

            }
        })
    }
    function GetShoppingMallClassify(id, pageItem) {
        $.ajax({
            type: "post",
            url: "/PageV2/GetShoppingMallClassify",
            data: { mallID: mallid },
            dataType: "json",
            success: function (res) {
                var html = "";
                if (res.code) {
                    var isSearched = false;
                    res.data.forEach(function (item, index) {
                       /* if (index == 0) {
                            html += '<option value="">请选择</option>';
                        }  */
                        if (index == 0) {
                            //html += '<option value="">请选择</option>';
                            if (id == "") {
                                pageItem.ShoppingChoiseClassify = item.ID;
                            }
                        }
                        if (item.ID == id) {
                            isSearched = true;
                            html += '<option value="' + item.ID + '" selected>' + item.Name + '</option>';
                        } else {
                            html += '<option value="' + item.ID + '" >' + item.Name + '</option>';
                        }
                    });
                    /*if (!isSearched && pageItem != undefined) {
                        pageItem.ShoppingChoiseClassify = "";
                    }*/
                }
                $("#selShoppingChoiseClassify").html(html);
            },
            error: function () {

            }
        })
    }
    // 获取团购分类列表
    function GetTuanClassify(id, pageItem) {
        $.ajax({
            type: "post",
            url: "/PageV2/GetTuanClassify",
            data: { mallID: mallid },
            dataType: "json",
            success: function (res) {
                var html = "";
                if (res.code) {
                    var isSearched = false;
                    res.data.forEach(function (item, index) {
                        if (index == 0) {
                            //html += '<option value="">请选择</option>';
                            if (id == "") {
                                pageItem.ShoppingChoiseClassify = item.ID;
                            }
                        }
                        if (item.ID == id) {
                            isSearched = true;
                            html += '<option value="' + item.ID + '" selected>' + item.Name + '</option>';
                        } else {
                            html += '<option value="' + item.ID + '" >' + item.Name + '</option>';
                        }
                    });
                    if (id != "") {
                        if (!isSearched && pageItem != undefined) {
                            pageItem.ShoppingChoiseClassify = "";
                        }
                    }
                }
                $("#selShoppingChoiseClassify").html(html);
            },
            error: function () {

            }
        })
    }
    var handle = function () {

        $("#helpMsg_Flow").mouseover(function () {
            $("#tipsFlow").css("display", "block");
        }).mouseout(function () {
            $("#tipsFlow").css("display", "none");
        });
        $("#btnRefresh_Flow").click(function () {
            getCategory(0);
        });
        GoodPhoto.init($("#activity_TitlePhoto"), "TitlePhoto", {
            whType: 2,
            width: 750,
            height: 0,
            mb: 4,
            sugWidth: 750,
            sugHeight: 100
        }, function (resJSON) {
            chgNaviLeftPhoto(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgNaviLeftPhoto("");
        }, null, "请上传宽750PX的图片");


        GoodPhoto.init($("#activity_BtnPhoto"), "BtnPhoto", {
            whType: 2,
            width: 750,
            height: 0,
            mb: 4,
            sugWidth: 750,
            sugHeight: 100
        }, function (resJSON) {
            chgNaviLeftBtnPhoto(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgNaviLeftBtnPhoto("");
        }, null, "请上传宽750PX的图片");

        $("#divFlow .tmpl-margin-top").live("change", function () {
            if (getIsChangeCurData()) {
                var name = "margin-top";
                updateWholeAttr(name, $(this).val());
                reflashLeftBlock();
            }
        });
        // 展示样式修改
        $("#divFlow .tmpl-goods-show").live("change", function () {
            var pageItem = getCurPageItem();
            pageItem.ProductDisplayStyle = $(this).val();
            if ($(this).val() == "1") {
                pageItem.ProductShowType = 2;
            }
            //$("#pageItemList .dd-article img")[0].src = '/assets/img/picks/demo-goodsflow' + $(this).val() + '.png?v=1';
            Edit.editFunction(null,0,0,1);
        });
        // 数据来源修改
        $("#divFlow .tmpl-goods-source").live("change", function () {
            var pageItem = getCurPageItem();
            pageItem.ProductDataSource = $(this).val();
            var obj = $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype");
            if (pageItem.ProductDataSource == 1) {
                // 团购 电商的选项去除
                $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='1']").remove();
                $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='2']").remove();
                $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='3']").remove();

                if ($(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='5']").length < 1) {
                    $(obj).append('<option value="5" selected>团购列表</option>');
                    pageItem.ProductShowType = 5;
                }
                if ($(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='6']").length < 1) {
                    $(obj).append('<option value="6">团购分类</option>');
                }
            } else {
                // 电商 团购的选项去除
                $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='5']").remove();
                $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='6']").remove();
                if ($(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='2']").length < 1) {
                    $(obj).append('<option value="2" selected>精选分类</option>');
                    pageItem.ProductShowType = 2;
                }
                if ($(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='1']").length < 1) {
                    $(obj).append('<option value="1">一级分类</option>');
                }
                if ($(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype option[value='3']").length < 1) {
                    $(obj).append('<option value="3">精选商品</option>');
                }
            }
            Edit.editFunction(null, 0, 0, 1);
        });
        // 展示样式修改
        $("#divFlow .tmpl-goods-show").live("change", function () {            
            // 找到展示内容菜单
            var obj = $(this).parents("#divFlow").children(".row").find(".tmpl-goods-showtype");
            if (obj == undefined || obj.length < 1) {
                return;
            }
        });
        // 展示内容修改
        $("#divFlow .tmpl-goods-showtype").live("change", function () {
            var pageItem = getCurPageItem();
            pageItem.ProductShowType = $(this).val();
            $("#shoppingMallClassifyDiv").hide();
            if ($(this).val() == "2") {
                GetShoppingMallCategorys();
                $("#shoppingMallClassifyDiv").show();
            }
            if ($(this).val() == "3") {
                GetShoppingMallClassify("", pageItem);
                $("#shoppingMallClassifyDiv").show();
            }
            if ($(this).val() == "6") {
                GetTuanClassify("", pageItem);
                $("#shoppingMallClassifyDiv").show();
            }
        });
        $("#shoppingMallClassifyDiv .shoppingMallClassify").live("change", function () {           
            var pageItem = getCurPageItem();
            if ($(this).val() != "" && $(this).val() != "0") {
                pageItem.ShoppingChoiseClassify = $(this).val();
            } else {
                pageItem.ShoppingChoiseClassify = "";
            }
        });
        $("#divFlow .tmpl-sub-border-radius").live("change", function () {
            if (getIsChangeCurData()) {
                if ($("#divFlow .tmpl-sub-border-radius").is(":checked")) {
                    updateWholeAttr("sub-border-radius", "12px");
                } else {
                    updateWholeAttr("sub-border-radius", "");
                }
                reflashLeft();
            }
        });
        $("#divFlow .tmpl-sub-border").live("change", function () {
            if (getIsChangeCurData()) {
                if ($("#divFlow .tmpl-sub-border").is(":checked")) {
                    updateWholeAttr("sub-border", "1px solid #f2f2f2");
                } else {
                    updateWholeAttr("sub-border", "");
                }
                reflashLeft();
            }
        });

        $("#divFlow .tmpl-margin-between").live("change", function () {
            if (getIsChangeCurData()) {
                updateWholeAttr("margin-between", $(this).val());
                reflashLeft();
            }
        });
        $("#divFlow .tmpl-margin-left").live("change", function () {
            if (getIsChangeCurData()) {
                updateWholeAttr("padding-left", $(this).val() + "px");
                updateWholeAttr("padding-right", $(this).val() + "px");
                reflashLeft();
            }
        });

        $("#divFlow .tmpl-content-category").live("change", function () {
            var pageItem = getCurPageItem();

            pageItem.CategoryID = $("#divFlow .tmpl-content-category").val();
            pageItem.SubCategoryID = "0";
            getCategory(pageItem.CategoryID, 1);
        })
        $("#divFlow .tmpl-content-subcategory").live("change", function () {
            var pageItem = getCurPageItem();
            pageItem.SubCategoryID = $("#divFlow .tmpl-content-subcategory").val();
        })
        $("#divFlow #exhibitNum").live("change", function () {
            var activity = getCurPageItem();
            activity.ExhibitNum = $("#divFlow #exhibitNum").val();
        })

        $("#divMember #IsOpenDefray").live("change", function () {
            var pageItem = getCurPageItem();
            pageItem.IsOpenDefray = $("#divMember #IsOpenDefray").is(":checked");
            if (pageItem.IsOpenDefray) {
                $("#divMember #divIsOpenDefray").show();
            } else {
                $("#divMember #divIsOpenDefray").hide();
                pageItem.SupportApplyList = [];
            }
            Edit.editFunction(null, 0, 0, 1);
        })
        $("#divMember [name='SupportApply']").live("change", function () {
            var pageItem = getCurPageItem();
            var supportApplylist = [];
            $("#divMember input[type='checkbox'][name='SupportApply']").each(function () {
                if ($(this).is(":checked")) {
                    supportApplylist.push(Number($(this).val()));
                }
            });
            pageItem.SupportApplyList = supportApplylist;
            if (supportApplylist.indexOf(2) > -1) {
                $("#divMember #divAlipayMallID").show();
                $("#divMember [name='AlipayMallID']").val(pageItem.AlipayMallID);
            } else {
                $("#divMember #divAlipayMallID").hide();
                $("#divMember [name='AlipayMallID']").val("");
                pageItem.AlipayMallID = "";
            }
        });
        $("#divMember [name='AlipayMallID']").live("change", function () {           
            var curPageItem = getCurPageItem();
            curPageItem.AlipayMallID = $("#divMember [name='AlipayMallID']").val();
        });

    }
    function getCurRow() {
        return Edit.getCurPageItem();
    }
    function reflashLeftBlock() {
        Edit.reflashLeft();
    }

    var getIsChangeCurData = function () {
        return Edit.getIsChangeCurData();
    }
    var init = function () {
        getCategory(0);
        handle();

        //$("#divFlow .tmpl-margin-top").live("change", function () {
        //    if (getIsChangeCurData()) {
        //        var pageItem = getCurRow();
        //        pageItem.MarginTop = parseInt($(this).val());
        //        reflashLeftBlock();
        //    }
        //});
    }

    /**** public ****/
    this.init = init;
    this.editPageItem = editPageItem;
    this.valid = valid;
    this.addPageItem = addPageItem;
}

(function () {

    var Super = function () { };
    Super.prototype = BasePageItem.prototype;
    Flow.prototype = new Super();
})();

var FlowInstance = new Flow();
