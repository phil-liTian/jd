export default {
	url: '/api/service/ICommonTradeService/invoiceInfo', //发票信息
	method: 'post',
	response: () => {
		return {
			msg: '响应成功',
			code: 200,
			data: {
				bankAccount: '630230062',
				orderId: '11350800000001',
				invoiceAmount: 2999.97,
				bankName: '中国民生银行股份有限公司宿迁分行',
				registrationAddress: '宿迁市宿豫区洪泽湖东路19号恒通大厦421-424室-YS00368',
				invoiceHeader: 'COMPANY',
				pin: 'jd_525fd9246349c',
				taxpayerName: '京东拓宏信息技术有限公司',
				invoiceType: '10',
				class: 'com.jd.jdt.trade.api.service.dto.invoice.InoviceInfoDTO',
				taxpayerId: '91321311MA1WUHPC5M'
			},
			class: 'com.jd.jdt.trade.api.common.base.BizRes'
		};
	}
};
