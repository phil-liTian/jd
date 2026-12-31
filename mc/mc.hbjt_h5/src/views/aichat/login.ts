import jsCookie from 'js-cookie';
import { useRoute } from 'vue-router';
const checkLogin = async () => {
	const uuid = jsCookie.get('_uuid');
	if (!uuid) {
		// 跳登录
		const url = `https://m-t.mallcoo.cn/v/index/identity?redirectUrl=${encodeURIComponent(
			window.location.href
		)}&mid=${useRoute().query.mallId}`;
		console.log(url);
		window.location.href = `${url}`;
	}
};
export default checkLogin;
