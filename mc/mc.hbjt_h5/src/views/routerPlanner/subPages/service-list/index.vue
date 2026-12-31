<!--
 * @Author: phil
 * @Date: 2025-05-21 20:59:18
-->
<template>
	<div class="service-list">
		<custom-header
			:tab-list="tabList"
			v-model:value="fetchParams.facilityType"
			v-model:keyword="fetchParams.serviceKey"
			@change="() => fetchData(true)"
		>
			<jt-more
				v-model:show="showPopup"
				v-model:code="fetchParams.highWayCode"
				:dataList="highwayList"
				@change="handleChangeMore"
			>
				<div class="all-high-speed-btn" @click="showPopup = !showPopup">
					{{ highWayName }} <jt-icon name="icon-xiajiantou" size="xl" />
				</div>
			</jt-more>
		</custom-header>

		<jt-virtual-scroll
			class="service-wrapper"
			:usePage="true"
			:totalCount="totalCount"
			:key="fetchParams.facilityType"
			:listData="serviceList"
			:itemHeight="140"
			@load-more="onLoadMoreData"
		>
			<template v-slot="{ visibleData }">
				<jt-card
					source="list"
					v-for="item in visibleData"
					:key="item.id"
					:item="item"
				/>
			</template>
		</jt-virtual-scroll>
	</div>
</template>

<script setup>
import { onMounted, ref } from 'vue';
import { useRoute } from 'vue-router';
import { useAppStoreWithOut } from '@s/modules/app';
import customHeader from '../../component/customHeader.vue';
import JtCard from '@c/hbjt-business/jt-card/index.vue';
import jtMore from '@c/hbjt-business/jt-more/index.vue';
import lbsRequest from '@a/routePlan';
import { tabList } from './data.config';

defineOptions({ name: 'ServiceList' });
const showPopup = ref(false);
const highwayList = ref([]);
const serviceList = ref([]);
const highWayName = ref('全部高速');
const route = useRoute();
const totalCount = ref(0);
const { getLocation } = useAppStoreWithOut();

const fetchParams = ref({
	pageSize: 10,
	pageIndex: 1,
	// usePage: false,
	hasWeather: true,
	facilityType: 0,
	serviceKey: '',
	highWayCode: '', // 高速代码
	...(getLocation || {}),
	...(route.query || {})
});

const initHighWayData = async () => {
	const res = await lbsRequest.requestGetHighwayList();
	highwayList.value = (res || []).map((item) => {
		return {
			code: item.highWayCode,
			name: item.highWaySimpleName
		};
	});
	highwayList.value.unshift({ code: '', name: '全部高速' });
};

const onLoadMoreData = () => {
	let pageIndex = fetchParams.value.pageIndex;

	Object.assign(fetchParams.value, {
		pageIndex: ++pageIndex
	});

	fetchData();
};

const fetchData = async (reload) => {
	if (reload) {
		fetchParams.value.pageIndex = 1;
	}
	const res = await lbsRequest.requestGetServiceList({
		...fetchParams.value
	});

	totalCount.value = res.totalCount || 0;
	const _dataList = res.data || [];
	serviceList.value = reload ? _dataList : serviceList.value.concat(_dataList);
};

const handleChangeMore = ({ name }) => {
	highWayName.value = name;
	fetchData(true);
};

onMounted(() => {
	if (route.query.code) {
		fetchParams.value.facilityType = { gasstation: 1, chargingstation: 2 }[
			route.query.code
		];
	}

	initHighWayData();
	fetchData(true);
});
</script>

<style scoped lang="less">
.service-list {
	.all-high-speed-btn {
		margin-bottom: 16px;
		font-size: 34px;
		font-weight: 500;
		padding-left: 32px;
	}
	.service-wrapper {
		height: calc(100vh - 292px);
		background-color: #f0f0f0;
		padding: 0 20px;
		overflow-y: auto;

		.jt-card {
			margin-bottom: 16px;
		}
	}
}
</style>
