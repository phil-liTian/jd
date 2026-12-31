var MallCategoryList = function () {


    //查询二级业态
    var initSubCategoryType = function () {
        var optionStr = "";
        var subTypeId = 0;
        var flag = false;

        var rqData = {
            code: $("#CommercialType").val(),
            mallId: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/GetSubCategoryList",
            success: function (res) {
                if (res != null && res != "") {

                    subTypeId = $("#SubCommercialTypeID").val();
                    $.each(res.SubCategoryList, function (i, item) {

                        if (item.val == subTypeId) {
                            optionStr += "<option value='" + item.val + "' selected>" + item.txt + "</option>";
                        }
                        else {
                            optionStr += "<option value='" + item.val + "'>" + item.txt + "</option>";
                        }
                    });
                    $("#SubCommercialType").html(optionStr);
                }
            },
            error: function (res) {
                App.showTips("获取二级业态失败，请重试!");
            }
        });
    };

    var handleEdit = function () {
        //猫酷一级业态
        $('#CommercialType').change(function () {
            initSubCategoryType();
        });
    };
    return {
        init: function () {
            handleEdit();
        }

    };

}();