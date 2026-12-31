var channelInfo= function() {
    
    var init= function() {
        App.uploadifive("IconUploadify", "上传", 56, 25, "divQueueForUploadifyIcon", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 100 && ph != 100) {
                            ShowError('图片尺寸不符!');
                            return;
                        }
                        $("#imgPapayIcon").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#IconUrl").val(App.img_folder + "/" + resJSON.filePath);
                        $('#papayIcon').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }
    return {
        init: function() {
            init();
        }
    }
}()