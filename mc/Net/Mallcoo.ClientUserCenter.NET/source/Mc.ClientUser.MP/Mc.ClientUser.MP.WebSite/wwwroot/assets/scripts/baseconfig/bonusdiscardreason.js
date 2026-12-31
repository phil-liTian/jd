var Edit = function () {
    // 新增/编辑弹窗行数据（服务器渲染行 data-ID 保留，新行 0 由后端 maxID+1 分配）
    function addItem(divItem) {
        var len = $("#" + divItem).find("tr[name='yesData']").length;
        if (len >= 20) {
            App.showTips("最多配置20个");
            return;
        }
        $("#TitleName").html("新增作废原因");
        $("#ItemNum").val("");
        $("#ReasonName").val("");
        $("#divReasonItem").modal("show");
    }

    function confirmItem() {
        var content = $.trim($("#ReasonName").val());
        if (content == "") {
            App.showTips("请填写有效作废原因！");
            return;
        }
        var divItem = "divReasonItems";
        $("#" + divItem).find("tr[class='nodata']").remove();
        var num = $("#ItemNum").val();
        if (num == "") {
            // 新增：EJS 模板渲染新行
            var item = { ReasonName: content, DivItem: divItem };
            var result = new EJS({ text: $("#ReasonTemplate").html() }).render({ data: item, num: $("#" + divItem).find("tr[name='yesData']").length + 1 });
            $("#" + divItem).find("tbody").append(result);
            reflashItems(divItem);
        } else {
            // 编辑：更新行文本与 data-Content
            var tr = $("#" + divItem).find("tr[name='yesData'][data-Num='" + num + "']");
            tr.attr("data-Content", content);
            tr.find("td").eq(1).text(content);
        }
        $("#divReasonItem").modal("hide");
    }

    function editItem(obj, divItem) {
        var tr = $(obj).closest("tr");
        $("#TitleName").html("编辑作废原因");
        $("#ItemNum").val(tr.attr("data-Num"));
        $("#ReasonName").val(tr.attr("data-Content"));
        $("#divReasonItem").modal("show");
    }

    function delItem(obj, divItem) {
        var tr = $(obj).closest("tr");
        tr.remove();
        var len = $("#" + divItem).find("tr[name='yesData']").length;
        if (len <= 0) {
            $("#" + divItem).find("tbody").append('<tr class="nodata"><td colspan="5" style="text-align: center;">暂无数据</td></tr>');
        }
        reflashItems(divItem);
    }

    // 重排行编号
    function reflashItems(divItem) {
        var index = 1;
        $("#" + divItem).find("tr[name='yesData']").each(function () {
            $(this).find("td").eq(0).text(index);
            $(this).attr("data-Num", index);
            index++;
        });
    }

    function postData() {
        var reasonList = [];
        $("#divReasonItems").find("tr[name='yesData']").each(function (i) {
            reasonList.push({
                ID: parseInt($(this).attr("data-ID") || 0),
                ReasonName: $(this).attr("data-Content"),
                IsEnable: true,
                Sort: i + 1
            });
        });
        if ($("#OnlySelectReason").is(':checked') && reasonList.length <= 0) {
            App.showTips("仅支持选择作废原因，请至少填写一个作废原因");
            return;
        }
        var formData = {
            ID: parseInt($("#ID").val() || 0),
            MallID: parseInt($("#MallID").val()),
            OnlySelectReason: $("#OnlySelectReason").is(':checked'),
            ReasonList: reasonList
        };
        var pageContent = $("#formConfig");
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: "&postData=" + encodeURIComponent(JSON.stringify(formData)),
            url: "/BaseConfig/DoBonusDiscardReason?mallID=" + $("#MallID").val(),
            success: function (res) {
                if (res.success) {
                    App.showTips("保存成功！", 800, function () {
                        App.unblockUI(pageContent);
                        window.location.reload();
                    });
                } else {
                    App.unblockUI(pageContent);
                    App.showTips(res.err || '保存失败');
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('处理失败，请重试!');
            }
        });
    }

    function handleEdit() {
        $("#btnSave").click(function () {
            postData();
        });
    }

    return {
        init: function () {
            handleEdit();
        },
        addItem: addItem,
        confirmItem: confirmItem,
        editItem: editItem,
        delItem: delItem
    };
}();
