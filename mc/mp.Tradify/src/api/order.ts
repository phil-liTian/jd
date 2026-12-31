/*
 * @Author: phil
 * @Date: 2025-08-15 15:35:03
 */
import { protocolVersion } from '@/utils/const.ts';
import { defHttp } from '@u/http/index.ts';

const requestGetOrderList = (data) => {
	return defHttp.get({
		method: 'get',
		url: '/pmsOrder/queryOrderListByUserPin',
		params: data
	});
};

const requestGetOrderDetail = (data) => {
	return defHttp.get({
		method: 'get',
		url: '/pmsOrder/getOrderByIdAndUserPin',
		params: data
	});
};

const requestGetInvoiceInfo = (data) => {
	return defHttp.get({
		url: '/pmsOrder/invoiceInfoByOrderId',
		params: data
	});
};

const requestPostApplyInvoice = (data) => {
	return defHttp.post({
		url: '/pmsOrder/invoiceApplyByOrderId',
		data
	});
};
const requestPostServerTime = (data) => {
	return defHttp.post({
		url: '/pmsOrder/getServerTime',
		data
	});
};

const requestGetPay = (data) => {
	return defHttp.get({
		method: 'get',
		url: '/pmsOrder/pay',
		params: { ...data, protocolVersion }
	});
};

export default {
	name: 'orderReq',
	requestGetOrderList,
	requestGetOrderDetail,
	requestGetInvoiceInfo,
	requestPostApplyInvoice,
	requestPostServerTime,
	requestGetPay
};
