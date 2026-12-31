/*
 * @Author: phil
 * @Date: 2025-08-20 17:41:05
 */
export default {
	url: '/pay', //收银台
	method: 'post',
	response: {
		code: 200,
		msg: '获取支付链接成功',
		data: 'https://pay.jd.com/d/bcashier/?payParam=806407bd27548d2ba653e2ddf4e9deb'
	}
};
