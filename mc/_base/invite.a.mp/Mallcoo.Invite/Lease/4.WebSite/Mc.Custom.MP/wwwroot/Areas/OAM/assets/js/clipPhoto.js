function clip(options) {
    this.size = 150; // 裁切宽高
    this.sizeX = options.sizeX ? options.sizeX:375;
    this.sizeY = options.sizeY ? options.sizeY : 170;
    this.uploadSuccessCallback = options.uploadSuccessCallback;//此对象为上传成功之后调用的方法
    this.uploadDocument = options.uploadDocument;//上传按钮绑定的jquery Document
    this.init();
    this.posX = 0;
    this.posY = 0;
    this.lastPosX = 0;
    this.lastPosY = 0;
    this.scale = 1;
    this.last_scale = 1;
    this.min = 1;
    this.r_w = 1 / 2; //视口中心点到左端与总宽度比率
    this.r_h = 1 / 2;
}
var zloading
var _type = util.getQueryString('_type');
var _html = '<div class="appCre"><div class="mask" style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';
clip.prototype = {
    init: function () {
        var _this = this;
        var $file = _this.uploadDocument;
        if (_platform == 1 || _type == 1) {
            function callbackok(dataURL) {
                if (!dataURL) { zloading.close(); return }
                 zloading.close();
                _this.crop(dataURL)
                
            }
            function callbackerr(error) {
                zloading.close();
            }
            $file.bind('click', function (e) {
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
        }else{
            $file.makeThumb({
                width: 1000,
                height: 1000,
                //mark: {padding: 5, src: 'mark.png', width: 30, height: 30},
                success: function (dataURL, tSize, file, sSize, fEvt) {
                    _this.crop(dataURL, file)
                }
            });
        }
        //保存
        $('#clip').bind('click', function () {
            _this.draw();
            _this.reset();
        })
        //取消
        $('#cancel').click(function () {
            _this.reset();
        })
    },
    crop: function (dataURL, file) {
        var _this = this 
        var thumb = new Image();
        thumb.src = dataURL;
        // 可以得到图片名, 高度等信息, 用来做一些判断, 比如图片大小是否符合要求等..
        var zloading = _this.dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
        $('#uploadFrame').show();
        $("body").css("overflow", "hidden")
        var img = new Image(), scale;
        img.src = dataURL;
        img.alt = file ? file.name||"":"";
        img.id = 'clip_img';

        img.addEventListener('load', setupCanvases, false);
        function setupCanvases() {
            zloading.close();
            var size = _this.size,
                sizeX = _this.sizeX,
                sizeY = _this.sizeY,
                w1 = _this.w1 = parseInt(img.width),
                h1 = _this.h1 = parseInt(img.height),
                w = _this.w = parseInt($('#frame').width()),
                h = _this.h = parseInt($('#frame').height());
            _this.gap_w = (w - sizeX) / 2;
            _this.gap_h = (h - sizeY) / 2;
            document.getElementById('preview').appendChild(img);
            var _min_scale_w = sizeX / w1,
                _min_scale_h = sizeY / h1;
            if (w1 / h1 < 1) {
                // 宽度小于高度, 以高度为放缩基点
                // 满足最小宽度的情况下，尽可能放缩高度
                scale = h / h1;
                // 如果以高度放缩 造成宽度小于裁切框,重新调整比例 满足不小于裁切框
                // 高度不足size时,以宽
                if (h1 < sizeY) {
                    scale = _min_scale_w;
                }
                if (scale * w1 < sizeX) {
                    scale = _min_scale_w;
                }
                _this.scale = scale;
                // 满足最小不能小于 size,所以只能缩小最小的边，与scale的模式 相反
                _this.min = _min_scale_w;
                _this.posX = _this.lastPosX = (w - w1 * scale) / 2;
            } else {
                // 高度小于宽度
                scale = w / w1;
                if (w1 < sizeX) {
                    scale = _min_scale_h;
                }
                if (scale * h1 < sizeY) {
                    scale = _min_scale_h;
                }
                _this.scale = scale;
                _this.min = _min_scale_h;
                _this.posY = _this.lastPosY = (h - h1 * scale) / 2;
            }
            _this.show('transformend');
            _this.multitouch();
            _this.uploadDocument.val('');
        }
    },
    loadImage: function (url, callback) {
        var img = new Image(); //创建一个Image对象，实现图片的预下载
        img.onload = function () {
            img.onload = null;
            callback(img);
        }
        //appNative.pageRefresh(userInfoUrl);
        img.src = url;
    },
    draw: function () {
        var _this=this
        var img = document.querySelector('#clip_img'),
            size = this.size,
            sizeX = this.sizeX*2,
            sizeY = this.sizeY*2,
            scale = this.scale;
        if (!img) { return false }
        var w = this.w, h = this.h, w1 = this.w1, h1 = this.h1,
            pos = this.getViewPortPos(),
            x1 = pos.x,
            y1 = pos.y,
            ZsizeX = sizeX / scale;
        ZsizeY = sizeY / scale;
        var canvas;
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.width = sizeX;
            canvas.height = sizeY;
        }
        ctx = canvas.getContext('2d');
        ctx.clearRect(0, 0, sizeX, sizeY);
        ctx.drawImage(img, x1, y1, ZsizeX/2, ZsizeY/2, 0, 0, sizeX, sizeY);
        var imgData = canvas.toDataURL();

        //document.querySelector('#result').src = imgData
        var b64 = imgData.substring(imgData.indexOf(",") + 1);

        File.UploadBase64('11.jpg', File.Img_folder, b64, {
            successCallback: function (res) {
                if (typeof _this.uploadSuccessCallback == 'function') {
                    var params = {
                        result: res,
                        $tag: _this.uploadDocument,
                        el: _this.uploadDocument
                    }
                    _this.uploadSuccessCallback(params)
                }
            },
            errorCallback: function (res) {
                console.log("errorCallback = " + res.err);
                ui_ctrl.showError(res.err);
            }
        })
    },
    multitouch: function () {
        var _this = this;

        var hammertime = Hammer(document.getElementById('frame'), {
            transform_always_block: true,
            drag_block_horizontal: true,
            drag_block_vertical: true,
            drag_min_distance: 0
        });
        hammertime.on('touch drag dragend transform transformend', function (ev) {
            manageMultitouch(ev);
        });

        function manageMultitouch(ev) {
            switch (ev.type) {
                case 'drag':
                    _this.posX = ev.gesture.deltaX + _this.lastPosX;
                    _this.posY = ev.gesture.deltaY + _this.lastPosY;
                    break;

                case 'transform':
                    _this.scale = Math.max(_this.min, Math.min(_this.last_scale * ev.gesture.scale, 100));
                    //以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
                    var getPos = _this.getPosTransform();
                    _this.posX = getPos.x;
                    _this.posY = getPos.y;
                    break;
            }
            _this.show(ev.type);
        }
    },
    show: function (type) {
        var matrix = 'matrix(' + this.scale + ',0,0,' + this.scale + ',' + this.posX + ',' + this.posY + ')';
        document.querySelector('#preview').style.webkitTransform = matrix;
        if (type == "dragend" || type == "transformend") {
            this.lastPosX = this.posX;
            this.lastPosY = this.posY;
            this.last_scale = this.scale;

            // r_w,r_h 以视口中心点为基点,计算左侧占比
            var r = this.getPosRatio(this.scale);
            this.r_w = r.r_w;
            this.r_h = r.r_h;
            this.autoFill();
        }
    },
    autoFill: function () {
        var gap_w = this.gap_w,
            gap_h = this.gap_h,
            flag = false,
            x_w = gap_w - (this.w1 * this.last_scale - this.sizeX),
            x_h = gap_h - (this.h1 * this.last_scale - this.sizeY);
        if (this.posX > gap_w) {
            this.posX = gap_w;
            flag = true;
        }
        if (this.posX < x_w) {
            this.posX = x_w;
            flag = true;
        }

        if (this.posY > gap_h) {
            this.posY = gap_h;
            flag = true;
        }
        if (this.posY < x_h) {
            this.posY = x_h;
            flag = true;
        }

        if (flag) {
            this.show('transformend')
        }
    },
    // 裁切框左上角x,y
    getViewPortPos: function () {
        // 视口中心点的左侧占比*总长度 等于 视口中心x,y
        return {
            x: this.w1 * this.r_w - this.sizeX / 2 / this.scale,
            y: this.h1 * this.r_h - this.sizeY / 2 / this.scale
        }
    },
    // img位移x,y
    getPosTransform: function () {
        var w1 = this.w1,
            h1 = this.h1,
            w = this.w,
            h = this.h,
            scale = this.scale;
        return {
            x: (w / 2 - w1 * this.r_w * scale),
            y: (h / 2 - h1 * this.r_h * scale)
        }
    },
    // 获取位移比率,以容器中心点为基点,放大后左半边的占比(中心点+左位移 除以 总大小)
    getPosRatio: function () {
        var w1 = this.w1,
            h1 = this.h1,
            w = this.w,
            h = this.h,
            scale = this.scale;
        return {
            r_w: (w / 2 - this.posX) / (w1 * scale),
            r_h: (h / 2 - this.posY) / (h1 * scale)
        }
    },
    // 重置
    reset: function () {
        this.posX = 0;
        this.posY = 0;
        this.lastPosX = 0;
        this.lastPosY = 0;
        $('#uploadFrame').hide();
        $("body").css("overflow-y", "auto")
        $('#preview').empty();
        $('#preview').css({ '-webkit-transform': 'none' });
    },
    // 消息提示
    dialog: function (str, json) {
        return new $.Zebra_Dialog(str, json);
    }
}