<!--
 * @Author: phil
 * @Date: 2025-08-11 14:30:16
-->
<template>
	<div class="jd-table" ref="tableContainerRef">
		<jd-title :title="title" v-if="$slots.title || title">{{ title }}</jd-title>
		<slot name="sub-title"></slot>
		<jd-form
			ref="formElRef"
			@field-value-change="handleRefresh"
			@reset="handleRefresh"
			:gutter="16"
			v-if="jdFromProps.schemas && jdFromProps.schemas.length"
			v-bind="jdFromProps"
		/>
		<a-table v-bind="getAttrs">
			<template #bodyCell="{ column, record }">
				<template v-if="column.key === 'actions'">
					<div class="flexCenter">
						<jd-button
							v-bind="btn"
							:payEndTime="btn.key === 'pay' ? record.expiredTime : ''"
							@click="handleTableClick({ btn, column, record })"
							v-for="btn in column.list.filter((v) => (record.showBtns || []).includes(v.key))"
							:key="btn.key"
							>{{ btn.label }}
						</jd-button>
					</div>
				</template>
			</template>
		</a-table>
	</div>
</template>

<script setup>
import { computed, ref, unref, useAttrs } from 'vue';
import { Props } from './props';
import { useDataSource } from './hooks/useDataSource';
import orderReq from '@/api/order';
import { message } from 'ant-design-vue';
import { useTableScroll } from './hooks/useTableScroll';
import { useGo } from '@h/web/usePage.ts';

defineOptions({
	name: 'JdTable',
	inheritAttrs: false
});
const formElRef = ref();
const attrs = useAttrs();
const { go } = useGo();
const emits = defineEmits(['btnClick']);
const props = defineProps(Props);
const dataSourceRef = ref([]);
const tableContainerRef = ref();
const paginationRef = ref({ size: 'small', current: 1, pageSize: 10 });

const getProps = computed(() => ({
	...props,
	dataSourceRef,
	paginationRef,
	formElRef
}));

const { fetch } = useDataSource(getProps);
const { scroll } = useTableScroll({ tableContainerRef, hasForm: true });

const getAttrs = computed(() => {
	return {
		bordered: false,
		pagination: paginationRef,
		onChange: (...args) => fetch.call(null, ...args),
		dataSource: unref(dataSourceRef),
		scroll: scroll.value,
		...attrs
	};
});

const jdFromProps = computed(() => {
	return {
		schemas: props.formItems || [],
		...props.formProps
	};
});

const handleRefresh = () => {
	paginationRef.value.current = 1;
	fetchData();
};

const handleTableClick = async ({ btn, column, record }) => {
	if (btn.key === 'pay') {
		try {
			go({
				name: 'orderDetail',
				query: { id: record.id }
			});

			// const res = await orderReq.requestGetPay({ orderId: record.id });
			// window.open(res);
		} catch (err) {
			// console.log('err', err);
		}
	} else {
		emits('btnClick', { btn, column, record });
	}
};

const fetchData = (data = {}) => {
	const { values } = data;
	// TODO 发送请求

	fetch(values);
};

defineExpose({
	fetchData
});
</script>

<style lang="less">
.jd-table {
	.jd-title {
		margin-bottom: 24px;
	}

	.ant-table-wrapper {
		.ant-table-thead {
			.ant-table-cell {
				background-color: #f6f8fa;
				padding: 9px 16px;
				&::before {
					display: none;
				}
			}
		}
	}

	.ant-pagination {
		.ant-pagination-item-active {
			border-color: #2c68ff;
			a {
				color: #2c68ff;
			}
		}
	}
}
</style>
