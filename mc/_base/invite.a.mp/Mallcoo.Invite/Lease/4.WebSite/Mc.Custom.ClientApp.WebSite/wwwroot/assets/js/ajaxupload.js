var File = {
    UploadBaseURL: "",
    Img_folder: "",
    UploadBase64: function (n, t, i, r, u, f) {
        n = n || "";
        t = t || "";
        u = u || "";
        f = f || "";
        r = r || {};
        var e = {
            successCallback: r.successCallback,
            errorCallback: r.errorCallback,
            showLoadingFun: r.showLoadingFun,
            hideLoadingFun: r.hideLoadingFun
        };
        typeof e.showLoadingFun == "function" ? e.showLoadingFun() : lib.showLoading();
        $.ajax({
            beforeSend: function (xhr) {
                xhr.setRequestHeader("SSOCookie", document.cookie);
            },
            type: "post",
            url: File.UploadBaseURL + "/UpLoad/UpLoadBase64",
            contentType: "application/x-www-form-urlencoded",
            dataType: "text/plain",
            data: "fileName=" + n + "&baseFolder=&folder=" + t + "&IsWaterMark=" + u + "&WaterMarkType=" + f + "&data=" + encodeURIComponent(i),
            success: function (n) {
                if (n != null)
                    n = JSON.parse(n);
                else
                    return lib.showError("上传文件错误，请重试"),
                    !1;
                typeof e.successCallback == "function" && (util.isNullOrEmpty(n.err) ? (n.mapPath = util.formatImgUrl(t + "/" + n.filePath, undefined, undefined, null, null, null, n.fileType),
                e.successCallback(n)) : lib.showError(n.err))
            },
            error: function (n) {
                typeof e.errorCallback == "function" ? e.errorCallback(n) : lib.showError("上传文件错误，请重试")
            },
            complete: function () {
                typeof e.hideLoadingFun == "function" ? e.hideLoadingFun() : lib.hideLoading && lib.hideLoading()
            }
        })
    }
}
