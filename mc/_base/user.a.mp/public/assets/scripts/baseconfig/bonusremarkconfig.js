var Edit = function () {
    var form = $('#formConfig');
    var form1 = $('#formRemarkItem');
    var indexNum = 100;
    var divTableItem = "";
    //新增、编辑
    var postData = function () {
        var pageContent = $('#formConfig');

        if (form.validate().form()) {
            App.blockUI(pageContent, false);
            var formData = form.serializeObject();

            var bonusRemarkListData = [];
            var bonusKfRemarkListData = [];

            formData.MallID = $("#MallID").val();
            formData.OnlyBonusRemark = $("#OnlyBonusRemark").is(':checked');
            formData.OnlyKfRemark = $("#OnlyKfRemark").is(':checked');

            $("#divBonusRemarkItems table tbody tr[name='yesData']").each(function () {
                bonusRemarkListData.push({
                    Content: $(this).attr("data-Content"),
                    IsDisplay: $(this).data("isdisplay"),
                });
            });
            $("#divBonusKfRemarkItems table tbody tr[name='yesData']").each(function () {
                bonusKfRemarkListData.push({
                    Content: $(this).attr("data-Content"),
                    IsDisplay: $(this).data("isdisplay"),
                });
            });
            formData.BonusRemarkList = bonusRemarkListData;
            formData.BonusKfRemarkList = bonusKfRemarkListData;
            console.log(formData);

            // MpService 中缺少此接口，暂时保留 $.ajax 调用
            $.ajax({
                type: "POST",
                data: "&postData=" + encodeURIComponent(JSON.stringify(formData)),
                url: "/api/user/BaseConfig/DoBonusRemarkConfig?mallID=" + $("#MallID").val(),
                success: function (res) {
                    if (res.success == true) {
                        App.showTips("提交成功！", 3000, function () {
                            App.unblockUI(pageContent);
                            window.location.reload();
                        });
                    }
                    else {
                        App.unblockUI(pageContent);
                        App.showTips(res.Message);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('处理失败，请重试!');
                }
            });
        }
    }

    var handleEdit = function () {

        //保存配置
        $('#btnSave').click(function () {
            postData();
        });

        $("#OnlyBonusRemark").on('switchChange.bootstrapSwitch change', function () {
            if ($(this).is(":checked") == true) {
                $("#rowRemarkList").show();
            } else {
                $("#rowRemarkList").hide();
            }
        });

        $("#OnlyKfRemark").on('switchChange.bootstrapSwitch change', function () {
            if ($(this).is(":checked") == true) {
                $("#rowKfRemarkList").show();
            } else {
                $("#rowKfRemarkList").hide();
            }
        });
    };

    //添加列表项
    function addItem(obj) {
        divTableItem = obj;
        var itemCount = $("#" + obj + " table tbody tr[name='yesData']").length;
        if (itemCount >= 20) {
            App.showTips("操作已取消，最多支持添加20个预设备注，无法再添加！");
            return;
        }

        ///置空
        $("#TitleName").text("新增备注");
        if (divTableItem == 'divBonusRemarkItems') {
            $("#ContentTitle").text("备注:");
        } else {
            $("#ContentTitle").text("客服备注:");
        }

        $("#ItemNum").val("");
        $("#Content").val("");
        $("#IsDisplay").val(1);

        $("#divRemarkItem").modal("show");
        $("#Content").removeAttr("readonly");
    }

    //确认增加或修改列表项
    function confirmItem() {
        if ($("#Content").val().trim() == "" || $("#Content").val().trim() == undefined) {
            App.showTips("请填写有效备注！");
            return;
        }
        //删除“无数据”行
        if ($("#" + divTableItem + " table tbody tr.nodata").length > 0) {
            $("#" + divTableItem + " table tbody tr.nodata").remove();
        }

        var item = {};

        item.Content = $("#Content").val().trim();
        item.DivItem = divTableItem;
        //列表展现
        if ($("#ItemNum").val() == "") {//添加
            var num = $("#" + divTableItem + " table tbody tr[name='yesData']").length;
            var template = $("#RemarkTemplate").html();
            item.isDisplay = 1;
            var html = new EJS({ text: template }).render({ data: item, num: num == 0 ? 1 : num + 1 });
            $("#" + divTableItem + " table tbody").append(html);
            reflashItems(divTableItem);
        }
        else {//编辑
            var trIndex = $("#ItemNum").val() - 1;
            var editTR = $("#" + divTableItem + " table tbody tr")[trIndex];

            $($(editTR).find("td")[1]).text(item.Content);

            $(editTR).attr("data-Content", item.Content);
        }

        $("#divRemarkItem").modal("hide");
    }

    //编辑列表项
    function editItem(obj, divItems) {
        divTableItem = divItems;
        $("#TitleName").text("编辑备注");
        if (divTableItem == 'divBonusRemarkItems') {
            $("#ContentTitle").text("备注:");
        } else {
            $("#ContentTitle").text("客服备注:");
        }

        var content = $(obj).closest("tr").attr("data-Content");
        var num = $(obj).closest("tr").attr("data-Num");

        $("#ItemNum").val(num);
        $("#Content").val(content);

        $("#divRemarkItem").modal("show");
    }

    //删除列表项
    /*function delItem(obj, divItems) {
        $(obj).closest("tr").remove();
        var dataTr = $("#" + divItems + " table tbody");
        $("#" + divItems +" table tbody tr[name='yesData']").filter(function () {
            return $(this).data("num") == $(obj).closest("tr").data("num");
        }).remove();
        if ($(dataTr).find("tr[name='yesData']").length == 0) {
            var str = NoDataTemplate.div();
            dataTr.append(str);
        }
        reflashItems(divItems);
    }*/

    //删除列表项
    function delItem(obj, divItems) {
        $(obj).closest("tr").remove();
        var dataTr = $("#" + divItems + " table tbody");
        if ($(dataTr).find("tr[name='yesData']").length == 0) {
            var str = NoDataTemplate.div();
            dataTr.append(str);
        }
        reflashItems(divItems);
    }

    //显示或者隐藏
    function hideItem(obj, divItems) {
        var isDisplay = $(obj).closest("tr").data("isdisplay");

        if (isDisplay == 1) {
            _isDisplay = 0;
            $(obj).text("隐藏");
        } else {
            _isDisplay = 1;
            $(obj).text("显示");
        }
        $(obj).closest("tr").data("isdisplay", _isDisplay);

    }



    //移动、删除时重新展现列表项
    function reflashItems(obj) {
        //展现列表项
        //$("#divFuncItems table tbody").empty();
        var dataTr = $("#" + obj + " table tbody tr[name='yesData']");
        var num = 1;
        if (dataTr.length > 0) {

            $(dataTr).each(function () {
                $(this).find("td:eq(0)").text(num);
                $(this).attr("data-Num", num);
                num++;
            });
        }
    }


    //////////////////////////////  End Function //////////////////////////////

    return {
        init: function () {
            handleEdit();
        },
        addItem: addItem,
        confirmItem: confirmItem,
        editItem: editItem,
        delItem: delItem,
        hideItem: hideItem
    };
}();