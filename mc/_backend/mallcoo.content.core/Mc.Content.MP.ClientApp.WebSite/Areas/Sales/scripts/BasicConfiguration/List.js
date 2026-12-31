

var List = function () {

    var handleForm = function () {
        //其他配置项
        //bootstrapSwitch
        //$('.make-switch').bootstrapSwitch();

        $('#IsSaleDataNeedApprove,#IsSaleDataNeedPhoto,#IsSalesShopGroup,#IsBusinessHours').change(function () {
            SaveOtherConfig();
        });
    }

    //MallConfig  上报数据是否需要审核、是否必须上传单据图片、是否自定义商家分组
    var SaveOtherConfig = function () {

        var rqData = {
            mallID: $("#mallID").val(),
            isSaleDataNeedApprove: $("#IsSaleDataNeedApprove").is(':checked'),
            isSaleDataNeedPhoto: $("#IsSaleDataNeedPhoto").is(':checked'),
            isSalesShopGroup: $("#IsSalesShopGroup").is(':checked'),
            isBusinessHours: $("#IsBusinessHours").is(':checked'),
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Sales/BasicConfiguration/SaveOtherConfig",
            success: function (res) {
            },
            error: function (res) {
            }
        });
    }


    return {
        init: function () {
            handleForm();
        },

    };
}();
