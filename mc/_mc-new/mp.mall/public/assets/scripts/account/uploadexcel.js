var Edit = function () {

    var initUploadBtn = function () {
        var postData = {
            mallID: Tools.GetParam("mallID")
        }
        $("#spMess").html("");
        uploadFile({
            fileID: "fileUpload", btnText: "上传文件",
            formData: postData,
            uploadUrl: "/Account/ImportExcel",
            onComplete: function (file, data) {
                if (data != null) {
                    var res = JSON.parse(data);
                    if (!res.success) {
                        $("#spMess").html(res.err);
                        alert(res.err)
                    } else {
                        $("#spMess").html(res.err);
                        alert("成功")
                    }
                }
            }
        });
    };
    var uploadFile = function (options) {
        if (App.getBrowserVersion() < 10) {
            alert("你的浏览器版本太低");
        }
        else {
            if (options.uploadUrl == "") {
                alert("上传处理地址不能为空")
            }
            var _uploadify = $('#' + options.fileID).uploadifive({
                'fileTypeExts': ' *.xls; *.xlsx' || options.fileTypeExts,
                'auto': true,
                'multi': false || options.multi,
                'buttonText': '上传' || options.btnText,
                'buttonClass': 'button-size' || options.btnClass,//自定义样式
                'width': 56 || options.btnW,
                'height': 25 || options.btnH,
                'queueID': '' || options.queueID,
                'removeCompleted': true,
                'formData': null || options.formData,// { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': '' || options.uploadUrl,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[3].info);
                    }
                },
                'onUploadComplete': options.onComplete
            });
        }
    }

    return {
        init: function () {
            initUploadBtn();
        }
    }
}();