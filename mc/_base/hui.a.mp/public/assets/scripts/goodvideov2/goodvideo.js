
var GoodVideo = function () {
    var _template;
    var _templateUrl = "/a/hui/assets/scripts/goodvideov2/goodvideo_template.html";
    var fileSizeLimit = '20MB';//允许的最大上载大小（KB）。此选项也接受一个单位。如果使用单位，则值必须以数字开头，并以KB，MB或GB结尾。将此选项设置为0表示无限制。
    var getImgDomain = function () {
        var url = "/UpLoadFiles/UpLoadFile/";
        return App.ImgBaseURL;
    }
    var getVideoPath = function () {
        return App.VideoFilePath;
    }
    var getVideoPrefix = function () {
        return getVideoPath() + getImgFolder() + "/";
    }
    var getImgUploadDomain = function () {
        //var url = App.UploadBaseURL + "UpLoadFiles/UpLoadFile/";
        var url = App.UploadBaseURL;
        return url;
    }
    var getFullDefaultSrc = function () {
        return "";
    }
    var getImgFolder = function () {
        return "medias";
    }
    var getImgPrefix = function () {
        return getImgDomain() + getImgFolder() + "/";
    }

    var getVideo = function (container) {
        return container.find("video");
    }
    var getHiImg = function (container) {
        return container.find("input[name=hi_photo]");
    }
    var getTipsElement = function (container) {
        return container.find(".side-right-tips");
    }

    //获取图片完整路径，不指定宽高
    var getPhotoSrcByVal = function (val) {
        return val ? (getImgPrefix() + GoodVideo.getNewImage(val).replace("_50x50_1", "")) : getFullDefaultSrc();
    }

    var loadTemplate = function () {
        var template;
        $.ajax({
            type: "GET",
            async: false,
            url: _templateUrl,
            success: function (res) {
                template = res;
            },
            error: function (res) {
                console.warn('GoodVideo.init 操作失败，请稍后重试！');
            }
        });

        return template;
    }

    /**** 
    * 创建图片组件
    * pattern(详见类头部)示例：{whType:1, width:100, height:100, mb:1, sugWidth:null, sugHeight:null}
    * old //var init = function (container, imgName, whType, width, height, mb, sugW, sugH, customTips, customErrorTips, callback, onRemove) {
    ****/
    var init = function (container, imgName, pattern, callback, onRemove, customTips, customErrorTips) {
        if (!container || container.length == 0) {
            console.error("have no container for:" + imgName);
            return;
        }

        if (!_template) {//已加载过模板，则不需再次加载
            _template = loadTemplate()
        }
        container.html(_template);


        /* load没法设置为同步，这样在异步加载完成前，会导致调用类的其他方法失败
        container.load(_templateUrl, function (response, status, xhr) {
        });*/

        //build
        var fileID = "up_" + imgName;
        var queueID = "queue_" + imgName;
        var $img = getVideo(container);
        var $hiImg = getHiImg(container);
        var $btn_Remove = container.find(".remove-photo");

        //$img.load(function (e) {
        //    $img.attr("data-relwidth", e.target.width);
        //    $img.attr("data-relheight", e.target.height);
        //});

        container.find("input[name=up_photo]").attr("id", fileID);
        container.find("div[name=queueForUploadify]").attr("id", queueID);

        //set pattern
        setPattern(container, pattern);

        //set tips
        var tips = customTips;
        if (!tips) {
            tips = organizeTips(pattern);
        }
        var errTips = customErrorTips;
        if (!errTips) {
            errTips = organizeTips(pattern, true);
        }
        setTips(container, tips);
        setErrorTips(container, errTips);
        initUploadifive(fileID, queueID, $img, $hiImg, $btn_Remove, callback, onRemove);
    }

    //set pattern
    var setPattern = function (container, pattern, autoTips) {
        var $img = getVideo(container);
        //$img.attr("data-whtype", pattern.whType);
        //$img.attr("data-width", pattern.width);
        //$img.attr("data-height", pattern.height);

        //if (autoTips) {
        //    var tips = organizeTips(pattern);
        //    setTips(container, tips);

        //    var errTips = organizeTips(pattern, true);
        //    setErrorTips(container, errTips);
        //}
    }

    //自定义设置提示
    var setTips = function (container, tips) {
        container.find(".side-right-tips").html(tips);
    }

    //自定义扩展设置出错后的提示
    var setErrorTips = function (container, errorTips) {
        getVideo(container).attr("data-errtips", errorTips);
    }


    //用于保存
    var getPhotoValue = function (container) {
        return getHiImg(container).val();
    }
    var getPhotoWidth = function (container) {
        return getVideo(container).attr("data-relwidth");
    }
    var getPhotoHeight = function (container) {
        return getVideo(container).attr("data-relheight");
    }

    var getPhotoValueExt = function (container) {
        var photoVal = {
            Photo: getPhotoValue(container),
            PhotoWidth: getPhotoWidth(container),
            PhotoHeight: getPhotoHeight(container),
        };
        return photoVal;
    }

    /****
    * 将视频值设置到控件并展示
    ****/
    var setVideoValue = function (container,val) {

        var $img = getVideo(container);
        if (val) {
            $img.attr("src", val);
            $img.parent(".photo-display").show();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();
        }
        else {
            $img.attr("src", "");
            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();
        }

      
    }


    //用于最终展示
    var getPhotoSrc = function (container) {
        return getVideo(container).attr("src");
    }



    var initUploadifive = function (fileID, queueID, $img, $hiImg, $btn_Remove, callback, onRemove) {
        var imgDomain = getImgDomain();
        var imgUploadDomain = getImgUploadDomain();
        //var fullDefaultSrc = getFullDefaultSrc();
        var imgPrefix = getImgPrefix();
        var imgFolder = getImgFolder();

        //$img.attr("defaultsrc", fullDefaultSrc).attr("src", fullDefaultSrc);
        GoodVideoUtil.uploadifive(imgDomain, imgUploadDomain, fileID, "上传", 56, 25, queueID, imgFolder, GoodVideoUtil.UpLoadType.File, function () {

            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    initUploadifive(fileID, queueID, $img, $hiImg, $btn_Remove, callback, onRemove);
                    //if (resJSON.fileType != "mp4" && resJSON.fileType != "MP4") {
                    //    window.alert("上传格式不正确");
                    //    return false;
                    //} else if (resJSON.fileSize > 20 * 1024 * 1024) {
                    //    window.alert("视频大小超过" + GoodVideo.fileSizeLimit);
                    //    return false;
                    //}
                    //var upUrl = GoodVideoUtil.getImgUpUrl(imgPrefix, resJSON.fileGuid, resJSON.fileType);
                    //var imgSrc = GoodVideoUtil.getImgFullSrc(imgPrefix, imgFolder, resJSON.filePath);
                    var videoUrl = GoodVideoUtil.getVideoUrl(getVideoPrefix(), resJSON.fileGuid, resJSON.fileType);
                    $img.attr("src", videoUrl);
                    resJSON.filePath = videoUrl;
                    //$img.attr("src", resJSON.filePath);
                    //$hiImg.val(imgFolder + "/" + resJSON.filePath);

                    $img.parent(".photo-display").show();
                    $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();
                    if (callback) {
                        callback(resJSON);
                    }

                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $btn_Remove.click(function () {
            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();
            if (onRemove) {
                onRemove();
            }
        });
    }

    /***
    * pattern(详见类头部)示例：{ mb:1}
    ***/
    var organizeTips = function (pattern) {
        var mb = pattern.mb;
        var tips;
        var mbStr = mb >= 1 ? mb + "MB" : mb * 1000 + "KB";
        var tipsFormat = "请上传{0}以内的视频";
        if (pattern.actTips != undefined) {
            tipsFormat = tipsFormat + "文件，仅支持mp4格式。" + pattern.actTips;
            tips = tipsFormat.replace("{0}", mbStr) ;
        } else {
            var tail = "<br>仅支持mp4格式.";
            tips = tipsFormat.replace("{0}", mbStr) + tail;
        }        
        
        return tips;
    }


    return {
        init: init,
        getPhotoValue: getPhotoValue,
        setVideoValue: setVideoValue,
        getPhotoSrc: getPhotoSrc,
        setPattern: setPattern,
        organizeTips: organizeTips,
        setTips: setTips,
        //getPhotoSrcByVal: getPhotoSrcByVal,
        //getPhotoValueExt: getPhotoValueExt,
        fileSizeLimit: fileSizeLimit

    };


}();



var GoodVideoUtil = {
    /****
    * Uploadifive(html5版本)
    ****/
    uploadifive: function (imgDomain, imgUploadDomain, fileID, btnText, btnW, btnH, queueID, folder, fileType, onComplete) {
        if (GoodVideoUtil.getBrowserVersion() < 10) {
            if (GoodVideoUtil.hasFlashPlayer()) {
                GoodVideoUtil.uploadify(fileID, imgDomain + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 90, 20, folder, fileType, onComplete);
            } else {
                alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");
            }
        } else {
            
            var _uploadify = $('#' + fileID).uploadifive({
                'auto': true,
                'multi': false,
                'buttonText': btnText,
                "fileSizeLimit": GoodVideo.fileSizeLimit,
                'buttonClass': 'button-size',//自定义样式
                'width': btnW,
                'height': btnH,
                'queueID': queueID,
                'removeCompleted': true,
                'formData': { 'folder': folder, 'UpLoadFileType': fileType, "fileName": GoodVideoUtil.GetFileName()+".mp4", "fileKey": folder},
                'fileType': 'video/mp4',
                'uploadScript': imgUploadDomain,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[0] != null && arguments[0] == "FORBIDDEN_FILE_TYPE") {
                        App.showTips('上传视频类型不正确');
                        return;
                        //window.alert('上传视频类型不正确');
                    } else if (arguments[0] != null && arguments[0] == "FILE_SIZE_LIMIT_EXCEEDED") {
                        //window.alert('上传视频大小超限');
                        App.showTips('上传视频超过' + GoodVideo.fileSizeLimit);
                        return;
                    }
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[3].info);
                    }
                },
                'onUploadComplete': function (file, data) {
                    onComplete(null, null, file, data);
                }
            });
        }
    },

    GetFileName: function() {
        //var now = new Date();
        //var year = now.getFullYear(); //得到年份
        //var month = now.getMonth();//得到月份
        //var date = now.getDate();//得到日期
        //var day = now.getDay();//得到周几
        //var hour = now.getHours();//得到小时
        //var minu = now.getMinutes();//得到分钟
        //var sec = now.getSeconds();//得到秒
        //var MS = now.getMilliseconds();//获取毫秒
        //var week;
        //month = month + 1;
        //if (month < 10) month = "0" + month;
        //if (date < 10) date = "0" + date;
        //if (hour < 10) hour = "0" + hour;
        //if (minu < 10) minu = "0" + minu;
        //if (sec < 10) sec = "0" + sec;
     
        //var time = "";
        //time = year + month + date + hour + minu + sec;
        //return time;
        return Guid.newGuid().toString();
    },

    /****
    * Uploadify
    ****/
    uploadify: function (fileID, btnImg, btnW, btnH, folder, scriptData, onComplete) {
        var _uploadify = $('#' + fileID).uploadify({
            'uploader': '/assets/plugins/jquery-uploadify/uploadify.swf',
            'script': imgUploadDomain,
            "fileSizeLimit": GoodVideo.fileSizeLimit,
            'scriptData': { 'UpLoadFileType': scriptData },
            'folder': folder,
            'buttonImg': btnImg,
            'rollover': true,
            'cancelImg': '/assets/plugins/jquery-uploadify/uploadify-cancel.png',
            'width': btnW,
            'height': btnH,
            'scriptAccess': 'always',
            'auto': true,
            'multi': false,
            'fileExt': '*.mp4',
            'fileDesc': 'Web Files (*.mp4)',
            'onOpen': function (event, queueId, fileObj) {
            },
            'onSelect': function () {
            },
            'onError': function () {
                if (arguments[3] != null) {
                    window.alert('上传错误请重试，代码：' + arguments[3].info);
                }
            },
            'onComplete': onComplete
        });
    },

    //获取浏览器版本
    getBrowserVersion: function () {
        var ver = 100,
            ie = (function () {
                var undef,
                    v = 3,
                    div = document.createElement('div'),
                    all = div.getElementsByTagName('i');
                while (
                    div.innerHTML = '<!--[if gt IE ' + (++v) + ']><i></i><![endif]-->',
                    all[0]
                );
                return v > 4 ? v : undef;
            }());
        if (ie) ver = ie;
        return ver;
    },
    hasFlashPlayer: function () {
        //navigator.mimeTypes是MIME类型，包含插件信息
        if (navigator.mimeTypes.length > 0) {
            //application/x-shockwave-flash是flash插件的名字
            var flashAct = navigator.mimeTypes["application/x-shockwave-flash"];
            return flashAct != null ? flashAct.enabledPlugin != null : false;
        } else if (self.ActiveXObject) {
            try {
                new ActiveXObject('ShockwaveFlash.ShockwaveFlash');
                return true;
            } catch (oError) {
                return false;
            }
        }
    },

    /****
    *上传枚举类型,相册:0，楼书/特色/模板:1,资源文件:2,水印图3,专题4
    ****/
    UpLoadType: {
        Album: 0,
        File: 1,
        Resource: 2,
        WaterMarkPhoto: 3,
        Topic: 4,
        TopicImages: 5
    },

    //处理图片路径(WidthBase)
    getNewImage: function (path) {
        var url = path.slice(path.indexOf('/'));
        var pathArray = url.replace(/\//g, "").split('.');
        if (pathArray.length > 1) {
            return pathArray[0] + "." + pathArray[1];
        }
        return path;
    },

    //getImgFullSrc: function (imgPrefix, imgFolder, filePath) {
    //    return imgPrefix + GoodPhotoUtil.getNewImage(imgFolder + "/" + filePath, 0, 0);
    //},

    //获取要上传的地址
    //getImgUpUrl: function (imgPrefix, fileGuid, fileType) {
    //    return "/"+imgPrefix + fileGuid + "." + fileType;
    //},
     //获取视频的地址
    getVideoUrl: function (videoPrefix, fileGuid, fileType) {
        return  videoPrefix + fileGuid + "." + fileType;
    },

};
