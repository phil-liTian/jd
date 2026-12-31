/*
 * @Author: phil
 * @Date: 2025-07-14 10:37:18
 */
export const TargetOption = { 1: '_self', 2: '_blank' };

export function isNotExternal(menuidentify = '', url: string) {
	return url && url.indexOf(menuidentify) > -1;
}

/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 */
export function formatImgUrl(
	imgPath: string,
	value: string,
	width?: number,
	height?: number,
	type?: number,
	quality: number = 100,
	folder: string = 'png'
) {
	const $DynamicImagePath = imgPath;

	type = type || 0;
	quality = quality || 90;
	width = width || 100;
	height = height || 100;

	let _imgUrl = '';
	const arr = (value && value.toString().split('/')) || ['.'];
	const folders = arr[arr.length - 1].split('.');
	let _folder = folders[folders.length - 1];

	if (folder === 'png') {
		_folder = 'png';
	} else if (!folder && _folder === 'png') {
		_folder = 'jpg';
	}
	folders.pop();
	arr[arr.length - 1] = folders.join('');

	for (let i = arr.length - 1; i >= 0; i--) {
		if (i >= arr.length - 4) {
			_imgUrl = arr[i] + _imgUrl;
		} else {
			_imgUrl = arr[i] + '/' + _imgUrl;
		}
	}
	_imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
	//   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
	return _imgUrl;
}
