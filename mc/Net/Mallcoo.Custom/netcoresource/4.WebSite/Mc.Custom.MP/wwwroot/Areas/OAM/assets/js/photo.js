var upload = function () {
    var zloading;
    var _file;
    var _domainThis;
    var _isLoading = false;
    var fileUpload = function ($obj, uploadSuccessCallback, uploadFailCallback) {
        _file = $obj;
        var _type = util.getQueryString('_type');
        var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';
        if (_platform == 1 || _type==1) {
            function callbackok(dataURL) {
                if (!dataURL) { zloading.close(); return }
                File.UploadBase64(null, File.Img_folder, dataURL, {
                    successCallback: function (res) {
                        if (typeof uploadSuccessCallback == 'function') {
                            var params = {
                                result: res,
                                $tag: _file,
                                el: _domainThis
                            }
                            uploadSuccessCallback(params)
                        }
                        _isLoading = false;
                    },
                    errorCallback: function (res) {
                        console.log("errorCallback = " + res.err);
                        ui_ctrl.showError(res.err);
                        _isLoading = false;
                    }
                })
                zloading.close();
            }
            function callbackerr(error) {
                _isLoading = false;
                zloading.close();
            }
            $($obj).bind('click', function (e) {
                if (_isLoading) {
                    return;
                }
                _isLoading = true;
                _domainThis = this;
                $('body').append(_html);
                $(".appCre .Cre").click(function () {
                    $('.appCre').remove();
                    appbridge.openCamera(callbackok, callbackerr, "0");
                    zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
                })
                $(".appCre .Album").click(function () {
                    $('.appCre').remove();
                    appbridge.openAlbum(callbackok, callbackerr, "0");
                    zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
                })
                $(".appCre .appCre-exit").click(function () {
                    $('.appCre').remove();
                })
                return false;
            });
        } else {
            $($obj).makeThumb({
                width: 1920,
                height: 1080,
                success: function (dataURL, tSize, file, sSize, fEvt) {
                    // var b64 = dataURL.substring(dataURL.indexOf(",") + 1);
                    File.UploadBase64(null, File.Img_folder, dataURL, {
                        successCallback: function (res) {
                            console.log("res = " + JSON.stringify(res));
                            if (typeof uploadSuccessCallback == 'function') {
                                var params = {
                                    result: res,
                                    $tag: $obj,
                                    el: $obj
                                }
                                uploadSuccessCallback(params)
                            }
                        },
                        errorCallback: function (res) {
                            console.log("errorCallback = " + res.err);
                            ui_ctrl.showError(res.err);
                        }
                    })
                }
            })
        }
    }
    return {
        fileUpload: fileUpload
    };
}()
