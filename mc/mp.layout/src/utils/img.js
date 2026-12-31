import { VUE_APP_PIC_ROOT } from '../store/getters'

/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 */
export function formatImgUrl(value, width, height, type, quality, folder) {
    const $DynamicImagePath = VUE_APP_PIC_ROOT;

    type = type || 0;
    quality = quality || 90;
    width = width || 100;
    height = height || 100;

    var _imgUrl = "";
    var arr = value && value.toString().split("/") || ['.'];
    var folders = arr[arr.length - 1].split(".");
    var _folder = folders[folders.length - 1];

    if (folder === "png") {
        _folder = "png";
    } else if (!folder && _folder === "png") {
        _folder = "jpg";
    }
    folders.pop();
    arr[arr.length - 1] = folders.join("");

    for (var i = arr.length - 1; i >= 0; i--) {
        if (i >= arr.length - 4) {
            _imgUrl = arr[i] + _imgUrl;
        } else {
            _imgUrl = arr[i] + "/" + _imgUrl;
        }
    }

    _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
    //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
    return _imgUrl;
}
