var formutil = function() {
    /**
     * 提交静音
     * @param {} url 提交的URL
     * @param {} formid formID
     * @param {} redirect 保存成功后跳转链接 为空则不跳转
     * @param {} method 提交方法 默认POST
     * @returns {} 
     */
    var submitForm = function(url, formid, redirect, method) {
        if (!method)
            method = 'POST';
        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        $.ajax({
            type: method,
            data: $("#" + formid).serialize(),
            url: url,
            success: function(res) {
                App.unblockUI(pageContent);
                if (res != null && res.Code == 1) {
                    $('#modal_tip_body').html("保存成功！");
                    $('#modal_tip').modal('show');
                    setTimeout(function() {
                        $('#modal_tip').modal('hide');
                        if (redirect)
                            window.location.href = redirect;
                    }, 2000);
                } else {
                    $('#modal_tip_body').html(res.Message);
                    $('#modal_tip').modal('show');
                }
            },
            error: function(res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('保存失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function() {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });
    }
    var imgUpload = function (controlId,text,queueName,imgid,hiddenUrl,width,height) {
        App.uploadifive(controlId, text, 56, 25, queueName, App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + "/" + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != width && ph != height) {
                            ShowError('图片尺寸不符!');
                            return;
                        }
                        $("#"+imgid).attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#"+hiddenUrl).val(App.img_folder + "/" + resJSON.filePath);
                        $('#papayIcon').attr("photowidth", pw).attr("photoheight", ph);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }
    /**
     * 
     * @param {} url 
     * @param {} formid 
     * @param {} redirect 
     * @returns {} 
     */
    var init = function (url, formid, redirect) {
        $('#btnSave').click(function () {
            submitForm(url, formid, redirect);
        });
    }
    return {
        init: function (url, formid, redirect) {
            init(url, formid, redirect);
        },
        /**
         * 
         * @param {} controlId 控件ID
         * @param {} text 上传按钮文本
         * @param {} queueName 队列名称
         * @param {} imgid 图片标签ID
         * @param {} hiddenUrl 隐藏域ID（图片链接）
         * @param {} width 图片限制 宽
         * @param {} height 图片限制 高
         * @returns {} 
         */
        uploadImg: function (controlId, text, queueName, imgid, hiddenUrl, width, height) {
            imgUpload(controlId, text, queueName, imgid, hiddenUrl, width, height);
        }
    };
}();