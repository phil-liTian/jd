;
var arrFile = {};

//兼容IOS12.1以上的fixed CSS属性
compatible_fiexd();

$(document).tapDelegate('#btnSend',function () {
    if ($("#btnSend").hasClass("disabled")) {
        return;
    }
    try {
        if (util.isNullOrEmpty(global.getToken())) {
            ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
                app.gotoPage($LoginUrl);
            })
        }
        else {
            comment.add();
        }
    } catch (ex) { alert(ex) }
})

var comment = {
    add: function () {
        var imgFile = "";
		for(var key in arrFile){imgFile += arrFile[key]?arrFile[key]+',':'';}

        //发布评论
        var postData = {
            MallID: $mid,
            RID: util.getQueryString('rid'),//关联id（shopid）
            Content: $('#context').val(),//评论内容
            Photo: imgFile//图片
        };
        //console.log(imgFile);
        if (util.isNullOrEmpty(postData.Content) || postData.Content.length < 5) {
            lib.showError('请填写至少5个字');
            return;
        }
        invokeAPI($SiteDomain_API + "comment/PostComment", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    app.backPage();
                    //app.gotoPage($SiteDomain + $mid + '/Comment/List?rid=' + util.getQueryString('rid'));
                }
            }
        });
    }
   
}
function getUrlParam(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]); return null;
}
var _type = getUrlParam('_type');
var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';
if (_type == 1 || _type == 2) {
    $('html').on('click', '.appCre .Cre', function () {
        $('.appCre').remove();
        MallcooJavaScriptInterface.opendCamera('opendCamera', '0');
        zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
    });
    $('html').on('click', '.appCre .Album', function () {
        $('.appCre').remove();
        MallcooJavaScriptInterface.openAlbum('openAlbum', '0');
        zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
    });
    $('html').on('click', '.appCre .appCre-exit', function () {
        $('.appCre').remove();
    });
    $('input[name="filePhotoBox"]').bind('click', function (e) {
        var _this = this;
        $('body').append(_html);
        window.openAlbum = function (dataURL) {
            if (!dataURL) { zloading.close(); return }
            e = e || window.event;
            var files = _this.files;
            var img = $(_this).next();
            var that = $(_this);
            var index = that.data('id');
            function loadImage(url, callback) {
                var img = new Image(); //创建一个Image对象，实现图片的预下载
                img.onload = function () {
                    img.onload = null;
                    callback(img);
                }
                img.src = url;
            }
            loadImage(dataURL, function () {
                img.html('<img src="' + dataURL + '" alt="" /><i class="result_del"><i class="result_x"></i></i>');
            });
            File.UploadBase64(null, File.Img_folder,dataURL, {
                successCallback: function (res) {
					arrFile[that.parents('.photoBox').index()] = File.Img_folder + "/" + res.filePath;
                },
                errorCallback: function (res) {
                    console.log(res);
                }
            })
            $('body').unbind('click').bind('click','.result_del', function () {//删除
				arrFile[$(this).parents('.photoBox').index()] = undefined;
                that.val('');
                $(this).prev().remove();
                $(this).remove();
            });
            zloading.close();
        }
        window.opendCamera = function (dataURL) {
            //console.log(dataURL);
            if (!dataURL) { zloading.close(); return }
            e = e || window.event;
            var files = _this.files;
            var img = $(_this).next();
            var that = $(_this);
            var index = that.data('id');
            function loadImage(url, callback) {
                var img = new Image(); //创建一个Image对象，实现图片的预下载
                img.onload = function () {
                    img.onload = null;
                    callback(img);
                }
                img.src = url;
            }
            loadImage(dataURL, function () {
                img.html('<img src="' + dataURL + '" alt="" /><i class="result_del"><i class="result_x"></i></i>');
            });
            File.UploadBase64(null, File.Img_folder, dataURL, {
                successCallback: function (res) {
					arrFile[that.parents('.photoBox').index()] = File.Img_folder + "/" + res.filePath;
                },
                errorCallback: function (res) {
                    console.log(res);
                }
            })
            $('body').unbind('click').bind('click', '.result_del', function () {//删除
                arrFile[$(this).parents('.photoBox').index()] = undefined;
                that.val('');
                $(this).prev().remove();
                $(this).remove();
            });
            zloading.close();
        }
        //MallcooJavaScriptInterface.openAlbum('openAlbum');
        return false;
    });
} else {
    $('input[name="filePhotoBox"]').bind('change', function (e) {
        e = e || window.event;
        var files = this.files;
        var img = $(this).next();
        var that = $(this);
        var index = that.data('id');
        //console.log(files);
        for (var i = 0, f; f = files[i]; i++) {
            var reader = new FileReader();
            reader.onload = (function (file) {
                return function (e) {
                    img.html('<img src="' + this.result + '" alt="" /><i class="result_del"><i class="result_x"></i></i>');
                    File.UploadBase64(null, File.Img_folder, this.result, {
                        successCallback: function (res) {
                            arrFile[that.parents('.photoBox').index()] = File.Img_folder + "/" + res.filePath;
                        },
                        errorCallback: function (res) {
                            console.log(res);
                        }
                    })
                    $('.result_del').unbind('click').bind('click', function () {//删除
						arrFile[$(this).parents('.photoBox').index()] = undefined;
                        that.val('');
                        $(this).prev().remove();
                        $(this).remove();
                    });
                };
            })(f);
            //读取文件内容
            reader.readAsDataURL(f);
        }
    });
}

//$(document).tapDelegate('click',function(e){
$('#context').bind('input', function (e) {
    if ($('#context').val().length > 0) {
        $('#btnSend').removeClass('disabled');
    } else {
        $('#btnSend').addClass('disabled');
    }
});