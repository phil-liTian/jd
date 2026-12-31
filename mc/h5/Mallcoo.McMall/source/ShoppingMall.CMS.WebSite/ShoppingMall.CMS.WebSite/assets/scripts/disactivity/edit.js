
var Edit = function () {
    var isPosting = false; //是否正在提交，防js重复提交
 
    var initDisItems = function (postDataList) {
        
        var postData = {
            MallID: $("#MallID").val(),
            ID: $("#ID").val(),
            postDataList: JSON.stringify(postDataList),
            CommissionType: $("input[name='CommissionType']:checked").val(),
            ReadOnly: $("#ReadOnly").val() == 1 ? true : false
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DisActivity/ItemListView"),
            success: function (res) {
                if (res) {
                    $('#items').html(res);
                } else {
                    $('#items').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var clearSTime = function () {
        $("#STime").val("");
    }

    var clearETime = function () {
        $("#ETime").val("");
    }

    // 切换佣金计算方式
    var changeComType = function (type) {

        //修改表头
        if (type == 2) {
            $("#table_items thead tr th:eq(7)").text("佣金金额(元)");
        }
        else {
            var rateSetHtml = "佣金比例(%) <a data-toggle='modal' href='#updateAllRate' style='font-size: 3px;'>批量设置<i class='icon - pencil'></i></a>";
            $("#table_items thead tr th:eq(7)").html(rateSetHtml);
        }

        $.each($("#table_items tbody tr"), function (i, tr) {
            if (type == 2) {
                $(tr).find('td:eq(8) input[name=DItemAmount]').css("display", "block");
                $(tr).find('td:eq(8) input[name=DItemRate]').css("display", "none");
            }
            else {
                $(tr).find('td:eq(8) input[name=DItemAmount]').css("display", "none");
                $(tr).find('td:eq(8) input[name=DItemRate]').css("display", "block");
            }
        });

    }
    
    // 搜索商品
    var searchItemData = function (pageIndex, isInit = false) {
        var pageContent = $('#list');
        //App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            keyword: $("#keyword").val(),
            isInit: isInit,
            DisActivityType: $("#DisActivityType").val(),
            STime: $("#STime").val(),
            ETime: $("#ETime").val(),
            jsFunc: "searchItemData",
            shopId: $("#ShopID").val(),
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 5
        };

        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DisActivity/ProductListView"),
            success: function (res) {
                if (res) {
                    $('#list').html(res);
                } else {
                    $('#list').html("暂无数据");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    // 全部-勾选精选商品
    var checkboxAll = function (e) {
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            $(item).prop("checked", $(e).prop("checked"));
        });
    }

    // 单选商品
    var checkboxOne = function (e) {
        var checkThis = null;
        if (e.tagName == "INPUT") {
            checkThis = $(e).parent().parent().find("input[type='checkbox']");
            $(e).parent().find("input[type='checkbox']").prop("checked", !($(e).parent().find("input[type='checkbox']").prop("checked")));
        }
        else if (e.tagName == "TD") {
            checkThis = $(e).parent().find("input[type='checkbox']");
        }
        checkThis.prop("checked", !(checkThis.prop("checked")));
        var isChecked = true;   //“勾选全部”当前的选择状态
        $.each($("#table_selectProduct tbody input[type='checkbox']"), function (index, item) {
            if ($(item).prop("checked") == false) {
                isChecked = false;
                return false;
            }
        });
        $("#chk_allCheck").prop("checked", isChecked);
    }

    var newAddSku = [];
    // 确定选中商品
    var confirmOK = function () {
        // 获取确定选中的商品
        var $products = $("#table_selectProduct tbody input[type='checkbox']:checked");

        if ($products.length == 0) {
            App.showTips("请至少勾选一个商品");
            return;
        }
        
        getProductsSelectedInModal($products);

        $("#itemSelectModal").modal("hide");
    };

    // 获取弹出框已选商品
    var getProductsSelectedInModal = function ($products) {
      
        var cType = $("input[name='CommissionType']:checked").val();
        $.each($products, function (index, item) {
            if (newAddSku.indexOf($(item).data("propertyvalueids")) <= -1) {
                var newTR = '<tr>';
                newTR += '<td style="vertical-align: middle; text-align: center;display:none;"><input type="checkbox" name="chk_CheckProduct"';
                newTR += 'data-mallid="' + $(item).data("mallid") + '" data-shopid="' + $(item).data("shopid") + '"';
                newTR += 'data-shopname="' + $(item).data("shopname") + '" data-productid="' + $(item).data("productid") + '" data-productcode="' + $(item).data("productcode") + '"';
                newTR += 'data-productname="' + $(item).data("productname") + '" data-sumprice="' + $(item).data("sumprice") + '" data-channelid="' + $(item).data("channelid") + '"';
                newTR += 'data-channelname="' + $(item).data("channelname") + '" data-propertyvalueids="' + $(item).data("propertyvalueids") + '" data-propertyvaluenames="' + $(item).data("propertyvaluenames") + '"';
                newTR += 'data-photofullurl="' + $(item).data("photofullurl") + '" data-photourl="' + $(item).data("photourl") + '" data-productspecid="' + $(item).data("productspecid") + '"';
                newTR += 'data-ditemrate="1" data-ditemamount="0" data-storecount="' + $(item).data("storecount") + '"';
                newTR += 'data-id="0" value="' + $(item).data("propertyvalueids") + '" />';
                newTR += '</td>';

                newTR += '<td style="vertical-align:middle;">' + $(item).data("productcode") + '</td>';
                newTR += '<td style="vertical-align:middle;">' + $(item).data("productname") + '</td>';
                newTR += '<td style="vertical-align:middle;">' + $(item).data("shopname") + '</td>';
                newTR += '<td style="vertical-align:middle;">' + $(item).data("channelname") + '</td>';
                newTR += '<td style="vertical-align:middle;">' + $(item).data("sumprice") + '</td>';
                newTR += '<td style="vertical-align:middle;">' + $(item).data("propertyvaluenames") + '</td>';
                newTR += '<td style="vertical-align:middle;">' + $(item).data("storecount") + '</td>';

                newTR += '<td style="vertical-align:middle;">';
                newTR += '<input style="display:' + (cType == 2 ? 'none' : '') + '" type="number" name="DItemRate" class="form-control input-small" step="0.01" min="0.01" max="999999" maxlength="6" onkeyup="this.value=this.value.replace(/^\\D*(\\d*(?:\\.\\d{0,2})?).*$/g, \'$1\')" />';
                newTR += '<input style="display:' + (cType != 2 ? 'none' : '') + '" type="number" name="DItemAmount" class="form-control input-small" value="0" step="0.01" min="0.01" max="999999" maxlength="6" onkeyup="Edit.ClearNoNum(this)">';
                newTR += '</td>';

                newTR += '<td style="vertical-align:middle;"><a id = "btnDel" onclick = "Edit.beginDelItem(this)" class="btn default btn-xs red" > <i class="icon-trash"></i>删除</a ></td >';
                newTR += '</tr>';

                $("#tbody_items").append(newTR);
                newAddSku.push($(item).data("propertyvalueids"));
            }
        });
    };

    //过滤Decimal
    function ClearNoNum(obj) {
        obj.value = obj.value.replace(/[^\d.]/g, ""); //清除“数字”和“.”以外的字符  
        obj.value = obj.value.replace(/\.{2,}/g, "."); //只保留第一个. 清除多余的  
        obj.value = obj.value.replace(".", "$#$").replace(/\./g, "").replace("$#$", ".");
        obj.value = obj.value.replace(/^(\-)*(\d+)\.(\d\d).*$/, '$1$2.$3'); //只能输入两个小数  
        if (obj.value.indexOf(".") < 0 && obj.value != "") { //以上已经过滤，此处控制的是如果没有小数点，首位不能为类似于 01、02的金额 
            obj.value = parseFloat(obj.value);
            var p11 = /[^\d]/g;
            var p22 = /(\d{4})\d*$/g;
            var p44 = /(\d*)\4/g;
            obj.value = obj.value.replace(p11, "").replace(p22, "$1").replace(p44, "$1$2");
        }
    }

    var beginDelItem = function (obj) {
        if (confirm("确定删除？")) {
            var propertyValueIds = $(obj).closest("tr").find("input[name='chk_CheckProduct']").val();
            $.each(newAddSku, function (index, item) {
                if (item == propertyValueIds) {
                    newAddSku.splice(index, 1);
                    return false;
                }
            });

            $(obj).closest("tr").remove();
        }
    };

    var doEdit = function () {
        if (isPosting == true) {
            console.log("resubmit");
            return;
        }
        else {
            isPosting = true;
        }

        var activity = $("#form1").serializeObject();
        activity.TotalCap = activity.TotalCap * 100;//上线金额转为分
        activity.UserCap = activity.UserCap * 100;//上线金额转为分
        activity.DisActivityType = $("#DisActivityType").val();
        var specs = $("#table_items tbody input[type='checkbox']");

        var items = [];
        $.each(specs, function (index, item) {
            var postData = {
                ID: $(item).data("id"),
                MallID: $(item).data("mallid"),
                ShopID: $(item).data("shopid"),
                ShopName: $(item).data("shopname"),
                ProductID: $(item).data("productid"),
                ProductName: $(item).data("productname"),
                ProductCode: $(item).data("productcode"),
                PropertyValueNames: $(item).data("propertyvaluenames"),
                PropertyValueIds: $(item).data("propertyvalueids"),
                ProductSpecID: $(item).data("productspecid"),
                PhotoUrl: $(item).data("photourl"),
                PhotoFullUrl: $(item).data("photofullurl"),
                SumPrice: $(item).data("sumprice"),
                StoreCount: $(item).data("storecount"),
                ChannelID: $(item).data("channelid"),
                ChannelName: $(item).data("channelname"),
                DItemRate: $(item).data("ditemrate"),
                DItemAmount: $(item).data("ditemamount"),
            }
            items.push(postData);
        });

        var postData = {
            Activity:activity,
            Items:items
        };

        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/DisActivity/DoEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = "/DisActivity/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('保存失败！' + res.err,5000);
                    isPosting = false;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
                isPosting = false;
            }
        });
    };

    //绑定规格值相关的值变更事件
    var bindChangeEvent = function () {
        $(document).delegate("input[name='DItemRate']", "change",
            function () {
                var dataElement = $($(this).closest("tr").find("input[type='checkbox']"));
                dataElement.data("ditemrate", $(this).val());
            }
        );
        $(document).delegate("input[name='DItemAmount']", "change",
            function () {
                var dataElement = $($(this).closest("tr").find("input[type='checkbox']"));
                dataElement.data("ditemamount", $(this).val());
            }
        );
    }

    //批量设置比例
    var updateAllRate = function () {
        var allRateValue = $("#allRateValue").val();
        
        $.each($("#table_items tbody tr"), function (i, tr) {
            $(tr).find('td:eq(8) input[name=DItemRate]').val(allRateValue);
            $($(tr).find("input[type='checkbox']")).data("ditemrate", allRateValue);
        });

        $("#updateAllRate").hide()
    }

    var handle = function () {

        $('#STime,#ETime').datetimepicker({
            format: 'yyyy-mm-dd hh:ii',
            dateFormat: 'yyyy-mm-dd',
            timeFormat: 'HH:mm',
            language: 'zh-CN',
            todayBtn: 1,
            autoclose: 1,
            todayHighlight: 1,
            startView: 2,
            minView: 0,
            forceParse: 0
        });

        // 查询商品
        $("#btnSearchItem").click(function () {
            searchItemData();
        });

        // 确定选中商品
        $("#btnConfirmOK").click(function () {
            confirmOK();
        });

        //添加商品
        $("#btnAddProduct").click(function () {
            var postData = $("#form1").serializeObject();
            if (!postData.STime || !postData.ETime || postData.Name == "" || postData.DisActivityType==0) {
                App.showTips("请选择活动时间、名称、有效期、分销活动类型后，再添加分销商品");
                return;
            }

            searchItemData(1, true);

            $("#keyword").val("");
            $("#itemSelectModal").modal("show");
            $("#itemSelectModal").on("shown.bs.modal", function () {
                $("#ShopID").val(0);
                $('#itemSelectModal #ShopID').select2({
                    placeholder: "请选择",
                    allowClear: true
                });
            })
        });

        //获取对应补差优惠项内容
        $('#DisActivityType').on('change', function () {
           
            var disActivityType = $("#DisActivityType").val();
           
            if (disActivityType == 2) {//用户端分销
                $("#DisActivityTypeTips").html("由商场用户之间参与商品分享");
               
            }
            else {
                $("#DisActivityTypeTips").html("仅限猫管家端由店员分享商品");
              
            }
        });
    }

    return {
        init: function () {
            handle();
            bindChangeEvent();
            initDisItems("");
            //var id = $("#ID").val();
            //if (id > 0) {
               
            //}

            window.searchItemData = searchItemData;
            window.checkboxOne = checkboxOne;
            window.checkboxAll = checkboxAll;
        },
        changeComType: changeComType,
        doEdit: doEdit,
        clearSTime: clearSTime,
        clearETime: clearETime,
        beginDelItem: beginDelItem,
        updateAllRate: updateAllRate,
        ClearNoNum: ClearNoNum,
    };
}();