//券模板多选


//点击多选按钮 ID、类型名称、状态、商场或商户、商户列表
var BtnChecked = function (id, obj, isInputCheck) {
    var checked = $("#" + obj).prop("checked");

    //只有当非多选框本身控件点击时，才需要对多选框做选中操作
    if (!isInputCheck) {
        checked = !checked; //变更选中状态
        $("#" + obj).prop("checked", checked);
    }

    //当前已经选中的券模板ID数组 操作
    ruleIDArrayHandle(id, checked);
};

//当前已经选中的券模板ID数组 操作
var ruleIDArrayHandle = function (id, checked) {
    var index = $.inArray(id, ruleIdCheckedArray);

    //选中
    if (checked) {
        if (index == -1) {  //将选中ID存入数组中
            ruleIdCheckedArray.push(id);
        }
    }
    else {  //取消选中
        if (index != -1) {  //将取消选中的ID从数组中剔除
            ruleIdCheckedArray.splice(index, 1);
        }
    }
}

//确认选择
var confirmOn = function () {
    //如果没有选择
    if (ruleIdCheckedArray.length == 0) {
        $("#hid_Title").html("提示");
        $("#div_Modal_Msg").html("请先选择需要投放的券");
        $('#divConfirm').modal('show');
        return;
    }

    //获取选择的数据并返回给调用业务
    returnItem = [];
    ruleIdCheckedArray.forEach(function (ruleID) {
        ruleList.forEach(function (rule) {
            if (ruleID == rule.ID) {
                returnItem.push(rule);
            }
        });
    });

    window.parent && window.parent.postMessage({
        returnItem: returnItem
    }, Tools.GetParam("orgurl"))

    return returnItem;
}

//清空所有选择 按钮点击事件
var btn_clearCheckbox = function () {
    //清空所有选择
    ruleIdCheckedArray = [];
    var trList = $("#table_ruleput tbody tr");
    for (var i = 0; i < trList.length; i++) {
        var tr = $(trList[i]);
        $($(tr.children("td")[0]).children("input[type='checkbox']")).prop("checked", false);
    }

    //提示已清空
    $("#span_checkbox_clear_tip").show();
    setTimeout(function () {
        $("#span_checkbox_clear_tip").hide();
    }, 3000);
}