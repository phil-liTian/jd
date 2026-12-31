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
        } else if (pageItem.PageAsse == 19) {
            $("#divFlow #activity_TitlePhoto").closest(".row").hide();
            $("#divFlow #activity_BtnPhoto").closest(".row").hide();
            $("#divFlow #exhibitNum").closest(".row").hide();
             $("#divFlow .tmpl-content-category").closest(".row").hide();
             $("#divFlow .tmpl-goods-show").closest(".row").hide();
             $("#divFlow .tmpl-goods-showtype").closest(".row").hide();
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
             if (pageItem.PageAsse == 21) {
                 $("#divFlow #activity_TitlePhoto").closest(".row").hide();
                 $("#divFlow #activity_BtnPhoto").closest(".row").hide();
                 $("#divFlow #exhibitNum").closest(".row").hide();
                 $("#divFlow .hr_row").hide();
                 // 给下拉框赋值
                 $("#divFlow .tmpl-goods-show").val(pageItem.ProductDisplayStyle);
                 $("#divFlow .tmpl-goods-show").closest(".row").show();
                 // 给下拉框赋值
                 $("#divFlow .tmpl-goods-showtype").val(pageItem.ProductShowType);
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
            url: "/api/mp/Page/GetContentCategory",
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
            //debugger
            var pageItem = getCurPageItem();
            pageItem.ProductDisplayStyle = $(this).val();
            $("#pageItemList .dd-article img")[0].src = '/assets/img/picks/demo-goodsflow' + $(this).val() + '.png?v=1';            
        });
        // 展示方式修改
        $("#divFlow .tmpl-goods-showtype").live("change", function () {
            var pageItem = getCurPageItem();
            pageItem.ProductShowType = $(this).val();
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
