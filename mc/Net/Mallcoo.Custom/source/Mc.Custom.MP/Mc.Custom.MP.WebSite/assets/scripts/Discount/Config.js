var Config = function () {
    var form = $('#formEdit');
    var newList = [];

    var addConfigCategory = function () {

        var formarray = $("#formEdit").serializeArray();

        $.ajax({
            url: "/Discount/GetMemberCardConfig",
            type: "POST",
            data: { mallId: discountMallid },
            success: function (res) {

                if (res.success && res.data.CardDiscountList.length > 0) {
                    var list = res.data.CardDiscountList;
                    newList = list;
                    if (formarray.length >= list.length) {
                        //不能添加 
                        App.showTips("已配置全部卡等级");

                    } else {
                        addConfig(list);

                    }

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

        var cardid = $(target).parents("tr").find("input").data('val');
        $.each(disModel.CardDiscountList, function (index, item) {
            if(item != null && item.CardID == cardid){
                disModel.CardDiscountList.splice(index, 1);
            }
        });
    }

    var ChangeStatus = function (target) {
        var valueid = $(target).val();
        if (valueid > 0) {

            var cid = "CardDiscount_" + valueid;
            var input = $(target).parents("tr").find("input");

            var formarray = $("#formEdit").serializeArray();

            for (var i = 0; i < formarray.length; i++) {
                var item = formarray[i];
                if (item != null && item.name == cid) {
                    input.removeAttr("name");
                    App.showTips('操作失败，不可多次设置同一卡级折扣！');
                    return;
                }
            }
            input.attr('name', cid);
            input.attr('id', cid);
            input.attr('data-val', valueid);

        }
    }

    // 添加一行
    var addConfig = function (list) {

        var rowHtml = "<tr>";
        rowHtml += "<td>";
        rowHtml += "<div><select class=\"form-control\" onchange=\"Config.ChangeStatus(this)\" style=\"width:160px;display:inline-block;\"><option value=\"\">请选择</option>"
        //可以添加
        $.each(list, function (index, item) {
            rowHtml += "<option value='" + item.CardID + "'>" + item.CardTitle + "</option>";
        });

        rowHtml += "</select></div>";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<div class=\"col-md-9 form-group\"><input id=\"cardid\" name=\"cardid\" class=\"form-control\" type=\"text\" value=\"10\" autocomplete=\"off\"></div>";
        rowHtml += "</td>";
        rowHtml += "<td>";
        rowHtml += "<button id=\"deleteConfig\" class=\"btn btn-danger\" >删除</button>";
        rowHtml += "</td>";
        rowHtml += "</tr>";

        $("#configRows").append(rowHtml);

    }
     
    var saveDiscount = function (status) {

        //验证
        var data = form.serializeObject();
        if(newList.length > 0){
            var dataArray = form.serializeArray();
            var discountlist = [];
            for (var i in newList) {
                var newmodel = newList[i];
                var key = "CardDiscount_" + newmodel.CardID;

                var discountNew = parseFloat(data[key]);
                if (discountNew > 10 || discountNew <= 0) {
                    App.showTips('操作失败，折扣率设置范围有误，请重新设置！');
                    return;
                }

                $.each(dataArray, function (index, item) {
                    if (item != null && item.name == key) {
                        newmodel.CardDiscount = discountNew;
                        discountlist.push(newmodel);
                    }
                });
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
                var key = "CardDiscount_" + model.CardID;
                var discountNew = parseFloat(data[key]);
                if (discountNew > 10 || discountNew <= 0) {
                    App.showTips('操作失败，折扣率设置范围有误，请重新设置！');
                    return;
                }
                if (discount != discountNew) {
                    model.CardDiscount = discountNew;
                }
            }
        }
        


        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        var postData = {
            postData: JSON.stringify(disModel)
        };

        $.ajax({
            url: "/Discount/SaveCardConfig",
            type: "POST",
            data: postData,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips(status == 1 ? "发表成功" : '保存成功', 1500, function () {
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

        $("#btnAdd").click(function () {
            addConfigCategory();
        });

        $(document).delegate("#deleteConfig", 'click', function () {
            removeConfig(this);
        });
        
    }

    return {
        init: function () {
            Initial();

        },
        ChangeStatus: ChangeStatus
    };
}();