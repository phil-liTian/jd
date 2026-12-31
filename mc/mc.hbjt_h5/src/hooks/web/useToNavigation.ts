/*
 * @Author: phil
 * @Date: 2025-06-09 17:27:11
 */
// import { tlbsKey } from '@/utils/const';
import showToast from '@h/components/JtToast/showToast';
export const useToNavigation = () => {
	// @ts-ignore
	const wx = window.wx;
	const toNav = ({ lat, lng, title, addr }) => {
		if (!lat || !lng || !title) {
			console.error(
				'Navigation parameters are missing: lat, lng, title'
			);

			return;
		}

		// wx.openLocation({
		// 	latitude: lat,
		// 	longitude: lng,
		// 	scale: 28,
		// 	name: title,
		// 	address: addr
		// });
		try {
			wx.miniProgram.navigateTo({
				url: `/views/map/index?lat=${lat}&lng=${lng}&title=${title}&addr=${addr || title}`
			});
		} catch (err) {
			console.log(err);
			showToast('当前环境不支持导航');
		}

		// location.href = `https://apis.map.qq.com/uri/v1/marker?marker=coord:${lat},${lng};title:${title};addr:${addr}&referer=${tlbsKey}`;
	};

	return { toNav };
};
