//需要JQuery和http://res-t.mallcoo.net/lapp_standard/js/global.js支持
//传输文件的方式只支持post
var File = {
    UploadBaseURL: "",  //上传文件根路径
    Img_folder: "",     //根目录
    //fileName：         文件名（带扩展名）
    //folder：           根目录
    //data：             base64数据
    //option：           配置
    //IsWaterMark：      是否打水印
    //WaterMarkType：    水印类型
    UploadBase64: function (fileName, folder, data, option, IsWaterMark, WaterMarkType) {
        fileName = fileName || "";
        folder = folder || "";
        IsWaterMark = IsWaterMark || "";
        WaterMarkType = WaterMarkType || "";
        option = option || {};
        var _option = {
            successCallback: option.successCallback,
            errorCallback: option.errorCallback,
            showLoadingFun: option.showLoadingFun,
            hideLoadingFun: option.hideLoadingFun
        };
        if (typeof (_option.showLoadingFun) == "function") {
            _option.showLoadingFun();
        } else {
            lib.showLoading();
        }
        $.ajax({
            type: "post",
            url: File.UploadBaseURL + "/UpLoad/UpLoadBase64",
            dataType: "text",
            data: "fileName=" + fileName + "&baseFolder=&folder=" + folder + "&IsWaterMark=" + IsWaterMark + "&WaterMarkType=" + WaterMarkType + "&data=" + encodeURIComponent(data),
            beforeSend: function(xhr){
                xhr.setRequestHeader('SSOCookie', document.cookie)
			},
            success: function (res) {
                if (res != null) {
                    res = JSON.parse(res);
                }
                else {
                    lib.showError("上传文件错误，请重试");
                    return false;
                }
                if (typeof (_option.successCallback) == "function") {

                    if (util.isNullOrEmpty(res.err)) {
                        res.mapPath = util.formatImgUrl(folder + "/" + res.filePath, undefined, undefined, null, null, null, res.fileType);
                        _option.successCallback(res);
                    }
                    else {
                        lib.showError(res.err);
                    }
                }
            },
            error: function (err) {
                if (typeof (_option.errorCallback) == "function") {
                    _option.errorCallback(err);
                }
                else {
                    lib.showError("上传文件错误，请重试");
                }
            },
            complete: function (res) {
                if (typeof (_option.hideLoadingFun) == "function") {
                    _option.hideLoadingFun();
                } else {
                    lib.hideLoading && lib.hideLoading();
                }
            }
        });
    }
}
