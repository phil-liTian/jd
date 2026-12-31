//点击添加上传
$('.feedback .uploadcir').click(function () {
    if ($('.feedback .uploadcir').hasClass('checked')) {
        $('.feedback .uploadcir').removeClass('checked');
        $('.uploadpop').hide();
        get_hei();
    }
    else {
        $('.feedback .uploadcir').addClass('checked');
        $('.uploadpop').show();
        get_hei();
    }
})
$('#discuss').focus(function () {
    var _this = $(this);
    $('#thelist').bind('touchstart', function () {
        _this.blur();
    });
});

// textarea 伸缩
function fnTxtHeight(ele, len) {
    var val = ele.val();
    $('#textHeight').val(val);
    var h = $('#textHeight')[0].scrollHeight;
    var n = Math.ceil((h - 17) / 20);
    var max = ele.attr('maxrows');
    if (max != null) {
        n = n < max ? n : max;
    }
    if (n > len) {
        ele.attr('rows', n)
    } else {
        ele.attr('rows', len)
    }
}
$('body').scrollTop(0);
$('#discuss').on('keyup', function () {
    get_hei();
})
var _hei;
function get_hei() {
    _hei = $('.feedback').height();
    $('.sug-scro').css("padding-bottom", _hei);
    // console.log(_hei);
    fnTxtHeight($('#discuss'), 1);
}

var feedbackUrl = '/' + $mid + '/Feedback/List';//账户设置
var arrFile = {};
// 初次加载
var over = false; //所有数据
var loading = false; //加载状态
getData();
//window.document.body.scrollTop = document.body.scrollHeight;
//继续加载
//function loadonnew() {
//    var h = document.documentElement.clientHeight;
//    var h1 = document.documentElement.scrollHeight;
//    var h2 = document.body.scrollTop;

//    // 离底部100px && 非加载中状态
//    if (h2 >= h1 - h - 400 && !loading) {
//        getData();
//    }
//}
//window.addEventListener('scroll', loadonnew, false);

//填充数据
function getData() {
    if (over) {
        return false;
    }
    over = true;
    // 加载中
    loading = true;
    var postData = {
        MallID: $mid
    };
    invokeAPI($SiteDomain_API + "Feedback/GetList", postData, {
        successCallback: function (res) {
            var result = res.d.List;
            if (result != null && result.length > 0) {
                var template = $("#FeedbackTemplate").html();
                var html = new EJS({ text: template }).render({ data: result });
                $('#thelist').html(html);
                function showPic(elm, type) {
                    type = type == undefined ? true : type;
                    $(elm).on('click', '[data-img]', function () {
                        $('body').css('overflow', 'hidden');
                        var img = type ? $(this).closest(elm).find('[data-img]') : $(this);
                        var idx = img.index(this);
                        var html = '<div class="swiper-container mcPicShow" style="position:fixed;left:0;top:0;z-index:999;height:100%;width:100%;background:#000;"><div class="swiper-wrapper">';

                        img.each(function () {
                            html += '<div class="swiper-slide"><div class="swiper-zoom-container"><img data-src="' + this.getAttribute('data-img') + '" class="swiper-lazy"><div class="swiper-lazy-preloader"></div></div></div>';
                        })
                        if (type && img.length > 1) { html += '</div><div class="swiper-pagination swiper-pagination-white" style="text-align:center !important;"></div></div>'; }
                        $('body').append(html);
                        // 初始化
                        var swiper = new Swiper('.mcPicShow', {
                            zoom: true,
                            lazyLoading: true,
                            pagination: '.swiper-pagination',
                            initialSlide: idx   // 初始化高亮索引
                        });
                    });
                    $(document).on('click', '.mcPicShow', function () {
                        $('body').css('overflow', 'auto');
                        $('.mcPicShow').remove();
                    });
                }
                showPic('.msg-info', false);
            }

            // 加载结束
            over = false;
            loading = false;
            $('#discuss').val("");
            arrFile = {};
            $('.photoBox .img').html("");
            window.scrollTo(0, document.body.scrollHeight)
        },
        showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
        hideLoadingFun: function () { $('#loadmsg').html(''); },
        errorCallback: function () { over = false; }
    })
};

$('#btnSend').bind("click", function () {
    if (util.isNullOrEmpty(global.getToken())) {
        ui_ctrl.mcConfirm("<div class='taC'>请先登录</div>", "", function () {
            app.gotoPage($LoginUrl);
        })
    }
    else {
        feedback.add();

    }
});
var addstatu = false;
var feedback = {
    add: function () {
        var imgFile = "";
        for(var key in arrFile){imgFile += arrFile[key]?arrFile[key]+',':'';}

        //发布意见反馈
        var postData = {
            MallID: $mid,
            Content: $.trim($('#discuss').val()),//内容
            Photo: imgFile//图片
        };
        if (util.isNullOrEmpty(postData.Content) || postData.Content.length < 5) {
            lib.showError('请填写至少5个字');
            return;
        }
        if (addstatu) {
            return;
        }
        addstatu = true;
        invokeAPI($SiteDomain_API + "Feedback/PostFeedback", postData, {
            successCallback: function (res) {
                if (res != null && res.m == 1) {
                    //app.gotoPage(feedbackUrl);
                    getData();
                    addstatu = false;
                }
            },
            errorCallback: function () { addstatu = false; }
        });
    }
}

//文件上传
function getUrlParam(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]); return null;
}
var _type = getUrlParam('_type');
var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';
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
$('body,html').on('touchmove', '.mask', function (e) {
    e.preventDefault();
    return false;
})
if (_type == 1 || _type == 2) {
    $('input[name="filePhotoBox"]').bind('click', function (e) {
        var _this = this;
        //window.openAlbum = function (dataURL) {
        //    if (!dataURL) { return }
        //    e = e || window.event;
        //    var files = _this.files;
        //    var img = $(_this).next();
        //    var that = $(_this);
        //    var index = that.data('id');
        //    function loadImage(url, callback) {
        //        var img = new Image(); //创建一个Image对象，实现图片的预下载
        //        img.onload = function () {
        //            img.onload = null;
        //            callback(img);
        //        }
        //        img.src = url;
        //    }
        //    loadImage(dataURL, function () {
        //        img.html('<img src="' + dataURL + '" alt="" /><i class="result_del"><i class="result_x"></i></i>');
        //    });
        //    File.UploadBase64(null, File.Img_folder, dataURL, {
        //        successCallback: function (res) {
        //            arrFile.push({ id: index, name: File.Img_folder + "/" + res.filePath })
        //        },
        //        errorCallback: function (res) {
        //            console.log(res);
        //        }
        //    })
        //    $('.result_del').unbind('click').bind('click', function () {//删除
        //        if (arrFile != null && arrFile.length > 0) {
        //            for (var i = 0; i < arrFile.length; i++) {
        //                if (arrFile[i].id == index) {
        //                    arrFile.splice(i);
        //                }
        //            }
        //        }
        //        that.val('');
        //        $(this).prev().remove();
        //        $(this).remove();
        //    });
        //}
        //MallcooJavaScriptInterface.openAlbum('openAlbum');
        $('body').append(_html);
        $(window).scrollTop = 0;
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
        window.opendCamera = function (dataURL) {
            console.log(dataURL);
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
            $('body').bind('click', '.result_del', function () {//删除
                arrFile[$(this).parents('.photoBox').index()] = undefined;
                that.val('');
                $(this).prev().remove();
                $(this).remove();
            });
            zloading.close();
        }
        return false;
    });
} else {
    $('input[name="filePhotoBox"]').bind('change', function (e) {
        e = e || window.event;
        var files = this.files;
        var img = $(this).next();
        var that = $(this);
        var index = that.data('id');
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
                    $('body').unbind('click').bind('click', '.result_del', function () {//删除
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
