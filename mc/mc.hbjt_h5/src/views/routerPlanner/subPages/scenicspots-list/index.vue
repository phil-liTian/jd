<!--
 * @Author: phil
 * @Date: 2025-05-21 20:59:50
-->
<template>
	<div class="scenicspots-list">
		<custom-header
			placeholder="请输入景区名称"
			v-model:value="fetchParams.cityCode"
			:tabList="provinceList"
			:showMore="provinceList.length > 5"
			v-model:keyword="fetchParams.serviceKey"
			@change="fetchAreaList"
		/>

		<jt-virtual-scroll
			class="scenicspots_wrapper"
			:listData="areaList"
			:itemHeight="140"
		>
			<template v-slot="{ visibleData }">
				<jt-card
					v-for="item in visibleData"
					source="list"
					:key="item.id"
					:item="item"
					:type="IInfoWindowType.SCENICSPOTS"
				/>
			</template>
		</jt-virtual-scroll>
	</div>
</template>

<script setup>
import { ref, reactive } from 'vue';
import { useRoute } from '@h/web/usePage';
import lbsRequest from '@a/routePlan';
import customHeader from '../../component/customHeader.vue';
import JtCard from '@c/hbjt-business/jt-card/index.vue';
import { IInfoWindowType } from '@/components/hbjt-business/tcbl-map/utils/infowindow';
defineOptions({ name: 'ScenicspotsList' });
const { getRouteQuery } = useRoute();

const areaList = ref([]);
const provinceList = ref([]);
const fetchParams = reactive({
	cityCode: '',
	...(getRouteQuery() || {})
});
const fetchCityList = async () => {
	const res = await lbsRequest.requestGetCityList({ areaType: 3 });
	provinceList.value = (res || []).reduce(
		(pre, cur) => {
			pre.push({
				name: cur.city,
				code: cur.cityCode
			});
			return pre;
		},
		[{ name: '全部', code: '' }]
	);
};

const fetchAreaList = async () => {
	const res = await lbsRequest.requestGetAreaList({
		pageIndex: 1,
		usePage: false,
		areaType: 3,
		hasWeather: true,
		...fetchParams
	});

	areaList.value = res.data || [];
};

fetchCityList();
fetchAreaList();
</script>

<style scoped lang="less">
.scenicspots-list {
	.scenicspots_wrapper {
		height: calc(100vh - 230px);
		background-color: #f0f0f0;
		padding: 0 32px;
		overflow-y: auto;
		.jt-card {
			margin-bottom: 16px;
		}
	}
}
</style>
