MpTools = {
    //在列表中上移
    moveUpItem: function (list, itemIndex) {
        return MpTools.moveItem(list, itemIndex, -1);
    },
    //在列表中下移
    moveDownItem: function (list, itemIndex) {
        return MpTools.moveItem(list, itemIndex, 1);
    },

    //在列表中上下移动选项，pos|1:下移，-1:上移
    moveItem: function (list, itemIndex, pos) {
        itemIndex = parseInt(itemIndex);
        var itemIndex2 = itemIndex + pos;
        if (itemIndex2 < 0 || itemIndex2 >= list.length) {
            return false;
        }

        var item1 = list[itemIndex];
        var item2 = list[itemIndex + pos];

        //交换
        list[itemIndex] = item2;
        list[itemIndex + pos] = item1;

        return true;
    },

    //选中uniform radio，结构上要求radio在一个特定div中
    selectRadio: function (name, val, isTrig) {
        var divID = "div" + name;
        var radioSel = "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
        $.uniform.update($($(radioSel + "[value=" + val + "]")).attr("checked", true));

        if (isTrig) {
            $(radioSel + "[value=" + val + "]").trigger("change");
        }
    },
    // 设置选中
    selectRadioV2: function (name, val, divname, isTrig) {
        var divID = "div" + name;
        var radioSel = "#" + divname + "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
        $.uniform.update($($(radioSel + "[value=" + val + "]")).attr("checked", true));

        if (isTrig) {
            $(radioSel + "[value=" + val + "]").trigger("change");
        }
    },

    //取消选中uniform radio，结构上要求radio在一个特定div中
    unSelectRadio: function (name) {
        var divID = "div" + name;
        var radioSel = "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
    },


    //获取上传图片文案 whType宽高比较方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内, 20|宽高比例；mb|大小，多少MB，如果要800KB，可以输入0.8
    getUploadPhotoTips: function (whType, width, height, mb, isAlert, sugW, sugH) {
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

        var tail3 = "建议尺寸 " + sugW + " PX * " + sugH + " PX。";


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
            } else if (whType == 50) {
                tipsFormat = tail3 + tipsFormat_50;
            }

        }

        tips = tipsFormat.replace("{0}", width).replace("{1}", height).replace("{2}", mbStr);
        //建议值
        if (sugW && sugH && whType != 50) {
            tips += sugFormat.replace("{0}", sugW).replace("{1}", sugH);
        }
        if (!isAlert) {
            tips += tail;
        }

        return tips;
    },

    //获取图片完整路径，不指定宽高
    getImgFullSrc: function (val) {
        return val ? (App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(val).replace("_50x50_1", "")) : App.FullDefaultSrc;
    },


    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    inputmaskHMS: function (str) {
        if (str != undefined && str != "") {
            return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0');
        } else {
            return "";
        }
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

    //简化初始化图片上传控件(动态读取data属性)。 whType宽高比较方式：0|不限，1|精确限宽高(如pw==50,ph==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内
    myUploadifive2: function (imgName, callback, onRemove) {

        var up = "up_" + imgName;
        var divQueue = "div_QueueForUploadify_" + imgName;
        var $img = $("#img_" + imgName);
        var $hiImg = $("#hi_" + imgName);
        var $btn_Remove = $("#btn_Remove" + imgName);

        $img.attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
        App.uploadifive(up, "上传", 56, 25, divQueue, App.img_folder, App.UpLoadType.File, function () {
            var whType = $img.attr("data-whtype");
            var width = $img.attr("data-width");
            var height = $img.attr("data-height");
            var errTips = $img.attr("data-errtips");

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
                            else if (whType == 50 && (ph != height || pw > width)) { // 50 | 高固定,宽多少以内
                                hasErr = true;
                            }
                        }

                        if (hasErr) {
                            window.alert(errTips);
                            return false;
                        }

                        var imgSrc = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, pw, ph);
                        $img.attr("src", imgSrc);
                        $img.attr("data-relwidth", pw);//实际图片大小
                        $img.attr("data-relheight", ph);//实际图片大小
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
            $img.attr("data-relwidth", 0);//实际图片大小
            $img.attr("data-relheight", 0);//实际图片大小
            $hiImg.val('');

            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();

            if (onRemove) {
                onRemove();
            }
        });
    },

    setPhotoVal: function (imgName, val) {
        var $img = $("#img_" + imgName);
        var $hiImg = $("#hi_" + imgName);
        var _Phone = MpTools.getImgFullSrc(val);
        $img.attr("src", _Phone);
        $hiImg.val(val);

        if (val) {
            $img.parent(".photo-display").show();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").hide();
        }
        else {
            $img.parent(".photo-display").hide();
            $img.parent(".photo-display").siblings(".photo-operating").find(".uploadbtn-icon").show();
        }
    },

    isQQUrl: function (url) {
        url = url.toLowerCase();
        var flag = url.indexOf("\\qq.com") > 0 || url.indexOf("/qq.com") > 0 || url.indexOf(".qq.com") > 0;
        return flag;
    },


    uploadifiveCustom: function (fileID, btnText, btnW, btnH, queueID, folder, fileType, fileSize, onComplete) {

        if (App.getBrowserVersion() < 10) {
            if (App.hasFlashPlayer()) {
                //App.uploadify(fileID, "http://i0.mallcoo.cn/images/uploadfile.png", 90, 20, folder, fileType, onComplete);
                App.uploadify(fileID, App.ImgBaseURL + "mc/adf0dd48-a7a4-4d80-8080-d98456d8e8aa.png", 90, 20, folder, fileType, onComplete);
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
                'uploadScript': App.UploadBaseURL,
                'fileSizeLimit': fileSize * 1024,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码3：' + arguments[3].info);
                    } else if (arguments[1] != null) {
                        window.alert('请上传图片大小小于' + fileSize + 'M的图片');
                    }
                },
                'onUploadComplete': function (file, data) {
                    onComplete(null, null, file, data);
                }
            });
        }
    },

    //根据数组取得字典
    getDict: function (arr, field, repeatFunc) {
        var dict = {};
        if (!arr) {
            return null;
        }
        for (var i in arr) {
            var item = arr[i];
            if (!item) {
                continue;
            }
            var key = item[field];
            if (!key && key !== 0) {
                continue;
            }
            if (dict[key] && repeatFunc) {
                key = repeatFunc(key, item);
            }
            dict[key] = item;
        }
        return dict;
    },

};