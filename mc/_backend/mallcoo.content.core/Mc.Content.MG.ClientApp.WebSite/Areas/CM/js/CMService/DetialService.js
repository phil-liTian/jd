
var DetialCMservice = {
    getDetialService: function () {
        var Data = {
            ID: Tools.GetParam("ID"),
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetCMServiceDetial",
            success: function (res) {
                if (res.m == 1&& res.result!=null) {
                    $("#OrderId").html(res.result.OrderId);
                    $("#UserRealName").html(res.result.UserRealName);
                    $("#MallCardNo").html(res.result.MallCardNo);
                    $("#OrderId").html(res.result.OrderId); 
                    $("#ServiceStartTime").html(Tools.getFDate(res.result.ServiceStartTime));
                    $("#desciption").html(res.result.Description); 
                    $("#showdate").val(Tools.getFDate(res.result.ServiceEndTime));
                    if (!!res.result.PhotoList) {
                        var arr = res.result.PhotoList.split(',');
                        for (item of arr) {
                            var s = '<div class="filephoto bar rechose" data-url="' + item + '">' +
                                '<div class="photobox"></div>' +
                                '<div class="imgbox">' +
                                '<div class="item">' +
                                '<div class="img">' +
                                '<img  src="' + item + '"/>' +
                                '</div>' +
                                '</div>' +
                                '</div>' +
                                '</div>';
                            $('#divUploadImg').closest(".filephoto").before(s);
                        }
                    }
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    },


}
$(function () {
    DetialCMservice.getDetialService();
})

