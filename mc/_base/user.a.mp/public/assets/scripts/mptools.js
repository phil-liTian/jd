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

    //取消选中uniform radio，结构上要求radio在一个特定div中
    unSelectRadio: function (name) {
        var divID = "div" + name;
        var radioSel = "#" + divID + " [name=" + name + "]";
        $.uniform.update($(radioSel + ":checked").attr("checked", false));
    },


    //获取上传图片文案 whType宽高比较方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内；mb|大小，多少MB，如果要800KB，可以输入0.8
    getUploadPhotoTips: function (whType, width, height, mb, isAlert, sugW, sugH) {
        var tips;
        var tipsFormat = "";
        var tipsFormat_1 = "请上传 {0}PX*{1}PX，大小在 {2} 以内的图片。";
        var tipsFormat_2 = "请上传宽 {0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_3 = "请上传高 {0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_11 = "请上传不超过 {0}PX*{1}PX，大小在 {2} 以内的图片。";
        var tipsFormat_11same = "请上传宽、高不超过{0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_12 = "请上传宽不超过 {0}PX，大小在 {2} 以内的图片。";
        var tipsFormat_13 = "请上传高不超过 {1}PX，大小在 {2} 以内的图片。";
        var sugFormat = "建议尺寸{0}PX*{1}PX。";
        var tail = "<br>仅支持png/jpg/jpeg格式，RGB模式。";

        var mbStr = mb >= 1 ? mb + "MB" : mb * 1000 + "KB";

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
        }

        tips = tipsFormat.replace("{0}", width).replace("{1}", height).replace("{2}", mbStr);
        //建议值
        if (sugW && sugH) {
            tips += sugFormat.replace("{0}", sugW).replace("{1}", sugH);
        }
        if (!isAlert) {
            tips += tail;
        }

        return tips;
    },

    /**
    /**
     * 获取图片自定义分辨率URL路径
     * @param {string} photoUrl - 图片保存路径
     * @param {number} width - 图片宽度，默认0
     * @param {number} height - 图片高度，默认0
     * @param {number} type - PhotoResizeType枚举值，默认0(Scaling)
     * @param {number} watermarkType - WatermarkType枚举值，默认0(Transversely)
     * @param {number} imageQuality - 图片质量0-100，默认0
     * @param {boolean} isPngToJpg - 是否png转jpg，默认true
     * @returns {string} 图片URL
     */
    getPhotoByUrl(photoUrl, width, height, type, watermarkType, imageQuality, isPngToJpg) {
        var photoResizePath = window.App && window.App.ImgBaseURL || DynamicImagePath;
        var PhotoResizeType = { Scaling: 0, Cut: 1, FillUp: 2, WidthBase: 3, HeightBase: 4 };
        var WatermarkType = { Transversely: 0, Middle: 1, BottomRight: 2 };

        if (width === undefined) width = 0;
        if (height === undefined) height = 0;
        if (type === undefined) type = PhotoResizeType.Scaling;
        if (watermarkType === undefined) watermarkType = WatermarkType.Transversely;
        if (imageQuality === undefined) imageQuality = 0;
        if (isPngToJpg === undefined) isPngToJpg = true;

        var newUrl = '';
        if (!photoUrl || !photoResizePath) return newUrl;

        var resize = width > 0 && height > 0;

        // 获取扩展名
        var lastDot = photoUrl.lastIndexOf('.');
        var extName = lastDot > -1 ? photoUrl.substring(lastDot) : '';

        // 找第一个 "/"
        var index = photoUrl.indexOf('/');
        if (index <= 0) return newUrl;

        var headUrl = photoUrl.substring(0, index);
        var footUrl = photoUrl.substring(index);
        footUrl = footUrl.replace(/\//g, '').replace(extName, '');

        if (isPngToJpg) {
            extName = '.jpg';
        }

        if (resize) {
            newUrl = photoResizePath + headUrl + '/' + footUrl + '_' + width + 'x' + height + '_' + type + '_' + watermarkType + '_' + imageQuality + extName;
        } else {
            newUrl = photoResizePath + headUrl + '/' + footUrl + '_' + watermarkType + extName;
        }

        return newUrl;
    }

};