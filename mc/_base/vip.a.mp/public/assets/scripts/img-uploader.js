
var ImgUploader = {
    HtmlResV1:
        '<div class="fileupload fileupload-new img-loarder-v1" data-provides="fileupload">' +
        '    <div class="fileupload-new thumbnail" style="width:300px;margin-bottom:0px;">' +
        '        <img id="img_ThePhoto" style="width: 300px;height:90px;" defaultsrc="" src="" alt="" />'+
        '    </div>'+
        '    <div>'+
        '        <input id="up_ThePhoto" type="file" style="width: 100px; display: none;" />'+
        '        <button type="button" class="btn" id="btn_RemoveThePhoto" style="width: 56px; height: 25px; margin: 5px 0 0 2px;">删除 </button>'+
        '        <input id="hi_ThePhoto" name="ThePhoto" type="hidden" class="m-wrap" value="">'+
        '    </div>'+
        '    <div id="div_QueueForUploadify_ThePhoto" style="margin-top: 5px;"></div>' +
        '</div>'+
        '<span class="label label-danger">注意!</span>'+
        '<span style="margin: 10px auto;" id="spanTips_ThePhoto"></span>',

    HtmlResV2: '<div class="clearfix">' +
        '<div class="fileupload fileupload-new side-left-upload img-loarder-v2" data-provides="fileupload">' +
                '<div class="fileupload-new photo-display">' +
                    '<img id="img_ThePhoto" defaultsrc="" src="" alt="" />' +
                    '<span id="btn_RemoveThePhoto" class="remove-photo"><i class="fa fa-trash-o"></i></span>' +
                '</div>' +
                '<div class="photo-operating">' +
                    '<div class="uploadbtn-icon"><i></i><p>选择添加图片</p></div>' +
                    '<input id="up_ThePhoto" type="file" style="width: 100px; display: none;" />' +
                    '<input id="hi_ThePhoto" name="hi_ThePhoto" type="hidden" class="m-wrap" value="">' +
                '</div>' +
                '<div id="div_QueueForUploadify_ThePhoto" style="margin-top: 5px;display:none;"></div>' +
            '</div>' +
            '<span class="side-right-tips" id="spanTips_ThePhoto"></span>' +
        '</div>',

    Create: function (version, $imgContainer, imgName, whType, width, height, mb, sugW, sugH, errTips, callback, onRemove) {
        var htmlRes = version == 2 ? this.HtmlResV2 : this.HtmlResV1;
        var imgHtml = htmlRes.replace(/ThePhoto/g, imgName);
        $imgContainer.html(imgHtml);

        var tips = errTips
        if (!tips) {
            tips = this.getUploadPhotoTips(whType, width, height, mb, false, sugW, sugH);
        }
        $("#spanTips_ThePhoto".replace('ThePhoto', imgName)).html(tips);

        var that = this;
        $imgContainer.ready(function () {
            tips = that.getUploadPhotoTips(whType, width, height, mb, true, sugW, sugH);
            that.myUploadifive(imgName, width, height, whType, tips, callback, onRemove);
        });
    },

    //简化初始化图片上传控件 whType宽高比较方式：0|不限，1|精确限宽高(如pw==50,ph==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内, 20|宽高比例
    myUploadifive: function (imgName, width, height, whType, errTips, callback, onRemove) {
        var up = "up_" + imgName;
        var divQueue = "div_QueueForUploadify_" + imgName;
        var $img = $("#img_" + imgName);
        var $hiImg = $("#hi_" + imgName);
        var $btn_Remove = $("#btn_Remove" + imgName);

        $img.attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive(up, "上传", 56, 25, divQueue, App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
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
                        }

                        if (hasErr) {
                            window.alert(errTips);
                            return false;
                        }

                        var imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                        $img.attr("src", imgSrc);
                        $img.attr("data-relwidth", pw);
                        $img.attr("data-relheight", ph);
                        $hiImg.val(App.img_folder + "/" + resJSON.filePath);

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
            $img.attr("src", App.FullDefaultSrc);
            $img.attr("data-width", 0);
            $img.attr("data-height", 0);
            $hiImg.val('');

            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();

            if (onRemove) {
                onRemove();
            }
        });
    },

    //获取上传图片文案 whType宽高比较方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内, 20|宽高比例；mb|大小，多少MB，如果要800KB，可以输入0.8
    getUploadPhotoTips: function (whType, width, height, mb, isAlert, sugW, sugH) {
        var tips;
        var tipsFormat = "";
        var tipsFormat_1 = "请上传 {0}PX*{1}PX，";
        var tipsFormat_2 = "请上传宽 {0}PX，";
        var tipsFormat_3 = "请上传高 {1}PX，";
        var tipsFormat_11 = "请上传不超过 {0}PX*{1}PX，";
        var tipsFormat_11same = "请上传宽、高不超过{0}PX，";
        var tipsFormat_12 = "请上传宽不超过 {0}PX，";
        var tipsFormat_13 = "请上传高不超过 {1}PX，";
        var tipsFormat_20 = "请上传宽、高比例为 {0}:{1} ，";

        var mbStr = mb >= 1 ? mb + "MB" : mb * 1000 + "KB";
        var mbFormat = "大小在 {2} 以内的图片。"
        var mbTips = mb ? mbFormat.replace("{2}", mbStr) : "";

        var sugFormat = "建议尺寸{0}PX*{1}PX。";
        var sugFormatW = "建议宽度{0}PX。";
        var sugFormatH = "建议高度{1}PX。";
        var newMsg = "请上传宽、高 " + width + ":" + height + "，最小宽度 " + sugW + " PX ，大小在" + mbStr + " 以内的图片。";

        var tali2 = " 建议尺寸 " + sugW + " PX * " + sugH + " PX <br>支持png/jpg/jpeg/gif格式，RGB模式。";
        var tail = "<br>仅支持png/jpg/jpeg/gif格式，RGB模式。";

        if (whType > 0) {
            if (whType == 1) {//1|精确限宽高
                tipsFormat = tipsFormat_1;
            }
            else if (whType == 2) {//2|精确限宽
                tipsFormat = tipsFormat_2;
            }
            else if (whType == 3) {//3|精确限高
                tipsFormat = tipsFormat_3;
            }
            else if (whType == 11) {//11|限宽高以内
                if (width == height) {
                    tipsFormat = tipsFormat_11same;
                }
                else {
                    tipsFormat = tipsFormat_11;
                }
            }
            else if (whType == 12) {//12|限宽以内
                tipsFormat = tipsFormat_12;
            }
            else if (whType == 13) {//13|限高以内
                tipsFormat = tipsFormat_13;
            }
            else if (whType == 20) {//20|宽高比例
                tipsFormat = tipsFormat_20;
            }
            else if (whType == 30) {
                if (!isAlert) {
                    return newMsg + tail2;
                }
                return newMsg;
            }

        }

        tips = tipsFormat.replace("{0}", width).replace("{1}", height);
        tips += mbTips;

        //建议值
        if (sugW && sugH) {
            tips += sugFormat.replace("{0}", sugW).replace("{1}", sugH);
        }
        else if (sugW) {
            tips += sugFormatW.replace("{0}", sugW);
        }
        else if (sugH) {
            tips += sugFormatH.replace("{1}", sugH);
        }
        if (!isAlert) {
            tips += tail;
        }

        return tips;
    },
}