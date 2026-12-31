import http from './request';
// import jsCookie from 'js-cookie';
import { getCurrentInstance } from 'vue';
let _token = '' as any;
// 设置请求拦截器
http.interceptors.request.use(
	(config) => {
		// 添加token
		const instance = getCurrentInstance();
		const route = instance?.proxy?.$route;
		if (route && route.query) {
			_token = route.query.token || _token;
		}
		if (_token) {
			config.data = {
				Header: {
					Token: _token
				},
				...config.data
			};
		}
		// console.log('请求拦截器1:', config);
		return config;
	},
	(error) => {
		return Promise.reject(error);
	}
);

// 设置响应拦截器
http.interceptors.response.use(
	(response) => {
		// console.log('响应拦截器:', response);
		// 处理401错误)
		return response;
	},
	(error) => {
		console.error('请求错误:', error);
		return Promise.reject(error);
	}
);
// 示例8：处理流式响应 - JSON流 (如SSE事件)
interface ChatMessage {
	role: string;
	content: string;
}
function isValidJSON(str: string) {
	if (typeof str !== 'string') {
		return false;
	}

	try {
		JSON.parse(str);
		return true;
	} catch (error) {
		console.log('err', error);

		return false;
	}
}
export async function streamChatCompletion(
	data: any,
	onMessage: (message: ChatMessage) => void,
	onError: () => void,
	onComplete: () => void,
	config
) {
	let errorMessage = ''; // 错误的JSON字符串
	return http.postStream(
		'/api/dify/api/chat/chat-messages',
		{ ...data },
		{
			// 自定义解码器，将文本块解析为JSON对象
			decoder: (chunk) => {
				const text = new TextDecoder().decode(chunk);
				// 假设每行是一个JSON对象
				console.log(text);
				const lines = text.split('\\t\\n').filter((line) => line.trim());
				return lines
					.map((line) => {
						try {
							// 移除SSE前缀 "data: " 并解析JSON
							let jsonStr = String.raw`${line}`;
							jsonStr = jsonStr.replace(/\\t\\n/g, '');
							if (!isValidJSON(jsonStr)) {
								errorMessage += jsonStr;
								if (isValidJSON(errorMessage)) {
									jsonStr = errorMessage;
									errorMessage = '';
								} else {
									return;
								}
							}
							const data = JSON.parse(jsonStr) as ChatMessage;
							return data;
						} catch (e) {
							console.warn('解析JSON失败:', line, e);
							return null;
						}
					})
					.filter(Boolean) as ChatMessage[];
			},
			onMessage: (message: ChatMessage) => {
				onMessage(message);
			},
			onError: (error) => {
				console.log(error);
				onError();
			},
			onComplete: () => {
				onComplete();
				console.log('聊天完成');
			}
		},
		{
			...config
		}
	);
}

export async function downloadFile(fileId: string) {
	const response = await fetch(`/files/${fileId}/download`, {
		headers: {
			Authorization: `Bearer ${localStorage.getItem('token')}`
		}
	});

	if (!response.ok) {
		throw new Error(`下载失败: ${response.status}`);
	}

	// 获取文件名
	const contentDisposition = response.headers.get('Content-Disposition');
	const filenameMatch =
		contentDisposition && contentDisposition.match(/filename="(.+)"/);
	const filename = filenameMatch ? filenameMatch[1] : `file-${fileId}`;

	// 创建下载链接
	const blob = await response.blob();
	const url = URL.createObjectURL(blob);
	const link = document.createElement('a');
	link.href = url;
	link.download = filename;
	link.click();

	// 清理
	URL.revokeObjectURL(url);
}
// 获取常用功能
export async function getIndexFunction() {
	return http.post('/api/dify/api/chat/getIndexFunction');
}
// 轮训获取人工回复
export async function getKfMessagesApi(data) {
	return http.post('/api/dify/api/chat/getKfMessages', data);
}
// 进入人工发消息
export async function insertChatMessageApi(data) {
	return http.post('/api/dify/api/chat/insertChatMessage', data);
}
// 消息评论
export async function messageCommentApi(data) {
	return http.post('/api/dify/api/chat/messageComment', data);
}
// 停止客服
export async function stopManualApi(data) {
	return http.post('/api/dify/api/chat/stopManual', data);
}
// 开启新会话
export async function startNewChatApi(data) {
	return http.post('/api/dify/api/chat/startNew', data);
}
// 拉取历史记录
export async function getHistroyListApi(data) {
	return http.post('/api/dify/api/chat/getUserMessages', data);
}
// 获取工单
export async function getWordOrderListApi(data) {
	return http.post('/api/dify/workOrder/getByNo', data);
}
// 获取用户会话Id
export async function getUserSessionApi(data) {
	return http.post('/api/dify/api/chat/getUserSession', data);
}
// 获取开场白
export async function getSuggestInfoApi(data) {
	return http.post('/api/dify/api/chat/getSuggestInfo', data);
}
// 停止AI回答
export async function stopTaskApi(data) {
	return http.post('/api/dify/api/chat/stopTask', data);
}
