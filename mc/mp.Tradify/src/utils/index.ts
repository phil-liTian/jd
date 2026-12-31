import { message } from 'ant-design-vue';

/*
 * @Author: phil
 * @Date: 2025-08-27 17:22:29
 */
export const download = async (url, index) => {
	const response = await fetch(url);
	const blob = await response.blob();
	const downloadUrl = window.URL.createObjectURL(blob);
	const link = document.createElement('a');
	link.href = downloadUrl;
	link.download = '发票' + (index + 1) + '.pdf';
	link.style.display = 'none';
	document.body.appendChild(link);
	link.click();
};

/**
 * 导出协议PDF文件
 * @param {string} fileName - PDF文件名
 * @param {string} customFileName - 自定义下载文件名（可选）
 * @returns {Promise<void>}
 */
export const exportProtocolPDF = async (fileName: string, customFileName?: string) => {
	try {
		// 构建PDF文件的完整路径
		const pdfUrl = process.env.NODE_ENV === 'development' ? `/public/${fileName}` : `/${fileName}`;

		// 获取PDF文件
		const response = await fetch(pdfUrl);

		if (!response.ok) {
			throw new Error(`无法找到协议文件: ${fileName}`);
		}

		const blob = await response.blob();
		const downloadUrl = window.URL.createObjectURL(blob);

		// 创建下载链接
		const link = document.createElement('a');
		link.href = downloadUrl;

		// 设置下载文件名
		const downloadFileName = customFileName || fileName;
		link.download = downloadFileName;

		link.style.display = 'none';
		document.body.appendChild(link);
		link.click();

		// 清理
		document.body.removeChild(link);
		setTimeout(() => {
			window.URL.revokeObjectURL(downloadUrl);
		}, 100);

		// message.success('协议导出成功');
	} catch (error) {
		console.error('导出协议失败:', error);
		message.error('协议导出失败，请检查文件是否存在');
	}
};

/**
 * 复制文本到剪贴板
 * @param {string} text 要复制的文本
 * @returns {Promise<void>}
 */
export const copy = async (text) => {
	if (navigator.clipboard) {
		try {
			await navigator.clipboard.writeText(text);
			message.success('复制成功');
		} catch {
			message.error('复制失败');
		}
	} else {
		// 兼容旧版浏览器
		const input = document.createElement('input');
		input.value = text;
		document.body.appendChild(input);
		input.select();
		document.execCommand('copy');
		document.body.removeChild(input);
		message.success('复制成功');
	}
};
