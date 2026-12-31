<!--
 * @Author: phil
 * @Date: 2025-08-13 10:41:32
-->
<template>
	<div :class="['tradify-order-detail', mode === 'export' ? 'export-detail' : '']">
		<jd-title>购买信息</jd-title>
		<jd-form
			:key="orderDetail.id"
			:schemas="orderInfoItems"
			:colProps="{ span: 8 }"
			:formData="orderDetail"
			formType="detail"
		></jd-form>

		<jd-table
			title="商品信息"
			:pagination="false"
			:columns="orderDetailDataHeaders"
			:dataSource="orderDetail.orderDetailList"
		></jd-table>
		<div class="tradify-order-detail-footer" v-if="props.mode === 'default'">
			<template v-if="orderDetail.orderStatus === 'UNPAID'">
				<div class="protocol">
					<a-checkbox v-model:checked="agree">我已阅读并同意</a-checkbox><span @click="readProtocol">《线上服务协议》</span>
				</div>
				<div class="right-buy">
					<label class="tip">费用</label><jd-price :num="orderDetail.payAmount"></jd-price>
					<jd-button @click="handleToPay" :disabled="!agree" :payEndTime="orderDetail.expiredTime" type="primary"
						>立即购买({{ orderDetail.orderDetailList?.length }})</jd-button
					>
				</div>
			</template>

			<jd-button v-else-if="orderDetail.orderStatus === 'PAID' && orderDetail.invoiceStatus !== '40'" @click="handleDownload">{{
				orderDetail.invoiceStatus === '15' ? '开票' : '下载发票'
			}}</jd-button>
		</div>
		<onlineProtocol v-model="open" @complete="complete">
			<user-server></user-server>
		</onlineProtocol>
		<invoiceModal :orderInfo="orderDetail" v-model:open="showInvoice" @update="getOrderDetail" />
	</div>
</template>

<script setup>
import { computed, onMounted, ref, unref } from 'vue';
import { initOrderDetailDataHeaders, initOrderInfoItems, userServer } from './data.config';
import onlineProtocol from '../components/online-protocol.vue';
import invoiceModal from '../components/invoice-modal.vue';
import orderReq from '@/api/order';
import { useRoute } from '@h/web/usePage';
import { download } from '@/utils';
defineOptions({
	name: 'TradifyOrderDetail,'
});
const props = defineProps({
	mode: {
		type: String,
		default: 'default'
	},
	id: String
});
const { getRoute } = useRoute();
const open = ref(false); //协议弹窗
const agree = ref(process.env.NODE_ENV === 'development' ? true : false);
const orderDetail = ref({});
const showInvoice = ref(false);
const readProtocol = () => {
	open.value = true;
};
let orderId = '';
const orderInfoItems = computed(() => {
	return initOrderInfoItems(orderDetail);
});

const orderDetailDataHeaders = computed(() => {
	return initOrderDetailDataHeaders(props.mode);
});

//阅读完成
const complete = () => {
	agree.value = true;
};

const getOrderDetail = async () => {
	const res = await orderReq.requestGetOrderDetail({
		orderId
	});

	orderDetail.value = res;
};

const handleToPay = async () => {
	const { id } = unref(orderDetail);
	try {
		const res = await orderReq.requestGetPay({ orderId: id });
		window.open(res);
	} catch (err) {
		message.error(err);
	}
};

const handleDownload = () => {
	const { invoiceUrlList, invoiceStatus } = unref(orderDetail);
	if (['15', '50'].includes(invoiceStatus)) {
		showInvoice.value = true;
	} else if (invoiceUrlList?.length) {
		invoiceUrlList.map((url, index) => {
			download(url, index);
		});
	}
};

onMounted(() => {
	const { query } = getRoute();
	orderId = query.id || props.id;
	getOrderDetail();
});
</script>

<style lang="less">
.tradify-order-detail {
	position: relative;
	// height: 100%;
	padding: 32px 160px;

	&.export-detail {
		padding: 0;
	}

	.jd-title {
		margin-bottom: 16px;
	}

	&-footer {
		display: flex;
		align-items: center;
		justify-content: space-between;
		margin-top: 100px;

		> .jd-button {
			margin-left: auto;
		}

		.protocol {
			font-size: 14px;

			> span {
				color: #2c68ff;
				cursor: pointer;
			}
		}

		.right-buy {
			display: flex;
			align-items: center;

			.tip {
				font-size: 10px;
				margin-right: 6px;
				color: #0c0d0e;
				font-weight: 600;
			}

			.jd-button {
				// position: absolute;
				// right: 160px;
				// bottom: 100px;
				display: flex;
				justify-content: flex-end;
				height: 40px;
				margin-left: 16px;

				.pay-btn {
					padding: 0px 10px !important;
					line-height: 16px;

					.count-down {
						font-size: 10px;
					}
				}

				span {
					font-size: 14px;
				}
			}
		}
	}
}
</style>
