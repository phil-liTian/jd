<!--
 * @Author: phil
 * @Date: 2025-08-14 14:54:57
-->
<template>
	<jd-modal v-model:open="visible" class="invoce-modal" width="800px" title="开票信息确认" confirmText="确认开票">
		<jd-form
			ref="invoceFormRef"
			@field-value-change="handleValueChange"
			:showFormAction="false"
			:key="invoiceInfo.invoiceType"
			:formData="invoiceInfo"
			:schemas="invoiceFormSchemas"
		></jd-form>

		<template #footer>
			<span class="tips">如您开票遇到困难，请联系销售人员</span>
			<jd-button @click="handleConfirm" size="small" color="#FE451E" type="primary">确认开票</jd-button>
		</template>
	</jd-modal>
</template>

<script setup>
import { computed, ref, unref } from 'vue';
import { message } from 'ant-design-vue';
import { initInvoiceFormSchemas } from './data.config';
import orderReq from '@/api/order';
const invoiceFormSchemas = computed(() => {
	return initInvoiceFormSchemas(unref(invoiceInfo)?.invoiceType);
});
const emits = defineEmits(['update:open', 'update']);
defineOptions({
	inheritAttrs: false
});
const props = defineProps({
	open: Boolean,
	orderInfo: {
		type: Object,
		default: () => ({})
	}
});
const invoiceType = ref('10');

const visible = computed({
	get() {
		if (props.open) {
			getInvoiceInfo();
		}
		return props.open;
	},
	set(val) {
		if (!val) {
			const formEl = unref(invoceFormRef);
			if (!formEl) return;
			formEl.resetFields();
			formEl.clearValidate();
			invoiceInfo.value = {
				invoiceType: ''
				// invoiceType: invoiceType.value
			};
		}
		emits('update:open', val);
	}
});
const invoiceInfo = ref({
	invoiceType: ''
});
const invoceFormRef = ref();

const handleValueChange = ({ key, value }) => {
	if (key === 'invoiceType') {
		invoiceType.value = value;
		// getInvoiceInfo();
	} else if (key === 'bankAccount') {
		// 过滤非数字字符1
		const numericValue = value.replace(/[^0-9]/g, '');
		if (numericValue !== value) {
			// 更新表单字段值
			const formEl = unref(invoceFormRef);

			if (formEl) {
				formEl.setFieldValue('bankAccount', numericValue);
			}
		}
	}
};

const getInvoiceInfo = async () => {
	const data = {
		invoiceType: invoiceType.value,
		invoiceHeader: 'COMPANY',
		orderId: props.orderInfo?.id,
		pin: 'liuxin_user'
	};
	const res = await orderReq.requestGetInvoiceInfo(data);
	invoiceInfo.value = res;
};

const handleConfirm = async () => {
	const { orderInfo } = props;
	const formEl = invoceFormRef.value;
	const values = await formEl?.submit();
	if (!values) return;
	values.invoiceHeader = 'COMPANY';
	// values.pin = 'liuxin_user';

	if (orderInfo?.id) {
		values.orderId = orderInfo.id;
	}

	await orderReq.requestPostApplyInvoice(values);

	message.success('申请开票成功');
	visible.value = false;
	emits('update');
};
</script>

<style lang="less">
.invoce-modal {
	.tips {
		margin-right: 20px;
		color: #999999;
	}

	.jd-button {
		height: 40px;
	}
}
</style>
