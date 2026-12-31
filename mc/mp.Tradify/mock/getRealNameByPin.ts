/*
 * @Author: phil
 * @Date: 2025-08-20 17:41:05
 */
export default {
	url: '/getRealNameByPin', //实名校验接口
	method: 'get',
	response: {
		msg: '响应成功',
		code: 200,
		data: {
			pin: 'jd_525fd9246349c',
			companyInfo: {
				companyName: '京东拓宏信息技术有限公司',
				class: 'com.jd.jdt.trade.api.service.dto.account.CompanyInfoDTO',
				blicUscc: '91321311MA1WUHPC5M',
				cid: 'C1013642592',
				status: '20'
			},
			class: 'com.jd.jdt.trade.api.service.dto.account.AccountDTO',
			personInfo: {
				certNo: '220182198107186616',
				name: '许兆光',
				class: 'com.jd.jdt.trade.api.service.dto.account.PersonInfoDTO',
				status: '00000'
			}
		},
		class: 'com.jd.jdt.trade.api.common.base.BizRes'
	}
};
