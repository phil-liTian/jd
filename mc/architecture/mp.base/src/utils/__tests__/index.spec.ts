/*
 * @Author: phil
 * @Date: 2025-07-31 14:32:06
 */
import { transformUrl } from '../index';
import { isNotExternal, formatImgUrl, TargetOption } from '../common';

describe('utils/common', () => {
	// 测试 TargetOption 常量
	describe('TargetOption', () => {
		test('应该包含正确的目标选项值', () => {
			expect(TargetOption).toEqual({ 1: '_self', 2: '_blank' });
		});
	});

	// 测试 isNotExternal 函数
	describe('isNotExternal', () => {
		test('当URL包含指定的菜单标识时，应返回true', () => {
			expect(isNotExternal('admin', 'http://example.com/admin')).toBe(true);
			expect(isNotExternal('dashboard', 'http://example.com/dashboard/stats')).toBe(true);
		});

		test('当URL不包含指定的菜单标识时，应返回false', () => {
			expect(isNotExternal('admin', 'http://example.com/user')).toBe(false);
			expect(isNotExternal('dashboard', 'http://example.com/profile')).toBe(false);
		});
	});

	// 测试 formatImgUrl 函数
	describe('formatImgUrl', () => {
		const imgPath = '/images';

		test('应正确格式化基本图片URL', () => {
			const result = formatImgUrl(imgPath, 'folder/image.jpg', 200, 150);
			expect(result).toBe('/images/folderimage_200x150_0_0_100.png');
		});

		test('应根据指定类型参数格式化URL', () => {
			// 类型0: 等比缩放
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 0)).toBe('/images/folderimage_200x150_0_0_100.png');

			// 类型1: 裁剪
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 1)).toBe('/images/folderimage_200x150_1_0_100.png');

			// 类型2: 补白
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 2)).toBe('/images/folderimage_200x150_2_0_100.png');

			// 类型3: 以宽度为准进行等比缩放
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 3)).toBe('/images/folderimage_200x150_3_0_100.png');

			// 类型4: 以高度为准进行等比缩放
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 4)).toBe('/images/folderimage_200x150_4_0_100.png');
		});

		test('应根据指定质量参数格式化URL', () => {
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 0, 80)).toBe('/images/folderimage_200x150_0_0_80.png');
			expect(formatImgUrl(imgPath, 'folderimage.jpg', 200, 150, 0, 50)).toBe('/images/folderimage_200x150_0_0_50.png');
		});

		test('应根据指定文件夹参数格式化URL', () => {
			// 指定为png格式
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 0, 100, 'png')).toBe('/images/folderimage_200x150_0_0_100.png');

			// 指定为jpg格式
			expect(formatImgUrl(imgPath, 'folder/image.jpg', 200, 150, 0, 100, 'jpg')).toBe('/images/folderimage_200x150_0_0_100.jpg');
		});

		test('应处理复杂的文件路径', () => {
			const complexPath = 'deep/nested/folder/structure/image.jpg';
			expect(formatImgUrl(imgPath, complexPath, 200, 150)).toBe('/images/deep/nestedfolderstructureimage_200x150_0_0_100.png');
		});

		test('应处理带有多个点的文件名', () => {
			const multiDotPath = 'folder/image.backup.jpg';
			expect(formatImgUrl(imgPath, multiDotPath, 200, 150)).toBe('/images/folderimagebackup_200x150_0_0_100.png');
		});

		test('应使用默认值处理缺失参数', () => {
			// 测试默认宽度和高度
			const result = formatImgUrl(imgPath, 'folder/image.jpg');
			expect(result).toBe('/images/folderimage_100x100_0_0_100.png');
		});
	});

	describe('utils: transformUrl', () => {
		it('url是空字符串', () => {
			const result = transformUrl('');
			expect(result).toBe('');
		});

		it('包含/a/的字符串', () => {
			const result = transformUrl('http://example.com/a/123');

			expect(result).toBe('http://example.com/a/basic/123');
		});

		it('对历史站点的url进行特殊处理', () => {
			const url = transformUrl('http://example.com/a/gift/123');
			expect(url).toBe('http://example.com/a/basic/gift/123');
		});
	});
});
