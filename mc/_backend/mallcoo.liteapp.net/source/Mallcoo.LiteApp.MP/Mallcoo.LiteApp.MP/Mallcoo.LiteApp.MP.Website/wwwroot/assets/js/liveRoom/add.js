
var initEvent = function () {
    //$(".date").datetimepicker({
    //    autoclose: true,
    //    language: 'cn'
    //});
    $("#dates").daterangepicker({
        timePicker: true,
        autoUpdateInput: false,
        locale: {
            format: 'YYYY-MM-DD HH:mm'
        },
        minDate: moment().add(10, 'm')
    }, function (start, end) {

        $("#StartTime").val(start._d.Format("yyyy-MM-dd hh:mm:ss"));
        $("#EndTime").val(end._d.Format("yyyy-MM-dd hh:mm:ss"));

        $("#dates").val(moment(start._d).format('YYYY-MM-DD HH:mm') + '  ~  ' + moment(end._d).format('YYYY-MM-DD HH:mm'));
    });

    $('#btnSave').click(function () {
        postData();
    });

    $("input[name='Type']").change(function () {
        $("#divScreenType").toggle();
    })
}

var handleUploadifyCoverImg = function () {
    App.uploadifive("CoverImgUploadify", "上传", 56, 25, "divQueueForUploadifyCoverImg", App.img_folder, App.UpLoadType.File, {
        'fileSizeLimit': '2MB', 'fileType': ['image/jpeg', 'image/png']
    }, function () {
        if (arguments[3] != null && arguments[2] != null) {
            var resJSON = eval('(' + arguments[3] + ')');
            if (resJSON.err == '') {
                var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                App.imgLoad(upUrl, function (pw, ph) {

                    $("#CoverImg").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hidCoverImg").val(App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));

                });
            }
            else {
                window.alert(resJSON.err);
            }
        }
    });
}

var handleUploadifyShareImg = function () {
    App.uploadifive("ShareImgUploadify", "上传", 56, 25, "divQueueForUploadifyShareImg", App.img_folder, App.UpLoadType.File, { 'fileSizeLimit': '1MB', 'fileType': ['image/jpeg', 'image/png'] }, function () {
        if (arguments[3] != null && arguments[2] != null) {
            var resJSON = eval('(' + arguments[3] + ')');
            if (resJSON.err == '') {
                var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                App.imgLoad(upUrl, function (pw, ph) {

                    $("#ShareImg").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hidShareImg").val(App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));

                });
            }
            else {
                window.alert(resJSON.err);
            }
        }
    });
}

var handleUploadifyFeedsImg = function () {
    App.uploadifive("FeedsImgUploadify", "上传", 56, 25, "divQueueForUploadifyFeedsImg", App.img_folder, App.UpLoadType.File, { 'fileSizeLimit': '1MB', 'fileType': ['image/jpeg', 'image/png'] }, function () {
        if (arguments[3] != null && arguments[2] != null) {
            var resJSON = eval('(' + arguments[3] + ')');
            if (resJSON.err == '') {
                var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                App.imgLoad(upUrl, function (pw, ph) {

                    $("#FeedsImg").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#hidFeedsImg").val(App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));

                });
            }
            else {
                window.alert(resJSON.err);
            }
        }
    });
}


var postData = function () {

    if (form.validate().form()) {
        var formData = {
            MallId: mallId,
            AppId: appId,
            Type: $("input[name='Type']:checked").val(),
            ScreenType: $("input[name='ScreenType']:checked").val(),
            RoomName: $("#RoomName").val(),
            StartTime: $("#StartTime").val(),
            EndTime: $("#EndTime").val(),
            AnchorName: $("#AnchorName").val(),
            AnchorWechat: $("#AnchorWechat").val(),
            CoverImg: $("#hidCoverImg").val(),
            ShareImg: $("#hidShareImg").val(),
            FeedsImg: $("#hidFeedsImg").val(),
            CloseLike: $("#CloseLike").prop("checked") ? 0 : 1,
            CloseGoods: $("#CloseGoods").prop("checked") ? 0 : 1,
            CloseComment: $("#CloseComment").prop("checked") ? 0 : 1
        }

        if (!formData.CoverImg || !formData.ShareImg) {
            App.showTips('请上传分享卡片和背景图');
            return;
        }
        $.ajax({
            type: "POST",
            data: formData,
            url: "/api/LiveRoomApi/AddLiveInfo?access_token="+$("#hid_token").val(),
            success: function (res) {
                if (res.m == 1) {
                    window.open("/LiveRoom/List?mallID=" + mallId, "_self");
                } else {
                    $("#div_LiveInfoErrMsg").html(res.e);
                    $("#div_BroadCastCode").modal('show');
                }
            },
            error: function (res) {
                App.showTips('保存失败，请重试!');
            }
        });
    }

}

var Add = {
    init: function () {
        initEvent();
        handleUploadifyCoverImg();
        handleUploadifyShareImg();
        handleUploadifyFeedsImg();
    }
};
