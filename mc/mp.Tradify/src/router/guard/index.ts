/*
 * @Author: phil
 * @Date: 2025-09-09 15:38:45
 */
import type { Router } from 'vue-router';
import authReq from '../../api/auth.ts';

export const setupRouterGuard = (router: Router) => {
	createPageGuard(router);
};

function createPageGuard(router: Router) {
	router.beforeEach(async (to, from, next) => {
		console.log('from', from);

		if (to.name === 'login' && !to.query.noAuth) {
			const res = await authReq.requestGetRealPersonData({});

			if (res?.pin) {
				// companyInfo.value = res?.companyInfo || {};
				// setCompanyInfo(res?.companyInfo);
				// setUserInfo(res?.personInfo);
				localStorage.setItem('companyInfo', JSON.stringify(res?.companyInfo));
				localStorage.setItem('personInfo', JSON.stringify(res?.personInfo));
			}
			// 已经完成个人实名企业实名状态非正常状态
			if (res?.personInfo) {
				if (res?.companyInfo?.status !== '20') {
					next('/auth');
				} else {
					// 实名了 则直接进入订单页
					const query = to?.query as any;
					if (query?.returnUrl) {
						window.location.href = query.returnUrl;
					} else {
						next('/order');
					}
				}
			} else {
				next();
			}
		} else {
			next();
		}
		// next('order');
	});
}
