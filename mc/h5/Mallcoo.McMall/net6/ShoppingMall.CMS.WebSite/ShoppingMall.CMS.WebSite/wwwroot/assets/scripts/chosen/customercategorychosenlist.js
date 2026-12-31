var CustomerCategoryChosenList = function () {

    var LoadGrid = function () {
        window.location.reload();
    }

    //获取新增时展示的商品分类列表
    var getCustomerCategoryList = function (pageIndex) {
        var postData = $("#form2").ToMVCData();
        postData.PageIndex = 1;
        postData.PageSize = 10000;
        var url = "/Chosen/ChosenAddView";
        if (isPcl == 1) {
            url = "/Chosen/ChosenAddViewPCL";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange(url),
            success: function (res) {
                window.res = res;
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    $('#div_category').html(res);
                }
            },
            error: function (res) {
                App.showTips("获取数据失败，请重试或联系系统管理员", 5500);
            }
        });
    }

    //获取商品精选分类列表
    var getCustomerCategoryChosenList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#form1").ToMVCData();
        postData.PageIndex = 1;
        postData.PageSize = 10000;
        var url = "/Chosen/ChosenListView";
        if (isPcl == 1) {
            url = "/Chosen/ChosenListViewPCL";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("获取数据失败，请重试或联系系统管理员", 5500);
            }
        });
    }

    //选择
    var btnSel = function (typeID, strPhoto, strPhotoUrl, typeName, parentTypeName, linkedID, typeDesc) {
        categoryAdd(typeID, strPhoto, strPhotoUrl, typeName, parentTypeName, linkedID, typeDesc);
    }

    //增加记录
    var categoryAdd = function (typeID, strPhoto, strPhotoUrl, typeName, parentTypeName, linkedID, typeDesc) {
        var flag = true;
        var trList = $("#tblAwards tbody tr");
        if (trList.length > 0) {
            //获取数据

            for (var i = 0; i < trList.length; i++) {
                var TyID = $.trim(trList.eq(i).find('[data-name="TypeID"]').html());//类型编号
                if (typeID == TyID) {
                    flag = false;
                    break;
                }
            }
        }

        if (!flag) {
            App.showTips("该项已经被添加,不能再次添加", 2500);
            return;
        }

        var icou = $("#tblAwards tbody tr").length + 1;
        var str = '<tr><td style="text-align: center" data-name="RankSort">' + icou + '</td>';
        str += '<td style="text-align: center" data-name="URL"><input id="photoUrl" type="hidden" value="' + strPhoto + '"><img src="' + strPhotoUrl + '" /></td>';
        str += '<td data-name="TypeID" style="text-align: center">' + typeID + '</td>';
        if (linkedID <= 0) {
            str += '<td data-name="TypeName">' + typeName + '</td>';
        }
        else {  //从公共商品库同步的
            str += '<td data-name="TypeName">' + typeName + '</span><br /><a href="javascript:;"> (猫酷公共商品库)</a></td>';
        }
        str += '<td data-name="ParentTypeName">' + parentTypeName + '</td>';
        //str += '<td data-name="TypeDesc"><input type="text" value="' + typeDesc + '" class="col-md-11" /></td>';
        str += '<td class="trPosAct" style="text-align: center"><span id="top" onclick="ShiftTop(this)" data-act=1>置顶</span>&emsp;<span id="moveup" onclick="ShiftUp(this)" data-act=2>上移</span>&emsp;<span id="movedonw" onclick="ShiftDown(this)" data-act=3>下移</span>&emsp;<span id="bottom" onclick="ShiftBotton(this)" data-act=4>置底</span></td>';
        str += '<td style="text-align: center;"><a id="btnDel" onclick="delCategory(this)" class="btn default btn-xs red"><i class="icon-trash"></i>删除</a></td></tr>';
        //$("#tblAwards tbody").append(str);

        //$('#divAddShow').modal('hide');

        //增加数据
        var data = {
            MallID: $("input[name='MallID']").val(),
            ProductSource: productSource,
            ID: typeID,
            IsChosen: true,
            ChosenRank: trList.length,
        }
        var url = "/Chosen/CategoryAdd";
        if (isPcl == 1) {
            url = "/Chosen/CategoryPCLAdd";
        }
        $.ajax({
            type: "POST",
            data: data,
            url: urlChange(url),
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips("操作失败，请重试!");
                    return;
                }
                $('#divAddShow').modal('hide');
                getCustomerCategoryChosenList();
            },
            error: function (res) {
                App.showTips("操作失败，请重试!");
            }
        });
    }


    //置顶
    var ShiftTop = function (obj) {
        //获取第一行序号
        var firstValue = $(obj).parents("tbody").find("tr").eq(0).find('[data-name="ChosenRank"]').html();
        $(obj).parents("tbody").find("tr").each(function () {//循环所有行
            //如果当前行号大于循环行号 循环行号加1
            if (parseInt($(obj).parents("tr").find('[data-name="ChosenRank"]').html()) > parseInt($(this).find('[data-name="ChosenRank"]').html())) {
                $(this).find('[data-name="ChosenRank"]').html(parseInt($(this).find('[data-name="ChosenRank"]').html()) + 1);
            }
        })
        $(obj).parents("tr").find('[data-name="ChosenRank"]').html(firstValue);
        $(obj).parents("tbody").prepend($(obj).parents("tr"));

        //移动位置
        shiftUpdate();
    }


    //上移
    var ShiftUp = function (obj) {
        var prevValue = $(obj).parents("tr").prev().find('[data-name="ChosenRank"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="ChosenRank"]').html();

        $(obj).parents("tr").find('[data-name="ChosenRank"]').html(prevValue);
        $(obj).parents("tr").prev().find('[data-name="ChosenRank"]').html(currValue);
        $(obj).parents("tr").prev().before($(obj).parents("tr"));

        //移动位置
        shiftUpdate();
    }

    //下移
    var ShiftDown = function (obj) {
        var nextValue = $(obj).parents("tr").next().find('[data-name="ChosenRank"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="ChosenRank"]').html();
        $(obj).parents("tr").find('[data-name="ChosenRank"]').html(nextValue);
        $(obj).parents("tr").next().find('[data-name="ChosenRank"]').html(currValue);
        $(obj).parents("tr").next().after($(obj).parents("tr"));

        //移动位置
        shiftUpdate();
    }


    //置底
    var ShiftBotton = function (obj) {
        var lenCount = $("#tblAwards tbody tr").length;
        //获取第最后行序号
        var lastValue = $(obj).parents("tbody").find("tr").eq(lenCount - 1).find('[data-name="ChosenRank"]').html();
        //循环所有行并将序号减一处理
        $(obj).parents("tbody").find("tr").each(function () {
            if (parseInt($(obj).parents("tr").find('[data-name="ChosenRank"]').html()) < parseInt($(this).find('[data-name="ChosenRank"]').html())) {
                $(this).find('[data-name="ChosenRank"]').html(parseInt($(this).find('[data-name="ChosenRank"]').html()) - 1);
            }
        })
        $(obj).parents("tr").find('[data-name="ChosenRank"]').html(lastValue);
        //把最后一行的序号给置底行
        $(obj).parents("tbody").append($(obj).parents("tr"));

        //移动位置
        shiftUpdate();
    }

    //删除记录
    var delCategory = function (obj) {
        if (confirm("确认要删除该条数据？")) {
            var lenCount = $("#tblAwards tbody tr").length;
            //获取第最后行序号
            var lastValue = $(obj).parents("tbody").find("tr").eq(lenCount - 1).find('[data-name="ChosenRank"]').html();
            //循环所有行并将序号减一处理
            $(obj).parents("tbody").find("tr").each(function () {
                if (parseInt($(obj).parents("tr").find('[data-name="ChosenRank"]').html()) < parseInt($(this).find('[data-name="ChosenRank"]').html())) {
                    $(this).find('[data-name="ChosenRank"]').html(parseInt($(this).find('[data-name="ChosenRank"]').html()) - 1);
                }
            })

            $(obj).parents("tr").remove();

            //删除数据
            updateCategory(obj, false);
        }
    }

    //移动位置
    var shiftUpdate = function () {
        var trList = $("#tblAwards tbody tr");
        var categoryList = [];
        //获取数据
        for (var i = 0; i < trList.length; i++) {
            category = {};
            category.MallID = $("input[name='MallID']").val();
            category.ID = $.trim(trList.eq(i).find('[data-name="TypeID"]').html());//类型编号
            category.IsChosen = true;
            category.productSource = productSource;
            category.ChosenRank = i;
            categoryList.push(category);
        }
        var url = "/Chosen/CategoryUpdate";
        if (isPcl == 1) {
            url = "/Chosen/CategoryPCLUpdate";
        }
        $.ajax({
            type: "POST",
            data: { chosenCategoryList: categoryList, MallID: $("input[name='MallID']").val() },
            url: urlChange(url),
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips("操作失败，请重试!");
                }
            },
            error: function (res) {
                App.showTips("操作失败，请重试!");
            }
        });
    }

    //修改数据
    var updateCategory = function (obj, isChosen) {
        var categoryList = [];
        var data = getData(obj, isChosen);
        categoryList.push(data);
        var url = "/Chosen/CategoryUpdate";
        if (isPcl == 1) {
            url = "/Chosen/CategoryPCLUpdate";
        }
        $.ajax({
            type: "POST",
            data: { chosenCategoryList: categoryList, MallID: $("input[name='MallID']").val() },
            url: urlChange(url),
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips("操作失败，请重试!");
                }
            },
            error: function (res) {
                App.showTips("操作失败，请重试!");
            }
        });
    }

    //获取操作数据（e：当前操作标签，isChosen：是否设置成精选商品）
    var getData = function (e, isChosen) {
        var tr = $(e).parent().parent();
        var chosenCategory = {
            MallID: $("input[name='MallID']").val(),
            ProductSource: productSource,
            ID: $(tr).children("td[data-name='TypeID']").html(),
            IsChosen: isChosen,
            ChosenRank: $(tr).children("td[data-name='ChosenRank']").html(),
        };

        return chosenCategory;
    }

    ////保存
    //var CategorySave = function () {
    //    var trList = $("#tblAwards tbody tr");
    //    var fromCategoryAddList = [];
    //    if (trList.length > 0) {
    //        //获取数据
    //        for (var i = 0; i < trList.length; i++) {
    //            categorys = {};
    //            categorys.CustomerCategoryID = $.trim(trList.eq(i).find('[data-name="TypeID"]').html());//类型编号
    //            //categorys.Name = $.trim(trList.eq(i).find('[data-name="TypeName"]').html());//类型名称
    //            //categorys.Photo = $.trim(trList.eq(i).find('[data-name="URL"] input').val());//类型图片
    //            //categorys.SubName = $.trim(trList.eq(i).find('[data-name="TypeDesc"] input').val());//类型描述
    //            categorys.ChosenRank = i;
    //            fromCategoryAddList.push(categorys);
    //        }
    //    }
    //    var rqData = {
    //        formCategoryList: JSON.stringify(fromCategoryAddList),//List
    //        mallID: $("input[name='MallID']").val()
    //    };
    //    $.ajax({
    //        type: "POST",
    //        data: rqData,
    //        url: urlChange("/Chosen/CategoryAdd"),
    //        success: function (res) {
    //            if (res != null && res != "") {

    //                App.showTips("保存成功!");

    //            }
    //        },
    //        error: function (res) {
    //            App.showTips("保存失败，请重试!");
    //        }
    //    });
    //}

    var handleForm = function () {

        getCustomerCategoryChosenList();

        ////保存按钮点击事件
        //$('#btnSave').click(CategorySave);

        //查询精选分类列表按钮点击事件
        $(document).delegate("#btnSearch", "click", getCustomerCategoryChosenList);

        //刷新精选分类列表按钮 点击事件
        $(document).delegate("#btn_refresh", "click", getCustomerCategoryChosenList);

        //新增精选分类 点击事件
        $(document).delegate("#btn_Insert", "click", function () {
            $('#divAddShow').modal('show');
            getCustomerCategoryList();
        });

        //查询要选择的二级分类按钮点击事件
        $(document).delegate("#btn_Chosen_Search", "click", getCustomerCategoryList);
    }

    return {
        init: function () {
            handleForm();

            window.btnSel = btnSel;
            window.delCategory = delCategory;
            window.ShiftTop = ShiftTop;
            window.ShiftBotton = ShiftBotton;
            window.ShiftUp = ShiftUp;
            window.ShiftDown = ShiftDown;
            window.LoadGrid = LoadGrid;
        }
    };

}();