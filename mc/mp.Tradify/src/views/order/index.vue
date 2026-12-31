<!--
 * @Author: phil
 * @Date: 2025-08-11 14:04:25
-->
<template>
	<div class="tradify-order">
		<tradify-header />
		<div v-show="routeName === 'order'" :class="['tradify-order-wrapper', noAuth ? 'flexCenter' : '']">
			<tradify-no-auth v-if="noAuth" />
			<jd-table
				v-else
				ref="tableRef"
				:formProps="formProps"
				:columns="orderListDataHeaders"
				:api="orderReq.requestGetOrderList"
				:beforeFetch="(data) => extend(data, { salesChannel: 'sm' })"
				:transformDataSource="handleTransformDatasource"
				title="订单中心"
				@btnClick="handleBtnClick"
			/>

			<InvoiceModal :orderInfo="orderInfo" v-model:open="showInvoice" @update="getDataList" />

			<order-detail v-model:open="showOrderDetail" :orderId="orderInfo && orderInfo.id" />
		</div>

		<router-view v-show="routeName === 'orderDetail'" />
	</div>
</template>

<script setup>
import { computed, ref, unref } from 'vue';
import { useRoute } from '@h/web/usePage.ts';
import orderReq from '@/api/order.ts';
import { initOrderListDataHeaders, searchItems } from './data.config.tsx';
import TradifyHeader from './components/tradify-header.vue';
import tradifyNoAuth from './components/tradify-no-auth.vue';
import InvoiceModal from './components/invoice-modal.vue';
import { useAppStoreWithOut } from '@/store/modules/app.ts';
import { extend } from '@vue/shared';
import { download, copy, exportProtocolPDF } from '@/utils/index.ts';
import OrderDetail from './components/order-detail.vue';
import { protocolVersion } from '@/utils/const.ts';
defineOptions({ name: 'TradifyOrder' });

const orderInfo = ref();
const tableRef = ref();
const { getRoute } = useRoute();
const { getCompanyInfo, getUserInfo } = useAppStoreWithOut();

const noAuth = computed(() => {
	return getCompanyInfo?.status !== '20';
});
const showInvoice = ref(false);
const showOrderDetail = ref(false);

const routeName = computed(() => {
	return getRoute().name;
});

const orderListDataHeaders = computed(() => {
	return initOrderListDataHeaders();
});

const formProps = {
	schemas: searchItems,
	showConfirmBtn: false
};

const handleTransformDatasource = (dataSource = []) => {
	dataSource.map((item) => {
		item.showBtns = ['copy'];
		if (item.orderStatus === 'UNPAID') {
			item.showBtns.push('pay');
		} else if (item.orderStatus === 'PAID') {
			item.showBtns.push(...['exportDetail', 'exportProtocol']);
			if (['15', '50'].includes(item.invoiceStatus)) {
				item.showBtns.push('invoice');
			} else if (item.invoiceStatus === '94') {
				item.showBtns.push('download');
			}
		}
	});

	return dataSource;
};

const handleBtnClick = ({ btn, record }) => {
	const { key } = btn;
	orderInfo.value = record;
	console.log('record', record);

	if (key === 'invoice') {
		showInvoice.value = true;
	} else if (key === 'download') {
		record.invoiceUrlList.forEach((url, index) => {
			download(url, index);
		});
	} else if (key === 'copy') {
		const lp = location.host;
		copy(`http://${lp}/order/detail?id=${record.id}`);
	} else if (key === 'exportDetail') {
		// 导出订单详情
		showOrderDetail.value = true;
	} else if (key === 'exportProtocol') {
		// 导出协议PDF
		const protocolFileName = `protocol_v${record.protocolVersion || protocolVersion}.pdf`;
		const customFileName = `服务协议_${record.orderSn || '订单'}.pdf`;
		exportProtocolPDF(protocolFileName, customFileName);
	}
};

const getDataList = () => {
	const tableEl = unref(tableRef);
	if (!tableEl) return;
	tableEl.fetchData();
};
</script>

<style scoped lang="less">
.tradify-order {
	height: 100vh;

	&-wrapper {
		padding: 32px 80px 0 80px;
		width: 100%;
		height: 100%;

		.jd-table {
			height: calc(100% - 200px);
		}
	}
}
</style>
