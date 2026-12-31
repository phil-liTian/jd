var ImportPhoto = function() {

    ///弹出提示
    var showTips = function (content, height, time) {
        //窗口的宽度
        var windowWidth = $(window).width();
        var tipsDiv = '<div id="tips"><div class="tipsImg"></div><div class="tipsClass">' + content + '</div></div>';

        $('body').append(tipsDiv);
        $('div.tipsClass').css({
            'top': height + 'px',
            'left': (windowWidth / 2) - 350 / 2 + 'px',
            'position': 'absolute',
            'padding': '3px 5px',
            'padding-top': '10px',
            'margin-left': '60px',
            'font-size': 16 + 'px',
            'margin': '0 auto',
            'text-align': 'center',
            'width': '350px',
            'height': 'auto',
            'color': 'black',
            'opacity': '0.8'
        }).show();

        $('div.tipsImg').css({
            'top': height + 'px',
            'left': (windowWidth / 2) - 350 / 2 + 'px',
            'position': 'absolute',
            'padding': '3px 5px',

            'background-image': 'url(../../assets/img/pms_layout_ok.gif)',
            'background-position': 'center center',
            'background-repeat': 'no-repeat',
            'font-size': 16 + 'px',
            'margin': '0 auto',
            'text-align': 'center',

            'width': '60px',
            'height': '30px',
            'color': 'black',
            'opacity': '0.8'
        }).show();
        setTimeout(function () {
            // $('div.tipsClass, div.tipsImg').fadeOut(); 隐藏div，多次append的时候会让上一次显示的文字和本次重合显示
            document.body.removeChild(document.getElementById("tips"));//直接删除前面append 的div
        }
            , (time * 1000)
        )
    }

    var showUploadError = function (message, partialSuccess) {
        showTips(partialSuccess ? "部分更新成功,请看下面的提示" : "更新失败,请看下面的提示", 120, 2);
        $('#divError').text(String(message || "上传失败，请稍后重试")
            .replace(/<br\s*\/?>|<\/br>/gi, '\n'))
            .css('white-space', 'pre-wrap').show();
    };

    ///初始加载
    var initLoad = function() {
        $("#Uploadify").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "",
            'width': 120,
            'height': 45,
            'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': controller,
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#Uploadify').data('uploadifive').settings.formData = {
                    'mallID': $("#hidImportMallID").val(),
                    'userID': $("#hidImportUserID").val()
                };
            },
            'onProgress': function () {
                //App.blockUI(pageContent, false);
            },
            'onError': function (errorType) {
                showUploadError(errorType === "FORBIDDEN_FILE_TYPE"
                    ? "上传的文件格式有误，请上传ZIP文件"
                    : "上传请求失败，请检查网络或稍后重试" + (errorType ? "（" + errorType + "）" : ""));
            },

            'onUploadComplete': function (file, data) {
                try {
                    data = typeof data === 'string' ? JSON.parse(data) : data;
                } catch (e) {
                    showUploadError("上传响应格式异常，请重新登录或稍后重试");
                    return;
                }

                if (!data || typeof data !== 'object') {
                    showUploadError("未收到有效的上传结果，请稍后重试");
                    return;
                }

                // Java 接口使用 m/e/d；同时兼容旧接口的 IsSuccess/err。
                var succeeded = data.m === 1 || data.IsSuccess === true;
                var result = data.m === 1 ? data.d : data;
                if (!succeeded) {
                    showUploadError(data.e || data.err || (data.d && data.d.err));
                } else if (!result || typeof result !== 'object') {
                    showUploadError("未收到有效的上传结果，请稍后重试");
                } else if (result.err) {
                    showUploadError(result.err, true);
                } else {
                    showTips("全部更新成功", 120, 2);
                    $('#divError').text("").hide();
                }
            }
        });
        $('#Uploadify-button').removeClass('uploadify-button');
    }

    return {
        init: function() {
            initLoad();
        }
    }

}();
