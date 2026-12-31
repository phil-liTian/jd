/**********
*   “好图”图片上传控件 
*   author:liangjuntang
*   目前依赖于App.FullDefaultSrc、App.img_folder、App.ImgBaseURL
*   使用场景：init创建图片控件，setPhotoValue图片值设置到控件，
*   pattern为图片格式要求，json结构示例：{whType:1, width:100, height:100, mb:1, sugWidth:null, sugHeight:null}
*       whType宽高比较方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内, 20|宽高比例；宽高单位为px。
*       width、height：宽、高；
*       mb：大小，单位为MB，如果是800KB，请输入0.8；
*       sugWidth、sugHeight：建议宽、高；仅用于生成提示；
*
**********/
var GoodPhoto = function () {
    var _template;
    var _templateUrl = "/a/mp/assets/scripts/goodphoto/goodphoto_template.html";
    var getImgDomain = function () {
        return App.ImgBaseURL;
    }
    var getImgUploadDomain = function () {
        return App.UploadBaseURL;
    }
    var getFullDefaultSrc = function () {
        return App.FullDefaultSrc;
    }
    var getImgFolder = function () {
        return App.img_folder;
    }
    var getImgPrefix = function () {
        return getImgDomain() + getImgFolder() + "/";
    }

    var getImg = function (container) {
        return container.find("img");
    }
    var getHiImg = function (container) {
        return container.find("input[name=hi_photo]");
    }
    var getTipsElement = function (container) {
        return container.find(".side-right-tips");
    }

    //获取图片完整路径，不指定宽高
    var getPhotoSrcByVal = function (val) {
        return val ? (getImgPrefix() + GoodPhotoUtil.getNewImage(val).replace("_50x50_1", "")) : getFullDefaultSrc();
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
                console.warn('GoodPhoto.init 操作失败，请稍后重试！');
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
        var $img = getImg(container);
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
        var $img = getImg(container);
        $img.attr("data-whtype", pattern.whType);
        $img.attr("data-width", pattern.width);
        $img.attr("data-height", pattern.height);

        if (autoTips) {
            var tips = organizeTips(pattern);
            setTips(container, tips);

            var errTips = organizeTips(pattern, true);
            setErrorTips(container, errTips);
        }
    }

    //自定义设置提示
    var setTips = function (container, tips) {
        container.find(".side-right-tips").html(tips);
    }

    //自定义扩展设置出错后的提示
    var setErrorTips = function (container, errorTips) {
        getImg(container).attr("data-errtips", errorTips);
    }


    //用于保存
    var getPhotoValue = function (container) {
        return getHiImg(container).val();
    }
    var getPhotoWidth = function (container) {
        return getImg(container).attr("data-relwidth");
    }
    var getPhotoHeight = function (container) {
        return getImg(container).attr("data-relheight");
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
    * 将图片值设置到控件并展示
    ****/
    var setPhotoValue = function (container, jsonVal) {
        if (!jsonVal) {
            jsonVal = {};
        }
        var val = jsonVal.Photo || "";
        var photoWidth = jsonVal.PhotoWidth || 0;
        var photoHeight = jsonVal.PhotoHeight || 0;

        var $img = getImg(container);
        var $hiImg = getHiImg(container);
        var src = getPhotoSrcByVal(val);
        $img.attr("src", src);

        $hiImg.val(val);

        if (val) {
            $img.parent(".photo-display").show();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();
        }
        else {
            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();
        }

        $img.attr("data-relwidth", photoWidth);
        $img.attr("data-relheight", photoHeight);
    }


    //用于最终展示
    var getPhotoSrc = function (container) {
        return getImg(container).attr("src");
    }



    //验证图片格式 true|验证通过,false|验证失败
    var valid = function (whType, width, height, pw, ph) {
        var hasErr = false;
        if (whType > 0) {
            if (whType == 1 && (pw != width || ph != height)) {//1|精确限宽高
                hasErr = true;
            }
            else if (whType == 2 && (pw != width)) {//2|精确限宽
                hasErr = true;
            }
            else if (whType == 3 && (ph != height)) {//3|精确限高
                hasErr = true;
            }
            else if (whType == 11 && (pw > width || ph > height)) {//11|限宽高以内
                hasErr = true;
            }
            else if (whType == 12 && (pw > width)) {//12|限宽以内
                hasErr = true;
            }
            else if (whType == 13 && (ph > height)) {//13|限高以内
                hasErr = true;
            }

            else if (whType == 20 && (pw / ph != width / height)) {//20|宽高比例
                hasErr = true;
            }
            else if (whType == 50 && (ph != height || pw > width)) { // 50 | 高固定,宽多少以内
                hasErr = true;
            }
        }

        if (!hasErr) {
            return true;
        }
        else{
            return false;
        }
    }

    var initUploadifive = function (fileID, queueID, $img, $hiImg, $btn_Remove, callback, onRemove) {
        var imgDomain = getImgDomain();
        var imgUploadDomain = getImgUploadDomain();
        var fullDefaultSrc = getFullDefaultSrc();
        var imgPrefix = getImgPrefix();
        var imgFolder = getImgFolder();

        $img.attr("defaultsrc", fullDefaultSrc).attr("src", fullDefaultSrc);
        GoodPhotoUtil.uploadifive(imgDomain, imgUploadDomain, fileID, "上传", 56, 25, queueID, imgFolder, GoodPhotoUtil.UpLoadType.File, function () {
            var whType = $img.attr("data-whtype");
            var width = $img.attr("data-width");
            var height = $img.attr("data-height");
            var errTips = $img.attr("data-errtips");

            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = GoodPhotoUtil.getImgUpUrl(imgPrefix, resJSON.fileGuid, resJSON.fileType);
                    GoodPhotoUtil.imgLoad(upUrl, function (pw, ph) {
                        //valid
                        var flag = valid(whType, width, height, pw, ph);
                        if (!flag) {
                            window.alert(errTips);
                            return false;
                        }
                        var imgSrc = GoodPhotoUtil.getImgFullSrc(imgPrefix, imgFolder, resJSON.filePath, pw, ph);
                        if (fileID == "up_VideoCoverUrl") {
                            $("#dd-indexSwpVideoCoverImg").attr("src", imgSrc);
                        }
                        $img.attr("src", imgSrc);
                        $img.attr("data-relwidth", pw);//实际图片大小
                        $img.attr("data-relheight", ph);//实际图片大小
                        $hiImg.val(imgFolder + "/" + resJSON.filePath);

                        $img.parent(".photo-display").show();
                        $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();

                        if (callback) {
                            callback(resJSON);
                        }
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $btn_Remove.click(function () {
            $img.attr("src", fullDefaultSrc);
            $img.attr("data-relwidth", 0);//实际图片大小
            $img.attr("data-relheight", 0);//实际图片大小
            $hiImg.val('');

            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();

            if (onRemove) {
                onRemove();
            }
        });
    }

    /***
    * 组织上传图片的文案。(曾用名getUploadPhotoTips)
    * pattern(详见类头部)示例：{whType:1, width:100, height:100, mb:1, sugWidth:null, sugHeight:null}
    ***/
    var organizeTips = function (pattern, isAlert) {
        var whType = pattern.whType;
        var width = pattern.width;
        var height = pattern.height;
        var mb = pattern.mb;
        var sugW = pattern.sugWidth;
        var sugH = pattern.sugHeight;

        var tips;
        var mbStr = mb >= 1 ? mb + "MB" : mb * 1000 + "KB";
        var tipsFormat = "";
        var tipsFormat_1 = "请上传 {0}PX*{1}PX，大小在 {2} 以内的图片。";
        var tipsFormat_2 = "请上传宽 {0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_3 = "请上传高 {1}PX，大小在 {2} 以内的图片。";
        var tipsFormat_11 = "请上传不超过 {0}PX*{1}PX，大小在 {2} 以内的图片。";
        var tipsFormat_11same = "请上传宽、高不超过{0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_12 = "请上传宽不超过 {0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_13 = "请上传高不超过 {1}PX，大小在 {2} 以内的图片。";
        var tipsFormat_20 = "请上传宽、高比例为 {0}:{1} ，大小在 {2} 以内的图片。";
        var sugFormat = "建议尺寸{0}PX*{1}PX。";
        var newMsg = "请上传宽、高 " + width + ":" + height + "，最小宽度 " + sugW + " PX ，大小在" + mbStr + " 以内的图片。";

        var tipsFormat_50 = "宽不大于 {0}PX，大小在 {2} 以内的图片。";

        var tali2 = " 建议尺寸 " + sugW + " PX * " + sugH + " PX <br>支持png/jpg/jpeg/gif格式，RGB模式。";
        var tail = "<br>仅支持png/jpg/jpeg/gif格式。";

        var dictFormat = {
            1: tipsFormat_1,
            2: tipsFormat_2,
            3: tipsFormat_3,
            11: tipsFormat_11,
            12: tipsFormat_12,
            13: tipsFormat_13,
            50: tipsFormat_50,
            tipsFormat_20: tipsFormat_20,
        };

        if (whType > 0) {
            if (whType == 30) {
                if (!isAlert) {
                    return newMsg + tail2;
                }
                return newMsg;
            }

            if (whType == 11 && width == height) {
                tipsFormat = tipsFormat_11same;
            }
            else {
                tipsFormat = dictFormat[whType] || "";
            }
        }

        tips = tipsFormat.replace("{0}", width).replace("{1}", height).replace("{2}", mbStr);
        //建议值
        if (sugW && sugH) {
            if (whType != 50) {
                tips += sugFormat.replace("{0}", sugW).replace("{1}", sugH);
            } else {
                tips = sugFormat.replace("{0}", sugW).replace("{1}", sugH) + tips;
            }
        }
        if (!isAlert) {
            tips += tail;
        }

        return tips;
    }


    return{
        init: init,
        getPhotoValue: getPhotoValue,
        setPhotoValue: setPhotoValue,
        getPhotoSrc: getPhotoSrc,
        setPattern: setPattern,
        organizeTips: organizeTips,
        setTips: setTips,
        getPhotoSrcByVal: getPhotoSrcByVal,
        getPhotoValueExt: getPhotoValueExt,

    };


}();



var GoodPhotoUtil = {
    /****
    * Uploadifive(html5版本)
    ****/
    uploadifive: function (imgDomain, imgUploadDomain, fileID, btnText, btnW, btnH, queueID, folder, fileType, onComplete) {

        if (GoodPhotoUtil.getBrowserVersion() < 10) {
            if (GoodPhotoUtil.hasFlashPlayer()) {
                GoodPhotoUtil.uploadify(fileID, imgDomain + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 90, 20, folder, fileType, onComplete);
            } else {
                alert("检测到浏览器未安装或已禁用Flash插件，请安装或启用后重新访问该页面。");
            }
        } else {

            var _uploadify = $('#' + fileID).uploadifive({
                'auto': true,
                'multi': false,
                'buttonText': btnText,
                'buttonClass': 'button-size',//自定义样式
                'width': btnW,
                'height': btnH,
                'queueID': queueID,
                'removeCompleted': true,
                'formData': { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': imgUploadDomain,
                'onSelect': function () {
                },
                'onError': function () {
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

    /****
    * Uploadify
    ****/
    uploadify: function (fileID, btnImg, btnW, btnH, folder, scriptData, onComplete) {
        var _uploadify = $('#' + fileID).uploadify({
            'uploader': '/assets/plugins/jquery-uploadify/uploadify.swf',
            'script': imgUploadDomain,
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
            'fileExt': '*.jpg;*.gif;*.png;*.jpeg',
            'fileDesc': 'Web Files (*.jpg;*.gif;*.png;*.jpeg)',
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

    //获取原始图片尺寸
    imgLoad: function (url, callback) {
        var img = new Image();
        img.src = url;

        if (img.complete) {
            callback(img.width, img.height);
        } else {
            img.onload = function () {
                callback(img.width, img.height);
                img.onload = null;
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
    getNewImage: function (path, width, height) {
        var url = path.slice(path.indexOf('/'));
        var pathArray = url.replace(/\//g, "").split('.');
        if (pathArray.length > 1) {
            if (!width || !height) {
                return pathArray[0] + "_50x50_1." + pathArray[1];
            }
            else {
                return pathArray[0] + "_" + width + "x" + height + "_3_0_0." + pathArray[1];
            }
        }
        return null;
    },

    getImgFullSrc: function (imgPrefix, imgFolder, filePath, width, height) {
        return imgPrefix + GoodPhotoUtil.getNewImage(imgFolder + "/" + filePath, width, height);
    },

    //获取要上传的地址
    getImgUpUrl : function (imgPrefix, fileGuid, fileType) {
        return imgPrefix + fileGuid + "." + fileType;
    },

};


//参考示例
var GoodPhotoDemo = {
    initDemo: function () {
        //前提，页面有div如：<div id="goodphoto_myPhoto1"><div>
        var myPhotoName = "myPhoto1";
        GoodPhoto.init($("#goodphoto_" + myPhotoName), myPhotoName, {
            whType: 3,
            width: 0,
            height: 50,
            mb: 0.8,
            sugWidth: 50,
            sugHeight: 50
        }, function (resJSON) {
            chgMyPhoto(App.img_folder + "/" + resJSON.filePath);
        }, function () {
            chgMyPhoto("");
        }, "自定义指引提示", "自定义错误提示：请上传高50PX的图片");

    },

    //改图片格式
    setPatternDemo: function () {
        var myPhotoName = "myPhoto1";
        GoodPhoto.setPattern($("#goodphoto_" + myPhotoName), {
            whType: 1,
            width: 750,
            height: height,
            mb: 4,
        }, true);
    }

};