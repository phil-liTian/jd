//券模板单选


//点击单选按钮 ID、类型名称、状态、商场或商户、商户列表
var BtnChecked = function (id, obj) {
    $("#c_vruleID").val(id);
    $("#" + obj).prop("checked", true);
};

//确认选择
var confirmOn = function () {
    //如果没有选择
    if ($("#c_vruleID").val() == "") {
        $("#hid_Title").html("提示");
        $("#div_Modal_Msg").html("请先选择需要投放的券");
        $('#divConfirm').modal('show');
    } else//如果已经选择
    {
        var ruleID = $("#c_vruleID").val();
        //获取选择数据的值
        ruleList.forEach(function (item) {
            if (item.ID == ruleID) {
                returnItem = item;
            }
        });
    }

    window.parent && window.parent.postMessage({
        returnItem: returnItem
    }, Tools.GetParam("orgurl"))

    return returnItem;
}