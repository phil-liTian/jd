var Page = function () {
    var form = $('#formEdit');
    var newList = [];
    var opShop;


    var GetMemberCardConfig = function () {

        $.ajax({
            url: "/Discount/GetMemberCardConfig",
            type: "POST",
            data: { mallId: discountMallid },
            success: function (res) {

                if (res.success && res.data.CardDiscountList.length > 0) {
                    var list = res.data.CardDiscountList;
                    newList = list;

                } else {
                    App.showTips("获取卡等级失败");

                }
            },
            error: function () {
                App.showTips("获取卡等级失败");
            }
        });
    }

    var addConfigCategory = function () {

        $.ajax({
            url: "/Discount/GetMemberCardConfig",
            type: "POST",
            data: { mallId: discountMallid },
            success: function (res) {

                if (res.success && res.data.CardDiscountList.length > 0) {
                    var list = res.data.CardDiscountList;
                    newList = list;
                    //if (formarray.length >= list.length) {
                    //    //不能添加 
                    //    App.showTips("已配置全部卡等级");

                    //} else {

                    addConfig(list);

                    //}

                } else {
                    App.showTips("获取卡等级失败");

                }
            },
            error: function () {
                App.showTips("获取卡等级失败");
            }
        });
    }

    // 删除一行
    var removeConfig = function (target) {
        $(target).parents("tr").remove();
        debugger;
        var cardid = $(target).parents("tr").find("input").data('val');
        $.each(disModel.CardDiscountList, function (index, item) {
            if (item != null && item.CardID == cardid) {
                //disModel.CardDiscountList.splice(index, 1);
            }
        });
    }

    var ChangeStatus = function (target) {
        var valueid = $(target).val();
        if (valueid > 0) {

            var cid = "CardDiscount_";// + valueid;
            var input = $(target).parents("tr").find("input");

            var formarray = $("#formEdit").serializeArray();

            //for (var i = 0; i < formarray.length; i++) {
            //    var item = formarray[i];
            //    if (item != null && item.name == cid) {
            //        input.removeAttr("name");
            //        App.showTips('操作失败，不可多次设置同一卡级折扣！');
            //        return;
            //    }
            //}
            input.attr('name', cid);
            //input.attr('id', cid);
            $(input).data('val', valueid)
            //input.attr('data-val', valueid);

        }
    }

    // 添加一行
    var addConfig = function (list) {

        var rowHtml = "<tr class=\"levelModel\">";
        rowHtml += "<td>";
        rowHtml += "<div><select class=\"form-control\" onchange=\"Page.ChangeStatus(this)\" style=\"width:150px;display:inline-block;\"><option value=\"\">请选择</option>"
        //可以添加
        $.each(list, function (index, item) {
            rowHtml += "<option value='" + item.CardID + "'>" + item.CardTitle + "</option>";
        });
        rowHtml += "</select></div>";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<div style='width:120px;display:inline-block;' class=\"col-md-6 form-group\"><input name=\"cardid\" class=\"form-control CardDiscount_\" type=\"text\" value=\"10\" autocomplete=\"off\"></div>";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<span class='approvalShopName' style='white-space:pre-wrap;width:600px;'></span><br /><span class='approvalShopNumber' style='white-space:pre-wrap;width:600px;color:cornflowerblue'></span>";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<button type='button' data-sobjs='' data-sids='' onclick='Page.selectShop(this); return false; ' class='btn btn-primary has-Business-Select-Num'>编辑商户</button>";
        rowHtml += "<button type='button' onclick='Page.removeConfig(this); return false;' class=\"btn btn-danger\" >删除</button>";
        rowHtml += "</td>";
        rowHtml += "</tr>";

        $("#configRows").append(rowHtml);

    }

    var saveDiscount = function (status) {

        //验证
        var data = form.serializeObject();
        var key = "CardDiscount_";// + newmodel.CardID;
        var discountS = data[key];
        debugger;
        if (newList.length > 0) {
            var discountlist = [];
            if (discountS.indexOf(',') > -1) {
                //debugger;
                var discountL = discountS.split(',');
                for (var j in discountL) {
                    var discountNew = parseFloat(discountL[j]);
                    if (discountNew > 10 || discountNew <= 0) {
                        App.showTips('操作失败，折扣率设置范围有误，请重新设置！');
                        return;
                    }
                    var cardDiscount = $('#formEdit').find(".CardDiscount_")[j];
                    var cardID = $(cardDiscount).data('val');
                    var button = $('#formEdit').find(".has-Business-Select-Num")[j];

                    for (var i in newList) {
                        let nmodel = newList[i];
                        var newmodel = {
                            CardID: nmodel.CardID,
                            CardLevel: nmodel.CardLevel,
                            CardTitle: nmodel.CardTitle,
                            CardCode: nmodel.CardCode
                        };
                        if (cardID == newmodel.CardID) {
                            newmodel.ApprovalShopList = $(button).data("sobjs") || [];
                            newmodel.CardDiscount = discountNew;
                            discountlist.push(newmodel);
                        }
                    }
                }
            } else {
                var discountNew = parseFloat(discountS);
                if (discountNew > 10 || discountNew <= 0) {
                    App.showTips('操作失败，折扣率设置范围有误，请重新设置！');
                    return;
                }
                var cardDiscount = $('#formEdit').find(".CardDiscount_")[0];
                var cardID = $(cardDiscount).data('val');
                var button = $('#formEdit').find(".has-Business-Select-Num")[0];

                for (var i in newList) {
                    let nmodel = newList[i];
                    var newmodel = {
                        CardID: nmodel.CardID,
                        CardLevel: nmodel.CardLevel,
                        CardTitle: nmodel.CardTitle,
                        CardCode: nmodel.CardCode
                    };
                    if (cardID == newmodel.CardID) {
                        newmodel.ApprovalShopList = $(button).data("sobjs") || [];
                        newmodel.CardDiscount = discountNew;
                        discountlist.push(newmodel);
                    }
                }
            }
            if (discountlist.length <= 0) {
                App.showTips('操作失败');
                return;
            }
            disModel.CardDiscountList = discountlist;
        } else {
            for (var i in disModel.CardDiscountList) {
                var model = disModel.CardDiscountList[i];
                var discount = model.CardDiscount;
                //var key = "CardDiscount_" + model.CardID;
                //var discountNew = parseFloat(data[key]);
                var button = $('#formEdit').find(".has-Business-Select-Num")[i];
                var cardDiscount = $('#formEdit').find(".CardDiscount_")[i];
                var discountNew = $(cardDiscount).val();
                model.ApprovalShopList = $(button).data("sobjs") || [];
                if (discountNew > 10 || discountNew <= 0) {
                    App.showTips('操作失败，折扣率设置范围有误，请重新设置！');
                    return;
                }
                if (discount != discountNew) {
                    model.CardDiscount = discountNew;
                }
            }
        }

        //验证 同一商户，同一卡级，只能有一条
        for (var i in disModel.CardDiscountList) {
            var model = disModel.CardDiscountList[i];
            //debugger;

            var newArr = disModel.CardDiscountList.filter(function (obj) {
                return obj.CardID == model.CardID;
            });

            if (newArr.length > 1) {
                // 有重复的
                var shopList = [];
                for (var j in newArr) {
                    var sl = newArr[j].ApprovalShopList;
                    for (var x in sl) {
                        var shopid = sl[x];
                        shopList.push(shopid.ShopID);
                    }
                }
                //debugger;

                var newShopIDList = shopList.filter(function (element, index, self) {
                    return self.indexOf(element) === index;
                });
                debugger;
                if (newShopIDList.length != shopList.length) {
                    //商户有重复；
                    App.showTips('同一卡级商户不能重复，请重新设置！');
                    return;
                }
            }

        }


        //debugger;
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        var postData = {
            postData: JSON.stringify(disModel)
        };
        $.ajax({
            url: "/Discount/SaveCardShopConfig",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
                        window.location.reload();
                        if (status == 0) {
                            //setTimeout(function () { window.location.href = "/Article/Edit?mallID=" + $("#MallID").val() + "&articleId=" + res.aid + "&_t=3&groupID=1"; }, 500);
                        }
                        else {
                            //window.location.href = "/Article/List/?mallID=" + $("#MallID").val() + "&groupID=1";
                        }
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    }

    var Initial = function () {

        $("#btnSave").click(function () {
            saveDiscount();//保存
        });

        GetMemberCardConfig();

        $("#btnAdd").click(function () {
            //addConfigCategory();
            debugger;
            if (newList.length > 0) {
                addConfig(newList);
            } else {
                addConfigCategory();
            }

        });

    }

    // 选择商户
    var selectShop = function (target) {
        opShop = $(target);

        seller_shopIdList = opShop.data("sids") || [];//.find(".has-Business-Select-Num")
        unselected_shopIdList = [];
        unselected_shopIdList = $.unique(unselected_shopIdList);

        App.blockUI(form, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: Menu.siteUrl + "/Coupons/SelectShopView?mallID=" + Tools.GetParam("mallid"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI(form);

                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(form);
            }
        });
        return false;
    };

    var addShop = function (shops, sids) {//.find(".has-Business-Select-Num")

        opShop.data("sobjs", shops)
            .data("sids", sids);
        if (shops.length > 0) {
            var shopName = '';
            for (var i in shops) {
                if (i < 35) {
                    var shopItem = shops[i];
                    var name = shopItem.ShopName + "；";
                    shopName += name;
                }
            }
            opShop.parents('.levelModel').find('.approvalShopName').html(shopName);
            if (shops.length < 30) {
                opShop.parents('.levelModel').find('.approvalShopNumber').html('');
            } else {
                opShop.parents('.levelModel').find('.approvalShopNumber').html('共选择 ' + shops.length + ' 个商户');
            }
        } else {
            opShop.parents('.levelModel').find('.approvalShopName').html('');
            opShop.parents('.levelModel').find('.approvalShopNumber').html('');
        }
    };

    var clearNoNum = function (discountNumber) {
        discountNumber.value = discountNumber.value.replace(/[^\d.]/g, "");  //清除“数字”和“.”以外的字符  
        discountNumber.value = discountNumber.value.replace(/\.{2,}/g, "."); //只保留第一个. 清除多余的  
        discountNumber.value = discountNumber.value.replace(".", "$#$").replace(/\./g, "").replace("$#$", ".");
        discountNumber.value = discountNumber.value.replace(/^(\-)*(\d+)\.(\d).*$/, '$1$2.$3');//只能输入一个小数  
        if (discountNumber.value.indexOf(".") < 0 && discountNumber.value != "") {//以上已经过滤，此处控制的是如果没有小数点，首位不能为类似于 01、02的金额 
            discountNumber.value = parseFloat(discountNumber.value);
        }
    }

    return {
        init: function () {
            disModel = $("#Model").data('model');
            Initial();

        },
        ChangeStatus: ChangeStatus,
        addShop: addShop,
        selectShop: selectShop,
        removeConfig: removeConfig,
        clearNoNum: clearNoNum,
    };
}();